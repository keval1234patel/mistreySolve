using UnityEngine;
using UnityEngine.Rendering;

// ZooBuilder creates Sunny Hills Zoo on a bright, sunny morning. Every "Zoo Day Mysteries" puzzle happens here.
// Positions are in metres; X = east, Z = north. The player comes in through the big green entrance gate in the south
// and looks up the main path, past the fountain, to the giraffes at the far end.
//   South: the entrance gate; Mr. Gupta's gift shop (west) with the stone lion statue beside the path;
//          the snack kiosk (east), the zoo map board and a picnic table
//   Middle row (along the first cross path): Monkey Island (west) and the penguin pool (east)
//   Second row: the parrot perch and Keeper Tara's hut (west), the fountain in the middle,
//               the duck pond and the animal photo board (east)
//   North (along the second cross path): the elephants (west), the giraffes (middle) and the lions (east)
// Monkeys bob, penguins wobble, trunks swing, necks sway and ducks paddle round the pond (ZooMotion).
// This file builds the sky, the ground, the paths, the fence and the gate; ZooPlaces.cs builds everything else.
public static partial class ZooBuilder
{
    // ---------- Sizes ----------
    public const float MinX = -17f, MaxX = 17f, MinZ = -15f, MaxZ = 18f;   // the zoo fence
    const float GateHalfWidth = 2.5f;                                     // the gap in the south fence
    const float MainPathHalfWidth = 1.6f;                                 // the main path runs north from the gate
    public const float CrossPathA = 1f, CrossPathB = 10f;                 // the two cross paths (their middle lines)
    const float CrossPathHalfWidth = 1.4f;
    public const float NorthFenceZ = 12.2f;                               // the front of the big animal yards

    // ---------- Colours ----------
    static readonly Color Grass = new Color(0.42f, 0.66f, 0.3f);
    static readonly Color PathSand = new Color(0.88f, 0.8f, 0.64f);
    static readonly Color PlazaStone = new Color(0.82f, 0.78f, 0.72f);
    public static readonly Color ZooGreen = new Color(0.16f, 0.48f, 0.3f);
    public static readonly Color SunYellow = new Color(1f, 0.82f, 0.2f);
    static readonly Color RailGreen = new Color(0.15f, 0.35f, 0.22f);
    static readonly Color HedgeGreen = new Color(0.24f, 0.5f, 0.22f);

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 PlayerStartSpot = new Vector3(0f, 0f, -12.5f);   // just inside the gate

    // ---------- The moving things (set up every time the zoo is built) ----------
    public static ZooMotion Motion { get; private set; }

    // Random numbers with a fixed start, so the zoo looks the same every time
    static System.Random random;
    static float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Build the whole zoo and the puzzle's four people, then let the puzzle add its clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        random = new System.Random(1234);
        ZooPuzzle zooPuzzle = (ZooPuzzle)puzzle;
        Motion = new GameObject("Zoo Motion").AddComponent<ZooMotion>();

        BuildSkyAndSun();
        BuildGround();
        BuildFenceAndGate();
        BuildScenery();

        BuildGiftShop();
        BuildLionStatue();
        BuildSnackKiosk();
        BuildMapBoard();
        BuildPicnicTable();
        BuildMonkeyIsland();
        BuildPenguinPool();
        BuildParrotPerch();
        BuildKeeperHut();
        BuildFountain();
        BuildDuckPond();
        BuildPhotoBoard();
        BuildElephantYard();
        BuildGiraffeYard();
        BuildLionDen();
        BuildSignposts();

        PuzzleScene scene = zooPuzzle.PlaceCastAndPlayer(game, ZooPeople.Build);
        UseSkyOnCamera(game.Player);
        puzzle.Build(scene);
    }

    // ================= Sky and sun =================

    const float SunBrightness = 0.95f;
    const float AmbientBrightness = 0.9f;
    const float CloudGlow = 0.22f;

    // A bright, sunny morning: a warm sun, a deep blue sky with fluffy white clouds, and soft light off the grass
    static void BuildSkyAndSun()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.66f, 0.82f) * AmbientBrightness;
        RenderSettings.ambientEquatorColor = new Color(0.62f, 0.66f, 0.56f) * AmbientBrightness;
        RenderSettings.ambientGroundColor = new Color(0.4f, 0.48f, 0.3f) * AmbientBrightness;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.004f;
        RenderSettings.fogColor = new Color(0.75f, 0.86f, 0.95f);

        Light sun = new GameObject("Morning Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = SunBrightness;
        sun.color = new Color(1f, 0.95f, 0.85f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.7f;
        sun.transform.rotation = Quaternion.Euler(50f, 30f, 0f);
        QualitySettings.shadowDistance = 40f;
        RenderSettings.sun = sun;

        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material sky = new Material(skyShader);
            sky.SetFloat("_SunSize", 0.04f);
            sky.SetFloat("_AtmosphereThickness", 0.8f);
            sky.SetColor("_SkyTint", new Color(0.42f, 0.6f, 0.92f));
            sky.SetColor("_GroundColor", new Color(0.5f, 0.6f, 0.5f));
            sky.SetFloat("_Exposure", 1.05f);
            RenderSettings.skybox = sky;
        }

        // Fluffy white clouds (AmbientLife drifts the "Clouds" group slowly round the sky)
        Transform clouds = new GameObject("Clouds").transform;
        for (int i = 0; i < 12; i++)
        {
            float angle = Rand(0f, Mathf.PI * 2f);
            float distance = Rand(70f, 120f);
            Vector3 centre = new Vector3(Mathf.Cos(angle) * distance, Rand(38f, 55f), Mathf.Sin(angle) * distance);
            for (int p = 0; p < 5; p++)
            {
                Vector3 puff = centre + new Vector3(Rand(-6f, 6f), Rand(-1.2f, 1.5f), Rand(-3f, 3f));
                GameObject part = Shapes.Part(PrimitiveType.Sphere, "Cloud Puff", puff, new Vector3(Rand(7f, 11f), Rand(3.5f, 5f), Rand(5f, 8f)), Color.white, clouds, false, 0f);
                Shapes.Glow(part, new Color(CloudGlow, CloudGlow * 1.05f, CloudGlow * 1.15f));
                part.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }

    // Use the sky on the player's camera (or a summer blue if the sky could not be made)
    static void UseSkyOnCamera(PlayerController player)
    {
        Camera cam = player.GetComponentInChildren<Camera>();
        if (RenderSettings.skybox != null && RenderSettings.skybox.shader.name == "Skybox/Procedural")
            cam.clearFlags = CameraClearFlags.Skybox;
        else
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.75f, 0.95f);
        }
    }

    // ================= Ground and paths =================

    // Green grass everywhere; sandy paths (the main path and two cross paths), a stone plaza round the fountain,
    // and little paw prints painted along the main path to lead visitors in
    static void BuildGround()
    {
        Shapes.Part(PrimitiveType.Cube, "Ground", new Vector3(0f, -0.05f, 0f), new Vector3(160f, 0.1f, 160f), Grass, null, true, 0.05f);
        Transform paths = new GameObject("Paths").transform;
        float mainLength = NorthFenceZ - (MinZ - 3f);
        Shapes.Part(PrimitiveType.Cube, "Main Path", new Vector3(0f, 0.004f, (NorthFenceZ + MinZ - 3f) / 2f), new Vector3(MainPathHalfWidth * 2f, 0.008f, mainLength), PathSand, paths, false, 0.05f);
        foreach (float z in new[] { CrossPathA, CrossPathB })
            Shapes.Part(PrimitiveType.Cube, "Cross Path", new Vector3(0f, 0.005f, z), new Vector3(MaxX - MinX - 1f, 0.008f, CrossPathHalfWidth * 2f), PathSand, paths, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Fountain Plaza", new Vector3(0f, 0.006f, 5.5f), new Vector3(7.2f, 0.008f, 6.4f), PlazaStone, paths, false, 0.1f);
        for (int i = -3; i <= 3; i++) // a ring of darker stones round the fountain
        {
            for (int j = 0; j < 2; j++)
                Shapes.Part(PrimitiveType.Cube, "Plaza Line", new Vector3(i * 1.0f, 0.0105f, 2.6f + j * 5.8f), new Vector3(0.9f, 0.002f, 0.12f), PlazaStone * 0.85f, paths, false, 0.1f);
        }
        // Paved patches in front of the gift shop and the snack kiosk
        Shapes.Part(PrimitiveType.Cube, "Shop Paving", new Vector3(-3.1f, 0.006f, -11.5f), new Vector3(3.2f, 0.008f, 4.4f), PlazaStone, paths, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Kiosk Paving", new Vector3(3.1f, 0.006f, -11.5f), new Vector3(3.2f, 0.008f, 4.0f), PlazaStone, paths, false, 0.1f);

        // Orange paw prints walking up the main path from the gate
        Color paw = new Color(0.95f, 0.55f, 0.2f);
        for (int i = 0; i < 7; i++)
        {
            Vector3 p = new Vector3((i % 2 == 0 ? -0.35f : 0.35f), 0.012f, -14f + i * 1.0f);
            Shapes.Part(PrimitiveType.Cylinder, "Paw Pad", p, new Vector3(0.22f, 0.002f, 0.2f), paw, paths, false, 0.2f);
            for (int toe = -1; toe <= 2; toe++)
                Shapes.Part(PrimitiveType.Cylinder, "Paw Toe", p + new Vector3((toe - 0.5f) * 0.08f, 0f, 0.16f - Mathf.Abs(toe - 0.5f) * 0.03f), new Vector3(0.07f, 0.002f, 0.08f), paw, paths, false, 0.2f);
        }
    }

    // ================= Fence and gate =================

    // A green railing all round the zoo with a hedge behind it (and invisible walls, so nobody wanders off),
    // and the big entrance gate: two tall pillars, an arch with the zoo's name, and colourful flags
    static void BuildFenceAndGate()
    {
        Transform fence = new GameObject("Zoo Fence").transform;
        Railing(fence, new Vector3(MinX, 0f, MinZ), new Vector3(-GateHalfWidth, 0f, MinZ), true);
        Railing(fence, new Vector3(GateHalfWidth, 0f, MinZ), new Vector3(MaxX, 0f, MinZ), true);
        Railing(fence, new Vector3(MinX, 0f, MinZ), new Vector3(MinX, 0f, MaxZ), true);
        Railing(fence, new Vector3(MaxX, 0f, MinZ), new Vector3(MaxX, 0f, MaxZ), true);
        Railing(fence, new Vector3(MinX, 0f, MaxZ), new Vector3(MaxX, 0f, MaxZ), true);

        // Outside the gate the player can walk a little way, but no further
        Blocker(fence, new Vector3(0f, 1f, MinZ - 2.6f), new Vector3(6f, 2f, 0.2f));
        Blocker(fence, new Vector3(-3f, 1f, MinZ - 1.3f), new Vector3(0.2f, 2f, 2.6f));
        Blocker(fence, new Vector3(3f, 1f, MinZ - 1.3f), new Vector3(0.2f, 2f, 2.6f));

        // The gate: two tall green-and-yellow pillars with lamps on top
        Transform gate = new GameObject("Entrance Gate").transform;
        const float ArchHeight = 4.3f;
        foreach (float x in new[] { -GateHalfWidth - 0.35f, GateHalfWidth + 0.35f })
        {
            Shapes.Part(PrimitiveType.Cube, "Gate Pillar", new Vector3(x, ArchHeight / 2f, MinZ), new Vector3(0.7f, ArchHeight, 0.7f), ZooGreen, gate, true, 0.3f);
            for (int band = 0; band < 3; band++)
                Shapes.Part(PrimitiveType.Cube, "Pillar Band", new Vector3(x, 1.0f + band * 1.3f, MinZ), new Vector3(0.74f, 0.18f, 0.74f), SunYellow, gate, false, 0.3f);
            GameObject top = Shapes.Part(PrimitiveType.Sphere, "Pillar Ball", new Vector3(x, ArchHeight + 0.3f, MinZ), Vector3.one * 0.55f, SunYellow, gate, false, 0.5f);
            Shapes.Glow(top, SunYellow * 0.3f);
        }
        Shapes.Part(PrimitiveType.Cube, "Gate Beam", new Vector3(0f, ArchHeight - 0.15f, MinZ), new Vector3(GateHalfWidth * 2f + 1.4f, 0.3f, 0.4f), ZooGreen, gate, false, 0.3f);

        // The big sign over the gate, read as you walk in, and a "come back soon" side for leaving
        Transform front = CarnivalProps.Sign(gate, new Vector3(0f, ArchHeight + 0.6f, MinZ - 0.15f), Vector3.back, new Vector2(4.6f, 1.1f), "", SunYellow, ZooGreen, 0.5f);
        SchoolProps.Write(front, "SUNNY HILLS ZOO", new Vector2(0f, 0.12f), 0.42f, ZooGreen);
        SchoolProps.Write(front, "~ welcome, animal friends! ~", new Vector2(0f, -0.3f), 0.17f, new Color(0.6f, 0.3f, 0.1f));
        Transform back = CarnivalProps.Sign(gate, new Vector3(0f, ArchHeight + 0.6f, MinZ + 0.15f), Vector3.forward, new Vector2(4.6f, 1.1f), "", SunYellow, ZooGreen, 0.5f);
        SchoolProps.Write(back, "COME BACK SOON!", Vector2.zero, 0.38f, ZooGreen);

        // Little animal ears on top of the sign (round bear ears), and a row of colourful flags along the beam
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Sign Ear", new Vector3(side * 1.9f, ArchHeight + 1.2f, MinZ), new Vector3(0.6f, 0.6f, 0.2f), SunYellow, gate, false, 0.3f);
        CarnivalProps.Bunting(gate, new Vector3(-GateHalfWidth - 0.3f, ArchHeight - 0.4f, MinZ + 0.3f), new Vector3(GateHalfWidth + 0.3f, ArchHeight - 0.4f, MinZ + 0.3f), 12, 0.5f);
    }

    // One straight run of green railing from a to b, with a hedge behind (if "hedge") and an invisible wall along it
    static void Railing(Transform parent, Vector3 a, Vector3 b, bool hedge)
    {
        Vector3 along = b - a;
        float length = along.magnitude;
        Vector3 direction = along / length;
        float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        for (int r = 0; r < 2; r++)
            Shapes.Part(PrimitiveType.Cube, "Rail", (a + b) / 2f + Vector3.up * (0.4f + r * 0.5f), new Vector3(0.05f, 0.05f, length), RailGreen, new Vector3(0f, yaw, 0f), parent, false, 0.5f);
        for (float d = 0f; d <= length + 0.01f; d += 0.5f)
            Shapes.Part(PrimitiveType.Cube, d % 2f < 0.01f ? "Rail Post" : "Rail Bar", a + direction * d + Vector3.up * 0.55f, new Vector3(d % 2f < 0.01f ? 0.08f : 0.025f, 1.1f, d % 2f < 0.01f ? 0.08f : 0.025f), RailGreen, new Vector3(0f, yaw, 0f), parent, false, 0.5f);
        if (hedge)
        {
            // The hedge sits just outside the railing
            Vector3 outside = Vector3.Cross(Vector3.up, direction);
            Vector3 middle = (a + b) / 2f;
            if (Vector3.Dot(outside, middle) < 0f) outside = -outside; // away from the middle of the zoo
            Vector3 hedgeMiddle = middle + outside * 0.6f + Vector3.up * 0.75f, hedgeSize = new Vector3(0.9f, 1.5f, length + 0.9f);
            Shapes.Part(PrimitiveType.Cube, "Hedge", hedgeMiddle, hedgeSize, HedgeGreen * 0.75f, new Vector3(0f, yaw, 0f), parent, false, 0.05f); // the dark inside
            bool byTheGate = a.z == MinZ && b.z == MinZ; // you can see the outside of these two from the gateway
            PlacePlants.BuildHedgeLeaves(parent, hedgeMiddle, hedgeSize, yaw, Vector3.zero, byTheGate, HedgeGreen, 40);
        }
        Blocker(parent, (a + b) / 2f + Vector3.up * 1f, new Vector3(0.2f, 2f, length), yaw);
    }

    // An invisible wall
    static void Blocker(Transform parent, Vector3 centre, Vector3 size, float yaw = 0f)
    {
        GameObject wall = Shapes.Part(PrimitiveType.Cube, "Blocker", centre, size, Color.clear, new Vector3(0f, yaw, 0f), parent, true);
        wall.GetComponent<Renderer>().enabled = false;
    }

    // A ring of low fence round a round place (a pond, an island, a pool): posts with a rail between them,
    // or clear glass panels ("glass"), and invisible walls all the way round so nobody walks in
    static void RoundFence(Transform parent, Vector3 centre, float radius, float height, int sides, Color colour, bool glass)
    {
        for (int i = 0; i < sides; i++)
        {
            float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
            Vector3 p0 = centre + new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * radius;
            Vector3 p1 = centre + new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * radius;
            Vector3 mid = (p0 + p1) / 2f;
            float length = Vector3.Distance(p0, p1);
            float yaw = Mathf.Atan2(p1.x - p0.x, p1.z - p0.z) * Mathf.Rad2Deg;
            Shapes.Part(PrimitiveType.Cylinder, "Fence Post", p0 + Vector3.up * height / 2f, new Vector3(0.09f, height / 2f, 0.09f), colour, parent, false, 0.4f);
            if (glass)
            {
                GameObject pane = Shapes.Part(PrimitiveType.Cube, "Fence Glass", mid + Vector3.up * height / 2f, new Vector3(0.03f, height * 0.9f, length), new Color(0.75f, 0.9f, 1f), new Vector3(0f, yaw, 0f), parent, false, 0.95f);
                Shapes.SeeThrough(pane, 0.18f);
                Shapes.Part(PrimitiveType.Cube, "Fence Top", mid + Vector3.up * height, new Vector3(0.06f, 0.05f, length), colour, new Vector3(0f, yaw, 0f), parent, false, 0.4f);
            }
            else
            {
                Shapes.Part(PrimitiveType.Cube, "Fence Rail", mid + Vector3.up * height, new Vector3(0.07f, 0.07f, length), colour, new Vector3(0f, yaw, 0f), parent, false, 0.3f);
                Shapes.Part(PrimitiveType.Cube, "Fence Rail", mid + Vector3.up * height * 0.5f, new Vector3(0.05f, 0.05f, length), colour, new Vector3(0f, yaw, 0f), parent, false, 0.3f);
            }
            Blocker(parent, mid + Vector3.up * 0.6f, new Vector3(0.2f, 1.2f, length + 0.1f), yaw);
        }
    }

    // ================= Scenery =================

    // Trees all round the edge (inside and outside the fence), flower beds along the main path, lamp posts,
    // benches and litter bins, and hills far away
    static void BuildScenery()
    {
        Transform scenery = new GameObject("Scenery").transform;

        // Trees outside the fence, all the way round
        int seed = 10;
        for (float x = MinX - 3f; x <= MaxX + 3f; x += 4.5f)
        {
            ZooProps.Tree(scenery, new Vector3(x + Rand(-1f, 1f), 0f, MaxZ + 3.5f + Rand(0f, 2f)), Rand(5f, 7.5f), seed++, true);
            if (Mathf.Abs(x) > 5f) ZooProps.Tree(scenery, new Vector3(x + Rand(-1f, 1f), 0f, MinZ - 4f - Rand(0f, 2f)), Rand(5f, 7f), seed++, true);
        }
        for (float z = MinZ; z <= MaxZ; z += 4.5f)
        {
            ZooProps.Tree(scenery, new Vector3(MinX - 3.5f - Rand(0f, 2f), 0f, z + Rand(-1f, 1f)), Rand(5f, 7.5f), seed++, true);
            ZooProps.Tree(scenery, new Vector3(MaxX + 3.5f + Rand(0f, 2f), 0f, z + Rand(-1f, 1f)), Rand(5f, 7.5f), seed++, true);
        }

        // A few shady trees inside the zoo, in the corners
        ZooProps.Tree(scenery, new Vector3(-15.5f, 0f, -13.5f), 6f, 90);
        ZooProps.Tree(scenery, new Vector3(15.5f, 0f, -13.5f), 6f, 91);
        ZooProps.Tree(scenery, new Vector3(-15.6f, 0f, 2.9f), 5f, 92);
        ZooProps.Tree(scenery, new Vector3(15.6f, 0f, -0.2f), 5f, 93);
        ZooProps.Tree(scenery, new Vector3(4.6f, 0f, 7.9f), 4.5f, 94);
        ZooProps.Tree(scenery, new Vector3(-4.6f, 0f, -1.2f), 4.5f, 95);

        // Soft green hills far away
        for (int i = 0; i < 9; i++)
        {
            float angle = i * Mathf.PI * 2f / 9f + 0.3f;
            Vector3 spot = new Vector3(Mathf.Cos(angle) * 75f, -6f, Mathf.Sin(angle) * 75f);
            Shapes.Part(PrimitiveType.Sphere, "Far Hill", spot, new Vector3(Rand(40f, 60f), Rand(16f, 24f), Rand(30f, 40f)), new Color(0.38f, 0.58f, 0.32f), scenery, false, 0.02f);
        }

        // Flower beds along both sides of the main path, between the gate and the first cross path
        ZooProps.FlowerBed(scenery, new Vector3(-2.0f, 0f, -14.2f), new Vector3(-2.0f, 0f, -13.6f), 1);
        ZooProps.FlowerBed(scenery, new Vector3(2.0f, 0f, -14.2f), new Vector3(2.0f, 0f, -13.6f), 2);
        ZooProps.FlowerBed(scenery, new Vector3(-2.0f, 0f, -4.2f), new Vector3(-2.0f, 0f, -1.4f), 3);
        ZooProps.FlowerBed(scenery, new Vector3(2.0f, 0f, -4.2f), new Vector3(2.0f, 0f, -1.4f), 4);
        ZooProps.FlowerBed(scenery, new Vector3(-16.2f, 0f, 8.0f), new Vector3(-11.8f, 0f, 8.0f), 5);
        ZooProps.FlowerBed(scenery, new Vector3(12.0f, 0f, 8.0f), new Vector3(16.2f, 0f, 8.0f), 6);

        // Lamp posts along the paths (daytime: not lit), and litter bins
        float[] lampZ = { -9.5f, 3.0f };
        foreach (float z in lampZ)
        {
            CarnivalProps.LampPost(scenery, new Vector3(-2.1f, 0f, z), false);
            CarnivalProps.LampPost(scenery, new Vector3(2.1f, 0f, z), false);
        }
        CarnivalProps.LampPost(scenery, new Vector3(-6f, 0f, 8.3f), false);
        CarnivalProps.LampPost(scenery, new Vector3(6f, 0f, 11.75f), false);
        CarnivalProps.Bin(scenery, new Vector3(-2.2f, 0f, -0.9f), ZooGreen);
        CarnivalProps.Bin(scenery, new Vector3(13.2f, 0f, 2.75f), ZooGreen);
        CarnivalProps.Bin(scenery, new Vector3(-12.5f, 0f, 8.3f), ZooGreen);
    }
}
