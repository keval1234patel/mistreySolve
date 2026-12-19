using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Menu: Tools > Junior Detective > Build Store AAB
// Builds the App Bundle (.aab) to upload to Google Play, signed with the upload key.
// The upload key and its password live OUTSIDE the project (E:/Keys), so they are never saved in git:
//   E:/Keys/juniordetective-upload.keystore   the key itself (back it up! losing it means asking Google to reset it)
//   E:/Keys/juniordetective-signing.txt       keystore=..., alias=..., password=... (one per line)
// The signing settings are only switched on for this build, then put back, so the phone test builds
// (Build Test APK) stay signed with Unity's debug key as before.
// Each upload to Google Play needs a higher version code: raise "Bundle Version Code" in Player Settings first.
//
// Like the test APK, a build can be asked for from outside Unity while the editor is open: create
// Temp/BuildStoreAab.request; the result ("Succeeded" or the problem) is written to Temp/BuildStoreAab.result.
// The request may hold a line "versionCode=N": the Bundle Version Code is set to N (and kept) before building.
// Editor only: this file is not part of the game.
[InitializeOnLoad]
public static class StoreBundleBuilder
{
    const string OutputFolder = "E:/Builds";
    const string SigningFile = "E:/Keys/juniordetective-signing.txt";

    const string RequestFile = "Temp/BuildStoreAab.request";
    const string ResultFile = "Temp/BuildStoreAab.result";
    const double CheckEverySeconds = 2.0;

    static double nextCheck;
    static bool refreshedForRequest;

    static StoreBundleBuilder()
    {
        EditorApplication.update += WatchForRequest;
    }

    [MenuItem("Tools/Junior Detective/Build Store AAB")]
    public static void BuildStoreAab()
    {
        string result = Build(revealWhenDone: !Application.isBatchMode);
        if (!result.StartsWith("Succeeded") && !Application.isBatchMode) EditorUtility.DisplayDialog("Build Store AAB", result, "OK");
    }

    // Look for a build request now and then (see the note at the top)
    static void WatchForRequest()
    {
        if (EditorApplication.timeSinceStartup < nextCheck) return;
        nextCheck = EditorApplication.timeSinceStartup + CheckEverySeconds;
        if (!File.Exists(RequestFile)) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || BuildPipeline.isBuildingPlayer) return;

        // First bring in any changed scripts and files (this may reload the scripts; then we come back here)
        if (!refreshedForRequest)
        {
            refreshedForRequest = true;
            AssetDatabase.Refresh();
            return;
        }

        string request = File.ReadAllText(RequestFile);
        File.Delete(RequestFile);
        refreshedForRequest = false;
        foreach (string line in request.Split('\n'))
        {
            string[] parts = line.Trim().Split('=');
            if (parts.Length == 2 && parts[0].Trim() == "versionCode" && int.TryParse(parts[1].Trim(), out int code) && code > 0)
            {
                PlayerSettings.Android.bundleVersionCode = code;
                AssetDatabase.SaveAssets(); // keep it in ProjectSettings
            }
        }
        if (EditorUtility.scriptCompilationFailed)
        {
            File.WriteAllText(ResultFile, "Failed: the scripts have compile errors. See the Console.");
            return;
        }
        File.WriteAllText(ResultFile, Build(revealWhenDone: false));
    }

    // Build the signed .aab. Returns "Succeeded" or a short description of what went wrong.
    static string Build(bool revealWhenDone)
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            return "Failed: Android Build Support is not installed in this copy of Unity.";

        // Read where the upload key is, and its password
        if (!File.Exists(SigningFile)) return "Failed: the signing file is missing: " + SigningFile;
        Dictionary<string, string> signing = new Dictionary<string, string>();
        foreach (string line in File.ReadAllLines(SigningFile))
        {
            int equals = line.IndexOf('=');
            if (equals > 0) signing[line.Substring(0, equals).Trim()] = line.Substring(equals + 1).Trim();
        }
        if (!signing.TryGetValue("keystore", out string keystore) || !File.Exists(keystore))
            return "Failed: the upload key (keystore) was not found. Check " + SigningFile;
        if (!signing.TryGetValue("alias", out string alias) || !signing.TryGetValue("password", out string password))
            return "Failed: the signing file needs alias= and password= lines.";

        Directory.CreateDirectory(OutputFolder);
        string aabPath = Path.Combine(OutputFolder,
            "JuniorDetective-" + PlayerSettings.bundleVersion + "-" + PlayerSettings.Android.bundleVersionCode + ".aab");

        // Remember the settings, so they can be put back after the build
        bool wasAppBundle = EditorUserBuildSettings.buildAppBundle;
        bool wasCustomKeystore = PlayerSettings.Android.useCustomKeystore;
        string wasKeystoreName = PlayerSettings.Android.keystoreName;
        string wasKeyaliasName = PlayerSettings.Android.keyaliasName;
        try
        {
            EditorUserBuildSettings.buildAppBundle = true;
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystore;
            PlayerSettings.Android.keystorePass = password;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = password;

            var options = new BuildPlayerOptions
            {
                scenes = EnabledScenes(),
                locationPathName = aabPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"Store AAB built: {aabPath} ({summary.totalSize / (1024f * 1024f):0.0} MB)");
                if (revealWhenDone) EditorUtility.RevealInFinder(aabPath);
                return "Succeeded: " + aabPath;
            }
            Debug.LogError($"Store AAB build {summary.result}: {summary.totalErrors} error(s). See the Console.");
            return $"Failed: {summary.result}, {summary.totalErrors} error(s). See the Console.";
        }
        finally
        {
            EditorUserBuildSettings.buildAppBundle = wasAppBundle;
            PlayerSettings.Android.useCustomKeystore = wasCustomKeystore;
            PlayerSettings.Android.keystoreName = wasKeystoreName;
            PlayerSettings.Android.keyaliasName = wasKeyaliasName;
            PlayerSettings.Android.keystorePass = "";
            PlayerSettings.Android.keyaliasPass = "";
        }
    }

    static string[] EnabledScenes()
    {
        var list = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            if (scene.enabled) list.Add(scene.path);
        return list.ToArray();
    }
}
