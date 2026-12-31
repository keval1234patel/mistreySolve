using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Menu: Tools > Junior Detective > Build Test APK
// Builds an .apk that can be copied to a phone and installed by tapping it (for testing).
// The store build stays an App Bundle (.aab): this only switches to .apk for this one build, then puts it back.
// Needs Android Build Support. Editor only: this file is not part of the game.
//
// A build can also be asked for from outside Unity while the editor is open: create the file
// Temp/BuildTestApk.request in the project folder. The editor picks it up within a few seconds,
// imports any changed files, builds, and writes the result ("Succeeded" or the problem) to
// Temp/BuildTestApk.result. (Temp is Unity's own scratch folder, it is never part of the game or of git.)
[InitializeOnLoad]
public static class TestApkBuilder
{
    const string OutputFolder = "E:/Builds";
    const string ApkName = "JuniorDetective.apk";

    const string RequestFile = "Temp/BuildTestApk.request";
    const string ResultFile = "Temp/BuildTestApk.result";
    const double CheckEverySeconds = 2.0;

    static double nextCheck;
    static bool refreshedForRequest; // reset after every script reload, so files are imported again (harmless)

    static TestApkBuilder()
    {
        EditorApplication.update += WatchForRequest;
    }

    [MenuItem("Tools/Junior Detective/Build Test APK")]
    public static void BuildTestApk() // public so it can also run from the command line (-executeMethod)
    {
        Build(revealWhenDone: !Application.isBatchMode);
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

        File.Delete(RequestFile);
        refreshedForRequest = false;
        if (EditorUtility.scriptCompilationFailed)
        {
            File.WriteAllText(ResultFile, "Failed: the scripts have compile errors. See the Console.");
            return;
        }
        string result = Build(revealWhenDone: false);
        File.WriteAllText(ResultFile, result);
    }

    // Build the .apk. Returns "Succeeded" or a short description of what went wrong.
    static string Build(bool revealWhenDone)
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            const string message = "Android Build Support is not installed in this copy of Unity.";
            if (!Application.isBatchMode) EditorUtility.DisplayDialog("Build Test APK", message, "OK");
            return "Failed: " + message;
        }

        Directory.CreateDirectory(OutputFolder);
        string apkPath = Path.Combine(OutputFolder, ApkName);

        bool wasAppBundle = EditorUserBuildSettings.buildAppBundle;
        EditorUserBuildSettings.buildAppBundle = false; // a phone can only install an .apk directly
        // A test .apk is signed with Unity's debug key, like the copy already on the test phone (a phone only
        // installs an update signed with the same key). The store's upload key needs its password typed in
        // again every time Unity starts, which would stop the build with a dialog.
        bool usedUploadKey = PlayerSettings.Android.useCustomKeystore;
        PlayerSettings.Android.useCustomKeystore = false;
        // (ARM64 only, like the store build. The Android 11+ emulator images on a PC can still run it.)
        try
        {
            var options = new BuildPlayerOptions
            {
                scenes = EnabledScenes(),
                locationPathName = apkPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
                extraScriptingDefines = new[] { "TEST_ADS" }, // Google's test ads, for testers (see RewardedAds)
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"Test APK built: {apkPath} ({summary.totalSize / (1024f * 1024f):0.0} MB)");
                if (revealWhenDone) EditorUtility.RevealInFinder(apkPath);
                return "Succeeded";
            }

            Debug.LogError($"Test APK build {summary.result}: {summary.totalErrors} error(s). See the Console.");
            if (Application.isBatchMode) EditorApplication.Exit(1); // tell the command line it failed
            return $"Failed: {summary.result}, {summary.totalErrors} error(s). See the Console.";
        }
        finally
        {
            EditorUserBuildSettings.buildAppBundle = wasAppBundle; // keep the store setting as it was
            PlayerSettings.Android.useCustomKeystore = usedUploadKey; // and the store's upload key too
            // The build wrote the project settings to disk with the upload key OFF. Save them again now, or a
            // command-line build (which quits straight after) leaves androidUseCustomKeystore: 0 in ProjectSettings.asset
            AssetDatabase.SaveAssets();
        }
    }

    static string[] EnabledScenes()
    {
        var list = new System.Collections.Generic.List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            if (scene.enabled) list.Add(scene.path);
        return list.ToArray();
    }
}
