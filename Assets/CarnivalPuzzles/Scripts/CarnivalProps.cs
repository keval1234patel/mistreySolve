using UnityEngine;

// CarnivalProps builds the small things found at the carnival: glowing light bulbs and strings of them,
// bunting flags, signs with writing, teddy bears, goats, candy floss, popcorn, ring-toss bottles and rings,
// footprints in the dust, buckets, toolboxes, crates, a handbag, a key with a tag, and a few more.
// CarnivalBuilder uses them to decorate the fair, and the puzzles use them for their clues.
// Positions are local to the parent (or world positions when the parent is null), in metres.
// (For writing on things it uses the helpers in SchoolProps: OnSurface, FlatOn, Write, Note...)
public static class CarnivalProps
{
    // ---------- Colours ----------
    // The bright colours of the fair: red, yellow, blue, green, pink, orange
    public static readonly Color[] FairColors =
    {
        new Color(0.95f, 0.18f, 0.22f), new Color(1f, 0.8f, 0.15f), new Color(0.2f, 0.5f, 0.95f),
        new Color(0.25f, 0.8f, 0.4f), new Color(1f, 0.45f, 0.75f), new Color(1f, 0.55f, 0.15f),
    };
    public static readonly Color CandyPink = new Color(1f, 0.62f, 0.8f);         // candy floss
    public static readonly Color PopcornYellow = new Color(1f, 0.95f, 0.75f);    // popped corn
    public static readonly Color Caramel = new Color(0.78f, 0.48f, 0.15f);
    public static readonly Color Butter = new Color(1f, 0.85f, 0.35f);
    public static readonly Color DustPrint = new Color(0.33f, 0.26f, 0.19f);     // a footprint pressed into the dusty path
    public static readonly Color BulbWarm = new Color(1f, 0.85f, 0.55f);
    static readonly Color Wire = new Color(0.08f, 0.08f, 0.08f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);
    static readonly Color Steel = new Color(0.62f, 0.64f, 0.68f);

    // How brightly a bulb glows compared with its colour
    const float BulbGlow = 0.85f;

    // The name every twinkling bulb gets, so CarnivalMotion can find them and make them sparkle
    public const string BulbName = "Fair Bulb";

    // ================= Lights =================

    // One little glowing light bulb
    public static GameObject Bulb(Transform parent, Vector3 position, Color color, float size = 0.07f)
    {
        GameObject bulb = Shapes.Part(PrimitiveType.Sphere, BulbName, position, Vector3.one * size, Color.Lerp(color, Color.white, 0.35f), parent, false, 0.6f);
        Shapes.Glow(bulb, color * BulbGlow);
        bulb.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return bulb;
    }

    // A string of light bulbs hanging from a to b, dipping in the middle like a real cable.
    // colors = the bulbs take these colours in turn (one colour = all the same).
    public static void StringLights(Transform parent, Vector3 a, Vector3 b, int bulbs, float sag, Color[] colors, float bulbSize = 0.07f)
    {
        Vector3 previous = a;
        const int WirePieces = 10; // the cable is drawn as short straight pieces
        for (int i = 1; i <= WirePieces; i++)
        {
            Vector3 point = SaggingPoint(a, b, sag, i / (float)WirePieces);
            Piece(parent, "Light Wire", previous, point, 0.012f, Wire);
            previous = point;
        }
        for (int i = 0; i < bulbs; i++)
        {
            float t = (i + 0.5f) / bulbs;
            Bulb(parent, SaggingPoint(a, b, sag, t) + Vector3.down * 0.05f, colors[i % colors.Length], bulbSize);
        }
    }

    // A point on a hanging cable: a straight line from a to b, dipped down by "sag" at the middle
    static Vector3 SaggingPoint(Vector3 a, Vector3 b, float sag, float t)
    {
        return Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
    }

    // A thin straight piece (a wire, a rope, a rod) from a to b
    public static void Piece(Transform parent, string name, Vector3 a, Vector3 b, float thickness, Color color, float shine = 0.3f)
    {
        Vector3 along = b - a;
        if (along.sqrMagnitude < 0.000001f) return;
        Shapes.Part(PrimitiveType.Cube, name, (a + b) / 2f, new Vector3(thickness, thickness, along.magnitude), color,
            Quaternion.LookRotation(along).eulerAngles, parent, false, shine);
    }

    // A row of small triangle-ish flags (bunting) hanging from a to b
    public static void Bunting(Transform parent, Vector3 a, Vector3 b, int flags, float sag)
    {
        Piece(parent, "Bunting Cord", a, Vector3.Lerp(a, b, 0.5f) + Vector3.down * sag, 0.01f, Color.white);
        Piece(parent, "Bunting Cord", Vector3.Lerp(a, b, 0.5f) + Vector3.down * sag, b, 0.01f, Color.white);
        Vector3 along = (b - a).normalized;
        float yaw = Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg;
        for (int i = 0; i < flags; i++)
        {
            float t = (i + 0.5f) / flags;
            Vector3 spot = SaggingPoint(a, b, sag, t) + Vector3.down * 0.13f;
            // A flag is a square turned 45 degrees, with its top half hidden in the cord: it looks like a triangle
            Shapes.Part(PrimitiveType.Cube, "Bunting Flag", spot, new Vector3(0.006f, 0.2f, 0.2f), FairColors[i % FairColors.Length],
                new Vector3(45f, yaw, 0f), parent, false, 0.2f);
        }
    }

    // A lamp post with a round glowing lamp on top (and a real light when "lit" is true)
    public static void LampPost(Transform parent, Vector3 position, bool lit)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Lamp Post", position + new Vector3(0f, 1.6f, 0f), new Vector3(0.09f, 1.6f, 0.09f), new Color(0.12f, 0.2f, 0.16f), parent, true, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Lamp Post Foot", position + new Vector3(0f, 0.1f, 0f), new Vector3(0.22f, 0.1f, 0.22f), new Color(0.12f, 0.2f, 0.16f), parent, false, 0.5f);
        GameObject globe = Shapes.Part(PrimitiveType.Sphere, "Lamp Globe", position + new Vector3(0f, 3.35f, 0f), Vector3.one * 0.38f, new Color(1f, 0.95f, 0.8f), parent, false, 0.6f);
        Shapes.Glow(globe, new Color(1f, 0.8f, 0.5f));
        if (!lit) return;
        Light light = new GameObject("Lamp Light").AddComponent<Light>();
        light.transform.SetParent(parent, false);
        light.transform.localPosition = position + new Vector3(0f, 3.1f, 0f);
        light.type = LightType.Point;
        light.range = 9f;
        light.intensity = 1.1f;
        light.color = new Color(1f, 0.8f, 0.55f);
        light.shadows = LightShadows.None;
    }

    // A coloured point light (no shadows, so it is cheap), e.g. the warm glow inside a stall
    public static Light Glow(Transform parent, Vector3 position, Color color, float range, float intensity)
    {
        Light light = new GameObject("Stall Light").AddComponent<Light>();
        light.transform.SetParent(parent, false);
        light.transform.localPosition = position;
        light.type = LightType.Point;
        light.range = range;
        light.intensity = intensity;
        light.color = color;
        light.shadows = LightShadows.None;
        return light;
    }

    // ================= Signs =================

    // A painted sign board facing "outward", with writing on it. Returns the board's surface holder
    // (things put in it at local x, y are drawn on the board).
    public static Transform Sign(Transform parent, Vector3 position, Vector3 outward, Vector2 size, string text, Color board, Color ink, float letterHeight)
    {
        Transform surface = SchoolProps.OnSurface(parent, "Sign", position, outward);
        Shapes.Part(PrimitiveType.Cube, "Sign Board", new Vector3(0f, 0f, 0.015f), new Vector3(size.x, size.y, 0.03f), board, surface, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Sign Frame", new Vector3(0f, 0f, 0.02f), new Vector3(size.x + 0.05f, size.y + 0.05f, 0.025f), board * 0.6f, surface, false, 0.3f);
        if (text != "") SchoolProps.Write(surface, text, Vector2.zero, letterHeight, ink);
        return surface;
    }

    // A sign on a post, standing on the ground (or on a table), facing "outward"
    public static Transform SignOnPost(Transform parent, Vector3 foot, Vector3 outward, float height, Vector2 size, string text, Color board, Color ink, float letterHeight)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Sign Post", foot + new Vector3(0f, height / 2f, 0f), new Vector3(0.05f, height / 2f, 0.05f), new Color(0.4f, 0.28f, 0.16f), parent, true, 0.2f);
        return Sign(parent, foot + new Vector3(0f, height + size.y / 2f - 0.05f, 0f) - outward.normalized * 0.03f, outward, size, text, board, ink, letterHeight);
    }

    // ================= Prizes, food and fun things =================

    // A cuddly teddy bear sitting down. size 1 = a small teddy (about 30 cm), 3 = a giant one.
    public static Transform TeddyBear(Transform parent, Vector3 position, float size, Color fur, float yaw)
    {
        Transform bear = new GameObject("Teddy Bear").transform;
        bear.SetParent(parent, false);
        bear.localPosition = position;
        bear.localRotation = Quaternion.Euler(0f, yaw, 0f);
        bear.localScale = Vector3.one * size;
        Color light = Color.Lerp(fur, Color.white, 0.45f);
        Shapes.Part(PrimitiveType.Sphere, "Teddy Body", new Vector3(0f, 0.1f, 0f), new Vector3(0.16f, 0.18f, 0.14f), fur, bear, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Teddy Tummy", new Vector3(0f, 0.09f, 0.05f), new Vector3(0.1f, 0.12f, 0.06f), light, bear, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Teddy Head", new Vector3(0f, 0.25f, 0.01f), Vector3.one * 0.13f, fur, bear, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Teddy Snout", new Vector3(0f, 0.235f, 0.065f), new Vector3(0.06f, 0.045f, 0.04f), light, bear, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Teddy Nose", new Vector3(0f, 0.245f, 0.085f), new Vector3(0.022f, 0.015f, 0.012f), Black, bear, false, 0.7f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Teddy Ear", new Vector3(side * 0.05f, 0.31f, 0f), new Vector3(0.045f, 0.045f, 0.025f), fur, bear, false, 0.05f);
            Shapes.Part(PrimitiveType.Sphere, "Teddy Eye", new Vector3(side * 0.025f, 0.27f, 0.067f), Vector3.one * 0.016f, Black, bear, false, 0.9f);
            Shapes.Part(PrimitiveType.Capsule, "Teddy Arm", new Vector3(side * 0.085f, 0.12f, 0.03f), new Vector3(0.05f, 0.06f, 0.05f), fur, new Vector3(-30f, 0f, side * 20f), bear, false, 0.05f);
            Shapes.Part(PrimitiveType.Capsule, "Teddy Leg", new Vector3(side * 0.05f, 0.03f, 0.07f), new Vector3(0.06f, 0.06f, 0.06f), fur, new Vector3(80f, 0f, 0f), bear, false, 0.05f);
            Shapes.Part(PrimitiveType.Sphere, "Teddy Paw", new Vector3(side * 0.05f, 0.03f, 0.13f), new Vector3(0.05f, 0.05f, 0.02f), light, bear, false, 0.05f);
        }
        // A red bow at the neck
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Ribbon", new Vector3(side * 0.025f, 0.19f, 0.065f), new Vector3(0.04f, 0.025f, 0.015f), new Color(0.9f, 0.1f, 0.15f), bear, false, 0.5f);
        return bear;
    }

    // A friendly goat standing on four legs: a white or brown body, little horns, floppy ears and a beard.
    // Its head is in its own group ("Goat Head") so CarnivalMotion can make it nibble.
    public static Transform Goat(Transform parent, Vector3 position, float yaw, Color coat)
    {
        Transform goat = new GameObject("Goat").transform;
        goat.SetParent(parent, false);
        goat.localPosition = position;
        goat.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color patch = Color.Lerp(coat, new Color(0.35f, 0.25f, 0.15f), 0.5f);
        Shapes.Part(PrimitiveType.Capsule, "Goat Body", new Vector3(0f, 0.55f, 0f), new Vector3(0.32f, 0.38f, 0.3f), coat, new Vector3(90f, 0f, 0f), goat, true, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Goat Patch", new Vector3(0.1f, 0.6f, -0.12f), new Vector3(0.14f, 0.16f, 0.2f), patch, goat, false, 0.05f);
        for (int side = -1; side <= 1; side += 2)
            for (int end = -1; end <= 1; end += 2)
            {
                Shapes.Part(PrimitiveType.Cylinder, "Goat Leg", new Vector3(side * 0.09f, 0.2f, end * 0.22f), new Vector3(0.06f, 0.2f, 0.06f), coat, goat, false, 0.05f);
                Shapes.Part(PrimitiveType.Cylinder, "Goat Hoof", new Vector3(side * 0.09f, 0.025f, end * 0.22f), new Vector3(0.065f, 0.025f, 0.065f), Black, goat, false, 0.3f);
            }
        Shapes.Part(PrimitiveType.Capsule, "Goat Tail", new Vector3(0f, 0.68f, -0.36f), new Vector3(0.04f, 0.06f, 0.04f), coat, new Vector3(-40f, 0f, 0f), goat, false, 0.05f);

        // The head, on a neck pivot so it can bob down to nibble
        Transform head = new GameObject("Goat Head").transform;
        head.SetParent(goat, false);
        head.localPosition = new Vector3(0f, 0.7f, 0.32f);
        Shapes.Part(PrimitiveType.Capsule, "Goat Neck", new Vector3(0f, 0.06f, 0.03f), new Vector3(0.13f, 0.13f, 0.13f), coat, new Vector3(30f, 0f, 0f), head, false, 0.05f);
        Shapes.Part(PrimitiveType.Capsule, "Goat Face", new Vector3(0f, 0.13f, 0.12f), new Vector3(0.12f, 0.13f, 0.12f), coat, new Vector3(70f, 0f, 0f), head, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Goat Nose", new Vector3(0f, 0.09f, 0.23f), new Vector3(0.07f, 0.05f, 0.04f), new Color(0.85f, 0.65f, 0.6f), head, false, 0.4f);
        Shapes.Part(PrimitiveType.Capsule, "Goat Beard", new Vector3(0f, 0.01f, 0.17f), new Vector3(0.03f, 0.05f, 0.03f), Color.Lerp(coat, Color.white, 0.5f), head, false, 0.05f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Goat Eye", new Vector3(side * 0.055f, 0.17f, 0.15f), Vector3.one * 0.025f, new Color(0.25f, 0.18f, 0.05f), head, false, 0.9f);
            Shapes.Part(PrimitiveType.Capsule, "Goat Ear", new Vector3(side * 0.09f, 0.18f, 0.07f), new Vector3(0.04f, 0.06f, 0.025f), coat, new Vector3(0f, 0f, side * 70f), head, false, 0.05f);
            Shapes.Part(PrimitiveType.Capsule, "Goat Horn", new Vector3(side * 0.035f, 0.25f, 0.06f), new Vector3(0.025f, 0.05f, 0.025f), new Color(0.75f, 0.7f, 0.6f), new Vector3(-35f, 0f, side * -10f), head, false, 0.4f);
        }
        return goat;
    }

    // Candy floss on a paper stick: a big fluffy pink cloud. size 1 = a normal one (about 30 cm tall).
    public static Transform CandyFloss(Transform parent, Vector3 position, float size, Vector3 rotation)
    {
        Transform floss = new GameObject("Candy Floss").transform;
        floss.SetParent(parent, false);
        floss.localPosition = position;
        floss.localRotation = Quaternion.Euler(rotation);
        floss.localScale = Vector3.one * size;
        Shapes.Part(PrimitiveType.Cylinder, "Candy Floss Stick", new Vector3(0f, 0.08f, 0f), new Vector3(0.012f, 0.08f, 0.012f), new Color(0.95f, 0.95f, 0.9f), floss, false, 0.2f);
        System.Random random = new System.Random(5);
        for (int i = 0; i < 9; i++) // lots of soft round puffs make one fluffy cloud
        {
            Vector3 spot = new Vector3(((float)random.NextDouble() - 0.5f) * 0.12f, 0.24f + ((float)random.NextDouble() - 0.5f) * 0.14f, ((float)random.NextDouble() - 0.5f) * 0.12f);
            Shapes.Part(PrimitiveType.Sphere, "Candy Floss Puff", spot, Vector3.one * (0.1f + (float)random.NextDouble() * 0.05f), CandyPink, floss, false, 0.05f);
        }
        return floss;
    }

    // A heap of popcorn: lots of little puffy pieces, piled up round a spot (bigger "height" = a taller heap)
    public static void PopcornPile(Transform parent, Vector3 centre, float radius, float height, int pieces, int seed)
    {
        System.Random random = new System.Random(seed);
        for (int i = 0; i < pieces; i++)
        {
            float angle = (float)random.NextDouble() * Mathf.PI * 2f;
            float distance = Mathf.Sqrt((float)random.NextDouble()) * radius;
            float y = height * (1f - distance / radius) * (float)random.NextDouble() + 0.012f;
            Vector3 spot = centre + new Vector3(Mathf.Cos(angle) * distance, y, Mathf.Sin(angle) * distance);
            Color piece = Color.Lerp(PopcornYellow, Color.white, (float)random.NextDouble() * 0.6f);
            Shapes.Part(PrimitiveType.Sphere, "Popcorn", spot, Vector3.one * (0.022f + (float)random.NextDouble() * 0.012f), piece, parent, false, 0.15f);
        }
    }

    // A red-and-white striped paper box of popcorn
    public static Transform PopcornBox(Transform parent, Vector3 position, float yaw)
    {
        Transform box = new GameObject("Popcorn Box").transform;
        box.SetParent(parent, false);
        box.localPosition = position;
        box.localRotation = Quaternion.Euler(0f, yaw, 0f);
        for (int i = 0; i < 4; i++)
        {
            float x = -0.036f + i * 0.024f;
            Shapes.Part(PrimitiveType.Cube, "Popcorn Box Paper", new Vector3(x, 0.07f, 0f), new Vector3(0.024f, 0.14f, 0.08f), i % 2 == 0 ? new Color(0.9f, 0.1f, 0.12f) : Color.white, box, false, 0.3f);
        }
        PopcornPile(box, new Vector3(0f, 0.13f, 0f), 0.045f, 0.04f, 9, 3);
        return box;
    }

    // One ring-toss bottle: a glass bottle with a long neck. wideNeck = the usual hard bottle (a ring only just fits
    // over its wide neck); a thin neck leaves lots of room, so rings drop on easily.
    public static void TossBottle(Transform parent, Vector3 position, Color glass, bool wideNeck)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Toss Bottle", position + new Vector3(0f, 0.1f, 0f), new Vector3(0.08f, 0.1f, 0.08f), glass, parent, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Toss Bottle Shoulder", position + new Vector3(0f, 0.2f, 0f), new Vector3(0.08f, 0.06f, 0.08f), glass, parent, false, 0.9f);
        float neck = wideNeck ? 0.07f : 0.028f;
        Shapes.Part(PrimitiveType.Cylinder, "Toss Bottle Neck", position + new Vector3(0f, 0.27f, 0f), new Vector3(neck, 0.06f, neck), glass, parent, false, 0.9f);
    }

    // A plastic hoop for ring toss, lying flat (or standing tilted)
    public static void TossRing(Transform parent, Vector3 position, float radius, Color color, Vector3 rotation)
    {
        Transform ring = new GameObject("Toss Ring").transform;
        ring.SetParent(parent, false);
        ring.localPosition = position;
        ring.localRotation = Quaternion.Euler(rotation);
        const int Pieces = 12;
        for (int i = 0; i < Pieces; i++)
        {
            float angle = i * 360f / Pieces;
            Vector3 spot = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, radius);
            Shapes.Part(PrimitiveType.Cube, "Toss Ring Piece", spot, new Vector3(2f * Mathf.PI * radius / Pieces * 1.1f, 0.012f, 0.014f), color, new Vector3(0f, angle, 0f), ring, false, 0.6f);
        }
    }

    // ================= Marks and everyday things (often clues) =================

    // A trail of footprints pressed into the dust, from one spot to another, left and right in turn.
    // length/width = the size of one print (a child's is about 0.2 x 0.08; a clown shoe 0.5 x 0.2).
    public static void FootPrints(Transform parent, Vector3 from, Vector3 to, int count, float length, float width, Color color)
    {
        Vector3 along = to - from;
        along.y = 0f;
        float yaw = Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg;
        Vector3 sideways = Vector3.Cross(Vector3.up, along.normalized);
        for (int i = 0; i < count; i++)
        {
            float t = count == 1 ? 0.5f : i / (float)(count - 1);
            float side = i % 2 == 0 ? -1f : 1f;
            Vector3 spot = Vector3.Lerp(from, to, t) + sideways * side * width * 0.75f;
            spot.y = from.y + 0.004f;
            Shapes.Part(PrimitiveType.Sphere, "Footprint Mark", spot, new Vector3(width, 0.004f, length * 0.62f), color, new Vector3(0f, yaw, 0f), parent, false, 0.05f);
            Shapes.Part(PrimitiveType.Sphere, "Footprint Mark", spot - along.normalized * length * 0.36f, new Vector3(width * 0.8f, 0.004f, length * 0.35f), color, new Vector3(0f, yaw, 0f), parent, false, 0.05f);
        }
    }

    // A metal bucket (with water in it when "water" is true) and a wire handle
    public static Transform Bucket(Transform parent, Vector3 position, bool water)
    {
        Transform bucket = new GameObject("Bucket").transform;
        bucket.SetParent(parent, false);
        bucket.localPosition = position;
        Shapes.Part(PrimitiveType.Cylinder, "Metal Bucket", new Vector3(0f, 0.14f, 0f), new Vector3(0.28f, 0.14f, 0.28f), Steel, bucket, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Bucket Rim", new Vector3(0f, 0.28f, 0f), new Vector3(0.3f, 0.01f, 0.3f), Steel * 0.9f, bucket, false, 0.7f);
        if (water)
        {
            GameObject surface = Shapes.Part(PrimitiveType.Cylinder, "Water", new Vector3(0f, 0.25f, 0f), new Vector3(0.26f, 0.005f, 0.26f), new Color(0.35f, 0.55f, 0.75f), bucket, false, 0.95f);
            Shapes.SeeThrough(surface, 0.7f);
        }
        Shapes.Part(PrimitiveType.Cube, "Bucket Handle", new Vector3(0f, 0.36f, 0f), new Vector3(0.28f, 0.008f, 0.008f), Steel, bucket, false, 0.7f);
        return bucket;
    }

    // A red metal toolbox with a handle, and a name painted on the side
    public static Transform Toolbox(Transform parent, Vector3 position, float yaw, string name, bool open)
    {
        Transform box = new GameObject("Toolbox").transform;
        box.SetParent(parent, false);
        box.localPosition = position;
        box.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color red = new Color(0.75f, 0.1f, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Toolbox Metal", new Vector3(0f, 0.09f, 0f), new Vector3(0.45f, 0.18f, 0.22f), red, box, false, 0.6f);
        if (open)
        {
            Shapes.Part(PrimitiveType.Cube, "Toolbox Lid Metal", new Vector3(0f, 0.2f, -0.14f), new Vector3(0.45f, 0.02f, 0.2f), red, new Vector3(-70f, 0f, 0f), box, false, 0.6f);
            Shapes.Part(PrimitiveType.Cube, "Spanner", new Vector3(-0.08f, 0.185f, 0.02f), new Vector3(0.2f, 0.012f, 0.03f), Steel, new Vector3(0f, 20f, 0f), box, false, 0.8f);
            Shapes.Part(PrimitiveType.Cylinder, "Screwdriver Handle", new Vector3(0.1f, 0.19f, 0f), new Vector3(0.03f, 0.05f, 0.03f), new Color(1f, 0.8f, 0.1f), new Vector3(0f, 0f, 90f), box, false, 0.5f);
        }
        else Shapes.Part(PrimitiveType.Cube, "Toolbox Handle", new Vector3(0f, 0.22f, 0f), new Vector3(0.2f, 0.03f, 0.03f), Black, box, false, 0.4f);
        Transform label = SchoolProps.OnSurface(box, "Toolbox Name", new Vector3(0f, 0.09f, 0.111f), Vector3.forward);
        SchoolProps.Write(label, name, Vector2.zero, 0.04f, Color.white);
        return box;
    }

    // A wooden crate with words stencilled on its front
    public static Transform Crate(Transform parent, Vector3 position, float yaw, Vector3 size, string label)
    {
        Transform crate = new GameObject("Crate").transform;
        crate.SetParent(parent, false);
        crate.localPosition = position;
        crate.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color wood = new Color(0.66f, 0.5f, 0.32f);
        Shapes.Part(PrimitiveType.Cube, "Crate Wood", new Vector3(0f, size.y / 2f, 0f), size, wood, crate, true, 0.1f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Crate Slat", new Vector3(0f, size.y * (0.25f + i * 0.5f), size.z / 2f + 0.006f), new Vector3(size.x, 0.03f, 0.012f), wood * 0.8f, crate, false, 0.1f);
        if (label != "")
        {
            Transform front = SchoolProps.OnSurface(crate, "Crate Label", new Vector3(0f, size.y / 2f, size.z / 2f + 0.013f), Vector3.forward);
            SchoolProps.Write(front, label, Vector2.zero, Mathf.Min(0.07f, size.x / 9f), new Color(0.15f, 0.1f, 0.08f));
        }
        return crate;
    }

    // A lady's handbag with a gold clasp, lying on something
    public static Transform Handbag(Transform parent, Vector3 position, float yaw, Color leather)
    {
        Transform bag = new GameObject("Handbag").transform;
        bag.SetParent(parent, false);
        bag.localPosition = position;
        bag.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Handbag Leather", new Vector3(0f, 0.09f, 0f), new Vector3(0.28f, 0.18f, 0.1f), leather, bag, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Handbag Handle", new Vector3(0f, 0.22f, 0f), new Vector3(0.14f, 0.015f, 0.015f), leather * 0.8f, bag, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Handbag Handle", new Vector3(side * 0.07f, 0.2f, 0f), new Vector3(0.015f, 0.05f, 0.015f), leather * 0.8f, bag, false);
        Shapes.Part(PrimitiveType.Cube, "Handbag Clasp", new Vector3(0f, 0.17f, 0.052f), new Vector3(0.05f, 0.025f, 0.01f), new Color(0.9f, 0.72f, 0.3f), bag, false, 0.9f);
        return bag;
    }

    // A key with a paper tag on a string (the tag's writing faces up)
    public static Transform KeyWithTag(Transform parent, Vector3 position, float yaw, string tagText)
    {
        Transform key = new GameObject("Key With Tag").transform;
        key.SetParent(parent, false);
        key.localPosition = position;
        key.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color brass = new Color(0.85f, 0.68f, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Key Bow", new Vector3(-0.05f, 0.004f, 0f), new Vector3(0.035f, 0.004f, 0.035f), brass, key, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Key Blade", new Vector3(0f, 0.004f, 0f), new Vector3(0.07f, 0.005f, 0.012f), brass, key, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Key Teeth", new Vector3(0.022f, 0.004f, -0.01f), new Vector3(0.025f, 0.005f, 0.01f), brass, key, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Tag String", new Vector3(-0.1f, 0.002f, 0f), new Vector3(0.07f, 0.002f, 0.003f), Color.white, key, false);
        Shapes.Part(PrimitiveType.Cube, "Key Tag Card", new Vector3(-0.18f, 0.003f, 0f), new Vector3(0.1f, 0.003f, 0.055f), new Color(1f, 0.95f, 0.75f), key, false);
        Transform words = SchoolProps.FlatOn(key, "Key Tag Words", new Vector3(-0.18f, 0.0055f, 0f), 0f);
        SchoolProps.Write(words, tagText, Vector2.zero, 0.014f, new Color(0.6f, 0.1f, 0.1f));
        return key;
    }

    // Small sewing scissors with coloured handles, lying flat
    public static void Scissors(Transform parent, Vector3 position, float yaw, Color handles)
    {
        Transform scissors = new GameObject("Scissors").transform;
        scissors.SetParent(parent, false);
        scissors.localPosition = position;
        scissors.localRotation = Quaternion.Euler(0f, yaw, 0f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Scissor Steel", new Vector3(side * 0.008f, 0.004f, 0.04f), new Vector3(0.008f, 0.004f, 0.07f), Steel, new Vector3(0f, side * -6f, 0f), scissors, false, 0.9f);
            Shapes.Part(PrimitiveType.Cylinder, "Scissor Handle Ring", new Vector3(side * 0.02f, 0.005f, -0.025f), new Vector3(0.03f, 0.005f, 0.03f), handles, scissors, false, 0.5f);
        }
    }

    // A glasses case: a little hard case, open, with nothing inside
    public static void GlassesCase(Transform parent, Vector3 position, float yaw, Color color)
    {
        Transform glassesCase = new GameObject("Glasses Case").transform;
        glassesCase.SetParent(parent, false);
        glassesCase.localPosition = position;
        glassesCase.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Capsule, "Case Bottom", new Vector3(0f, 0.015f, 0f), new Vector3(0.05f, 0.08f, 0.03f), color, new Vector3(0f, 0f, 90f), glassesCase, false, 0.6f);
        Shapes.Part(PrimitiveType.Capsule, "Case Lid", new Vector3(0f, 0.04f, -0.03f), new Vector3(0.05f, 0.08f, 0.015f), color, new Vector3(-50f, 0f, 90f), glassesCase, false, 0.6f);
    }

    // A wooden park bench
    public static void Bench(Transform parent, Vector3 position, float yaw)
    {
        Transform bench = new GameObject("Park Bench").transform;
        bench.SetParent(parent, false);
        bench.localPosition = position;
        bench.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color wood = new Color(0.55f, 0.36f, 0.2f);
        Color iron = new Color(0.15f, 0.15f, 0.16f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Bench Slat", new Vector3(0f, 0.45f, -0.12f + i * 0.12f), new Vector3(1.5f, 0.04f, 0.1f), wood, bench, i == 1, 0.25f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Bench Back", new Vector3(0f, 0.6f + i * 0.15f, -0.22f), new Vector3(1.5f, 0.1f, 0.03f), wood, new Vector3(-10f, 0f, 0f), bench, false, 0.25f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Bench Leg", new Vector3(side * 0.65f, 0.22f, -0.04f), new Vector3(0.05f, 0.44f, 0.4f), iron, bench, false, 0.5f);
    }

    // A round litter bin with a lid
    public static void Bin(Transform parent, Vector3 position, Color color)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Litter Bin", position + new Vector3(0f, 0.4f, 0f), new Vector3(0.45f, 0.4f, 0.45f), color, parent, true, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Bin Lid", position + new Vector3(0f, 0.82f, 0f), new Vector3(0.48f, 0.03f, 0.48f), color * 0.8f, parent, false, 0.4f);
    }

    // A balloon tied to a string, floating (from the party props, so balloons look the same everywhere)
    public static Transform Balloon(Transform parent, Vector3 position, Color color, float stringLength)
    {
        return PartyProps.Balloon(parent, position, color, stringLength);
    }
}
