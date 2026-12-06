using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// SpaceBuilder creates Star Base Seven, a friendly space station high above the Earth. Every "Space Station Secrets"
// puzzle happens here. It has artificial gravity, so everybody walks about normally. Positions are in metres;
// X = east, Z = north. The player starts in the middle of the big station hall, looking north at the huge window.
//   North: the observation deck - a huge window onto space, with the blue Earth, the Moon and the stars, a bench,
//          a telescope, and a row of planet stands; the control desk with its screens and buttons (north-west)
//   Middle: the round mission table with a spinning hologram of the Earth
//   West: the greenhouse - racks of lettuces under purple grow lights, and pots of space tomatoes
//   East: the galley (kitchen) - Chef Marco's counter with the food machine, juice pouches and food pouches,
//          a dining table, and the freezer full of astronaut ice cream
//   South: the science lab with the moon-rock case (south-west), the round airlock door with the space suits and
//          helmets and the digital clock above it, Bolt the robot's charging pad, and three sleeping pods (south-east)
// Stars twinkle, the Earth turns, the hologram spins, and Bolt hovers and bobs (SpaceMotion).
// This file builds the hall, the view of space and the light; SpacePlaces.cs builds everything inside the hall.
public static partial class SpaceBuilder
{
    // ---------- Sizes ----------
    public const float MinX = -14f, MaxX = 14f, MinZ = -9f, MaxZ = 9f;
    public const float CeilingY = 4f;
    const float WallThickness = 0.3f;
    const float WindowMinX = -8f, WindowMaxX = 8f, WindowBottom = 0.7f, WindowTop = 3.5f;

    // ---------- Colours ----------
    static readonly Color FloorGrey = new Color(0.62f, 0.64f, 0.68f);
    static readonly Color WallWhite = new Color(0.86f, 0.88f, 0.9f);
    static readonly Color TrimBlue = new Color(0.2f, 0.4f, 0.75f);
    static readonly Color TrimOrange = new Color(0.95f, 0.55f, 0.15f);
    static readonly Color Steel = new Color(0.78f, 0.8f, 0.83f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 PlayerStartSpot = new Vector3(0f, 0f, -3f);   // the default player start

    // ---------- The moving things (set up every time the station is built) ----------
    public static SpaceMotion Motion { get; private set; }

    // Random numbers with a fixed start, so the station looks the same every time
    static System.Random random;
    static float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Build the whole station and the puzzle's four people, then let the puzzle add its clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        random = new System.Random(2077);
        SpacePuzzle spacePuzzle = (SpacePuzzle)puzzle;
        Motion = new GameObject("Space Motion").AddComponent<SpaceMotion>();
        Helmets.Clear();
        TomatoPlants.Clear();
        PlanetStands.Clear();

        BuildLight();
        BuildSpaceOutside();
        BuildHall();

        BuildObservationDeck();
        BuildControlDesk();
        BuildMissionTable();
        BuildGalley();
        BuildGreenhouse();
        BuildLab();
        BuildAirlock();
        BuildPods();
        BuildRobotDock();

        PuzzleScene scene = spacePuzzle.PlaceCastAndPlayer(game, SpacePeople.Build);
        UseSpaceOnCamera(game.Player);
        puzzle.Build(scene);
    }

    // ================= Light =================

    // ---------- How bright the station is ----------
    const float AmbientBrightness = 0.62f;   // the soft, cool light everywhere inside
    const float SunBrightness = 0.7f;        // sunlight coming in through the big window
    const float CeilingLightRange = 11f, CeilingLightIntensity = 0.7f;

    // Bright, cool station lighting: soft light everywhere, sunshine through the window, and lamps in the ceiling
    static void BuildLight()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.8f, 0.85f, 0.95f) * AmbientBrightness;
        RenderSettings.fog = false;
        RenderSettings.skybox = null;

        Light sun = new GameObject("Sunshine").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = SunBrightness;
        sun.color = new Color(1f, 0.97f, 0.9f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.6f;
        sun.transform.rotation = Quaternion.Euler(40f, 160f, 0f); // shining in through the north window
        QualitySettings.shadowDistance = 40f;
        RenderSettings.sun = sun;

        Transform lamps = new GameObject("Ceiling Lights").transform;
        for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z += 2)
                CarnivalProps.Glow(lamps, new Vector3(x * 9f, CeilingY - 0.4f, z * 4.5f), new Color(0.92f, 0.96f, 1f), CeilingLightRange, CeilingLightIntensity);
    }

    // Space is black: the camera shows black wherever there is nothing (and the stars and planets are real shapes)
    static void UseSpaceOnCamera(PlayerController player)
    {
        Camera cam = player.GetComponentInChildren<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.01f, 0.01f, 0.03f);
        cam.farClipPlane = Mathf.Max(cam.farClipPlane, 400f);
    }

    // ================= Space, outside the window =================

    // Hundreds of stars, the big blue Earth below (with green land and white clouds), the grey Moon, and the Sun
    static void BuildSpaceOutside()
    {
        Transform space = new GameObject("Space").transform;

        // Stars all over the northern sky (the only part you can see through the window)
        for (int i = 0; i < 260; i++)
        {
            Vector3 dir = new Vector3(Rand(-1f, 1f), Rand(-0.5f, 0.9f), Rand(0.5f, 1.2f)).normalized;
            float size = Rand(0.25f, 0.7f);
            GameObject star = Shapes.Part(PrimitiveType.Sphere, "Star", dir * Rand(170f, 230f), Vector3.one * size, Color.white, space, false, 0f);
            Shapes.Glow(star, Color.white * Rand(0.7f, 1.2f));
            star.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            if (i % 6 == 0) Motion.twinklingStars.Add(star.transform);
        }

        // The Earth: a huge blue ball below and ahead, with green land and white clouds on it
        Transform earth = new GameObject("Earth").transform;
        earth.SetParent(space, false);
        earth.localPosition = new Vector3(18f, -40f, 95f);   // its top shows across the bottom of the window
        const float EarthSize = 90f;
        GameObject sea = Shapes.Part(PrimitiveType.Sphere, "Earth Sea", Vector3.zero, Vector3.one * EarthSize, new Color(0.15f, 0.4f, 0.85f), earth, false, 0.6f);
        Shapes.Glow(sea, new Color(0.05f, 0.12f, 0.25f));
        for (int i = 0; i < 9; i++)
        {
            Vector3 dir = Quaternion.Euler(Rand(-60f, 60f), Rand(0f, 360f), 0f) * Vector3.forward;
            GameObject land = Shapes.Part(PrimitiveType.Sphere, "Earth Land", dir * EarthSize * 0.47f, new Vector3(Rand(18f, 32f), Rand(14f, 24f), 8f), new Color(0.3f, 0.6f, 0.3f), Quaternion.LookRotation(dir).eulerAngles, earth, false, 0.2f);
            Shapes.Glow(land, new Color(0.06f, 0.14f, 0.06f));
        }
        for (int i = 0; i < 10; i++)
        {
            Vector3 dir = Quaternion.Euler(Rand(-70f, 70f), Rand(0f, 360f), 0f) * Vector3.forward;
            GameObject cloud = Shapes.Part(PrimitiveType.Sphere, "Earth Cloud", dir * EarthSize * 0.505f, new Vector3(Rand(14f, 26f), Rand(5f, 9f), 3f), Color.white, Quaternion.LookRotation(dir).eulerAngles, earth, false, 0.1f);
            Shapes.Glow(cloud, new Color(0.3f, 0.3f, 0.32f));
        }
        GameObject air = Shapes.Part(PrimitiveType.Sphere, "Earth Air Glow", Vector3.zero, Vector3.one * EarthSize * 1.03f, new Color(0.5f, 0.75f, 1f), earth, false, 0.2f);
        Shapes.SeeThrough(air, 0.18f);
        Motion.earth = earth;

        // The Moon, up and to the left, and the bright Sun far away
        GameObject moon = Shapes.Part(PrimitiveType.Sphere, "Moon", new Vector3(-45f, 30f, 140f), Vector3.one * 16f, new Color(0.8f, 0.8f, 0.78f), space, false, 0.1f);
        Shapes.Glow(moon, new Color(0.3f, 0.3f, 0.3f));
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Sphere, "Moon Crater", new Vector3(-45f, 30f, 140f) + Quaternion.Euler(Rand(-40f, 40f), Rand(130f, 230f), 0f) * Vector3.forward * 7.8f, Vector3.one * Rand(2f, 3.5f), new Color(0.6f, 0.6f, 0.58f), space, false, 0.1f);
        GameObject sun = Shapes.Part(PrimitiveType.Sphere, "Sun", new Vector3(-150f, 45f, 170f), Vector3.one * 14f, new Color(1f, 0.95f, 0.7f), space, false, 0f);
        Shapes.Glow(sun, new Color(1f, 0.9f, 0.6f) * 1.5f);
    }

    // ================= The hall =================

    // The big hall: a metal floor with panel lines and orange guide stripes, white walls with blue trim, a ceiling with
    // glowing light panels, the huge north window with its frame, and the STAR BASE SEVEN sign above it
    static void BuildHall()
    {
        Transform hall = new GameObject("Station Hall").transform;
        float width = MaxX - MinX, depth = MaxZ - MinZ;

        // The floor, with panel lines and two orange guide stripes
        Shapes.Part(PrimitiveType.Cube, "Floor Metal", new Vector3(0f, -0.1f, 0f), new Vector3(width + 1f, 0.2f, depth + 1f), FloorGrey, hall, true, 0.55f);
        for (float x = MinX + 2f; x < MaxX; x += 2f)
            Shapes.Part(PrimitiveType.Cube, "Panel Line", new Vector3(x, 0.002f, 0f), new Vector3(0.02f, 0.002f, depth), FloorGrey * 0.82f, hall, false);
        for (float z = MinZ + 2f; z < MaxZ; z += 2f)
            Shapes.Part(PrimitiveType.Cube, "Panel Line", new Vector3(0f, 0.002f, z), new Vector3(width, 0.002f, 0.02f), FloorGrey * 0.82f, hall, false);
        Shapes.Part(PrimitiveType.Cube, "Guide Stripe", new Vector3(0f, 0.004f, 3.2f), new Vector3(width - 2f, 0.003f, 0.12f), TrimOrange, hall, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Guide Stripe", new Vector3(0f, 0.004f, -4.2f), new Vector3(width - 2f, 0.003f, 0.12f), TrimOrange, hall, false, 0.4f);

        // The ceiling with glowing light panels
        Shapes.Part(PrimitiveType.Cube, "Ceiling", new Vector3(0f, CeilingY + 0.1f, 0f), new Vector3(width + 1f, 0.2f, depth + 1f), WallWhite * 0.9f, hall, false, 0.3f);
        for (int x = -2; x <= 2; x++)
            for (int z = -1; z <= 1; z++)
            {
                GameObject panel = Shapes.Part(PrimitiveType.Cube, "Light Panel", new Vector3(x * 5f, CeilingY - 0.01f, z * 5f), new Vector3(2.2f, 0.02f, 1.2f), Color.white, hall, false, 0.3f);
                Shapes.Glow(panel, new Color(0.7f, 0.75f, 0.8f));
            }

        // The walls (west, east and south are solid; the north wall is built round the big window)
        Wall(hall, new Vector3(MinX - WallThickness / 2f, CeilingY / 2f, 0f), new Vector3(WallThickness, CeilingY, depth));
        Wall(hall, new Vector3(MaxX + WallThickness / 2f, CeilingY / 2f, 0f), new Vector3(WallThickness, CeilingY, depth));
        Wall(hall, new Vector3(0f, CeilingY / 2f, MinZ - WallThickness / 2f), new Vector3(width, CeilingY, WallThickness));
        float northZ = MaxZ + WallThickness / 2f;
        Wall(hall, new Vector3((MinX + WindowMinX) / 2f, CeilingY / 2f, northZ), new Vector3(WindowMinX - MinX, CeilingY, WallThickness));
        Wall(hall, new Vector3((MaxX + WindowMaxX) / 2f, CeilingY / 2f, northZ), new Vector3(MaxX - WindowMaxX, CeilingY, WallThickness));
        Wall(hall, new Vector3(0f, WindowBottom / 2f, northZ), new Vector3(WindowMaxX - WindowMinX, WindowBottom, WallThickness));
        Wall(hall, new Vector3(0f, (WindowTop + CeilingY) / 2f, northZ), new Vector3(WindowMaxX - WindowMinX, CeilingY - WindowTop, WallThickness));

        // Blue trim along the bottom of every wall
        Shapes.Part(PrimitiveType.Cube, "Wall Trim", new Vector3(MinX + 0.01f, 0.15f, 0f), new Vector3(0.02f, 0.3f, depth), TrimBlue, hall, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Wall Trim", new Vector3(MaxX - 0.01f, 0.15f, 0f), new Vector3(0.02f, 0.3f, depth), TrimBlue, hall, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Wall Trim", new Vector3(0f, 0.15f, MinZ + 0.01f), new Vector3(width, 0.3f, 0.02f), TrimBlue, hall, false, 0.4f);

        // The big window: clear glass (you can't walk through it!), a frame and a few struts
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Window Glass", new Vector3(0f, (WindowBottom + WindowTop) / 2f, MaxZ + 0.05f), new Vector3(WindowMaxX - WindowMinX, WindowTop - WindowBottom, 0.04f), new Color(0.7f, 0.85f, 1f), hall, true, 0.98f);
        Shapes.SeeThrough(glass, 0.08f);
        for (float x = WindowMinX; x <= WindowMaxX + 0.01f; x += 4f)
            Shapes.Part(PrimitiveType.Cube, "Window Strut", new Vector3(x, (WindowBottom + WindowTop) / 2f, MaxZ + 0.02f), new Vector3(0.14f, WindowTop - WindowBottom, 0.1f), Steel, hall, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Window Sill", new Vector3(0f, WindowBottom, MaxZ - 0.05f), new Vector3(WindowMaxX - WindowMinX + 0.3f, 0.06f, 0.25f), Steel, hall, false, 0.8f);
        CarnivalProps.Sign(hall, new Vector3(0f, 3.76f, MaxZ - 0.02f), Vector3.back, new Vector2(3.6f, 0.4f), "STAR BASE SEVEN", TrimBlue, Color.white, 0.22f);

        // A few pipes running along the top of the south wall
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Pipe Steel", new Vector3(0f, CeilingY - 0.3f - i * 0.18f, MinZ + 0.15f), new Vector3(0.1f, width / 2f, 0.1f), Steel * (0.9f + i * 0.08f), new Vector3(0f, 0f, 90f), hall, false, 0.8f);
    }

    // One wall block (with a collider, so nobody walks through it)
    static void Wall(Transform parent, Vector3 centre, Vector3 size)
    {
        Shapes.Part(PrimitiveType.Cube, "Wall", centre, size, WallWhite, parent, true, 0.25f);
    }
}
