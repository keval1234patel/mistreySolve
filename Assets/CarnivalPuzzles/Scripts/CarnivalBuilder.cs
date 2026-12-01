using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// CarnivalBuilder creates the town carnival at night. Every "Carnival Capers" puzzle happens here.
// Positions are in metres; X = east, Z = north. The player comes in through the big lit-up entrance
// arch in the south and looks up the main walkway to the giant Ferris wheel at the far end.
//   West of the walkway: the ticket booth, Auntie Rosa's candy floss and popcorn stall, Bubbles' balloon cart,
//                        the carousel and Bubbles' big-top show tent
//   East of the walkway: the lost-and-found tent, the ring toss, the "test your strength" bell,
//                        the prize stand, the mirror maze and the petting zoo with its goats
//   North:               the Ferris wheel
// Strings of coloured bulbs zig-zag over the walkway, bunting flutters over the cross path, the rides
// turn and twinkle (CarnivalMotion), and fireworks burst in the starry sky.
// This file builds the ground, the sky and the lights; CarnivalRides.cs and CarnivalStalls.cs build the rest.
public static partial class CarnivalBuilder
{
    // ---------- Sizes ----------
    const float WalkwayHalfWidth = 2f;             // the main walkway runs north from the arch, x = -2 to 2
    const float WalkwaySouthZ = -16f, WalkwayNorthZ = 16.5f;
    const float CrossPathZ = 2f, CrossPathHalfWidth = 1.5f, CrossPathHalfLength = 13f;
    const float FenceWestX = -15f, FenceEastX = 15f, FenceSouthZ = -16f, FenceNorthZ = 25f;
    const float EntranceHalfWidth = 2.4f;          // the gap in the south fence, under the arch
    const float ArchHeight = 5.2f;

    // ---------- Colours ----------
    static readonly Color NightSky = new Color(0.03f, 0.04f, 0.12f);
    static readonly Color GrassNight = new Color(0.22f, 0.34f, 0.17f);
    static readonly Color WalkwayDust = new Color(0.62f, 0.5f, 0.36f);
    static readonly Color FenceWhite = new Color(0.92f, 0.92f, 0.88f);
    static readonly Color Red = new Color(0.88f, 0.12f, 0.15f);
    static readonly Color Yellow = new Color(1f, 0.8f, 0.15f);
    static readonly Color Purple = new Color(0.45f, 0.2f, 0.65f);
    static readonly Color DarkTree = new Color(0.08f, 0.14f, 0.1f);

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 OutsideTheArch = new Vector3(0f, 0f, -18.5f);  // the default player start

    // ---------- The moving rides (set up every time the fair is built) ----------
    public static CarnivalMotion Motion { get; private set; }

    // Random numbers with a fixed start, so the fair looks the same every time
    static System.Random random;
    static float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Build the whole carnival and the puzzle's four people, then let the puzzle add its clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        random = new System.Random(2027); // the same fair every time
        CarnivalPuzzle carnivalPuzzle = (CarnivalPuzzle)puzzle;
        Motion = new GameObject("Carnival Motion").AddComponent<CarnivalMotion>();
        mazeSigns.Clear();
        goats.Clear();

        BuildNightSkyAndLight();
        BuildGround();
        BuildFenceAndArch();
        BuildWalkwayLights();
        BuildSurroundings();

        BuildFerrisWheel();
        BuildCarousel();
        BuildStriker();

        BuildTicketBooth();
        BuildLostAndFound();
        BuildRosasStall();
        BuildBalloonCart();
        BuildRingToss();
        BuildPrizeStand();
        BuildClownTent();
        BuildMirrorMaze();
        BuildPettingZoo();

        PuzzleScene scene = carnivalPuzzle.PlaceCastAndPlayer(game, CarnivalPeople.Build);
        UseNightSkyOnCamera(game.Player);
        puzzle.Build(scene);
    }

    // ================= Night sky and light =================

    // A clear, starry night: soft blue moonlight, a deep blue sky, a glowing moon and lots of stars.
    // Most of the light comes from the fair itself (bulbs, lamps and the stalls).
    static void BuildNightSkyAndLight()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.2f, 0.22f, 0.38f);
        RenderSettings.ambientEquatorColor = new Color(0.17f, 0.15f, 0.24f);
        RenderSettings.ambientGroundColor = new Color(0.08f, 0.07f, 0.08f);
        RenderSettings.skybox = null;

        // A thin night haze, the colour of the sky, so faraway things fade softly into the dark
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.006f;
        RenderSettings.fogColor = NightSky;

        // Moonlight: cool, gentle, with soft shadows
        Light moon = new GameObject("Moonlight").AddComponent<Light>();
        moon.type = LightType.Directional;
        moon.intensity = 0.4f;
        moon.color = new Color(0.62f, 0.72f, 1f);
        moon.shadows = LightShadows.Soft;
        moon.shadowStrength = 0.6f;
        moon.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
        QualitySettings.shadowDistance = 40f;
        QualitySettings.pixelLightCount = 6; // more lamps light things properly (not just roughly)
        RenderSettings.sun = moon;

        // The moon, the stars and a faint glow on the horizon from the town
        Transform sky = new GameObject("Night Sky").transform;
        GameObject moonDisc = Shapes.Part(PrimitiveType.Sphere, "Moon", new Vector3(-45f, 55f, 95f), Vector3.one * 7f, new Color(1f, 0.98f, 0.9f), sky, false, 0f);
        Shapes.Glow(moonDisc, new Color(0.95f, 0.92f, 0.8f));
        const int StarCount = 140;
        const float SkyRadius = 115f;
        for (int i = 0; i < StarCount; i++)
        {
            float around = Rand(0f, Mathf.PI * 2f);
            float up = Rand(0.18f, 1.45f); // from just above the horizon to nearly overhead
            Vector3 spot = new Vector3(Mathf.Cos(around) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Sin(around) * Mathf.Cos(up)) * SkyRadius;
            GameObject star = Shapes.Part(PrimitiveType.Sphere, "Star", spot, Vector3.one * Rand(0.25f, 0.6f), Color.white, sky, false, 0f);
            Shapes.Glow(star, Color.white * Rand(0.6f, 1f));
            star.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
    }

    // The player's camera shows the night sky colour behind everything
    static void UseNightSkyOnCamera(PlayerController player)
    {
        Camera cam = player.GetComponentInChildren<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = NightSky;
    }

    // ================= Ground =================

    // Grass everywhere, and dusty paths (well trodden by thousands of visitors): the main walkway and the cross path
    static void BuildGround()
    {
        Shapes.Part(PrimitiveType.Cube, "Ground", new Vector3(0f, -0.05f, 0f), new Vector3(160f, 0.1f, 160f), GrassNight);
        Transform paths = new GameObject("Paths").transform;
        Shapes.Part(PrimitiveType.Cube, "Walkway Dust", new Vector3(0f, 0.003f, (WalkwaySouthZ + WalkwayNorthZ) / 2f - 1.5f), new Vector3(WalkwayHalfWidth * 2f, 0.006f, WalkwayNorthZ - WalkwaySouthZ + 6f), WalkwayDust, paths, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Walkway Dust", new Vector3(0f, 0.004f, CrossPathZ), new Vector3(CrossPathHalfLength * 2f, 0.006f, CrossPathHalfWidth * 2f), WalkwayDust, paths, false, 0.05f);
        // A wider dusty area round the Ferris wheel, where people queue
        Shapes.Part(PrimitiveType.Cube, "Walkway Dust", new Vector3(0f, 0.004f, 16.5f), new Vector3(10f, 0.006f, 3.5f), WalkwayDust, paths, false, 0.05f);
    }

    // ================= Fence and entrance arch =================

    // A white picket fence all round the fair (with invisible walls so nobody wanders off),
    // and the big striped entrance arch covered in bulbs, with the fair's name on top
    static void BuildFenceAndArch()
    {
        Transform fence = new GameObject("Fence").transform;
        FenceLine(fence, new Vector3(FenceWestX, 0f, FenceSouthZ), new Vector3(-EntranceHalfWidth, 0f, FenceSouthZ));
        FenceLine(fence, new Vector3(EntranceHalfWidth, 0f, FenceSouthZ), new Vector3(FenceEastX, 0f, FenceSouthZ));
        FenceLine(fence, new Vector3(FenceWestX, 0f, FenceSouthZ), new Vector3(FenceWestX, 0f, FenceNorthZ));
        FenceLine(fence, new Vector3(FenceEastX, 0f, FenceSouthZ), new Vector3(FenceEastX, 0f, FenceNorthZ));
        FenceLine(fence, new Vector3(FenceWestX, 0f, FenceNorthZ), new Vector3(FenceEastX, 0f, FenceNorthZ));

        // Outside the arch the player can walk a little way, but not off into the night
        Blocker(fence, new Vector3(0f, 1f, -22f), new Vector3(12f, 2f, 0.2f));
        Blocker(fence, new Vector3(-6f, 1f, -19f), new Vector3(0.2f, 2f, 6f));
        Blocker(fence, new Vector3(6f, 1f, -19f), new Vector3(0.2f, 2f, 6f));

        // The arch: two red-and-white striped pillars, a curved row of bulbs, and a big sign
        Transform arch = new GameObject("Entrance Arch").transform;
        foreach (float x in new[] { -EntranceHalfWidth - 0.25f, EntranceHalfWidth + 0.25f })
        {
            for (int band = 0; band < 10; band++)
                Shapes.Part(PrimitiveType.Cylinder, "Arch Pillar Band", new Vector3(x, band * 0.5f + 0.25f, FenceSouthZ), new Vector3(0.45f, 0.25f, 0.45f), band % 2 == 0 ? Red : Color.white, arch, band == 0, 0.4f);
            Shapes.Part(PrimitiveType.Cylinder, "Arch Pillar", new Vector3(x, ArchHeight / 2f, FenceSouthZ), new Vector3(0.45f, ArchHeight / 2f, 0.45f), Red, arch, true, 0.4f).GetComponent<Renderer>().enabled = false;
            GameObject top = Shapes.Part(PrimitiveType.Sphere, "Arch Lamp", new Vector3(x, ArchHeight + 0.35f, FenceSouthZ), Vector3.one * 0.5f, Yellow, arch, false, 0.6f);
            Shapes.Glow(top, Yellow * 0.9f);
        }
        Shapes.Part(PrimitiveType.Cube, "Arch Beam", new Vector3(0f, ArchHeight - 0.1f, FenceSouthZ), new Vector3(EntranceHalfWidth * 2f + 0.9f, 0.3f, 0.3f), Purple, arch, false, 0.4f);

        // The big sign over the entrance, readable as you walk in (and from inside, the "come again" side)
        Transform front = CarnivalProps.Sign(arch, new Vector3(0f, ArchHeight + 0.75f, FenceSouthZ - 0.12f), Vector3.back, new Vector2(5.2f, 1.2f), "", Red, Yellow, 0.5f);
        SchoolProps.Write(front, "CARNIVAL", new Vector2(0f, 0.12f), 0.62f, Yellow);
        SchoolProps.Write(front, "~ fun for everyone ~", new Vector2(0f, -0.38f), 0.2f, Color.white);
        Transform back = CarnivalProps.Sign(arch, new Vector3(0f, ArchHeight + 0.75f, FenceSouthZ + 0.12f), Vector3.forward, new Vector2(5.2f, 1.2f), "", Red, Yellow, 0.5f);
        SchoolProps.Write(back, "COME AGAIN SOON!", Vector2.zero, 0.42f, Yellow);
        for (int i = 0; i < 26; i++) // a border of bulbs round the sign
        {
            float t = i / 25f;
            CarnivalProps.Bulb(arch, new Vector3(Mathf.Lerp(-2.65f, 2.65f, t), ArchHeight + 1.4f, FenceSouthZ - 0.2f), CarnivalProps.FairColors[i % 6], 0.11f);
            CarnivalProps.Bulb(arch, new Vector3(Mathf.Lerp(-2.65f, 2.65f, t), ArchHeight + 0.1f, FenceSouthZ - 0.2f), CarnivalProps.FairColors[(i + 3) % 6], 0.11f);
        }
        for (int i = 0; i < 18; i++) // a curve of bulbs over the gap
        {
            float angle = Mathf.PI * i / 17f;
            CarnivalProps.Bulb(arch, new Vector3(Mathf.Cos(angle) * EntranceHalfWidth, ArchHeight - 1.3f + Mathf.Sin(angle) * 1.0f, FenceSouthZ - 0.18f), Yellow, 0.1f);
        }
        CarnivalProps.Glow(arch, new Vector3(0f, ArchHeight - 0.5f, FenceSouthZ - 1.5f), new Color(1f, 0.75f, 0.45f), 10f, 1.3f);
    }

    // One straight run of white picket fence from a to b, with an invisible wall along it
    static void FenceLine(Transform parent, Vector3 a, Vector3 b)
    {
        Vector3 along = b - a;
        float length = along.magnitude;
        Vector3 direction = along / length;
        float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        for (int r = 0; r < 2; r++)
            Shapes.Part(PrimitiveType.Cube, "Fence Rail", (a + b) / 2f + Vector3.up * (0.35f + r * 0.4f), new Vector3(0.05f, 0.07f, length), FenceWhite, new Vector3(0f, yaw, 0f), parent, false, 0.3f);
        for (float d = 0.15f; d < length; d += 0.3f)
            Shapes.Part(PrimitiveType.Cube, "Fence Picket", a + direction * d + Vector3.up * 0.5f, new Vector3(0.08f, 1f, 0.03f), FenceWhite, new Vector3(0f, yaw, 0f), parent, false, 0.3f);
        Blocker(parent, (a + b) / 2f + Vector3.up * 1f, new Vector3(0.2f, 2f, length) , yaw);
    }

    // An invisible wall
    static void Blocker(Transform parent, Vector3 centre, Vector3 size, float yaw = 0f)
    {
        GameObject wall = Shapes.Part(PrimitiveType.Cube, "Blocker", centre, size, Color.clear, new Vector3(0f, yaw, 0f), parent, true);
        wall.GetComponent<Renderer>().enabled = false;
    }

    // ================= Lights over the walkway =================

    // Lamp posts down both sides of the walkway, strings of coloured bulbs zig-zagging across between them,
    // bunting over the cross path, and benches and litter bins along the way
    static void BuildWalkwayLights()
    {
        Transform lights = new GameObject("Walkway Lights").transform;
        float postX = WalkwayHalfWidth + 0.55f;
        float[] postZ = { -13.5f, -8.5f, -3.5f, 6.5f, 11.5f };
        for (int i = 0; i < postZ.Length; i++)
        {
            CarnivalProps.LampPost(lights, new Vector3(-postX, 0f, postZ[i]), true);
            CarnivalProps.LampPost(lights, new Vector3(postX, 0f, postZ[i]), i % 2 == 1);
        }

        // Zig-zag strings of bulbs from the top of one lamp post to the top of the next, across the walkway
        float top = 3.2f;
        for (int i = 0; i < postZ.Length - 1; i++)
        {
            float z0 = postZ[i], z1 = postZ[i + 1];
            if (z1 - z0 > 6f) // the gap over the cross path: one long string straight across instead
            {
                CarnivalProps.StringLights(lights, new Vector3(-postX, top, z0), new Vector3(postX, top, z1), 18, 0.7f, CarnivalProps.FairColors);
                CarnivalProps.StringLights(lights, new Vector3(postX, top, z0), new Vector3(-postX, top, z1), 18, 0.7f, CarnivalProps.FairColors);
                continue;
            }
            CarnivalProps.StringLights(lights, new Vector3(-postX, top, z0), new Vector3(postX, top, z1), 12, 0.55f, CarnivalProps.FairColors);
            CarnivalProps.StringLights(lights, new Vector3(postX, top, z0), new Vector3(-postX, top, z1), 12, 0.55f, CarnivalProps.FairColors);
        }

        // Bunting along both sides of the cross path, between tall poles
        for (int side = -1; side <= 1; side += 2)
        {
            float z = CrossPathZ + side * (CrossPathHalfWidth + 0.3f);
            float[] poleX = { -12f, -7f, 7f, 12f };
            foreach (float x in poleX)
                Shapes.Part(PrimitiveType.Cylinder, "Flag Pole", new Vector3(x, 1.6f, z), new Vector3(0.07f, 1.6f, 0.07f), Color.white, lights, true, 0.4f);
            CarnivalProps.Bunting(lights, new Vector3(-12f, 3.1f, z), new Vector3(-7f, 3.1f, z), 12, 0.35f);
            CarnivalProps.Bunting(lights, new Vector3(7f, 3.1f, z), new Vector3(12f, 3.1f, z), 12, 0.35f);
            CarnivalProps.Bunting(lights, new Vector3(-7f, 3.1f, z), new Vector3(-postX, 3.1f, z), 6, 0.3f);
            CarnivalProps.Bunting(lights, new Vector3(postX, 3.1f, z), new Vector3(7f, 3.1f, z), 6, 0.3f);
        }

        // Benches and bins where people rest and eat their candy floss
        CarnivalProps.Bench(lights, new Vector3(-2.8f, 0f, 4.8f), 90f);
        CarnivalProps.Bench(lights, new Vector3(2.8f, 0f, 4.8f), -90f);
        CarnivalProps.Bench(lights, new Vector3(-6.5f, 0f, 12.8f), 160f);
        CarnivalProps.Bin(lights, new Vector3(-2.7f, 0f, -9.8f), new Color(0.2f, 0.5f, 0.3f));
        CarnivalProps.Bin(lights, new Vector3(2.7f, 0f, 0.2f), new Color(0.2f, 0.5f, 0.3f));
        CarnivalProps.Bin(lights, new Vector3(-2.7f, 0f, 13.6f), new Color(0.2f, 0.5f, 0.3f));
    }

    // ================= Around the fair =================

    // Dark trees all round the fence, hills on the horizon, and the lights of the town far away
    static void BuildSurroundings()
    {
        Transform around = new GameObject("Around the Fair").transform;
        for (int i = 0; i < 34; i++)
        {
            float angle = i * Mathf.PI * 2f / 34f + Rand(-0.05f, 0.05f);
            float distance = Rand(24f, 30f);
            Vector3 spot = new Vector3(Mathf.Cos(angle) * distance, 0f, 5f + Mathf.Sin(angle) * distance);
            float size = Rand(0.9f, 1.4f);
            if (Mathf.Abs(spot.x) < 12f && spot.z < 0f) continue; // keep the way to the entrance arch clear
            Shapes.Part(PrimitiveType.Cylinder, "Tree Trunk", spot + new Vector3(0f, 1.2f * size, 0f), new Vector3(0.35f, 1.2f, 0.35f) * size, new Color(0.15f, 0.11f, 0.08f), around, false, 0.05f);
            Shapes.Part(PrimitiveType.Sphere, "Tree Leaves", spot + new Vector3(0f, 3.6f * size, 0f), new Vector3(3.2f, 3.6f, 3.2f) * size, DarkTree * Rand(0.85f, 1.2f), around, false, 0.05f);
        }
        for (int i = 0; i < 7; i++) // low dark hills on the horizon
        {
            Vector3 spot = new Vector3(-90f + i * 30f + Rand(-6f, 6f), -4f, 85f + Rand(-8f, 8f));
            Shapes.Part(PrimitiveType.Sphere, "Hill", spot, new Vector3(Rand(40f, 60f), Rand(14f, 22f), 30f), new Color(0.05f, 0.07f, 0.1f), around, false, 0f);
        }
        for (int i = 0; i < 60; i++) // little warm windows of the town, far away to the south and west
        {
            float angle = Rand(Mathf.PI * 0.9f, Mathf.PI * 1.9f);
            float distance = Rand(55f, 75f);
            Vector3 spot = new Vector3(Mathf.Cos(angle) * distance, Rand(0.5f, 4f), Mathf.Sin(angle) * distance);
            GameObject window = Shapes.Part(PrimitiveType.Cube, "Town Light", spot, new Vector3(0.6f, 0.5f, 0.6f), new Color(1f, 0.85f, 0.55f), around, false, 0f);
            Shapes.Glow(window, new Color(0.9f, 0.7f, 0.4f) * Rand(0.5f, 1f));
        }
    }
}
