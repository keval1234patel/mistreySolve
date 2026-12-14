using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// LoadingScreen covers the screen while a puzzle's place is being built (opening a puzzle, going back to the list,
// the next puzzle), so the player sees "Getting the kitchen ready..." instead of a frozen or black screen.
// Plain colours like the rest of the game: dark navy, the gold magnifier, white words and a short tip.
// It stays alive from one scene to the next: it is shown first, then the scene loads behind it, then it fades away.
public class LoadingScreen : MonoBehaviour
{
    const float FadeSeconds = 0.3f;              // how long it takes to fade away once the place is ready
    const float SweepDegrees = 14f;              // the magnifier swings this far each way, as if searching
    const float SweepsPerSecond = 0.6f;
    static readonly Color Navy = new Color(0.1f, 0.12f, 0.2f, 1f);
    static readonly Color Gold = new Color(1f, 0.85f, 0.4f, 1f);
    static readonly Color TipColor = new Color(0.75f, 0.78f, 0.88f, 1f);

    // Short tips from what the game teaches (no key names, so they suit both phones and computers)
    static readonly string[] Tips =
    {
        "Talk to everyone - someone may not be telling the truth!",
        "The Notebook keeps every clue you find and everything people said.",
        "Reading a hint costs a star, so try on your own first!",
        "Leave a case any time - your clues are kept for later.",
        "Look closely: clues can be small, high up or low down.",
    };
    static readonly string[] PhoneTips =
    {
        "Tap the magnifier button to look closer at small clues.",
        "Tap the floor to walk there, or tap a person to go and talk to them.",
    };

    static LoadingScreen instance;

    string words = "";
    string tip = "";
    bool loading;
    float fadeStart = -1f;
    Texture2D magnifier;
    GUIStyle wordsStyle, tipStyle, questionStyle;
    const int MagnifierPixels = 256;             // drawn big, so a bigger picture keeps its edges smooth
    int styledForHeight;

    // Show the loading screen, then load the scene. placeName = what is being built ("kitchen"), or null.
    public static void Load(int buildIndex, string placeName)
    {
        if (instance == null)
        {
            GameObject holder = new GameObject("Loading Screen");
            DontDestroyOnLoad(holder);
            instance = holder.AddComponent<LoadingScreen>();
        }
        instance.Begin(buildIndex, placeName);
    }

    void Begin(int buildIndex, string placeName)
    {
        words = string.IsNullOrEmpty(placeName) ? "Getting ready..." : "Getting the " + placeName + " ready...";
        bool phone = TouchInput.Active;
        int count = Tips.Length + (phone ? PhoneTips.Length : 0);
        int pick = Random.Range(0, count);
        tip = "Tip: " + (pick < Tips.Length ? Tips[pick] : PhoneTips[pick - Tips.Length]);
        loading = true;
        fadeStart = -1f;
        StopAllCoroutines();
        StartCoroutine(LoadBehindTheScreen(buildIndex));
    }

    IEnumerator LoadBehindTheScreen(int buildIndex)
    {
        yield return new WaitForEndOfFrame(); // the loading screen is drawn first...
        SceneManager.LoadScene(buildIndex);   // ...then the scene loads (its place is built while it shows)
        yield return null;                    // the new scene's first frames
        yield return null;
        loading = false;                      // ready: fade away
        fadeStart = Time.unscaledTime;
    }

    void OnGUI()
    {
        float alpha = loading ? 1f : 1f - (Time.unscaledTime - fadeStart) / FadeSeconds;
        if (alpha <= 0f) return;
        GUI.depth = -100; // in front of the game's own screens

        float w = Screen.width, h = Screen.height;
        MakeStyles(h);
        Color before = GUI.color;

        // The navy background
        GUI.color = new Color(Navy.r, Navy.g, Navy.b, alpha);
        GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture);

        // The gold magnifier, swinging gently from side to side
        if (magnifier == null) magnifier = UIManager.MakeMagnifierTexture(MagnifierPixels);
        float size = h * 0.22f;
        Rect glass = new Rect((w - size) / 2f, h * 0.24f, size, size);
        float swing = Mathf.Sin(Time.unscaledTime * SweepsPerSecond * Mathf.PI * 2f) * SweepDegrees;
        Matrix4x4 matrix = GUI.matrix;
        GUIUtility.RotateAroundPivot(swing, glass.center);
        GUI.color = new Color(Gold.r, Gold.g, Gold.b, alpha);
        GUI.DrawTexture(glass, magnifier);
        // The "?" in the lens, like the app icon (the lens centre is 40% across and 40% down the picture)
        GUI.color = new Color(1f, 1f, 1f, alpha);
        float lens = size * 0.48f;
        GUI.Label(new Rect(glass.x + size * 0.4f - lens / 2f, glass.y + size * 0.4f - lens / 2f, lens, lens), "?", questionStyle);
        GUI.matrix = matrix;

        // "Getting the kitchen ready..." and a tip
        GUI.color = new Color(1f, 1f, 1f, alpha);
        GUI.Label(new Rect(w * 0.05f, h * 0.52f, w * 0.9f, h * 0.1f), words, wordsStyle);
        GUI.Label(new Rect(w * 0.1f, h * 0.72f, w * 0.8f, h * 0.16f), tip, tipStyle);
        GUI.color = before;
    }

    // Text in the game's font, sized to the screen (made again if the screen size changes)
    void MakeStyles(float h)
    {
        if (wordsStyle != null && styledForHeight == (int)h) return;
        styledForHeight = (int)h;
        Font font = Resources.Load<Font>("Fonts/Fredoka-Medium");
        wordsStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(h / 16f), wordWrap = true };
        tipStyle = new GUIStyle(wordsStyle) { fontSize = Mathf.RoundToInt(h / 28f) };
        questionStyle = new GUIStyle(wordsStyle) { fontSize = Mathf.RoundToInt(h * 0.22f * 0.3f), wordWrap = false };
        if (font != null) { wordsStyle.font = font; tipStyle.font = font; questionStyle.font = font; }
        questionStyle.normal.textColor = Color.white;
        wordsStyle.normal.textColor = Color.white;
        tipStyle.normal.textColor = TipColor;
    }
}
