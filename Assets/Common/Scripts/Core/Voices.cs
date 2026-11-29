using UnityEngine;

// Voices loads the suspects' recorded lines. Every category keeps its voices in its own
// Resources folder (e.g. Assets/GardenPuzzles/Resources/TrampledTulips/rohan.wav), and Unity
// lets us load any of them by the path inside "Resources", without the ".wav" ending.
public static class Voices
{
    // Load one voice clip, e.g. Voices.Load("TrampledTulips/rohan").
    // Returns null if the file is missing: the line is then shown as text only.
    public static AudioClip Load(string path)
    {
        AudioClip clip = Resources.Load<AudioClip>(path);
        if (clip == null) Debug.LogWarning("Voice clip not found in a Resources folder: " + path + " (the line will be text only)");
        return clip;
    }
}
