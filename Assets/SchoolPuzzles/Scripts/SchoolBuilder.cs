using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// SchoolBuilder creates Sunrise Public School, where every "School Day Secrets" puzzle happens.
// It is a one-floor school like many in India: a row of rooms with an open, pillared veranda
// (the corridor) in front of them, looking out over a dusty playground.
// Positions are in metres. X = east, Z = north.
//   Rooms, west to east: Class 5B, the Science Lab, the Principal's office, the Staff room
//   Veranda (z 0 to 3): pillars, the school bell, the veranda clock, notice board, water cooler, benches
//   Playground (south, z -14 to 0): football pitch, slide, see-saw, flag pole, trees and benches
//   South-east corner: the main gate and Gopal's watchman cabin
// This file builds the outside and the shell of the building; SchoolRooms.cs fills the rooms.
public static partial class SchoolBuilder
{
    // ---------- Sizes ----------
    public const float FloorY = 0.15f;          // top of the building's floor (one step up from the playground)
    public const float RoomHeight = 3.2f;       // floor to ceiling
    const float WallThickness = 0.2f;
    const float DadoHeight = 1.1f;              // walls are painted a darker colour up to this height
    public const float MinX = -13f, MaxX = 13f; // west and east ends of the building and playground
    public const float VerandaFrontZ = 0f;      // the open edge of the veranda, where the pillars stand
    public const float RoomFrontZ = 3f;         // the front wall of the rooms (doors and windows)
    public const float RoomBackZ = 11f;         // the back wall of the rooms
    public const float ClassroomEastX = -3f;    // wall between Class 5B and the lab
    public const float LabEastX = 4f;           // wall between the lab and the principal's office
    public const float OfficeEastX = 9f;        // wall between the office and the staff room
    public const float PlaygroundSouthZ = -14f; // the boundary wall at the far end of the playground
    const float BoundaryWallHeight = 2f;

    // Doors from the veranda into each room (middle of the doorway, along X)
    public const float ClassroomDoorX = -4.5f, LabDoorX = 2.9f, OfficeDoorX = 6.5f, StaffDoorX = 11f;
    const float DoorWidth = 1.0f, DoorHeight = 2.2f;
    const float WindowWidth = 1.4f, WindowSill = 0.9f, WindowTop = 2.3f;

    // The gate in the boundary wall (along X) and Gopal's cabin beside it
    public const float GateMinX = 6.5f, GateMaxX = 9.5f;
    public const float CabinMinX = 10.2f, CabinMaxX = 12.85f, CabinMinZ = -13.85f, CabinMaxZ = -11.4f;
    const float CabinHeight = 2.5f;
    public const float CabinDoorZ = -12.3f;   // the cabin door is in its west wall, facing the gate

    // ---------- Colours ----------
    static readonly Color WallCream = new Color(0.94f, 0.88f, 0.72f);
    static readonly Color WallDado = new Color(0.55f, 0.72f, 0.6f);       // the soft green lower part of the walls
    static readonly Color OuterWall = new Color(0.93f, 0.8f, 0.6f);       // the outside of the building
    static readonly Color Ceiling = new Color(0.96f, 0.96f, 0.94f);
    static readonly Color RedOxideFloor = new Color(0.58f, 0.24f, 0.2f);  // the classic red veranda floor
    static readonly Color Plinth = new Color(0.45f, 0.42f, 0.4f);
    static readonly Color PillarColor = new Color(0.93f, 0.9f, 0.84f);
    static readonly Color Maroon = new Color(0.5f, 0.12f, 0.12f);         // trims, the top of the boundary wall
    static readonly Color DoorGreen = new Color(0.2f, 0.42f, 0.32f);      // doors and window shutters
    static readonly Color FrameWood = new Color(0.45f, 0.3f, 0.18f);
    static readonly Color GrillGrey = new Color(0.25f, 0.27f, 0.28f);     // window grills, the gate
    static readonly Color PlaygroundDust = new Color(0.74f, 0.62f, 0.46f);
    static readonly Color Grass = new Color(0.36f, 0.55f, 0.24f);
    static readonly Color Bark = new Color(0.38f, 0.28f, 0.2f);
    static readonly Color Leaves = new Color(0.22f, 0.45f, 0.2f);
    static readonly Color Brass = new Color(0.85f, 0.68f, 0.28f);
    static readonly Color Steel = new Color(0.72f, 0.74f, 0.77f);
    static readonly Color BenchWood = new Color(0.55f, 0.36f, 0.2f);
    static readonly Color SignBlue = new Color(0.12f, 0.25f, 0.55f);
    static readonly Color ChalkLine = new Color(0.95f, 0.95f, 0.92f);

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 VerandaStart = new Vector3(-1.5f, FloorY, 1.5f);     // default player start
    public static readonly Vector3 ClassroomStart = new Vector3(-3.6f, FloorY, 5.4f);   // just inside Class 5B, at the back
    public const float ClassroomStartFacing = -90f;                                      // looking west, at the blackboard
    public static readonly Vector3 VerandaBellSpot = new Vector3(4.5f, FloorY + 2.05f, 2.65f); // bottom of the school bell
    public static readonly Vector3 VerandaClockCentre = new Vector3(5.35f, FloorY + 2.55f, RoomFrontZ - 0.1f);
    public static readonly Vector3 GopalCapHook = new Vector3(3.55f, FloorY + 1.7f, RoomFrontZ - 0.12f);
    public static readonly Vector3 PlaygroundBench = new Vector3(11.3f, 0f, -6.5f);     // under the tree, facing west
    public static readonly Vector3 CabinTableTop = new Vector3(11.55f, 0.76f, -11.75f);
    public static readonly Vector3 VerandaBenchSeat = new Vector3(-1.0f, FloorY + 0.45f, 2.5f); // in front of the lab
    public static readonly Vector3 ClassroomPotSpot = new Vector3(-7.5f, FloorY, 0.55f); // big flower pot outside Class 5B

    // ---------- Things a puzzle can change (filled in every time the school is built) ----------
    public static SchoolProps.WallClock VerandaClock { get; private set; }   // the veranda clock (the bell is rung by it)
    public static Transform ClassroomPot { get; private set; }                // the flower pot outside Class 5B

    // Every wall clock in the school, so a puzzle can set them all to the time of its story
    static readonly List<SchoolProps.WallClock> clocks = new List<SchoolProps.WallClock>();

    // Set every clock in the school to the same time, e.g. SetEveryClock(1, 5) for five past one
    public static void SetEveryClock(int hours, int minutes)
    {
        foreach (SchoolProps.WallClock clock in clocks) clock.Set(hours, minutes);
    }

    // Build a wall clock and remember it (all clocks show half past ten until a puzzle sets them)
    static SchoolProps.WallClock SchoolClock(Transform parent, Vector3 centre, Vector3 outward, float radius)
    {
        SchoolProps.WallClock clock = SchoolProps.BuildWallClock(parent, centre, outward, radius, 10, 30);
        clocks.Add(clock);
        return clock;
    }

    // Random numbers with a fixed start, so the school looks the same every time
    static System.Random random;
    static float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Build the school and the puzzle's four people, then let the puzzle add its clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        const int SchoolSeed = 5;
        random = new System.Random(SchoolSeed);
        clocks.Clear();
        SchoolPuzzle schoolPuzzle = (SchoolPuzzle)puzzle;

        BuildSkyAndLight();
        BuildGround();
        BuildBuildingShell();
        BuildVeranda();
        BuildClassroom();
        BuildScienceLab();
        BuildOffice();
        BuildStaffRoom();
        BuildPlayground();
        BuildBoundaryAndGate();
        BuildWatchmanCabin();
        BuildBeyondTheWalls();

        // The puzzle's four people, each where the puzzle wants them
        PuzzleScene scene = new PuzzleScene { game = game };
        List<SuspectNPC> suspects = new List<SuspectNPC>();
        foreach (CastSpot spot in schoolPuzzle.Cast)
        {
            Vector3 lookAt = spot.hasLookAt ? spot.lookAt : schoolPuzzle.PlayerStart;
            SuspectNPC person = SchoolPeople.Build(spot.name, spot.position, lookAt, out Vector3 rightPalm);
            scene.people[spot.name] = person;
            scene.rightPalms[spot.name] = rightPalm;
            suspects.Add(person);
        }
        game.Suspects = suspects.ToArray();
        game.Player = PeopleBuilder.BuildPlayer(schoolPuzzle.PlayerStart, schoolPuzzle.PlayerFacing);
        UseSkyOnCamera(game.Player);

        // The puzzle adds everything that is different from one mystery to the next
        puzzle.Build(scene);
    }

    // ================= Sky and light =================

    // A bright, sunny school morning: blue sky, warm sun from the south, soft light inside the rooms
    static void BuildSkyAndLight()
    {
        // Light from all around (the rooms get this too, so they are never dark)
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.62f, 0.66f, 0.74f);
        RenderSettings.ambientEquatorColor = new Color(0.56f, 0.53f, 0.47f);
        RenderSettings.ambientGroundColor = new Color(0.36f, 0.31f, 0.25f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.006f;
        RenderSettings.fogColor = new Color(0.75f, 0.8f, 0.86f);

        // The sun shines from the south (behind the playground), onto the front of the school
        Light sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.color = new Color(1f, 0.95f, 0.86f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.75f;
        sun.transform.rotation = Quaternion.Euler(52f, 15f, 0f);
        QualitySettings.shadowDistance = 40f;
        RenderSettings.sun = sun;

        // A real sky with a sun disc (Unity's built-in procedural sky)
        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material sky = new Material(skyShader);
            sky.SetFloat("_SunSize", 0.04f);
            sky.SetFloat("_AtmosphereThickness", 0.85f);
            sky.SetColor("_SkyTint", new Color(0.45f, 0.6f, 0.82f));
            sky.SetColor("_GroundColor", new Color(0.45f, 0.42f, 0.38f));
            sky.SetFloat("_Exposure", 1.3f);
            RenderSettings.skybox = sky;
        }
        BuildClouds();
    }

    // Use the sky on the player's camera (or plain sky blue if the sky could not be made)
    static void UseSkyOnCamera(PlayerController player)
    {
        Camera cam = player.GetComponentInChildren<Camera>();
        if (RenderSettings.skybox != null && RenderSettings.skybox.shader.name == "Skybox/Procedural")
        {
            cam.clearFlags = CameraClearFlags.Skybox;
        }
        else
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.75f, 0.95f);
        }
    }

    // Fluffy white clouds far away
    static void BuildClouds()
    {
        Transform clouds = new GameObject("Clouds").transform;
        const int CloudCount = 8;
        for (int c = 0; c < CloudCount; c++)
        {
            float angle = c * (360f / CloudCount) + Rand(-15f, 15f);
            Vector3 centre = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, Rand(80f, 120f)) + Vector3.up * Rand(35f, 48f);
            for (int p = 0; p < 4 + c % 3; p++)
            {
                float size = Rand(7f, 12f);
                Vector3 offset = new Vector3(Rand(-9f, 9f), Rand(-1.5f, 2f), Rand(-4f, 4f));
                GameObject puff = Shapes.Part(PrimitiveType.Sphere, "Cloud Puff", centre + offset, new Vector3(size * 1.4f, size * 0.6f, size), Color.white, clouds, false, 0f);
                Shapes.Glow(puff, new Color(0.55f, 0.57f, 0.6f));
                puff.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }

    // A soft lamp inside a room (no shadows, so it is cheap), with a glowing tube light on the ceiling above it
    static void RoomLight(Transform parent, Vector3 position, float range, float intensity)
    {
        Light lamp = new GameObject("Room Light").AddComponent<Light>();
        lamp.transform.SetParent(parent, false);
        lamp.transform.localPosition = position;
        lamp.type = LightType.Point;
        lamp.range = range;
        lamp.intensity = intensity;
        lamp.color = new Color(1f, 0.97f, 0.9f);
        lamp.shadows = LightShadows.None;

        // The tube light fitting on the ceiling
        Vector3 tube = new Vector3(position.x, FloorY + RoomHeight - 0.05f, position.z);
        Shapes.Part(PrimitiveType.Cube, "Tube Light Holder", tube + Vector3.up * 0.02f, new Vector3(1.25f, 0.03f, 0.08f), Color.white, parent, false);
        GameObject glow = Shapes.Part(PrimitiveType.Cylinder, "Tube Light", tube, new Vector3(0.035f, 0.6f, 0.035f), Color.white, new Vector3(0f, 0f, 90f), parent, false);
        Shapes.Glow(glow, new Color(0.9f, 0.9f, 0.85f));
    }

    // ================= Ground =================

    // A big grassy ground for the whole area (the walking surface), with the dusty playground on top
    static void BuildGround()
    {
        // The ground everyone walks on (its collider)
        Shapes.Part(PrimitiveType.Cube, "Ground", new Vector3(0f, -0.06f, 0f), new Vector3(120f, 0.1f, 120f), Grass * 0.95f);

        // The dusty playground (only for looks: the ground under it is what you walk on)
        Transform playground = new GameObject("Playground Ground").transform;
        float sizeZ = VerandaFrontZ - PlaygroundSouthZ;
        Shapes.Part(PrimitiveType.Cube, "Playground Dust", new Vector3(0f, -0.005f, (VerandaFrontZ + PlaygroundSouthZ) / 2f), new Vector3(MaxX - MinX, 0.01f, sizeZ), PlaygroundDust, playground, false, 0.02f);

        // Darker and lighter patches, little stones and grass tufts near the walls, so the dust looks real
        for (int i = 0; i < 40; i++)
        {
            Vector3 spot = new Vector3(Rand(MinX + 0.5f, MaxX - 0.5f), 0.001f, Rand(PlaygroundSouthZ + 0.5f, -0.6f));
            Color patch = PlaygroundDust * Rand(0.88f, 1.08f);
            patch.a = 1f;
            Shapes.Part(PrimitiveType.Cylinder, "Dust Patch", spot, new Vector3(Rand(0.8f, 2.2f), 0.001f, Rand(0.6f, 1.8f)), patch, new Vector3(0f, Rand(0f, 180f), 0f), playground, false, 0.02f);
        }
        for (int i = 0; i < 90; i++)
        {
            Vector3 spot = new Vector3(Rand(MinX + 0.3f, MaxX - 0.3f), 0.01f, Rand(PlaygroundSouthZ + 0.3f, -0.5f));
            Color stone = new Color(0.6f, 0.56f, 0.5f) * Rand(0.8f, 1.15f);
            stone.a = 1f;
            Shapes.Part(PrimitiveType.Sphere, "Pebble", spot, new Vector3(Rand(0.03f, 0.07f), 0.025f, Rand(0.03f, 0.07f)), stone, playground, false, 0.2f);
        }
        for (int i = 0; i < 60; i++)
        {
            bool westSide = i % 2 == 0;
            Vector3 spot = new Vector3(westSide ? Rand(MinX + 0.2f, MinX + 1f) : Rand(MaxX - 1f, MaxX - 0.2f), 0.03f, Rand(PlaygroundSouthZ + 0.3f, -0.4f));
            Shapes.Part(PrimitiveType.Sphere, "Grass Tuft", spot, new Vector3(Rand(0.12f, 0.25f), Rand(0.05f, 0.1f), Rand(0.12f, 0.25f)), Grass * Rand(0.85f, 1.1f), playground, false, 0.1f);
        }
    }

    // ================= The building =================

    // One opening in a wall (a door or a window), measured along the wall
    struct Opening
    {
        public float centre, width, bottom, top; // bottom and top are heights above the floor
        public Opening(float centre, float width, float bottom, float top) { this.centre = centre; this.width = width; this.bottom = bottom; this.top = top; }
    }

    static Opening Door(float centre) => new Opening(centre, DoorWidth, 0f, DoorHeight);
    static Opening Window(float centre) => new Opening(centre, WindowWidth, WindowSill, WindowTop);

    // The floor slab, the walls with their door and window openings, the ceiling and the flat roof
    static void BuildBuildingShell()
    {
        Transform shell = new GameObject("School Building").transform;

        // Floor slab (raised a step above the playground), with a grey plinth round its edge
        float depth = RoomBackZ - VerandaFrontZ;
        Shapes.Part(PrimitiveType.Cube, "Floor Slab", new Vector3(0f, FloorY / 2f, depth / 2f), new Vector3(MaxX - MinX, FloorY, depth), Plinth, shell, true, 0.1f);

        // Front wall of the rooms, facing the veranda: every door and window
        Opening[] front =
        {
            Window(-10.5f), Window(-7.5f), Door(ClassroomDoorX),
            Window(-1.6f), Window(0.6f), Door(LabDoorX),
            Door(OfficeDoorX), new Opening(8.1f, 1.2f, WindowSill, WindowTop),
            Door(StaffDoorX), new Opening(12.3f, 0.9f, WindowSill, WindowTop),
        };
        WallAlongX(shell, RoomFrontZ, MinX, MaxX, front, true);

        // Back wall with windows looking out at the trees behind the school
        Opening[] back = { Window(-10f), Window(-6f), Window(-1f), Window(2f), Window(6.5f) }; // (the staff room has lockers on its back wall)
        WallAlongX(shell, RoomBackZ, MinX, MaxX, back, false);

        // End walls of the building (they also close the ends of the veranda) and the walls between the rooms
        WallAlongZ(shell, MinX, VerandaFrontZ, RoomBackZ, new Opening[0]);
        WallAlongZ(shell, MaxX, VerandaFrontZ, RoomBackZ, new Opening[0]);
        WallAlongZ(shell, ClassroomEastX, RoomFrontZ, RoomBackZ, new Opening[0]);
        WallAlongZ(shell, LabEastX, RoomFrontZ, RoomBackZ, new Opening[0]);
        WallAlongZ(shell, OfficeEastX, RoomFrontZ, RoomBackZ, new Opening[0]);

        // Door frames, open door leaves and window frames with grills and open shutters
        foreach (Opening o in front)
        {
            if (o.bottom <= 0f) BuildDoorway(shell, o.centre, RoomFrontZ);
            else BuildWindow(shell, o.centre, RoomFrontZ, o.width, true);
        }
        foreach (Opening o in back) BuildWindow(shell, o.centre, RoomBackZ, o.width, false);

        // Ceiling over the rooms and the veranda, and the flat roof on top with a low wall (parapet) round it
        float ceilingY = FloorY + RoomHeight;
        Shapes.Part(PrimitiveType.Cube, "Ceiling", new Vector3(0f, ceilingY + 0.05f, depth / 2f), new Vector3(MaxX - MinX, 0.1f, depth), Ceiling, shell, true, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Roof Slab", new Vector3(0f, ceilingY + 0.2f, depth / 2f - 0.15f), new Vector3(MaxX - MinX + 0.4f, 0.2f, depth + 0.5f), OuterWall * 0.9f, shell, false);
        Shapes.Part(PrimitiveType.Cube, "Parapet Front", new Vector3(0f, ceilingY + 0.55f, VerandaFrontZ - 0.3f), new Vector3(MaxX - MinX + 0.4f, 0.5f, 0.15f), OuterWall, shell, false);
        Shapes.Part(PrimitiveType.Cube, "Parapet Trim", new Vector3(0f, ceilingY + 0.32f, VerandaFrontZ - 0.39f), new Vector3(MaxX - MinX + 0.4f, 0.08f, 0.03f), Maroon, shell, false);

        // The school's name in big letters along the front of the roof, facing the playground
        Transform nameBoard = SchoolProps.OnSurface(shell, "School Name", new Vector3(0f, ceilingY + 0.6f, VerandaFrontZ - 0.38f), Vector3.back);
        SchoolProps.Write(nameBoard, "SUNRISE PUBLIC SCHOOL", Vector2.zero, 0.42f, SignBlue);
    }

    // A wall running along X (east-west) at "z", from x0 to x1, with openings.
    // frontWall = its south face is the veranda (it gets a painted line there).
    static void WallAlongX(Transform parent, float z, float x0, float x1, Opening[] openings, bool frontWall)
    {
        BuildWallPieces(parent, openings, x0, x1, (u, y, length, height, lower) =>
            Shapes.Part(PrimitiveType.Cube, "Wall", new Vector3(u + length / 2f, FloorY + y + height / 2f, z), new Vector3(length, height, WallThickness),
                lower ? WallDado : WallCream, parent, true, 0.05f));

        // Painted stripes: a maroon line where the green and the cream meet, on the veranda side
        if (frontWall)
            Shapes.Part(PrimitiveType.Cube, "Dado Line", new Vector3((x0 + x1) / 2f, FloorY + DadoHeight, z - WallThickness / 2f - 0.003f), new Vector3(x1 - x0, 0.04f, 0.006f), Maroon, parent, false);
    }

    // A wall running along Z (north-south) at "x", from z0 to z1
    static void WallAlongZ(Transform parent, float x, float z0, float z1, Opening[] openings)
    {
        BuildWallPieces(parent, openings, z0, z1, (u, y, length, height, lower) =>
            Shapes.Part(PrimitiveType.Cube, "Wall", new Vector3(x, FloorY + y + height / 2f, u + length / 2f), new Vector3(WallThickness, height, length),
                lower ? WallDado : WallCream, parent, true, 0.05f));
    }

    // Draws one solid block of wall: starts at "u" along the wall, at height "y", "length" long and "height" tall.
    // lower = it is the painted lower part of the wall.
    delegate void WallBlock(float u, float y, float length, float height, bool lower);

    // Cut a wall from u0 to u1 into solid blocks around its openings. Each block is split at the dado
    // height, so the lower part can be painted a different colour.
    static void BuildWallPieces(Transform parent, Opening[] openings, float u0, float u1, WallBlock block)
    {
        List<Opening> sorted = new List<Opening>(openings);
        sorted.Sort((a, b) => a.centre.CompareTo(b.centre));

        float u = u0;
        foreach (Opening o in sorted)
        {
            float left = o.centre - o.width / 2f, right = o.centre + o.width / 2f;
            SolidStrip(block, u, left - u, 0f, RoomHeight);              // full-height wall before the opening
            SolidStrip(block, left, o.width, 0f, o.bottom);              // under a window
            SolidStrip(block, left, o.width, o.top, RoomHeight - o.top); // above the door or window
            u = right;
        }
        SolidStrip(block, u, u1 - u, 0f, RoomHeight);                    // the rest of the wall
    }

    // One solid strip of wall, split into a lower (painted) part and an upper part at the dado height
    static void SolidStrip(WallBlock block, float u, float length, float y0, float height)
    {
        if (length <= 0.001f || height <= 0.001f) return;
        float y1 = y0 + height;
        if (y0 < DadoHeight) block(u, y0, length, Mathf.Min(y1, DadoHeight) - y0, true);
        if (y1 > DadoHeight) block(u, Mathf.Max(y0, DadoHeight), length, y1 - Mathf.Max(y0, DadoHeight), false);
    }

    // A wooden door frame in the front wall, with a green door standing open against the inside wall
    static void BuildDoorway(Transform parent, float centreX, float wallZ)
    {
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Door Frame Side", new Vector3(centreX + side * (DoorWidth / 2f + 0.04f), FloorY + DoorHeight / 2f, wallZ), new Vector3(0.08f, DoorHeight, WallThickness + 0.04f), FrameWood, parent, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Door Frame Top", new Vector3(centreX, FloorY + DoorHeight + 0.04f, wallZ), new Vector3(DoorWidth + 0.16f, 0.08f, WallThickness + 0.04f), FrameWood, parent, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Door Step", new Vector3(centreX, FloorY + 0.01f, wallZ), new Vector3(DoorWidth, 0.02f, WallThickness), Plinth * 1.2f, parent, false);

        // The door, swung open into the room against the wall on its east side
        Transform door = new GameObject("Door").transform;
        door.SetParent(parent, false);
        door.localPosition = new Vector3(centreX + DoorWidth / 2f, FloorY, wallZ + WallThickness / 2f);
        door.localRotation = Quaternion.Euler(0f, 95f, 0f); // turned so the door points into the room
        Shapes.Part(PrimitiveType.Cube, "Door Leaf", new Vector3(-DoorWidth / 2f, DoorHeight / 2f, 0.03f), new Vector3(DoorWidth - 0.04f, DoorHeight - 0.04f, 0.04f), DoorGreen, door, false, 0.3f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Door Panel", new Vector3(-DoorWidth / 2f, 0.6f + i * 1.0f, 0.055f), new Vector3(DoorWidth - 0.25f, 0.7f, 0.01f), DoorGreen * 0.85f, door, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Door Handle", new Vector3(-DoorWidth + 0.1f, 1.0f, 0.07f), new Vector3(0.03f, 0.12f, 0.03f), Brass, door, false, 0.8f);
    }

    // A window: wooden frame, black iron grill bars, a stone sill and two green wooden shutters opened outwards.
    // frontWall = in the front wall (the shutters open onto the veranda); otherwise they open to the back.
    static void BuildWindow(Transform parent, float centreX, float wallZ, float width, bool frontWall)
    {
        float height = WindowTop - WindowSill;
        float middleY = FloorY + WindowSill + height / 2f;
        float outward = frontWall ? -1f : 1f; // which side of the wall is outside

        // Frame round the opening
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Window Frame", new Vector3(centreX + side * (width / 2f - 0.03f), middleY, wallZ), new Vector3(0.06f, height, WallThickness + 0.02f), FrameWood, parent, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Window Frame", new Vector3(centreX, FloorY + WindowTop - 0.03f, wallZ), new Vector3(width, 0.06f, WallThickness + 0.02f), FrameWood, parent, false, 0.3f);

        // Stone sill on both sides of the wall (inside it is a little shelf)
        Shapes.Part(PrimitiveType.Cube, "Window Sill", new Vector3(centreX, FloorY + WindowSill + 0.02f, wallZ), new Vector3(width + 0.1f, 0.04f, WallThickness + 0.3f), new Color(0.6f, 0.58f, 0.55f), parent, false, 0.2f);

        // Iron grill: upright bars and two cross bars, in the middle of the wall. It also keeps the player out.
        int bars = Mathf.RoundToInt(width / 0.13f);
        for (int i = 1; i < bars; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Grill Bar", new Vector3(centreX - width / 2f + i * width / bars, middleY, wallZ), new Vector3(0.018f, height / 2f, 0.018f), GrillGrey, parent, false, 0.5f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Grill Cross Bar", new Vector3(centreX, FloorY + WindowSill + height * (0.33f + i * 0.33f), wallZ), new Vector3(width, 0.025f, 0.025f), GrillGrey, parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Window Blocker", new Vector3(centreX, middleY, wallZ), new Vector3(width, height, 0.05f), Color.clear, parent).GetComponent<Renderer>().enabled = false;

        // Two shutters, opened flat against the outside wall
        float shutterWidth = width / 2f;
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 hinge = new Vector3(centreX + side * width / 2f, middleY, wallZ + outward * (WallThickness / 2f + 0.02f));
            Vector3 shutterCentre = hinge + new Vector3(side * shutterWidth / 2f, 0f, 0f);
            Shapes.Part(PrimitiveType.Cube, "Shutter", shutterCentre, new Vector3(shutterWidth - 0.02f, height - 0.04f, 0.03f), DoorGreen, parent, false, 0.3f);
            for (int slat = 0; slat < 6; slat++)
                Shapes.Part(PrimitiveType.Cube, "Shutter Slat", shutterCentre + new Vector3(0f, -height / 2f + 0.15f + slat * (height - 0.3f) / 5f, outward * 0.018f), new Vector3(shutterWidth - 0.1f, 0.02f, 0.008f), DoorGreen * 0.8f, parent, false);
        }
    }

    // ================= Veranda =================

    // The open corridor in front of the rooms: red floor, pillars, the bell, the clock, notice board,
    // water cooler, benches, flower pots and a sign above every door
    static void BuildVeranda()
    {
        Transform veranda = new GameObject("Veranda").transform;
        float floorTop = FloorY + 0.002f;

        // Red oxide floor with tile lines
        Shapes.Part(PrimitiveType.Cube, "Veranda Floor", new Vector3(0f, floorTop, (VerandaFrontZ + RoomFrontZ) / 2f), new Vector3(MaxX - MinX - 0.2f, 0.004f, RoomFrontZ - VerandaFrontZ - 0.1f), RedOxideFloor, veranda, false, 0.45f);
        for (float x = MinX + 0.6f; x < MaxX; x += 0.6f)
            Shapes.Part(PrimitiveType.Cube, "Tile Line", new Vector3(x, floorTop + 0.003f, 1.45f), new Vector3(0.01f, 0.002f, 2.8f), RedOxideFloor * 0.8f, veranda, false);
        for (float z = 0.3f; z < RoomFrontZ - 0.1f; z += 0.6f)
            Shapes.Part(PrimitiveType.Cube, "Tile Line", new Vector3(0f, floorTop + 0.003f, z), new Vector3(MaxX - MinX - 0.2f, 0.002f, 0.01f), RedOxideFloor * 0.8f, veranda, false);
        Shapes.Part(PrimitiveType.Cube, "Veranda Edge", new Vector3(0f, FloorY - 0.01f, VerandaFrontZ + 0.05f), new Vector3(MaxX - MinX, 0.04f, 0.12f), Plinth * 1.3f, veranda, false);

        // Pillars along the open edge, every 3 m, with a darker base and top
        for (float x = MinX + 1f; x < MaxX; x += 3f)
        {
            Vector3 pillar = new Vector3(x, FloorY + RoomHeight / 2f, VerandaFrontZ + 0.25f);
            Shapes.Part(PrimitiveType.Cube, "Pillar", pillar, new Vector3(0.36f, RoomHeight, 0.36f), PillarColor, veranda, true, 0.1f);
            Shapes.Part(PrimitiveType.Cube, "Pillar Base", new Vector3(x, FloorY + 0.15f, pillar.z), new Vector3(0.42f, 0.3f, 0.42f), Maroon, veranda, false);
            Shapes.Part(PrimitiveType.Cube, "Pillar Top", new Vector3(x, FloorY + RoomHeight - 0.1f, pillar.z), new Vector3(0.42f, 0.2f, 0.42f), PillarColor * 0.92f, veranda, false);
        }
        Shapes.Part(PrimitiveType.Cube, "Veranda Beam", new Vector3(0f, FloorY + RoomHeight - 0.2f, VerandaFrontZ + 0.25f), new Vector3(MaxX - MinX, 0.4f, 0.3f), PillarColor * 0.95f, veranda, false);
        RoomLight(veranda, new Vector3(-6f, FloorY + 2.6f, 1.6f), 9f, 0.6f);
        RoomLight(veranda, new Vector3(6f, FloorY + 2.6f, 1.6f), 9f, 0.6f);

        // A sign above each door
        Vector3 wallFace = new Vector3(0f, FloorY + DoorHeight + 0.35f, RoomFrontZ - WallThickness / 2f - 0.02f);
        DoorSign(veranda, new Vector3(ClassroomDoorX, wallFace.y, wallFace.z), "CLASS 5B");
        DoorSign(veranda, new Vector3(LabDoorX, wallFace.y, wallFace.z), "SCIENCE LAB");
        DoorSign(veranda, new Vector3(OfficeDoorX, wallFace.y, wallFace.z), "PRINCIPAL");
        DoorSign(veranda, new Vector3(StaffDoorX, wallFace.y, wallFace.z), "STAFF ROOM");

        BuildSchoolBell(veranda);
        VerandaClock = SchoolClock(veranda, VerandaClockCentre, Vector3.back, 0.22f);
        BuildNoticeBoard(veranda, new Vector3(1.8f, FloorY + 1.6f, RoomFrontZ - WallThickness / 2f - 0.02f));
        BuildWaterCooler(veranda, new Vector3(-12.3f, FloorY, 2.4f));

        // A hook by the lab door (Gopal hangs his cap here on hot days)
        Shapes.Part(PrimitiveType.Cube, "Cap Hook Plate", GopalCapHook + new Vector3(0f, 0f, 0.015f), new Vector3(0.06f, 0.1f, 0.01f), Brass, veranda, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Hook", GopalCapHook + new Vector3(0f, -0.02f, -0.03f), new Vector3(0.012f, 0.04f, 0.012f), Brass, new Vector3(90f, 0f, 0f), veranda, false, 0.8f);

        // Benches against the wall and big flower pots along the open edge
        VerandaBench(veranda, new Vector3(VerandaBenchSeat.x, FloorY, VerandaBenchSeat.z));
        VerandaBench(veranda, new Vector3(-9f, FloorY, 2.5f));
        ClassroomPot = FlowerPot(veranda, ClassroomPotSpot, 1.0f);
        foreach (float x in new[] { -10.5f, -1.5f, 4.5f, 10.5f })
            FlowerPot(veranda, new Vector3(x, FloorY, 0.55f), 1.0f);

        // A dustbin by the classroom and one by the staff room
        Dustbin(veranda, new Vector3(-3.4f, FloorY, 2.55f), new Color(0.15f, 0.5f, 0.3f));
        Dustbin(veranda, new Vector3(12.4f, FloorY, 2.55f), new Color(0.15f, 0.35f, 0.65f));
    }

    // A blue sign board with white letters, on the wall above a door
    static void DoorSign(Transform parent, Vector3 position, string text)
    {
        Shapes.Part(PrimitiveType.Cube, "Sign Board", position + new Vector3(0f, 0f, 0.01f), new Vector3(1.3f, 0.28f, 0.02f), SignBlue, parent, false, 0.3f);
        Transform words = SchoolProps.OnSurface(parent, "Sign Words", position, Vector3.back);
        SchoolProps.Write(words, text, Vector2.zero, 0.16f, Color.white);
    }

    // The big brass school bell hanging from a bracket on the wall, with its striker hanging on a hook beside it
    static void BuildSchoolBell(Transform parent)
    {
        Vector3 bell = VerandaBellSpot;
        float wallFaceZ = RoomFrontZ - WallThickness / 2f;
        Shapes.Part(PrimitiveType.Cube, "Bell Bracket", new Vector3(bell.x, bell.y + 0.42f, (bell.z + wallFaceZ) / 2f), new Vector3(0.05f, 0.05f, wallFaceZ - bell.z + 0.05f), GrillGrey, parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Bell Chain", new Vector3(bell.x, bell.y + 0.33f, bell.z), new Vector3(0.015f, 0.16f, 0.015f), GrillGrey, parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "School Bell", new Vector3(bell.x, bell.y + 0.13f, bell.z), new Vector3(0.36f, 0.13f, 0.36f), Brass, parent, false, 0.85f);
        Shapes.Part(PrimitiveType.Sphere, "Bell Top", new Vector3(bell.x, bell.y + 0.25f, bell.z), new Vector3(0.36f, 0.1f, 0.36f), Brass, parent, false, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Bell Rim", new Vector3(bell.x, bell.y + 0.01f, bell.z), new Vector3(0.4f, 0.015f, 0.4f), Brass * 0.85f, parent, false, 0.85f);

        // The striker: a short wooden handle with a metal head, hanging on a hook
        Vector3 hook = new Vector3(bell.x + 0.35f, bell.y - 0.05f, wallFaceZ - 0.04f);
        Shapes.Part(PrimitiveType.Cylinder, "Striker Handle", hook + new Vector3(0f, -0.15f, 0f), new Vector3(0.03f, 0.15f, 0.03f), FrameWood, parent, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Striker Head", hook + new Vector3(0f, -0.3f, 0f), new Vector3(0.06f, 0.04f, 0.06f), Steel, new Vector3(0f, 0f, 90f), parent, false, 0.8f);
    }

    // The notice board: a cork board in a wooden frame with notices pinned on it
    static void BuildNoticeBoard(Transform parent, Vector3 centre)
    {
        Shapes.Part(PrimitiveType.Cube, "Notice Board Frame", centre + new Vector3(0f, 0f, 0.01f), new Vector3(1.0f, 0.8f, 0.03f), FrameWood, parent, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cork", centre + new Vector3(0f, 0f, -0.006f), new Vector3(0.92f, 0.72f, 0.01f), new Color(0.72f, 0.55f, 0.36f), parent, false, 0.05f);
        Transform board = SchoolProps.OnSurface(parent, "Notices", centre + new Vector3(0f, 0f, -0.012f), Vector3.back);
        SchoolProps.Write(board, "NOTICE BOARD", new Vector2(0f, 0.3f), 0.06f, Color.white);
        NoticeOn(board, new Vector2(-0.22f, 0.04f), new Vector2(0.38f, 0.3f), "SPORTS DAY\nFriday\n9:00 am", new Color(1f, 0.95f, 0.6f));
        NoticeOn(board, new Vector2(0.22f, 0.06f), new Vector2(0.36f, 0.26f), "SCIENCE FAIR\nTomorrow!\nScience Lab", new Color(0.75f, 0.9f, 1f));
        NoticeOn(board, new Vector2(0.05f, -0.24f), new Vector2(0.5f, 0.16f), "Lunch bell: 1:00 pm", Color.white);
    }

    // One notice pinned on a board, with a red pin
    static void NoticeOn(Transform board, Vector2 centre, Vector2 size, string text, Color paper)
    {
        Shapes.Part(PrimitiveType.Cube, "Notice", new Vector3(centre.x, centre.y, -0.001f), new Vector3(size.x, size.y, 0.002f), paper, board, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Pin", new Vector3(centre.x, centre.y + size.y / 2f - 0.02f, -0.006f), Vector3.one * 0.015f, new Color(0.85f, 0.1f, 0.1f), board, false, 0.6f);
        SchoolProps.Write(board, text, centre, 0.045f, SchoolProps.Ink);
    }

    // A steel drinking-water cooler with two taps and a tray underneath
    static void BuildWaterCooler(Transform parent, Vector3 position)
    {
        Shapes.Part(PrimitiveType.Cube, "Water Cooler", position + new Vector3(0f, 0.65f, 0f), new Vector3(0.7f, 1.3f, 0.5f), Steel, parent, true, 0.75f);
        Shapes.Part(PrimitiveType.Cube, "Cooler Grill", position + new Vector3(0.351f, 0.35f, 0f), new Vector3(0.005f, 0.4f, 0.35f), GrillGrey, parent, false);
        for (int i = -1; i <= 1; i += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Tap", position + new Vector3(0.38f, 1.0f, i * 0.12f), new Vector3(0.03f, 0.04f, 0.03f), Steel * 1.1f, new Vector3(0f, 0f, 90f), parent, false, 0.9f);
            Shapes.Part(PrimitiveType.Cylinder, "Tap Spout", position + new Vector3(0.42f, 0.97f, i * 0.12f), new Vector3(0.02f, 0.03f, 0.02f), Steel * 1.1f, parent, false, 0.9f);
        }
        Shapes.Part(PrimitiveType.Cube, "Drip Tray", position + new Vector3(0.4f, 0.75f, 0f), new Vector3(0.12f, 0.03f, 0.45f), Steel * 0.9f, parent, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Sign", position + new Vector3(0.352f, 1.2f, 0f), new Vector3(0.005f, 0.08f, 0.3f), SignBlue, parent, false);
    }

    // A long wooden bench with metal legs, against the wall, facing the playground
    static void VerandaBench(Transform parent, Vector3 position)
    {
        Shapes.Part(PrimitiveType.Cube, "Bench Seat", position + new Vector3(0f, 0.44f, 0f), new Vector3(1.5f, 0.05f, 0.38f), BenchWood, parent, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Bench Back", position + new Vector3(0f, 0.75f, 0.17f), new Vector3(1.5f, 0.3f, 0.04f), BenchWood, parent, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Bench Leg", position + new Vector3(side * 0.65f, 0.22f, 0f), new Vector3(0.05f, 0.44f, 0.34f), GrillGrey, parent, false, 0.5f);
    }

    // A big terracotta flower pot with a leafy plant and a few flowers
    static Transform FlowerPot(Transform parent, Vector3 position, float size)
    {
        Transform pot = new GameObject("Flower Pot").transform;
        pot.SetParent(parent, false);
        pot.localPosition = position;
        pot.localScale = Vector3.one * size;
        Color clay = new Color(0.72f, 0.36f, 0.22f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot", new Vector3(0f, 0.2f, 0f), new Vector3(0.42f, 0.2f, 0.42f), clay, pot, true, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot Rim", new Vector3(0f, 0.4f, 0f), new Vector3(0.48f, 0.03f, 0.48f), clay * 0.9f, pot, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Soil", new Vector3(0f, 0.41f, 0f), new Vector3(0.4f, 0.01f, 0.4f), new Color(0.25f, 0.17f, 0.1f), pot, false);
        for (int i = 0; i < 7; i++)
        {
            float angle = i * 51f * Mathf.Deg2Rad;
            Vector3 leaf = new Vector3(Mathf.Cos(angle) * 0.12f, 0.55f + (i % 3) * 0.07f, Mathf.Sin(angle) * 0.12f);
            Shapes.Part(PrimitiveType.Sphere, "Leaves", leaf, new Vector3(0.22f, 0.18f, 0.22f), Leaves * (0.85f + 0.05f * (i % 4)), pot, false, 0.15f);
        }
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Flower", new Vector3(Mathf.Cos(i * 1.6f) * 0.14f, 0.72f, Mathf.Sin(i * 1.6f) * 0.14f), Vector3.one * 0.07f, new Color(0.95f, 0.3f, 0.45f), pot, false, 0.3f);
        return pot;
    }

    // A round dustbin with a lid
    static void Dustbin(Transform parent, Vector3 position, Color color)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Dustbin", position + new Vector3(0f, 0.28f, 0f), new Vector3(0.36f, 0.28f, 0.36f), color, parent, true, 0.35f);
        Shapes.Part(PrimitiveType.Cylinder, "Dustbin Lid", position + new Vector3(0f, 0.58f, 0f), new Vector3(0.38f, 0.025f, 0.38f), color * 0.85f, parent, false, 0.35f);
    }

    // ================= Playground =================

    // The football pitch with goals, a slide, a see-saw, the flag pole, trees with benches under them
    static void BuildPlayground()
    {
        Transform ground = new GameObject("Playground").transform;

        // Football pitch marked in white chalk, with a goal at each end
        const float PitchMinX = -11.6f, PitchMaxX = -1.8f, PitchMinZ = -11.5f, PitchMaxZ = -3f;
        float midZ = (PitchMinZ + PitchMaxZ) / 2f;
        ChalkStrip(ground, new Vector3(PitchMinX, 0f, PitchMinZ), new Vector3(PitchMaxX, 0f, PitchMinZ));
        ChalkStrip(ground, new Vector3(PitchMinX, 0f, PitchMaxZ), new Vector3(PitchMaxX, 0f, PitchMaxZ));
        ChalkStrip(ground, new Vector3(PitchMinX, 0f, PitchMinZ), new Vector3(PitchMinX, 0f, PitchMaxZ));
        ChalkStrip(ground, new Vector3(PitchMaxX, 0f, PitchMinZ), new Vector3(PitchMaxX, 0f, PitchMaxZ));
        float midX = (PitchMinX + PitchMaxX) / 2f;
        ChalkStrip(ground, new Vector3(midX, 0f, PitchMinZ), new Vector3(midX, 0f, PitchMaxZ));
        for (int i = 0; i < 18; i++)
        {
            float a1 = i * 20f * Mathf.Deg2Rad, a2 = (i + 1) * 20f * Mathf.Deg2Rad;
            ChalkStrip(ground, new Vector3(midX + Mathf.Cos(a1) * 1.3f, 0f, midZ + Mathf.Sin(a1) * 1.3f), new Vector3(midX + Mathf.Cos(a2) * 1.3f, 0f, midZ + Mathf.Sin(a2) * 1.3f));
        }
        FootballGoal(ground, new Vector3(PitchMinX, 0f, midZ), 1f);
        FootballGoal(ground, new Vector3(PitchMaxX, 0f, midZ), -1f);

        // The flag pole in front of the school, with the blue school flag and its yellow sun
        Vector3 pole = new Vector3(2f, 0f, -2.2f);
        Shapes.Part(PrimitiveType.Cube, "Flag Platform", pole + new Vector3(0f, 0.1f, 0f), new Vector3(1.2f, 0.2f, 1.2f), Plinth * 1.25f, ground, true, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Flag Pole", pole + new Vector3(0f, 3.2f, 0f), new Vector3(0.07f, 3f, 0.07f), Steel, ground, true, 0.8f);
        Shapes.Part(PrimitiveType.Sphere, "Pole Top", pole + new Vector3(0f, 6.22f, 0f), Vector3.one * 0.12f, Brass, ground, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "School Flag", pole + new Vector3(0.48f, 5.75f, 0f), new Vector3(0.9f, 0.6f, 0.01f), SignBlue, ground, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Flag Sun", pole + new Vector3(0.48f, 5.75f, -0.008f), new Vector3(0.28f, 0.002f, 0.28f), new Color(1f, 0.82f, 0.2f), new Vector3(90f, 0f, 0f), ground, false, 0.3f);

        BuildSlide(ground, new Vector3(8.5f, 0f, -6.5f));
        BuildSeeSaw(ground, new Vector3(5f, 0f, -9f));

        // Shady trees round the playground, with benches under two of them
        BuildTree(ground, new Vector3(12f, 0f, -6.5f), 1.15f);
        BuildTree(ground, new Vector3(12f, 0f, -2.2f), 0.95f);
        BuildTree(ground, new Vector3(-12.1f, 0f, -1.6f), 1.0f);
        BuildTree(ground, new Vector3(-12.1f, 0f, -12.8f), 1.1f);
        BuildTree(ground, new Vector3(1.5f, 0f, -13f), 1.05f);
        BuildTree(ground, new Vector3(5.2f, 0f, -12.9f), 0.9f);
        PlaygroundBenchAt(ground, PlaygroundBench, -90f);
        PlaygroundBenchAt(ground, new Vector3(1.5f, 0f, -12f), 0f);
    }

    // A white chalk line on the playground
    static void ChalkStrip(Transform parent, Vector3 a, Vector3 b)
    {
        Vector3 along = b - a;
        Shapes.Part(PrimitiveType.Cube, "Pitch Line", (a + b) / 2f + Vector3.up * 0.004f, new Vector3(0.08f, 0.004f, along.magnitude), ChalkLine,
            Quaternion.LookRotation(along).eulerAngles, parent, false, 0.05f);
    }

    // A small football goal: two white posts, a crossbar and a net. facing = +1 opens to the east, -1 to the west.
    static void FootballGoal(Transform parent, Vector3 centre, float facing)
    {
        const float Width = 2.4f, Height = 1.6f, Depth = 0.8f;
        Color netColor = new Color(0.85f, 0.85f, 0.85f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Goal Post", centre + new Vector3(0f, Height / 2f, side * Width / 2f), new Vector3(0.08f, Height / 2f, 0.08f), Color.white, parent, true, 0.6f);
            Shapes.Part(PrimitiveType.Cube, "Net Side", centre + new Vector3(-facing * Depth / 2f, Height / 2f, side * Width / 2f), new Vector3(Depth, Height, 0.01f), netColor * 0.8f, parent, false);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Crossbar", centre + new Vector3(0f, Height, 0f), new Vector3(0.08f, Width / 2f, 0.08f), Color.white, new Vector3(90f, 0f, 0f), parent, false, 0.6f);
        // The net at the back: a grid of thin strings
        float backX = centre.x - facing * Depth;
        for (float z = -Width / 2f; z <= Width / 2f + 0.01f; z += 0.2f)
            Shapes.Part(PrimitiveType.Cube, "Net String", new Vector3(backX, Height / 2f, centre.z + z), new Vector3(0.01f, Height, 0.01f), netColor, parent, false);
        for (float y = 0.1f; y <= Height; y += 0.2f)
            Shapes.Part(PrimitiveType.Cube, "Net String", new Vector3(backX, y, centre.z), new Vector3(0.01f, 0.01f, Width), netColor, parent, false);
        Shapes.Part(PrimitiveType.Cube, "Net Top", centre + new Vector3(-facing * Depth / 2f, Height, 0f), new Vector3(Depth, 0.01f, Width), netColor * 0.8f, parent, false);
    }

    // A red-and-yellow playground slide with a ladder
    static void BuildSlide(Transform parent, Vector3 position)
    {
        Color red = new Color(0.85f, 0.15f, 0.12f), yellow = new Color(1f, 0.8f, 0.15f);
        const float TopHeight = 1.5f;
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Ladder Rail", position + new Vector3(side * 0.25f, TopHeight / 2f + 0.2f, -0.2f), new Vector3(0.05f, TopHeight / 2f + 0.2f, 0.05f), yellow, new Vector3(-12f, 0f, 0f), parent, true, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Slide Side", position + new Vector3(side * 0.27f, TopHeight / 2f + 0.08f, 1.15f), new Vector3(0.04f, 0.12f, 2.4f), red, new Vector3(32f, 0f, 0f), parent, false, 0.5f);
        }
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Ladder Step", position + new Vector3(0f, 0.25f + i * 0.28f, -0.25f + i * 0.06f), new Vector3(0.04f, 0.25f, 0.04f), yellow, new Vector3(0f, 0f, 90f), parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Slide Top", position + new Vector3(0f, TopHeight, 0f), new Vector3(0.55f, 0.05f, 0.5f), yellow, parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Slide", position + new Vector3(0f, TopHeight / 2f, 1.15f), new Vector3(0.5f, 0.03f, 2.4f), red, new Vector3(32f, 0f, 0f), parent, true, 0.6f);
    }

    // A see-saw: a long plank on a middle stand, with handles at both ends
    static void BuildSeeSaw(Transform parent, Vector3 position)
    {
        Color blue = new Color(0.15f, 0.4f, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "See-saw Stand", position + new Vector3(0f, 0.22f, 0f), new Vector3(0.3f, 0.44f, 0.3f), new Color(0.95f, 0.75f, 0.15f), parent, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "See-saw Plank", position + new Vector3(0f, 0.46f, 0f), new Vector3(3f, 0.06f, 0.28f), blue, new Vector3(0f, 0f, 9f), parent, true, 0.4f);
        for (int side = -1; side <= 1; side += 2)
        {
            float height = 0.46f + side * 1.3f * Mathf.Tan(9f * Mathf.Deg2Rad);
            Shapes.Part(PrimitiveType.Cylinder, "See-saw Handle", position + new Vector3(side * 1.3f, height + 0.15f, 0f), new Vector3(0.04f, 0.12f, 0.04f), Steel, parent, false, 0.8f);
        }
    }

    // A shady tree: a thick trunk, a few branches and a big round crown of leaves (like a neem tree)
    static void BuildTree(Transform parent, Vector3 position, float size)
    {
        Transform tree = new GameObject("Tree").transform;
        tree.SetParent(parent, false);
        tree.localPosition = position;
        tree.localScale = Vector3.one * size;
        Shapes.Part(PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 1.3f, 0f), new Vector3(0.35f, 1.3f, 0.35f), Bark, tree, true, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Tree Ring", new Vector3(0f, 0.12f, 0f), new Vector3(1.1f, 0.12f, 1.1f), Plinth * 1.3f, tree, true, 0.1f); // a round seat-wall round the trunk
        for (int i = 0; i < 3; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * 120f + 20f, 0f) * Vector3.forward;
            Shapes.Part(PrimitiveType.Cylinder, "Branch", new Vector3(0f, 2.6f, 0f) + dir * 0.45f, new Vector3(0.14f, 0.6f, 0.14f), Bark, Quaternion.FromToRotation(Vector3.up, dir + Vector3.up).eulerAngles, tree, false);
        }
        for (int i = 0; i < 9; i++)
        {
            Vector3 spot = new Vector3(Rand(-1.3f, 1.3f), Rand(3.1f, 4.2f), Rand(-1.3f, 1.3f));
            Color leaf = Leaves * Rand(0.8f, 1.15f);
            leaf.a = 1f;
            Shapes.Part(PrimitiveType.Sphere, "Leaves", spot, new Vector3(Rand(1.4f, 2.1f), Rand(1.0f, 1.5f), Rand(1.4f, 2.1f)), leaf, tree, false, 0.1f);
        }
    }

    // A park bench with a back rest. yaw = which way someone sitting on it faces.
    static void PlaygroundBenchAt(Transform parent, Vector3 position, float yaw)
    {
        Transform bench = new GameObject("Playground Bench").transform;
        bench.SetParent(parent, false);
        bench.localPosition = position;
        bench.localRotation = Quaternion.Euler(0f, yaw, 0f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Seat Slat", new Vector3(0f, 0.45f, -0.12f + i * 0.12f), new Vector3(1.6f, 0.04f, 0.1f), BenchWood, bench, i == 1, 0.3f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Back Slat", new Vector3(0f, 0.65f + i * 0.15f, -0.2f), new Vector3(1.6f, 0.08f, 0.03f), BenchWood, new Vector3(-10f, 0f, 0f), bench, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Bench Leg", new Vector3(side * 0.7f, 0.22f, 0f), new Vector3(0.05f, 0.45f, 0.4f), GrillGrey, bench, false, 0.5f);
    }

    // ================= Boundary wall and gate =================

    // A cream boundary wall with a maroon top round the playground, pillars every 3 m, and the iron main gate
    static void BuildBoundaryAndGate()
    {
        Transform walls = new GameObject("Boundary Wall").transform;
        BoundaryWall(walls, new Vector3(MinX, 0f, PlaygroundSouthZ), new Vector3(GateMinX, 0f, PlaygroundSouthZ));
        BoundaryWall(walls, new Vector3(GateMaxX, 0f, PlaygroundSouthZ), new Vector3(MaxX, 0f, PlaygroundSouthZ));
        BoundaryWall(walls, new Vector3(MinX, 0f, PlaygroundSouthZ), new Vector3(MinX, 0f, VerandaFrontZ));
        BoundaryWall(walls, new Vector3(MaxX, 0f, PlaygroundSouthZ), new Vector3(MaxX, 0f, VerandaFrontZ));

        // Gate pillars with lamps on top
        for (int side = 0; side < 2; side++)
        {
            float x = side == 0 ? GateMinX : GateMaxX;
            Shapes.Part(PrimitiveType.Cube, "Gate Pillar", new Vector3(x, 1.25f, PlaygroundSouthZ), new Vector3(0.5f, 2.5f, 0.5f), OuterWall, walls, true, 0.1f);
            Shapes.Part(PrimitiveType.Cube, "Gate Pillar Top", new Vector3(x, 2.55f, PlaygroundSouthZ), new Vector3(0.6f, 0.1f, 0.6f), Maroon, walls, false);
            GameObject lamp = Shapes.Part(PrimitiveType.Sphere, "Gate Lamp", new Vector3(x, 2.75f, PlaygroundSouthZ), Vector3.one * 0.28f, new Color(1f, 0.97f, 0.88f), walls, false, 0.6f);
            Shapes.Glow(lamp, new Color(0.25f, 0.24f, 0.2f));
        }

        // Two iron gate leaves (closed), with upright bars and spikes on top
        float leafWidth = (GateMaxX - GateMinX) / 2f - 0.25f;
        for (int leaf = 0; leaf < 2; leaf++)
        {
            float startX = leaf == 0 ? GateMinX + 0.25f : GateMaxX - 0.25f - leafWidth;
            for (int r = 0; r < 3; r++)
                Shapes.Part(PrimitiveType.Cube, "Gate Rail", new Vector3(startX + leafWidth / 2f, 0.2f + r * 0.8f, PlaygroundSouthZ), new Vector3(leafWidth, 0.06f, 0.05f), GrillGrey, walls, false, 0.5f);
            for (float x = startX + 0.06f; x < startX + leafWidth; x += 0.14f)
            {
                Shapes.Part(PrimitiveType.Cylinder, "Gate Bar", new Vector3(x, 1.0f, PlaygroundSouthZ), new Vector3(0.025f, 0.95f, 0.025f), GrillGrey, walls, false, 0.5f);
                Shapes.Part(PrimitiveType.Cube, "Gate Spike", new Vector3(x, 2.0f, PlaygroundSouthZ), new Vector3(0.04f, 0.04f, 0.04f), GrillGrey, new Vector3(0f, 0f, 45f), walls, false, 0.5f);
            }
        }
        Shapes.Part(PrimitiveType.Cube, "Gate Blocker", new Vector3((GateMinX + GateMaxX) / 2f, 1.2f, PlaygroundSouthZ), new Vector3(GateMaxX - GateMinX, 2.4f, 0.1f), Color.clear, walls).GetComponent<Renderer>().enabled = false;

        // The school's name on the gate arch
        Shapes.Part(PrimitiveType.Cube, "Gate Arch", new Vector3((GateMinX + GateMaxX) / 2f, 2.95f, PlaygroundSouthZ), new Vector3(GateMaxX - GateMinX + 0.5f, 0.4f, 0.12f), SignBlue, walls, false, 0.3f);
        Transform arch = SchoolProps.OnSurface(walls, "Gate Arch Words", new Vector3((GateMinX + GateMaxX) / 2f, 2.95f, PlaygroundSouthZ + 0.065f), Vector3.forward);
        SchoolProps.Write(arch, "SUNRISE PUBLIC SCHOOL", Vector2.zero, 0.2f, Color.white);
    }

    // One straight stretch of boundary wall from a to b, with pillars every 3 m and a maroon top
    static void BoundaryWall(Transform parent, Vector3 a, Vector3 b)
    {
        Vector3 along = b - a;
        float length = along.magnitude;
        Vector3 middle = (a + b) / 2f;
        bool runsAlongX = Mathf.Abs(along.x) > Mathf.Abs(along.z);
        Vector3 size = runsAlongX ? new Vector3(length, BoundaryWallHeight, 0.25f) : new Vector3(0.25f, BoundaryWallHeight, length);
        Shapes.Part(PrimitiveType.Cube, "Boundary Wall", middle + Vector3.up * BoundaryWallHeight / 2f, size, OuterWall, parent, true, 0.05f);
        Vector3 topSize = runsAlongX ? new Vector3(length, 0.08f, 0.32f) : new Vector3(0.32f, 0.08f, length);
        Shapes.Part(PrimitiveType.Cube, "Wall Top", middle + Vector3.up * (BoundaryWallHeight + 0.04f), topSize, Maroon, parent, false);
        int pillars = Mathf.Max(1, Mathf.RoundToInt(length / 3f));
        for (int i = 0; i <= pillars; i++)
            Shapes.Part(PrimitiveType.Cube, "Wall Pillar", a + along * (i / (float)pillars) + Vector3.up * (BoundaryWallHeight / 2f + 0.05f), new Vector3(0.35f, BoundaryWallHeight + 0.1f, 0.35f), OuterWall * 0.95f, parent, false, 0.05f);
    }

    // ================= Gopal's watchman cabin =================

    // A small room by the gate: door facing the gate, a big window looking over the playground,
    // and inside a table with his register, a chair, the Lost & Found box and a coat hook.
    static void BuildWatchmanCabin()
    {
        Transform cabin = new GameObject("Watchman Cabin").transform;
        Color cabinWall = new Color(0.85f, 0.8f, 0.68f);
        float midX = (CabinMinX + CabinMaxX) / 2f, midZ = (CabinMinZ + CabinMaxZ) / 2f;
        float sizeX = CabinMaxX - CabinMinX, sizeZ = CabinMaxZ - CabinMinZ;
        const float T = 0.15f; // wall thickness

        Shapes.Part(PrimitiveType.Cube, "Cabin Floor", new Vector3(midX, 0.01f, midZ), new Vector3(sizeX, 0.02f, sizeZ), new Color(0.6f, 0.58f, 0.55f), cabin, false, 0.2f);

        // North wall with a wide window (no glass, just grill bars) looking over the playground
        float windowLeft = midX - 0.7f, windowRight = midX + 0.7f;
        CabinWallBlock(cabin, new Vector3((CabinMinX + windowLeft) / 2f, CabinHeight / 2f, CabinMaxZ), new Vector3(windowLeft - CabinMinX, CabinHeight, T), cabinWall);
        CabinWallBlock(cabin, new Vector3((windowRight + CabinMaxX) / 2f, CabinHeight / 2f, CabinMaxZ), new Vector3(CabinMaxX - windowRight, CabinHeight, T), cabinWall);
        CabinWallBlock(cabin, new Vector3(midX, 0.45f, CabinMaxZ), new Vector3(1.4f, 0.9f, T), cabinWall);
        CabinWallBlock(cabin, new Vector3(midX, 2.2f, CabinMaxZ), new Vector3(1.4f, 0.6f, T), cabinWall);
        for (int i = 1; i < 10; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Grill Bar", new Vector3(windowLeft + i * 0.14f, 1.4f, CabinMaxZ), new Vector3(0.016f, 0.5f, 0.016f), GrillGrey, cabin, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Window Blocker", new Vector3(midX, 1.4f, CabinMaxZ), new Vector3(1.4f, 1f, 0.05f), Color.clear, cabin).GetComponent<Renderer>().enabled = false;

        // West wall with the door (facing the gate), east wall against the boundary wall, south wall
        float doorLow = CabinDoorZ - 0.45f, doorHigh = CabinDoorZ + 0.45f;
        CabinWallBlock(cabin, new Vector3(CabinMinX, CabinHeight / 2f, (CabinMinZ + doorLow) / 2f), new Vector3(T, CabinHeight, doorLow - CabinMinZ), cabinWall);
        CabinWallBlock(cabin, new Vector3(CabinMinX, CabinHeight / 2f, (doorHigh + CabinMaxZ) / 2f), new Vector3(T, CabinHeight, CabinMaxZ - doorHigh), cabinWall);
        CabinWallBlock(cabin, new Vector3(CabinMinX, 2.25f, CabinDoorZ), new Vector3(T, 0.5f, 0.9f), cabinWall);
        CabinWallBlock(cabin, new Vector3(CabinMaxX, CabinHeight / 2f, midZ), new Vector3(T, CabinHeight, sizeZ), cabinWall);
        CabinWallBlock(cabin, new Vector3(midX, CabinHeight / 2f, CabinMinZ), new Vector3(sizeX, CabinHeight, T), cabinWall);

        // Flat roof that sticks out a little, and a sign over the door
        Shapes.Part(PrimitiveType.Cube, "Cabin Roof", new Vector3(midX - 0.1f, CabinHeight + 0.06f, midZ + 0.1f), new Vector3(sizeX + 0.5f, 0.12f, sizeZ + 0.5f), Maroon, cabin, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Cabin Sign", new Vector3(CabinMinX - 0.09f, 2.25f, CabinDoorZ), new Vector3(0.02f, 0.22f, 0.8f), SignBlue, cabin, false, 0.3f);
        Transform sign = SchoolProps.OnSurface(cabin, "Cabin Sign Words", new Vector3(CabinMinX - 0.1f, 2.25f, CabinDoorZ), Vector3.left);
        SchoolProps.Write(sign, "WATCHMAN", Vector2.zero, 0.13f, Color.white);

        // Inside: table under the window, a chair, a coat hook with Gopal's jacket, a calendar and a small lamp
        Vector3 table = new Vector3(CabinTableTop.x, 0f, CabinTableTop.z);
        Shapes.Part(PrimitiveType.Cube, "Cabin Table Top", table + new Vector3(0f, CabinTableTop.y - 0.02f, 0f), new Vector3(1.2f, 0.04f, 0.5f), BenchWood, cabin, true, 0.3f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", table + new Vector3(x * 0.55f, (CabinTableTop.y - 0.04f) / 2f, z * 0.2f), new Vector3(0.04f, CabinTableTop.y - 0.04f, 0.04f), BenchWood * 0.85f, cabin, false);
        SchoolProps.Chair(cabin, table + new Vector3(0f, 0f, -0.65f), 0f, BenchWood);
        Shapes.Part(PrimitiveType.Cube, "Coat Hook", new Vector3(CabinMaxX - 0.09f, 1.7f, -12.9f), new Vector3(0.03f, 0.03f, 0.08f), Brass, cabin, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Hanging Jacket", new Vector3(CabinMaxX - 0.12f, 1.3f, -12.9f), new Vector3(0.06f, 0.75f, 0.42f), new Color(0.3f, 0.32f, 0.22f), cabin, false, 0.1f);
        Transform calendar = SchoolProps.OnSurface(cabin, "Calendar", new Vector3(CabinMinX + 0.085f, 1.6f, -13.3f), Vector3.right);
        Shapes.Part(PrimitiveType.Cube, "Calendar Page", new Vector3(0f, 0f, -0.002f), new Vector3(0.35f, 0.45f, 0.004f), Color.white, calendar, false);
        SchoolProps.Write(calendar, "JULY", new Vector2(0f, 0.15f), 0.07f, new Color(0.8f, 0.1f, 0.1f));
        for (int row = 0; row < 4; row++)
            SchoolProps.Line(calendar, new Vector2(-0.15f, 0.05f - row * 0.07f), new Vector2(0.15f, 0.05f - row * 0.07f), 0.004f, SchoolProps.PencilGrey);

        RoomLight(cabin, new Vector3(midX, 2.2f, midZ), 4f, 0.5f);
        BuildLostAndFoundBox(cabin, new Vector3(12.25f, 0.02f, -13.35f));
    }

    // One solid block of the cabin's walls
    static void CabinWallBlock(Transform parent, Vector3 centre, Vector3 size, Color color)
    {
        if (size.x <= 0.001f || size.z <= 0.001f || size.y <= 0.001f) return;
        Shapes.Part(PrimitiveType.Cube, "Cabin Wall", centre, size, color, parent, true, 0.05f);
    }

    // A cardboard box labelled "LOST & FOUND", with forgotten things inside: a water bottle, a jumper, one shoe
    static void BuildLostAndFoundBox(Transform parent, Vector3 position)
    {
        Color cardboard = new Color(0.72f, 0.56f, 0.36f);
        Shapes.Part(PrimitiveType.Cube, "Box Bottom", position + new Vector3(0f, 0.005f, 0f), new Vector3(0.55f, 0.01f, 0.4f), cardboard * 0.9f, parent, false);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Box Side", position + new Vector3(side * 0.27f, 0.17f, 0f), new Vector3(0.01f, 0.34f, 0.4f), cardboard, parent, false);
            Shapes.Part(PrimitiveType.Cube, "Box Side", position + new Vector3(0f, 0.17f, side * 0.195f), new Vector3(0.55f, 0.34f, 0.01f), cardboard, parent, false);
        }
        Shapes.Part(PrimitiveType.Cube, "Box Flap", position + new Vector3(0f, 0.42f, 0.24f), new Vector3(0.55f, 0.01f, 0.18f), cardboard, new Vector3(-55f, 0f, 0f), parent, false);
        Transform label = SchoolProps.OnSurface(parent, "Lost and Found Label", position + new Vector3(0f, 0.2f, 0.2f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Label Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.42f, 0.13f, 0.002f), Color.white, label, false);
        SchoolProps.Write(label, "LOST & FOUND", Vector2.zero, 0.06f, new Color(0.8f, 0.1f, 0.1f));

        // Forgotten things inside the box
        Shapes.Part(PrimitiveType.Cylinder, "Water Bottle", position + new Vector3(-0.12f, 0.3f, -0.05f), new Vector3(0.07f, 0.11f, 0.07f), new Color(0.2f, 0.6f, 0.9f), parent, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Folded Jumper", position + new Vector3(0.08f, 0.22f, 0f), new Vector3(0.3f, 0.12f, 0.25f), SchoolPeople.UniformNavy, parent, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Lost Shoe", position + new Vector3(0.12f, 0.31f, -0.08f), new Vector3(0.09f, 0.06f, 0.2f), Color.black, new Vector3(0f, 30f, 10f), parent, false, 0.4f);
    }

    // ================= Beyond the walls =================

    // Trees behind the school and over the boundary wall, a road and houses across it, so the school
    // feels like it is in a real town
    static void BuildBeyondTheWalls()
    {
        Transform beyond = new GameObject("Beyond The Walls").transform;
        for (int i = 0; i < 9; i++)
            BuildTree(beyond, new Vector3(-14f + i * 3.5f + Rand(-0.8f, 0.8f), 0f, RoomBackZ + 2.5f + Rand(0f, 2.5f)), Rand(0.9f, 1.3f));
        for (int i = 0; i < 4; i++)
        {
            BuildTree(beyond, new Vector3(MinX - 3f - Rand(0f, 2f), 0f, -12f + i * 4f), Rand(0.9f, 1.2f));
            BuildTree(beyond, new Vector3(MaxX + 3f + Rand(0f, 2f), 0f, -12f + i * 4f), Rand(0.9f, 1.2f));
        }

        // A road outside the gate, with a footpath and a row of houses on the other side
        Shapes.Part(PrimitiveType.Cube, "Road", new Vector3(0f, 0.005f, PlaygroundSouthZ - 5f), new Vector3(80f, 0.01f, 6f), new Color(0.3f, 0.3f, 0.32f), beyond, false, 0.1f);
        for (float x = -38f; x < 40f; x += 4f)
            Shapes.Part(PrimitiveType.Cube, "Road Line", new Vector3(x, 0.012f, PlaygroundSouthZ - 5f), new Vector3(2f, 0.003f, 0.12f), Color.white, beyond, false);
        Shapes.Part(PrimitiveType.Cube, "Footpath", new Vector3(0f, 0.06f, PlaygroundSouthZ - 1.2f), new Vector3(80f, 0.12f, 1.8f), new Color(0.62f, 0.6f, 0.56f), beyond, false, 0.1f);
        Color[] houseColors = { new Color(0.95f, 0.8f, 0.5f), new Color(0.75f, 0.85f, 0.9f), new Color(0.95f, 0.65f, 0.55f), new Color(0.85f, 0.9f, 0.7f) };
        for (int i = 0; i < 10; i++)
        {
            float width = Rand(5f, 7f), height = Rand(4f, 8f);
            Vector3 house = new Vector3(-30f + i * 6.8f, height / 2f, PlaygroundSouthZ - 12f - Rand(0f, 2f));
            Shapes.Part(PrimitiveType.Cube, "House", house, new Vector3(width, height, 5f), houseColors[i % houseColors.Length], beyond, false, 0.05f);
            for (int w = 0; w < 2; w++)
                Shapes.Part(PrimitiveType.Cube, "House Window", house + new Vector3(-1.2f + w * 2.4f, height / 2f - 1.5f, 2.51f), new Vector3(1f, 0.9f, 0.02f), new Color(0.3f, 0.4f, 0.5f), beyond, false, 0.9f);
        }
    }
}
