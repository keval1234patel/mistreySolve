using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// The different stages of the game
public enum GameState
{
    ChooseCategory, // the first screen: the player picks which mysteries to solve
    ChoosePuzzle,   // the puzzle list of the chosen category: play the next one or replay a solved one
    Story,    // the intro story is on screen
    Playing,  // the player is walking around looking for clues
    Accusing, // the answer panel ("Who ate the cake?") is open
    Solved    // the player picked the right suspect
}

// GameManager is the "brain" of the game. When the game opens it shows the category screen,
// then that category's puzzle list. Once a puzzle is picked it builds the place, counts clues,
// controls audio, checks the player's answer and saves progress and stars.
public class GameManager : MonoBehaviour
{
    // A single shared GameManager that any script can reach with GameManager.Instance
    public static GameManager Instance { get; private set; }

    // Which category and puzzle the player picked (positions in the lists), or NoChoice.
    // They are "static" so they survive reloading the scene, which is how a puzzle is started.
    const int NoChoice = -1;
    static int chosenCategoryIndex = NoChoice;
    static int chosenPuzzleIndex = NoChoice;

    // ---------- The practice case (see PracticePuzzle) ----------
    // Played the very first time the game opens (before the mysteries screen) and from "How to play" there.
    // It uses the kitchen, but it is not one of the kitchen's puzzles: nothing in it is saved, and leaving it or
    // solving it goes back to the mysteries screen.
    const string PracticeDoneKey = "PracticeDone";
    static bool practiceChosen;      // static: survives the scene reload that builds the kitchen
    static bool practiceOfferedNow;  // the automatic first-time practice is tried only once per run of the app
    public bool IsPractice { get; private set; }

    // A brand-new player: never played the practice or the tutorial, and never solved a puzzle
    static bool IsBrandNewPlayer()
    {
        if (PlayerPrefs.GetInt(PracticeDoneKey, 0) == 1 || PlayerPrefs.GetInt("TutorialDone", 0) == 1) return false;
        foreach (PuzzleCategory category in PuzzleLibrary.Categories)
            if (SaveSystem.SolvedCount(category.Id) > 0) return false;
        return true;
    }

    // "How to play" on the mysteries screen: play the practice case again
    public void PlayPractice()
    {
        practiceChosen = true;
        chosenCategoryIndex = KitchenIndex();
        chosenPuzzleIndex = NoChoice;
        ReloadScene();
    }

    static int KitchenIndex()
    {
        for (int i = 0; i < PuzzleLibrary.Categories.Length; i++)
            if (PuzzleLibrary.Categories[i].Id == "Kitchen") return i;
        return 0;
    }

    static void MarkPracticeDone()
    {
        PlayerPrefs.SetInt(PracticeDoneKey, 1);
        PlayerPrefs.Save();
    }

    // Leave the practice case for the mysteries screen
    void LeavePractice()
    {
        MarkPracticeDone();
        practiceChosen = false;
        chosenCategoryIndex = NoChoice;
        chosenPuzzleIndex = NoChoice;
        ReloadScene();
    }

    // The category picked by the player (null on the category screen)
    public PuzzleCategory CurrentCategory { get; private set; }

    // The puzzle being played right now, and its position in the category (0 = first)
    public Puzzle CurrentPuzzle { get; private set; }
    public int PuzzleIndex { get; private set; }

    // True if the category has another puzzle after this one
    public bool HasNextPuzzle => !IsPractice && PuzzleIndex + 1 < CurrentCategory.Count;

    // Every clue in the current puzzle, in the order the puzzle added them (the Hints panel lists them)
    readonly List<ClueObject> clues = new List<ClueObject>();
    public IReadOnlyList<ClueObject> Clues => clues;

    // Everything the suspects have said so far in this puzzle, e.g. "Dad: I came home at 3:15"
    // (the detective notebook lists them, so the player can compare stories)
    readonly List<string> statements = new List<string>();
    public IReadOnlyList<string> Statements => statements;

    // Number of clues the player must find before they can answer
    public int TotalClues => clues.Count;

    // "Clue found" sound, shared by every puzzle (the Kitchen scene already has it set).
    // Each puzzle loads its own suspect voices, so they are not here.
    public AudioClip clueFoundClip;

    // Celebration fanfare and firecrackers, played when a puzzle is solved (shared by every puzzle)
    public AudioClip puzzleSolvedClip;

    // ---------- Stars (the reward for solving a puzzle well) ----------
    // 3 stars = no hints and no wrong answers. Reading the hints costs 1 star (once: after that every hint is
    // free), and so does each wrong answer, each detective tip after the first (free) one, and each clue the
    // game helps with. Opening the Hints panel just to look costs nothing.
    // Solving a puzzle always earns at least 1 star.
    public const int MaxStars = 3;
    const int LeastStars = 1;

    // True once the player has paid a star to read the hints in this puzzle (then every hint is shown)
    public bool HintsUsed { get; private set; }

    // ---------- Hints read one at a time ----------
    // The hints are covered until the player asks for one. The first one costs a star, or a short video.
    // After a star has been paid, every hint is shown. A hint read with a video costs nothing.
    readonly HashSet<int> hintsShownFree = new HashSet<int>(); // hints read with a video (their number in the list)

    // True if hint number i (as listed in the Hints panel) can be read
    public bool IsHintShown(int i) => HintsUsed || hintsShownFree.Contains(i);

    // Show hint number i: with a star (free = false: then every hint is shown) or with a video (free = true)
    public void ShowHint(int i, bool free)
    {
        if (free) hintsShownFree.Add(i);
        else HintsUsed = true;
    }

    // ---------- Free help with a short video (an ad) ----------
    // Wherever help costs a star, the player may watch a short video instead and get it free.
    // At most 3 videos in each mystery, and none in the very first one (the tutorial case).
    public const int MaxHelpVideos = 3;
    int helpVideosWatched;

    // How many free videos are left in this puzzle
    public int HelpVideosLeft
    {
        get
        {
            bool firstCase = IsPractice || (CurrentCategory == PuzzleLibrary.Categories[0] && PuzzleIndex == 0);
            return firstCase ? 0 : Mathf.Max(0, MaxHelpVideos - helpVideosWatched);
        }
    }

    // True if a free video can be offered right now (one is loaded, so never offline, and some are left)
    public bool CanWatchHelpVideo => HelpVideosLeft > 0 && RewardedAds.IsReady;

    // Called when a video was watched to the end (its help is then given free)
    public void OnHelpVideoWatched() => helpVideosWatched++;

    // How many times the player picked the wrong suspect in this puzzle
    public int WrongAnswers { get; private set; }

    // Stars earned when this puzzle was solved (0 until it is solved)
    public int StarsEarned { get; private set; }

    // The best stars ever earned on this puzzle, from the save (0 = never solved)
    public int BestStars => IsPractice ? 0 : SaveSystem.BestStars(CurrentCategory.Id, PuzzleIndex);

    // Stars the player can still get if they solve it right now (shown in the Hints panel).
    // Detective tips: the first is free, and each one after it costs a star.
    // (Once the whole answer was shown, only 1 star is left.)
    public int StarsStillPossible => AnswerSeen ? LeastStars : Mathf.Max(LeastStars, MaxStars - (HintsUsed ? 1 : 0) - WrongAnswers - Mathf.Max(0, TipsUsed - FreeTips - tipsByVideo) - CluesRevealed - helpedSteps.Count);

    // ---------- "Show answer" (the last step of the hints, for mysteries) ----------
    // Explains the whole case. It is offered once the player has really tried: half the clues found, or a SPARKLE used.
    // The player watches a video first (when there is one), and can then earn 1 star in this case. An answer opened
    // once needs no second video, also when the puzzle is played again (but it still leaves 1 star).
    public bool AnswerSeen { get; private set; }
    bool sparkledOnce; // a clue was made to sparkle in this case

    public bool HasAnswer => !IsTask && !IsPractice && CurrentPuzzle != null && CurrentPuzzle.Answer != null;
    public int CluesNeededForAnswer => (TotalClues + 1) / 2;
    public bool CanShowAnswer => HasAnswer && (AnswerSeen || sparkledOnce || CluesFound >= CluesNeededForAnswer);

    // Remembered on the phone for each puzzle: its answer was opened before
    string AnswerKey => "AnswerOpened_" + CurrentPuzzle.GetType().Name;
    public bool AnswerOpenedBefore => PlayerPrefs.GetInt(AnswerKey, 0) == 1;

    // The answer is on the screen now
    public void OnAnswerShown()
    {
        AnswerSeen = true;
        PlayerPrefs.SetInt(AnswerKey, 1);
        PlayerPrefs.Save();
        SaveCaseForLater(); // so closing the app doesn't bring the stars back
    }

    // ---------- Help with one clue: "make it sparkle" (Hints panel) and "show me" (notebook), for mysteries ----------
    // The hints come in steps: 1 = read the hint (Hints panel), 2 = make the next clue sparkle, so the player sees
    // where it is but still finds it, 3 = let the game find it for them (notebook).
    // Each clue the game helps with costs 1 star, once: a clue that sparkled costs nothing more to show.
    // (A solved puzzle still always earns at least 1 star.)
    readonly HashSet<ClueObject> helpedClues = new HashSet<ClueObject>();
    public int CluesRevealed => helpedClues.Count;

    // The clue that is sparkling right now (null if none)
    public ClueObject SparklingClue { get; private set; }

    // True if the next missing clue already cost its star (it sparkled), so showing it is free
    public bool NextClueAlreadyHelped => NextMissingClue != null && helpedClues.Contains(NextMissingClue);

    // True if the Hints panel can offer to make a clue sparkle (a mystery with a clue left, and none sparkling now)
    public bool CanSparkleNextClue => !IsTask && NextMissingClue != null && (SparklingClue == null || SparklingClue.IsFound);

    // Make the next missing clue sparkle (step 2 of the hints).
    // free = the player watched a video for it, so it costs no star.
    public void SparkleNextClue(bool free = false)
    {
        if (!CanSparkleNextClue) return;
        SparklingClue = NextMissingClue;
        sparkledOnce = true;
        if (!free) helpedClues.Add(SparklingClue);
        ClueSparkle.Begin(SparklingClue);
    }

    // ---------- "Make it sparkle" for task puzzles ----------
    // Like a mystery's clues, the next unfinished task step can sparkle (an item to put back, a hiding place, the
    // next treasure-hunt note...). Each step that sparkles costs 1 star, once, unless a video paid for it.
    readonly HashSet<TaskStep> helpedSteps = new HashSet<TaskStep>();
    readonly Dictionary<TaskStep, StepPlace> stepPlaces = new Dictionary<TaskStep, StepPlace>();

    // The task step sparkling right now (null if none)
    public TaskStep SparklingStep { get; private set; }

    // Where the sparkling step is right now (null if none, or it can't be seen right now)
    public Vector3? SparklingStepPlace => SparklingStep != null && !SparklingStep.IsDone ? PlaceOf(SparklingStep)?.Now() : null;

    // The place of a step in the world, worked out once (null if the step has nothing in the world to show)
    StepPlace PlaceOf(TaskStep step)
    {
        if (!stepPlaces.TryGetValue(step, out StepPlace place))
        {
            place = StepPlace.For(step);
            stepPlaces[step] = place;
        }
        return place;
    }

    // The step to sparkle next: the one for the item in the player's hand, or else the first unfinished step whose
    // place can be seen now (null if there is none)
    public TaskStep NextStepToSparkle
    {
        get
        {
            if (!IsTask) return null;
            foreach (TaskStep step in taskSteps)
                if (!step.IsDone && PlaceOf(step) != null && PlaceOf(step).IsHeld && PlaceOf(step).Now().HasValue) return step;
            foreach (TaskStep step in taskSteps)
                if (!step.IsDone && PlaceOf(step) != null && PlaceOf(step).Now().HasValue) return step;
            return null;
        }
    }

    // True if the next step to sparkle already cost its star (it sparkled before), so sparkling it again is free
    public bool NextStepAlreadyHelped
    {
        get
        {
            TaskStep step = NextStepToSparkle;
            return step != null && helpedSteps.Contains(step);
        }
    }

    // True if the Hints panel can offer to make a task step sparkle (a task with a step to show, and none sparkling now)
    public bool CanSparkleNextStep => IsTask && State == GameState.Playing && !SparklingStepPlace.HasValue && NextStepToSparkle != null;

    // Make the next task step sparkle. free = the player watched a video for it, so it costs no star.
    public void SparkleNextStep(bool free = false)
    {
        if (!CanSparkleNextStep) return;
        TaskStep step = NextStepToSparkle;
        SparklingStep = step;
        if (!free) helpedSteps.Add(step);
        TaskSparkle.Begin(step, PlaceOf(step));
    }

    // The next clue the player hasn't found yet (null when every clue is found)
    public ClueObject NextMissingClue
    {
        get
        {
            foreach (ClueObject clue in clues)
                if (!clue.IsFound) return clue;
            return null;
        }
    }

    // Find the next missing clue for the player: it counts as found, and they read it (and where it was).
    // free = the player watched a video for it, so it costs no star.
    public void RevealNextClue(bool free = false)
    {
        ClueObject clue = NextMissingClue;
        if (clue == null || IsTask) return;
        if (!free) helpedClues.Add(clue); // costs a star, unless it already sparkled
        clue.Interact(); // exactly as if the player had clicked it: it counts, and its words are shown
        string message = clue.clueText + "\n(Found for you! Where it was: " + clue.hintText + ")";
        if (clue.askAgainSuspect != null && clue.askAgainSuspect.HasNewLineWaiting) // this clue unlocks someone's new line
            message += "\n" + clue.askAgainSuspect.suspectName + " might have more to say now. Ask " + clue.askAgainSuspect.suspectName + " again!";
        UIManager.Instance.ShowMessage(message);
    }

    // ---------- The suspect checklist (in the notebook, for every mystery) ----------
    // The player marks each suspect: not sure yet, NOT THEM, or MAYBE! A wrong answer or a detective tip crosses
    // someone out by itself, with the reason why they didn't do it.
    public enum SuspectMark { NotSure, NotThem, Maybe }
    readonly Dictionary<string, SuspectMark> suspectMarks = new Dictionary<string, SuspectMark>();
    readonly Dictionary<string, string> clearedBecause = new Dictionary<string, string>();

    // How the player has marked this suspect
    public SuspectMark MarkOf(string suspectName) =>
        suspectMarks.TryGetValue(suspectName, out SuspectMark mark) ? mark : SuspectMark.NotSure;

    // Why this suspect is known to be innocent ("" if the game hasn't cleared them)
    public string ClearedBecause(string suspectName) =>
        clearedBecause.TryGetValue(suspectName, out string reason) ? reason : "";

    // The player clicked a suspect's box: not sure -> NOT THEM -> MAYBE! -> not sure...
    // (someone the game has cleared stays crossed out)
    public void ChangeMark(string suspectName)
    {
        if (ClearedBecause(suspectName) != "") return;
        SuspectMark next = MarkOf(suspectName) == SuspectMark.NotSure ? SuspectMark.NotThem
            : MarkOf(suspectName) == SuspectMark.NotThem ? SuspectMark.Maybe : SuspectMark.NotSure;
        suspectMarks[suspectName] = next;
    }

    // The game knows this suspect is innocent: cross them out, with the reason
    void ClearSuspect(string suspectName, string reason)
    {
        suspectMarks[suspectName] = SuspectMark.NotThem;
        clearedBecause[suspectName] = reason;
    }

    // Why a suspect didn't do it, in the puzzle's own words (or a plain sentence if the puzzle has none)
    string InnocentReason(string suspectName)
    {
        string reason = CurrentPuzzle.WrongTextForChoice(new[] { suspectName });
        return string.IsNullOrEmpty(reason) || reason == CurrentPuzzle.WrongText ? "Not " + suspectName + "!" : reason;
    }

    // ---------- Detective tips (in the notebook, for medium and hard mysteries) ----------
    // Three tips, each one stronger: 1 = how to think about this puzzle (free), 2 and 3 = each clears one more innocent
    // suspect (1 star each). They never name the culprit, so the player still makes the final choice.
    public const int MaxTips = 3;
    const int FreeTips = 1;
    public int TipsUsed { get; private set; }
    int tipsByVideo; // tips that would have cost a star but were given for a video
    readonly List<string> tipsGiven = new List<string>();
    public IReadOnlyList<string> TipsGiven => tipsGiven;

    // True if this puzzle offers detective tips (a medium or hard mystery)
    public bool HasTips => CurrentPuzzle != null && !IsTask && CurrentPuzzle.Difficulty != PuzzleDifficulty.Easy;

    // True if the next tip is still free
    public bool NextTipIsFree => TipsUsed < FreeTips;

    // Give the next tip (and remember it, so the notebook can show it again).
    // free = the player watched a video for it, so it costs no star.
    public void UseNextTip(bool free = false)
    {
        if (!HasTips || TipsUsed >= MaxTips) return;
        if (free && !NextTipIsFree) tipsByVideo++;
        TipsUsed++;
        tipsGiven.Add(TipsUsed == 1 ? ThinkingTip() : ClearOneInnocent());
    }

    // Tip 1: how to think about THIS puzzle (what kind of clues to compare)
    string ThinkingTip()
    {
        string tip = "Read your clues in the notebook again. For each person, ask: could they have done it?";
        if (System.Text.RegularExpressions.Regex.IsMatch(CurrentPuzzle.Story, @"\d:\d\d"))
            tip += " Check the times carefully.";
        foreach (SuspectNPC suspect in Suspects)
            if (suspect.secondLineAfter != null) { tip += " After the right clue, someone will have more to say. Look for the orange ! above them."; break; }
        tip += " Careful: one clue may trick you.";
        if (CurrentPuzzle.AskForSeveralCulprits)
            tip += " And remember: " + CurrentPuzzle.Culprits.Length + " people did this together!";
        return tip;
    }

    // Tips 2 and 3: cross out one more innocent suspect, with the reason they didn't do it
    string ClearOneInnocent()
    {
        foreach (SuspectNPC suspect in Suspects)
        {
            string name = suspect.suspectName;
            if (System.Array.IndexOf(CurrentPuzzle.Culprits, name) >= 0 || ClearedBecause(name) != "") continue;
            string reason = InnocentReason(name);
            ClearSuspect(name, reason);
            return name + " is cleared: " + reason;
        }
        return "Everyone who is still on your checklist did it! Choose them all.";
    }

    // Current stage of the game
    public GameState State { get; private set; } = GameState.ChooseCategory;

    // How many clues have been found so far
    public int CluesFound { get; private set; }

    // True when the mouse cursor is free (Tab pressed) while exploring
    public bool MouseFree { get; private set; }

    // The player may only move/look/interact while exploring with the mouse locked
    public bool CanPlayerAct => State == GameState.Playing && !MouseFree;

    // True once all clues are found (UIManager shows the accuse button). A task puzzle has no answer to give.
    public bool AllCluesFound => !IsTask && CluesFound >= TotalClues;

    // ---------- Task puzzles (like "Put It Back!") ----------
    // True while playing a task puzzle instead of a mystery
    public bool IsTask => CurrentPuzzle != null && CurrentPuzzle.IsTask;

    // Every step of the task, in the order the puzzle added them (the Hints panel lists them)
    readonly List<TaskStep> taskSteps = new List<TaskStep>();
    public IReadOnlyList<TaskStep> TaskSteps => taskSteps;

    // How many steps are done, and how many there are
    public int TaskStepsDone => taskSteps.FindAll(step => step.IsDone).Count;
    public int TotalTaskSteps => taskSteps.Count;

    // A short line shown under the counter, e.g. "Holding: the ladle" ("" = nothing to show)
    public string TaskNote { get; set; } = "";

    // The 3 suspects, filled in by KitchenBuilder (UIManager uses them for buttons and labels)
    public SuspectNPC[] Suspects { get; set; }

    // The player, also filled in by KitchenBuilder (UIManager reads what they are looking at)
    public PlayerController Player { get; set; }

    // The voice clip that is currently playing (so we can stop it)
    AudioSource currentVoice;

    // A separate AudioSource for sound effects like "clue found"
    AudioSource sfxSource;

    // Unity runs this when Play is pressed, before any scene loads: start every game on the
    // category screen (needed when the Editor keeps static values between play sessions)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetChoices()
    {
        chosenCategoryIndex = NoChoice;
        chosenPuzzleIndex = NoChoice;
        practiceChosen = false;
        practiceOfferedNow = false;
    }

    // Awake runs first: set up the singleton and the audio, then show the category screen,
    // the puzzle list, or build the chosen puzzle
    void Awake()
    {
        Instance = this;
        SaveSystem.ApplySaveUpdates(); // move old saved stars if puzzles were added in the middle of a category
        LoadMissingClipsInEditor();

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        gameObject.AddComponent<UIManager>();   // on-screen text and buttons
        gameObject.AddComponent<AmbientSound>(); // background sounds and music

        // On a phone: always sideways, and finger controls (joystick, drag to look, tap to inspect)
        TouchInput.SetUpScreen();
        if (TouchInput.Active) gameObject.AddComponent<TouchControls>();

        ApplyCursor(free: true); // cursor visible so on-screen buttons can be clicked

        // The very first time the game is opened: start with the practice case, which shows how to play
        if (chosenCategoryIndex == NoChoice && !practiceOfferedNow)
        {
            practiceOfferedNow = true;
            if (IsBrandNewPlayer())
            {
                practiceChosen = true;
                chosenCategoryIndex = KitchenIndex();
            }
        }

        // No category picked yet: show the category screen in front of a plain background
        if (chosenCategoryIndex == NoChoice)
        {
            State = GameState.ChooseCategory;
            BuildMenuCamera();
            AmbientSound.Instance.PlayMenuTheme();
            return;
        }

        // Category picked, but no puzzle yet: show its puzzle list
        CurrentCategory = PuzzleLibrary.Categories[chosenCategoryIndex];
        if (chosenPuzzleIndex == NoChoice && !practiceChosen)
        {
            State = GameState.ChoosePuzzle;
            BuildMenuCamera();
            AmbientSound.Instance.PlayMenuTheme();
            return;
        }

        // A puzzle was picked: build it and show its story
        if (practiceChosen)
        {
            // The practice case: in the kitchen, but not one of its puzzles (nothing is saved)
            IsPractice = true;
            PuzzleIndex = NoChoice;
            CurrentPuzzle = new PracticePuzzle();
        }
        else
        {
            PuzzleIndex = chosenPuzzleIndex;
            CurrentPuzzle = CurrentCategory.Puzzles[PuzzleIndex];
            RememberLastPlace(CurrentCategory, PuzzleIndex); // the lists open here next time
        }
        State = GameState.Story;

        CurrentCategory.BuildPlace(this, CurrentPuzzle); // create room, suspects, player and this puzzle's clues
        EasyTapAreas.Apply();                            // small clues get a bigger click area, so they are easy to tap

        // Finishing touches: real textures, reflections, the camera's look, moving leaves and birds, sounds and music
        PlaceFinisher.Finish(this, CurrentCategory);

        // How everyone feels at the start (happy, upset, or a cheeky "who, me?" for the culprit)
        MoodDirector.Begin(this);

        // A case kept from last time for this mystery? (the story screen then offers "Continue my case")
        FindSavedCase();

        // Take a photo of every suspect's face for the "Meet the suspects" cards on the story screen
        Portraits = gameObject.AddComponent<PortraitStudio>();
    }

    // The suspects' face photos for the story screen (null on the menu screens)
    public PortraitStudio Portraits { get; private set; }

    // A separate AudioSource for the suspects' "hello" on the story screen
    AudioSource greetingSource;

    // Play one suspect's greeting (from the "Say hello" button), stopping any other voice first
    public void PlayGreeting(AudioClip clip)
    {
        if (clip == null) return; // no recording: the card still shows the words
        if (currentVoice != null && currentVoice.isPlaying) currentVoice.Stop();
        if (greetingSource == null)
        {
            greetingSource = gameObject.AddComponent<AudioSource>();
            greetingSource.playOnAwake = false;
        }
        greetingSource.Stop();
        greetingSource.clip = clip;
        greetingSource.Play();
        currentVoice = greetingSource; // so starting another voice stops this one
    }

    // A camera that only shows a plain dark colour, used behind the category screen and puzzle list
    // (it also "hears" sounds, so Unity does not warn about a missing audio listener)
    void BuildMenuCamera()
    {
        GameObject camObject = new GameObject("Menu Camera");
        Camera cam = camObject.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = MenuBackgroundColor;
        camObject.AddComponent<AudioListener>();
    }

    // Background colour of the category screen (deep blue, like a night sky)
    static readonly Color MenuBackgroundColor = new Color(0.07f, 0.09f, 0.16f);

    // Called by the category screen: open that category's puzzle list (no reload needed,
    // both screens use the same plain background)
    public void ChooseCategory(int categoryIndex)
    {
        chosenCategoryIndex = categoryIndex;
        CurrentCategory = PuzzleLibrary.Categories[categoryIndex];
        RememberLastPlace(CurrentCategory, NoChoice);
        State = GameState.ChoosePuzzle;
    }

    // ---------- Where the player was last (so the lists open there, and nobody has to scroll down again) ----------
    const string LastCategoryKey = "LastCategory";    // the Id of the last category opened
    const string LastPuzzleKey = "LastPuzzle_";       // + a category's Id: the last puzzle played in it

    static void RememberLastPlace(PuzzleCategory category, int puzzleIndex)
    {
        PlayerPrefs.SetString(LastCategoryKey, category.Id);
        if (puzzleIndex != NoChoice) PlayerPrefs.SetInt(LastPuzzleKey + category.Id, puzzleIndex);
        PlayerPrefs.Save();
    }

    // The last category opened (the first one for a new player)
    public static int LastCategoryIndex =>
        Mathf.Max(0, System.Array.FindIndex(PuzzleLibrary.Categories, c => c.Id == PlayerPrefs.GetString(LastCategoryKey, "")));

    // The last puzzle played in a category (none yet: the next one to solve)
    public static int LastPuzzleIndex(PuzzleCategory category) =>
        Mathf.Clamp(PlayerPrefs.GetInt(LastPuzzleKey + category.Id, category.NextPuzzleIndex), 0, category.Count - 1);

    // Called by the puzzle list (and the Next puzzle button): build that puzzle.
    // Locked puzzles are ignored, so a puzzle can only be played after the one before it is solved.
    public void PlayPuzzle(int puzzleIndex)
    {
        if (!CurrentCategory.IsUnlocked(puzzleIndex)) return;
        practiceChosen = false;
        chosenPuzzleIndex = puzzleIndex;
        ReloadScene();
    }

    // Leave the puzzle and go back to the category's puzzle list (progress and stars stay saved)
    public void BackToPuzzleList()
    {
        if (IsPractice) { LeavePractice(); return; } // the practice case has no puzzle list: back to the mysteries
        SaveCaseForLater(); // the clues found so far are kept, to carry on later
        chosenPuzzleIndex = NoChoice;
        ReloadScene();
    }

    // Go back to the category screen (the progress of every category stays saved)
    public void BackToCategories()
    {
        if (IsPractice) { LeavePractice(); return; }
        chosenCategoryIndex = NoChoice;
        chosenPuzzleIndex = NoChoice;
        CurrentCategory = null;

        // From the puzzle list we only need to change screens; from inside a puzzle the room must go too
        if (State == GameState.ChoosePuzzle) State = GameState.ChooseCategory;
        else { SaveCaseForLater(); ReloadScene(); }
    }

    // True once the player has pressed Start (so re-opening the story shows "Continue", not "Start")
    public bool HasStarted { get; private set; }

    // Called by the Start / Continue button on the story screen
    public void StartGame()
    {
        HasStarted = true;
        if (greetingSource != null) greetingSource.Stop(); // a "hello" from the story screen stops when the game starts
        State = GameState.Playing;
        SetMouseFree(false);
    }

    // Open the story screen again while playing, so the player can re-read it.
    // Clues already found are kept; Continue goes straight back to the kitchen.
    public void ShowStory()
    {
        State = GameState.Story;
        ApplyCursor(free: true); // cursor visible so the Continue button can be clicked
    }

    // Lock (hide) or free (show) the mouse cursor while exploring
    public void SetMouseFree(bool free)
    {
        MouseFree = free;
        ApplyCursor(free);
    }

    // Called by UIManager when the Hints panel is opened. Just looking is free: the hints are covered until
    // the player asks for one (see ShowHint).
    public void OnHintsOpened()
    {
    }

    // Called by SuspectNPC when someone says something: remember it for the notebook (once per line)
    public void RecordStatement(string suspectName, string line)
    {
        string entry = suspectName + ": \"" + line + "\"";
        if (!statements.Contains(entry)) statements.Add(entry);
    }

    // Called by every ClueObject when it is created, so we can count it and show its hint
    public void RegisterClue(ClueObject clue)
    {
        clues.Add(clue);
    }

    // The steps done so far, in the order they were done (a saved task does them again in this order)
    readonly List<TaskStep> stepsDoneInOrder = new List<TaskStep>();

    // Called by a task puzzle for each step the player must do
    public void RegisterTaskStep(TaskStep step)
    {
        taskSteps.Add(step);
    }

    // Called when the player does one step of the task: count it (with the "ding"), and solve the
    // puzzle when it was the last one
    public void OnTaskStepDone(TaskStep step)
    {
        if (step.IsDone || State == GameState.Solved) return;
        step.MarkDone();
        stepsDoneInOrder.Add(step); // kept so a saved task can be done again in the same order
        if (clueFoundClip != null && !Restoring) sfxSource.PlayOneShot(clueFoundClip);
        if (!Restoring) Haptics.Pulse(Haptics.StepDone);
        if (TaskStepsDone >= TotalTaskSteps) CompleteTask();
    }

    // Called when the player makes a mistake in a task (like the wrong spot): each one costs a star, like a wrong answer
    public void OnTaskMistake()
    {
        WrongAnswers++;
        Haptics.Pulse(Haptics.Wrong);
    }

    // Every step is done: the puzzle is solved (saved with its stars, like a mystery)
    void CompleteTask()
    {
        State = GameState.Solved;
        TaskNote = "";
        StarsEarned = StarsStillPossible;
        SaveSystem.MarkSolved(CurrentCategory.Id, PuzzleIndex);
        SaveSystem.SaveStars(CurrentCategory.Id, PuzzleIndex, StarsEarned);
        MoodDirector.Accused(this, CurrentPuzzle.Culprits, true); // the one who made the mess blushes, everyone smiles
        PlayCelebration();
        SetMouseFree(true); // the cursor is needed for the "Next puzzle" button
    }

    // Called by a ClueObject the first time it is inspected
    public void OnClueFound()
    {
        CluesFound = Mathf.Min(CluesFound + 1, TotalClues);
        if (clueFoundClip != null && !Restoring) sfxSource.PlayOneShot(clueFoundClip);
        if (!Restoring) Haptics.Pulse(Haptics.ClueFound); // phones: a short buzz
        MoodDirector.CluesChanged(this); // the culprit gets more and more nervous
    }

    // Play one suspect's voice, stopping whatever voice was playing before
    public void PlayVoice(AudioSource voice)
    {
        if (currentVoice != null && currentVoice.isPlaying) currentVoice.Stop();

        currentVoice = voice;
        if (voice.clip != null) voice.Play(); // some puzzles have text only, no recorded voice
    }

    // Open the answer panel ("Who ate the cake?")
    public void OpenAccusation()
    {
        State = GameState.Accusing;
        ApplyCursor(free: true);
    }

    // Close the panel and go back to exploring
    public void CloseAccusation()
    {
        State = GameState.Playing;
        SetMouseFree(false);
    }

    // The player picked a suspect: returns true if they were right
    public bool Accuse(string suspectName)
    {
        return Accuse(new[] { suspectName });
    }

    // The player picked one or more suspects: right only if they picked exactly everyone who did it
    public bool Accuse(string[] suspectNames)
    {
        bool correct = new HashSet<string>(suspectNames).SetEquals(CurrentPuzzle.Culprits);
        MoodDirector.Accused(this, suspectNames, correct); // hurt faces, or a blushing culprit and happy faces
        if (correct && IsPractice)
        {
            // Practice: nothing to save, and full stars (it was only practice)
            State = GameState.Solved;
            StarsEarned = MaxStars;
            MarkPracticeDone();
            PlayCelebration();
        }
        else if (correct)
        {
            State = GameState.Solved;
            StarsEarned = StarsStillPossible;
            SaveSystem.MarkSolved(CurrentCategory.Id, PuzzleIndex); // saved now, so closing the game keeps it
            ForgetSavedCaseIfThisOne(); // solved: nothing to carry on
            SaveSystem.SaveStars(CurrentCategory.Id, PuzzleIndex, StarsEarned);
            PlayCelebration();
        }
        else
        {
            WrongAnswers++; // each wrong guess costs a star
            Haptics.Pulse(Haptics.Wrong);
            // Anyone picked who didn't do it is crossed out on the checklist, with the reason
            foreach (string name in suspectNames)
                if (System.Array.IndexOf(CurrentPuzzle.Culprits, name) < 0) ClearSuspect(name, InnocentReason(name));
        }
        return correct;
    }

    // Stop any suspect who is still talking, then play the celebration sound
    void PlayCelebration()
    {
        if (currentVoice != null && currentVoice.isPlaying) currentVoice.Stop();
        if (puzzleSolvedClip != null) sfxSource.PlayOneShot(puzzleSolvedClip);
        Haptics.Pulse(Haptics.Solved);
    }

    // Go to the next puzzle in this category (it is unlocked now that this one is solved)
    public void GoToNextPuzzle()
    {
        PlayPuzzle(PuzzleIndex + 1);
    }

    // ==================== Carry on later (mysteries) ====================
    // A phone game is often stopped half way: a call, the battery, going back to the list. So the progress of the
    // mystery being played is kept: the clues found, what people said, the checklist, tips, hints and wrong answers
    // (so the stars stay fair), and where the player stood. Next time that puzzle is opened, the story screen offers
    // "Continue my case" or "Start again". Only the last case is kept. Task puzzles are kept too: each step done is
    // done again quietly (see TaskResume), except a few quick timed games that start fresh.
    const string ResumeKey = "ResumeCase";

    [System.Serializable]
    class SavedCase
    {
        public string categoryId;
        public int puzzleIndex;
        public string puzzleTitle;
        public List<string> clueNames = new List<string>();   // every clue, in order (to check it is the same puzzle)
        public List<int> foundClues = new List<int>();
        public List<string> stepNames = new List<string>();   // task puzzles: every step, in order (to check it is the same puzzle)
        public List<int> doneSteps = new List<int>();         // ...and the steps done, in the order they were done
        public List<int> helpedClues = new List<int>();
        public List<int> helpedSteps = new List<int>();       // task steps that sparkled for a star
        public List<string> statements = new List<string>();
        public bool hintsUsed;
        public List<int> hintsShownFree = new List<int>(); // hints read with a video
        public int helpVideosWatched;                      // so leaving and coming back doesn't give more videos
        public int tipsByVideo;
        public bool answerSeen;                            // "Show answer" was used (then 1 star is left)
        public bool sparkledOnce;
        public int wrongAnswers;
        public int tipsUsed;
        public List<string> tips = new List<string>();
        public List<string> markNames = new List<string>();
        public List<int> markValues = new List<int>();
        public List<string> clearedNames = new List<string>();
        public List<string> clearedReasons = new List<string>();
        public Vector3 playerPosition;
        public float playerYaw;
        public bool hasPlayerPlace;
    }

    // True while a saved case is being put back (no sounds, buzzes or "Oh no!" reactions then)
    public bool Restoring { get; private set; }

    // The saved case for the puzzle on screen (null if there is none)
    SavedCase savedCase;

    // True when the story screen can offer "Continue my case", and how many clues were found then
    public bool CanResume => savedCase != null && !HasStarted;
    public int ResumeCluesFound => savedCase != null ? savedCase.foundClues.Count : 0;
    public int ResumeStepsDone => savedCase != null ? savedCase.doneSteps.Count : 0;

    // True when this puzzle's progress can be kept for later (every mystery; a task only if all its steps can be put back)
    bool? taskCanBeSaved;
    public bool CanBeSavedForLater
    {
        get
        {
            if (IsPractice) return false; // the practice case is short, and never kept
            if (!IsTask) return true;
            if (taskCanBeSaved == null) taskCanBeSaved = TaskResume.CanResume(taskSteps);
            return taskCanBeSaved.Value;
        }
    }

    // The case kept for later, if any: its title and where it is (for the "Continue your case" button on the first screen)
    public static bool TryGetSavedCase(out string title, out int categoryIndex, out int puzzleIndex)
    {
        title = ""; categoryIndex = -1; puzzleIndex = -1;
        SavedCase saved = LoadSavedCase();
        if (saved == null) return false;
        for (int i = 0; i < PuzzleLibrary.Categories.Length; i++)
            if (PuzzleLibrary.Categories[i].Id == saved.categoryId && saved.puzzleIndex < PuzzleLibrary.Categories[i].Count)
            {
                title = saved.puzzleTitle;
                categoryIndex = i;
                puzzleIndex = saved.puzzleIndex;
                return PuzzleLibrary.Categories[i].IsUnlocked(saved.puzzleIndex);
            }
        return false;
    }

    // Open the kept case (from the first screen)
    public void OpenSavedCase(int categoryIndex, int puzzleIndex)
    {
        chosenCategoryIndex = categoryIndex;
        CurrentCategory = PuzzleLibrary.Categories[categoryIndex];
        PlayPuzzle(puzzleIndex);
    }

    static SavedCase LoadSavedCase()
    {
        string json = PlayerPrefs.GetString(ResumeKey, "");
        if (json == "") return null;
        try { return JsonUtility.FromJson<SavedCase>(json); }
        catch (System.Exception) { return null; }
    }

    void ForgetSavedCaseIfThisOne()
    {
        SavedCase saved = LoadSavedCase();
        if (saved != null && saved.categoryId == CurrentCategory.Id && saved.puzzleIndex == PuzzleIndex) ForgetSavedCase();
    }

    static void ForgetSavedCase()
    {
        PlayerPrefs.DeleteKey(ResumeKey);
        PlayerPrefs.Save();
    }

    // After building a puzzle: is there a saved case for exactly this puzzle?
    void FindSavedCase()
    {
        savedCase = null;
        if (CurrentPuzzle == null || !CanBeSavedForLater) return;
        SavedCase saved = LoadSavedCase();
        if (saved == null || saved.categoryId != CurrentCategory.Id || saved.puzzleIndex != PuzzleIndex) return;
        if (saved.clueNames.Count != clues.Count || saved.stepNames.Count != taskSteps.Count) return;
        for (int i = 0; i < clues.Count; i++)
            if (saved.clueNames[i] != clues[i].name) return; // the puzzle has changed since: start fresh
        for (int i = 0; i < taskSteps.Count; i++)
            if (saved.stepNames[i] != taskSteps[i].name) return;
        savedCase = saved;
    }

    // Keep this mystery's progress for later (only once something has happened in it)
    void SaveCaseForLater()
    {
        if (CurrentPuzzle == null || !CanBeSavedForLater || !HasStarted || State == GameState.Solved) return;
        bool somethingDone = CluesFound > 0 || statements.Count > 0 || HintsUsed || WrongAnswers > 0 || TipsUsed > 0 || stepsDoneInOrder.Count > 0
                             || hintsShownFree.Count > 0 || AnswerSeen || sparkledOnce || helpVideosWatched > 0 || helpedSteps.Count > 0;
        if (!somethingDone) return;

        SavedCase saved = new SavedCase
        {
            categoryId = CurrentCategory.Id,
            puzzleIndex = PuzzleIndex,
            puzzleTitle = CurrentPuzzle.Title,
            hintsUsed = HintsUsed,
            helpVideosWatched = helpVideosWatched,
            tipsByVideo = tipsByVideo,
            answerSeen = AnswerSeen,
            sparkledOnce = sparkledOnce,
            wrongAnswers = WrongAnswers,
            tipsUsed = TipsUsed,
        };
        saved.hintsShownFree.AddRange(hintsShownFree);
        for (int i = 0; i < clues.Count; i++)
        {
            saved.clueNames.Add(clues[i].name);
            if (clues[i].IsFound) saved.foundClues.Add(i);
            if (helpedClues.Contains(clues[i])) saved.helpedClues.Add(i);
        }
        foreach (TaskStep step in taskSteps) saved.stepNames.Add(step.name);
        for (int i = 0; i < taskSteps.Count; i++)
            if (helpedSteps.Contains(taskSteps[i])) saved.helpedSteps.Add(i);
        foreach (TaskStep step in stepsDoneInOrder) saved.doneSteps.Add(taskSteps.IndexOf(step));
        saved.statements.AddRange(statements);
        saved.tips.AddRange(tipsGiven);
        foreach (KeyValuePair<string, SuspectMark> mark in suspectMarks) { saved.markNames.Add(mark.Key); saved.markValues.Add((int)mark.Value); }
        foreach (KeyValuePair<string, string> cleared in clearedBecause) { saved.clearedNames.Add(cleared.Key); saved.clearedReasons.Add(cleared.Value); }
        if (Player != null)
        {
            saved.hasPlayerPlace = true;
            saved.playerPosition = Player.transform.position;
            saved.playerYaw = Player.transform.eulerAngles.y;
        }
        PlayerPrefs.SetString(ResumeKey, JsonUtility.ToJson(saved));
        PlayerPrefs.Save();
    }

    // "Continue my case": put everything back as it was, then carry on playing
    public void ContinueSavedCase()
    {
        if (savedCase != null)
        {
            Restoring = true;
            // Each clue is found again in the same order (so anything it changes, like "ask again", happens again)
            foreach (int i in savedCase.foundClues)
                if (i >= 0 && i < clues.Count && !clues[i].IsFound) clues[i].Interact();
            // Each task step is done again, quietly, in the same order (an item goes straight to its place...)
            foreach (int i in savedCase.doneSteps)
            {
                if (i < 0 || i >= taskSteps.Count || taskSteps[i].IsDone) continue;
                TaskResume.RedoFor(taskSteps[i])?.Invoke();
                OnTaskStepDone(taskSteps[i]);
            }
            foreach (int i in savedCase.helpedClues)
                if (i >= 0 && i < clues.Count) helpedClues.Add(clues[i]);
            if (savedCase.helpedSteps != null)
                foreach (int i in savedCase.helpedSteps)
                    if (i >= 0 && i < taskSteps.Count) helpedSteps.Add(taskSteps[i]);
            foreach (string said in savedCase.statements)
                if (!statements.Contains(said)) statements.Add(said);
            HintsUsed = savedCase.hintsUsed;
            if (savedCase.hintsShownFree != null) foreach (int i in savedCase.hintsShownFree) hintsShownFree.Add(i);
            helpVideosWatched = savedCase.helpVideosWatched;
            tipsByVideo = savedCase.tipsByVideo;
            AnswerSeen = savedCase.answerSeen;
            sparkledOnce = savedCase.sparkledOnce;
            WrongAnswers = savedCase.wrongAnswers;
            TipsUsed = savedCase.tipsUsed;
            tipsGiven.AddRange(savedCase.tips);
            for (int i = 0; i < savedCase.markNames.Count && i < savedCase.markValues.Count; i++)
                suspectMarks[savedCase.markNames[i]] = (SuspectMark)savedCase.markValues[i];
            for (int i = 0; i < savedCase.clearedNames.Count && i < savedCase.clearedReasons.Count; i++)
                clearedBecause[savedCase.clearedNames[i]] = savedCase.clearedReasons[i];

            // Who has already been heard (so "ask again" works the same as before)
            if (Suspects != null)
                foreach (SuspectNPC suspect in Suspects)
                {
                    bool first = statements.Contains(suspect.suspectName + ": \"" + suspect.dialogue + "\"");
                    bool second = suspect.secondLine != "" && statements.Contains(suspect.suspectName + ": \"" + suspect.secondLine + "\"");
                    suspect.RestoreHeard(first, second);
                }
            if (savedCase.hasPlayerPlace && Player != null) Player.PlaceAt(savedCase.playerPosition, savedCase.playerYaw);
            MoodDirector.CluesChanged(this);
            UIManager.Instance.NotebookAlreadyRead(this); // no NEW sign for what was already there last time
            Restoring = false;
            UIManager.Instance.ShowMessage(IsTask
                ? "Welcome back, detective! Everything you did is just as you left it."
                : "Welcome back, detective! Your clues and notes are just as you left them.");
        }
        savedCase = null;
        StartGame();
    }

    // "Start again": forget the saved case and play from the beginning
    public void StartCaseAgain()
    {
        savedCase = null;
        ForgetSavedCase();
        StartGame();
    }

    // The phone app goes into the background (a call, the home button) or is closed: keep the case
    void OnApplicationPause(bool paused)
    {
        if (paused) SaveCaseForLater();
    }

    void OnApplicationQuit()
    {
        SaveCaseForLater();
    }

    // Load the scene again (Awake then shows the category screen, the puzzle list or the chosen puzzle).
    // The loading screen covers it while the place is built: "Getting the kitchen ready..."
    void ReloadScene()
    {
        bool puzzleChosen = chosenCategoryIndex != NoChoice && (chosenPuzzleIndex != NoChoice || practiceChosen)
                            && chosenCategoryIndex < PuzzleLibrary.Categories.Length;
        string place = puzzleChosen ? PuzzleLibrary.Categories[chosenCategoryIndex].PlaceName : null;
        LoadingScreen.Load(SceneManager.GetActiveScene().buildIndex, place);
    }

    // Show/hide and lock/unlock the mouse cursor
    void ApplyCursor(bool free)
    {
        if (TouchInput.Active) free = true; // a phone has no cursor to lock (and in the Editor the mouse plays the finger)
        Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = free;
    }

    // Safety net: if a clip slot is empty while testing in the Editor, load it from Assets/Common/Audio
    void LoadMissingClipsInEditor()
    {
#if UNITY_EDITOR
        if (clueFoundClip == null) clueFoundClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Common/Audio/clue_found.wav");
        if (puzzleSolvedClip == null) puzzleSolvedClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Common/Audio/puzzle_solved.wav");
#endif
    }
}
