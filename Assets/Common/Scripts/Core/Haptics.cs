using UnityEngine;

// Haptics: short buzzes of the phone's vibration motor, so finding a clue or solving a case can be FELT.
// It uses the phone's own motor (no files, no space). The player can switch it off (Vibration: On/Off on the menu).
// On a computer, or when switched off, nothing happens.
public static class Haptics
{
    // How long each buzz is (milliseconds): short and gentle, never a long rattle
    public const int ClueFound = 40;
    public const int StepDone = 30;
    public const int Wrong = 120;
    public const int Solved = 80;

    const string SaveKey = "VibrationOn";
    public static bool On => PlayerPrefs.GetInt(SaveKey, 1) == 1;

    public static void Toggle()
    {
        PlayerPrefs.SetInt(SaveKey, On ? 0 : 1);
        PlayerPrefs.Save();
        if (On) Pulse(ClueFound); // a little buzz to show it is on
    }

    // One short buzz
    public static void Pulse(int milliseconds)
    {
        if (!On || !Application.isMobilePlatform) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaObject vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
            {
                if (vibrator != null) vibrator.Call("vibrate", (long)milliseconds);
            }
        }
        catch (System.Exception)
        {
            Handheld.Vibrate(); // an older phone: the plain (longer) buzz
        }
#else
        // iPhone has no short buzz in plain Unity; the normal one is used for the bigger moments only
        if (milliseconds >= Wrong) Handheld.Vibrate();
#endif
    }
}
