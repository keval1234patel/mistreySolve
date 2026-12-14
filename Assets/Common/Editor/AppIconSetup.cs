using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Puts the "Junior Detective" icons (Assets/Common/Icons, drawn by Tools/Icons/make_icons.py) into the Player Settings,
// so nobody has to set them by hand:
//   - the main icon (every platform)
//   - Android: the adaptive icon (navy back layer + magnifier front layer), the round icon and the old-style icon
// Android's icon kinds are only listed once Android Build Support is installed, so they are set the first time the
// Editor opens with it. Runs each time scripts are compiled; it only fills icons that are empty.
// Editor only: this file is not part of the game.
[InitializeOnLoad]
static class AppIconSetup
{
    const string Folder = "Assets/Common/Icons/";

    static AppIconSetup()
    {
        EditorApplication.delayCall += Apply; // after the Editor has finished loading
    }

    [MenuItem("Tools/Junior Detective/Set App Icons")]
    static void ApplyFromMenu() => Apply();

    static void Apply()
    {
        Texture2D full = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "icon.png");
        Texture2D back = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "icon_back.png");
        Texture2D front = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "icon_front.png");
        if (full == null) return;

        // The main icon (used wherever a platform has no icon of its own)
        Texture2D[] main = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
        if (main.Length == 0 || main[0] == null)
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { full }, IconKind.Any);

        // Android (its icon kinds are only listed when Android Build Support is installed)
        PlatformIconKind[] kinds = PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android);
        if (kinds == null || kinds.Length == 0) return;
        SetAndroid(kinds, "Adaptive", back, front);
        SetAndroid(kinds, "Round", full);
        SetAndroid(kinds, "Legacy", full);
    }

    // Fill every size of one Android icon kind (only if it is still empty)
    static void SetAndroid(PlatformIconKind[] kinds, string kindName, params Texture2D[] layers)
    {
        foreach (Texture2D layer in layers) if (layer == null) return;
        PlatformIconKind kind = Array.Find(kinds, k => k.ToString().StartsWith(kindName, StringComparison.OrdinalIgnoreCase));
        if (kind == null) return;
        PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
        if (icons.Length == 0 || icons[0].GetTexture() != null) return; // already set: leave it
        foreach (PlatformIcon icon in icons)
            for (int i = 0; i < layers.Length && i < icon.maxLayerCount; i++) icon.SetTexture(layers[i], i);
        PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        Debug.Log("Junior Detective: Android " + kindName + " icon set.");
    }
}
