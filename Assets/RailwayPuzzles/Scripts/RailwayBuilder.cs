using UnityEngine;
using UnityEngine.Rendering;

// RailwayBuilder creates Sunnyvale Junction, a busy little railway station on a bright morning. Every "Mystery at the
// Railway Station" puzzle happens here. Positions are in metres; X = east, Z = north. The player starts on the
// platform, looking north at the train.
//   The platform (z = -6 to 2): stone paving with a yellow safety line along its edge, a long canopy roof on iron
//          pillars, the big station clock hanging in the middle, name boards, benches, bins and lamps
//   The station building (south, z = -6 to -12), from west to east: the parcel office, the waiting room (open, with
//          benches and a ceiling fan), the ticket office, the DEPARTURES board, the station master's office, Lata's
//          chai stall, the bookstall, and the drinking-water tap with the red fire buckets
//   The tracks (north, below the platform): the Sunnyvale Express on track 1 - two maroon carriages, a coal tender
//          and "Little Star", a shiny old steam engine - and track 2, then fields, a water tower and green hills
// Steam puffs from the engine, pigeons peck about and the waiting-room fan turns (RailwayMotion).
// This file builds the sky, the platform, the tracks, the train and the scenery; RailwayPlaces.cs builds the station
// building, the stalls and everything on the platform.
public static partial class RailwayBuilder
{
    // ---------- Sizes ----------
    public const float PlatformEdgeZ = 2f;          // the edge of the platform, above the tracks
    public const float SafetyLineZ = 1.45f;         // the yellow line nobody should cross while a train moves
    public const float BuildingFrontZ = -6f;        // the front wall of the station building
    const float BuildingBackZ = -12f;
    public const float PlatformMinX = -22f, PlatformMaxX = 22f;
    const float BuildingMinX = -20f, BuildingMaxX = 20f;
    const float BuildingHeight = 4.2f;
    const float TrackBedY = -1f;                    // the gravel between the rails is this far below the platform
    public const float Track1Z = 3.9f, Track2Z = 7.6f;
    const float RailHalfGauge = 0.72f;
    const float CanopyY = 4.4f, CanopyFrontZ = 1.5f, PillarZ = 0.9f;
    const float EdgeWallHeight = 0.7f;              // the invisible wall at the platform edge (below eye height)

    // ---------- Colours ----------
    static readonly Color Paving = new Color(0.72f, 0.7f, 0.66f);
    static readonly Color Gravel = new Color(0.42f, 0.4f, 0.37f);
    static readonly Color Sleeper = new Color(0.32f, 0.25f, 0.18f);
    static readonly Color RailSteel = new Color(0.55f, 0.55f, 0.58f);
    static readonly Color Grass = new Color(0.4f, 0.6f, 0.28f);
    static readonly Color CanopyGreen = new Color(0.2f, 0.4f, 0.32f);
    static readonly Color IronGreen = new Color(0.15f, 0.32f, 0.25f);
    static readonly Color Maroon = new Color(0.5f, 0.12f, 0.12f);
    static readonly Color Cream = new Color(0.95f, 0.88f, 0.7f);
    static readonly Color EngineGreen = new Color(0.1f, 0.35f, 0.22f);
    static readonly Color EngineBlack = new Color(0.08f, 0.08f, 0.09f);
    static readonly Color Brass = new Color(0.95f, 0.75f, 0.3f);
    static readonly Color WheelRed = new Color(0.75f, 0.12f, 0.1f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 OnThePlatform = new Vector3(-1f, 0f, -3.5f);    // the default player start
    public static readonly Vector3 ClockCentre = new Vector3(0f, 3.3f, -1.6f);      // the big hanging station clock
    public static readonly Vector3 CabSill = new Vector3(5.65f, 1.08f, 2.62f);      // the sill of the engine cab's window
    public static readonly Vector3 DriverSeat = new Vector3(5.0f, 0.8f, Track1Z - 0.6f);  // the top of the driver's seat in the cab (near the window)
    public static readonly Vector3 CarriageDoorFloor = new Vector3(-1.0f, 0.05f, 2.85f); // just inside the open carriage door
    public const float EngineFrontX = 12.6f, CabX = 5.6f;

    // ---------- Things a puzzle can change (filled in every time the station is built) ----------
    public static Transform Train { get; private set; }
    public static Transform HornCord { get; private set; }       // the horn's pull cord in the engine cab
    public static Transform CoalHeap { get; private set; }       // the coal on top of the tender
    public static Transform EngineLamp { get; private set; }     // the big lamp on the front of the engine
    static SchoolProps.WallClock clockNorth, clockSouth;

    // The moving things (set up every time the station is built)
    public static RailwayMotion Motion { get; private set; }

    // Random numbers with a fixed start, so the station looks the same every time
    static System.Random random;
    static float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Build the whole station and the puzzle's four people, then let the puzzle add its clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        random = new System.Random(91);
        RailwayPuzzle railwayPuzzle = (RailwayPuzzle)puzzle;
        Motion = new GameObject("Railway Motion").AddComponent<RailwayMotion>();

        BuildSkyAndSun();
        BuildPlatformAndTracks();
        BuildTrain();
        BuildCanopy();
        BuildScenery();

        BuildStationBuilding();
        BuildChaiStall();
        BuildBookstall();
        BuildPlatformThings();

        PuzzleScene scene = railwayPuzzle.PlaceCastAndPlayer(game, RailwayPeople.Build);
        UseSkyOnCamera(game.Player);
        puzzle.Build(scene);
    }

    // Set the time on the big station clock (both of its faces)
    public static void SetClockTime(int hours, int minutes)
    {
        if (clockNorth != null) clockNorth.Set(hours, minutes);
        if (clockSouth != null) clockSouth.Set(hours, minutes);
    }

    // ================= Sky and sun =================

    // ---------- How bright the station is ----------
    const float SunBrightness = 0.9f;
    const float SkyBrightness = 1.05f;
    const float AmbientBrightness = 0.9f;

    // A bright, fresh morning: a pale blue sky with a few clouds, the sun low in the south-east (behind the building,
    // so the platform is in soft shade under its canopy and the train shines in the sun)
    static void BuildSkyAndSun()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.58f, 0.66f, 0.8f) * AmbientBrightness;
        RenderSettings.ambientEquatorColor = new Color(0.66f, 0.64f, 0.6f) * AmbientBrightness;
        RenderSettings.ambientGroundColor = new Color(0.48f, 0.45f, 0.4f) * AmbientBrightness;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.006f;
        RenderSettings.fogColor = new Color(0.78f, 0.84f, 0.9f);

        Light sun = new GameObject("Morning Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = SunBrightness;
        sun.color = new Color(1f, 0.95f, 0.85f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.7f;
        sun.transform.rotation = Quaternion.Euler(48f, -25f, 0f);
        QualitySettings.shadowDistance = 45f;
        RenderSettings.sun = sun;

        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material sky = new Material(skyShader);
            sky.SetFloat("_SunSize", 0.04f);
            sky.SetFloat("_AtmosphereThickness", 0.85f);
            sky.SetColor("_SkyTint", new Color(0.45f, 0.6f, 0.88f));
            sky.SetColor("_GroundColor", new Color(0.55f, 0.6f, 0.55f));
            sky.SetFloat("_Exposure", SkyBrightness);
            RenderSettings.skybox = sky;
        }

        // A few fluffy clouds (AmbientLife drifts the "Clouds" group slowly round the sky)
        Transform clouds = new GameObject("Clouds").transform;
        for (int i = 0; i < 10; i++)
        {
            float angle = Rand(0f, Mathf.PI * 2f);
            float distance = Rand(70f, 120f);
            Vector3 centre = new Vector3(Mathf.Cos(angle) * distance, Rand(38f, 55f), Mathf.Sin(angle) * distance);
            for (int p = 0; p < 5; p++)
            {
                Vector3 puff = centre + new Vector3(Rand(-6f, 6f), Rand(-1.2f, 1.5f), Rand(-3f, 3f));
                GameObject part = Shapes.Part(PrimitiveType.Sphere, "Cloud Puff", puff, new Vector3(Rand(7f, 11f), Rand(3.5f, 5f), Rand(5f, 8f)), Color.white, clouds, false, 0f);
                Shapes.Glow(part, new Color(0.2f, 0.21f, 0.23f));
                part.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }

    // Use the sky on the player's camera (or a morning blue if the sky could not be made)
    static void UseSkyOnCamera(PlayerController player)
    {
        Camera cam = player.GetComponentInChildren<Camera>();
        if (RenderSettings.skybox != null && RenderSettings.skybox.shader.name == "Skybox/Procedural")
            cam.clearFlags = CameraClearFlags.Skybox;
        else
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.6f, 0.75f, 0.92f);
        }
    }

    // ================= Platform and tracks =================

    // The stone platform with its edge and yellow safety line, the gravel track bed below it with two tracks
    // (wooden sleepers and steel rails), and invisible walls so nobody can step off the edge or the ends
    static void BuildPlatformAndTracks()
    {
        Transform ground = new GameObject("Platform and Tracks").transform;

        // The platform: a big stone floor, with paving lines
        float depth = PlatformEdgeZ - BuildingBackZ;
        Shapes.Part(PrimitiveType.Cube, "Platform Floor", new Vector3(0f, -0.5f, (PlatformEdgeZ + BuildingBackZ) / 2f), new Vector3(PlatformMaxX - PlatformMinX, 1f, depth), Paving, ground, true, 0.15f);
        for (float x = PlatformMinX + 1f; x < PlatformMaxX; x += 1f)
            Shapes.Part(PrimitiveType.Cube, "Paving Line", new Vector3(x, 0.002f, (PlatformEdgeZ + BuildingFrontZ) / 2f), new Vector3(0.015f, 0.002f, PlatformEdgeZ - BuildingFrontZ), Paving * 0.85f, ground, false);
        for (float z = BuildingFrontZ + 1f; z < PlatformEdgeZ; z += 1f)
            Shapes.Part(PrimitiveType.Cube, "Paving Line", new Vector3(0f, 0.002f, z), new Vector3(PlatformMaxX - PlatformMinX, 0.002f, 0.015f), Paving * 0.85f, ground, false);

        // The edge: white coping stones, and the yellow safety line
        Shapes.Part(PrimitiveType.Cube, "Platform Coping", new Vector3(0f, 0.005f, PlatformEdgeZ - 0.25f), new Vector3(PlatformMaxX - PlatformMinX, 0.01f, 0.5f), new Color(0.88f, 0.86f, 0.8f), ground, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Safety Line Paint", new Vector3(0f, 0.012f, SafetyLineZ), new Vector3(PlatformMaxX - PlatformMinX, 0.004f, 0.14f), RailwayProps.SignYellow, ground, false, 0.3f);

        // The track bed: gravel all the way along, below the platform
        Shapes.Part(PrimitiveType.Cube, "Track Bed Gravel", new Vector3(0f, TrackBedY - 0.5f, 7f), new Vector3(200f, 1f, 10f), Gravel, ground, true, 0.05f);
        for (int i = 0; i < 90; i++) // stones of different greys
            Shapes.Part(PrimitiveType.Sphere, "Gravel Stone", new Vector3(Rand(-40f, 40f), TrackBedY, Rand(2.2f, 11.5f)), new Vector3(Rand(0.1f, 0.25f), 0.06f, Rand(0.1f, 0.25f)), Gravel * Rand(0.8f, 1.2f), ground, false, 0.05f);
        BuildTrack(ground, Track1Z);
        BuildTrack(ground, Track2Z);

        // Invisible walls: along the platform edge (nobody falls onto the tracks) and at both ends. The edge wall is only
        // knee-high: it stops the player walking off, but they can still look over it and click things on the train.
        Blocker(ground, new Vector3(0f, EdgeWallHeight / 2f, PlatformEdgeZ + 0.06f), new Vector3(200f, EdgeWallHeight, 0.12f));
        Blocker(ground, new Vector3(PlatformMinX, 1.5f, (PlatformEdgeZ + BuildingBackZ) / 2f), new Vector3(0.2f, 3f, depth));
        Blocker(ground, new Vector3(PlatformMaxX, 1.5f, (PlatformEdgeZ + BuildingBackZ) / 2f), new Vector3(0.2f, 3f, depth));
    }

    // One railway track: wooden sleepers across the gravel and two steel rails on top
    static void BuildTrack(Transform parent, float z)
    {
        Transform track = new GameObject("Track").transform;
        track.SetParent(parent, false);
        for (float x = -45f; x <= 45f; x += 0.75f)
            Shapes.Part(PrimitiveType.Cube, "Sleeper Wood", new Vector3(x, TrackBedY + 0.05f, z), new Vector3(0.22f, 0.1f, 2.2f), Sleeper, track, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Rail Steel", new Vector3(0f, TrackBedY + 0.14f, z + side * RailHalfGauge), new Vector3(90f, 0.08f, 0.07f), RailSteel, track, false, 0.85f);
    }

    // An invisible wall
    static void Blocker(Transform parent, Vector3 centre, Vector3 size)
    {
        GameObject wall = Shapes.Part(PrimitiveType.Cube, "Blocker", centre, size, Color.clear, parent, true);
        wall.GetComponent<Renderer>().enabled = false;
    }

    // ================= The train =================

    // The Sunnyvale Express on track 1, facing east: two maroon carriages (the first one has its door open),
    // the coal tender, and "Little Star", a shiny green steam engine with red wheels and brass trim
    static void BuildTrain()
    {
        Train = new GameObject("Train").transform;
        BuildCarriage(Train, -16.5f, -8.5f, "S2", false);
        BuildCarriage(Train, -8f, 0f, "S1", true);
        BuildTender(Train, 0.6f, 4.4f);
        BuildEngine(Train);
    }

    // One carriage from x0 to x1: a maroon body with a cream window band, barred windows, doors at both ends,
    // a rounded grey roof, and bogies with wheels underneath. doorOpen = the door nearest the engine stands open.
    static void BuildCarriage(Transform train, float x0, float x1, string coach, bool doorOpen)
    {
        Transform c = new GameObject("Carriage " + coach).transform;
        c.SetParent(train, false);
        float mid = (x0 + x1) / 2f, length = x1 - x0;
        const float Bottom = -0.45f, Top = 2.95f, HalfWidth = 1.45f;
        float side = Track1Z - HalfWidth; // the south side, facing the platform
        float doorX = x1 - 1.0f;

        // The body: built round the door gap, so an open door shows the inside
        Shapes.Part(PrimitiveType.Cube, "Carriage Body", new Vector3((x0 + doorX - 0.5f) / 2f, (Bottom + Top) / 2f, Track1Z), new Vector3(doorX - 0.5f - x0, Top - Bottom, HalfWidth * 2f), Maroon, c, false, 0.35f);
        Shapes.Part(PrimitiveType.Cube, "Carriage Body", new Vector3(x1 - 0.25f, (Bottom + Top) / 2f, Track1Z), new Vector3(0.5f, Top - Bottom, HalfWidth * 2f), Maroon, c, false, 0.35f);
        Shapes.Part(PrimitiveType.Cube, "Carriage Body", new Vector3(doorX, Top - 0.35f, Track1Z), new Vector3(1f, 0.7f, HalfWidth * 2f), Maroon, c, false, 0.35f);
        Shapes.Part(PrimitiveType.Cube, "Carriage Body", new Vector3(doorX, Bottom / 2f, Track1Z), new Vector3(1f, -Bottom, HalfWidth * 2f), Maroon, c, false, 0.35f);
        Shapes.Part(PrimitiveType.Cube, "Carriage Body", new Vector3(doorX, (Bottom + Top) / 2f, Track1Z + 0.5f), new Vector3(1f, Top - Bottom, HalfWidth * 2f - 1f), Maroon, c, false, 0.35f);

        // The cream band with the windows, the name along the top, and the coach number
        Shapes.Part(PrimitiveType.Cube, "Window Band", new Vector3(mid - 0.8f, 1.55f, side - 0.005f), new Vector3(length - 2.6f, 1.1f, 0.01f), Cream, c, false, 0.3f);
        for (float x = x0 + 0.9f; x < doorX - 1f; x += 1.1f)
        {
            Shapes.Part(PrimitiveType.Cube, "Window Glass", new Vector3(x, 1.55f, side - 0.012f), new Vector3(0.75f, 0.75f, 0.01f), new Color(0.15f, 0.2f, 0.25f), c, false, 0.9f);
            for (int b = 0; b < 3; b++)
                Shapes.Part(PrimitiveType.Cube, "Window Bar", new Vector3(x, 1.3f + b * 0.25f, side - 0.02f), new Vector3(0.75f, 0.025f, 0.01f), new Color(0.75f, 0.75f, 0.72f), c, false, 0.7f);
        }
        Transform words = SchoolProps.OnSurface(c, "Carriage Words", new Vector3(mid - 0.8f, 2.4f, side - 0.01f), Vector3.back);
        SchoolProps.Write(words, "SUNNYVALE EXPRESS", Vector2.zero, 0.2f, Cream);
        Transform number = SchoolProps.OnSurface(c, "Coach Number", new Vector3(x0 + 0.5f, 0.6f, side - 0.01f), Vector3.back);
        SchoolProps.Write(number, coach, Vector2.zero, 0.25f, Cream);

        // The doors: the far one shut; the near one shut, or open with the inside showing
        Shapes.Part(PrimitiveType.Cube, "Carriage Door", new Vector3(x0 + 0.9f, 1.2f, side - 0.01f), new Vector3(0.8f, 2.1f, 0.02f), Maroon * 0.8f, c, false, 0.35f);
        if (doorOpen)
        {
            Shapes.Part(PrimitiveType.Cube, "Carriage Inside", new Vector3(doorX, 1.2f, side + 0.55f), new Vector3(0.98f, 2.2f, 0.05f), new Color(0.25f, 0.2f, 0.18f), c, false, 0.2f);
            Shapes.Part(PrimitiveType.Cube, "Carriage Inside Floor", new Vector3(doorX, 0.03f, side + 0.25f), new Vector3(0.98f, 0.06f, 0.55f), new Color(0.35f, 0.3f, 0.26f), c, false, 0.2f);
            Shapes.Part(PrimitiveType.Cube, "Berth Seat Blue", new Vector3(doorX + 0.3f, 0.5f, side + 0.4f), new Vector3(0.35f, 0.08f, 0.25f), new Color(0.15f, 0.3f, 0.6f), c, false, 0.3f);
            Shapes.Part(PrimitiveType.Cube, "Carriage Door Open", new Vector3(doorX + 0.5f, 1.2f, side - 0.42f), new Vector3(0.04f, 2.1f, 0.8f), Maroon * 0.8f, c, false, 0.35f);
        }
        else Shapes.Part(PrimitiveType.Cube, "Carriage Door", new Vector3(doorX, 1.2f, side - 0.01f), new Vector3(0.8f, 2.1f, 0.02f), Maroon * 0.8f, c, false, 0.35f);
        foreach (float handX in new[] { x0 + 0.45f, x0 + 1.35f, doorX - 0.45f, doorX + 0.45f })
            Shapes.Part(PrimitiveType.Cylinder, "Door Handrail", new Vector3(handX, 1.0f, side - 0.06f), new Vector3(0.03f, 0.35f, 0.03f), new Color(0.75f, 0.75f, 0.72f), c, false, 0.8f);

        // The rounded grey roof
        Shapes.Part(PrimitiveType.Cylinder, "Carriage Roof", new Vector3(mid, Top, Track1Z), new Vector3(HalfWidth * 2f, length / 2f, 0.7f), new Color(0.55f, 0.55f, 0.55f), new Vector3(0f, 0f, 90f), c, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Carriage Roof", new Vector3(mid, Top, Track1Z), new Vector3(length, 0.1f, HalfWidth * 2f), new Color(0.55f, 0.55f, 0.55f), c, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Carriage Roof", new Vector3(mid, Top + 0.05f, Track1Z), new Vector3(0.7f, length / 2f, HalfWidth * 2f), new Color(0.55f, 0.55f, 0.55f), new Vector3(0f, 0f, 90f), c, false, 0.3f);

        // Two bogies of wheels underneath
        foreach (float bx in new[] { x0 + 1.4f, x1 - 1.4f })
        {
            Shapes.Part(PrimitiveType.Cube, "Bogie Frame", new Vector3(bx, -0.6f, Track1Z), new Vector3(2f, 0.25f, 2f), Black, c, false, 0.4f);
            for (int w = -1; w <= 1; w += 2)
                for (int s = -1; s <= 1; s += 2)
                    Shapes.Part(PrimitiveType.Cylinder, "Carriage Wheel", new Vector3(bx + w * 0.6f, -0.55f, Track1Z + s * RailHalfGauge), new Vector3(0.6f, 0.05f, 0.6f), Black, new Vector3(90f, 0f, 0f), c, false, 0.6f);
        }
    }

    // The coal tender behind the engine: a black box on wheels, heaped with coal
    static void BuildTender(Transform train, float x0, float x1)
    {
        Transform t = new GameObject("Tender").transform;
        t.SetParent(train, false);
        float mid = (x0 + x1) / 2f;
        Shapes.Part(PrimitiveType.Cube, "Tender Body", new Vector3(mid, 0.75f, Track1Z), new Vector3(x1 - x0, 2.3f, 2.7f), EngineGreen, t, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Tender Stripe Brass", new Vector3(mid, 1.6f, Track1Z - 1.355f), new Vector3(x1 - x0 - 0.2f, 0.06f, 0.01f), Brass, t, false, 0.9f);
        CoalHeap = new GameObject("Coal Heap").transform;
        CoalHeap.SetParent(t, false);
        Shapes.Part(PrimitiveType.Sphere, "Coal Heap", new Vector3(mid, 1.95f, Track1Z), new Vector3(x1 - x0 - 0.3f, 0.6f, 2.4f), RailwayProps.Coal, CoalHeap, false, 0.5f);
        RailwayProps.CoalLumps(CoalHeap, new Vector3(mid, 2.15f, Track1Z), new Vector3(x1 - x0 - 0.8f, 0.1f, 1.8f), 20, 5);
        for (int w = 0; w < 3; w++)
            Shapes.Part(PrimitiveType.Cylinder, "Tender Wheel", new Vector3(x0 + 0.7f + w * 1.2f, -0.45f, Track1Z - RailHalfGauge - 0.05f), new Vector3(0.75f, 0.05f, 0.75f), Black, new Vector3(90f, 0f, 0f), t, false, 0.5f); // black, so only the engine has big red wheels
    }

    // "Little Star": a green steam engine with a black smokebox, a tall chimney, a brass dome and bands, three pairs of
    // big red wheels, a lamp on the front, and an open cab at the back (its window faces the platform, so you can see in)
    static void BuildEngine(Transform train)
    {
        Transform e = new GameObject("Steam Engine").transform;
        e.SetParent(train, false);
        float z = Track1Z;

        // The running board along the sides, and the red buffer beam with buffers at the front
        Shapes.Part(PrimitiveType.Cube, "Running Board", new Vector3(8.6f, 0.1f, z), new Vector3(8f, 0.1f, 2.8f), EngineBlack, e, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Buffer Beam", new Vector3(EngineFrontX - 0.1f, -0.05f, z), new Vector3(0.2f, 0.5f, 2.8f), WheelRed, e, false, 0.5f);
        for (int s = -1; s <= 1; s += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Buffer", new Vector3(EngineFrontX + 0.12f, -0.05f, z + s * 0.9f), new Vector3(0.28f, 0.12f, 0.28f), EngineBlack, new Vector3(0f, 0f, 90f), e, false, 0.6f);

        // The boiler, its brass bands, the smokebox, the chimney and the dome
        Shapes.Part(PrimitiveType.Cylinder, "Boiler", new Vector3(9.2f, 1.15f, z), new Vector3(1.7f, 2.6f, 1.7f), EngineGreen, new Vector3(0f, 0f, 90f), e, false, 0.6f);
        for (int b = 0; b < 4; b++)
            Shapes.Part(PrimitiveType.Cylinder, "Boiler Band Brass", new Vector3(7.2f + b * 1.3f, 1.15f, z), new Vector3(1.72f, 0.04f, 1.72f), Brass, new Vector3(0f, 0f, 90f), e, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Smokebox", new Vector3(12.05f, 1.15f, z), new Vector3(1.75f, 0.35f, 1.75f), EngineBlack, new Vector3(0f, 0f, 90f), e, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Smokebox Door", new Vector3(12.42f, 1.15f, z), new Vector3(1.4f, 0.03f, 1.4f), EngineBlack * 1.5f, new Vector3(0f, 0f, 90f), e, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Chimney", new Vector3(11.6f, 2.35f, z), new Vector3(0.42f, 0.45f, 0.42f), EngineBlack, e, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Chimney Top", new Vector3(11.6f, 2.85f, z), new Vector3(0.6f, 0.06f, 0.6f), EngineBlack, e, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Steam Dome Brass", new Vector3(9.4f, 2.05f, z), new Vector3(0.7f, 0.6f, 0.7f), Brass, e, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Whistle Brass", new Vector3(7.2f, 2.15f, z), new Vector3(0.1f, 0.15f, 0.1f), Brass, e, false, 0.9f);
        EngineLamp = Shapes.Part(PrimitiveType.Cylinder, "Engine Lamp", new Vector3(12.45f, 2.0f, z), new Vector3(0.35f, 0.08f, 0.35f), new Color(1f, 0.95f, 0.75f), new Vector3(0f, 0f, 90f), e, false, 0.9f).transform;
        Shapes.Glow(EngineLamp.gameObject, new Color(0.6f, 0.55f, 0.35f));
        Motion.chimneyTop = new Vector3(11.6f, 2.95f, z);

        // The engine's name plate on the side of the boiler, facing the platform
        Transform plate = SchoolProps.OnSurface(e, "Name Plate", new Vector3(9.2f, 1.25f, z - 0.87f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Name Plate Brass", new Vector3(0f, 0f, 0.005f), new Vector3(1.3f, 0.3f, 0.01f), Brass, plate, false, 0.9f);
        SchoolProps.Write(plate, "LITTLE STAR  No. 7", Vector2.zero, 0.11f, EngineBlack);

        // Three pairs of big red driving wheels with white rims, joined by a rod, and the cylinder at the front
        for (int w = 0; w < 3; w++)
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 hub = new Vector3(7.2f + w * 1.5f, -0.16f, z + s * (RailHalfGauge + 0.05f));
                Shapes.Part(PrimitiveType.Cylinder, "Driving Wheel", hub, new Vector3(1.4f, 0.05f, 1.4f), WheelRed, new Vector3(90f, 0f, 0f), e, false, 0.5f);
                Shapes.Part(PrimitiveType.Cylinder, "Wheel Rim", hub + new Vector3(0f, 0f, s * 0.01f), new Vector3(1.42f, 0.04f, 1.42f), Color.white * 0.9f, new Vector3(90f, 0f, 0f), e, false, 0.6f);
                Shapes.Part(PrimitiveType.Cylinder, "Wheel Hub", hub + new Vector3(0f, 0f, s * 0.06f), new Vector3(0.3f, 0.04f, 0.3f), EngineBlack, new Vector3(90f, 0f, 0f), e, false, 0.6f);
            }
        Shapes.Part(PrimitiveType.Cube, "Coupling Rod", new Vector3(8.7f, -0.16f, z - RailHalfGauge - 0.14f), new Vector3(3.2f, 0.1f, 0.05f), new Color(0.7f, 0.7f, 0.72f), e, false, 0.8f);
        for (int s = -1; s <= 1; s += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Cylinder Steam", new Vector3(11.3f, 0.2f, z + s * 1.05f), new Vector3(0.6f, 0.5f, 0.6f), EngineBlack, new Vector3(0f, 0f, 90f), e, false, 0.5f);

        BuildCab(e, z);
    }

    // The cab at the back of the engine: a roof, a front wall with round windows, a solid north side, and a big open
    // window on the platform side. Inside: the glowing firebox door, gauges, the brass regulator and the horn cord.
    static void BuildCab(Transform e, float z)
    {
        const float X0 = 4.6f, X1 = 6.6f, Floor = 0.2f, Roof = 2.9f, Sill = 1.05f;
        float southZ = z - 1.4f;
        Shapes.Part(PrimitiveType.Cube, "Cab Floor", new Vector3((X0 + X1) / 2f, Floor - 0.05f, z), new Vector3(X1 - X0, 0.1f, 2.8f), EngineBlack, e, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cab Roof", new Vector3((X0 + X1) / 2f, Roof, z), new Vector3(X1 - X0 + 0.3f, 0.08f, 3.0f), EngineBlack, e, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Cab Front", new Vector3(X1, (Floor + Roof) / 2f, z), new Vector3(0.08f, Roof - Floor, 2.8f), EngineGreen, e, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Cab North Side", new Vector3((X0 + X1) / 2f, (Floor + Roof) / 2f, z + 1.4f), new Vector3(X1 - X0, Roof - Floor, 0.08f), EngineGreen, e, false, 0.5f);
        // The south side: a lower panel, a post at each end and a strip above the big open window
        Shapes.Part(PrimitiveType.Cube, "Cab South Side", new Vector3((X0 + X1) / 2f, (Floor + Sill) / 2f, southZ), new Vector3(X1 - X0, Sill - Floor, 0.08f), EngineGreen, e, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Cab Window Sill Brass", new Vector3((X0 + X1) / 2f, Sill, southZ), new Vector3(X1 - X0, 0.04f, 0.14f), Brass, e, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Cab South Side", new Vector3((X0 + X1) / 2f, Roof - 0.2f, southZ), new Vector3(X1 - X0, 0.4f, 0.08f), EngineGreen, e, false, 0.5f);
        for (int s = 0; s < 2; s++)
            Shapes.Part(PrimitiveType.Cube, "Cab Post", new Vector3(s == 0 ? X0 + 0.08f : X1 - 0.08f, (Sill + Roof) / 2f, southZ), new Vector3(0.16f, Roof - Sill, 0.08f), EngineGreen, e, false, 0.5f);
        for (int s = -1; s <= 1; s += 2) // round spectacle windows in the front wall
            Shapes.Part(PrimitiveType.Cylinder, "Spectacle Glass", new Vector3(X1 - 0.05f, 2.2f, z + s * 0.8f), new Vector3(0.4f, 0.02f, 0.4f), new Color(0.6f, 0.75f, 0.85f), new Vector3(0f, 0f, 90f), e, false, 0.9f);

        // Inside: the firebox door with an orange glow, pressure gauges, the regulator lever and the horn cord
        GameObject fire = Shapes.Part(PrimitiveType.Cube, "Firebox Door Glow", new Vector3(X1 - 0.06f, 0.75f, z), new Vector3(0.03f, 0.4f, 0.55f), new Color(1f, 0.45f, 0.1f), e, false, 0.6f);
        Shapes.Glow(fire, new Color(0.9f, 0.35f, 0.05f));
        for (int g = -1; g <= 1; g += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Pressure Gauge Brass", new Vector3(X1 - 0.07f, 1.75f, z + g * 0.35f), new Vector3(0.22f, 0.02f, 0.22f), Brass, new Vector3(0f, 0f, 90f), e, false, 0.9f);
            Shapes.Part(PrimitiveType.Cylinder, "Gauge Face", new Vector3(X1 - 0.085f, 1.75f, z + g * 0.35f), new Vector3(0.18f, 0.01f, 0.18f), Color.white, new Vector3(0f, 0f, 90f), e, false, 0.6f);
        }
        Shapes.Part(PrimitiveType.Cube, "Regulator Lever Brass", new Vector3(X1 - 0.2f, 1.45f, z + 0.9f), new Vector3(0.05f, 0.45f, 0.05f), Brass, new Vector3(0f, 0f, 30f), e, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Driver Seat", DriverSeat + new Vector3(0f, -0.05f, 0f), new Vector3(0.45f, 0.08f, 0.4f), new Color(0.45f, 0.3f, 0.2f), e, false, 0.3f);
        HornCord = new GameObject("Horn Cord").transform;
        HornCord.SetParent(e, false);
        HornCord.localPosition = new Vector3(5.9f, Roof - 0.05f, z - 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Horn Cord Rope", new Vector3(0f, -0.4f, 0f), new Vector3(0.015f, 0.8f, 0.015f), new Color(0.85f, 0.75f, 0.5f), HornCord, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Horn Cord Handle Wood", new Vector3(0f, -0.82f, 0f), new Vector3(0.05f, 0.08f, 0.05f), new Color(0.55f, 0.35f, 0.2f), HornCord, false, 0.3f);

        // Steps up to the cab from the platform side
        for (int st = 0; st < 2; st++)
            Shapes.Part(PrimitiveType.Cube, "Cab Step", new Vector3(X0 + 0.3f, -0.6f + st * 0.35f, southZ - 0.12f), new Vector3(0.35f, 0.04f, 0.25f), EngineBlack, e, false, 0.5f);
    }

    // ================= The canopy =================

    // The long platform roof: a green canopy on cast-iron pillars, a fretted wooden edge, lamps, the big station clock
    // hanging in the middle, and the yellow name boards
    static void BuildCanopy()
    {
        Transform canopy = new GameObject("Canopy").transform;
        float depth = CanopyFrontZ - BuildingFrontZ;
        Shapes.Part(PrimitiveType.Cube, "Canopy Roof", new Vector3(0f, CanopyY, (CanopyFrontZ + BuildingFrontZ) / 2f), new Vector3(BuildingMaxX - BuildingMinX, 0.1f, depth), CanopyGreen, canopy, false, 0.3f);
        for (float x = BuildingMinX + 0.25f; x < BuildingMaxX; x += 0.5f) // the fretted wooden edge
            Shapes.Part(PrimitiveType.Cube, "Canopy Fret", new Vector3(x, CanopyY - 0.2f, CanopyFrontZ), new Vector3(0.14f, 0.3f, 0.03f), Cream, new Vector3(0f, 0f, 45f), canopy, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Canopy Beam", new Vector3(0f, CanopyY - 0.08f, PillarZ), new Vector3(BuildingMaxX - BuildingMinX, 0.16f, 0.2f), IronGreen, canopy, false, 0.4f);

        // Cast-iron pillars with curly brackets
        for (float x = -18f; x <= 18f; x += 6f)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Iron Pillar", new Vector3(x, CanopyY / 2f, PillarZ), new Vector3(0.22f, CanopyY / 2f, 0.22f), IronGreen, canopy, true, 0.5f);
            Shapes.Part(PrimitiveType.Cylinder, "Pillar Base", new Vector3(x, 0.15f, PillarZ), new Vector3(0.35f, 0.15f, 0.35f), IronGreen * 0.8f, canopy, false, 0.5f);
            for (int s = -1; s <= 1; s += 2)
                Shapes.Part(PrimitiveType.Cube, "Pillar Bracket", new Vector3(x + s * 0.4f, CanopyY - 0.45f, PillarZ), new Vector3(0.8f, 0.06f, 0.06f), IronGreen, new Vector3(0f, 0f, s * -35f), canopy, false, 0.5f);
        }

        // Lamps hanging under the canopy (two of them really light the platform)
        for (float x = -15f; x <= 15f; x += 7.5f)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Lamp Rod", new Vector3(x, CanopyY - 0.35f, -2.2f), new Vector3(0.02f, 0.35f, 0.02f), Black, canopy, false, 0.5f);
            GameObject bulb = Shapes.Part(PrimitiveType.Sphere, "Lamp Glass", new Vector3(x, CanopyY - 0.8f, -2.2f), Vector3.one * 0.3f, new Color(1f, 0.95f, 0.8f), canopy, false, 0.6f);
            Shapes.Glow(bulb, new Color(0.5f, 0.45f, 0.3f));
        }
        CarnivalProps.Glow(canopy, new Vector3(-7f, CanopyY - 1f, -2.5f), new Color(1f, 0.92f, 0.78f), 12f, 0.6f);
        CarnivalProps.Glow(canopy, new Vector3(9f, CanopyY - 1f, -2.5f), new Color(1f, 0.92f, 0.78f), 12f, 0.6f);

        // The big station clock, hanging from the canopy on a rod, with a face on both sides
        Shapes.Part(PrimitiveType.Cylinder, "Clock Rod", new Vector3(ClockCentre.x, (CanopyY + ClockCentre.y) / 2f + 0.2f, ClockCentre.z), new Vector3(0.04f, (CanopyY - ClockCentre.y) / 2f - 0.2f, 0.04f), Black, canopy, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Clock Case", ClockCentre, new Vector3(0.95f, 0.08f, 0.95f), Black, new Vector3(90f, 0f, 0f), canopy, false, 0.6f);
        clockNorth = SchoolProps.BuildWallClock(canopy, ClockCentre + new Vector3(0f, 0f, 0.085f), Vector3.forward, 0.42f, 10, 0);
        clockSouth = SchoolProps.BuildWallClock(canopy, ClockCentre + new Vector3(0f, 0f, -0.085f), Vector3.back, 0.42f, 10, 0);

        // The yellow station-name boards, hanging under the canopy (a face on both sides)
        foreach (float x in new[] { -9f, 9f })
        {
            Vector3 centre = new Vector3(x, 3.4f, 0.4f);
            for (int s = -1; s <= 1; s += 2)
                Shapes.Part(PrimitiveType.Cylinder, "Sign Rod", new Vector3(x + s * 0.9f, 3.95f, 0.4f), new Vector3(0.02f, 0.3f, 0.02f), Black, canopy, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Name Board", centre, new Vector3(2.4f, 0.5f, 0.06f), RailwayProps.SignYellow, canopy, false, 0.3f);
            foreach (Vector3 outward in new[] { Vector3.forward, Vector3.back })
            {
                Transform face = SchoolProps.OnSurface(canopy, "Name Board Words", centre + outward * 0.031f, outward);
                SchoolProps.Write(face, "SUNNYVALE JN.", Vector2.zero, 0.22f, Black);
            }
        }
    }

    // ================= Around the station =================

    // Beyond the tracks: a grassy bank, a wooden fence, green fields and hills, trees, the old water tower for steam
    // engines, a signal at the end of the platform, and two goods wagons waiting on track 2 far to the west
    static void BuildScenery()
    {
        Transform scenery = new GameObject("Scenery").transform;
        Shapes.Part(PrimitiveType.Cube, "Grass Bank", new Vector3(0f, -0.6f, 12.5f), new Vector3(200f, 1f, 4f), Grass, new Vector3(-12f, 0f, 0f), scenery, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Fields", new Vector3(0f, -0.05f, 60f), new Vector3(300f, 0.1f, 90f), Grass * 1.05f, scenery, false, 0.05f);
        for (float x = -40f; x <= 40f; x += 2f)
        {
            Shapes.Part(PrimitiveType.Cube, "Fence Post Wood", new Vector3(x, 0.4f, 14.6f), new Vector3(0.1f, 0.9f, 0.1f), new Color(0.55f, 0.4f, 0.25f), scenery, false, 0.1f);
            Shapes.Part(PrimitiveType.Cube, "Fence Rail Wood", new Vector3(x + 1f, 0.65f, 14.6f), new Vector3(2f, 0.06f, 0.05f), new Color(0.55f, 0.4f, 0.25f), scenery, false, 0.1f);
        }
        for (int i = 0; i < 6; i++) // green hills far away
            Shapes.Part(PrimitiveType.Sphere, "Hill", new Vector3(-90f + i * 36f + Rand(-8f, 8f), -6f, Rand(90f, 120f)), new Vector3(Rand(50f, 80f), Rand(22f, 34f), 40f), new Color(0.35f, 0.55f, 0.3f) * Rand(0.85f, 1.05f), scenery, false, 0.05f);
        for (int i = 0; i < 16; i++) // round trees along the fields
        {
            Vector3 foot = new Vector3(Rand(-45f, 45f), 0f, Rand(17f, 30f));
            float size = Rand(0.8f, 1.4f);
            Shapes.Part(PrimitiveType.Cylinder, "Tree Trunk", foot + new Vector3(0f, 1f * size, 0f), new Vector3(0.3f, 1f * size, 0.3f) * size, new Color(0.4f, 0.28f, 0.18f), scenery, false, 0.05f);
            Shapes.Part(PrimitiveType.Sphere, "Tree Leaves", foot + new Vector3(0f, 2.6f * size, 0f), new Vector3(2.4f, 2.2f, 2.4f) * size, new Color(0.25f, 0.5f, 0.22f) * Rand(0.85f, 1.1f), scenery, false, 0.1f);
        }

        // The old water tower, where steam engines fill up with water
        Vector3 tower = new Vector3(19f, 0f, 17f);
        for (int x = -1; x <= 1; x += 2)
            for (int zz = -1; zz <= 1; zz += 2)
                Shapes.Part(PrimitiveType.Cube, "Tower Leg", tower + new Vector3(x * 1.1f, 2.5f, zz * 1.1f), new Vector3(0.2f, 5f, 0.2f), new Color(0.35f, 0.3f, 0.28f), scenery, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Water Tank", tower + new Vector3(0f, 6f, 0f), new Vector3(3.2f, 1f, 3.2f), Maroon, scenery, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Tank Lid", tower + new Vector3(0f, 7.05f, 0f), new Vector3(3.4f, 0.06f, 3.4f), new Color(0.3f, 0.3f, 0.3f), scenery, false, 0.4f);

        // The signal at the east end of the platform: a tall post with a green light (the way is clear)
        Vector3 signal = new Vector3(25f, TrackBedY, 5.75f);
        Shapes.Part(PrimitiveType.Cylinder, "Signal Post", signal + new Vector3(0f, 2.5f, 0f), new Vector3(0.15f, 2.5f, 0.15f), new Color(0.85f, 0.85f, 0.85f), scenery, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Signal Head", signal + new Vector3(0f, 4.8f, -0.1f), new Vector3(0.4f, 0.9f, 0.25f), Black, scenery, false, 0.4f);
        GameObject green = Shapes.Part(PrimitiveType.Sphere, "Signal Light", signal + new Vector3(-0.21f, 4.55f, -0.1f), Vector3.one * 0.18f, new Color(0.2f, 1f, 0.3f), scenery, false, 0.8f);
        Shapes.Glow(green, new Color(0.1f, 0.8f, 0.2f));
        Shapes.Part(PrimitiveType.Sphere, "Signal Light Off", signal + new Vector3(-0.21f, 5.05f, -0.1f), Vector3.one * 0.18f, new Color(0.35f, 0.08f, 0.08f), scenery, false, 0.8f);

        // Two brown goods wagons waiting on track 2, far to the west
        for (int w = 0; w < 2; w++)
        {
            float x = -34f + w * 6.5f;
            Shapes.Part(PrimitiveType.Cube, "Goods Wagon", new Vector3(x, 0.6f, Track2Z), new Vector3(6f, 2.6f, 2.8f), new Color(0.45f, 0.3f, 0.2f), scenery, false, 0.3f);
            Shapes.Part(PrimitiveType.Cube, "Wagon Door", new Vector3(x, 0.5f, Track2Z - 1.41f), new Vector3(1.6f, 2f, 0.02f), new Color(0.38f, 0.25f, 0.17f), scenery, false, 0.3f);
        }
    }
}
