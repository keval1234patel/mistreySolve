using System.IO;
using UnityEditor.Android;
using UnityEngine;

// Junior Detective is a game for children. Google Play's Families policy says an app for children must not send the
// Android advertising ID. The AdMob SDK adds the advertising ID permissions by itself, so this removes them from the
// app's manifest during every Android build (ads still work: they are child-directed and G-rated, see RewardedAds).
// Editor only: this file is not part of the game.
public class RemoveAdIdPermission : IPostGenerateGradleAndroidProject
{
    // The permissions to take out (the advertising ID, and the Android "Privacy Sandbox" ad APIs)
    static readonly string[] Removed =
    {
        "com.google.android.gms.permission.AD_ID",
        "android.permission.ACCESS_ADSERVICES_AD_ID",
        "android.permission.ACCESS_ADSERVICES_ATTRIBUTION",
        "android.permission.ACCESS_ADSERVICES_TOPICS",
    };

    public int callbackOrder => 999; // after other plugins have changed the project

    // path = the unityLibrary folder of the generated Gradle project. The app's own manifest is in the launcher
    // folder next to it: a "remove" there wins over every library (like the AdMob SDK).
    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string manifest = Path.Combine(path, "..", "launcher", "src", "main", "AndroidManifest.xml");
        if (!File.Exists(manifest))
        {
            Debug.LogWarning("RemoveAdIdPermission: launcher manifest not found at " + manifest);
            return;
        }

        string text = File.ReadAllText(manifest);
        if (!text.Contains("xmlns:tools="))
            text = text.Replace("<manifest ", "<manifest xmlns:tools=\"http://schemas.android.com/tools\" ");

        string lines = "";
        foreach (string permission in Removed)
            if (!text.Contains("\"" + permission + "\""))
                lines += "\n  <uses-permission android:name=\"" + permission + "\" tools:node=\"remove\" />";
        if (lines == "") return;

        int afterManifestTag = text.IndexOf('>', text.IndexOf("<manifest")) + 1;
        text = text.Insert(afterManifestTag, lines);
        File.WriteAllText(manifest, text);
    }
}
