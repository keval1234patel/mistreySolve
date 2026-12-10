using UnityEngine;

// WalkMarker: a small gold ring on the floor where the player tapped to walk (phones).
// It gently pulses until the player arrives (or walks somewhere else). Made from a flat cylinder, so it costs no space.
public class WalkMarker : MonoBehaviour
{
    const float Size = 0.32f;           // metres across
    const float PulseSpeed = 5f;
    static readonly Color Gold = new Color(1f, 0.82f, 0.3f);

    static WalkMarker current;
    Transform ring;

    // Show the ring at a spot on the floor (moves the old one if it is still there)
    public static void Show(Vector3 floorSpot)
    {
        if (current == null)
        {
            GameObject marker = new GameObject("Walk Marker");
            current = marker.AddComponent<WalkMarker>();
            GameObject disc = Shapes.Part(PrimitiveType.Cylinder, "Walk Marker Ring", Vector3.zero, new Vector3(Size, 0.004f, Size), Gold, marker.transform, false, 0.6f);
            Shapes.Glow(disc, Gold * 0.6f);
            disc.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            current.ring = disc.transform;
        }
        current.gameObject.SetActive(true);
        current.transform.position = floorSpot + Vector3.up * 0.01f; // just above the floor, so it is not hidden in it
    }

    // The player arrived (or stopped): hide the ring
    public static void Hide()
    {
        if (current != null) current.gameObject.SetActive(false);
    }

    void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * PulseSpeed) * 0.12f;
        ring.localScale = new Vector3(Size * pulse, 0.004f, Size * pulse);
    }
}
