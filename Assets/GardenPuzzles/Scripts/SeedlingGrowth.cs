using UnityEngine;

// SeedlingGrowth: when a seedling is planted in "Planting Day!", its pot disappears (it is in the ground now)
// and the plant grows a little bigger with a happy bounce.
public class SeedlingGrowth : MonoBehaviour
{
    const float GrowSeconds = 0.7f;
    const float GrownSize = 1.35f;     // how much bigger it gets
    const float Bounce = 0.15f;        // a little overshoot before it settles

    // Set by the puzzle
    public GameObject pot;
    public Transform plant;

    float growStart = -1f;

    // Planted: hide the pot and start growing
    public void Plant()
    {
        if (pot != null) pot.SetActive(false);
        growStart = Time.time;
    }

    // Every frame while growing: grow up to its new size, overshooting a little first
    void Update()
    {
        if (growStart < 0f) return;
        float t = Mathf.Clamp01((Time.time - growStart) / GrowSeconds);
        float size = Mathf.Lerp(1f, GrownSize, t) + Mathf.Sin(t * Mathf.PI) * Bounce;
        plant.localScale = Vector3.one * size;
        if (t >= 1f) growStart = -1f;
    }
}
