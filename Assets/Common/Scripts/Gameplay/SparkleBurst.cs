using UnityEngine;

// SparkleBurst: a little burst of glowing golden and white sparkles that fly out, shrink and disappear
// (for example when an item clicks into its place). It removes itself when it is finished.
public class SparkleBurst : MonoBehaviour
{
    const int Sparkles = 14;
    const float Lifetime = 0.8f;           // seconds
    const float Speed = 0.9f;              // metres per second at the start
    const float SparkleSize = 0.035f;
    static readonly Color[] Colours = { new Color(1f, 0.85f, 0.3f), Color.white, new Color(1f, 0.65f, 0.2f) };

    Transform[] sparkles;
    Vector3[] directions;
    float startTime;

    // Make a burst at a point in the world
    public static void Spawn(Vector3 position)
    {
        GameObject burst = new GameObject("Sparkle Burst");
        burst.transform.position = position;
        burst.AddComponent<SparkleBurst>();
    }

    // Start: make the sparkles, each heading out in its own direction
    void Start()
    {
        startTime = Time.time;
        sparkles = new Transform[Sparkles];
        directions = new Vector3[Sparkles];
        for (int i = 0; i < Sparkles; i++)
        {
            Color colour = Colours[i % Colours.Length];
            GameObject sparkle = Shapes.Part(PrimitiveType.Sphere, "Sparkle Glow", Vector3.zero, Vector3.one * SparkleSize, colour, transform, false, 0.9f);
            Shapes.Glow(sparkle, colour * 1.5f);
            sparkle.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            sparkles[i] = sparkle.transform;
            directions[i] = Random.onUnitSphere;
        }
    }

    // Every frame: fly out (slowing down), shrink, and disappear at the end
    void Update()
    {
        float t = (Time.time - startTime) / Lifetime;
        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }
        float travelled = Speed * Lifetime * (t - t * t / 2f); // fast at first, then slowing
        for (int i = 0; i < Sparkles; i++)
        {
            sparkles[i].localPosition = directions[i] * travelled;
            sparkles[i].localScale = Vector3.one * SparkleSize * (1f - t);
        }
    }
}
