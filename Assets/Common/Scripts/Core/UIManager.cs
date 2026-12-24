using System.Collections.Generic;
using UnityEngine;

// Draws all on-screen UI using Unity's built-in immediate-mode GUI (OnGUI).
// This needs no Canvas, prefabs or extra packages, which keeps the project simple.
public class UIManager : MonoBehaviour
{
    // A single shared UIManager that any script can reach with UIManager.Instance
    public static UIManager Instance { get; private set; }

    // The controls, shown under every puzzle's story
    static string ControlsText => Touch
        ? "Left thumb = walk (a joystick appears under it)    Drag = look around    Tap = inspect or talk    Buttons at the top = hints, story and notebook"
        : "WASD = walk    Mouse = look    E / Click = inspect or talk    H = hints    N = notebook    P = read the story again    Tab = free the mouse    M = music on/off    Esc = back";

    // Clues do not glow, so the player looks for them. Stuck? H (or the Hints button) shows where to look.
    const KeyCode HintKey = KeyCode.H;

    // Opens / closes the detective notebook (every clue found and everything the suspects said)
    const KeyCode NotebookKey = KeyCode.N;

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

    // Who is talking (their face photo is shown next to their words), or null for a clue or a tip
    SuspectNPC messageSpeaker;

    // Everything (what people say, clues and tips) appears all at once, so it can be read straight away.
    // What people say stays on screen a little longer when it is long: this many letters of extra reading time per second.
    const float ReadingLettersPerSecond = 55f;

    // ---------- The friendly font and the "CASE CLOSED" stamp ----------
    Font gameFont;                                       // Fredoka (Common/Resources/Fonts), rounded and easy to read
    GUIStyle messageText;
    GUIStyle wrapButton;                                 // a button whose long words wrap onto a second line
    GUIStyle markButton;                                 // the box next to each name on the suspect checklist
    float markButtonWidth;                               // wide enough for its longest word ("X  NOT THEM")                                // the message text (it can hide the letters not typed yet)
    GUIStyle stampText;                                  // the big red letters of the stamp
    GameState lastState;                                 // so we know the moment a puzzle is solved
    float solvedTime;                                    // when the puzzle was solved (the stamp lands just after)
    const float StampDelay = 0.25f;                      // seconds before the stamp comes down
    const float StampLandSeconds = 0.3f;                 // how long it takes to come down
    const float StampStartSize = 2.4f;                   // it starts this much bigger, as if lifted off the page
    const float StampTilt = -12f;                        // degrees it is tilted, like a real rubber stamp
    static readonly Color StampRed = new Color(0.85f, 0.12f, 0.12f, 1f);

    // Result text inside the accuse panel ("Not quite!" etc.)
    string accuseResult = "";

    // True while the Hints panel is open, and how far it is scrolled
    bool showHints;
    Vector2 hintsScroll;

    // True while the "Leave this puzzle?" question is on screen (after clicking Back)
    bool confirmLeave;

    // True while the detective notebook is open, and how far it is scrolled
    bool showNotebook;
    Vector2 notebookScroll;

    // Suspects ticked in the answer panel of a puzzle with several culprits
    readonly List<string> pickedSuspects = new List<string>();

    // How far the puzzle list is scrolled (only matters when there are many puzzles)
    Vector2 puzzleListScroll;

    // How far the open popup is scrolled, and which screen it belongs to
    // (a new screen starts scrolled to the top)
    Vector2 popupScroll;
    GameState popupScrollState;
    bool popupScrollLeaveBox;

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
    GUIStyle markerText; // the "?" on the "ask again" marker above a suspect
    GUIStyle nameTagText; // the names floating above people's heads
    GUIStyle popupText, popupCenterText; // bigger text used inside popups
    GUIStyle hintFoundText;              // greyed-out text for hints of clues already found
    GUIStyle checklistName, checklistNameDone; // a suspect's name in the notebook checklist, centred beside its box
    GUIStyle cardTitleText, cardDescriptionText, cardProgressText; // text on the category cards
    GUIStyle rowTitleText, rowLockedText, rowLockedCenterText;      // text on the puzzle list rows
    GUIStyle rowTitleWrapText, rowLockedWrapText;                   // the same, for titles that need two lines
    GUIStyle inlineText;    // one-line bold text used inside rows of icons (never wraps)
    GUIStyle topBarButton;  // the Back / Hints / Story buttons in the top-left corner
    GUIStyle nicknameField; // the box where the detective nickname is typed
    GUIStyle nicknameInfoText; // the centred explanation above it

    // ---------- Detective nickname (asked once, on the first screen) ----------
    bool changingNickname;           // true after "Change name" is clicked on the first screen
    string nicknameDraft = "";        // what is typed in the box so far
    bool nicknameBoxNeedsFocus = true; // put the typing cursor in the box when it appears (ready to type)
    const string NicknameFieldName = "NicknameField";
    bool nicknameBoxTapped;      // the box was tapped, so the phone's keyboard is open (see NicknameKeyboardShowing)
    bool nicknameKeyboardWasUp;  // the keyboard was open last frame (to scroll to the box once when it opens)
    TextEditor nicknameEditor;   // Unity's editor for the name box: it holds the phone keyboard it opened (closed in FinishNickname)

    // True while the nickname box is on screen, so typed letters are not taken as shortcuts (like M for music)
    public static bool TypingName { get; private set; }

    // Extra width given to one-line labels, so rounding never cuts off the last letter (pixels)
    const float InlineTextPadding = 6f;
    int lastScreenHeight;

    // Awake: register as the shared instance
    void Awake()
    {
        Instance = this;
    }

    // Start: the finger controls ask us which parts of the screen are buttons (a finger there is not for walking)
    void Start()
    {
        if (TouchControls.Instance != null) TouchControls.Instance.IsOnButton = IsOnButton;
    }

    // ==================== Phones and tablets ====================
    // True when the game is played with fingers (see TouchInput)
    static bool Touch => TouchInput.Active;

    // The smallest height of anything a finger must hit: about 9 mm on the real screen, so a child's finger
    // can tap it easily (but never more than 13% of the screen's height, on very small phones)
    float TapHeight
    {
        get
        {
            float nineMillimetres = Screen.dpi > 0f ? Screen.dpi * 0.36f : Screen.height * 0.1f;
            return Mathf.Clamp(nineMillimetres, Screen.height * 0.09f, Screen.height * 0.13f);
        }
    }

    // A button's height: the usual part of the screen, but on a phone never smaller than TapHeight
    float ButtonHeight(float screenFraction)
    {
        float usual = Screen.height * screenFraction;
        return Touch ? Mathf.Max(usual, TapHeight) : usual;
    }

    // ---------- A group of buttons laid out side by side ----------
    // One button of a DrawButtonGroup: its words, what it does, and its look (null = the normal button)
    struct GroupButton
    {
        public string label;
        public System.Action onClick;
        public GUIStyle style;
        public GroupButton(string label, System.Action onClick, GUIStyle style = null)
        { this.label = label; this.onClick = onClick; this.style = style; }
    }

    const float GroupButtonGap = 10f;      // space between two buttons (pixels)
    const float GroupButtonPadding = 30f;  // room left round a button's words so they never touch its edges

    // Draws buttons in one row when all their words fit, otherwise in rows of two (4 buttons make a 2 x 2 grid),
    // otherwise one under another. Held upright (portrait) there are never more than two in a row.
    // A long label may wrap onto two lines (when the button is tall enough) so the buttons can stay side by side.
    // Every button keeps its full words, at the normal size: nothing is shrunk or cut off.
    void DrawButtonGroup(float width, float height, params GroupButton[] buttons)
    {
        int count = buttons.Length;
        if (count == 0) return;

        // How wide each button needs to be: words on one line, and words on two lines
        float[] oneLine = new float[count], twoLines = new float[count];
        for (int i = 0; i < count; i++)
        {
            GUIStyle style = buttons[i].style ?? GUI.skin.button;
            oneLine[i] = style.CalcSize(new GUIContent(buttons[i].label)).x + GroupButtonPadding;
            twoLines[i] = oneLine[i];
            bool roomForTwoLines = style.lineHeight * 2f + style.padding.vertical <= height;
            if (roomForTwoLines && buttons[i].label.Contains(" "))
            {
                // Half the words on each line, but never narrower than the longest single word
                float longestWord = 0f;
                foreach (string word in buttons[i].label.Split(' '))
                    longestWord = Mathf.Max(longestWord, style.CalcSize(new GUIContent(word)).x);
                twoLines[i] = Mathf.Min(oneLine[i], Mathf.Max(longestWord, (oneLine[i] - GroupButtonPadding) * 0.6f) + GroupButtonPadding);
            }
        }

        // Try everything in one row, then rows of two, then one per row; at each step one line first, then two
        int perRow = Screen.width >= Screen.height ? count : Mathf.Min(count, 2);
        float[] needed = oneLine;
        while (perRow > 1)
        {
            if (RowsFit(oneLine, perRow, width)) { needed = oneLine; break; }
            if (RowsFit(twoLines, perRow, width)) { needed = twoLines; break; }
            perRow = perRow > 2 ? 2 : 1;
        }
        if (perRow == 1) needed = oneLine;

        for (int start = 0; start < count; start += perRow)
        {
            int inRow = Mathf.Min(perRow, count - start);
            float used = GroupButtonGap * (inRow - 1);
            for (int i = start; i < start + inRow; i++) used += needed[i];
            float extra = Mathf.Max(0f, width - used) / inRow; // spare room is shared out equally

            if (start > 0) GUILayout.Space(GroupButtonGap);
            GUILayout.BeginHorizontal();
            for (int i = start; i < start + inRow; i++)
            {
                if (i > start) GUILayout.Space(GroupButtonGap);
                float buttonWidth = inRow == 1 ? width : Mathf.Floor(needed[i] + extra);
                GUIStyle style = WrappingCopy(buttons[i].style ?? GUI.skin.button); // wraps only if the words need it
                if (GUILayout.Button(buttons[i].label, style, GUILayout.Width(buttonWidth), GUILayout.Height(height)))
                    buttons[i].onClick?.Invoke();
            }
            GUILayout.EndHorizontal();
        }
    }

    // A copy of a button style whose words wrap onto a new line, made once and kept
    readonly Dictionary<GUIStyle, GUIStyle> wrappingStyles = new Dictionary<GUIStyle, GUIStyle>();
    GUIStyle WrappingCopy(GUIStyle style)
    {
        if (style.wordWrap) return style;
        if (!wrappingStyles.TryGetValue(style, out GUIStyle copy) || copy.fontSize != style.fontSize)
        {
            copy = new GUIStyle(style) { wordWrap = true };
            wrappingStyles[style] = copy;
        }
        return copy;
    }

    // True when every row of 'perRow' buttons fits inside 'width'
    static bool RowsFit(float[] needed, int perRow, float width)
    {
        for (int start = 0; start < needed.Length; start += perRow)
        {
            int inRow = Mathf.Min(perRow, needed.Length - start);
            float used = GroupButtonGap * (inRow - 1);
            for (int i = start; i < start + inRow; i++) used += needed[i];
            if (used > width) return false;
        }
        return true;
    }

    // Extra height for buttons laid out by GUILayout (wrapping buttons in the notebook and the Hints panel)
    GUILayoutOption[] TapSize() => Touch ? new[] { GUILayout.MinHeight(TapHeight) } : new GUILayoutOption[0];

    // ---------- Safe area: keep everything away from the notch and the rounded corners ----------
    // The whole UI is drawn a little smaller and moved inside Screen.safeArea (on a computer nothing changes).
    float guiScale = 1f;
    Vector2 guiOffset; // where the UI's top-left corner is on the screen (pixels, from the top-left)

    void UpdateSafeArea()
    {
        guiScale = 1f;
        guiOffset = Vector2.zero;
        if (!Touch) return;
        Rect safe = Screen.safeArea;
        if (safe.width <= 0f || safe.height <= 0f) return;
        guiScale = Mathf.Min(1f, safe.width / Screen.width, safe.height / Screen.height);
        guiOffset = new Vector2(safe.xMin + (safe.width - Screen.width * guiScale) / 2f,
                                (Screen.height - safe.yMax) + (safe.height - Screen.height * guiScale) / 2f);
    }

    // A point on the screen (pixels, from the bottom-left, like Input.mousePosition) in the UI's own coordinates
    Vector2 ScreenToGui(Vector2 screenPoint)
    {
        Vector2 fromTop = new Vector2(screenPoint.x, Screen.height - screenPoint.y);
        return (fromTop - guiOffset) / guiScale;
    }

    // ---------- Which parts of the screen are buttons (fingers there do not walk or look) ----------
    readonly List<Rect> buttonAreas = new List<Rect>();      // last frame's buttons (UI coordinates)
    readonly List<Rect> buttonAreasNext = new List<Rect>();  // being collected while this frame is drawn

    // Remember that a button is drawn here (call it while drawing, with the button's rectangle)
    void IsAButton(Rect r)
    {
        if (Touch && Event.current.type == EventType.Repaint) buttonAreasNext.Add(r);
        IsOnTopOfTheView(r);
    }

    // ---------- Where buttons and panels sit over the 3D view (name tags are not drawn there) ----------
    readonly List<Rect> overlayAreas = new List<Rect>();      // last frame's (UI coordinates)
    readonly List<Rect> overlayAreasNext = new List<Rect>();  // being collected while this frame is drawn

    // Remember that a button, counter, message or panel is drawn here, so no name tag shows under or over it
    void IsOnTopOfTheView(Rect r)
    {
        if (Event.current.type == EventType.Repaint) overlayAreasNext.Add(r);
    }

    // True if a name tag at this place would touch a button or panel (from the last frame)
    bool TouchesOverlay(Rect r)
    {
        foreach (Rect area in overlayAreas)
            if (area.Overlaps(r)) return true;
        return false;
    }

    // True if a point on the screen (pixels, from the bottom-left) is on one of the buttons
    bool IsOnButton(Vector2 screenPoint)
    {
        Vector2 p = ScreenToGui(screenPoint);
        foreach (Rect r in buttonAreas)
            if (r.Contains(p)) return true;
        return false;
    }

    // ---------- Scrolling lists with a finger ----------
    // A finger dragged up or down inside a list scrolls it (the thin scrollbar is hard to grab on a phone).
    // A drag is never taken as a tap, so a button under the finger is not pressed by mistake.
    Vector2 fingerDownAt;        // where the finger touched the screen (UI coordinates)
    Vector2 fingerLastAt;        // where it was in the last frame
    Vector2 fingerDragThisFrame; // how far it moved this frame (UI coordinates)
    bool fingerIsDragging;       // it moved too far to be a tap
    readonly Dictionary<int, Rect> listAreas = new Dictionary<int, Rect>();     // where each list was drawn (screen, from the top-left)
    readonly Dictionary<int, int> listScrolledInFrame = new Dictionary<int, int>();
    const int ListPopup = 1, ListPuzzles = 2, ListNotebook = 3, ListHints = 4;

    // Every frame: follow the first finger (or the mouse in the Editor) to see if it is dragging
    void FollowFingerForScrolling()
    {
        fingerDragThisFrame = Vector2.zero;
        if (!Touch) return;
        bool down = Input.GetMouseButton(0); // fingers also count as the mouse button
        Vector2 at = ScreenToGui(Input.mousePosition);
        if (Input.GetMouseButtonDown(0))
        {
            fingerDownAt = fingerLastAt = at;
            fingerIsDragging = false;
            return;
        }
        if (!down)
        {
            if (!Input.GetMouseButtonUp(0)) fingerIsDragging = false;
            return;
        }
        fingerDragThisFrame = at - fingerLastAt;
        fingerLastAt = at;
        if ((at - fingerDownAt).magnitude > Mathf.Max(12f, Screen.height * 0.03f)) fingerIsDragging = true;
    }

    // Call just before GUILayout.BeginScrollView: moves the list with the finger dragging inside it
    Vector2 ScrollWithFinger(int list, Vector2 scroll)
    {
        if (!Touch || !fingerIsDragging || Event.current.type != EventType.Layout) return scroll;
        if (listScrolledInFrame.TryGetValue(list, out int frame) && frame == Time.frameCount) return scroll; // once a frame
        if (!listAreas.TryGetValue(list, out Rect area)) return scroll;
        Vector2 fingerOnScreen = fingerLastAt * guiScale + guiOffset;
        if (!area.Contains(fingerOnScreen)) return scroll;
        listScrolledInFrame[list] = Time.frameCount;
        scroll.y = Mathf.Max(0f, scroll.y - fingerDragThisFrame.y); // finger goes up -> the list moves up
        return scroll;
    }

    // ---------- Lists that open where the player was last ----------
    // When the mysteries or a puzzle list opens, it is scrolled so the last one played is in the middle.
    // This takes a few frames, because the sizes are only known once the list has been drawn.
    const int FramesToPlaceList = 3;
    int placeListFrames = FramesToPlaceList; // > 0: the list on this screen still has to be put in place
    float lastPlayedMiddle;                  // how far down the list the last one played is

    // Call just after drawing the list's item number "index"
    void MarkLastPlayed(int index, int lastPlayed)
    {
        if (placeListFrames > 0 && index == lastPlayed && Event.current.type == EventType.Repaint)
            lastPlayedMiddle = GUILayoutUtility.GetLastRect().center.y;
    }

    // Call just after the last thing in the list, before EndScrollView: how tall the whole list is
    float listContentHeight;
    void MeasureList()
    {
        if (Event.current.type == EventType.Repaint) listContentHeight = GUILayoutUtility.GetLastRect().yMax;
    }

    // Call just after EndScrollView: scroll to the last one played (but never past the end of the list)
    void PlaceList(ref Vector2 scroll)
    {
        if (placeListFrames <= 0 || Event.current.type != EventType.Repaint) return;
        if (fingerIsDragging) { placeListFrames = 0; return; } // the player is scrolling already
        placeListFrames--;
        float shown = GUILayoutUtility.GetLastRect().height;
        scroll.y = Mathf.Clamp(lastPlayedMiddle - shown / 2f, 0f, Mathf.Max(0f, listContentHeight - shown));
    }

    // Call just after GUILayout.EndScrollView: remember where the list is on the screen
    void RememberListArea(int list)
    {
        if (!Touch || Event.current.type != EventType.Repaint) return;
        Rect r = GUILayoutUtility.GetLastRect();
        Vector2 topLeft = GUIUtility.GUIToScreenPoint(r.position);
        Vector2 bottomRight = GUIUtility.GUIToScreenPoint(r.position + r.size);
        listAreas[list] = Rect.MinMaxRect(topLeft.x, topLeft.y, bottomRight.x, bottomRight.y);
    }

    // ---------- The phone's Back button (the same key as Esc) ----------
    // It always goes one step back: closes a panel, leaves the answer panel, returns to the list...
    // On the very first screen it asks to be pressed again to close the game, so a child does not quit by mistake.
    float quitAskedTime = -10f;
    const float QuitAgainSeconds = 2.5f;
    string toastText = "";   // a short note at the bottom of the menu screens
    float toastHideTime;

    // Handles Back on every screen except while exploring (that is done in Update). Returns true if it did something.
    bool PhoneBackOnMenus(GameManager game)
    {
        switch (game.State)
        {
            case GameState.ChooseCategory:
                if (TypingName)
                {
                    if (changingNickname) FinishNickname();
                    else { PlayerProfile.Skip(); FinishNickname(); }
                }
                else if (Time.time - quitAskedTime < QuitAgainSeconds) Application.Quit();
                else
                {
                    quitAskedTime = Time.time;
                    ShowToast("Press Back again to close the game");
                }
                return true;
            case GameState.ChoosePuzzle: game.BackToCategories(); return true;
            case GameState.Story:
                if (game.HasStarted) game.StartGame(); // back to the place (nothing found is lost)
                else game.BackToPuzzleList();
                return true;
            case GameState.Accusing: game.CloseAccusation(); return true;
            case GameState.Solved: game.BackToPuzzleList(); return true;
        }
        return false;
    }

    void ShowToast(string text)
    {
        toastText = text;
        toastHideTime = Time.time + QuitAgainSeconds;
    }

    void DrawToast()
    {
        if (Time.time >= toastHideTime || toastText == "") return;
        float h = Screen.height, w = Screen.width;
        float width = Mathf.Min(w * 0.6f, centerText.CalcSize(new GUIContent(toastText)).x + 40f);
        LabelOnPanel(new Rect((w - width) / 2f, h * 0.91f, width, h * 0.07f), toastText); // below the menu panels
    }

    // ---------- Music button (phones have no M key) ----------
    void DrawMusicButton()
    {
        if (!Touch || AmbientSound.Instance == null) return;
        string label = AmbientSound.MusicOn ? "Music: On" : "Music: Off";
        float width = topBarButton.CalcSize(new GUIContent("Music: Off")).x + TopBarTextPadding;
        Rect r = new Rect(Screen.width - width - Screen.width * 0.02f, Screen.height * 0.02f, width, TapHeight);
        if (GUI.Button(r, label, topBarButton)) AmbientSound.Instance.ToggleMusic();
    }

    // ---------- The joystick and the "Take apart" button while exploring on a phone ----------
    static readonly Color JoystickRing = new Color(0.1f, 0.12f, 0.2f, 0.35f);     // see-through navy: shows on light and dark floors
    static readonly Color JoystickRingHeld = new Color(0.1f, 0.12f, 0.2f, 0.5f);
    static readonly Color JoystickKnob = new Color(1f, 0.85f, 0.4f, 0.85f);
    Texture2D circleTexture;

    void DrawJoystick()
    {
        TouchControls touch = TouchControls.Instance;
        if (touch == null) return;
        if (circleTexture == null) circleTexture = MakeCircleTexture();
        float r = touch.JoystickRadius / guiScale;
        Vector2 centre = ScreenToGui(touch.JoystickHeld ? touch.JoystickCentre : touch.JoystickHome);
        Vector2 knob = touch.JoystickHeld ? ScreenToGui(touch.JoystickKnob) : centre;
        DrawCircle(centre, r, touch.JoystickHeld ? JoystickRingHeld : JoystickRing);
        DrawCircle(knob, r * 0.45f, JoystickKnob);
        if (!touch.JoystickHeld)
        {
            GUIContent words = new GUIContent("Walk");
            Vector2 size = inlineText.CalcSize(words);
            GUI.Label(new Rect(centre.x - size.x / 2f, centre.y - size.y / 2f, size.x, size.y), words, inlineText);
        }
    }

    void DrawCircle(Vector2 centre, float radius, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(new Rect(centre.x - radius, centre.y - radius, radius * 2f, radius * 2f), circleTexture);
        GUI.color = previous;
    }

    // A soft white disc (white so GUI.color can tint it)
    static Texture2D MakeCircleTexture()
    {
        const int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float centre = size / 2f - 0.5f, radius = size / 2f - 1f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - centre) * (x - centre) + (y - centre) * (y - centre));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(radius - d))); // a smooth edge
            }
        texture.Apply();
        return texture;
    }

    // While the player holds something made of parts (a jar with its lid), a big "Take apart" button
    void DrawTakeApartButton()
    {
        PutBackTask task = PutBackTask.Current;
        if (task == null || !task.CanTakeApart) return;
        float w = Screen.width, h = Screen.height;
        Rect r = new Rect(w * 0.76f, h * 0.45f, w * 0.22f, TapHeight);
        IsAButton(r);

        // A soft gold glow that comes and goes, so the player sees it straight away
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * TakeApartPulsesPerSecond * Mathf.PI * 2f);
        DrawPanel(r, Color.Lerp(PanelColor, TakeApartGlow, pulse));
        if (takeApartText == null)
        {
            takeApartText = new GUIStyle(topBarButton) { fontStyle = FontStyle.Bold };
            foreach (GUIStyleState state in new[] { takeApartText.normal, takeApartText.hover, takeApartText.active, takeApartText.focused })
            {
                state.background = null;
                state.textColor = Color.white;
            }
        }
        if (GUI.Button(r, "Take apart", takeApartText)) task.TakeApartFromButton();
    }

    static readonly Color TakeApartGlow = new Color(0.85f, 0.6f, 0.1f, 1f); // warm gold inside, at the brightest
    const float TakeApartPulsesPerSecond = 0.8f;
    GUIStyle takeApartText; // white bold words on the glowing panel

    // A round magnifier button on the right: tap to look closer, tap again to look normally
    Rect ZoomButtonRect()
    {
        float size = TapHeight * 1.1f;
        return new Rect(Screen.width * 0.98f - size, Screen.height * 0.28f, size, size);
    }

    void DrawZoomButton(GameManager game)
    {
        PlayerController player = game.Player;
        if (player == null) return;
        Rect r = ZoomButtonRect();
        IsAButton(r);
        if (circleTexture == null) circleTexture = MakeCircleTexture();
        if (magnifierTexture == null) magnifierTexture = MakeMagnifierTexture();
        Vector2 centre = r.center;
        DrawCircle(centre, r.width / 2f, player.Zoomed ? JoystickRingHeld : JoystickRing);
        Color previous = GUI.color;
        GUI.color = player.Zoomed ? MagnifierOnColor : Color.white;
        float pad = r.width * 0.2f;
        GUI.DrawTexture(new Rect(r.x + pad, r.y + pad, r.width - pad * 2f, r.height - pad * 2f), magnifierTexture);
        GUI.color = previous;
        if (GUI.Button(r, GUIContent.none, GUIStyle.none)) player.Zoomed = !player.Zoomed;
    }

    // ---------- First-time tutorial (phones only, text only: no voice, so no extra app size) ----------
    // Shown once, in the first mystery played. Each step ends by itself when the player does it.
    // The practice case ("How to play") starts with a tour of the buttons: a cloud bubble points at each one and
    // says what it does (Next / Skip tutorial), then the steps to try out.
    const string TutorialDoneKey = "TutorialDone";
    enum CoachStep
    {
        TourWelcome, TourBack, TourHints, TourStory, TourNotebook, TourCounter, TourZoom, TourWalk, TourLook, TourAnswer, // the tour
        Walk, Look, Zoom, Talk, Clue, Notebook, Hints, Answer, Done,
    }
    const CoachStep FirstTourStep = CoachStep.TourWelcome, LastTourStep = CoachStep.TourAnswer;
    static bool IsTourStep(CoachStep step) => step <= LastTourStep;
    CoachStep coachStep = CoachStep.Done;
    bool coachRunning;
    bool coachInPractice;     // the coach is running in the practice case (it always runs there, see MaybeStartTutorial)
    Rect answerButtonRect;    // where the question (answer) button was last drawn, for the gold ring
    Rect coachBoxRect;        // where the coach box was last drawn (empty when it is hidden)
    Vector3 coachStartPos;    // where the player stood when the Walk step began
    float coachStartYaw;      // which way they faced when the Look step began
    float coachTurned;        // how far they have turned since then (degrees)
    float coachLastYaw;

    static readonly Color CoachRingColor = new Color(1f, 0.85f, 0.4f, 1f); // gold, like the knob

    bool practiceCoachShown;

    // Begin the tutorial if it has never been finished (called when a mystery starts on a phone)
    void MaybeStartTutorial(GameManager game)
    {
        if (coachRunning || !Touch || game.IsTask || game.Player == null) return;
        // The practice case always shows the coach (it is there to teach), but only once each time it is played
        if (game.IsPractice ? practiceCoachShown : PlayerPrefs.GetInt(TutorialDoneKey, 0) == 1) return;
        if (game.IsPractice) practiceCoachShown = true;
        coachInPractice = game.IsPractice;
        coachRunning = true;
        BeginCoachStep(game, game.IsPractice ? FirstTourStep : CoachStep.Walk);
    }

    void BeginCoachStep(GameManager game, CoachStep step)
    {
        // Skip steps the player has already done (for example a case continued from a save)
        if (step == CoachStep.Talk && game.Statements.Count > 0) step = CoachStep.Clue;
        if (step == CoachStep.Clue && game.CluesFound > 0) step = CoachStep.Notebook;
        coachStep = step;
        // Practice case: the clue sparkles, so a new player can't miss it
        if (step == CoachStep.Clue && game.IsPractice) game.SparkleNextClue(free: true);
        Transform body = game.Player.transform;
        coachStartPos = body.position;
        coachStartYaw = coachLastYaw = body.eulerAngles.y;
        coachTurned = 0f;
        if (step == CoachStep.Done) EndTutorial();
    }

    void EndTutorial()
    {
        coachRunning = false;
        coachStep = CoachStep.Done;
        PlayerPrefs.SetInt(TutorialDoneKey, 1);
        PlayerPrefs.Save();
    }

    // "How to play" on the story screen: show the tutorial again in this case
    void ReplayTutorial()
    {
        PlayerPrefs.SetInt(TutorialDoneKey, 0);
        coachRunning = false;
    }

    // Each frame: has the player done what the current step asks?
    void UpdateTutorial(GameManager game)
    {
        if (!Touch) return;
        // The last step ends when the answer panel opens (or the case is solved)
        if (coachRunning && coachStep == CoachStep.Answer && (game.State == GameState.Accusing || game.State == GameState.Solved))
        {
            EndTutorial();
            return;
        }
        if (game.State != GameState.Playing || game.Player == null)
        {
            return; // wait on menus and the story screen
        }
        if (!coachRunning) { MaybeStartTutorial(game); return; }

        Transform body = game.Player.transform;
        float yaw = body.eulerAngles.y;
        coachTurned += Mathf.Abs(Mathf.DeltaAngle(coachLastYaw, yaw));
        coachLastYaw = yaw;

        bool done = false;
        switch (coachStep)
        {
            case CoachStep.Walk:
                Vector3 moved = body.position - coachStartPos; moved.y = 0f;
                done = moved.magnitude > 1.5f;
                break;
            case CoachStep.Look: done = coachTurned > 45f; break;
            case CoachStep.Zoom: done = game.Player.Zoomed; break;
            case CoachStep.Talk: done = game.Statements.Count > 0; break;
            case CoachStep.Clue: done = game.CluesFound > 0; break;
            case CoachStep.Notebook: done = showNotebook; break;
            case CoachStep.Hints: break; // ends with its "Got it!" button
            case CoachStep.Answer: break; // ends when the answer panel opens (above), or with "Got it!"
        }
        if (done) BeginCoachStep(game, coachStep + 1);
    }

    string CoachText(GameManager game, CoachStep step)
    {
        // The tour of the buttons (practice case)
        switch (step)
        {
            case CoachStep.TourWelcome: return "Welcome, detective!\nFirst, let me show you the buttons.";
            case CoachStep.TourBack: return "Back: leave this case and go back to the list.\nA real case is saved, so you can finish it later.";
            case CoachStep.TourHints: return "Hints: stuck? Tap here for help.\nIn real cases, a hint costs a star.";
            case CoachStep.TourStory: return "Story: read the story of the case again.";
            case CoachStep.TourNotebook: return "Notebook: every clue you find, and everything people tell you, is written here.";
            case CoachStep.TourCounter: return "This shows how many clues you have found, and how many there are to find.";
            case CoachStep.TourZoom: return "Magnifier: tap it to look closer.\nTap it again to look normally.";
            case CoachStep.TourWalk: return "Walk circle: put your left thumb here and slide it to walk.\nYou can also tap the floor to walk there.";
            case CoachStep.TourLook: return "Slide a finger on this side of the screen to look around.";
            case CoachStep.TourAnswer: return "When you have found every clue, a question appears up here.\nTap it to say who did it!";
        }
        // The practice case: a little more help, because the player is brand new
        if (coachInPractice)
        {
            if (step == CoachStep.Talk) return "Tap a person to walk up to them and ask what happened.";
            if (step == CoachStep.Clue) return "Now find the clue! It is sparkling.\nTap it to walk over and look at it.";
        }
        switch (step)
        {
            case CoachStep.Walk: return "Put your left thumb on the Walk circle and slide it to walk.\nOr tap the floor to walk there.";
            case CoachStep.Look: return "Slide a finger on the right side of the screen to look around.";
            case CoachStep.Zoom: return "Tap the magnifier on the right to look closer. Tap it again to look normally.";
            case CoachStep.Talk: return "Tap a person to walk up to them and talk.\nListen carefully: someone may not tell the truth!";
            case CoachStep.Clue: return "Look for things that seem out of place.\nTap one to walk over and inspect it.";
            case CoachStep.Notebook: return "Great find! Tap Notebook to read your clues and what people said.";
            case CoachStep.Hints: return coachInPractice
                ? "Stuck? Tap Hints for help. In real cases, reading a hint costs a star, so try on your own first."
                : "Stuck? Tap Hints for help. Reading a hint costs a star, so try on your own first.\nYour case is saved if you leave, so you can continue later.";
            case CoachStep.Answer: return game.AllCluesFound
                ? "You found all the clues! Now tap the question at the top right, and pick who did it."
                : "When you have found every clue, a question appears at the top right. Tap it, and pick who did it!";
        }
        return "";
    }

    // Where the gold ring points for this step (an empty rect means no ring)
    Rect CoachTarget(CoachStep step)
    {
        TouchControls touch = TouchControls.Instance;
        switch (step)
        {
            case CoachStep.TourBack: return BackButtonRect();
            case CoachStep.TourHints: return HintsButtonRect();
            case CoachStep.TourStory: return StoryButtonRect();
            case CoachStep.TourNotebook: return NotebookButtonRect();
            case CoachStep.TourCounter: return CounterRect();
            case CoachStep.TourZoom: return ZoomButtonRect();
            case CoachStep.TourWalk: return CoachTarget(CoachStep.Walk);
            case CoachStep.TourLook: return new Rect(Screen.width * 0.55f, Screen.height * 0.36f, Screen.width * 0.3f, Screen.height * 0.3f);
            case CoachStep.TourAnswer: return new Rect(Screen.width * 0.73f, Screen.height * 0.02f, Screen.width * 0.25f, ButtonHeight(0.08f));
            case CoachStep.Walk:
                if (touch == null) return Rect.zero;
                Vector2 home = ScreenToGui(touch.JoystickHome);
                float r = touch.JoystickRadius / guiScale + 8f;
                return new Rect(home.x - r, home.y - r, r * 2f, r * 2f);
            case CoachStep.Zoom: return ZoomButtonRect();
            case CoachStep.Notebook: return NotebookButtonRect();
            case CoachStep.Hints: return HintsButtonRect();
            case CoachStep.Answer: return answerButtonRect; // empty until the button is shown
        }
        return Rect.zero;
    }

    void DrawTutorial(GameManager game)
    {
        coachBoxRect = Rect.zero;
        if (!coachRunning || coachStep == CoachStep.Done || game.MouseFree) return;
        float w = Screen.width, h = Screen.height;

        // A pulsing gold frame around the button or circle to use
        Rect target = CoachTarget(coachStep);
        if (target.width > 0f)
        {
            float grow = 4f + Mathf.PingPong(Time.unscaledTime * 16f, 8f);
            Rect ring = new Rect(target.x - grow, target.y - grow, target.width + grow * 2f, target.height + grow * 2f);
            float t = Mathf.Max(3f, h * 0.006f);
            DrawSolidRect(new Rect(ring.x, ring.y, ring.width, t), CoachRingColor);
            DrawSolidRect(new Rect(ring.x, ring.yMax - t, ring.width, t), CoachRingColor);
            DrawSolidRect(new Rect(ring.x, ring.y, t, ring.height), CoachRingColor);
            DrawSolidRect(new Rect(ring.xMax - t, ring.y, t, ring.height), CoachRingColor);
        }

        // The words, in a cloud bubble. Tour steps: next to the button they are about, with a trail of little puffs
        // pointing at it. The other steps: on the left under the top buttons and above the joystick, out of the
        // middle of the screen, where the person or clue the player is looking at (or talking to) is.
        string text = CoachText(game, coachStep);
        bool tour = IsTourStep(coachStep);
        float pad = 12f;
        float boxWidth = w * (tour ? 0.32f : 0.25f);
        string stepCount = tour ? (coachStep - FirstTourStep + 1) + " of " + (LastTourStep - FirstTourStep + 1) : null;
        float countHeight = tour ? cloudSmallText.CalcHeight(new GUIContent(stepCount), boxWidth) : 0f;
        float textHeight = cloudText.CalcHeight(new GUIContent(text), boxWidth - pad * 2f); // grow to fit the words
        float buttonHeight = TapHeight * 0.8f;
        float boxHeight = pad + countHeight + textHeight + pad + buttonHeight + pad;
        float bump = CloudBump(boxWidth, boxHeight);
        Rect box = tour || coachStep == CoachStep.Zoom // the magnifier is far from the left: sit next to it
            ? PlaceCloud(target, boxWidth, boxHeight, bump)
            : new Rect(w * 0.02f + bump, Mathf.Max(h * 0.17f, NotebookButtonRect().yMax + TopBarGap) + bump, boxWidth, boxHeight);
        coachBoxRect = new Rect(box.x - bump, box.y - bump, box.width + bump * 2f, box.height + bump * 2f);
        IsAButton(coachBoxRect); // fingers on the cloud don't walk or look
        IsOnTopOfTheView(coachBoxRect);
        DrawCloud(box, bump, target);
        float y = box.y + pad;
        if (tour)
        {
            GUI.Label(new Rect(box.x, y, box.width, countHeight), stepCount, cloudSmallText);
            y += countHeight;
        }
        GUI.Label(new Rect(box.x + pad, y, box.width - pad * 2f, textHeight), text, cloudText);

        float buttonY = box.yMax - pad - buttonHeight;
        float half = (box.width - pad * 3f) / 2f;
        if (GUI.Button(new Rect(box.x + pad, buttonY, half, buttonHeight), "Skip tutorial", topBarButton)) EndTutorial();
        bool answerWaiting = coachStep == CoachStep.Answer && !game.AllCluesFound; // the button isn't there yet
        if (tour || coachStep == CoachStep.Hints || coachStep == CoachStep.Look || coachStep == CoachStep.Zoom || answerWaiting)
        {
            // The tour, and steps the player might not manage at once, go on with a button
            string next = coachStep == LastTourStep ? "Let's try!" : coachStep == CoachStep.Hints || answerWaiting ? "Got it!" : "Next";
            if (GUI.Button(new Rect(box.x + pad * 2f + half, buttonY, half, buttonHeight), next, topBarButton))
                BeginCoachStep(game, coachStep + 1);
        }
    }

    // ---------- The cloud bubble (the tutorial's words) ----------
    static readonly Color CloudFill = new Color(1f, 0.99f, 0.95f, 1f);
    static readonly Color CloudEdge = new Color(0.3f, 0.22f, 0.45f, 1f);
    static readonly Color CloudWords = new Color(0.15f, 0.12f, 0.25f, 1f);
    GUIStyle cloudText, cloudSmallText;

    // How big the cloud's round bumps are
    static float CloudBump(float width, float height) => Mathf.Clamp(Mathf.Min(width, height) * 0.14f, 12f, Screen.height * 0.035f);

    // Where a tour cloud goes: next to the button it is about (below the top buttons, left of the right-hand ones,
    // above the walk circle), always on screen. No target: in the middle.
    Rect PlaceCloud(Rect target, float width, float height, float bump)
    {
        float w = Screen.width, h = Screen.height;
        float gap = bump * 3.5f; // room for the trail of puffs
        float x, y;
        if (target.width <= 0f) { x = (w - width) / 2f; y = h * 0.42f - height / 2f; }
        else if (target.yMax < h * 0.3f) { x = target.center.x - width / 2f; y = target.yMax + gap; }       // a top button: below it
        else if (target.x > w * 0.5f) { x = target.x - gap - width; y = target.center.y - height / 2f; }    // on the right: to its left
        else { x = target.xMax + gap; y = target.center.y - height / 2f; }                                   // on the left: to its right
        float margin = bump + w * 0.01f;
        x = Mathf.Clamp(x, margin, w - margin - width);
        y = Mathf.Clamp(y, margin, h - margin - height);
        return new Rect(x, y, width, height);
    }

    // A white cloud with a dark outline around "box" (its bumps stick out by "bump"), and a trail of shrinking
    // puffs from its edge towards the target (if there is one)
    void DrawCloud(Rect box, float bump, Rect target)
    {
        if (circleTexture == null) circleTexture = MakeCircleTexture();
        var puffs = new System.Collections.Generic.List<Vector3>(); // x, y = centre; z = radius

        // Bumps all round the edge, a bit more than one bump apart
        float step = bump * 1.5f;
        int across = Mathf.Max(2, Mathf.RoundToInt(box.width / step));
        int down = Mathf.Max(1, Mathf.RoundToInt(box.height / step));
        for (int i = 0; i <= across; i++)
        {
            float x = box.x + box.width * i / across;
            float wobble = (i % 2 == 0 ? 1f : 0.8f) * bump;
            puffs.Add(new Vector3(x, box.y, wobble));
            puffs.Add(new Vector3(x, box.yMax, wobble));
        }
        for (int i = 1; i < down; i++)
        {
            float y = box.y + box.height * i / down;
            float wobble = (i % 2 == 0 ? 1f : 0.85f) * bump;
            puffs.Add(new Vector3(box.x, y, wobble));
            puffs.Add(new Vector3(box.xMax, y, wobble));
        }

        // The trail: three small puffs leading to the target, stopping a little short of it
        if (target.width > 0f && !box.Overlaps(target))
        {
            Vector2 aim = target.center;
            Vector2 from = new Vector2(Mathf.Clamp(aim.x, box.x, box.xMax), Mathf.Clamp(aim.y, box.y, box.yMax));
            Vector2 edge = new Vector2(Mathf.Clamp(from.x, target.x, target.xMax), Mathf.Clamp(from.y, target.y, target.yMax));
            Vector2 way = edge - from;
            float length = way.magnitude;
            if (length > bump * 1.5f)
            {
                Vector2 dir = way / length;
                float[] sizes = { 0.6f, 0.42f, 0.28f };
                for (int i = 0; i < sizes.Length; i++)
                {
                    Vector2 at = from + dir * (bump * 1.1f + (length - bump * 1.6f) * i / (sizes.Length - 1));
                    puffs.Add(new Vector3(at.x, at.y, bump * sizes[i]));
                }
            }
        }

        // Outline first (everything a little bigger, in the dark colour), then the white on top
        float line = Mathf.Max(2f, Screen.height * 0.004f);
        DrawSolidRect(new Rect(box.x - line, box.y - line, box.width + line * 2f, box.height + line * 2f), CloudEdge);
        foreach (Vector3 p in puffs) DrawCircle(new Vector2(p.x, p.y), p.z + line, CloudEdge);
        DrawSolidRect(box, CloudFill);
        foreach (Vector3 p in puffs) DrawCircle(new Vector2(p.x, p.y), p.z, CloudFill);
    }

    // ---------- Hidden frame-rate counter (for testing on phones) ----------
    // Tap the top middle of the screen (where "Clues found" is) 3 times quickly to show or hide it.
    // Green = smooth (50+ frames a second), yellow = OK (30-49), red = slow (under 30). Only the developer knows it's there.
    const int FpsTapsNeeded = 3;
    const float FpsTapWindow = 1.2f;         // seconds for the 3 taps
    const float FpsMeasureSeconds = 0.5f;    // the number is updated twice a second
    static bool showFps;                     // static: stays on from one puzzle to the next
    int fpsTaps;
    float fpsFirstTap;
    int fpsFrames;
    float fpsTimer, fpsShown;

    Rect FpsTapZone() => new Rect(Screen.width * 0.4f, 0f, Screen.width * 0.2f, Screen.height * 0.09f);

    void UpdateFpsCounter()
    {
        // Count the frames
        fpsFrames++;
        fpsTimer += Time.unscaledDeltaTime;
        if (fpsTimer >= FpsMeasureSeconds)
        {
            fpsShown = fpsFrames / fpsTimer;
            fpsFrames = 0;
            fpsTimer = 0f;
        }

        // 3 quick taps in the zone switch it on or off (a finger on a phone also counts as the mouse)
        if (!Input.GetMouseButtonDown(0)) return;
        if (!FpsTapZone().Contains(ScreenToGui(Input.mousePosition))) { fpsTaps = 0; return; }
        if (fpsTaps == 0 || Time.unscaledTime - fpsFirstTap > FpsTapWindow) { fpsTaps = 0; fpsFirstTap = Time.unscaledTime; }
        if (++fpsTaps >= FpsTapsNeeded)
        {
            showFps = !showFps;
            fpsTaps = 0;
        }
    }

    void DrawFpsCounter()
    {
        if (!showFps) return;
        Color colour = fpsShown >= 50f ? new Color(0.3f, 1f, 0.4f) : fpsShown >= 30f ? new Color(1f, 0.85f, 0.2f) : new Color(1f, 0.3f, 0.3f);
        string text = Mathf.RoundToInt(fpsShown) + " fps";
        Vector2 size = inlineText.CalcSize(new GUIContent(text));
        Rect box = new Rect((Screen.width - size.x) / 2f - 10f, Screen.height * 0.095f, size.x + 20f, size.y + 6f);
        DrawSolidRect(box, new Color(0f, 0f, 0f, 0.6f));
        Color before = inlineText.normal.textColor;
        inlineText.normal.textColor = colour;
        GUI.Label(box, text, inlineText);
        inlineText.normal.textColor = before;
    }

    // ---------- Frame rate (real phones only) ----------
    // Android runs games at 30 frames a second unless told otherwise, which makes walking and looking feel jumpy.
    // While exploring: 60. On menus and popups nothing moves, so 30 saves battery. A phone with little memory
    // (an older or cheap one) stays at 30, so it doesn't get hot.
    const int ExploringFps = 60;
    const int MenuFps = 30;
    const int LowMemoryMB = 3000;

    void UpdateFrameRate(GameManager game)
    {
        if (!Application.isMobilePlatform) return; // the Editor and PC keep their own setting
        bool smooth = game.State == GameState.Playing && SystemInfo.systemMemorySize >= LowMemoryMB;
        int wanted = smooth ? ExploringFps : MenuFps;
        if (Application.targetFrameRate != wanted) Application.targetFrameRate = wanted;
    }

    // ---------- Vibration switch (phones only, next to Music on the menus) ----------
    void DrawVibrationButton()
    {
        if (!Touch) return;
        string label = Haptics.On ? "Vibration: On" : "Vibration: Off";
        // Under the Music button, in the margin to the right of the menu panel
        float width = topBarButton.CalcSize(new GUIContent("Vibration: Off")).x + TopBarTextPadding;
        float top = Screen.height * 0.02f + (AmbientSound.Instance != null ? TapHeight + Screen.height * 0.015f : 0f);
        Rect r = new Rect(Screen.width - width - Screen.width * 0.02f, top, width, TapHeight);
        if (GUI.Button(r, label, topBarButton))
        {
            Haptics.Toggle();
            Haptics.Pulse(Haptics.StepDone); // a little buzz so the player feels it is on
        }
    }

    // Update runs every frame: keyboard shortcuts for the story and the Hints panel
    void Update()
    {
        GameManager game = GameManager.Instance;
        if (game == null) return;

        FollowFingerForScrolling(); // phones: a finger dragging inside a list scrolls it
        WatchForNewClue(game);      // a clue found: the Notebook button flashes once
        UpdateTutorial(game);       // phones: the first-time tutorial moves on when each step is done
        UpdateFrameRate(game);      // phones: smooth while exploring, battery-friendly on menus
        UpdateFpsCounter();         // the hidden frame-rate counter (3 taps at the top middle)

        // P opens the story again while playing, and P on the story screen goes back to the game
        if (Input.GetKeyDown(StoryKey))
        {
            if (game.State == GameState.Playing) { OpenStory(game); return; }
            if (game.State == GameState.Story && game.HasStarted) { game.StartGame(); return; }
        }

        // The phone's Back button on the menu screens and popups
        if (Touch && Input.GetKeyDown(BackKey) && game.State != GameState.Playing && PhoneBackOnMenus(game)) return;

        if (game.State != GameState.Playing) return;

        // Esc asks "Leave this puzzle?", and Esc again answers "No, keep playing".
        // On a phone, Back first closes an open Hints panel or notebook.
        if (Input.GetKeyDown(BackKey))
        {
            if (answerPanel != AnswerPanel.Closed) CloseAnswer(game);
            else if (Touch && showHints) CloseHints(game);
            else if (Touch && showNotebook) CloseNotebook(game);
            else if (confirmLeave) KeepPlaying(game);
            else AskToLeave(game);
            return;
        }

        // The H key opens and closes it
        if (Input.GetKeyDown(HintKey)) ToggleHints(game);

        // N opens and closes the notebook (it is free: it does not cost a star)
        if (Input.GetKeyDown(NotebookKey)) ToggleNotebook(game);

        // A click anywhere outside the open panel closes it and goes back to exploring.
        // Clicks on the top-bar buttons are left alone: those buttons do their own job.
        if (Input.GetMouseButtonDown(0) && !IsMouseOnTopBar(game))
        {
            if (showHints && !IsMouseOver(game, HintsPanelRect(), HintsButtonRect())) CloseHints(game);
            if (showNotebook && !IsMouseOver(game, NotebookPanelRect(), NotebookButtonRect())) CloseNotebook(game);
        }
    }

    // True if the mouse cursor is on one of the top-bar buttons (Back, Hints, Story, Notebook)
    bool IsMouseOnTopBar(GameManager game)
    {
        return IsMouseOver(game, BackButtonRect(), HintsButtonRect())
            || IsMouseOver(game, StoryButtonRect(), NotebookButtonRect());
    }

    // Open or close the detective notebook (N key or the Notebook button)
    void ToggleNotebook(GameManager game)
    {
        if (showNotebook) CloseNotebook(game);
        else OpenNotebook(game);
    }

    // Open the notebook and free the mouse, so the player can move the cursor
    // to its scrollbar (or use the mouse wheel) to read a long list.
    // Only one panel is open at a time, so the Hints panel closes.
    void OpenNotebook(GameManager game)
    {
        showHints = false;
        answerPanel = AnswerPanel.Closed;
        showNotebook = true;
        StartReadingNotebook(game);
        game.SetMouseFree(true);
    }

    // Close the notebook and lock the mouse again, so the player goes straight back to exploring
    void CloseNotebook(GameManager game)
    {
        showNotebook = false;
        game.SetMouseFree(false);
    }

    // ---------- "NEW" in the notebook ----------
    // Inside the notebook, clues and words written since the player last opened it are marked NEW,
    // so they can see at once what changed.
    const string NewTag = "NEW!  ";
    readonly HashSet<ClueObject> seenClues = new HashSet<ClueObject>(); // clues already shown in the notebook
    int seenStatements;                                                    // how many sayings were already shown

    // What was already read before the notebook was opened this time (the rest is marked NEW while it stays open)
    readonly HashSet<ClueObject> readBeforeOpening = new HashSet<ClueObject>();
    int statementsReadBeforeOpening;

    // The notebook is opening: remember what is new this time, then count everything as read
    void StartReadingNotebook(GameManager game)
    {
        readBeforeOpening.Clear();
        readBeforeOpening.UnionWith(seenClues);
        statementsReadBeforeOpening = seenStatements;
        MarkNotebookRead(game);
    }

    // The player has read the notebook: nothing in it is new any more
    void MarkNotebookRead(GameManager game)
    {
        seenStatements = game.Statements.Count;
        foreach (ClueObject clue in game.Clues)
            if (clue.IsFound) seenClues.Add(clue);
    }

    // A saved case was continued: what was in the notebook last time was read then, so it is not NEW now
    public void NotebookAlreadyRead(GameManager game)
    {
        MarkNotebookRead(game);
        cluesSeenForFlash = game.CluesFound; // the clues put back don't make the Notebook button flash
    }

    // ---------- The Notebook button flashes once when a clue is found ----------
    const float NotebookFlashSeconds = 0.8f;   // one soft flash: fades in, then out
    int cluesSeenForFlash;
    float notebookFlashStart = -10f;

    // Each frame: a clue more than before? Flash once
    void WatchForNewClue(GameManager game)
    {
        if (game.CluesFound > cluesSeenForFlash && !game.Restoring) notebookFlashStart = Time.time;
        cluesSeenForFlash = game.CluesFound;
    }

    // The orange glow over the Notebook button while it flashes (see-through, so "Notebook" can still be read)
    const float NotebookFlashStrength = 0.6f;
    void DrawNotebookFlash()
    {
        float t = (Time.time - notebookFlashStart) / NotebookFlashSeconds;
        if (t < 0f || t >= 1f) return;
        Color glow = HintBlinkColor;
        glow.a = Mathf.Sin(t * Mathf.PI) * NotebookFlashStrength; // 0 -> bright -> 0: a single blink
        DrawSolidRect(NotebookButtonRect(), glow);
    }

    // Show the story screen again (and close the Hints panel so it is not in the way afterwards)
    void OpenStory(GameManager game)
    {
        showHints = false;
        showNotebook = false;
        answerPanel = AnswerPanel.Closed;
        game.ShowStory();
    }

    // True if the mouse cursor is on a panel or on its button
    bool IsMouseOver(GameManager game, Rect panel, Rect button)
    {
        // While the mouse is locked, the cursor is hidden in the middle of the screen, so it is never on the panel
        if (!game.MouseFree) return false;

        // Input counts Y from the bottom of the screen, GUI counts it from the top, so flip it
        // (and on a phone, the UI sits inside the safe area)
        Vector2 mouse = ScreenToGui(Input.mousePosition);
        return panel.Contains(mouse) || button.Contains(mouse);
    }

    // The three buttons in the top-left corner, left to right: Back, Hints, Story.
    // Each is as wide as its text (plus padding), so the text never gets cut off.
    // (A phone has no keys, so there the key letters are left off)
    static string BackButtonText => Touch ? "< Back" : "< Back (Esc)";
    static string HintsButtonText => Touch ? "Hints" : "Hints (H)";
    static string HideHintsButtonText => Touch ? "Hide hints" : "Hide hints (H)";
    static string StoryButtonText => Touch ? "Story" : "Story (P)";
    static string NotebookButtonText => Touch ? "Notebook" : "Notebook (N)";
    const float TopBarGap = 8f;              // space between the buttons (pixels)
    const float TopBarTextPadding = 24f;     // extra width around each button's text (pixels)
    const float TopBarButtonTextScale = 0.85f; // their text is a little smaller than normal text

    // Where the Back button is drawn (the very top-left corner)
    Rect BackButtonRect()
    {
        return TopBarButtonRect(Screen.width * 0.02f, BackButtonText);
    }

    // Where the Hints button is drawn (right of the Back button).
    // Sized for the longer "Hide hints" text, so it does not jump when the panel opens.
    Rect HintsButtonRect()
    {
        return TopBarButtonRect(BackButtonRect().xMax + TopBarGap, HideHintsButtonText);
    }

    // Where the Story button is drawn (right of the Hints button)
    Rect StoryButtonRect()
    {
        return TopBarButtonRect(HintsButtonRect().xMax + TopBarGap, StoryButtonText);
    }

    // Where the Notebook button is drawn (right of the Story button)
    Rect NotebookButtonRect()
    {
        return TopBarButtonRect(StoryButtonRect().xMax + TopBarGap, NotebookButtonText);
    }

    // Where the notebook panel is drawn (right side, below the answer button and the "Press TAB" sign)
    Rect NotebookPanelRect()
    {
        // Wide enough that most clues and statements fit on one or two lines, so more of it can be read at once.
        // When there is more to read, the panel grows down, then its list scrolls
        return GrowToFit(FitNotebook, new Rect(Screen.width * 0.55f, Screen.height * 0.2f, Screen.width * 0.43f, Screen.height * 0.52f), Screen.height * 0.76f, false);
    }

    // A top-bar button starting at x, wide enough for its text
    Rect TopBarButtonRect(float x, string text)
    {
        float height = ButtonHeight(0.06f); // finger-sized on a phone
        // The style is made in OnGUI; before the first OnGUI a rough width is good enough
        float width = topBarButton != null
            ? topBarButton.CalcSize(new GUIContent(text)).x + TopBarTextPadding
            : Screen.width * 0.12f;
        return new Rect(x, Screen.height * 0.02f, width, height);
    }

    // Where the Hints panel is drawn (left side, just under the top buttons).
    // On a phone the buttons are taller (finger-sized), so the panel starts lower to stay clear of them;
    // it then ends a little lower too and is a little wider, so it keeps about the same room for the hints.
    Rect HintsPanelRect()
    {
        float top = Mathf.Max(Screen.height * 0.1f, HintsButtonRect().yMax + TopBarGap);
        float bottom = Mathf.Max(Screen.height * 0.7f, Mathf.Min(top + Screen.height * 0.6f, Screen.height * 0.74f));
        float width = top > Screen.height * 0.1f ? Screen.width * 0.3f : Screen.width * 0.27f;
        if (hintsPanelWide) width = Screen.width * HintsWideWidth;
        // When the hints need more room, the panel grows down (the joystick is hidden while it is open)
        Rect box = GrowToFit(FitHints, new Rect(Screen.width * 0.02f, top, width, bottom - top), Screen.height * 0.96f - top, false);
        // Still not enough room at full height (a short phone screen): make it wider too, so the words take fewer
        // lines. It stays wide until the panel closes, so it does not flick between the two sizes.
        fitExtra.TryGetValue(FitHints, out float extra);
        fitMostExtra.TryGetValue(FitHints, out float most);
        if (!hintsPanelWide && most > 0f && extra >= most - 0.5f) hintsPanelWide = true;
        return box;
    }

    // "You can earn up to 2 stars right now." (and "1 star" when only one is left)
    static string StarsLeftText(GameManager game)
    {
        int stars = game.StarsStillPossible;
        return "You can earn up to " + stars + (stars == 1 ? " star" : " stars") + " right now.";
    }

    bool hintsPanelWide;                 // the Hints panel had to grow wider (see HintsPanelRect)
    const float HintsWideWidth = 0.45f;  // its width then, as a share of the screen

    // Show a message at the bottom of the screen for a few seconds (a clue, a tip...)
    public void ShowMessage(string text)
    {
        ShowSpeech(null, text);
    }

    // Show what someone says, with their face photo next to it (speaker can be null)
    public void ShowSpeech(SuspectNPC speaker, string text)
    {
        text = TouchInput.Words(text); // on a phone: "tap" instead of "click", no key names
        message = text;
        messageSpeaker = speaker;
        float readingTime = speaker != null ? text.Length / ReadingLettersPerSecond : 0f; // long speeches stay longer
        messageHideTime = Time.time + readingTime + MessageDuration;
    }

    // OnGUI is called by Unity every frame (sometimes more) to draw the UI
    void OnGUI()
    {
        GameManager game = GameManager.Instance;
        if (game == null) return;

        CreateStylesIfNeeded();

        // Phones: draw everything inside the safe area (away from the notch and rounded corners)
        UpdateSafeArea();
        Matrix4x4 matrixBefore = GUI.matrix;
        if (Touch) GUI.matrix = Matrix4x4.TRS(new Vector3(guiOffset.x, guiOffset.y, 0f), Quaternion.identity, new Vector3(guiScale, guiScale, 1f));

        // Phones: a finger that dragged (to scroll a list, walk or look) is not a tap, so no button is pressed when it lifts
        if (Touch && fingerIsDragging && Event.current.type == EventType.MouseUp)
        {
            GUIUtility.hotControl = 0;
            Event.current.Use();
        }
        if (Event.current.type == EventType.Repaint) { buttonAreasNext.Clear(); overlayAreasNext.Clear(); }

        DrawScreens(game);
        DrawFpsCounter(); // hidden unless switched on (3 taps at the top middle)

        // On a phone the menu screens get a Music button and short notes (like "Press Back again to close the game")
        if (game.State == GameState.ChooseCategory || game.State == GameState.ChoosePuzzle)
        {
            if (!TypingName) { DrawMusicButton(); DrawVibrationButton(); }
            DrawToast();
        }

        // This frame's buttons are now known (the finger controls leave them alone)
        if (Event.current.type == EventType.Repaint)
        {
            buttonAreas.Clear();
            buttonAreas.AddRange(buttonAreasNext);
            overlayAreas.Clear();
            overlayAreas.AddRange(overlayAreasNext);
        }
        GUI.matrix = matrixBefore;
    }

    // Draw the screen that belongs to the game's current stage
    void DrawScreens(GameManager game)
    {
        // A different popup starts scrolled back to the top
        if (game.State != popupScrollState || confirmLeave != popupScrollLeaveBox)
        {
            // A new screen: forget the last "Say hello" words, so the in-game Story panel does not show old ones
            if (game.State != popupScrollState) greetingText = "";
            popupScroll = Vector2.zero;
            fitExtra.Clear(); // every popup measures again how tall it must be
            scrollPopupToEndFrames = 0;
            placeListFrames = FramesToPlaceList; // a list opens where the player was last
            popupScrollState = game.State;
            popupScrollLeaveBox = confirmLeave;
        }

        // The first screen asks for the detective nickname once (and again after "Change name")
        TypingName = game.State == GameState.ChooseCategory && (!PlayerProfile.WasAsked || changingNickname);

        switch (game.State)
        {
            case GameState.ChooseCategory:
                if (TypingName) DrawNicknamePanel();
                else DrawCategoryPanel(game);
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
                if (lastState != GameState.Solved) solvedTime = Time.time; // it has just been solved
                DrawSolvedPanel(game);
                DrawCaseClosedStamp();
                break;
        }
        lastState = game.State;
    }

    // Space kept free on the right of the category cards for the scrollbar (pixels)
    const float CategoryScrollbarRoom = 22f;
    // Bottom of the title, welcome line and buttons in the first screen (measured each frame it is drawn)
    float categoryHeaderBottom;

    // The first screen: one big card per category. Clicking a card opens its puzzle list.
    void DrawCategoryPanel(GameManager game)
    {
        // Tall (95% of the screen) so at least two whole category cards show on a landscape phone
        Rect box = MenuPanelRect(0.7f, 0.95f);
        DrawPanel(box);
        Rect area = Shrink(box, 25);
        GUILayout.BeginArea(area);
        GUILayout.Label("Choose your mystery", bigText);
        string welcome = PlayerProfile.HasNickname ? "Welcome, " + PlayerProfile.DetectiveName + "! " : "";
        GUILayout.Label(welcome + "Where do you want to investigate today?", centerText);
        // A case left half way last time: a button to carry straight on, in the same row as "Change name"
        if (GameManager.TryGetSavedCase(out string savedTitle, out int savedCategory, out int savedPuzzle))
        {
            GUILayout.Space(6);
            DrawButtonGroup(area.width, ButtonHeight(0.06f),
                new GroupButton("Continue your case: " + savedTitle, () => game.OpenSavedCase(savedCategory, savedPuzzle)),
                new GroupButton(ChangeNameLabel, StartChangingNickname, topBarButton),
                new GroupButton(HowToPlayLabel, game.PlayPractice, topBarButton));
            GUILayout.Space(12);
        }
        else
        {
            DrawChangeNameButton(game);
            GUILayout.Space(12);
        }

        // Where the part above the cards ends (measured when drawn; used next frame)
        if (Event.current.type == EventType.Repaint) categoryHeaderBottom = GUILayoutUtility.GetLastRect().yMax;

        // The cards scroll when there are too many to fit (leave room on the right for the scrollbar).
        // The list is never taller than the room left in the popup, so it can scroll all the way to its end.
        float listRoom = area.height - categoryHeaderBottom - 4f;
        if (categoryHeaderBottom > 0f && listRoom > 50f) BeginPopupScroll(GUILayout.MaxHeight(listRoom));
        else BeginPopupScroll();
        int lastCategory = GameManager.LastCategoryIndex;
        for (int i = 0; i < PuzzleLibrary.Categories.Length; i++)
        {
            bool chosen = DrawCategoryCard(PuzzleLibrary.Categories[i], area.width - CategoryScrollbarRoom);
            MarkLastPlayed(i, lastCategory);
            if (chosen) game.ChooseCategory(i);
            GUILayout.Space(12);
        }
        // At the end of the list (not a fixed footer), so the cards get that room
        GUILayout.Label("More places to investigate are coming soon!", hintFoundText);
        MeasureList();
        EndPopupScroll();
        PlaceList(ref popupScroll);

        GUILayout.EndArea();
    }

    // ---------- Detective nickname ----------
    const string NicknameTitle = "What's your detective name?";
    const string NicknameInfo = "Type a nickname, not your full name. We'll call you Detective (your name)! "
                              + "It stays on this device. You can skip this.";

    static string ChangeNameLabel => PlayerProfile.HasNickname ? "Change name" : "Add a detective name";

    // The small "Change name" / "Add a detective name" button under the welcome line of the first screen
    // ...and next to it "How to play", which plays the practice case again
    const string HowToPlayLabel = "How to play";

    void DrawChangeNameButton(GameManager game)
    {
        string label = ChangeNameLabel;
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(label, topBarButton, GUILayout.Height(ButtonHeight(0.05f)))) StartChangingNickname();
        GUILayout.Space(12);
        if (GUILayout.Button(HowToPlayLabel, topBarButton, GUILayout.Height(ButtonHeight(0.05f)))) game.PlayPractice();
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    void StartChangingNickname()
    {
        changingNickname = true;
        nicknameDraft = PlayerProfile.Nickname;
        nicknameBoxNeedsFocus = true;
        popupScroll = Vector2.zero; // start at the top of the popup
    }

    // Save what was typed (an empty name counts as skipping) and go on to the mysteries
    void SubmitNickname()
    {
        PlayerProfile.Save(nicknameDraft);
        FinishNickname();
    }

    void FinishNickname()
    {
        changingNickname = false;
        nicknameDraft = "";
        GUI.FocusControl(null);
        HideNicknameKeyboard();
    }

    // Close the phone keyboard that the name box opened, so the category list underneath can be seen.
    // (Taking the cursor away from the box does not close it by itself.)
    void HideNicknameKeyboard()
    {
        if (nicknameEditor != null && nicknameEditor.keyboardOnScreen != null)
        {
            nicknameEditor.keyboardOnScreen.active = false;
            nicknameEditor.keyboardOnScreen = null;
        }
        nicknameEditor = null;
        nicknameBoxTapped = false;
        nicknameKeyboardWasUp = false;
    }

    // The popup that asks for the nickname. It is sized to fit its text, so nothing is ever cut off.
    void DrawNicknamePanel()
    {
        // Enter saves the name (checked before the box handles the key)
        Event e = Event.current;
        bool canSave = PlayerProfile.Clean(nicknameDraft) != "";
        if (e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) && canSave)
        {
            SubmitNickname();
            e.Use();
            return;
        }

        // Measure every line at the popup's width, then make the popup just tall enough
        const float padding = 25f, gap = 12f;
        // Wide enough on a landscape phone that the title and the help text take fewer lines, so the whole popup fits
        float width = Mathf.Min(Screen.width * 0.7f, Screen.height * 1.3f);
        float inner = width - padding * 2f;
        string preview = canSave ? "You will be: Detective " + PlayerProfile.Clean(nicknameDraft) : " ";
        float buttonHeight = ButtonHeight(0.07f);
        float fieldHeight = nicknameField.CalcHeight(new GUIContent("Ag"), inner);
        bool showRemove = changingNickname && PlayerProfile.HasNickname;
        int buttonRows = showRemove ? 3 : 2;
        float fieldTop = padding
                       + bigText.CalcHeight(new GUIContent(NicknameTitle), inner) + gap
                       + nicknameInfoText.CalcHeight(new GUIContent(NicknameInfo), inner) + gap;
        float previewBottom = fieldTop + fieldHeight + gap + centerText.CalcHeight(new GUIContent(preview), inner);
        float height = previewBottom + gap
                     + buttonRows * (buttonHeight + 8f) + 20f + padding  // a little room under the last button
                     + buttonRows * 8f + 16f; // the buttons' and labels' own margins (so the last button is not cut off)

        // On a phone the keyboard covers more than half of the screen. While it is open the popup only uses
        // the space above it, and everything in the popup scrolls (drag it with a finger). When the keyboard
        // first opens, the popup scrolls straight to the typing box, so the player can see the name they type.
        const float margin = 10f;
        float visibleBottom = Screen.height;
        bool keyboardUp = NicknameKeyboardShowing();
        if (keyboardUp) visibleBottom = Mathf.Max(KeyboardTopInGui(), Screen.height * 0.25f);
        float visibleHeight = visibleBottom - margin * 2f;
        if (!keyboardUp) visibleHeight = Screen.height * 0.95f;
        height = Mathf.Min(height, visibleHeight);
        float boxY = (visibleBottom - height) / 2f;

        if (keyboardUp && !nicknameKeyboardWasUp)
            popupScroll.y = Mathf.Max(0f, fieldTop - padding - gap); // the typing box at the top of what shows
        if (!keyboardUp && nicknameKeyboardWasUp)
            popupScroll = Vector2.zero; // keyboard closed: show the popup from the top again
        nicknameKeyboardWasUp = keyboardUp;

        Rect box = new Rect((Screen.width - width) / 2f, boxY, width, height);
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, padding));
        BeginPopupScroll(); // if the popup is taller than the space it has, it scrolls instead of being cut off
        GUILayout.Label(NicknameTitle, bigText);
        GUILayout.Space(gap);
        GUILayout.Label(NicknameInfo, nicknameInfoText);
        GUILayout.Space(gap);

        GUI.SetNextControlName(NicknameFieldName);
        nicknameDraft = GUILayout.TextField(nicknameDraft, PlayerProfile.MaxLength, nicknameField, GUILayout.Height(fieldHeight));
        // Remember Unity's editor for this box (it holds the phone keyboard), so the keyboard can be closed later
        if (GUI.GetNameOfFocusedControl() == NicknameFieldName && GUIUtility.keyboardControl != 0)
            nicknameEditor = (TextEditor)GUIUtility.GetStateObject(typeof(TextEditor), GUIUtility.keyboardControl);
        // A tap on the box opens the phone's keyboard (rawType: the box itself has already used the tap)
        if (e.rawType == EventType.MouseDown && GUILayoutUtility.GetLastRect().Contains(e.mousePosition))
            nicknameBoxTapped = true;
        if (nicknameBoxNeedsFocus && e.type == EventType.Repaint)
        {
            GUI.FocusControl(NicknameFieldName);
            nicknameBoxNeedsFocus = false;
        }
        GUILayout.Space(gap);
        GUILayout.Label(preview, labelText);
        GUILayout.Space(gap);

        GUI.enabled = canSave;
        if (GUILayout.Button("Save my name", GUILayout.Height(buttonHeight))) SubmitNickname();
        GUI.enabled = true;
        GUILayout.Space(8);
        if (changingNickname)
        {
            if (GUILayout.Button("Cancel", GUILayout.Height(buttonHeight))) FinishNickname();
            if (showRemove)
            {
                GUILayout.Space(8);
                if (GUILayout.Button("Remove my name", GUILayout.Height(buttonHeight))) { PlayerProfile.Skip(); FinishNickname(); }
            }
        }
        else if (GUILayout.Button("Skip", GUILayout.Height(buttonHeight)))
        {
            PlayerProfile.Skip();
            FinishNickname();
        }
        GUILayout.Space(20f); // a little room under the last button
        EndPopupScroll();
        GUILayout.EndArea();
    }

    // True while the phone's keyboard is (most likely) open for the nickname box.
    // Some phones never report the keyboard as visible, so a tap on the box also counts, for as long as
    // the box keeps the typing cursor (pressing Done or Back on the keyboard takes it away).
    bool NicknameKeyboardShowing()
    {
        if (!Touch || !TouchScreenKeyboard.isSupported) return false;
        bool boxHasCursor = GUI.GetNameOfFocusedControl() == NicknameFieldName;
        if (!boxHasCursor) nicknameBoxTapped = false;
        return TouchScreenKeyboard.visible || (nicknameBoxTapped && boxHasCursor);
    }

    // Where the top of the phone's on-screen keyboard is, in the UI's own coordinates (from the top)
    float KeyboardTopInGui()
    {
        float keyboardHeight = TouchScreenKeyboard.visible ? TouchScreenKeyboard.area.height : 0f;
        // Some phones don't report the keyboard's size: assume a typical one
        // (a Pixel's keyboard covers about 63% of the screen in landscape)
        if (keyboardHeight < 1f) keyboardHeight = Screen.height * (Screen.width > Screen.height ? 0.66f : 0.42f);
        keyboardHeight = Mathf.Min(keyboardHeight, Screen.height * 0.75f);
        return ScreenToGui(new Vector2(0f, keyboardHeight)).y; // keyboardHeight pixels up from the bottom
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
        if (category.AllSolved) return "All " + category.Count + " puzzles solved!  " + (Touch ? "Tap" : "Click") + " to replay any of them.";
        string next = category.Puzzles[category.SolvedCount].Title;
        return "Solved " + category.SolvedCount + " of " + category.Count + "   -   Next: " + next;
    }

    // The puzzle list of the chosen category: one row per puzzle with its difficulty, best stars
    // and a Play button. Solved puzzles can be replayed; only the next unsolved one is new; later ones are locked.
    void DrawPuzzleListPanel(GameManager game)
    {
        PuzzleCategory category = game.CurrentCategory;
        Rect box = MenuPanelRect(0.8f, 0.85f);
        DrawPanel(box);
        Rect area = Shrink(box, 25);
        GUILayout.BeginArea(area);
        GUILayout.Label(category.Title, bigText);
        GUILayout.Label("Pick a mystery. Play solved ones again to win more stars!", centerText);
        GUILayout.Space(12);

        // The rows scroll if there are more puzzles than fit on the screen
        puzzleListScroll = GUILayout.BeginScrollView(ScrollWithFinger(ListPuzzles, puzzleListScroll));
        int lastPuzzle = GameManager.LastPuzzleIndex(category);
        for (int i = 0; i < category.Count; i++)
        {
            DrawPuzzleRow(game, category, i, area.width - ScrollBarRoom);
            MarkLastPlayed(i, lastPuzzle);
            GUILayout.Space(8);
        }
        MeasureList();
        GUILayout.EndScrollView();
        PlaceList(ref puzzleListScroll);
        RememberListArea(ListPuzzles);

        GUILayout.Space(10);
        // "Continue: (next puzzle)" and "Back to mysteries", side by side when they fit
        float buttonHeight = ButtonHeight(0.07f);
        var buttons = new List<GroupButton>();
        if (!category.AllSolved)
        {
            // Quick way to carry on with the next new puzzle
            string next = category.Puzzles[category.NextPuzzleIndex].Title;
            int nextIndex = category.NextPuzzleIndex;
            buttons.Add(new GroupButton("Continue: " + next, () => game.PlayPuzzle(nextIndex)));
        }
        buttons.Add(new GroupButton("Back to mysteries", game.BackToCategories));
        DrawButtonGroup(area.width, buttonHeight, buttons.ToArray());
        GUILayout.EndArea();
    }

    // One puzzle row:  "1. The Missing Cake   [glasses]   [stars]   [Play again]"
    void DrawPuzzleRow(GameManager game, PuzzleCategory category, int index, float width)
    {
        float rowHeight = ButtonHeight(PuzzleRowHeight) + (Touch ? 20f : 0f); // its Play button is finger-sized on a phone
        bool unlocked = category.IsUnlocked(index);
        bool solved = category.IsSolved(index);
        bool isNext = unlocked && !solved; // the new puzzle waiting to be solved

        // Place everything from the right: button, then stars, then magnifying glasses; the title gets the rest.
        // Sizes come from the usual row height, so every row's icons line up even when a row grows.
        float icon = (rowHeight - 20f) * 0.55f;
        float buttonWidth = (width - 20f) * 0.18f;
        float titleWidth = (width - 20f) - buttonWidth - 20f - icon * GameManager.MaxStars - 25f - icon * MaxDifficulty - 10f;

        // A title too long for one line (small phones) wraps onto more lines, and the row grows to fit it
        Puzzle puzzle = category.Puzzles[index];
        string title = (index + 1) + ".  " + puzzle.Title;
        GUIStyle titleStyle = unlocked ? rowTitleText : rowLockedText;
        if (titleStyle.CalcSize(new GUIContent(title)).x > titleWidth)
        {
            titleStyle = unlocked ? rowTitleWrapText : rowLockedWrapText;
            rowHeight = Mathf.Max(rowHeight, titleStyle.CalcHeight(new GUIContent(title), titleWidth) + 24f);
        }

        Rect row = GUILayoutUtility.GetRect(width, rowHeight, GUILayout.Width(width), GUILayout.Height(rowHeight));
        DrawPanel(row, !unlocked ? LockedRowColor : (isNext ? NextRowColor : CardColor));

        Rect inside = Shrink(row, 10);
        float iconY = inside.center.y - icon / 2f;
        Rect button = new Rect(inside.xMax - buttonWidth, inside.y, buttonWidth, inside.height);
        float starsX = button.x - 20f - icon * GameManager.MaxStars;
        float glassesX = starsX - 25f - icon * MaxDifficulty;
        Rect titleRect = new Rect(inside.x, inside.y, glassesX - 10f - inside.x, inside.height);

        GUI.Label(titleRect, title, titleStyle);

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
        if (GUILayout.Button("Back to puzzle list", GUILayout.Height(Touch ? Mathf.Max(height, TapHeight) : height))) game.BackToPuzzleList();
    }

    // Button that goes back to the category screen (used at the bottom of the puzzle list)
    void BackToCategoriesButton(GameManager game, float height)
    {
        GUILayout.Space(8);
        if (GUILayout.Button("Back to mysteries", GUILayout.Height(Touch ? Mathf.Max(height, TapHeight) : height))) game.BackToCategories();
    }

    // Intro story of the current puzzle with a Start button
    void DrawStoryPanel(GameManager game)
    {
        Rect box = CenteredRect(0.75f, 0.88f);
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 25));
        BeginPopupScroll(); // long stories scroll instead of being cut off
        GUILayout.Label(game.CurrentCategory.Title + "   -   " + PuzzleNumberText(game), centerText);
        GUILayout.Label(game.CurrentPuzzle.Title, bigText);
        DrawDifficulty(game.CurrentPuzzle.Difficulty);
        DrawBestStars(game);
        GUILayout.Space(15);
        GUILayout.Label(TouchInput.Words(game.CurrentPuzzle.Story), popupText);
        DrawMeetTheSuspects(game, Shrink(box, 25).width - CategoryScrollbarRoom);
        GUILayout.Space(12);
        GUILayout.Label(ControlsText, popupText);
        EndPopupScroll();
        GUILayout.Space(10);
        // First time: "Start". Opened again later with P or the Story button: "Continue" (clues found are kept)
        if (greetingText != "") GUILayout.Label(greetingText, centerText); // the words of the last "Say hello"

        // Up to 4 buttons, side by side when they fit (see DrawButtonGroup); the main one comes first
        var buttons = new List<GroupButton>();
        if (game.CanResume)
        {
            // This case was started before: carry on, or begin again
            int found = game.IsTask ? game.ResumeStepsDone : game.ResumeCluesFound;
            string done = game.IsTask ? (found == 1 ? " step done" : " steps done") : (found == 1 ? " clue found" : " clues found");
            string carryOn = "Continue my case" + (found > 0 ? " (" + found + done + ")" : "");
            buttons.Add(new GroupButton(carryOn, game.ContinueSavedCase));
            buttons.Add(new GroupButton("Start again", game.StartCaseAgain));
        }
        else
        {
            // First time: "Start". Opened again later with P or the Story button: "Continue" (clues found are kept)
            string startLabel = game.HasStarted ? (Touch ? "Continue" : "Continue (P)") : "Start";
            buttons.Add(new GroupButton(startLabel, game.StartGame));
        }

        // Phones: once the tutorial has been seen, it can be played again from here (not needed in the practice case)
        if (Touch && !game.IsTask && !game.IsPractice && !coachRunning && PlayerPrefs.GetInt(TutorialDoneKey, 0) == 1)
        {
            buttons.Add(new GroupButton("How to play", () =>
            {
                ReplayTutorial();
                if (game.CanResume) game.ContinueSavedCase(); // keep the clues already found
                else game.StartGame();
            }));
        }
        buttons.Add(new GroupButton(game.IsPractice ? "Skip practice" : "Back to puzzle list", game.BackToPuzzleList));
        DrawButtonGroup(Shrink(box, 25).width, ButtonHeight(0.07f), buttons.ToArray());
        GUILayout.EndArea();
    }

    // ---------- "Meet the suspects" cards on the story screen ----------
    const int SuspectCardsPerRow = 4;          // up to 4 cards side by side
    const float SuspectCardGap = 10f;          // space between two cards (pixels)
    const float SuspectCardPadding = 8f;       // space inside a card, round its photo and text (pixels)
    const float SuspectPhotoMaxHeight = 0.2f;  // a photo is never taller than this part of the screen
    static readonly Color SuspectCardColor = new Color(0.17f, 0.22f, 0.36f, 1f); // same navy as the category cards
    static readonly Color PhotoMissingColor = new Color(0.3f, 0.36f, 0.5f, 1f);  // shown until the photo is ready

    // Introduce everyone in this puzzle: a photo of their face, their name, who they are,
    // a few words about them and a "Say hello" button that plays their greeting.
    void DrawMeetTheSuspects(GameManager game, float width)
    {
        if (game.Suspects == null || game.Suspects.Length == 0) return;

        GUILayout.Space(16);
        GUILayout.Label(game.CurrentPuzzle.PeopleHeading, popupCenterText);
        GUILayout.Label(TouchInput.Words("Get to know everyone before you start. Click \"Say hello\" to hear them!"), hintFoundText);
        GUILayout.Space(6);

        int perRow = Mathf.Min(SuspectCardsPerRow, game.Suspects.Length);
        float cardWidth = (width - SuspectCardGap * (perRow - 1)) / perRow;

        for (int first = 0; first < game.Suspects.Length; first += perRow)
        {
            int last = Mathf.Min(first + perRow, game.Suspects.Length);

            // Every card in a row is as tall as the tallest one, so the row looks neat
            float cardHeight = 0f;
            for (int i = first; i < last; i++) cardHeight = Mathf.Max(cardHeight, SuspectCardHeight(game.Suspects[i], cardWidth));

            GUILayout.BeginHorizontal();
            for (int i = first; i < last; i++)
            {
                if (i > first) GUILayout.Space(SuspectCardGap);
                DrawSuspectCard(game, game.Suspects[i], cardWidth, cardHeight);
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            GUILayout.Space(SuspectCardGap);
        }
    }

    // How big the photo on a card is (square)
    float SuspectPhotoSize(float cardWidth)
    {
        return Mathf.Min(cardWidth - SuspectCardPadding * 2f, Screen.height * SuspectPhotoMaxHeight);
    }

    // The place of the category being played (e.g. "party"), so people are introduced the right way there
    static string CurrentPlace()
    {
        GameManager game = GameManager.Instance;
        return game != null && game.CurrentCategory != null ? game.CurrentCategory.PlaceName : null;
    }

    // Height of the "Say hello" button
    float GreetingButtonHeight => ButtonHeight(0.045f);

    // How tall one card must be to fit its photo, texts and button
    float SuspectCardHeight(SuspectNPC suspect, float cardWidth)
    {
        float textWidth = cardWidth - SuspectCardPadding * 2f;
        CharacterInfo.Info info = CharacterInfo.Get(suspect.suspectName, CurrentPlace());
        float height = SuspectCardPadding * 2f + SuspectPhotoSize(cardWidth) + CardLineGap;
        height += cardTitleText.CalcHeight(new GUIContent(suspect.suspectName), textWidth);
        if (info != null)
        {
            height += cardProgressText.CalcHeight(new GUIContent(info.role), textWidth);
            height += normalText.CalcHeight(new GUIContent(info.about), textWidth) + CardLineGap;
            height += GreetingButtonHeight + CardLineGap;
        }
        return height;
    }

    // One introduction card: photo, name, role, about, "Say hello"
    void DrawSuspectCard(GameManager game, SuspectNPC suspect, float cardWidth, float cardHeight)
    {
        Rect card = GUILayoutUtility.GetRect(cardWidth, cardHeight, GUILayout.Width(cardWidth), GUILayout.Height(cardHeight));
        DrawPanel(card, SuspectCardColor);

        float x = card.x + SuspectCardPadding;
        float y = card.y + SuspectCardPadding;
        float textWidth = cardWidth - SuspectCardPadding * 2f;

        // The face photo, in the middle of the card (a plain square until the photo is ready)
        float photoSize = SuspectPhotoSize(cardWidth);
        Rect photoRect = new Rect(card.center.x - photoSize / 2f, y, photoSize, photoSize);
        Texture photo = game.Portraits != null ? game.Portraits.PhotoOf(suspect.suspectName) : null;
        if (photo != null) GUI.DrawTexture(photoRect, photo, ScaleMode.ScaleAndCrop);
        else DrawSolidRect(photoRect, PhotoMissingColor);
        y += photoSize + CardLineGap;

        // Name, then who they are and a few words about them
        y = CardLine(suspect.suspectName, cardTitleText, x, y, textWidth);
        CharacterInfo.Info info = CharacterInfo.Get(suspect.suspectName, CurrentPlace());
        if (info == null) return;
        y = CardLine(info.role, cardProgressText, x, y, textWidth);
        CardLine(info.about, normalText, x, y, textWidth);

        // "Say hello": they say their greeting out loud, and the words appear above the Start button
        Rect button = new Rect(x, card.yMax - SuspectCardPadding - GreetingButtonHeight, textWidth, GreetingButtonHeight);
        if (GUI.Button(button, "Say hello"))
        {
            game.PlayGreeting(CharacterInfo.GreetingVoice(suspect.suspectName, CurrentPlace()));
            greetingText = suspect.suspectName + ": \"" + info.greeting + "\"";
        }
    }

    // Draw one wrapped piece of text on a card and return where the next line starts
    float CardLine(string text, GUIStyle style, float x, float y, float width)
    {
        GUIContent content = new GUIContent(text);
        float height = style.CalcHeight(content, width);
        GUI.Label(new Rect(x, y, width, height), content, style);
        return y + height;
    }

    // The words of the last "Say hello" on the story screen, shown above the Start button
    string greetingText = "";

    // Start the scrolling part of a popup: everything until EndPopupScroll() scrolls with the mouse
    // wheel (or the scroll bar) when it is taller than the popup. Only an up/down bar is shown.
    void BeginPopupScroll(params GUILayoutOption[] options)
    {
        popupScroll = GUILayout.BeginScrollView(ScrollWithFinger(ListPopup, popupScroll), false, false, GUIStyle.none, GUI.skin.verticalScrollbar, options);
    }

    // End the scrolling part of a popup (the buttons drawn after it always stay visible)
    void EndPopupScroll()
    {
        GUILayout.EndScrollView();
        RememberListArea(ListPopup);
    }

    // ---------- Panels that grow to fit their words ----------
    // A panel with a scrolling part can be drawn a little taller, by as much as its words need, so nothing is
    // hidden below the bottom edge. Each frame it measures how much was missing and grows by that on the next
    // frame (never past a set height: after that, its words scroll as before).
    readonly Dictionary<string, float> fitExtra = new Dictionary<string, float>();    // how much taller each panel is drawn now
    readonly Dictionary<string, float> fitMostExtra = new Dictionary<string, float>(); // the most it may grow
    float fitContentHeight;        // height of the words inside the scrolling part, measured by EndFitContent
    int scrollPopupToEndFrames;    // > 0: keep the answer panel scrolled to its end (to show why an answer was wrong)
    const float FitShrinkSlack = 30f; // only shrink back when this much room is spare, so the size does not flicker
    const float FitMarginRoom = 10f;  // the last button's outer margin is not in the measured height: room for it

    // The panel's rectangle, made taller by what it was missing, up to maxHeight.
    // centred: it grows up and down evenly; otherwise it keeps its top and grows downward.
    Rect GrowToFit(string key, Rect box, float maxHeight, bool centred)
    {
        float most = Mathf.Max(0f, maxHeight - box.height);
        fitMostExtra[key] = most;
        fitExtra.TryGetValue(key, out float extra);
        extra = Mathf.Min(extra, most);
        box.height += extra;
        if (centred) box.y -= extra / 2f;
        return box;
    }

    // Put these around everything inside a scrolling part, to measure how tall it is
    void BeginFitContent() => GUILayout.BeginVertical();
    void EndFitContent()
    {
        GUILayout.EndVertical();
        if (Event.current.type == EventType.Repaint) fitContentHeight = GUILayoutUtility.GetLastRect().height;
    }

    // Call just after the scroll view ends: compares the words' height with the room shown, and remembers
    // how much taller the panel must be next frame
    void MeasureFit(string key)
    {
        if (Event.current.type != EventType.Repaint) return;
        float shown = GUILayoutUtility.GetLastRect().height;
        float missing = fitContentHeight + FitMarginRoom - shown;
        fitExtra.TryGetValue(key, out float extra);
        fitMostExtra.TryGetValue(key, out float most);
        if (missing > 0.5f || missing < -FitShrinkSlack) extra = Mathf.Clamp(extra + missing, 0f, most);
        fitExtra[key] = extra;

        // After a wrong answer, show the end of the answer panel (who protested and why), even if it still scrolls
        if (key == FitAccuse && scrollPopupToEndFrames > 0)
        {
            popupScroll.y = Mathf.Max(0f, fitContentHeight - shown);
            scrollPopupToEndFrames--;
        }
    }

    const string FitHints = "hints", FitNotebook = "notebook", FitAccuse = "accuse", FitSolved = "solved";

    // A button whose words wrap, tall enough for all its lines (inside a scrolling list GUILayout can guess one line too few)
    GUILayoutOption[] WrapButtonSize(string label, float width)
    {
        // Measured a little narrower than the button, so a line that only just fits is not missed
        float height = wrapButton.CalcHeight(new GUIContent(label), width - 20f);
        if (Touch) height = Mathf.Max(height, TapHeight);
        return new[] { GUILayout.MinHeight(height) };
    }

    // A centred row like "Difficulty: [glass][faint][faint] Easy"
    void DrawDifficulty(PuzzleDifficulty difficulty)
    {
        float iconSize = Screen.height * 0.045f; // icons grow with the window, like the text

        // The row is as tall as the taller of the icons and the text, so neither gets cut off
        float rowHeight = Mathf.Max(iconSize, inlineText.CalcSize(new GUIContent("Medium")).y);

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace(); // pushes the row to the middle
        FixedLabel("Difficulty: ", rowHeight);
        for (int i = 1; i <= MaxDifficulty; i++)
        {
            // Each icon sits in the middle of a row-tall slot, so icons and text line up
            Rect slot = GUILayoutUtility.GetRect(iconSize, rowHeight, GUILayout.Width(iconSize), GUILayout.Height(rowHeight));
            DrawMagnifier(new Rect(slot.x, slot.center.y - iconSize / 2f, iconSize, iconSize), i <= (int)difficulty);
        }
        FixedLabel("  " + difficulty, rowHeight); // "Easy", "Medium" or "Hard"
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
        if (game.IsPractice) return; // practice gives no stars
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
        if (game.IsPractice) return "Great job, detective!";
        if (game.StarsEarned >= GameManager.MaxStars) return "Perfect detective work! No hints and no wrong answers.";
        return "You earned " + game.StarsEarned + " of " + GameManager.MaxStars + " stars. Play it again without hints or wrong answers to get 3!";
    }

    // Category card: a star and "5 / 9" on the right side of the title line
    void DrawStarTotal(PuzzleCategory category, Rect titleLine)
    {
        string text = category.TotalStars + " / " + category.MaxStars;
        // A few spare pixels: the style word-wraps, so an exact width can push "60" onto a hidden line
        float textWidth = cardTitleText.CalcSize(new GUIContent(text)).x + 6f;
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

    // A label exactly as wide as its text, on one line (it never wraps, so it is never cut off)
    void FixedLabel(string text, float height)
    {
        float width = inlineText.CalcSize(new GUIContent(text)).x + InlineTextPadding;
        GUILayout.Label(text, inlineText, GUILayout.Width(width), GUILayout.Height(height));
    }

    // Draw a white magnifying glass (round frame, see-through glass, handle) into a small texture.
    // It is white so GUI.color can tint it gold or grey.
    public static Texture2D MakeMagnifierTexture() => MakeMagnifierTexture(MagnifierTextureSize);

    // size = pixels (the loading screen draws it big, so it asks for a bigger picture)
    public static Texture2D MakeMagnifierTexture(int size)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp; // no specks from the opposite edge when drawn turned
        texture.filterMode = FilterMode.Bilinear;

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
                // Each part fades out over one pixel at its edge, so the edges are smooth (not jagged)
                float frame = Mathf.Clamp01(frameOuter - fromCentre + 0.5f) * Mathf.Clamp01(fromCentre - frameInner + 0.5f);
                float glass = 0.25f * Mathf.Clamp01(frameInner - fromCentre + 0.5f);   // the glass, lightly visible
                float handle = Mathf.Clamp01(handleWidth - DistanceToSegment(p, handleStart, handleEnd) + 0.5f);
                float alpha = Mathf.Max(frame, Mathf.Max(glass, handle)); // see-through everywhere else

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
        if (game.IsPractice) return "Practice case";
        return "Puzzle " + (game.PuzzleIndex + 1) + " of " + game.CurrentCategory.Count;
    }

    // ---------- The message box at the bottom of the screen (clue texts and what people say) ----------
    const float MessageBoxBottom = 0.94f;     // its bottom edge, as a fraction of the screen's height
    const float MessageBoxMinHeight = 0.2f;   // its usual height (a short message)
    const float MessageBoxMaxHeight = 0.5f;   // it never grows taller than half the screen
    const float MessagePadding = 12f;         // space between the box's edge and the words
    const int SmallestMessageFont = 12;       // a very long message may shrink its letters, but never smaller than this

    // The clue text / dialogue box, with the speaker's face photo on the left. A long message makes the box grow
    // upwards so every line can be read (and, if it is VERY long, the letters get a little smaller to fit).
    void DrawMessageBox(GameManager game, float w, float h)
    {
        Texture photo = messageSpeaker != null && game.Portraits != null ? game.Portraits.PhotoOf(messageSpeaker.suspectName) : null;
        float photoSize = h * MessageBoxMinHeight - MessagePadding * 2f;  // the photo stays the usual size
        // On a phone the box moves right, so the joystick on the lower left stays free
        float boxLeft = Touch ? w * 0.27f : w * 0.1f;
        float boxWidth = Touch ? w * 0.71f : w * 0.8f;
        float textWidth = boxWidth - MessagePadding * 2f - (photo != null ? photoSize + 14f : 0f);

        // How tall the words need to be, at the normal size; if even the tallest box is too short, shrink the letters
        GUIStyle style = messageText;
        GUIContent content = new GUIContent(message);
        float maxTextHeight = h * MessageBoxMaxHeight - MessagePadding * 2f;
        float textHeight = style.CalcHeight(content, textWidth);
        if (textHeight > maxTextHeight)
        {
            style = new GUIStyle(messageText);
            while (style.fontSize > SmallestMessageFont && style.CalcHeight(content, textWidth) > maxTextHeight)
                style.fontSize--;
            textHeight = style.CalcHeight(content, textWidth);
        }

        float boxHeight = Mathf.Clamp(textHeight + MessagePadding * 2f, h * MessageBoxMinHeight, h * MessageBoxMaxHeight);
        Rect box = new Rect(boxLeft, h * MessageBoxBottom - boxHeight, boxWidth, boxHeight);
        DrawPanel(box);
        Rect textArea = Shrink(box, MessagePadding);
        if (photo != null)
        {
            Rect photoRect = new Rect(textArea.x, textArea.y, photoSize, photoSize);
            DrawSolidRect(Shrink(photoRect, -PanelBorder), PanelBorderColor); // a gold frame round the photo
            GUI.DrawTexture(photoRect, photo, ScaleMode.ScaleAndCrop);
            textArea.xMin += photoSize + 14f;
        }
        GUI.Label(textArea, message, style); // the whole message at once
    }

    // Everything shown while exploring: counter, crosshair, prompt, message, accuse button
    // Where the clue counter goes: the top middle. On a narrow window the top-left buttons may reach the middle:
    // then it moves just below them.
    Rect CounterRect()
    {
        Rect counter = new Rect(Screen.width * 0.37f, Screen.height * 0.02f, Screen.width * 0.26f, Screen.height * 0.06f);
        Rect lastTopButton = NotebookButtonRect();
        if (lastTopButton.xMax + TopBarGap > counter.x) counter.y = lastTopButton.yMax + TopBarGap;
        return counter;
    }

    void DrawHud(GameManager game)
    {
        float w = Screen.width, h = Screen.height;
        if (!game.AllCluesFound) answerButtonRect = Rect.zero; // no question button yet

        // Clue counter at the top, on its own solid panel.
        // On a narrow window the top-left buttons may reach the middle: then the counter moves just below them.
        Rect counter = CounterRect();
        float topBarEnd = NotebookButtonRect().xMax;
        string counterText = game.IsTask
            ? game.CurrentPuzzle.TaskCounterText + ": " + game.TaskStepsDone + "/" + game.TotalTaskSteps
            : "Clues found: " + game.CluesFound + "/" + game.TotalClues;
        LabelOnPanel(counter, counterText);

        // In a task, a short note under the counter (for example "Holding: the ladle")
        // The panel grows taller when a long note wraps onto two lines, so no words get cut off
        if (game.IsTask && game.TaskNote != "")
        {
            string note = TouchInput.Words(game.TaskNote);
            float oneLine = counter.height * 0.85f;
            float textHeight = centerText.CalcHeight(new GUIContent(note), counter.width) + oneLine * 0.3f; // a little space above and below
            LabelOnPanel(new Rect(counter.x, counter.yMax + TopBarGap, counter.width, Mathf.Max(oneLine, textHeight)), note);
        }

        // In a mystery: while someone has something new to say ("ask again"), an orange reminder stays on screen
        // under the counter, so the player doesn't forget (even when that person is out of sight)
        if (!game.IsTask && game.Suspects != null)
            foreach (SuspectNPC suspect in game.Suspects)
            {
                if (!suspect.HasNewLineWaiting) continue;
                string words = "! " + suspect.suspectName + " has something NEW to say - go and ask again!";
                float width = counter.width * 1.5f;
                float height = Mathf.Max(counter.height * 0.85f, centerText.CalcHeight(new GUIContent(words), width) + counter.height * 0.3f); // room for 2 lines
                Rect reminder = new Rect(counter.x - counter.width * 0.25f, counter.yMax + TopBarGap, width, height);
                LabelOnPanel(reminder, words, HintBlinkColor);

                // On a phone the sign is a button: the player walks to that person and asks them again
                if (Touch && !game.MouseFree && game.Player != null)
                {
                    Rect tapArea = new Rect(reminder.x, reminder.y, reminder.width, Mathf.Max(reminder.height, TapHeight));
                    IsAButton(tapArea); // a finger on it doesn't tap the clue or the floor behind it
                    if (GUI.Button(tapArea, GUIContent.none, GUIStyle.none)) game.Player.GoToPerson(suspect);
                }
                break;
            }

        // Is the player looking at something they can inspect or talk to?
        PlayerController player = game.Player;
        bool hasTarget = player != null && player.CurrentTarget != null;

        // Big, bold crosshair in the middle so the player knows where they are aiming.
        // Its fill blinks between bright red and bright yellow so it is always easy to spot. It never changes
        // colour when aiming at a clue, so it cannot give clues away.
        // (On a phone there is nothing to aim: the player taps what they want to inspect, so no crosshair.)
        if (!Touch) DrawCrosshair(w / 2f, h / 2f, IsBlinkOn(CrosshairBlinksPerSecond) ? CrosshairColor : BlinkColor);

        // A sparkling clue that is out of view: a sign shows which way to turn
        if (!game.MouseFree) DrawSparkleArrow(game);

        // "Press E to talk" prompt when looking at a suspect (clues have no prompt of their own)
        string prompt = hasTarget ? TouchInput.Words(PromptFor(player.CurrentTarget)) : "";
        if (prompt != "")
        {
            LabelOnPanel(new Rect(w * 0.3f, h * 0.56f, w * 0.4f, h * 0.06f), prompt);
        }

        // On a phone: the joystick under the left thumb, and "Take apart" while holding a jar with its lid
        if (Touch && !game.MouseFree)
        {
            DrawJoystick();
            DrawTakeApartButton();
            DrawZoomButton(game);
            DrawTutorial(game);
        }

        // The top-left buttons (on a phone, fingers starting on them don't walk or look)
        IsAButton(BackButtonRect());
        IsAButton(HintsButtonRect());
        IsAButton(StoryButtonRect());
        IsAButton(NotebookButtonRect());
        if (Touch) IsAButton(FpsTapZone()); // taps on "Clues found" (the hidden counter's switch) don't walk

        // Hints button in the top-left corner (click it with the mouse free, or press H)
        DrawHintsButtonAndPanel(game);

        // Story button next to the Hints button, to read the puzzle's story again
        if (GUI.Button(StoryButtonRect(), StoryButtonText, topBarButton)) OpenStory(game);

        // Notebook button next to the Story button, and the notebook itself when it is open
        if (GUI.Button(NotebookButtonRect(), NotebookButtonText, topBarButton)) ToggleNotebook(game);
        DrawNotebookFlash(); // one orange flash over it when a clue has just been written in it
        if (showNotebook) DrawNotebook(game);

        // Back button in the top-left corner: leave the puzzle and go back to the category screen
        if (GUI.Button(BackButtonRect(), BackButtonText, topBarButton)) AskToLeave(game);
        if (confirmLeave) DrawLeaveQuestion(game);

        // Clue text / dialogue box at the bottom, with the speaker's face photo on the left
        if (Time.time < messageHideTime)
            DrawMessageBox(game, w, h);

        // "Show answer" (opened from the Hints panel)
        if (answerPanel != AnswerPanel.Closed) DrawAnswerPanel(game);

        // Accuse button once every clue is found
        if (game.AllCluesFound)
        {
            // Wide enough for the whole question: it grows to the left (up to the clue counter), and a
            // question that is still too long wraps onto two lines, with the button growing taller
            GUIContent question = new GUIContent(game.CurrentPuzzle.QuestionForPlayer);
            GUIStyle answerStyle = WrappingCopy(GUI.skin.button);
            float rightEdge = w * 0.98f;
            bool counterOnTopRow = counter.y <= h * 0.02f + 0.5f;
            float leftLimit = (counterOnTopRow ? counter.xMax : topBarEnd) + TopBarGap;
            float minWidth = w * 0.25f;
            float maxWidth = Mathf.Max(minWidth, rightEdge - leftLimit);
            float width = Mathf.Min(Mathf.Max(GUI.skin.button.CalcSize(question).x + TopBarTextPadding, minWidth), maxWidth);
            float height = Mathf.Max(ButtonHeight(0.08f), answerStyle.CalcHeight(question, width) + 8f);
            Rect button = new Rect(rightEdge - width, h * 0.02f, width, height);
            answerButtonRect = button;
            IsAButton(button);
            if (GUI.Button(button, question, answerStyle)) OpenAccusePanel(game);

            // Blinking hint so the player notices how to give their answer (Tab, or the button on a phone)
            if (!game.MouseFree)
            {
                Rect hint = new Rect(w - w * 0.32f, button.yMax + h * 0.01f, w * 0.3f, h * 0.07f);
                Color hintColor = IsBlinkOn(HintBlinksPerSecond) ? HintBlinkColor : PanelColor;
                LabelOnPanel(hint, Touch ? "Tap the button above to answer!" : "Press TAB to give answer", hintColor);

                // On a phone the blinking note looks like a button, so tapping it answers too
                if (Touch)
                {
                    IsAButton(hint); // a finger starting on it doesn't walk or look around
                    if (GUI.Button(hint, GUIContent.none, GUIStyle.none)) OpenAccusePanel(game);
                }
            }
        }
        else if (game.MouseFree && !Touch) // (a phone has no mouse to free)
        {
            LabelOnPanel(new Rect(w * 0.3f, h * 0.09f, w * 0.4f, h * 0.05f), "Mouse free - press Tab to keep exploring");
        }
    }

    // The detective notebook: every clue found so far and everything the suspects said, so the
    // player can compare them (for example times and stories). It scrolls when it gets long.
    void DrawNotebook(GameManager game)
    {
        // If the player pressed Tab to lock the mouse again, they chose to keep exploring: close it
        if (!game.MouseFree) { showNotebook = false; return; }

        Rect box = NotebookPanelRect();
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 15));
        GUILayout.Label("Detective notebook", centerText);
        notebookScroll = GUILayout.BeginScrollView(ScrollWithFinger(ListNotebook, notebookScroll), false, false, GUIStyle.none, GUI.skin.verticalScrollbar);
        // Everything inside is kept to the panel's width (minus room for the scrollbar), so long lines wrap
        // onto the next line instead of being cut off on the right
        GUILayout.BeginVertical(GUILayout.Width(NotebookTextWidth()));

        if (game.IsTask) DrawTaskInNotebook(game);
        else
        {
            DrawChecklistInNotebook(game);
            GUILayout.Space(10);
            DrawCluesInNotebook(game);
            DrawShowMeAClue(game);
            if (game.HasTips)
            {
                GUILayout.Space(10);
                DrawTipsInNotebook(game);
            }
        }

        GUILayout.Space(10);
        GUILayout.Label("What people said:", cardProgressText);
        for (int i = 0; i < game.Statements.Count; i++)
            GUILayout.Label((i < statementsReadBeforeOpening ? "- " : NewTag) + game.Statements[i], normalText);
        if (game.Statements.Count == 0) GUILayout.Label("(talk to the suspects)", hintFoundText);

        GUILayout.EndVertical();
        if (Event.current.type == EventType.Repaint) fitContentHeight = GUILayoutUtility.GetLastRect().height;
        GUILayout.EndScrollView();
        MeasureFit(FitNotebook);
        RememberListArea(ListNotebook);
        GUILayout.Label(TouchInput.Words("Press N or click outside to close."), hintFoundText);
        GUILayout.EndArea();
    }

    // The notebook's list of clues found so far
    void DrawCluesInNotebook(GameManager game)
    {
        GUILayout.Label("Clues found (" + game.CluesFound + " of " + game.TotalClues + "):", cardProgressText);
        bool anyClue = false;
        foreach (ClueObject clue in game.Clues)
        {
            if (!clue.IsFound) continue;
            GUILayout.Label((readBeforeOpening.Contains(clue) ? "- " : NewTag) + TouchInput.Words(clue.clueText), normalText);
            anyClue = true;
        }
        if (!anyClue) GUILayout.Label("(none yet)", hintFoundText);
    }

    // ---------- Suspect checklist and detective tips (in the notebook) ----------
    const string MarkNotThem = "X  NOT THEM", MarkMaybe = "!  MAYBE!", MarkNotSure = "?";   // what the box next to a name says
    const float NotebookScrollbarRoom = 22f; // space kept free on the right of the notebook for its scrollbar (pixels)

    // How wide the notebook's words and buttons are (the panel, minus its padding and the scrollbar's room)
    float NotebookTextWidth() => NotebookPanelRect().width - 30f - NotebookScrollbarRoom;

    // The suspect checklist: one row per suspect, with a box to click (not sure -> NOT THEM -> MAYBE!).
    // Someone the game has cleared (after a wrong answer or a detective tip) is crossed out, with the reason.
    void DrawChecklistInNotebook(GameManager game)
    {
        GUILayout.Label("Suspect checklist:", cardProgressText);
        GUILayout.Label(TouchInput.Words("Click a box to mark each person: NOT THEM, MAYBE!, or not sure (?)."), hintFoundText);
        if (game.Suspects == null) return;
        foreach (SuspectNPC suspect in game.Suspects)
        {
            string name = suspect.suspectName;
            string cleared = game.ClearedBecause(name);
            GameManager.SuspectMark mark = game.MarkOf(name);
            GUILayout.BeginHorizontal();
            string box = mark == GameManager.SuspectMark.NotThem ? MarkNotThem : mark == GameManager.SuspectMark.Maybe ? MarkMaybe : MarkNotSure;
            GUI.enabled = cleared == "";
            GUILayoutOption[] size = Touch ? new[] { GUILayout.Width(markButtonWidth), GUILayout.Height(TapHeight) } : new[] { GUILayout.Width(markButtonWidth) };
            if (GUILayout.Button(box, markButton, size)) game.ChangeMark(name);
            GUI.enabled = true;
            // The name is as tall as its box, with the words in the middle, so it lines up with the box
            float rowHeight = Touch ? TapHeight : markButton.CalcHeight(new GUIContent(box), markButtonWidth);
            GUILayout.Label(name, mark == GameManager.SuspectMark.NotThem ? checklistNameDone : checklistName, GUILayout.Height(rowHeight));
            GUILayout.EndHorizontal();
            if (cleared != "") GUILayout.Label("     " + cleared, hintFoundText);
        }
    }

    // "Can't find a clue?": a button that finds the next missing clue for the player (costs 1 star).
    // It only shows while there is still a clue left to find.
    void DrawShowMeAClue(GameManager game)
    {
        if (game.NextMissingClue == null) return;
        GUILayout.Space(6);
        string label = game.NextClueAlreadyHelped
            ? "Still can't find the sparkling clue? Show me it (free - its star is already spent)"
            : "Can't find a clue, even with its hint? Show me the next one (costs 1 star)";
        if (!game.NextClueAlreadyHelped)
            OfferVideo(game, "Watch a short video: show me the next clue for FREE", NotebookTextWidth(), () => game.RevealNextClue(free: true));
        if (GUILayout.Button(label, wrapButton, WrapButtonSize(label, NotebookTextWidth())))
            game.RevealNextClue();
        GUILayout.Label(StarsLeftText(game), hintFoundText);
    }

    // Detective tips (medium and hard mysteries): the tips given so far, and a button for the next one.
    // The first tip is free; each tip after it costs a star.
    void DrawTipsInNotebook(GameManager game)
    {
        GUILayout.Label("Detective tips:", cardProgressText);
        for (int i = 0; i < game.TipsGiven.Count; i++)
            GUILayout.Label("Tip " + (i + 1) + ": " + TouchInput.Words(game.TipsGiven[i]), normalText);
        if (game.TipsUsed >= GameManager.MaxTips)
        {
            GUILayout.Label("(no more tips - you can do it, detective!)", hintFoundText);
            return;
        }
        string label = game.NextTipIsFree
            ? "Stuck? Get a detective tip (free)"
            : "Still stuck? Get a stronger tip (costs 1 star)";
        if (!game.NextTipIsFree)
            OfferVideo(game, "Watch a short video: get a stronger tip for FREE", NotebookTextWidth(), () => game.UseNextTip(free: true));
        if (GUILayout.Button(label, wrapButton, WrapButtonSize(label, NotebookTextWidth()))) game.UseNextTip();
        if (!game.NextTipIsFree)
            GUILayout.Label(StarsLeftText(game), hintFoundText);
    }

    // The notebook's list of task steps done so far (for example the tools already put back)
    void DrawTaskInNotebook(GameManager game)
    {
        GUILayout.Label(game.CurrentPuzzle.TaskCounterText + ":", cardProgressText);
        bool anyDone = false;
        foreach (TaskStep step in game.TaskSteps)
        {
            if (!step.IsDone) continue;
            GUILayout.Label("- " + step.name, normalText);
            anyDone = true;
        }
        if (!anyDone) GUILayout.Label("(none yet)", hintFoundText);
    }

    // Show the "Leave this puzzle?" box, with the mouse free so its buttons can be clicked
    void AskToLeave(GameManager game)
    {
        showHints = false;
        showNotebook = false;
        answerPanel = AnswerPanel.Closed;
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

        Rect box = CenteredRect(0.5f, 0.42f);
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 20));
        BeginPopupScroll(); // on a small window the message scrolls instead of being cut off
        GUILayout.Label(game.IsPractice ? "Leave the practice?" : "Leave this puzzle?", popupCenterText);
        GUILayout.Label(game.IsPractice
            ? "You will leave the practice case and go to the mysteries. You can play it again any time with \"How to play\"."
            : !game.CanBeSavedForLater
            ? "You will go back to the puzzle list. What you did in this puzzle will be lost; solved puzzles and stars stay saved."
            : game.IsTask
            ? "You will go back to the puzzle list. What you have done is kept, so you can continue this puzzle later."
            : "You will go back to the puzzle list. Your clues and notes are kept, so you can continue this case later.", centerText);
        EndPopupScroll();
        GUILayout.Space(10);

        float buttonHeight = ButtonHeight(0.06f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Yes, leave", GUILayout.Height(buttonHeight))) game.BackToPuzzleList();
        GUILayout.Space(15);
        if (GUILayout.Button(Touch ? "No, keep playing" : "No, keep playing (Esc)", GUILayout.Height(buttonHeight))) KeepPlaying(game);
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
    // The panel sits on the left. While it is open the mouse is free, so its scrollbar can be used.
    void DrawHintsButtonAndPanel(GameManager game)
    {
        if (GUI.Button(HintsButtonRect(), showHints ? HideHintsButtonText : HintsButtonText, topBarButton)) ToggleHints(game);
        if (!showHints) { hintsPanelWide = false; return; }

        // If the player pressed Tab to lock the mouse again, they chose to keep exploring: close it
        if (!game.MouseFree) { showHints = false; return; }

        Rect box = HintsPanelRect();
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 15));
        GUILayout.Label("Hints", centerText);
        GUILayout.Label(StarsLeftText(game), hintFoundText);
        if (game.CanWatchHelpVideo)
            GUILayout.Label("Free videos left in this case: " + game.HelpVideosLeft, hintFoundText);
        GUILayout.Space(8);

        // The hints scroll when there are many (drag the scrollbar or use the mouse wheel)
        hintsScroll = GUILayout.BeginScrollView(ScrollWithFinger(ListHints, hintsScroll), false, false, GUIStyle.none, GUI.skin.verticalScrollbar);
        BeginFitContent();

        // One hint per clue (or per task step), numbered in the order the puzzle added them.
        // Found clues and done steps are marked and greyed out, so the player knows what is left.
        // A hint not read yet is covered: the first covered one offers to read it (1 star, or a video).
        float buttonWidth = box.width - 30f - NotebookScrollbarRoom;
        bool offeredRead = false;
        if (game.IsTask)
        {
            for (int i = 0; i < game.TaskSteps.Count; i++)
                DrawHintEntry(game, i, game.TaskSteps[i].hint, game.TaskSteps[i].IsDone, "done", ref offeredRead, buttonWidth);
            DrawTaskSparkleStep(game, buttonWidth);
        }
        else
        {
            for (int i = 0; i < game.Clues.Count; i++)
                DrawHintEntry(game, i, game.Clues[i].hintText, game.Clues[i].IsFound, "found", ref offeredRead, buttonWidth);
            DrawSparkleStep(game, buttonWidth);
            DrawShowAnswerStep(game, buttonWidth);
        }

        EndFitContent();
        GUILayout.EndScrollView();
        MeasureFit(FitHints);
        RememberListArea(ListHints);
        GUILayout.Label(TouchInput.Words(game.IsTask
            ? "Read a hint, then press H or click outside to close it and carry on!"
            : "Read a hint, then press H or click outside to close it and go find the clue!"), hintFoundText);
        GUILayout.EndArea();
    }

    // One hint in the Hints panel. A hint already read (or whose clue is found) shows its words. A covered hint
    // shows only its number; the first covered one has the buttons to read it: 1 star (after that every hint
    // is shown), or a short video (just this hint, free).
    void DrawHintEntry(GameManager game, int i, string hint, bool done, string doneWord, ref bool offeredRead, float buttonWidth)
    {
        int number = i + 1;
        if (done || game.IsHintShown(i))
        {
            GUILayout.Label(number + ". " + TouchInput.Words(hint) + (done ? "  (" + doneWord + ")" : ""), done ? hintFoundText : normalText);
        }
        else if (offeredRead)
        {
            GUILayout.Label(number + ". (hidden)", hintFoundText);
        }
        else
        {
            offeredRead = true;
            GUILayout.Label(number + ". Hint " + number + " is hidden.", hintFoundText);
            OfferVideo(game, "Watch a short video: read hint " + number + " for FREE", buttonWidth, () => game.ShowHint(i, free: true));
            string starLabel = "Read hint " + number + " (costs 1 star, then all hints are free)";
            if (GUILayout.Button(starLabel, wrapButton, WrapButtonSize(starLabel, buttonWidth))) game.ShowHint(i, free: false);
        }
        GUILayout.Space(6);
    }

    // A "watch a short video" button for help that would cost a star. It shows only when a video is loaded
    // (so never offline) and this case still has free videos left. give runs only if the video was watched
    // to the end; the star button next to it always stays, so watching is never needed.
    void OfferVideo(GameManager game, string label, float width, System.Action give)
    {
        if (!game.CanWatchHelpVideo) return;
        if (GUILayout.Button(label, wrapButton, WrapButtonSize(label, width)))
            RewardedAds.Show(() =>
            {
                game.OnHelpVideoWatched();
                give();
            });
        GUILayout.Space(6);
    }

    // Step 2 of the hints (mysteries): make the next missing clue sparkle. Costs 1 star; the panel closes and the
    // player is walked over to it and turned to face it, but they still tap it themselves to find it.
    void DrawSparkleStep(GameManager game, float buttonWidth)
    {
        if (game.NextMissingClue == null) return;
        GUILayout.Space(6);
        if (!game.CanSparkleNextClue)
        {
            GUILayout.Label("A clue is sparkling right now - go and find it!", normalText);
            return;
        }
        // A free way: watch a short video
        OfferVideo(game, "Watch a short video: make the next clue SPARKLE for FREE", buttonWidth, () =>
        {
            if (!game.CanSparkleNextClue) return; // the clue still needs finding
            game.SparkleNextClue(free: true);
            CloseHints(game);
            TakePlayerToSparkle(game);
        });
        const string starLabel = "Still can't find it? Make the next clue SPARKLE (costs 1 star)";
        if (GUILayout.Button(starLabel, wrapButton, WrapButtonSize(starLabel, buttonWidth)))
        {
            game.SparkleNextClue();
            CloseHints(game);
            TakePlayerToSparkle(game);
        }
    }

    // ==================== "Show answer" (the last step of the hints) ====================
    // Ask: "Show the answer?" (so nobody spoils the mystery by mistake). Open: the answer itself.
    enum AnswerPanel { Closed, Ask, Open }
    AnswerPanel answerPanel;
    float answerVideoSkippedAt = -100f;       // when the player closed the video before its end (unscaled time)
    const float NextVideoWait = 20f;          // then this long the next video may take to load
    const string FitAnswer = "answer";

    // The last thing in the Hints panel of a mystery: "Show answer", or when it will open
    void DrawShowAnswerStep(GameManager game, float buttonWidth)
    {
        if (!game.HasAnswer) return;
        GUILayout.Space(14);
        if (!game.CanShowAnswer)
        {
            GUILayout.Label("Show answer: this opens when you find " + game.CluesNeededForAnswer + " clues or use SPARKLE.", hintFoundText);
            return;
        }
        string label = game.AnswerSeen ? "Show answer again" : "Show answer";
        if (!GUILayout.Button(label, wrapButton, WrapButtonSize(label, buttonWidth))) return;
        showHints = false;
        messageHideTime = 0f; // an old message would be in the way
        OpenAnswerPanel(game.AnswerSeen ? AnswerPanel.Open : AnswerPanel.Ask);
    }

    void OpenAnswerPanel(AnswerPanel which)
    {
        answerPanel = which;
        popupScroll = Vector2.zero;
        fitExtra.Remove(FitAnswer); // it measures again how tall it must be
    }

    void CloseAnswer(GameManager game)
    {
        answerPanel = AnswerPanel.Closed;
        game.SetMouseFree(false);
    }

    // Show the answer itself (after the video, or when there is none)
    void RevealAnswer(GameManager game)
    {
        if (game != GameManager.Instance || answerPanel != AnswerPanel.Ask) return; // the player left meanwhile
        game.OnAnswerShown();
        OpenAnswerPanel(AnswerPanel.Open);
    }

    void DrawAnswerPanel(GameManager game)
    {
        // If the player pressed Tab to lock the mouse again, they chose to keep exploring: close it
        if (!game.MouseFree) { answerPanel = AnswerPanel.Closed; return; }

        // Below the buttons at the top, and as tall as its words need (up to the bottom of the screen)
        bool ask = answerPanel == AnswerPanel.Ask;
        float top = Mathf.Max(HintsButtonRect().yMax, answerButtonRect.yMax) + TopBarGap;
        float width = Screen.width * (ask ? 0.6f : 0.74f);
        Rect box = GrowToFit(FitAnswer, new Rect((Screen.width - width) / 2f, top, width, Screen.height * 0.45f), Screen.height * 0.97f - top, false);
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 20));
        if (ask) DrawAnswerQuestion(game);
        else DrawAnswerWords(game);
        GUILayout.EndArea();
    }

    // "Show the answer?" - it tells what will happen before anything is given away
    void DrawAnswerQuestion(GameManager game)
    {
        bool free = game.AnswerOpenedBefore;           // no second video for the same puzzle
        bool video = !free && RewardedAds.IsReady;
        bool waitForVideo = !free && !video && Time.unscaledTime - answerVideoSkippedAt < NextVideoWait;

        BeginPopupScroll();
        BeginFitContent();
        GUILayout.Label("Show the answer?", popupCenterText);
        GUILayout.Space(6);
        GUILayout.Label("This tells you who did it and what every clue means. Then you can earn only 1 star in this case.", centerText);
        GUILayout.Space(6);
        if (waitForVideo) GUILayout.Label("Please watch the video to the end to see the answer. The next video is loading...", centerText);
        else if (video) GUILayout.Label(Time.unscaledTime - answerVideoSkippedAt < 60f
            ? "Please watch the video to the end to see the answer." : "You will watch a short video (an ad) first.", centerText);
        EndFitContent();
        EndPopupScroll();
        MeasureFit(FitAnswer);
        GUILayout.Space(10);

        float buttonHeight = ButtonHeight(0.07f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("No, I'll keep trying", GUILayout.Height(buttonHeight))) CloseAnswer(game);
        GUILayout.Space(15);
        GUI.enabled = !waitForVideo;
        if (GUILayout.Button(video ? "Yes, watch the video" : "Yes, show me", GUILayout.Height(buttonHeight)))
        {
            // With no video to play (no internet, or none to give), the answer opens without one
            bool playing = video && RewardedAds.Show(() => RevealAnswer(game), couldNotPlay =>
            {
                if (couldNotPlay) RevealAnswer(game);
                else answerVideoSkippedAt = Time.unscaledTime;
            });
            if (!playing) RevealAnswer(game);
        }
        GUI.enabled = true;
        GUILayout.EndHorizontal();
    }

    // The answer: who, what happened, what each clue means, how to work it out
    void DrawAnswerWords(GameManager game)
    {
        AnswerGuide answer = game.CurrentPuzzle.Answer;
        GUILayout.Label("The answer: " + answer.who, popupCenterText);
        BeginPopupScroll();
        BeginFitContent();
        GUILayout.Label("What happened", cardProgressText);
        GUILayout.Label(answer.whatHappened, normalText);
        GUILayout.Space(12);
        GUILayout.Label("What the clues mean", cardProgressText);
        for (int i = 0; i < answer.clues.Length; i++)
        {
            GUILayout.Label((i + 1) + ". " + answer.clues[i].clue, cardProgressText);
            GUILayout.Label(answer.clues[i].meaning, normalText);
            GUILayout.Space(6);
        }
        GUILayout.Space(6);
        GUILayout.Label("How to work it out", cardProgressText);
        for (int i = 0; i < answer.steps.Length; i++) GUILayout.Label((i + 1) + ". " + answer.steps[i], normalText);
        GUILayout.Space(6);
        GUILayout.Label(game.AllCluesFound
            ? "Now tap the question at the top and give your answer!"
            : "Now find the rest of the clues and close the case!", hintFoundText);
        EndFitContent();
        EndPopupScroll();
        MeasureFit(FitAnswer);
        GUILayout.Space(8);
        if (GUILayout.Button("Back to the case", GUILayout.Height(ButtonHeight(0.07f)))) CloseAnswer(game);
    }

    // The same for task puzzles: make the next unfinished step sparkle (the next item to put back, or the place of
    // the item in your hand, the next hiding place or treasure-hunt note...). Costs 1 star, or a video.
    void DrawTaskSparkleStep(GameManager game, float buttonWidth)
    {
        if (game.SparklingStepPlace.HasValue)
        {
            GUILayout.Space(6);
            GUILayout.Label("Something is sparkling right now - go and look!", normalText);
            return;
        }
        if (!game.CanSparkleNextStep) return; // nothing to show right now
        GUILayout.Space(6);
        if (game.NextStepAlreadyHelped)
        {
            // Its star is already spent (it sparkled before, then the player left and came back): free again
            const string againLabel = "Make it SPARKLE again (free - its star is already spent)";
            if (GUILayout.Button(againLabel, wrapButton, WrapButtonSize(againLabel, buttonWidth)))
            {
                game.SparkleNextStep();
                CloseHints(game);
                TakePlayerToSparkle(game);
            }
            return;
        }
        OfferVideo(game, "Watch a short video: make the next one SPARKLE for FREE", buttonWidth, () =>
        {
            if (!game.CanSparkleNextStep) return;
            game.SparkleNextStep(free: true);
            CloseHints(game);
            TakePlayerToSparkle(game);
        });
        const string starLabel = "Still can't find it? Make the next one SPARKLE (costs 1 star)";
        if (GUILayout.Button(starLabel, wrapButton, WrapButtonSize(starLabel, buttonWidth)))
        {
            game.SparkleNextStep();
            CloseHints(game);
            TakePlayerToSparkle(game);
        }
    }

    // After a SPARKLE: the player walks to the sparkling clue by themselves and turns to look at it, so it is easy
    // to spot. They still tap it themselves to find it.
    static void TakePlayerToSparkle(GameManager game)
    {
        Vector3? place = SparklePlace(game);
        if (!place.HasValue || game.Player == null) return;
        SuspectNPC wearer = !game.IsTask && game.SparklingClue != null ? game.SparklingClue.GetComponentInParent<SuspectNPC>() : null;
        game.Player.GoToSparkle(place.Value, wearer); // a clue on someone: walk up to that person
    }

    // Where the sparkles are now (a mystery's clue or a task step), or null if nothing is sparkling
    static Vector3? SparklePlace(GameManager game)
    {
        if (game.IsTask) return game.SparklingStepPlace;
        ClueObject clue = game.SparklingClue;
        return clue != null && !clue.IsFound ? ClueSparkle.CentreOf(clue) : (Vector3?)null;
    }

    // While something sparkles and it is not on screen, a sign at the edge of the screen shows which way to turn
    void DrawSparkleArrow(GameManager game)
    {
        if (game.Player == null) return;
        Vector3? place = SparklePlace(game);
        if (!place.HasValue) return;
        Camera cam = game.Player.GetComponentInChildren<Camera>();
        if (cam == null) return;

        Vector3 view = cam.WorldToViewportPoint(place.Value);
        bool onScreen = view.z > 0f && view.x > 0.05f && view.x < 0.95f && view.y > 0.05f && view.y < 0.95f;
        if (onScreen) return; // the sparkles are in view: no sign needed

        float w = Screen.width, h = Screen.height;
        bool behind = view.z < 0f;
        string words;
        Rect sign;
        if (behind && view.x > 0.3f && view.x < 0.7f)
        {
            // Straight behind the player
            words = "Turn around - the sparkles are behind you!";
            sign = new Rect(w * 0.3f, h * 0.68f, w * 0.4f, h * 0.06f);
        }
        else if (!behind && view.x >= 0.05f && view.x <= 0.95f)
        {
            // In front, only too high or too low
            bool up = view.y > 0.5f;
            words = up ? "Look UP for the sparkles!" : "Look DOWN for the sparkles!";
            sign = new Rect(w * 0.35f, up ? h * 0.2f : h * 0.68f, w * 0.3f, h * 0.06f);
        }
        else
        {
            // Off to one side (behind the player the sides are swapped)
            bool right = behind ? view.x < 0.5f : view.x > 0.5f;
            words = right ? "Sparkles this way  >>" : "<<  Sparkles this way";
            float width = w * 0.24f;
            sign = new Rect(right ? w - width - w * 0.02f : w * 0.02f, h * 0.45f, width, h * 0.06f);
        }
        float textHeight = centerText.CalcHeight(new GUIContent(words), sign.width) + sign.height * 0.3f;
        sign.height = Mathf.Max(sign.height, textHeight); // a narrow window wraps it onto 2 lines: keep it all inside
        // The tutorial's coach box is on the left: a sign that would be hidden behind it goes just below it
        bool coachShowing = Touch && coachRunning && coachStep != CoachStep.Done && coachBoxRect.width > 0f;
        if (coachShowing && sign.Overlaps(coachBoxRect)) sign.y = coachBoxRect.yMax + TopBarGap;
        LabelOnPanel(sign, words, IsBlinkOn(HintBlinksPerSecond) ? HintBlinkColor : PanelColor);
    }

    // Open or close the Hints panel (H key or the Hints button)
    void ToggleHints(GameManager game)
    {
        if (showHints) CloseHints(game);
        else OpenHints(game);
    }

    // Open the Hints panel and free the mouse, so the player can use its scrollbar.
    // Opening it counts as using hints (costs 1 star). Only one panel is open at a time.
    void OpenHints(GameManager game)
    {
        showNotebook = false;
        answerPanel = AnswerPanel.Closed;
        showHints = true;
        game.OnHintsOpened();
        game.SetMouseFree(true);
    }

    // Close the Hints panel and lock the mouse again, so the player goes straight back to exploring
    void CloseHints(GameManager game)
    {
        showHints = false;
        game.SetMouseFree(false);
    }

    // Opens the accuse panel and clears the old result text
    // (used by the answer button, and by PlayerController when Tab is pressed after finding every clue)
    public void OpenAccusePanel(GameManager game)
    {
        accuseResult = "";
        accuseProtester = null;
        showHints = false;
        showNotebook = false;
        answerPanel = AnswerPanel.Closed;
        pickedSuspects.Clear();
        game.OpenAccusation();
    }

    // Panel with one button per suspect
    void DrawAccusePanel(GameManager game)
    {
        // Grows taller (staying centred) when a "Not quite!" message needs the room
        Rect box = GrowToFit(FitAccuse, CenteredRect(AccusePanelWidth, 0.8f), Screen.height * 0.96f, true);
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 25));
        BeginPopupScroll(); // a long "Not quite!" message scrolls instead of being cut off
        BeginFitContent();
        GUILayout.Label(game.CurrentPuzzle.QuestionForPlayer, bigText);
        GUILayout.Space(10);

        float buttonHeight = ButtonHeight(0.07f);
        if (game.CurrentPuzzle.AskForSeveralCulprits)
        {
            // Several people may have done it: tick everyone, then confirm
            GUILayout.Label(Puzzle.NumberWord(game.CurrentPuzzle.Culprits.Length) + " people did this! Tick them ALL, then press \"This is my answer\".", centerText);
            foreach (SuspectNPC suspect in game.Suspects)
            {
                string name = suspect.suspectName;
                bool picked = pickedSuspects.Contains(name);
                if (GUILayout.Button((picked ? "[X]   " : "[   ]   ") + name, GUILayout.Height(buttonHeight)))
                {
                    if (picked) pickedSuspects.Remove(name);
                    else pickedSuspects.Add(name);
                }
            }
            GUI.enabled = pickedSuspects.Count > 0; // nothing ticked yet: the button cannot be pressed
            if (GUILayout.Button("This is my answer", GUILayout.Height(buttonHeight))) GiveAnswer(game, pickedSuspects.ToArray());
            GUI.enabled = true;
        }
        else
        {
            // One culprit: clicking a name is the answer
            foreach (SuspectNPC suspect in game.Suspects)
            {
                if (GUILayout.Button(suspect.suspectName, GUILayout.Height(buttonHeight))) GiveAnswer(game, new[] { suspect.suspectName });
            }
        }

        GUILayout.Space(10);
        DrawProtest(game);
        GUILayout.Label(accuseResult, popupCenterText);
        EndFitContent();
        EndPopupScroll();
        MeasureFit(FitAccuse);
        GUILayout.Space(10);
        if (GUILayout.Button("Back to the " + game.CurrentCategory.PlaceName, GUILayout.Height(Touch ? buttonHeight : buttonHeight * 0.8f))) game.CloseAccusation();
        GUILayout.EndArea();
    }

    // Check the player's answer; a wrong one shows the puzzle's explanation
    void GiveAnswer(GameManager game, string[] chosen)
    {
        bool correct = game.Accuse(chosen);
        accuseResult = correct ? "" : game.CurrentPuzzle.WrongTextForChoice(chosen);
        accuseProtester = null;
        if (correct) return;
        scrollPopupToEndFrames = 10; // show the reason, even if the panel still has to scroll

        // Someone picked who didn't do it speaks up (with their face photo), and is crossed out in the notebook
        List<string> innocent = new List<string>();
        foreach (string name in chosen)
            if (System.Array.IndexOf(game.CurrentPuzzle.Culprits, name) < 0) innocent.Add(name);
        if (innocent.Count == 0) return; // only right people picked, but not all of them: the puzzle's text explains
        foreach (SuspectNPC suspect in game.Suspects)
            if (suspect.suspectName == innocent[0]) accuseProtester = suspect;
        accuseResult += "\n(" + string.Join(" and ", innocent.ToArray()) + (innocent.Count == 1 ? " is" : " are") + " now crossed out in your notebook.)";
    }

    // ---------- A wrong answer: the person accused speaks up ----------
    SuspectNPC accuseProtester; // who was wrongly picked (null after a right answer, or before any answer)
    const float AccusePanelWidth = 0.55f; // the answer panel's width, as a fraction of the screen
    GUIStyle protestText;                 // the protest's words, centred beside the photo

    // Short, friendly protests; each person always uses the same one, so it feels like their own words
    static readonly string[] Protests =
    {
        "Hey! It wasn't me!",
        "Me? No way, detective!",
        "I didn't do it - honest!",
        "Oh no, you've got the wrong person!",
    };

    static string ProtestOf(string name)
    {
        int sum = 0;
        foreach (char c in name) sum += c;
        return Protests[sum % Protests.Length];
    }

    // The wrongly accused person's face photo and protest, above the reason they didn't do it
    void DrawProtest(GameManager game)
    {
        if (accuseProtester == null || accuseResult == "") return;
        Texture photo = game.Portraits != null ? game.Portraits.PhotoOf(accuseProtester.suspectName) : null;
        float photoSize = Screen.height * 0.1f;
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (photo != null)
        {
            Rect photoRect = GUILayoutUtility.GetRect(photoSize, photoSize, GUILayout.Width(photoSize), GUILayout.Height(photoSize));
            DrawSolidRect(Shrink(photoRect, -PanelBorder), PanelBorderColor); // a gold frame round the photo
            GUI.DrawTexture(photoRect, photo, ScaleMode.ScaleAndCrop);
            GUILayout.Space(12);
        }
        string words = accuseProtester.suspectName + ": \"" + ProtestOf(accuseProtester.suspectName) + "\"";
        // As wide as the words, but never wider than the panel (then the words wrap and the row grows taller)
        float room = Screen.width * AccusePanelWidth - 90f - photoSize;
        float width = Mathf.Min(popupText.CalcSize(new GUIContent(words)).x + InlineTextPadding, room);
        float height = Mathf.Max(photoSize, popupText.CalcHeight(new GUIContent(words), width));
        if (protestText == null || protestText.fontSize != popupText.fontSize) protestText = new GUIStyle(popupText) { alignment = TextAnchor.MiddleLeft }; // level with the photo
        GUILayout.Label(words, protestText, GUILayout.Width(width), GUILayout.Height(height));
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    // Where the "You solved it" panel is: centred, a little taller when its words need the room
    Rect SolvedPanelRect() => GrowToFit(FitSolved, CenteredRect(0.7f, 0.85f), Screen.height * 0.96f, true);

    // "You solved it" panel, with a button to the next puzzle (or to play everything again)
    void DrawSolvedPanel(GameManager game)
    {
        Rect box = SolvedPanelRect();
        DrawPanel(box);
        GUILayout.BeginArea(Shrink(box, 25));
        BeginPopupScroll(); // a long ending scrolls instead of being cut off
        BeginFitContent();
        GUILayout.Label(game.CurrentPuzzle.SolvedTitle, bigText);
        DrawStarRow(game.StarsEarned, Screen.height * 0.07f); // big stars: what the player earned
        if (PlayerProfile.HasNickname) GUILayout.Label("Well done, " + PlayerProfile.DetectiveName + "!", labelText);
        GUILayout.Label(StarsMessage(game), centerText);
        GUILayout.Space(10);
        GUILayout.Label(game.CurrentPuzzle.SolvedText, popupText);
        GUILayout.Space(10);
        GUILayout.Label(game.IsPractice
            ? "That was the practice case. Now choose a place and solve your first real mystery!"
            : game.HasNextPuzzle
            ? "Your progress is saved."
            : "That was the last puzzle here - you solved them all! New mysteries are coming soon.", centerText);
        EndFitContent();
        EndPopupScroll();
        MeasureFit(FitSolved);
        GUILayout.Space(10);

        float buttonHeight = ButtonHeight(0.07f);
        if (game.IsPractice)
        {
            // Practice done: on to the real mysteries
            if (GUILayout.Button("Start playing!", GUILayout.Height(buttonHeight))) game.BackToCategories();
            GUILayout.EndArea();
            return;
        }
        if (game.HasNextPuzzle)
        {
            if (GUILayout.Button("Next puzzle", GUILayout.Height(buttonHeight))) game.GoToNextPuzzle();
        }
        BackToPuzzleListButton(game, buttonHeight * 0.8f);
        GUILayout.EndArea();
    }

    // A big red "CASE CLOSED" rubber stamp that comes down onto the corner of the "solved" panel
    void DrawCaseClosedStamp()
    {
        float age = Time.time - solvedTime - StampDelay;
        if (age < 0f) return;
        float landed = Mathf.Clamp01(age / StampLandSeconds);
        float size = Mathf.Lerp(StampStartSize, 1f, landed * landed);              // gets smaller as it comes down
        if (landed >= 1f) size = 1f + Mathf.Sin(Mathf.Min(age - StampLandSeconds, 0.25f) * Mathf.PI * 4f) * 0.04f * (1f - Mathf.Clamp01((age - StampLandSeconds) / 0.25f)); // a tiny bounce
        float alpha = Mathf.Clamp01(landed * 2f);

        Rect panel = SolvedPanelRect();
        string words = GameManager.Instance != null && GameManager.Instance.CurrentPuzzle != null ? GameManager.Instance.CurrentPuzzle.StampText : "CASE CLOSED";
        Vector2 stampSize = stampText.CalcSize(new GUIContent(words)) + new Vector2(30f, 14f);
        Rect stamp = new Rect(panel.xMax - stampSize.x - Screen.width * 0.01f, panel.y + Screen.height * 0.015f, stampSize.x, stampSize.y);

        Matrix4x4 before = GUI.matrix;
        Color oldColor = GUI.color;
        GUIUtility.RotateAroundPivot(StampTilt, stamp.center);
        GUIUtility.ScaleAroundPivot(Vector2.one * size, stamp.center);
        GUI.color = new Color(1f, 1f, 1f, alpha);

        // A thick red border, a paper-coloured inside (so it shows on the dark panel), and the red letters
        float border = Mathf.Max(4f, Screen.height * 0.006f);
        DrawSolidRect(stamp, StampRed);
        DrawSolidRect(Shrink(stamp, border), new Color(0.98f, 0.95f, 0.88f, 1f));
        DrawSolidRect(Shrink(stamp, border * 2f), StampRed);
        DrawSolidRect(Shrink(stamp, border * 3f), new Color(0.98f, 0.95f, 0.88f, 1f));
        GUI.Label(stamp, words, stampText);

        GUI.color = oldColor;
        GUI.matrix = before;
    }

    // Floating name labels above each suspect's head
    void DrawNameLabels(GameManager game)
    {
        Camera cam = Camera.main;
        if (cam == null || game.Suspects == null) return;

        foreach (SuspectNPC suspect in game.Suspects)
        {
            if (suspect.nameHidden) continue; // hiding (Hide and Seek): no name to give them away
            Vector3 worldPos = suspect.transform.position + Vector3.up * suspect.labelHeight;
            Vector3 screenPos = cam.WorldToScreenPoint(worldPos);

            // Skip labels that are behind the camera or too far away
            if (screenPos.z <= 0f || screenPos.z > LabelMaxDistance) continue;

            // The label is exactly as wide as the name, on one line, so long names ("Mrs. Sharma") are never cut off.
            // (GUI's Y axis goes down, the screen's goes up, so it is flipped.)
            // (On a phone the UI sits inside the safe area, so the point is moved the same way)
            Vector2 textSize = nameTagText.CalcSize(new GUIContent(suspect.suspectName));
            Vector2 onGui = ScreenToGui(screenPos);
            Rect rect = new Rect(onGui.x - textSize.x / 2f - NameTagPadding, onGui.y - textSize.y / 2f, textSize.x + NameTagPadding * 2f, textSize.y);
            Rect backing = new Rect(rect.x, rect.y - 2f, rect.width, rect.height + 4f); // dark backing behind the name

            // A name that would sit under (or over) a button, the clue counter, a message or a panel is not
            // shown: up close the person is right in front of the player, and the "Tap to talk" prompt names them
            if (TouchesOverlay(backing)) continue;
            DrawSolidRect(backing, PanelColor);
            GUI.Label(rect, suspect.suspectName, nameTagText);

            // A bouncing "!" above the name when this suspect has something new to say ("ask again")
            if (suspect.HasNewLineWaiting) DrawAskAgainMarker(onGui.x, backing.y);
        }
    }

    // Space on each side of a name inside its dark name tag (pixels)
    const float NameTagPadding = 8f;

    // ---------- "Ask again" marker ----------
    const string AskAgainMarkerText = "!";
    const float AskAgainMarkerSize = 52f;      // width and height of the marker (pixels)
    const float AskAgainMarkerGap = 6f;          // space between the marker and the name label (pixels)
    const float AskAgainBounceHeight = 6f;       // how far it bobs up and down (pixels)
    const float AskAgainBouncesPerSecond = 1.5f; // how fast it bobs

    // Draw the orange "!" badge, centred at centreX, just above the name label's top edge (labelTop)
    void DrawAskAgainMarker(float centreX, float labelTop)
    {
        // Gently bob up and down so it catches the player's eye
        float bounce = Mathf.Abs(Mathf.Sin(Time.time * AskAgainBouncesPerSecond * Mathf.PI)) * AskAgainBounceHeight;
        Rect badge = new Rect(centreX - AskAgainMarkerSize / 2f, labelTop - AskAgainMarkerGap - AskAgainMarkerSize - bounce,
            AskAgainMarkerSize, AskAgainMarkerSize);

        DrawSolidRect(badge, HintBlinkColor);              // bright orange square
        GUI.Label(badge, AskAgainMarkerText, markerText); // big white "!"
    }

    bool stylesForTouch; // the styles were made for a phone (bigger letters)

    // Build text styles; rebuilt if the window size changes so text scales with the screen
    void CreateStylesIfNeeded()
    {
        if (bigText != null && lastScreenHeight == Screen.height && stylesForTouch == Touch) return;
        lastScreenHeight = Screen.height;
        wrappingStyles.Clear(); // the wrapping copies of the buttons must take the new text size too
        stylesForTouch = Touch;

        int baseSize = Mathf.Max(14, Screen.height / 32); // text size grows with the window
        // On a phone the screen is small but sharp: make sure letters are at least about 2.5 mm tall
        // (never more than a little bigger than usual, so the popups still fit)
        if (Touch && Screen.dpi > 0f)
            baseSize = Mathf.Clamp(Mathf.RoundToInt(Screen.dpi * 0.1f), baseSize, Mathf.RoundToInt(Screen.height / 24f));

        // The friendly rounded font for every piece of text (Unity's plain font if it is missing)
        if (gameFont == null) gameFont = Resources.Load<Font>("Fonts/Fredoka-Medium");
        if (gameFont != null) GUI.skin.font = gameFont;

        normalText = new GUIStyle(GUI.skin.label) { fontSize = baseSize, wordWrap = true };
        normalText.normal.textColor = Color.white; // white text on the dark panels
        centerText = new GUIStyle(normalText) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        bigText = new GUIStyle(centerText) { fontSize = baseSize * 2 };
        cloudText = new GUIStyle(centerText);
        cloudText.normal.textColor = CloudWords;
        cloudSmallText = new GUIStyle(cloudText) { fontStyle = FontStyle.Normal, fontSize = Mathf.RoundToInt(centerText.fontSize * 0.8f) };
        labelText = new GUIStyle(centerText);
        labelText.normal.textColor = Color.yellow;

        // Name tags above people's heads: yellow, one line, never wrapped or cut off
        nameTagText = new GUIStyle(labelText) { wordWrap = false, clipping = TextClipping.Overflow };

        // The big white "?" on the "ask again" marker (it never wraps, so it is never cut)
        markerText = new GUIStyle(centerText) { fontSize = Mathf.RoundToInt(AskAgainMarkerSize * 0.75f), wordWrap = false };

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
        rowTitleWrapText = new GUIStyle(rowTitleText) { wordWrap = true };   // long titles on small phones
        rowLockedWrapText = new GUIStyle(rowLockedText) { wordWrap = true };
        cardProgressText.normal.textColor = new Color(0.6f, 0.95f, 0.6f);

        // The message box text: it can show the not-yet-typed letters as see-through
        messageText = new GUIStyle(popupCenterText) { richText = true };

        // The stamp's big red letters, on one line
        stampText = new GUIStyle(bigText) { wordWrap = false, alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(baseSize * 1.6f) };
        stampText.normal.textColor = StampRed;

        // Grey text for finished hints
        wrapButton = new GUIStyle(GUI.skin.button) { fontSize = baseSize, wordWrap = true, padding = new RectOffset(10, 10, 8, 8) }; // a button whose words wrap
        markButton = new GUIStyle(GUI.skin.button) { fontSize = baseSize, wordWrap = false, padding = new RectOffset(8, 8, 6, 6) };
        markButtonWidth = markButton.CalcSize(new GUIContent(MarkNotThem)).x + 6f; // the longest mark always fits
        hintFoundText = new GUIStyle(normalText);
        hintFoundText.normal.textColor = new Color(0.65f, 0.68f, 0.75f);
        checklistName = new GUIStyle(normalText) { alignment = TextAnchor.MiddleLeft };
        checklistNameDone = new GUIStyle(hintFoundText) { alignment = TextAnchor.MiddleLeft };

        GUI.skin.button.fontSize = baseSize; // bigger button text too

        // One-line text for rows of icons, centred up and down so it lines up with the icons
        inlineText = new GUIStyle(centerText) { wordWrap = false, clipping = TextClipping.Overflow };

        // The box where the detective nickname is typed: big centred letters, one line
        nicknameField = new GUIStyle(GUI.skin.textField)
        {
            fontSize = popupSize,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = false,
            padding = new RectOffset(10, 10, 8, 8),
        };
        nicknameInfoText = new GUIStyle(normalText) { alignment = TextAnchor.MiddleCenter };

        // Top-left buttons: slightly smaller text, never wrapped
        topBarButton = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.RoundToInt(baseSize * TopBarButtonTextScale),
            wordWrap = false,
            alignment = TextAnchor.MiddleCenter,
        };
    }

    // A solid (not see-through) dark panel with a gold border, so text on it is always readable
    void DrawPanel(Rect r)
    {
        DrawPanel(r, PanelColor);
    }

    // Same panel, but with a chosen inside colour (used for the blinking hint)
    void DrawPanel(Rect r, Color inside)
    {
        IsOnTopOfTheView(r);                                      // no name tags under or over it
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

    // Left edge of the Music / Vibration buttons shown on the menus of a phone (the screen's edge on a computer)
    float SettingsButtonsLeft()
    {
        if (!Touch) return Screen.width;
        float width = Mathf.Max(topBarButton.CalcSize(new GUIContent("Music: Off")).x,
                                topBarButton.CalcSize(new GUIContent("Vibration: Off")).x) + TopBarTextPadding;
        return Screen.width - width - Screen.width * 0.02f;
    }

    // A menu panel that never sits under the Music / Vibration buttons: in the middle when there is room,
    // otherwise moved a little to the left, and only made narrower if moving is not enough (small phones)
    Rect MenuPanelRect(float widthFraction, float heightFraction)
    {
        Rect r = CenteredRect(widthFraction, heightFraction);
        float right = SettingsButtonsLeft() - Screen.width * 0.015f;
        if (r.xMax > right)
        {
            r.x = Mathf.Max(Screen.width * 0.02f, right - r.width);
            r.width = Mathf.Min(r.width, right - r.x);
        }
        return r;
    }

    // Shrink a rectangle by some padding on every side
    Rect Shrink(Rect r, float padding)
    {
        return new Rect(r.x + padding, r.y + padding, r.width - padding * 2, r.height - padding * 2);
    }
}
