using System.Text.RegularExpressions;
using UnityEngine;

// TouchInput: everything the game needs to know about playing on a phone or tablet.
//   - Active: true on a phone/tablet (or in the Editor while testing touch with SimulateInEditor)
//   - Words(): changes keyboard words in the game's texts into touch words ("Press E" -> "Tap", "click" -> "tap")
//   - SetUpScreen(): the game is always played sideways (landscape), either way round
// On a computer nothing here changes anything, so the keyboard and mouse game stays exactly as it was.
public static class TouchInput
{
    // Set to true in the Editor to test the phone controls with the mouse (the mouse acts as one finger)
    public static bool SimulateInEditor;

    // True when the game is played with fingers instead of a keyboard and mouse
    public static bool Active => Application.isMobilePlatform || (Application.isEditor && SimulateInEditor);

    // Only sideways (landscape), turning with the phone when it is flipped round
    public static void SetUpScreen()
    {
        if (!Application.isMobilePlatform) return;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.orientation = ScreenOrientation.AutoRotation;
        Screen.sleepTimeout = SleepTimeout.NeverSleep; // the screen must not go dark while the player reads or thinks
    }

    // Keyboard words and their touch words. Applied in this order (the longer phrases first).
    static readonly (Regex find, string replace)[] TouchWords =
    {
        (new Regex(@"press H or click outside to close it"), "tap outside to close it"),
        (new Regex(@"Press N or click outside to close\."), "Tap outside to close."),
        (new Regex(@"Press E to talk"), "Tap to talk"),
        (new Regex(@"Press E\b"), "Tap"),
        (new Regex(@"\(press N for your notebook\)"), "(tap Notebook)"),
        (new Regex(@"\(press N\)"), "(tap Notebook)"),
        (new Regex(@" - press N - "), " - tap Notebook - "),
        (new Regex(@"\bpress N\b"), "tap Notebook"),
        (new Regex(@"\bPress N\b"), "Tap Notebook"),
        (new Regex(@"\bpress R\b"), "tap Take apart"),
        (new Regex(@"\bPress R\b"), "Tap Take apart"),
        (new Regex(@"\bpress M\b"), "tap Music"),
        (new Regex(@" \((N|H|P|E|M|R|Esc|Tab)\)"), ""),        // "Your notebook (N) remembers" -> "Your notebook remembers"
        (new Regex(@"\bClicking\b"), "Tapping"),
        (new Regex(@"\bclicking\b"), "tapping"),
        (new Regex(@"\bClicked\b"), "Tapped"),
        (new Regex(@"\bclicked\b"), "tapped"),
        (new Regex(@"\bClick(s?)\b(?!!)"), "Tap$1"),             // "Click! It fits!" is a sound, so it stays
        (new Regex(@"\bclick(s?)\b(?!!)"), "tap$1"),
    };

    // The same text, with touch words on a phone (unchanged on a computer)
    public static string Words(string text)
    {
        if (!Active || string.IsNullOrEmpty(text)) return text;
        foreach (var (find, replace) in TouchWords) text = find.Replace(text, replace);
        return text;
    }
}
