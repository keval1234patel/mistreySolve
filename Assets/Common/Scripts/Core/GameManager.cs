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

    // The category picked by the player (null on the category screen)
    public PuzzleCategory CurrentCategory { get; private set; }

    // The puzzle being played right now, and its position in the category (0 = first)
    public Puzzle CurrentPuzzle { get; private set; }
    public int PuzzleIndex { get; private set; }

    // True if the category has another puzzle after this one
    public bool HasNextPuzzle => PuzzleIndex + 1 < CurrentCategory.Count;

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
    // 3 stars = no hints and no wrong answers. Using hints costs 1 star, and so does each wrong answer.
    // Solving a puzzle always earns at least 1 star.
    public const int MaxStars = 3;
    const int LeastStars = 1;

    // True once the player has opened the Hints panel in this puzzle
    public bool HintsUsed { get; private set; }

    // How many times the player picked the wrong suspect in this puzzle
    public int WrongAnswers { get; private set; }

    // Stars earned when this puzzle was solved (0 until it is solved)
    public int StarsEarned { get; private set; }

    // The best stars ever earned on this puzzle, from the save (0 = never solved)
    public int BestStars => SaveSystem.BestStars(CurrentCategory.Id, PuzzleIndex);

    // Stars the player can still get if they solve it right now (shown in the Hints panel)
    public int StarsStillPossible => Mathf.Max(LeastStars, MaxStars - (HintsUsed ? 1 : 0) - WrongAnswers);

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

        ApplyCursor(free: true); // cursor visible so on-screen buttons can be clicked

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
        if (chosenPuzzleIndex == NoChoice)
        {
            State = GameState.ChoosePuzzle;
            BuildMenuCamera();
            AmbientSound.Instance.PlayMenuTheme();
            return;
        }

        // A puzzle was picked: build it and show its story
        PuzzleIndex = chosenPuzzleIndex;
        CurrentPuzzle = CurrentCategory.Puzzles[PuzzleIndex];
        State = GameState.Story;

        CurrentCategory.BuildPlace(this, CurrentPuzzle); // create room, suspects, player and this puzzle's clues

        // Finishing touches: real textures, reflections, the camera's look, moving leaves and birds, sounds and music
        PlaceFinisher.Finish(this, CurrentCategory);

        // How everyone feels at the start (happy, upset, or a cheeky "who, me?" for the culprit)
        MoodDirector.Begin(this);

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
        State = GameState.ChoosePuzzle;
    }

    // Called by the puzzle list (and the Next puzzle button): build that puzzle.
    // Locked puzzles are ignored, so a puzzle can only be played after the one before it is solved.
    public void PlayPuzzle(int puzzleIndex)
    {
        if (!CurrentCategory.IsUnlocked(puzzleIndex)) return;
        chosenPuzzleIndex = puzzleIndex;
        ReloadScene();
    }

    // Leave the puzzle and go back to the category's puzzle list (progress and stars stay saved)
    public void BackToPuzzleList()
    {
        chosenPuzzleIndex = NoChoice;
        ReloadScene();
    }

    // Go back to the category screen (the progress of every category stays saved)
    public void BackToCategories()
    {
        chosenCategoryIndex = NoChoice;
        chosenPuzzleIndex = NoChoice;
        CurrentCategory = null;

        // From the puzzle list we only need to change screens; from inside a puzzle the room must go too
        if (State == GameState.ChoosePuzzle) State = GameState.ChooseCategory;
        else ReloadScene();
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

    // Called by UIManager when the Hints panel is opened (costs 1 star, however many times it is opened)
    public void OnHintsOpened()
    {
        HintsUsed = true;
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
        if (clueFoundClip != null) sfxSource.PlayOneShot(clueFoundClip);
        if (TaskStepsDone >= TotalTaskSteps) CompleteTask();
    }

    // Called when the player makes a mistake in a task (like the wrong spot): each one costs a star, like a wrong answer
    public void OnTaskMistake()
    {
        WrongAnswers++;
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
        if (clueFoundClip != null) sfxSource.PlayOneShot(clueFoundClip);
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
        if (correct)
        {
            State = GameState.Solved;
            StarsEarned = StarsStillPossible;
            SaveSystem.MarkSolved(CurrentCategory.Id, PuzzleIndex); // saved now, so closing the game keeps it
            SaveSystem.SaveStars(CurrentCategory.Id, PuzzleIndex, StarsEarned);
            PlayCelebration();
        }
        else
        {
            WrongAnswers++; // each wrong guess costs a star
        }
        return correct;
    }

    // Stop any suspect who is still talking, then play the celebration sound
    void PlayCelebration()
    {
        if (currentVoice != null && currentVoice.isPlaying) currentVoice.Stop();
        if (puzzleSolvedClip != null) sfxSource.PlayOneShot(puzzleSolvedClip);
    }

    // Go to the next puzzle in this category (it is unlocked now that this one is solved)
    public void GoToNextPuzzle()
    {
        PlayPuzzle(PuzzleIndex + 1);
    }

    // Load the scene again (Awake then shows the category screen, the puzzle list or the chosen puzzle)
    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Show/hide and lock/unlock the mouse cursor
    void ApplyCursor(bool free)
    {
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
