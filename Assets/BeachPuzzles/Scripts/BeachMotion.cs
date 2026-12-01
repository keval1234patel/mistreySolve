using System.Collections.Generic;
using UnityEngine;

// BeachMotion makes the beach feel alive:
//   - waves roll up the sand and slide back, with white foam, again and again
//   - the sea gently rises and falls, and little sparkles of sunlight twinkle on it
//   - seagulls glide in big circles over the water, and the ones standing on posts bob their heads
//   - crabs scuttle sideways on the wet sand, wiggling their legs
//   - palm leaves and the lifeguard's flags flutter in the sea breeze, and the kite dances in the sky
//   - the sailing boats bob and roll on the waves, and the lighthouse lamp turns round and round
// Nothing here is a clue or a wall, so the player is never pushed about. BeachBuilder adds it.
public class BeachMotion : MonoBehaviour
{
    // ---------- Waves ----------
    const float WaveSeconds = 7f;                    // one wave comes in and goes out in this time
    const float WaveReach = 1.4f;                    // how far up the sand a wave runs (metres)
    const float SeaRise = 0.02f;                     // the sea rises and falls this much

    // ---------- Seagulls ----------
    const int FlyingGulls = 6;
    const float GullSpeed = 5f;                      // metres per second
    const float GullMinHeight = 6f, GullMaxHeight = 11f;

    // ---------- Other movements ----------
    const float CrabStep = 0.5f;                     // how far a crab scuttles each way (metres)
    const float BreezeSpeed = 1.3f;
    const float PalmSwayDegrees = 4f;
    const float FlagFlutterDegrees = 14f;
    const float LighthouseDegreesPerSecond = 40f;

    // ---------- Things to move (filled in by BeachBuilder) ----------
    public Transform sea;
    public readonly List<Transform> foam = new List<Transform>();     // the foam lines at the edge of the waves
    public Transform wash;                                            // the thin sheet of water that runs up the sand
    public Material washMaterial;
    public float shoreZ;                                              // where the sea meets the sand
    public readonly List<Transform> crabs = new List<Transform>();
    public readonly List<Transform> boats = new List<Transform>();
    public readonly List<Transform> sparkles = new List<Transform>();
    public Transform kite;
    public Transform lighthouseLamp;

    // One flying seagull
    class Gull
    {
        public Transform body, leftWing, rightWing;
        public Vector3 centre;
        public float radius, angle, height, phase;
    }

    readonly List<Gull> gulls = new List<Gull>();
    readonly List<Transform> gullHeads = new List<Transform>();
    readonly List<Transform> palmFronds = new List<Transform>();
    readonly List<Transform> flags = new List<Transform>();
    readonly List<Vector3> crabStarts = new List<Vector3>();
    readonly List<Vector3> boatStarts = new List<Vector3>();
    readonly List<Quaternion> boatTurns = new List<Quaternion>();
    readonly List<Vector3> foamStarts = new List<Vector3>();
    Vector3 seaStart, washStart, kiteStart;
    readonly List<Quaternion> frondStarts = new List<Quaternion>();
    readonly List<Quaternion> flagStarts = new List<Quaternion>();

    // Fixed random numbers, so the beach moves the same way every time
    readonly System.Random random = new System.Random(8);
    float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Start runs once, after the whole beach (and the puzzle) is built
    void Start()
    {
        foreach (Transform t in FindObjectsByType<Transform>())
        {
            if (t.name == "Gull Head") gullHeads.Add(t);
            else if (t.name == "Palm Frond") { palmFronds.Add(t); frondStarts.Add(t.localRotation); }
            else if (t.name == "Flag Cloth") { flags.Add(t); flagStarts.Add(t.localRotation); }
        }
        if (sea != null) seaStart = sea.localPosition;
        if (wash != null) washStart = wash.localPosition;
        if (kite != null) kiteStart = kite.localPosition;
        foreach (Transform f in foam) foamStarts.Add(f.localPosition);
        foreach (Transform c in crabs) crabStarts.Add(c.localPosition);
        foreach (Transform b in boats) { boatStarts.Add(b.localPosition); boatTurns.Add(b.localRotation); }
        MakeFlyingGulls();
    }

    // A few seagulls gliding in big circles over the sea and the beach
    void MakeFlyingGulls()
    {
        Transform flock = new GameObject("Flying Seagulls").transform;
        for (int i = 0; i < FlyingGulls; i++)
        {
            Transform body = BeachProps.Seagull(flock, Vector3.zero, 0f, false, out Transform left, out Transform right);
            gulls.Add(new Gull
            {
                body = body, leftWing = left, rightWing = right,
                centre = new Vector3(Rand(-12f, 12f), 0f, shoreZ + Rand(2f, 14f)),
                radius = Rand(6f, 14f), angle = Rand(0f, Mathf.PI * 2f), height = Rand(GullMinHeight, GullMaxHeight), phase = Rand(0f, 10f),
            });
        }
    }

    // Update runs every frame: move everything a little
    void Update()
    {
        float time = Time.time;
        float dt = Time.deltaTime;

        // The waves: each wave runs up the sand (quickly), then slides back down (slowly)
        float cycle = (time % WaveSeconds) / WaveSeconds;
        float reach = cycle < 0.35f ? Mathf.SmoothStep(0f, 1f, cycle / 0.35f) : Mathf.SmoothStep(1f, 0f, (cycle - 0.35f) / 0.65f);
        if (wash != null)
        {
            wash.localPosition = washStart + Vector3.back * (reach * WaveReach);
            if (washMaterial != null)
            {
                Color c = washMaterial.color;
                c.a = 0.25f + 0.35f * reach;
                washMaterial.color = c;
            }
        }
        for (int i = 0; i < foam.Count; i++)
        {
            float own = Mathf.Repeat(cycle + i * 0.12f, 1f); // the foam lines follow each other
            float r = own < 0.35f ? Mathf.SmoothStep(0f, 1f, own / 0.35f) : Mathf.SmoothStep(1f, 0f, (own - 0.35f) / 0.65f);
            foam[i].localPosition = foamStarts[i] + Vector3.back * (r * WaveReach * (1f - i * 0.15f));
            foam[i].localScale = new Vector3(foam[i].localScale.x, foam[i].localScale.y, 0.25f + 0.35f * r);
        }
        if (sea != null) sea.localPosition = seaStart + Vector3.up * (Mathf.Sin(time * 0.7f) * SeaRise);

        // Sparkles of sunlight on the water: each one twinkles in and out
        for (int i = 0; i < sparkles.Count; i++)
            sparkles[i].localScale = Vector3.one * Mathf.Max(0f, Mathf.Sin(time * 2.3f + i * 1.7f)) * 0.14f;

        // Seagulls: gliding round, flapping now and then; standing ones look about
        foreach (Gull g in gulls) FlyGull(g, time, dt);
        for (int i = 0; i < gullHeads.Count; i++)
        {
            if (gullHeads[i] == null) continue;
            float look = Mathf.Sin(time * 0.9f + i * 2f);
            gullHeads[i].localRotation = Quaternion.Euler(Mathf.Max(0f, Mathf.Sin(time * 1.7f + i)) * 25f, look * 40f, 0f);
        }

        // Crabs scuttle sideways and back, legs wiggling
        for (int i = 0; i < crabs.Count; i++)
        {
            if (crabs[i] == null) continue;
            float step = Mathf.Sin(time * 0.8f + i * 2.1f);
            crabs[i].localPosition = crabStarts[i] + crabs[i].localRotation * Vector3.right * (step * CrabStep);
            Transform legs = crabs[i].Find("Crab Legs");
            if (legs != null) legs.localRotation = Quaternion.Euler(Mathf.Sin(time * 18f + i) * 10f, 0f, 0f);
        }

        // The sea breeze: palm leaves sway and the flags flutter
        for (int i = 0; i < palmFronds.Count; i++)
        {
            float wave = Mathf.Sin(time * BreezeSpeed + i * 0.7f) * 0.7f + Mathf.Sin(time * BreezeSpeed * 2.1f + i) * 0.3f;
            palmFronds[i].localRotation = frondStarts[i] * Quaternion.Euler(wave * PalmSwayDegrees, 0f, wave * PalmSwayDegrees * 0.5f);
        }
        for (int i = 0; i < flags.Count; i++)
            flags[i].localRotation = flagStarts[i] * Quaternion.Euler(0f, Mathf.Sin(time * 5f + i) * FlagFlutterDegrees, Mathf.Sin(time * 3.1f + i) * 3f);

        // The kite dances on the wind
        if (kite != null)
        {
            kite.localPosition = kiteStart + new Vector3(Mathf.Sin(time * 0.6f) * 0.8f, Mathf.Sin(time * 0.9f) * 0.5f, 0f);
            kite.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 1.1f) * 18f);
        }

        // Boats bob up and down and roll a little on the waves
        for (int i = 0; i < boats.Count; i++)
        {
            boats[i].localPosition = boatStarts[i] + Vector3.up * (Mathf.Sin(time * 1.1f + i * 1.9f) * 0.12f);
            boats[i].localRotation = boatTurns[i] * Quaternion.Euler(Mathf.Sin(time * 0.8f + i) * 3f, 0f, Mathf.Sin(time * 1.2f + i * 1.3f) * 5f);
        }

        // The lighthouse lamp turns round and round
        if (lighthouseLamp != null) lighthouseLamp.Rotate(0f, LighthouseDegreesPerSecond * dt, 0f, Space.Self);
    }

    // A seagull glides round its circle: flapping for a while, then gliding with its wings held out
    void FlyGull(Gull g, float time, float dt)
    {
        g.angle += GullSpeed / g.radius * dt;
        Vector3 position = g.centre + new Vector3(Mathf.Cos(g.angle) * g.radius, g.height + Mathf.Sin(time * 0.4f + g.phase) * 0.8f, Mathf.Sin(g.angle) * g.radius);
        Vector3 ahead = new Vector3(-Mathf.Sin(g.angle), 0f, Mathf.Cos(g.angle));
        g.body.position = position;
        g.body.rotation = Quaternion.LookRotation(ahead) * Quaternion.Euler(0f, 0f, 15f);
        bool flapping = Mathf.Sin(time * 0.5f + g.phase) > 0.4f;
        float flap = flapping ? Mathf.Sin(time * 7f * Mathf.PI * 2f / 3f + g.phase) * 30f : 6f;
        g.leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
        g.rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
    }
}
