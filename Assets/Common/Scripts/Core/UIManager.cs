using UnityEngine;

// Draws all on-screen UI using Unity's built-in immediate-mode GUI (OnGUI).
// This needs no Canvas, prefabs or extra packages, which keeps the project simple.
public class UIManager : MonoBehaviour
{
    // A single shared UIManager that any script can reach with UIManager.Instance
    public static UIManager Instance { get; private set; }

    // The controls, shown under every puzzle's story
    const string ControlsText = "WASD = walk    Mouse = look    E / Click = inspect or talk    H = hints    P = read the story again    Tab = free the mouse    Esc = back";

    // Clues do not glow, so the player looks for them. Stuck? H (or the Hints button) shows where to look.
    const KeyCode HintKey = KeyCode.H;

    // Opens the puzzle's story again while playing (and closes it again), in case the player skipped it
    const KeyCode StoryKey = KeyCode.P;

    // Leaves the puzzle (asks "Leave this puzzle?" first); pressing it again keeps playing
    const KeyCode BackKey = KeyCode.Escape;

    // How many seconds a clue / dialogue message stays on screen
    const float MessageDuration = 6f;

    // Name labels are only drawn for suspects closer than this (metres)
    const float LabelMaxDistance = 12f;

    // The message at the bottom of the screen and when it should disappear
    string message = "";
    float messageHideTime;

    // Result text inside the accuse panel ("Not quite!" etc.)
    string accuseResult = "";

    // True while the Hints panel is open
    bool showHints;

    // True while the "Leave this puzzle?" question is on screen (after clicking Back)
    bool confirmLeave;

    // How far the puzzle list is scrolled (only matters when there are many puzzles)
    Vector2 puzzleListScroll;

    // ---------- Colours for the on-screen panels and the crosshair ----------
    static readonly Color PanelColor = new Color(0.1f, 0.12f, 0.2f, 1f);       // solid dark navy (fully opaque)
    static readonly Color PanelBorderColor = new Color(1f, 0.85f, 0.4f, 1f);   // warm gold edge
    static readonly Color CrosshairColor = new Color(1f, 0.15f, 0.1f, 1f);     // bright red fill
    static readonly Color CrosshairOutline = Color.black;                       // thick black edge: shows on light walls,
                                                                                // while the bright fill shows on dark things

    // Bright colours used for blinking (crosshair and the "press Tab" hint)
    static readonly Color BlinkColor = new Color(1f, 0.85f, 0.1f, 1f);         // bright yellow
    static readonly Color HintBlinkColor = new Color(0.95f, 0.45f, 0.1f, 1f);  // bright orange
    const float CrosshairBlinksPerSecond = 2.5f;
    const float HintBlinksPerSecond = 2f;

    // Popup text is this much bigger than the normal on-screen text
    const float PopupTextScale = 1.3f;

    // ---------- Difficulty (magnifying glasses in the story popup) ----------
    const int MaxDifficulty = 3;                                               // most magnifying glasses a puzzle can show
    const int MagnifierTextureSize = 64;                                       // pixels of the drawn magnifier picture
    static readonly Color MagnifierOnColor = new Color(1f, 0.85f, 0.4f, 1f);   // gold: counts toward the difficulty
    static readonly Color MagnifierOffColor = new Color(1f, 1f, 1f, 0.2f);     // faint: the rest, to show the maximum

    // The magnifying glass picture, drawn once in code (Unity's GUI text cannot show emoji like 🔍)
    Texture2D magnifierTexture;

    // ---------- Stars (rewards) ----------
    static readonly Color StarOnColor = new Color(1f, 0.8f, 0.1f, 1f);   // bright gold: stars earned
    static readonly Color StarOffColor = new Color(1f, 1f, 1f, 0.2f);    // faint: stars not earned
    const float StarOuterRadius = 0.48f; // star tips, as a fraction of the picture size
    const float StarInnerRadius = 0.2f;  // the dips between the tips
    const int StarPoints = 5;            // a normal five-pointed star

    // The star picture, also drawn once in code
    Texture2D starTexture;

    // Category cards on the first screen
    const float CardPadding = 16f;   // space between the card's edge and its text (pixels)
    const float CardLineGap = 6f;    // space between the title, description and progress lines (pixels)
    static readonly Color CardColor = new Color(0.17f, 0.22f, 0.36f, 1f);      // a lighter navy than the panel
    static readonly Color CardHoverColor = new Color(0.24f, 0.32f, 0.52f, 1f); // brighter when the mouse is over it

    // Puzzle list rows
    const float PuzzleRowHeight = 0.09f;  // height of one row (fraction of the screen height)
    const float ScrollBarRoom = 24f;      // space kept on the right for the scroll bar (pixels)
    static readonly Color NextRowColor = new Color(0.16f, 0.38f, 0.28f, 1f);   // green: the new puzzle to solve next
    static readonly Color LockedRowColor = new Color(0.12f, 0.13f, 0.18f, 1f); // dark: not unlocked yet

    // Thickness of a panel's border in pixels
    const float PanelBorder = 3f;

    // Crosshair size as a fraction of the screen height, so it stays big on any window size
    const float CrosshairLengthFraction = 0.065f;   // length of each bar
    const float CrosshairThicknessFraction = 0.012f; // thickness of each bar
    const float CrosshairOutlineFraction = 0.005f;   // width of the black edge

    // Smallest crosshair allowed in pixels (for very small windows)
    const float CrosshairMinLength = 40f;
    const float CrosshairMinThickness = 8f;
    const float CrosshairMinOutline = 3f;

    // Text styles, created once inside OnGUI (GUI styles can only be made there)
    GUIStyle bigText, normalText, centerText, labelText;
    GUIStyle popupText, popupCenterText; // bigger text used inside popups
    GUIStyle hintFoundText;              // greyed-out text for hints of clues already found
    GUIStyle cardTitleText, cardDescriptionText, cardProgressText; // text on the category cards
    GUIStyle rowTitleText, rowLockedText, rowLockedCenterText;      // text on the puzzle list rows
    int lastScreenHeight;

    // Awake: register as the shared instance
    void Awake()
    {
        Instance = this;
    }

    // Update runs every frame: keyboard shortcuts for the story and the Hints panel
    void Update()
    {
        GameManager game = GameManager.Instance;
        if (game == null) return;

        // P opens the story again while playing, and P on the story screen goes back to the game
        if (Input.GetKeyDown(StoryKey))
        {
            if (game.State == GameState.Playing) { OpenStory(game); return; }
            if (game.State == GameState.Story && game.HasStarted) { game.StartGame(); return; }
        }

        if (game.State != GameState.Playing) return;

        // Esc asks "Leave this puzzle?", and Esc again answers "No, keep playing"
        if (Input.GetKeyDown(BackKey))
        {
            if (confirmLeave) KeepPlaying(game);
            else AskToLeave(game);
            return;
        }

        // The H key opens and closes it
        if (Input.GetKeyDown(HintKey)) ToggleHints(game);

        // A click anywhere outside the panel (and outside its button) closes it.
        // The same click still works in the game, so the player can read a hint and click straight on the clue.
        if (showHints && Input.GetMouseButtonDown(0) && !IsMouseOverHints(game))
        {
            showHints = false;
        }
    }

    // Show the story screen again (and close the Hints panel so it is not in the way afterwards)
    void OpenStory(GameManager game)
    {
        showHints = false;
        game.ShowStory();
    }

    // True if the mouse cursor is on the Hints panel or the Hints button
    bool IsMouseOverHints(GameManager game)
    {
        // While the mouse is locked, the cursor is hidden in the middle of the screen, so it is never on the panel
        if (!game.MouseFree) return false;

        // Input counts Y from the bottom of the screen, GUI counts it from the top, so flip it
        Vector2 mouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        return HintsPanelRect().Contains(mouse) || HintsButtonRect().Contains(mouse);
    }

    // Where the Hints button is drawn (top-left corner)
    Rect HintsButtonRect()
    {
        return new Rect(Screen.width * 0.13f, Screen.height * 0.02f, Screen.width * 0.13f, Screen.height * 0.06f);
    }

    // Where the Back button is drawn (the very top-left corner)
    Rect BackButtonRect()
    {
        return new Rect(Screen.width * 0.02f, Screen.height * 0.02f, Screen.width * 0.1f, Screen.height * 0.06f);
    }

    // Where the Story button is drawn (top-left, right of the Hints button)
    Rect StoryButtonRect()
    {
        return new Rect(Screen.width * 0.27f, Screen.height * 0.02f, Screen.width * 0.095f, Screen.height * 0.06f);
    }

    // Where the Hints panel is drawn (left side, under the button)
    Rect HintsPanelRect()
    {
        return new Rect(Screen.width * 0.02f, Screen.height * 0.1f, Screen.width * 0.27f, Screen.height * 0.6f);
    }

    // Show a message at the bottom of the screen for a few seconds
    public void ShowMessage(string text)
    {
        message = text;
        messageHideTime = Time.time + MessageDuration;
    }

    // OnGUI is called by Unity every frame (sometimes more) to draw the UI
    void OnGUI()
    {
        GameManager game = GameManager.Instance;
        if (game == null) return;

        CreateStylesIfNeeded();

        switch (game.State)
        {
            case GameState.ChooseCategory:
                DrawCategoryPanel(game);
                break;
            case GameState.ChoosePuzzle:
                DrawPuzzleListPanel(game);
                break;
            case GameState.Story:
                DrawStoryPanel(game);
                break;
            case GameState.Playing:
                DrawNameLabels(game);
                DrawHud(game);
                break;
            case GameState.Accusing:
                DrawNameLabels(game);
                DrawAccusePanel(game);
                break;
            case GameState.Solved:
                DrawSolvedPanel(game);
                break;
        }
    }

    // The first screen: one big card per category. Clicking a card opens its puzzle list.
    void DrawCategoryPanel(GameManager game)
    {
        Rect box = CenteredRect(0.7f, 0.8f);
        DrawPanel(box);
        Rect area = Shrink(box, 25);
        GUILayout.BeginArea(area);
        GUILayout.Label("Choose your mystery", bigText);
        GUILayout.Label("Where do you want to investigate today?", centerText);
        GUILayout.Space(20);

        for (int i = 0; i < PuzzleLibrary.Categories.Length; i++)
        {
            if (DrawCategoryCard(PuzzleLibrary.Categories[i], area.width)) game.ChooseCategory(i);
            GUILayout.Space(12);
        }

        GUILayout.FlexibleSpace();
        GUILayout.Label("More places to investigate are coming soon!", hintFoundText);
        GUILayout.EndArea();
    }

    // One clickable card: title, description and progress. Returns true when it is clicked.
    // The card grows to fit its text, so a long description wraps onto more lines instead of being cut off.
    bool DrawCategoryCard(PuzzleCategory category, float width)
    {
        float textWidth = width - CardPadding * 2f;

        // Work out how tall each piece of text will be at this width (after wrapping)
        GUIContent title = new GUIContent(category.Title);
        GUIContent description = new GUIContent(category.Description);
        GUIContent progress = new GUIContent(CategoryProgressText(category));
        float titleHeight = cardTitleText.CalcHeight(title, textWidth);
        float descriptionHeight = cardDescriptionText.CalcHeight(description, textWidth);
        float progressHeight = cardProgressText.CalcHeight(progress, textWidth);
        float cardHeight = CardPadding * 2f + titleHeight + descriptionHeight + progressHeight + CardLineGap * 2f;

        Rect card = GUILayoutUtility.GetRect(width, cardHeight, GUILayout.Height(cardHeight));

        // Our own solid card (lighter when the mouse is over it), so the text always stands out
        bool mouseOver = card.Contains(Event.current.mousePosition);
        DrawPanel(card, mouseOver ? CardHoverColor : CardColor);

        // The three lines of text, one under the other
        float x = card.x + CardPadding;
        float y = card.y + CardPadding;
        GUI.Label(new Rect(x, y, textWidth, titleHeight), title, cardTitleText);
        DrawStarTotal(category, new Rect(x, y, textWidth, titleHeight));
        y += titleHeight + CardLineGap;
        GUI.Label(new Rect(x, y, textWidth, descriptionHeight), description, cardDescriptionText);
        y += descriptionHeight + CardLineGap;
        GUI.Label(new Rect(x, y, textWidth, progressHeight), progress, cardProgressText);

        // An invisible button over the whole card catches the click
        return GUI.Button(card, GUIContent.none, GUIStyle.none);
    }

    // "Solved 1 of 2 - Next: The Broken Vase" or "All 2 puzzles solved!"
    string CategoryProgressText(PuzzleCategory category)
    {
        if (category.AllSolved) return "All " + category.Count + " puzzles solved!  Click to replay any of them.";
        string next = category.Puzzles[category.SolvedCount].Title;
        return "Solved " + category.SolvedCount + " of " + category.Count + "   -   Next: " + next;
    }

    // The puzzle list of the chosen category: one row per puzzle with its difficulty, best stars
    // and a Play button. Solved puzzles can be replayed; only the next unsolved one is new; later ones are locked.
    void DrawPuzzleListPanel(GameManager game)
    {
        PuzzleCategory category = game.CurrentCategory;
        Rect box = CenteredRect(0.8f, 0.85f);
        DrawPanel(box);
        Rect area = Shrink(box, 25);
        GUILayout.BeginArea(area);
        GUILayout.Label(category.Title, bigText);
        GUILayout.Label("Pick a mystery. Play solved ones again to win more stars!", centerText);
        GUILayout.Space(12);

        // The rows scroll if there are more puzzles than fit on the screen
        puzzleListScroll = GUILayout.BeginScrollView(puzzleListScroll);
        for (int i = 0; i < category.Count; i++)
        {
            DrawPuzzleRow(game, category, i, area.width - ScrollBarRoom);
            GUILayout.Space(8);
        }
        GUILayout.EndScrollView();

        GUILayout.Space(10);
        float buttonHeight = Screen.height * 0.07f;
        if (!category.AllSolved)
        {
            // Quick way to carry on with the next new puzzle
            string next = category.Puzzles[category.NextPuzzleIndex].Title;
            if (GUILayout.Button("Continue: " + next, GUILayout.Height(buttonHeight))) game.PlayPuzzle(category.NextPuzzleIndex);
        }
        BackToCategoriesButton(game, buttonHeight * 0.8f);
        GUILayout.EndArea();
    }

    // One puzzle row:  "1. The Missing Cake   [glasses]   [stars]   [Play again]"
    void DrawPuzzleRow(GameManager game, PuzzleCategory category, int index, float width)
    {
        float rowHeight = Screen.height * PuzzleRowHeight;
        Rect row = GUILayoutUtility.GetRect(width, rowHeight, GUILayout.Width(width), GUILayout.Height(rowHeight));

        bool unlocked = category.IsUnlocked(index);
        bool solved = category.IsSolved(index);
        bool isNext = unlocked && !solved; // the new puzzle waiting to be solved
        DrawPanel(row, !unlocked ? LockedRowColor : (isNext ? NextRowColor : CardColor));

        // Place everything from the right: button, then stars, then magnifying glasses; the title gets the rest
        Rect inside = Shrink(row, 10);
        float icon = inside.height * 0.55f;
        float iconY = inside.center.y - icon / 2f;
        float buttonWidth = inside.width * 0.18f;
        Rect button = new Rect(inside.xMax - buttonWidth, inside.y, buttonWidth, inside.height);
        float starsX = button.x - 20f - icon * GameManager.MaxStars;
        float glassesX = starsX - 25f - icon * MaxDifficulty;
        Rect titleRect = new Rect(inside.x, inside.y, glassesX - 10f - inside.x, inside.height);

        Puzzle puzzle = category.Puzzles[index];
        GUI.Label(titleRect, (index + 1) + ".  " + puzzle.Title, unlocked ? rowTitleText : rowLockedText);

        // Difficulty (magnifying glasses) and best stars, drawn as small pictures
        for (int k = 0; k < MaxDifficulty; k++)
            DrawMagnifier(new Rect(glassesX + k * icon, iconY, icon, icon), k < (int)puzzle.Difficulty);
        int best = SaveSystem.BestStars(category.Id, index);
        for (int k = 0; k < GameManager.MaxStars; k++)
            DrawStar(new Rect(starsX + k * icon, iconY, icon, icon), k < best);

        // Play / Play again, or "Locked" until the puzzle before it is solved
        if (!unlocked) GUI.Label(button, "Locked", rowLockedCenterText);
        else if (GUI.Button(button, solved ? "Play again" : "Play")) game.PlayPuzzle(index);
    }

    // Button that goes back to the category's puzzle list (story and "Case closed!" popups)
    void BackToPuzzleListButton(GameManager game, float height)
    {
        GUILayout.Space(8);
        if (GUILayout.Button("Back to puzzle list", GUILayout.Height(height))) game.BackToPuzzleList();
    }

    // Button that goes back to the category screen (used at the bottom of the puzzle list)
    void BackToCategoriesButton(GameManager game, float height)
    {
        GUILayout.Space(8);
        if (GUILayout.Button("Back to mysteries", GUILayout.Height(height))) game.BackToCategories();
    }

    // Intro story of the current puzzle with a Start button
    void DrawStoryPanel(GameManager game)
    {
        Rect box = CenteredRect(0.75f, 0.85f);
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 25));
        GUILayout.Label(game.CurrentCategory.Title + "   -   " + PuzzleNumberText(game), centerText);
        GUILayout.Label(game.CurrentPuzzle.Title, bigText);
        DrawDifficulty(game.CurrentPuzzle.Difficulty);
        DrawBestStars(game);
        GUILayout.Space(15);
        GUILayout.Label(game.CurrentPuzzle.Story + "\n\n" + ControlsText, popupText);
        GUILayout.FlexibleSpace();
        // First time: "Start". Opened again later with P or the Story button: "Continue" (clues found are kept)
        string startLabel = game.HasStarted ? "Continue (P)" : "Start";
        if (GUILayout.Button(startLabel, GUILayout.Height(Screen.height * 0.07f))) game.StartGame();
        BackToPuzzleListButton(game, Screen.height * 0.05f);
        GUILayout.EndArea();
    }

    // A centred row like "Difficulty: [glass][faint][faint] Easy"
    void DrawDifficulty(PuzzleDifficulty difficulty)
    {
        if (magnifierTexture == null) magnifierTexture = MakeMagnifierTexture();
        float iconSize = Screen.height * 0.045f; // icons grow with the window, like the text

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace(); // pushes the row to the middle
        FixedLabel("Difficulty: ", iconSize);
        for (int i = 1; i <= MaxDifficulty; i++)
        {
            Rect icon = GUILayoutUtility.GetRect(iconSize, iconSize, GUILayout.Width(iconSize), GUILayout.Height(iconSize));
            Color previous = GUI.color;
            GUI.color = i <= (int)difficulty ? MagnifierOnColor : MagnifierOffColor; // tint the white picture
            GUI.DrawTexture(icon, magnifierTexture);
            GUI.color = previous;
        }
        FixedLabel("  " + difficulty, iconSize); // "Easy", "Medium" or "Hard"
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    // A centred row of stars: "earned" gold stars, then faint ones up to 3
    void DrawStarRow(int earned, float iconSize)
    {
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace(); // pushes the row to the middle
        for (int i = 1; i <= GameManager.MaxStars; i++)
        {
            Rect icon = GUILayoutUtility.GetRect(iconSize, iconSize, GUILayout.Width(iconSize), GUILayout.Height(iconSize));
            DrawStar(icon, i <= earned);
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    // One magnifying glass picture, gold if it counts toward the difficulty, faint if not
    void DrawMagnifier(Rect r, bool on)
    {
        if (magnifierTexture == null) magnifierTexture = MakeMagnifierTexture();
        Color previous = GUI.color;
        GUI.color = on ? MagnifierOnColor : MagnifierOffColor; // tint the white picture
        GUI.DrawTexture(r, magnifierTexture);
        GUI.color = previous;
    }

    // One star picture, gold if earned, faint if not
    void DrawStar(Rect r, bool earned)
    {
        if (starTexture == null) starTexture = MakeStarTexture();
        Color previous = GUI.color;
        GUI.color = earned ? StarOnColor : StarOffColor; // tint the white picture
        GUI.DrawTexture(r, starTexture);
        GUI.color = previous;
    }

    // Story popup: the best stars so far (if solved before) and how to earn 3 stars
    void DrawBestStars(GameManager game)
    {
        if (game.BestStars > 0)
        {
            GUILayout.Label("Your best:", centerText);
            DrawStarRow(game.BestStars, Screen.height * 0.04f);
        }
        GUILayout.Label("Earn 3 stars: solve it without hints and without wrong answers!", hintFoundText);
    }

    // The sentence under the stars in the "Case closed!" popup
    string StarsMessage(GameManager game)
    {
        if (game.StarsEarned >= GameManager.MaxStars) return "Perfect detective work! No hints and no wrong answers.";
        return "You earned " + game.StarsEarned + " of " + GameManager.MaxStars + " stars. Play it again without hints or wrong answers to get 3!";
    }

    // Category card: a star and "5 / 9" on the right side of the title line
    void DrawStarTotal(PuzzleCategory category, Rect titleLine)
    {
        string text = category.TotalStars + " / " + category.MaxStars;
        float textWidth = cardTitleText.CalcSize(new GUIContent(text)).x;
        float iconSize = titleLine.height;
        Rect textRect = new Rect(titleLine.xMax - textWidth, titleLine.y, textWidth, titleLine.height);
        Rect iconRect = new Rect(textRect.x - iconSize - 6f, titleLine.y, iconSize, iconSize);
        DrawStar(iconRect, true);
        GUI.Label(textRect, text, cardTitleText);
    }

    // Draw a white five-pointed star into a small texture (white so GUI.color can tint it)
    Texture2D MakeStarTexture()
    {
        int size = MagnifierTextureSize; // same size as the magnifier picture
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);

        // The star's outline: 10 corners, going round, alternating tip (outer) and dip (inner)
        Vector2 centre = new Vector2(size * 0.5f, size * 0.47f);
        Vector2[] corners = new Vector2[StarPoints * 2];
        for (int i = 0; i < corners.Length; i++)
        {
            float radius = (i % 2 == 0 ? StarOuterRadius : StarInnerRadius) * size;
            float angle = Mathf.PI / 2f + i * Mathf.PI / StarPoints; // start with a tip pointing straight up
            corners[i] = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool inside = IsInsideShape(new Vector2(x + 0.5f, y + 0.5f), corners);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, inside ? 1f : 0f));
            }
        }
        texture.Apply(); // send the pixels to the graphics card
        return texture;
    }

    // True if point p is inside the shape whose corners are given in order.
    // It imagines a line going right from p and counts how many edges it crosses: odd = inside.
    static bool IsInsideShape(Vector2 p, Vector2[] corners)
    {
        bool inside = false;
        for (int i = 0, j = corners.Length - 1; i < corners.Length; j = i++)
        {
            Vector2 a = corners[i], b = corners[j];
            bool crossesHeight = (a.y > p.y) != (b.y > p.y);
            if (crossesHeight && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
        }
        return inside;
    }

    // A label exactly as wide as its text (wrapping labels would otherwise stretch across the row)
    void FixedLabel(string text, float height)
    {
        float width = centerText.CalcSize(new GUIContent(text)).x;
        GUILayout.Label(text, centerText, GUILayout.Width(width), GUILayout.Height(height));
    }

    // Draw a white magnifying glass (round frame, see-through glass, handle) into a small texture.
    // It is white so GUI.color can tint it gold or grey.
    Texture2D MakeMagnifierTexture()
    {
        int size = MagnifierTextureSize;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);

        // Shape measurements as fractions of the picture size (texture y goes up from the bottom)
        Vector2 lensCentre = new Vector2(size * 0.4f, size * 0.6f);
        float frameOuter = size * 0.33f;  // outside edge of the round frame
        float frameInner = size * 0.24f;  // inside edge (the glass starts here)
        float handleWidth = size * 0.08f; // half the thickness of the handle
        Vector2 handleStart = lensCentre + new Vector2(1f, -1f).normalized * frameOuter; // where the handle leaves the frame
        Vector2 handleEnd = new Vector2(size * 0.92f, size * 0.08f);                    // bottom-right tip

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                float fromCentre = Vector2.Distance(p, lensCentre);
                float alpha = 0f; // fully see-through unless part of the magnifier

                if (fromCentre <= frameOuter && fromCentre >= frameInner) alpha = 1f;  // the frame
                else if (fromCentre < frameInner) alpha = 0.25f;                      // the glass, lightly visible
                if (DistanceToSegment(p, handleStart, handleEnd) <= handleWidth) alpha = 1f; // the handle

                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        texture.Apply(); // send the pixels to the graphics card
        return texture;
    }

    // Shortest distance from point p to the straight line between a and b (used to draw the handle)
    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude); // how far along the line is closest
        return Vector2.Distance(p, a + ab * t);
    }

    // "Puzzle 2 of 5" style text
    string PuzzleNumberText(GameManager game)
    {
        return "Puzzle " + (game.PuzzleIndex + 1) + " of " + game.CurrentCategory.Count;
    }

    // Everything shown while exploring: counter, crosshair, prompt, message, accuse button
    void DrawHud(GameManager game)
    {
        float w = Screen.width, h = Screen.height;

        // Clue counter at the top, on its own solid panel
        LabelOnPanel(new Rect(w * 0.37f, h * 0.02f, w * 0.26f, h * 0.06f),
            "Clues found: " + game.CluesFound + "/" + game.TotalClues);

        // Is the player looking at something they can inspect or talk to?
        PlayerController player = game.Player;
        bool hasTarget = player != null && player.CurrentTarget != null;

        // Big, bold crosshair in the middle so the player knows where they are aiming.
        // Its fill blinks between bright red and bright yellow so it is always easy to spot. It never changes
        // colour when aiming at a clue, so it cannot give clues away.
        DrawCrosshair(w / 2f, h / 2f, IsBlinkOn(CrosshairBlinksPerSecond) ? CrosshairColor : BlinkColor);

        // "Press E to talk" prompt when looking at a suspect (clues have no prompt of their own)
        string prompt = hasTarget ? PromptFor(player.CurrentTarget) : "";
        if (prompt != "")
        {
            LabelOnPanel(new Rect(w * 0.3f, h * 0.56f, w * 0.4f, h * 0.06f), prompt);
        }

        // Hints button in the top-left corner (click it with the mouse free, or press H)
        DrawHintsButtonAndPanel(game);

        // Story button next to the Hints button, to read the puzzle's story again
        if (GUI.Button(StoryButtonRect(), "Story (P)")) OpenStory(game);

        // Back button in the top-left corner: leave the puzzle and go back to the category screen
        if (GUI.Button(BackButtonRect(), "< Back (Esc)")) AskToLeave(game);
        if (confirmLeave) DrawLeaveQuestion(game);

        // Clue text / dialogue box at the bottom
        if (Time.time < messageHideTime)
        {
            Rect box = new Rect(w * 0.1f, h * 0.74f, w * 0.8f, h * 0.2f);
            DrawPanel(box);
            GUI.Label(Shrink(box, 12), message, popupCenterText);
        }

        // Accuse button once every clue is found
        if (game.AllCluesFound)
        {
            Rect button = new Rect(w - w * 0.27f, h * 0.02f, w * 0.25f, h * 0.08f);
            if (GUI.Button(button, game.CurrentPuzzle.Question)) OpenAccusePanel(game);

            // Blinking hint so the player notices they must press Tab to give their answer
            if (!game.MouseFree)
            {
                Rect hint = new Rect(w - w * 0.32f, h * 0.11f, w * 0.3f, h * 0.07f);
                Color hintColor = IsBlinkOn(HintBlinksPerSecond) ? HintBlinkColor : PanelColor;
                LabelOnPanel(hint, "Press TAB to give answer", hintColor);
            }
        }
        else if (game.MouseFree)
        {
            LabelOnPanel(new Rect(w * 0.3f, h * 0.09f, w * 0.4f, h * 0.05f), "Mouse free - press Tab to keep exploring");
        }
    }

    // Show the "Leave this puzzle?" box, with the mouse free so its buttons can be clicked
    void AskToLeave(GameManager game)
    {
        showHints = false;
        confirmLeave = true;
        game.SetMouseFree(true);
    }

    // Close the "Leave this puzzle?" box and go straight back to walking around
    void KeepPlaying(GameManager game)
    {
        confirmLeave = false;
        game.SetMouseFree(false);
    }

    // Small "Leave this puzzle?" box, so a mis-click on Back does not throw away the clues found so far.
    // (The mouse is always freed when it opens, by the Back button or the Esc key.)
    void DrawLeaveQuestion(GameManager game)
    {
        // If the player pressed Tab to lock the mouse again, they chose to keep playing
        if (!game.MouseFree) { confirmLeave = false; return; }

        Rect box = CenteredRect(0.45f, 0.32f);
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 20));
        GUILayout.Label("Leave this puzzle?", popupCenterText);
        GUILayout.Label("You will go back to the puzzle list. Clues found in this puzzle will be lost; solved puzzles and stars stay saved.", centerText);
        GUILayout.FlexibleSpace();

        float buttonHeight = Screen.height * 0.06f;
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Yes, leave", GUILayout.Height(buttonHeight))) game.BackToPuzzleList();
        GUILayout.Space(15);
        if (GUILayout.Button("No, keep playing (Esc)", GUILayout.Height(buttonHeight))) KeepPlaying(game);
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }

    // The prompt to show for what the player is looking at. A clue worn by a suspect
    // (like cake on Meera's hoodie) shows that suspect's normal "talk" prompt, so the
    // prompt does not change and give the clue away.
    string PromptFor(Interactable target)
    {
        if (!string.IsNullOrEmpty(target.promptText)) return target.promptText;
        SuspectNPC owner = target.GetComponentInParent<SuspectNPC>();
        return owner != null ? owner.promptText : "";
    }

    // The "Hints" button and, when open, the panel listing one hint per clue.
    // The panel sits on the left so the player can keep it open while they walk and search.
    void DrawHintsButtonAndPanel(GameManager game)
    {
        if (GUI.Button(HintsButtonRect(), showHints ? "Hide hints (H)" : "Hints (H)")) ToggleHints(game);
        if (!showHints) return;

        Rect box = HintsPanelRect();
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 15));
        GUILayout.Label("Hints", centerText);
        GUILayout.Label("Hints used: you can now earn up to " + game.StarsStillPossible + " stars.", hintFoundText);
        GUILayout.Space(8);

        // One hint per clue, numbered in the order the puzzle added them.
        // Found clues are marked and greyed out, so the player knows what is left to find.
        for (int i = 0; i < game.Clues.Count; i++)
        {
            ClueObject clue = game.Clues[i];
            GUIStyle style = clue.IsFound ? hintFoundText : normalText;
            string status = clue.IsFound ? "  (found)" : "";
            GUILayout.Label((i + 1) + ". " + clue.hintText + status, style);
            GUILayout.Space(6);
        }

        GUILayout.FlexibleSpace();
        GUILayout.Label("Read a hint, then find it and click on it! Click anywhere else to close.", hintFoundText);
        GUILayout.EndArea();
    }

    // Open or close the Hints panel. Opening it counts as using hints (costs 1 star).
    void ToggleHints(GameManager game)
    {
        showHints = !showHints;
        if (showHints) game.OnHintsOpened();
    }

    // Opens the accuse panel and clears the old result text
    // (used by the answer button, and by PlayerController when Tab is pressed after finding every clue)
    public void OpenAccusePanel(GameManager game)
    {
        accuseResult = "";
        showHints = false;
        game.OpenAccusation();
    }

    // Panel with one button per suspect
    void DrawAccusePanel(GameManager game)
    {
        Rect box = CenteredRect(0.55f, 0.7f);
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 25));
        GUILayout.Label(game.CurrentPuzzle.Question, bigText);
        GUILayout.Space(10);

        float buttonHeight = Screen.height * 0.07f;
        foreach (SuspectNPC suspect in game.Suspects)
        {
            if (GUILayout.Button(suspect.suspectName, GUILayout.Height(buttonHeight)))
            {
                bool correct = game.Accuse(suspect.suspectName);
                accuseResult = correct ? "" : game.CurrentPuzzle.WrongTextFor(suspect.suspectName);
            }
        }

        GUILayout.Space(10);
        GUILayout.Label(accuseResult, popupCenterText);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Back to the kitchen", GUILayout.Height(buttonHeight * 0.8f))) game.CloseAccusation();
        GUILayout.EndArea();
    }

    // "You solved it" panel, with a button to the next puzzle (or to play everything again)
    void DrawSolvedPanel(GameManager game)
    {
        Rect box = CenteredRect(0.7f, 0.85f);
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 25));
        GUILayout.Label("Case closed!", bigText);
        DrawStarRow(game.StarsEarned, Screen.height * 0.07f); // big stars: what the player earned
        GUILayout.Label(StarsMessage(game), centerText);
        GUILayout.Space(10);
        GUILayout.Label(game.CurrentPuzzle.SolvedText, popupText);
        GUILayout.FlexibleSpace();

        float buttonHeight = Screen.height * 0.07f;
        if (game.HasNextPuzzle)
        {
            GUILayout.Label("Your progress is saved.", centerText);
            if (GUILayout.Button("Next puzzle", GUILayout.Height(buttonHeight))) game.GoToNextPuzzle();
        }
        else
        {
            GUILayout.Label("That was the last puzzle here - you solved them all! New mysteries are coming soon.", centerText);
        }
        BackToPuzzleListButton(game, buttonHeight * 0.8f);
        GUILayout.EndArea();
    }

    // Floating name labels above each suspect's head
    void DrawNameLabels(GameManager game)
    {
        Camera cam = Camera.main;
        if (cam == null || game.Suspects == null) return;

        foreach (SuspectNPC suspect in game.Suspects)
        {
            Vector3 worldPos = suspect.transform.position + Vector3.up * suspect.labelHeight;
            Vector3 screenPos = cam.WorldToScreenPoint(worldPos);

            // Skip labels that are behind the camera or too far away
            if (screenPos.z <= 0f || screenPos.z > LabelMaxDistance) continue;

            // GUI's Y axis goes down, the screen's goes up, so flip it
            Rect rect = new Rect(screenPos.x - 100, Screen.height - screenPos.y - 20, 200, 40);
            // Dark backing sized to fit the name (plus a little padding)
            Vector2 textSize = labelText.CalcSize(new GUIContent(suspect.suspectName));
            Rect backing = new Rect(screenPos.x - textSize.x / 2f - 8f, rect.center.y - textSize.y / 2f - 2f, textSize.x + 16f, textSize.y + 4f);
            DrawSolidRect(backing, PanelColor);
            GUI.Label(rect, suspect.suspectName, labelText);
        }
    }

    // Build text styles; rebuilt if the window size changes so text scales with the screen
    void CreateStylesIfNeeded()
    {
        if (bigText != null && lastScreenHeight == Screen.height) return;
        lastScreenHeight = Screen.height;

        int baseSize = Mathf.Max(14, Screen.height / 32); // text size grows with the window

        normalText = new GUIStyle(GUI.skin.label) { fontSize = baseSize, wordWrap = true };
        normalText.normal.textColor = Color.white; // white text on the dark panels
        centerText = new GUIStyle(normalText) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        bigText = new GUIStyle(centerText) { fontSize = baseSize * 2 };
        labelText = new GUIStyle(centerText);
        labelText.normal.textColor = Color.yellow;

        // Bigger text for popups (story, messages, results)
        int popupSize = Mathf.RoundToInt(baseSize * PopupTextScale);
        popupText = new GUIStyle(normalText) { fontSize = popupSize };
        popupCenterText = new GUIStyle(centerText) { fontSize = popupSize };

        // Category card text: a big yellow title, a bright description and a light-green progress line
        cardTitleText = new GUIStyle(popupText) { fontStyle = FontStyle.Bold };
        cardTitleText.normal.textColor = Color.yellow;
        cardDescriptionText = new GUIStyle(normalText) { fontSize = popupSize }; // same big size as popup text
        cardDescriptionText.normal.textColor = new Color(0.95f, 0.95f, 0.95f);  // bright white on the navy card
        cardProgressText = new GUIStyle(normalText) { fontStyle = FontStyle.Bold };

        // Puzzle list text: white bold titles, greyed out when locked
        rowTitleText = new GUIStyle(popupText) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold, wordWrap = false, clipping = TextClipping.Clip };
        rowLockedText = new GUIStyle(rowTitleText);
        rowLockedText.normal.textColor = new Color(0.55f, 0.57f, 0.63f);
        rowLockedCenterText = new GUIStyle(rowLockedText) { alignment = TextAnchor.MiddleCenter };
        cardProgressText.normal.textColor = new Color(0.6f, 0.95f, 0.6f);

        // Grey text for finished hints
        hintFoundText = new GUIStyle(normalText);
        hintFoundText.normal.textColor = new Color(0.65f, 0.68f, 0.75f);

        GUI.skin.button.fontSize = baseSize; // bigger button text too
    }

    // A solid (not see-through) dark panel with a gold border, so text on it is always readable
    void DrawPanel(Rect r)
    {
        DrawPanel(r, PanelColor);
    }

    // Same panel, but with a chosen inside colour (used for the blinking hint)
    void DrawPanel(Rect r, Color inside)
    {
        DrawSolidRect(r, PanelBorderColor);                       // border first...
        DrawSolidRect(Shrink(r, PanelBorder), inside);            // ...then the inside on top
    }

    // Returns true for the first half of each blink and false for the second half,
    // so anything drawn with it switches on and off "blinksPerSecond" times a second
    bool IsBlinkOn(float blinksPerSecond)
    {
        return Mathf.Repeat(Time.time * blinksPerSecond, 1f) < 0.5f;
    }

    // A small solid panel with centred text on it
    void LabelOnPanel(Rect r, string text)
    {
        LabelOnPanel(r, text, PanelColor);
    }

    // Same, but with a chosen panel colour
    void LabelOnPanel(Rect r, string text, Color panelColor)
    {
        DrawPanel(r, panelColor);
        GUI.Label(r, text, centerText);
    }

    // A bold "+" crosshair: a thick black outline drawn first, the coloured bars on top,
    // and a small black dot in the middle that marks exactly where the player is aiming
    void DrawCrosshair(float x, float y, Color color)
    {
        float h = Screen.height;
        float length = Mathf.Max(CrosshairMinLength, h * CrosshairLengthFraction);
        float thickness = Mathf.Max(CrosshairMinThickness, h * CrosshairThicknessFraction);
        float outline = Mathf.Max(CrosshairMinOutline, h * CrosshairOutlineFraction);

        DrawCross(x, y, length + outline * 2f, thickness + outline * 2f, CrosshairOutline); // black edge
        DrawCross(x, y, length, thickness, color);                                          // coloured bars

        float dot = thickness * 0.5f; // centre dot, half as wide as a bar
        DrawSolidRect(new Rect(x - dot / 2f, y - dot / 2f, dot, dot), CrosshairOutline);
    }

    // Two crossing bars centred on (x, y)
    void DrawCross(float x, float y, float length, float thickness, Color color)
    {
        DrawSolidRect(new Rect(x - length / 2f, y - thickness / 2f, length, thickness), color); // horizontal bar
        DrawSolidRect(new Rect(x - thickness / 2f, y - length / 2f, thickness, length), color); // vertical bar
    }

    // Fill a rectangle with one solid colour (tints Unity's built-in white texture)
    void DrawSolidRect(Rect r, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = previous; // put the colour back so other UI is not tinted
    }

    // A rectangle in the middle of the screen, sized as a fraction of the screen
    Rect CenteredRect(float widthFraction, float heightFraction)
    {
        float w = Screen.width * widthFraction, h = Screen.height * heightFraction;
        return new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h);
    }

    // Shrink a rectangle by some padding on every side
    Rect Shrink(Rect r, float padding)
    {
        return new Rect(r.x + padding, r.y + padding, r.width - padding * 2, r.height - padding * 2);
    }
}
