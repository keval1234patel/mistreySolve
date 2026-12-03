using UnityEngine;

// MeltingTub makes the ice cream tub in "Pack Away the Shopping!" slowly "sweat": little drops of water
// appear on its sides, and a puddle grows on the floor where it was left. It is only for fun (there is no
// time limit): it stops as soon as the ice cream is safe in the freezer.
public class MeltingTub : MonoBehaviour
{
    const float FullyWetSeconds = 75f;     // after this long the drops (and the puddle) are as big as they get
    const int Drops = 12;
    const float TubRadius = 0.077f;
    const float DropSize = 0.016f;
    const float PuddleSize = 0.32f;
    static readonly Color WaterColour = new Color(0.65f, 0.82f, 0.95f);

    // Set by the puzzle: the tub (an item the player can pick up)
    public PutBackItem item;

    Transform[] drops;
    Transform puddle;
    float startTime;

    // Start: make the drops (on the tub, so they move with it) and the puddle (on the floor, where it was left)
    void Start()
    {
        startTime = Time.time;
        drops = new Transform[Drops];
        System.Random random = new System.Random(7);
        for (int i = 0; i < Drops; i++)
        {
            float angle = (float)random.NextDouble() * Mathf.PI * 2f;
            float height = -0.045f + (float)random.NextDouble() * 0.07f;
            Vector3 spot = new Vector3(Mathf.Cos(angle) * TubRadius, height, Mathf.Sin(angle) * TubRadius);
            GameObject drop = Shapes.Part(PrimitiveType.Sphere, "Water Drop", spot, Vector3.zero, WaterColour, transform, false, 1f);
            Shapes.Glow(drop, WaterColour * 0.2f);
            drops[i] = drop.transform;
        }

        GameObject floorPuddle = Shapes.Part(PrimitiveType.Cylinder, "Water Puddle", new Vector3(transform.position.x, 0.003f, transform.position.z), Vector3.zero, WaterColour, null, false, 1f);
        puddle = floorPuddle.transform;
    }

    // Every frame (until the ice cream is in the freezer): the drops and the puddle grow
    void Update()
    {
        if (item.IsPlaced) return;
        float wet = Mathf.Clamp01((Time.time - startTime) / FullyWetSeconds);
        for (int i = 0; i < Drops; i++)
        {
            float growsFrom = (float)i / Drops * 0.6f;   // the drops appear one after another
            float size = Mathf.Clamp01((wet - growsFrom) / 0.4f) * DropSize;
            drops[i].localScale = new Vector3(size, size * 1.3f, size);
        }
        if (!item.IsHeld) puddle.localScale = new Vector3(PuddleSize * wet, 0.002f, PuddleSize * 0.8f * wet);
    }
}
