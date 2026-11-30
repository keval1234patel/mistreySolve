using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// PortraitStudio takes a small "photo" of every suspect's face, once, right after the place is built.
// The story screen shows these photos on the "Meet the suspects" cards, and the message box shows
// them next to what someone says.
//
// So that a person looks the SAME in every puzzle (and no clue gives anything away - like cake on
// someone's face), the photo is not taken of the person standing in the place. Instead the category
// builds a fresh, clean copy of them in a hidden "photo studio" far below the place, the photo is
// taken there with its own soft lights and plain background, and the copy is removed again.
// (If a category cannot build a copy, the person in the place is photographed instead.)
public class PortraitStudio : MonoBehaviour
{
    // Size of each photo in pixels (square)
    const int PhotoSize = 256;

    // How far in front of the face the camera stands, and how wide it sees (for head and shoulders)
    const float CameraDistance = 0.95f;          // metres, for an adult (kids are scaled down)
    const float CameraFieldOfView = 30f;         // degrees
    const float CameraHeightAboveNeck = 0.06f;   // aim just below the eyes, so the shoulders show too

    // The hidden photo studio: far below the place, where nothing else is. People stand 3 m apart.
    static readonly Vector3 StudioSpot = new Vector3(0f, -200f, 0f);
    const float StudioSpacing = 3f;

    // A Unity layer used only by the studio, so its camera sees nothing but the person being photographed
    const int StudioLayer = 31;

    // Studio lights: a soft main light from the front-left, and a weaker one from the other side
    static readonly Color KeyLightColor = new Color(1f, 0.96f, 0.9f);
    const float KeyLightIntensity = 0.9f;
    const float FillLightIntensity = 0.35f;

    // The plain, calm background behind everyone
    static readonly Color PhotoBackground = new Color(0.55f, 0.68f, 0.85f);

    // A soft light next to the camera, used when photographing someone in the place instead
    const float FaceLightIntensity = 0.9f;
    const float FaceLightRange = 3f;

    // The finished photos, by suspect name
    readonly Dictionary<string, Texture> photos = new Dictionary<string, Texture>();

    // The photo of one suspect, or null if it has not been taken (yet)
    public Texture PhotoOf(string suspectName)
    {
        return photos.TryGetValue(suspectName, out Texture photo) ? photo : null;
    }

    // Start runs once: wait one frame (so the place is completely built), then take the photos
    void Start()
    {
        StartCoroutine(TakePhotosNextFrame());
    }

    // Wait a frame, then photograph each suspect
    IEnumerator TakePhotosNextFrame()
    {
        yield return null;
        GameManager game = GameManager.Instance;
        if (game == null || game.Suspects == null) yield break;
        var buildCopy = game.CurrentCategory != null ? game.CurrentCategory.BuildPersonForPhoto : null;

        // One camera, reused for every photo
        GameObject studio = new GameObject("Portrait Camera");
        Camera cam = studio.AddComponent<Camera>();
        cam.enabled = false; // it only draws when we ask it to
        cam.fieldOfView = CameraFieldOfView;
        cam.nearClipPlane = 0.05f;

        for (int i = 0; i < game.Suspects.Length; i++)
        {
            SuspectNPC suspect = game.Suspects[i];
            if (suspect == null) continue;

            // A clean copy in the studio (the normal way), or the person in the place
            Vector3 spot = StudioSpot + new Vector3(i * StudioSpacing, 0f, 0f);
            SuspectNPC copy = buildCopy != null ? buildCopy(suspect.suspectName, spot, spot + Vector3.back) : null;
            if (copy != null)
            {
                photos[suspect.suspectName] = PhotographCopy(cam, copy);
                copy.gameObject.SetActive(false);
                Destroy(copy.gameObject);
            }
            else if (suspect.head != null)
            {
                photos[suspect.suspectName] = PhotographInPlace(cam, suspect);
            }
        }
        Destroy(studio);
    }

    // Photograph a clean copy in the studio: only the studio layer, a plain background and studio lights
    Texture PhotographCopy(Camera cam, SuspectNPC copy)
    {
        SurfaceDresser.DressObject(copy.gameObject); // the same real fabric on their clothes as in the place
        foreach (Transform t in copy.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = StudioLayer;

        cam.cullingMask = 1 << StudioLayer;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = PhotoBackground;
        AimAtFace(cam, copy);

        Light key = StudioLight(cam.transform.position + Vector3.up * 0.6f + copy.transform.right * -0.8f, copy, KeyLightIntensity);
        Light fill = StudioLight(cam.transform.position + copy.transform.right * 0.9f, copy, FillLightIntensity);
        Texture photo = Render(cam);
        Destroy(key.gameObject);
        Destroy(fill.gameObject);
        return photo;
    }

    // A soft light shining at the person, that only lights the studio
    static Light StudioLight(Vector3 position, SuspectNPC copy, float intensity)
    {
        Light light = new GameObject("Studio Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.position = position;
        light.transform.LookAt(copy.head.position);
        light.intensity = intensity;
        light.color = KeyLightColor;
        light.shadows = LightShadows.None;
        light.cullingMask = 1 << StudioLayer;
        return light;
    }

    // Photograph the person where they stand in the place (only if no clean copy could be made)
    Texture PhotographInPlace(Camera cam, SuspectNPC suspect)
    {
        cam.cullingMask = ~(1 << StudioLayer);
        cam.clearFlags = RenderSettings.skybox != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
        cam.backgroundColor = PhotoBackground;
        AimAtFace(cam, suspect);

        Light faceLight = cam.gameObject.AddComponent<Light>();
        faceLight.type = LightType.Point;
        faceLight.intensity = FaceLightIntensity;
        faceLight.range = FaceLightRange;
        faceLight.shadows = LightShadows.None;
        Texture photo = Render(cam);
        Destroy(faceLight);
        return photo;
    }

    // Stand the camera in front of the face, looking straight at it
    static void AimAtFace(Camera cam, SuspectNPC person)
    {
        float scale = person.transform.lossyScale.y; // kids are smaller, so the camera comes closer
        person.head.localRotation = Quaternion.identity; // looking straight at the camera
        Vector3 target = person.head.TransformPoint(new Vector3(0f, CameraHeightAboveNeck, 0f));
        cam.transform.position = target + person.transform.forward * (CameraDistance * scale) + Vector3.up * 0.03f * scale;
        cam.transform.LookAt(target);
    }

    // Draw what the camera sees into a new picture
    static Texture Render(Camera cam)
    {
        RenderTexture photo = new RenderTexture(PhotoSize, PhotoSize, 24);
        cam.targetTexture = photo;
        cam.Render();
        cam.targetTexture = null;
        return photo;
    }

    // Free the photos' memory when the place is unloaded
    void OnDestroy()
    {
        foreach (Texture photo in photos.Values)
            if (photo is RenderTexture rt) rt.Release();
    }
}
