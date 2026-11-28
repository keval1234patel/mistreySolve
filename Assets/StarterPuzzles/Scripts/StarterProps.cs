using UnityEngine;

// StarterProps holds the small things only the kitchen puzzles need:
// cake mess colours, crumbs, Meera's book, and loading a puzzle's recorded voices.
public static class StarterProps
{
    // Colours for cake mess (same as the real cake made by CakeBuilder)
    public static readonly Color FrostingColor = new Color(0.2f, 0.09f, 0.03f);
    public static readonly Color SpongeColor = new Color(0.33f, 0.17f, 0.08f);

    // How shiny chocolate frosting is (0 = dull, 1 = mirror)
    public const float FrostingShine = 0.75f;

    // Scatter small sponge crumbs at the given spots
    public static void AddCrumbs(Transform parent, Vector3[] spots, float size)
    {
        for (int i = 0; i < spots.Length; i++)
            Shapes.Part(PrimitiveType.Cube, "Crumb", spots[i], Vector3.one * size, SpongeColor, new Vector3(i * 35f, i * 50f, 0f), parent, false);
    }

    // Load a recorded voice from StarterPuzzles/Resources.
    // path is without ".wav", e.g. "MissingCake/rohan". Returns null (text only) if the file is missing.
    public static AudioClip LoadVoice(string path)
    {
        AudioClip clip = Resources.Load<AudioClip>(path);
        if (clip == null) Debug.LogWarning("Voice clip not found in a Resources folder: " + path + " (the line will be text only)");
        return clip;
    }

    // A red book held upright in Meera's raised right hand
    public static void BuildBookInHand(Transform meera, Vector3 rightPalm)
    {
        Vector3 book = rightPalm + new Vector3(-0.035f, 0.02f, 0.03f);
        Shapes.Part(PrimitiveType.Cube, "Book Cover", book, new Vector3(0.03f, 0.22f, 0.16f), new Color(0.75f, 0.15f, 0.15f), meera, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Book Pages", book + new Vector3(0f, 0f, 0.003f), new Vector3(0.024f, 0.21f, 0.158f), Color.white, meera, false);
    }
}
