using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Menu: Tools > Junior Detective > Export Character Photos
// Takes a big, full-length photo (head to shoes) of each main character, on a transparent background, and saves them
// as PNG files OUTSIDE the project (for the store listing, posters and so on). It also saves one group picture.
// Works in edit mode (not while playing): it builds a clean copy of each person far below the scene with the same
// code the game uses, photographs them with soft studio lights, then removes them again. Nothing is saved in the scene.
//
// Like the build tools, it can be asked for from outside Unity while the editor is open: create
// Temp/ExportCharacters.request; the result ("Succeeded" or the problem) is written to Temp/ExportCharacters.result.
// Editor only: this file is not part of the game.
[InitializeOnLoad]
public static class CharacterPhotoExporter
{
    const string OutputFolder = "E:/2026/Unity/SolveMistery/StoreGraphics/characters";

    // Who to photograph, and which place's clothes they wear: the family at home in the kitchen,
    // and Mom, Dadi and Aarav as they are at the party (they are not in the kitchen puzzles).
    // age = only for the file name (Mom_38.png). The game never says anyone's age: these fit their sizes
    // (Rohan is a bit taller than Meera, Aarav is his best friend) and their roles in the family.
    static readonly (string name, bool party, int age)[] People =
    {
        ("Mom", true, 38), ("Dad", false, 42), ("Rohan", false, 10), ("Meera", false, 8), ("Dadi", true, 68), ("Aarav", true, 10),
    };

    // The photo: tall enough for an adult with a little room above the head
    const int PhotoWidth = 1024;
    const int PhotoHeight = 1600;
    const float FrameHeight = 2.05f;        // metres of the world shown from top to bottom
    const float FrameBottom = -0.04f;       // just under the shoes
    const float CameraFieldOfView = 20f;    // a long lens, so the body does not look stretched
    const int Margin = 24;                  // pixels kept around each person when cropping

    // The hidden studio, far below everything, on a layer only the studio camera sees
    static readonly Vector3 StudioSpot = new Vector3(0f, -500f, 0f);
    const int StudioLayer = 31;

    // Soft studio lights
    static readonly Color LightColor = new Color(1f, 0.96f, 0.9f);
    static readonly Color StudioAmbient = new Color(0.36f, 0.36f, 0.4f);

    const string RequestFile = "Temp/ExportCharacters.request";
    const string ResultFile = "Temp/ExportCharacters.result";
    static double nextCheck;

    static CharacterPhotoExporter()
    {
        EditorApplication.update += WatchForRequest;
    }

    // Look for a request now and then (see the note at the top)
    static void WatchForRequest()
    {
        if (EditorApplication.timeSinceStartup < nextCheck) return;
        nextCheck = EditorApplication.timeSinceStartup + 2.0;
        if (!File.Exists(RequestFile)) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
        // A request may hold a line "views=<folder>": then save four views of everyone there instead (see ExportViews)
        string request = File.ReadAllText(RequestFile).Trim();
        File.Delete(RequestFile);
        File.WriteAllText(ResultFile, request.StartsWith("views=") ? Export(request.Substring(6).Trim()) : Export());
    }

    [MenuItem("Tools/Junior Detective/Export Character Photos")]
    public static void ExportFromMenu()
    {
        string result = Export();
        EditorUtility.DisplayDialog("Export Character Photos", result, "OK");
    }

    // The four views of a character sheet: file suffix, and which way the person faces (the camera is on the -z side,
    // and -x is the left of the picture)
    static readonly (string view, Vector3 facing)[] Views =
    {
        ("front", Vector3.back), ("side", Vector3.left), ("back", Vector3.forward), ("threequarter", new Vector3(-0.6f, 0f, -1f)),
    };

    // Photograph everyone. Returns "Succeeded: ..." or what went wrong.
    // viewsFolder = null: one front photo each (cropped) and the group picture, in OutputFolder.
    // viewsFolder set: four uncropped views of each person (front, side, back, 3/4) with soft shadows on their body,
    // all framed the same, saved there as Name_Age_view.png for making character sheets.
    static string Export(string viewsFolder = null)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return "Failed: stop playing first (this works in edit mode).";
        Directory.CreateDirectory(viewsFolder ?? OutputFolder);

        var made = new List<GameObject>();
        var photos = new List<(string name, Texture2D photo, int feetY)>();

        // The open scene's sky light is far too bright for a studio (everyone looked washed out), so use a soft,
        // even light while the photos are taken, then put the scene's own back
        var oldAmbientMode = RenderSettings.ambientMode;
        Color oldAmbient = RenderSettings.ambientLight;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = StudioAmbient;
        try
        {
            // One camera and three lights, used for every photo
            Camera cam = new GameObject("Character Photo Camera").AddComponent<Camera>();
            made.Add(cam.gameObject);
            cam.enabled = false;
            cam.cullingMask = 1 << StudioLayer;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f); // transparent
            cam.fieldOfView = CameraFieldOfView;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
            cam.allowHDR = false;
            cam.aspect = PhotoWidth / (float)PhotoHeight;

            // Stand the camera in front so the frame shows FrameHeight metres, feet at the bottom
            float distance = FrameHeight * 0.5f / Mathf.Tan(CameraFieldOfView * 0.5f * Mathf.Deg2Rad);
            Vector3 aim = StudioSpot + Vector3.up * (FrameBottom + FrameHeight * 0.5f);
            cam.transform.position = aim + Vector3.back * distance;
            cam.transform.LookAt(aim);

            // (turn left/right, tilt down) of each light; 0 turn = shining from the camera towards the person
            Light key = StudioLight(new Vector3(-35f, 25f, 0f), 0.85f);            // main light, front-left and above
            made.Add(key.gameObject);
            if (viewsFolder != null)
            {
                // Soft shadows on the body (an arm on the chest, the chin on the neck) make the shapes look rounder
                key.shadows = LightShadows.Soft;
                key.shadowStrength = 0.45f;
            }
            made.Add(StudioLight(new Vector3(35f, 10f, 0f), 0.3f).gameObject);    // fill, front-right
            made.Add(StudioLight(new Vector3(160f, 20f, 0f), 0.3f).gameObject);   // rim light from behind, to lift the edges

            foreach (var (name, party, age) in People)
            foreach (var (view, facing) in viewsFolder != null ? Views : new[] { Views[0] })
            {
                // Face the camera (which stands on the -z side), or turn for the other views
                Vector3 lookAt = StudioSpot + facing * 5f;
                SuspectNPC person = party ? PartyPeople.BuildForPhoto(name, StudioSpot, lookAt)
                                          : PeopleBuilder.BuildByName(name, StudioSpot, lookAt);
                if (person == null) return "Failed: could not build " + name + ".";
                made.Add(person.gameObject);
                SurfaceDresser.DressObject(person.gameObject); // the same fabric on their clothes as in the game
                if (person.head != null) person.head.localRotation = Quaternion.identity; // looking straight ahead
                foreach (Transform t in person.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = StudioLayer;

                Texture2D full = Render(cam);
                person.gameObject.SetActive(false);
                if (viewsFolder != null)
                {
                    File.WriteAllBytes(Path.Combine(viewsFolder, name + "_" + age + "_" + view + ".png"), full.EncodeToPNG());
                    Object.DestroyImmediate(full);
                    continue;
                }
                photos.Add((name + "_" + age, full, 0));
            }
            if (viewsFolder != null) return "Succeeded: " + People.Length * Views.Length + " views in " + viewsFolder;

            // Save each person cropped to their own outline, and a group picture (all at the same scale, feet in line)
            RectInt union = new RectInt();
            bool first = true;
            var bounds = new List<RectInt>();
            foreach (var p in photos)
            {
                RectInt box = OpaqueBounds(p.photo);
                bounds.Add(box);
                Texture2D cut = Crop(p.photo, Grow(box, Margin, p.photo));
                File.WriteAllBytes(Path.Combine(OutputFolder, p.name + ".png"), cut.EncodeToPNG());
                Object.DestroyImmediate(cut);
                if (first) { union = box; first = false; }
                else union = Union(union, box);
            }
            SaveGroup(photos, bounds, union);
            return "Succeeded: " + photos.Count + " photos in " + OutputFolder;
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
            return "Failed: " + e.Message;
        }
        finally
        {
            RenderSettings.ambientMode = oldAmbientMode;
            RenderSettings.ambientLight = oldAmbient;
            foreach (GameObject go in made) if (go != null) Object.DestroyImmediate(go);
            foreach (var p in photos) if (p.photo != null) Object.DestroyImmediate(p.photo);
        }
    }

    // A soft directional light that only lights the studio
    static Light StudioLight(Vector3 euler, float intensity)
    {
        Light light = new GameObject("Character Photo Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(euler.y, euler.x, euler.z);
        light.intensity = intensity;
        light.color = LightColor;
        light.shadows = LightShadows.None;
        light.cullingMask = 1 << StudioLayer;
        return light;
    }

    // Draw the camera into a picture (with smooth edges), and read it back
    static Texture2D Render(Camera cam)
    {
        RenderTexture rt = new RenderTexture(PhotoWidth, PhotoHeight, 24, RenderTextureFormat.ARGB32) { antiAliasing = 8 };
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture before = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D photo = new Texture2D(PhotoWidth, PhotoHeight, TextureFormat.RGBA32, false);
        photo.ReadPixels(new Rect(0, 0, PhotoWidth, PhotoHeight), 0, 0);
        photo.Apply();
        RenderTexture.active = before;
        cam.targetTexture = null;
        rt.Release();
        Object.DestroyImmediate(rt);
        return photo;
    }

    // The smallest box around everything that is not see-through
    static RectInt OpaqueBounds(Texture2D tex)
    {
        Color32[] px = tex.GetPixels32();
        int w = tex.width, h = tex.height, minX = w, minY = h, maxX = -1, maxY = -1;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                if (px[y * w + x].a > 8)
                {
                    if (x < minX) minX = x; if (x > maxX) maxX = x;
                    if (y < minY) minY = y; if (y > maxY) maxY = y;
                }
        if (maxX < 0) return new RectInt(0, 0, w, h);
        return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    static RectInt Grow(RectInt r, int m, Texture2D tex)
    {
        int x0 = Mathf.Max(0, r.xMin - m), y0 = Mathf.Max(0, r.yMin - m);
        int x1 = Mathf.Min(tex.width, r.xMax + m), y1 = Mathf.Min(tex.height, r.yMax + m);
        return new RectInt(x0, y0, x1 - x0, y1 - y0);
    }

    static RectInt Union(RectInt a, RectInt b)
    {
        int x0 = Mathf.Min(a.xMin, b.xMin), y0 = Mathf.Min(a.yMin, b.yMin);
        int x1 = Mathf.Max(a.xMax, b.xMax), y1 = Mathf.Max(a.yMax, b.yMax);
        return new RectInt(x0, y0, x1 - x0, y1 - y0);
    }

    static Texture2D Crop(Texture2D src, RectInt r)
    {
        Texture2D cut = new Texture2D(r.width, r.height, TextureFormat.RGBA32, false);
        cut.SetPixels(src.GetPixels(r.x, r.y, r.width, r.height));
        cut.Apply();
        return cut;
    }

    // Everyone side by side, at the same scale, standing on the same line (transparent background)
    static void SaveGroup(List<(string name, Texture2D photo, int feetY)> photos, List<RectInt> bounds, RectInt union)
    {
        const int Gap = 40;
        int totalWidth = Margin * 2;
        foreach (RectInt b in bounds) totalWidth += b.width;
        totalWidth += Gap * (bounds.Count - 1);
        int height = union.height + Margin * 2;
        Texture2D group = new Texture2D(totalWidth, height, TextureFormat.RGBA32, false);
        group.SetPixels32(new Color32[totalWidth * height]); // all transparent
        int x = Margin;
        for (int i = 0; i < photos.Count; i++)
        {
            RectInt b = bounds[i];
            // Same height on screen as in the photo, so everyone stands on the same floor line
            group.SetPixels(x, Margin + (b.yMin - union.yMin), b.width, b.height, photos[i].photo.GetPixels(b.x, b.y, b.width, b.height));
            x += b.width + Gap;
        }
        group.Apply();
        File.WriteAllBytes(Path.Combine(OutputFolder, "main_characters.png"), group.EncodeToPNG());
        Object.DestroyImmediate(group);
    }
}
