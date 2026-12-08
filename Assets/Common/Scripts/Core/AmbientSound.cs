using UnityEngine;

// AmbientSound plays the sounds that make a place feel real:
//   - a quiet background sound for each place (birdsong in the garden, children playing at school,
//     a ticking clock and humming fridge in the kitchen)
//   - a soft, friendly mystery tune (a different one for each place, and one for the menus)
// The M key switches the music on or off, and the game remembers the choice.
// The sounds are in Common/Resources/Sounds (made by Tools/AudioGenerators/generate_ambience.py).
public class AmbientSound : MonoBehaviour
{
    // A single shared AmbientSound that any script can reach with AmbientSound.Instance
    public static AmbientSound Instance { get; private set; }

    // ---------- Volumes (0 to 1): always quieter than the voices, so everyone can be heard ----------
    const float AmbienceVolume = 0.35f;
    const float MusicVolume = 0.22f;
    const float FadeInSeconds = 2f;          // sounds fade in gently instead of starting suddenly

    // The key that switches the music on and off, and where the choice is saved
    const KeyCode MusicKey = KeyCode.M;
    const string MusicSaveKey = "MusicOn";

    // The theme used on the menu screens
    const string MenuTheme = "menu";

    AudioSource ambience, music;
    float startTime;

    // True if the player wants music (saved between games)
    public static bool MusicOn => PlayerPrefs.GetInt(MusicSaveKey, 1) == 1;

    // Awake: make the two sound players
    void Awake()
    {
        Instance = this;
        ambience = MakeLoopingSource();
        music = MakeLoopingSource();
        startTime = Time.time;
    }

    // A sound player that plays its clip round and round, quietly at first
    AudioSource MakeLoopingSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.volume = 0f;
        source.spatialBlend = 0f; // the same everywhere, not coming from one spot
        return source;
    }

    // Start the sounds of a place, e.g. PlayTheme("garden"). Without a place (on the menus) only the menu music plays.
    public void PlayTheme(string theme)
    {
        AudioClip background = theme == MenuTheme ? null : Resources.Load<AudioClip>("Sounds/ambience_" + theme);
        AudioClip tune = Resources.Load<AudioClip>("Sounds/music_" + theme);
        Play(ambience, background);
        Play(music, tune);
        startTime = Time.time;
    }

    // Play the menu music (the category and puzzle lists)
    public void PlayMenuTheme() => PlayTheme(MenuTheme);

    // Start one looping sound (if it exists)
    static void Play(AudioSource source, AudioClip clip)
    {
        source.Stop();
        source.clip = clip;
        if (clip != null) source.Play();
    }

    // Switch the music on or off and remember it
    public void ToggleMusic()
    {
        PlayerPrefs.SetInt(MusicSaveKey, MusicOn ? 0 : 1);
        PlayerPrefs.Save();
        if (UIManager.Instance != null) UIManager.Instance.ShowMessage(MusicOn ? "Music on (press M to switch it off)" : "Music off (press M to switch it on)");
    }

    // Update runs every frame: the M key, and the gentle fade-in
    void Update()
    {
        if (Input.GetKeyDown(MusicKey) && !UIManager.TypingName) ToggleMusic(); // M is a letter while typing a nickname

        float fade = Mathf.Clamp01((Time.time - startTime) / FadeInSeconds);
        ambience.volume = AmbienceVolume * fade;
        music.volume = MusicOn ? MusicVolume * fade : 0f;
    }
}
