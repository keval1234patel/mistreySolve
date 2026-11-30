using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// PortraitStudio takes a small "photo" of every suspect's face, once, right after the place is built.
// The story screen shows these photos on the "Meet the suspects" cards, so the player knows
// who is who before the puzzle starts. The photos are real views of the 3D characters.
public class PortraitStudio : MonoBehaviour
{
    // Size of each photo in pixels (square)
    const int PhotoSize = 256;

    // How far in front of the face the camera stands, and how wide it sees (for head and shoulders)
    const float CameraDistance = 0.95f;   // metres, for an adult (kids are scaled down)
    const float CameraFieldOfView = 30f;  // degrees
    const float CameraHeightAboveNeck = 0.06f; // aim just below the eyes, so the shoulders show too

    // A soft light next to the camera, only switched on while a photo is taken (so faces are never dark)
    const float FaceLightIntensity = 0.9f;
    const float FaceLightRange = 3f;
    static readonly Color FaceLightColor = new Color(1f, 0.96f, 0.9f);

    // Background used if the place has no sky (a calm blue)
    static readonly Color PhotoBackground = new Color(0.55f, 0.68f, 0.85f);

    // The finished photos, by suspect name
    readonly Dictionary<string, Texture> photos = new Dictionary<string, Texture>();

    // The photo of one suspect, or null if it has not been taken (yet)
    public Texture PhotoOf(string suspectName)
    {
        return photos.TryGetValue(suspectName, out Texture photo) ? photo : null;
    }

    // Start runs once: wait one frame (so every suspect and every puzzle change is in place), then take the photos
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

        // One camera and one light, reused for every photo
        GameObject studio = new GameObject("Portrait Camera");
        Camera cam = studio.AddComponent<Camera>();
        cam.enabled = false; // it only draws when we ask it to
        cam.fieldOfView = CameraFieldOfView;
        cam.nearClipPlane = 0.05f;
        cam.clearFlags = RenderSettings.skybox != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
        cam.backgroundColor = PhotoBackground;

        Light faceLight = studio.AddComponent<Light>();
        faceLight.type = LightType.Point;
        faceLight.intensity = FaceLightIntensity;
        faceLight.range = FaceLightRange;
        faceLight.color = FaceLightColor;
        faceLight.shadows = LightShadows.None;

        foreach (SuspectNPC suspect in game.Suspects)
        {
            if (suspect == null || suspect.head == null) continue;
            photos[suspect.suspectName] = TakePhoto(cam, faceLight, suspect);
        }

        faceLight.enabled = false;
        Destroy(studio);
    }

    // Point the camera at one suspect's face and draw the picture into a texture
    Texture TakePhoto(Camera cam, Light faceLight, SuspectNPC suspect)
    {
        float scale = suspect.transform.lossyScale.y; // kids are smaller, so the camera comes closer
        suspect.head.localRotation = Quaternion.identity; // looking straight at the camera, not at the player
        Vector3 target = suspect.head.TransformPoint(new Vector3(0f, CameraHeightAboveNeck, 0f));
        Vector3 front = suspect.transform.forward;

        cam.transform.position = target + front * (CameraDistance * scale) + Vector3.up * 0.03f * scale;
        cam.transform.LookAt(target);

        RenderTexture photo = new RenderTexture(PhotoSize, PhotoSize, 24);
        cam.targetTexture = photo;
        faceLight.enabled = true;
        cam.Render();
        faceLight.enabled = false;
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
