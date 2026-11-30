using UnityEngine;
using UnityEngine.Rendering;

// PlaceFinisher adds the finishing touches to any place (kitchen, garden, school) once it and its
// puzzle are built, so every category looks and sounds its best without each builder doing it:
//   1. real textures on walls, floors, furniture, plants and clothes (SurfaceDresser)
//   2. reflections, so polished floors, metal and glass show the room around them
//   3. the camera's gentle "finished game" look (CameraLook)
//   4. small moving things: swaying leaves, birds, clouds, pond ripples, dust in the light (AmbientLife)
//   5. the place's background sounds and music (AmbientSound)
public static class PlaceFinisher
{
    // The reflection picture: how sharp it is (pixels) and how far around it sees (metres)
    const int ReflectionResolution = 128;
    static readonly Vector3 ReflectionArea = new Vector3(60f, 20f, 60f);
    const float ReflectionHeight = 1.3f; // taken from about eye height above the player's start

    // Finish the place that was just built for this category
    public static void Finish(GameManager game, PuzzleCategory category)
    {
        PlaceMood mood = category.Mood ?? new PlaceMood();

        SurfaceDresser.DressScene();

        Vector3 start = game.Player != null ? game.Player.transform.position : Vector3.zero;
        AddReflections(start + Vector3.up * ReflectionHeight);

        if (game.Player != null)
        {
            Camera cam = game.Player.GetComponentInChildren<Camera>();
            if (cam != null) cam.gameObject.AddComponent<CameraLook>().warmth = mood.Warmth;
        }

        game.gameObject.AddComponent<AmbientLife>().Setup(mood, start);
        if (AmbientSound.Instance != null) AmbientSound.Instance.PlayTheme(mood.SoundTheme);
    }

    // One reflection probe that takes a single picture of the place (after everything is built),
    // which shiny surfaces then reflect
    static void AddReflections(Vector3 position)
    {
        ReflectionProbe probe = new GameObject("Reflections").AddComponent<ReflectionProbe>();
        probe.transform.position = position;
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
        probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
        probe.resolution = ReflectionResolution;
        probe.size = ReflectionArea;
        probe.RenderProbe();
    }
}
