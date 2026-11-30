using System.Collections.Generic;
using UnityEngine;

// AmbientLife makes a place feel alive with small, calm movements that never get in the way:
//   - leaves on trees and bushes, tulips, reeds and curtains gently sway in the breeze
//   - the clouds slowly drift across the sky
//   - outdoors, a few birds fly round in big circles high above, flapping and gliding
//   - little ripples spread on the pond now and then
//   - indoors, tiny specks of dust float in the sunlight
// It only moves things that are just for looks (none of them are clues or walls), so nothing is
// ever pushed out of reach. PlaceFinisher adds it after the place is built.
public class AmbientLife : MonoBehaviour
{
    // ---------- Swaying in the breeze ----------
    const float BreezeSpeed = 0.9f;          // how fast things sway back and forth
    const float TreeLeavesSway = 0.035f;      // metres a tree's leaf clump moves
    const float BushLeavesSway = 0.012f;      // bushes and pot plants move less
    const float FlowerSwayDegrees = 3.5f;     // tulips, reeds and bulrushes tip this far
    const float CurtainSwayDegrees = 1.2f;    // curtains move only a tiny bit (it is a gentle draught)

    // ---------- Clouds ----------
    const float CloudDriftDegreesPerSecond = 0.25f;

    // ---------- Birds ----------
    const int BirdCount = 3;
    const float BirdMinHeight = 9f, BirdMaxHeight = 14f;
    const float BirdMinCircle = 10f, BirdMaxCircle = 18f;
    const float BirdSpeed = 4.5f;             // metres per second
    const float FlapsPerSecond = 5f;
    static readonly Color BirdColor = new Color(0.18f, 0.17f, 0.17f);

    // ---------- Pond ripples ----------
    const int RippleCount = 3;
    const float RippleSeconds = 2.4f;         // how long one ripple lasts
    const float RippleMaxRadius = 0.45f;
    const float RippleStartAlpha = 0.45f;

    // ---------- Dust in the light ----------
    const int DustPerArea = 28;
    const float DustSize = 0.009f;
    const float DustDriftSpeed = 0.05f;       // metres per second
    static readonly Color DustGlow = new Color(0.35f, 0.32f, 0.25f);

    // One thing that sways: its starting place and turn, and a random start so not everything moves together
    class Swayer
    {
        public Transform transform;
        public Vector3 startPosition;
        public Quaternion startRotation;
        public float phase;
        public float amount;   // metres (moving) or degrees (tipping)
        public bool tips;      // true = tips over a little, false = moves sideways
    }

    // One bird flying round in a circle
    class Bird
    {
        public Transform body, leftWing, rightWing;
        public Vector3 centre;
        public float radius, angle, height, flapPhase;
    }

    // One ripple on the pond
    class Ripple
    {
        public Transform ring;
        public Material material;
        public float startTime;
    }

    // One speck of dust
    class Speck
    {
        public Transform transform;
        public Vector3 start;
        public Bounds area;
        public float phase;
    }

    readonly List<Swayer> swayers = new List<Swayer>();
    readonly List<Bird> birds = new List<Bird>();
    readonly List<Ripple> ripples = new List<Ripple>();
    readonly List<Speck> specks = new List<Speck>();
    Transform clouds;
    Bounds pond;
    bool hasPond;

    // Fixed random numbers, so the place moves the same way every time
    System.Random random = new System.Random(77);
    float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Find everything that should move, and make the birds, ripples and dust
    public void Setup(PlaceMood mood, Vector3 middleOfPlace)
    {
        foreach (MeshRenderer renderer in FindObjectsByType<MeshRenderer>())
        {
            string name = renderer.name;
            if (name == "Tree Leaves" || name == "Birch Leaves" || (name == "Leaves" && renderer.transform.lossyScale.x > 1f))
                AddSwayer(renderer.transform, TreeLeavesSway, false);
            else if (name == "Bush Leaves" || name == "Leaves" || name == "Pot Leaves" || name == "Small Leaves")
                AddSwayer(renderer.transform, BushLeavesSway, false);
            else if (name == "Reed" || name == "Bulrush")
                AddSwayer(renderer.transform, FlowerSwayDegrees, true);
            else if (name == "Curtain")
                AddSwayer(renderer.transform, CurtainSwayDegrees, true);
            else if (name == "Pond Water" && !hasPond)
            {
                pond = renderer.bounds;
                hasPond = true;
            }
        }

        // Whole tulips (not their parts) tip in the breeze
        foreach (Transform t in FindObjectsByType<Transform>())
        {
            if (t.name == "Tulip") AddSwayer(t, FlowerSwayDegrees, true);
            else if (t.name == "Clouds" && t.parent == null) clouds = t;
        }

        if (mood.Outdoors) MakeBirds(middleOfPlace);
        if (hasPond) MakeRipples();
        foreach (Bounds area in mood.DustAreas) MakeDust(area);
    }

    // Remember one thing that sways
    void AddSwayer(Transform t, float amount, bool tips)
    {
        swayers.Add(new Swayer
        {
            transform = t, startPosition = t.localPosition, startRotation = t.localRotation,
            phase = Rand(0f, Mathf.PI * 2f), amount = amount, tips = tips,
        });
    }

    // A few birds: a small dark body with a head and two wings, flying round in big circles
    void MakeBirds(Vector3 middle)
    {
        Transform flock = new GameObject("Birds").transform;
        for (int i = 0; i < BirdCount; i++)
        {
            Transform body = new GameObject("Bird").transform;
            body.SetParent(flock, false);
            Shapes.Part(PrimitiveType.Sphere, "Bird Body", Vector3.zero, new Vector3(0.09f, 0.08f, 0.2f), BirdColor, body, false);
            Shapes.Part(PrimitiveType.Sphere, "Bird Head", new Vector3(0f, 0.03f, 0.11f), Vector3.one * 0.07f, BirdColor, body, false);
            Shapes.Part(PrimitiveType.Cube, "Bird Tail", new Vector3(0f, 0f, -0.13f), new Vector3(0.08f, 0.01f, 0.08f), BirdColor, body, false);
            Bird bird = new Bird
            {
                body = body,
                leftWing = BirdWing(body, -1f),
                rightWing = BirdWing(body, 1f),
                centre = middle + new Vector3(Rand(-4f, 4f), 0f, Rand(-4f, 4f)),
                radius = Rand(BirdMinCircle, BirdMaxCircle),
                angle = Rand(0f, Mathf.PI * 2f),
                height = Rand(BirdMinHeight, BirdMaxHeight),
                flapPhase = Rand(0f, 10f),
            };
            birds.Add(bird);
        }
    }

    // One wing, on a hinge at the bird's side so it can flap
    Transform BirdWing(Transform body, float side)
    {
        Transform hinge = new GameObject("Wing Hinge").transform;
        hinge.SetParent(body, false);
        hinge.localPosition = new Vector3(side * 0.04f, 0.01f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Bird Wing", new Vector3(side * 0.13f, 0f, 0f), new Vector3(0.26f, 0.01f, 0.11f), BirdColor, hinge, false);
        return hinge;
    }

    // A few thin rings that spread out on the pond and fade away, one after another
    void MakeRipples()
    {
        for (int i = 0; i < RippleCount; i++)
        {
            Transform ring = new GameObject("Ripple").transform;
            Material shared = null;
            const int Segments = 16;
            for (int s = 0; s < Segments; s++)
            {
                float angle = s * 360f / Segments;
                Vector3 spot = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                GameObject piece = Shapes.Part(PrimitiveType.Cube, "Ripple Piece", spot, new Vector3(0.4f, 0.004f, 0.06f), Color.white, new Vector3(0f, angle + 90f, 0f), ring, false, 0.9f);
                Renderer r = piece.GetComponent<Renderer>();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                if (shared == null)
                {
                    Shapes.SeeThrough(piece, RippleStartAlpha);
                    shared = r.material;
                }
                else r.sharedMaterial = shared; // all pieces of a ring fade together
            }
            ring.gameObject.SetActive(false);
            ripples.Add(new Ripple { ring = ring, material = shared, startTime = Time.time + i * RippleSeconds / RippleCount });
        }
    }

    // Tiny glowing specks of dust floating slowly in one area
    void MakeDust(Bounds area)
    {
        Transform dust = new GameObject("Dust in the Light").transform;
        for (int i = 0; i < DustPerArea; i++)
        {
            Vector3 spot = new Vector3(Rand(area.min.x, area.max.x), Rand(area.min.y, area.max.y), Rand(area.min.z, area.max.z));
            GameObject speck = Shapes.Part(PrimitiveType.Sphere, "Dust Speck", spot, Vector3.one * DustSize, new Color(1f, 0.97f, 0.88f), dust, false, 0f);
            Shapes.Glow(speck, DustGlow);
            speck.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            specks.Add(new Speck { transform = speck.transform, start = spot, area = area, phase = Rand(0f, 100f) });
        }
    }

    // Update runs every frame: move everything a little
    void Update()
    {
        float time = Time.time;

        // The breeze: slow waves with a little extra wobble, so it never looks mechanical
        foreach (Swayer s in swayers)
        {
            if (s.transform == null) continue; // a puzzle may have removed it
            float wave = Mathf.Sin(time * BreezeSpeed + s.phase) * 0.7f + Mathf.Sin(time * BreezeSpeed * 2.3f + s.phase * 1.7f) * 0.3f;
            if (s.tips) s.transform.localRotation = s.startRotation * Quaternion.Euler(wave * s.amount, 0f, wave * s.amount * 0.5f);
            else s.transform.localPosition = s.startPosition + new Vector3(wave, wave * 0.3f, wave * 0.6f) * s.amount;
        }

        if (clouds != null) clouds.Rotate(0f, CloudDriftDegreesPerSecond * Time.deltaTime, 0f, Space.World);

        foreach (Bird b in birds) FlyBird(b, time);
        foreach (Ripple r in ripples) SpreadRipple(r, time);
        foreach (Speck s in specks) FloatSpeck(s, time);
    }

    // A bird flies round its circle, flapping for a while and then gliding
    void FlyBird(Bird b, float time)
    {
        b.angle += BirdSpeed / b.radius * Time.deltaTime;
        Vector3 position = b.centre + new Vector3(Mathf.Cos(b.angle) * b.radius, b.height + Mathf.Sin(time * 0.5f + b.flapPhase) * 0.6f, Mathf.Sin(b.angle) * b.radius);
        Vector3 ahead = new Vector3(-Mathf.Sin(b.angle), 0f, Mathf.Cos(b.angle)); // the direction it is flying
        b.body.position = position;
        b.body.rotation = Quaternion.LookRotation(ahead) * Quaternion.Euler(0f, 0f, 12f); // leaning into the turn

        bool flapping = Mathf.Sin(time * 0.6f + b.flapPhase) > -0.3f; // flap most of the time, glide now and then
        float flap = flapping ? Mathf.Sin(time * FlapsPerSecond * Mathf.PI * 2f + b.flapPhase) * 35f : 8f;
        b.leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
        b.rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
    }

    // A ripple grows and fades; when it is gone it starts again somewhere else on the pond
    void SpreadRipple(Ripple r, float time)
    {
        float age = time - r.startTime;
        if (age < 0f) return;
        if (age > RippleSeconds)
        {
            r.startTime = time + Rand(0.3f, 1.5f); // a little pause before the next one
            r.ring.gameObject.SetActive(false);
            Vector3 c = pond.center;
            r.ring.position = new Vector3(c.x + Rand(-0.5f, 0.5f) * pond.extents.x, pond.max.y + 0.004f, c.z + Rand(-0.5f, 0.5f) * pond.extents.z);
            return;
        }
        if (!r.ring.gameObject.activeSelf)
        {
            if (r.ring.position == Vector3.zero) r.ring.position = new Vector3(pond.center.x, pond.max.y + 0.004f, pond.center.z);
            r.ring.gameObject.SetActive(true);
        }
        float progress = age / RippleSeconds;
        float radius = Mathf.Lerp(0.05f, RippleMaxRadius, progress);
        r.ring.localScale = new Vector3(radius, 1f, radius);
        Color c2 = r.material.color;
        c2.a = RippleStartAlpha * (1f - progress);
        r.material.color = c2;
    }

    // A speck of dust drifts slowly up and down and around, staying inside its area
    void FloatSpeck(Speck s, float time)
    {
        float t = time * DustDriftSpeed + s.phase;
        Vector3 drift = new Vector3(Mathf.Sin(t * 1.3f), Mathf.Sin(t * 0.9f + 1f), Mathf.Cos(t * 1.1f)) * 0.35f;
        Vector3 spot = s.start + drift;
        spot.y = Mathf.Clamp(spot.y, s.area.min.y, s.area.max.y);
        s.transform.position = spot;
    }
}
