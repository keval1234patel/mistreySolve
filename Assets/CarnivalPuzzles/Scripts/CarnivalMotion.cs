using System.Collections.Generic;
using UnityEngine;

// CarnivalMotion brings the night-time carnival to life:
//   - the Ferris wheel turns slowly, and its gondolas always hang upright
//   - the carousel goes round, its horses gently rising and falling (a puzzle can stop it)
//   - the light bulbs twinkle and "chase" round the rides and stalls
//   - the goats nibble now and then
//   - colourful fireworks burst high in the sky every few seconds, lighting up the fair for a moment
// Nothing here is a clue or a wall, so the player is never pushed about. CarnivalBuilder adds it.
public class CarnivalMotion : MonoBehaviour
{
    // ---------- Ferris wheel ----------
    const float WheelDegreesPerSecond = 6f;          // a slow, calm turn (one full turn a minute)

    // ---------- Carousel ----------
    const float CarouselDegreesPerSecond = 22f;
    const float HorseBob = 0.16f;                    // how far the horses rise and fall (metres)
    const float HorseBobSpeed = 2.2f;

    // ---------- Bulbs ----------
    const float TwinkleSpeed = 3f;
    const float ChaseSpeed = 6f;                     // how fast the light "runs" along a row of bulbs
    const float DimmestBulb = 0.35f;                 // a bulb never goes fully dark (0 = off, 1 = full)

    // ---------- Goats ----------
    const float NibbleDegrees = 28f;

    // ---------- Fireworks ----------
    const float FireworkMinGap = 2.5f, FireworkMaxGap = 5.5f;  // seconds between bursts
    const int SparksPerBurst = 26;
    const float SparkSpeed = 7f;                     // metres per second when the burst starts
    const float SparkLife = 1.7f;                    // seconds a spark lives
    const float SparkGravity = 3f;
    const float FlashRange = 60f, FlashIntensity = 1.2f;
    static readonly Vector3 FireworkAreaMin = new Vector3(-22f, 20f, 26f);  // far behind the Ferris wheel
    static readonly Vector3 FireworkAreaMax = new Vector3(22f, 30f, 42f);

    // ---------- Things to move (filled in by CarnivalBuilder) ----------
    public Transform wheel;                          // turns round its own Z axis (the axle)
    public bool wheelRunning = true;                 // false = stopped (a puzzle can stop it)
    public readonly List<Transform> gondolas = new List<Transform>();
    public Transform carousel;                       // turns round its own Y axis
    public readonly List<Transform> horses = new List<Transform>();
    public bool carouselRunning = true;              // false = stopped (a puzzle can stop it)

    // One twinkling bulb: its material, its glow colour and where it is in its row
    class Bulb
    {
        public Material material;
        public Color glow;
        public float phase;
        public bool chases;
    }

    // One firework spark
    class Spark
    {
        public Transform transform;
        public Material material;
        public Vector3 velocity;
        public float startTime;
        public Color color;
    }

    readonly List<Bulb> bulbs = new List<Bulb>();
    readonly List<Transform> goatHeads = new List<Transform>();
    readonly List<float> goatPhases = new List<float>();
    readonly List<Vector3> horseStarts = new List<Vector3>();
    readonly List<Spark> sparks = new List<Spark>();
    readonly List<Quaternion> gondolaRotations = new List<Quaternion>();
    Light flash;
    float nextFirework, lastBurst = -100f;

    // Fixed random numbers, so the fair sparkles the same way every time
    readonly System.Random random = new System.Random(31);
    float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Start runs once, after the whole place (and the puzzle) is built: find the bulbs and goats, make the fireworks
    void Start()
    {
        foreach (MeshRenderer renderer in FindObjectsByType<MeshRenderer>())
        {
            if (renderer.name != CarnivalProps.BulbName) continue;
            Material m = renderer.material;
            bool onRide = renderer.transform.IsChildOf(wheel != null ? wheel : transform) || (carousel != null && renderer.transform.IsChildOf(carousel));
            bulbs.Add(new Bulb
            {
                material = m,
                glow = m.GetColor("_EmissionColor"),
                phase = onRide ? bulbs.Count * 0.9f : Rand(0f, 20f), // bulbs on the rides "chase" one after another
                chases = onRide || Rand(0f, 1f) < 0.3f,
            });
        }
        foreach (Transform t in FindObjectsByType<Transform>())
            if (t.name == "Goat Head")
            {
                goatHeads.Add(t);
                goatPhases.Add(Rand(0f, 10f));
            }
        foreach (Transform horse in horses) horseStarts.Add(horse.localPosition);
        foreach (Transform gondola in gondolas) gondolaRotations.Add(gondola.rotation);
        MakeFireworks();
        nextFirework = Time.time + 1.5f;
    }

    // A pool of sparks (hidden until a firework bursts) and one flash light
    void MakeFireworks()
    {
        Transform sky = new GameObject("Fireworks").transform;
        for (int i = 0; i < SparksPerBurst * 2; i++) // two bursts can be in the sky at the same time
        {
            GameObject spark = Shapes.Part(PrimitiveType.Sphere, "Firework Spark", Vector3.zero, Vector3.one * 0.35f, Color.white, sky, false, 0f);
            spark.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            spark.SetActive(false);
            sparks.Add(new Spark { transform = spark.transform, material = spark.GetComponent<Renderer>().material, startTime = -100f });
        }
        flash = new GameObject("Firework Flash").AddComponent<Light>();
        flash.transform.SetParent(sky, false);
        flash.type = LightType.Point;
        flash.range = FlashRange;
        flash.intensity = 0f;
        flash.shadows = LightShadows.None;
    }

    // Update runs every frame: move and light everything a little
    void Update()
    {
        float time = Time.time;
        float dt = Time.deltaTime;

        // The Ferris wheel turns; each gondola keeps hanging straight down
        if (wheel != null && wheelRunning)
        {
            wheel.Rotate(0f, 0f, WheelDegreesPerSecond * dt, Space.Self);
            for (int i = 0; i < gondolas.Count; i++) gondolas[i].rotation = gondolaRotations[i];
        }

        // The carousel goes round and its horses go up and down (only while it is running)
        if (carousel != null && carouselRunning)
        {
            carousel.Rotate(0f, CarouselDegreesPerSecond * dt, 0f, Space.Self);
            for (int i = 0; i < horses.Count; i++)
                horses[i].localPosition = horseStarts[i] + Vector3.up * (Mathf.Sin(time * HorseBobSpeed + i * 1.3f) * HorseBob);
        }

        // Bulbs: some twinkle gently, the ones on the rides chase each other round
        foreach (Bulb b in bulbs)
        {
            float level = b.chases
                ? (Mathf.Sin(time * ChaseSpeed - b.phase) > 0.2f ? 1f : DimmestBulb)
                : Mathf.Lerp(DimmestBulb + 0.3f, 1f, 0.5f + 0.5f * Mathf.Sin(time * TwinkleSpeed + b.phase));
            b.material.SetColor("_EmissionColor", b.glow * level);
        }

        // Goats lower their heads to nibble the grass, then look up again
        for (int i = 0; i < goatHeads.Count; i++)
        {
            if (goatHeads[i] == null) continue;
            float nibble = Mathf.Max(0f, Mathf.Sin(time * 0.8f + goatPhases[i])) * NibbleDegrees;
            goatHeads[i].localRotation = Quaternion.Euler(nibble, 0f, 0f);
        }

        UpdateFireworks(time, dt);
    }

    // Start a new burst now and then, and move the sparks that are flying
    void UpdateFireworks(float time, float dt)
    {
        if (time >= nextFirework)
        {
            Burst(time);
            nextFirework = time + Rand(FireworkMinGap, FireworkMaxGap);
        }

        // The flash fades quickly after each burst
        flash.intensity = Mathf.Max(0f, FlashIntensity * (1f - (time - lastBurst) / 0.6f));

        foreach (Spark s in sparks)
        {
            float age = time - s.startTime;
            if (age < 0f || age > SparkLife)
            {
                if (s.transform.gameObject.activeSelf) s.transform.gameObject.SetActive(false);
                continue;
            }
            s.velocity += Vector3.down * SparkGravity * dt;
            s.velocity *= 1f - 0.9f * dt; // air slows them down
            s.transform.position += s.velocity * dt;
            float life = 1f - age / SparkLife;
            s.transform.localScale = Vector3.one * (0.12f + 0.3f * life);
            s.material.SetColor("_EmissionColor", s.color * (1.6f * life));
        }
    }

    // One firework: sparks of one or two colours fly out in a ball from a point high in the sky
    void Burst(float time)
    {
        Vector3 centre = new Vector3(Rand(FireworkAreaMin.x, FireworkAreaMax.x), Rand(FireworkAreaMin.y, FireworkAreaMax.y), Rand(FireworkAreaMin.z, FireworkAreaMax.z));
        Color first = CarnivalProps.FairColors[random.Next(CarnivalProps.FairColors.Length)];
        Color second = CarnivalProps.FairColors[random.Next(CarnivalProps.FairColors.Length)];
        int used = 0;
        foreach (Spark s in sparks)
        {
            if (used >= SparksPerBurst) break;
            if (time - s.startTime < SparkLife) continue; // still flying from the last burst
            Vector3 direction = new Vector3(Rand(-1f, 1f), Rand(-1f, 1f), Rand(-1f, 1f)).normalized;
            s.transform.position = centre;
            s.velocity = direction * SparkSpeed * Rand(0.8f, 1.1f);
            s.startTime = time;
            s.color = used % 2 == 0 ? first : second;
            s.material.color = Color.Lerp(s.color, Color.white, 0.4f);
            s.material.EnableKeyword("_EMISSION");
            s.transform.gameObject.SetActive(true);
            used++;
        }
        flash.transform.position = centre;
        flash.color = first;
        lastBurst = time;
    }
}
