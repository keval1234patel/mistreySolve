using UnityEngine;
using UnityEngine.Rendering;

// PartyBuilder creates the family's house, decorated for Meera's birthday party, in the early evening.
// Every "Mystery at the Birthday Party" puzzle happens here. Positions are in metres; X = east, Z = north.
//   Inside (z 0 to 9): the living room (west) and the dining room (east), joined by a wide archway.
//     Living room: sofa, coffee table, the musical-chairs game, TV and music speaker, the magician's corner
//     Dining room: the party table with name cards, the cake table, the presents table, the freezer, a sideboard
//   Outside (south): the porch with the front door, the front garden, the path and the front gate
// Balloons, bunting, a "HAPPY BIRTHDAY MEERA" banner and twinkling fairy lights everywhere.
// The light: a warm sunset outside, cosy lamps and fairy lights inside.
// This file builds the house and the garden; PartyRooms.cs fills the rooms.
public static partial class PartyBuilder
{
    // ---------- Sizes ----------
    public const float FloorY = 0.1f;          // top of the house floor (one small step up from the garden)
    public const float RoomHeight = 3f;
    const float WallThickness = 0.2f;
    public const float MinX = -7f, MaxX = 7f;  // west and east walls
    public const float FrontZ = 0f;            // the front wall (with the front door)
    public const float BackZ = 9f;             // the back wall
    public const float ArchwayX = 1f;          // the wall between the living room and the dining room...
    const float ArchMinZ = 2.5f, ArchMaxZ = 6.5f, ArchTop = 2.5f; // ...with a wide archway in it
    public const float FrontDoorX = -4f;
    const float DoorWidth = 1.1f, DoorHeight = 2.2f;
    const float WindowSill = 0.9f, WindowTop = 2.3f;

    // The front garden and the gate
    public const float GardenFrontZ = -9f;     // the low front wall, with the gate in it
    public const float GateX = FrontDoorX;
    const float GateWidth = 1.5f, GardenWallHeight = 1.1f;

    // ---------- Colours ----------
    static readonly Color WallPaint = new Color(0.96f, 0.88f, 0.76f);     // warm cream walls
    static readonly Color OutsideWall = new Color(0.93f, 0.85f, 0.72f);
    static readonly Color TrimWhite = new Color(0.96f, 0.96f, 0.94f);
    static readonly Color FloorWood = new Color(0.62f, 0.44f, 0.28f);
    static readonly Color Grass = new Color(0.36f, 0.55f, 0.24f);
    static readonly Color PathStone = new Color(0.7f, 0.67f, 0.62f);
    static readonly Color RoofRed = new Color(0.55f, 0.24f, 0.18f);
    static readonly Color GlassBlue = new Color(0.65f, 0.78f, 0.9f);
    static readonly Color Leaves = new Color(0.22f, 0.45f, 0.2f);
    static readonly Color Bark = new Color(0.38f, 0.28f, 0.2f);
    static readonly Color GateIron = new Color(0.15f, 0.17f, 0.18f);
    static readonly Color WarmLamp = new Color(1f, 0.84f, 0.62f);

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 InsideFrontDoor = new Vector3(FrontDoorX, FloorY, 1.0f); // default player start
    public static readonly Vector3 GardenStart = new Vector3(FrontDoorX + 0.6f, 0f, -6.5f);   // in the front garden, near the gate
    public static readonly Vector3 PorchBenchSeat = new Vector3(-5.4f, FloorY + 0.45f, -0.45f);
    public static readonly Vector3 BigPotSpot = new Vector3(-1.4f, 0f, -1.9f);               // the big flower pot by the porch

    // ---------- Things a puzzle can change (filled in every time the house is built) ----------
    public static Transform GateLeaf { get; private set; }      // the front gate (turn it to open it)
    public static GameObject GateBlocker { get; private set; }  // the invisible wall in the gate (removed when it is open)

    // Open the front gate by this many degrees (0 = shut)
    public static void OpenGate(float degrees)
    {
        GateLeaf.localRotation = Quaternion.Euler(0f, -degrees, 0f);
        GateBlocker.SetActive(degrees < 1f);
    }

    // Random numbers with a fixed start, so the house looks the same every time
    static System.Random random;
    static float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Build the house, the garden and the puzzle's four people, then let the puzzle add its clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        random = new System.Random(18); // Meera's party, the same every time
        PartyPuzzle partyPuzzle = (PartyPuzzle)puzzle;

        BuildSkyAndLight();
        BuildGround();
        BuildHouse();
        BuildPorch();
        BuildFrontGarden();
        BuildLivingRoom();
        BuildDiningRoom();
        BuildDecorations();
        BuildNeighbourhood();

        PuzzleScene scene = partyPuzzle.PlaceCastAndPlayer(game, PartyPeople.Build);
        UseSkyOnCamera(game.Player);
        puzzle.Build(scene);
    }

    // ================= Sky and light =================

    // Early evening: a low, golden sun and a sunset sky outside; warm lamps and fairy lights inside
    static void BuildSkyAndLight()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.48f, 0.56f);
        RenderSettings.ambientEquatorColor = new Color(0.52f, 0.44f, 0.38f);
        RenderSettings.ambientGroundColor = new Color(0.3f, 0.25f, 0.2f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.007f;
        RenderSettings.fogColor = new Color(0.8f, 0.65f, 0.58f);

        // The evening sun: low in the west, golden, with long soft shadows
        Light sun = new GameObject("Evening Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 0.75f;
        sun.color = new Color(1f, 0.74f, 0.5f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.7f;
        sun.transform.rotation = Quaternion.Euler(14f, 75f, 0f);
        QualitySettings.shadowDistance = 35f;
        RenderSettings.sun = sun;

        // A sunset sky (the procedural sky turns orange because the sun is low)
        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material sky = new Material(skyShader);
            sky.SetFloat("_SunSize", 0.05f);
            sky.SetFloat("_AtmosphereThickness", 1.25f);
            sky.SetColor("_SkyTint", new Color(0.5f, 0.55f, 0.75f));
            sky.SetColor("_GroundColor", new Color(0.4f, 0.36f, 0.34f));
            sky.SetFloat("_Exposure", 1.2f);
            RenderSettings.skybox = sky;
        }
    }

    // Use the sky on the player's camera (or a sunset colour if the sky could not be made)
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
            cam.backgroundColor = new Color(0.95f, 0.7f, 0.5f);
        }
    }

    // A warm lamp (no shadows, so it is cheap), with a round glowing ceiling light above it
    static void Lamp(Transform parent, Vector3 position, float range, float intensity, bool ceilingLight)
    {
        Light lamp = new GameObject("Lamp Light").AddComponent<Light>();
        lamp.transform.SetParent(parent, false);
        lamp.transform.localPosition = position;
        lamp.type = LightType.Point;
        lamp.range = range;
        lamp.intensity = intensity;
        lamp.color = WarmLamp;
        lamp.shadows = LightShadows.None;
        if (!ceilingLight) return;
        Vector3 fitting = new Vector3(position.x, FloorY + RoomHeight - 0.06f, position.z);
        GameObject glow = Shapes.Part(PrimitiveType.Sphere, "Ceiling Light", fitting, new Vector3(0.45f, 0.12f, 0.45f), new Color(1f, 0.95f, 0.85f), parent, false);
        Shapes.Glow(glow, new Color(0.9f, 0.78f, 0.6f));
    }

    // ================= Ground =================

    // Grass everywhere (the walking surface), the stone path from the gate to the porch
    static void BuildGround()
    {
        Shapes.Part(PrimitiveType.Cube, "Ground", new Vector3(0f, -0.06f, 0f), new Vector3(120f, 0.1f, 120f), Grass);
        Transform path = new GameObject("Garden Path").transform;
        for (float z = GardenFrontZ + 0.35f; z < -2.7f; z += 0.62f)
        {
            Color stone = PathStone * Rand(0.9f, 1.06f);
            stone.a = 1f;
            Shapes.Part(PrimitiveType.Cube, "Path Slab", new Vector3(FrontDoorX + Rand(-0.04f, 0.04f), 0.012f, z), new Vector3(1.1f, 0.025f, 0.55f), stone, path, false, 0.15f);
        }
    }

    // ================= The house =================

    // One opening in a wall (a door, a window or the archway), measured along the wall
    struct Opening
    {
        public float centre, width, bottom, top;
        public Opening(float centre, float width, float bottom, float top) { this.centre = centre; this.width = width; this.bottom = bottom; this.top = top; }
    }

    // Walls, floor, ceiling, roof, the front door and all the windows
    static void BuildHouse()
    {
        Transform house = new GameObject("House").transform;

        // Wooden floor (with the floor slab under it) and a white ceiling
        float depth = BackZ - FrontZ;
        Shapes.Part(PrimitiveType.Cube, "Floor Slab", new Vector3(0f, FloorY / 2f, depth / 2f), new Vector3(MaxX - MinX, FloorY, depth), new Color(0.5f, 0.48f, 0.45f), house, true);
        Shapes.Part(PrimitiveType.Cube, "Wood Floor", new Vector3(0f, FloorY + 0.002f, depth / 2f), new Vector3(MaxX - MinX - 0.3f, 0.004f, depth - 0.3f), FloorWood, house, false, 0.35f);
        for (float x = MinX + 0.2f; x < MaxX; x += 0.2f) // the gaps between the floorboards
            Shapes.Part(PrimitiveType.Cube, "Floorboard Line", new Vector3(x, FloorY + 0.0045f, depth / 2f), new Vector3(0.006f, 0.001f, depth - 0.3f), FloorWood * 0.75f, house, false);
        Shapes.Part(PrimitiveType.Cube, "Ceiling", new Vector3(0f, FloorY + RoomHeight + 0.05f, depth / 2f), new Vector3(MaxX - MinX, 0.1f, depth), Color.white, house, true, 0.05f);

        // A sloping tiled roof over the house (seen from the garden)
        Shapes.Part(PrimitiveType.Cube, "Roof", new Vector3(0f, FloorY + RoomHeight + 0.75f, depth * 0.25f - 0.4f), new Vector3(MaxX - MinX + 0.6f, 0.12f, depth * 0.62f), RoofRed, new Vector3(-22f, 0f, 0f), house, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Roof", new Vector3(0f, FloorY + RoomHeight + 0.75f, depth * 0.75f + 0.4f), new Vector3(MaxX - MinX + 0.6f, 0.12f, depth * 0.62f), RoofRed, new Vector3(22f, 0f, 0f), house, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Gable Wall", new Vector3(MinX, FloorY + RoomHeight + 0.6f, depth / 2f), new Vector3(WallThickness, 1.2f, depth * 0.9f), OutsideWall, house, false);
        Shapes.Part(PrimitiveType.Cube, "Gable Wall", new Vector3(MaxX, FloorY + RoomHeight + 0.6f, depth / 2f), new Vector3(WallThickness, 1.2f, depth * 0.9f), OutsideWall, house, false);

        // The walls with their openings
        Opening[] front = { Door(FrontDoorX), Window(-1f, 1.8f), Window(4f, 1.8f) };
        Opening[] back = { Window(-4.6f, 1.6f), Window(-0.6f, 1.6f), Window(4.2f, 1.6f) };
        Opening[] east = { Window(4.5f, 1.6f) };
        Opening[] west = { Window(1.9f, 1.4f) };
        WallAlong(house, true, FrontZ, MinX, MaxX, front);
        WallAlong(house, true, BackZ, MinX, MaxX, back);
        WallAlong(house, false, MinX, FrontZ, BackZ, west);
        WallAlong(house, false, MaxX, FrontZ, BackZ, east);
        WallAlong(house, false, ArchwayX, FrontZ, BackZ, new[] { new Opening((ArchMinZ + ArchMaxZ) / 2f, ArchMaxZ - ArchMinZ, 0f, ArchTop) });
        Shapes.Part(PrimitiveType.Cube, "Archway Trim", new Vector3(ArchwayX, FloorY + ArchTop + 0.04f, (ArchMinZ + ArchMaxZ) / 2f), new Vector3(WallThickness + 0.04f, 0.08f, ArchMaxZ - ArchMinZ), TrimWhite, house, false, 0.4f);

        // Skirting boards along the bottom of the walls inside
        Skirting(house, new Vector3(0f, 0f, FrontZ + WallThickness / 2f + 0.01f), new Vector3(MaxX - MinX, 0f, 0f));
        Skirting(house, new Vector3(0f, 0f, BackZ - WallThickness / 2f - 0.01f), new Vector3(MaxX - MinX, 0f, 0f));

        // Door frame and the front door, open into the room
        BuildFrontDoor(house);
        // (the last number says which way is "inside": the front wall's inside is north (+1), the back wall's south (-1)...)
        foreach (Opening o in front) if (o.bottom > 0f) BuildWindow(house, true, FrontZ, o.centre, o.width, 1f);
        foreach (Opening o in back) BuildWindow(house, true, BackZ, o.centre, o.width, -1f);
        BuildWindow(house, false, MaxX, 4.5f, 1.6f, -1f);
        BuildWindow(house, false, MinX, 1.9f, 1.4f, 1f);
    }

    static Opening Door(float centre) => new Opening(centre, DoorWidth, 0f, DoorHeight);
    static Opening Window(float centre, float width) => new Opening(centre, width, WindowSill, WindowTop);

    // A straight wall along X (alongX = true, at z = "at") or along Z (at x = "at"), from u0 to u1, with openings
    static void WallAlong(Transform parent, bool alongX, float at, float u0, float u1, Opening[] openings)
    {
        System.Array.Sort(openings, (a, b) => a.centre.CompareTo(b.centre));
        float u = u0;
        foreach (Opening o in openings)
        {
            float left = o.centre - o.width / 2f, right = o.centre + o.width / 2f;
            WallBlock(parent, alongX, at, u, left - u, 0f, RoomHeight);
            WallBlock(parent, alongX, at, left, o.width, 0f, o.bottom);
            WallBlock(parent, alongX, at, left, o.width, o.top, RoomHeight - o.top);
            u = right;
        }
        WallBlock(parent, alongX, at, u, u1 - u, 0f, RoomHeight);
    }

    // One solid block of wall
    static void WallBlock(Transform parent, bool alongX, float at, float u, float length, float y, float height)
    {
        if (length <= 0.001f || height <= 0.001f) return;
        Vector3 centre = alongX ? new Vector3(u + length / 2f, FloorY + y + height / 2f, at) : new Vector3(at, FloorY + y + height / 2f, u + length / 2f);
        Vector3 size = alongX ? new Vector3(length, height, WallThickness) : new Vector3(WallThickness, height, length);
        Shapes.Part(PrimitiveType.Cube, "Wall", centre, size, WallPaint, parent, true, 0.05f);
    }

    // A white skirting board along the bottom of a wall
    static void Skirting(Transform parent, Vector3 middle, Vector3 length)
    {
        Shapes.Part(PrimitiveType.Cube, "Skirting", middle + new Vector3(0f, FloorY + 0.06f, 0f), new Vector3(Mathf.Max(length.x, 0.02f), 0.12f, Mathf.Max(length.z, 0.02f)), TrimWhite, parent, false, 0.4f);
    }

    // The front door: a white frame, and a wooden door standing open against the inside wall, with a brass handle
    static void BuildFrontDoor(Transform parent)
    {
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Door Frame", new Vector3(FrontDoorX + side * (DoorWidth / 2f + 0.04f), FloorY + DoorHeight / 2f, FrontZ), new Vector3(0.08f, DoorHeight, WallThickness + 0.04f), TrimWhite, parent, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Door Frame", new Vector3(FrontDoorX, FloorY + DoorHeight + 0.04f, FrontZ), new Vector3(DoorWidth + 0.16f, 0.08f, WallThickness + 0.04f), TrimWhite, parent, false, 0.4f);

        Transform door = new GameObject("Front Door").transform;
        door.SetParent(parent, false);
        door.localPosition = new Vector3(FrontDoorX - DoorWidth / 2f, FloorY, FrontZ + WallThickness / 2f);
        door.localRotation = Quaternion.Euler(0f, -95f, 0f); // swung open into the room, against the west side
        Color wood = new Color(0.45f, 0.26f, 0.14f);
        Shapes.Part(PrimitiveType.Cube, "Door Leaf", new Vector3(DoorWidth / 2f, DoorHeight / 2f, 0.03f), new Vector3(DoorWidth - 0.04f, DoorHeight - 0.04f, 0.05f), wood, door, false, 0.35f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Door Panel", new Vector3(DoorWidth / 2f, 0.55f + i * 1.0f, 0.06f), new Vector3(DoorWidth - 0.3f, 0.75f, 0.01f), wood * 0.85f, door, false, 0.35f);
        Shapes.Part(PrimitiveType.Sphere, "Door Knob", new Vector3(DoorWidth - 0.1f, 1.0f, 0.08f), Vector3.one * 0.06f, new Color(0.85f, 0.68f, 0.3f), door, false, 0.9f);
    }

    // A window: white frame, see-through glass, a sill, and a curtain on each side (inside).
    // inside = which way is inside the house from the wall (+1 or -1 along the wall's normal).
    static void BuildWindow(Transform parent, bool alongX, float at, float centre, float width, float inside)
    {
        float height = WindowTop - WindowSill;
        float midY = FloorY + WindowSill + height / 2f;
        Vector3 Spot(float u, float y, float outOfWall) => alongX ? new Vector3(u, y, at + outOfWall) : new Vector3(at + outOfWall, y, u);
        Vector3 Size(float along, float h, float thick) => alongX ? new Vector3(along, h, thick) : new Vector3(thick, h, along);

        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Window Frame", Spot(centre + side * (width / 2f - 0.03f), midY, 0f), Size(0.06f, height, WallThickness + 0.02f), TrimWhite, parent, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Window Frame", Spot(centre, FloorY + WindowTop - 0.03f, 0f), Size(width, 0.06f, WallThickness + 0.02f), TrimWhite, parent, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Window Frame", Spot(centre, midY, 0f), Size(0.04f, height, 0.05f), TrimWhite, parent, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Window Sill", Spot(centre, FloorY + WindowSill + 0.02f, inside * 0.08f), Size(width + 0.1f, 0.04f, WallThickness + 0.16f), TrimWhite, parent, false, 0.4f);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Window Glass", Spot(centre, midY, 0f), Size(width - 0.08f, height - 0.06f, 0.01f), GlassBlue, parent, true, 0.95f);
        Shapes.SeeThrough(glass, 0.22f);

        // Curtains, drawn back to each side of the window, and a curtain rail above
        Color curtain = new Color(0.95f, 0.75f, 0.45f);
        Shapes.Part(PrimitiveType.Cube, "Curtain Rail", Spot(centre, FloorY + WindowTop + 0.12f, inside * (WallThickness / 2f + 0.08f)), Size(width + 0.5f, 0.025f, 0.025f), TrimWhite, parent, false, 0.6f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Curtain", Spot(centre + side * (width / 2f + 0.12f), FloorY + (WindowTop + 0.12f) / 2f, inside * (WallThickness / 2f + 0.08f)), Size(0.32f, WindowTop + 0.05f, 0.06f), curtain, parent, false, 0.1f);
    }

    // ================= Porch and front garden =================

    // The porch: a tiled floor and a little roof on two pillars over the front door, a bench, a lamp and a door mat
    static void BuildPorch()
    {
        Transform porch = new GameObject("Porch").transform;
        const float PorchMinX = -6f, PorchMaxX = -2f, PorchFrontZ = -2.2f;
        Shapes.Part(PrimitiveType.Cube, "Porch Slab", new Vector3((PorchMinX + PorchMaxX) / 2f, FloorY / 2f, PorchFrontZ / 2f), new Vector3(PorchMaxX - PorchMinX, FloorY, -PorchFrontZ), PathStone, porch, true, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Porch Step", new Vector3(FrontDoorX, 0.025f, PorchFrontZ - 0.2f), new Vector3(1.4f, 0.05f, 0.4f), PathStone * 0.95f, porch, true, 0.2f);
        for (float x = PorchMinX + 0.5f; x < PorchMaxX; x += 0.5f)
            Shapes.Part(PrimitiveType.Cube, "Tile Line", new Vector3(x, FloorY + 0.002f, PorchFrontZ / 2f), new Vector3(0.008f, 0.002f, -PorchFrontZ), PathStone * 0.8f, porch, false);
        Shapes.Part(PrimitiveType.Cube, "Door Mat", new Vector3(FrontDoorX, FloorY + 0.008f, -0.5f), new Vector3(1f, 0.012f, 0.6f), new Color(0.55f, 0.35f, 0.2f), porch, false, 0.05f);

        // The roof over the porch, on two white pillars
        Shapes.Part(PrimitiveType.Cube, "Porch Roof", new Vector3((PorchMinX + PorchMaxX) / 2f, FloorY + 2.75f, PorchFrontZ / 2f - 0.15f), new Vector3(PorchMaxX - PorchMinX + 0.5f, 0.12f, -PorchFrontZ + 0.4f), RoofRed, new Vector3(-8f, 0f, 0f), porch, false, 0.2f);
        foreach (float x in new[] { PorchMinX + 0.2f, PorchMaxX - 0.2f })
            Shapes.Part(PrimitiveType.Cube, "Porch Pillar", new Vector3(x, FloorY + 1.35f, PorchFrontZ + 0.2f), new Vector3(0.2f, 2.7f, 0.2f), TrimWhite, porch, true, 0.3f);

        // A wooden bench against the wall, and the porch lamp beside the door (it is getting dark)
        Shapes.Part(PrimitiveType.Cube, "Bench Seat", new Vector3(PorchBenchSeat.x, FloorY + 0.43f, PorchBenchSeat.z), new Vector3(1.2f, 0.05f, 0.4f), new Color(0.55f, 0.36f, 0.2f), porch, true, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Bench Leg", new Vector3(PorchBenchSeat.x + side * 0.5f, FloorY + 0.21f, PorchBenchSeat.z), new Vector3(0.05f, 0.42f, 0.36f), new Color(0.45f, 0.3f, 0.17f), porch, false);
        GameObject lamp = Shapes.Part(PrimitiveType.Cube, "Porch Lamp Glass", new Vector3(FrontDoorX + 0.85f, FloorY + 2.0f, FrontZ - 0.16f), new Vector3(0.14f, 0.2f, 0.12f), new Color(1f, 0.92f, 0.75f), porch, false);
        Shapes.Glow(lamp, new Color(0.9f, 0.7f, 0.4f));
        Lamp(porch, new Vector3(FrontDoorX + 0.85f, FloorY + 1.9f, -0.5f), 6f, 0.8f, false);
    }

    // The front garden: a low wall along the front with the iron gate, side walls, a hedge, flower beds,
    // a tree, a big flower pot by the porch and a lamp post by the gate
    static void BuildFrontGarden()
    {
        Transform garden = new GameObject("Front Garden").transform;
        float gateLeft = GateX - GateWidth / 2f, gateRight = GateX + GateWidth / 2f;
        GardenWall(garden, new Vector3(MinX, 0f, GardenFrontZ), new Vector3(gateLeft, 0f, GardenFrontZ));
        GardenWall(garden, new Vector3(gateRight, 0f, GardenFrontZ), new Vector3(MaxX, 0f, GardenFrontZ));
        GardenWall(garden, new Vector3(MinX, 0f, GardenFrontZ), new Vector3(MinX, 0f, FrontZ));
        GardenWall(garden, new Vector3(MaxX, 0f, GardenFrontZ), new Vector3(MaxX, 0f, FrontZ));

        // The iron gate, on a hinge at its west side, shut (a puzzle can open it)
        GateLeaf = new GameObject("Front Gate").transform;
        GateLeaf.SetParent(garden, false);
        GateLeaf.localPosition = new Vector3(gateLeft, 0f, GardenFrontZ);
        for (int r = 0; r < 2; r++)
            Shapes.Part(PrimitiveType.Cube, "Gate Rail", new Vector3(GateWidth / 2f, 0.2f + r * 0.75f, 0f), new Vector3(GateWidth - 0.06f, 0.05f, 0.04f), GateIron, GateLeaf, false, 0.5f);
        for (float x = 0.08f; x < GateWidth - 0.04f; x += 0.12f)
            Shapes.Part(PrimitiveType.Cylinder, "Gate Bar", new Vector3(x, 0.55f, 0f), new Vector3(0.022f, 0.5f, 0.022f), GateIron, GateLeaf, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Gate Latch", new Vector3(GateWidth - 0.08f, 0.7f, -0.04f), new Vector3(0.1f, 0.03f, 0.03f), new Color(0.75f, 0.6f, 0.25f), GateLeaf, false, 0.8f);
        GateBlocker = Shapes.Part(PrimitiveType.Cube, "Gate Blocker", new Vector3(GateX, 0.7f, GardenFrontZ), new Vector3(GateWidth, 1.4f, 0.1f), Color.clear, garden);
        GateBlocker.GetComponent<Renderer>().enabled = false;
        foreach (float x in new[] { gateLeft - 0.15f, gateRight + 0.15f })
        {
            Shapes.Part(PrimitiveType.Cube, "Gate Pillar", new Vector3(x, 0.65f, GardenFrontZ), new Vector3(0.3f, 1.3f, 0.3f), OutsideWall, garden, true, 0.1f);
            Shapes.Part(PrimitiveType.Cube, "Gate Pillar Top", new Vector3(x, 1.33f, GardenFrontZ), new Vector3(0.36f, 0.06f, 0.36f), TrimWhite, garden, false);
        }

        // A hedge along the inside of the front wall, flower beds, a tree, and the big flower pot by the porch
        for (float x = MinX + 0.5f; x < MaxX - 0.3f; x += 0.7f)
        {
            if (Mathf.Abs(x - GateX) < 1.2f) continue;
            GardenPlants.BuildLeafyBall("Hedge Leaves", GardenPlants.BushBall, garden, new Vector3(x, 0.45f, GardenFrontZ + 0.5f), new Vector3(0.88f, 0.88f, 0.62f), Leaves * Rand(0.85f, 1.1f), 0f);
        }
        for (int i = 0; i < 14; i++)
        {
            Vector3 spot = new Vector3(Rand(-0.6f, 6.5f), 0.06f, Rand(-4.5f, -1.2f));
            Rand(0f, 1f); // keeps every other thing in the garden where it is
            GardenPlants.BuildFlowerClump("Bush Leaves", garden, spot, new Vector3(0.16f, 0.11f, 0.16f), 60, 0.04f, 8, 0.032f, PartyProps.PartyColors[i % PartyProps.PartyColors.Length], 80 + i);
        }
        BuildTree(garden, new Vector3(4.6f, 0f, -6.2f), 1.1f);
        BigFlowerPot(garden, BigPotSpot);

        // A lamp post by the gate, already lit for the evening
        Shapes.Part(PrimitiveType.Cylinder, "Lamp Post", new Vector3(GateX + 1.4f, 1.2f, GardenFrontZ + 0.5f), new Vector3(0.07f, 1.2f, 0.07f), GateIron, garden, true, 0.5f);
        GameObject lampGlass = Shapes.Part(PrimitiveType.Sphere, "Lamp Glass", new Vector3(GateX + 1.4f, 2.5f, GardenFrontZ + 0.5f), Vector3.one * 0.3f, new Color(1f, 0.93f, 0.78f), garden, false);
        Shapes.Glow(lampGlass, new Color(0.9f, 0.75f, 0.45f));
        Lamp(garden, new Vector3(GateX + 1.4f, 2.4f, GardenFrontZ + 0.5f), 7f, 0.7f, false);
    }

    // One low garden wall from a to b, with a white top
    static void GardenWall(Transform parent, Vector3 a, Vector3 b)
    {
        Vector3 along = b - a;
        bool alongX = Mathf.Abs(along.x) > Mathf.Abs(along.z);
        Vector3 size = alongX ? new Vector3(along.magnitude, GardenWallHeight, 0.22f) : new Vector3(0.22f, GardenWallHeight, along.magnitude);
        Shapes.Part(PrimitiveType.Cube, "Garden Wall", (a + b) / 2f + Vector3.up * GardenWallHeight / 2f, size, OutsideWall, parent, true, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Wall Top", (a + b) / 2f + Vector3.up * (GardenWallHeight + 0.03f), size + new Vector3(alongX ? 0f : 0.06f, -GardenWallHeight + 0.06f, alongX ? 0.06f : 0f), TrimWhite, parent, false);
    }

    // A tree: a trunk, a few branches and a big round crown of leaves
    static void BuildTree(Transform parent, Vector3 position, float size, bool farAway = false)
    {
        Transform tree = new GameObject("Tree").transform;
        tree.SetParent(parent, false);
        tree.localPosition = position;
        tree.localScale = Vector3.one * size;
        Shapes.Part(PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 1.2f, 0f), new Vector3(0.3f, 1.2f, 0.3f), Bark, tree, true, 0.05f).GetComponent<Renderer>().enabled = false; // solid, but hidden inside the natural trunk
        PlacePlants.BuildTrunk(tree, Vector3.zero, 3f, 0.9f, Bark, 0f);
        for (int i = 0; i < 8; i++)
        {
            Vector3 spot = new Vector3(Rand(-1.1f, 1.1f), Rand(2.7f, 3.7f), Rand(-1.1f, 1.1f));
            Color leaf = Leaves * Rand(0.8f, 1.15f);
            leaf.a = 1f;
            GardenPlants.BuildLeafyBall("Tree Leaves", farAway ? GardenPlants.FarTreeBall : GardenPlants.TreeBall, tree, spot, new Vector3(Rand(1.3f, 1.9f), Rand(1f, 1.4f), Rand(1.3f, 1.9f)), leaf, i * 75f);
        }
    }

    // The big terracotta flower pot by the porch, with a leafy plant full of flowers
    static void BigFlowerPot(Transform parent, Vector3 position)
    {
        Color clay = new Color(0.72f, 0.36f, 0.22f);
        Shapes.Part(PrimitiveType.Cylinder, "Big Pot", position + new Vector3(0f, 0.3f, 0f), new Vector3(0.6f, 0.3f, 0.6f), clay, parent, true, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot Rim", position + new Vector3(0f, 0.6f, 0f), new Vector3(0.66f, 0.04f, 0.66f), clay * 0.9f, parent, false, 0.2f);
        GardenPlants.BuildFlowerClump("Pot Leaves", parent, position + new Vector3(0f, 0.82f, 0f), new Vector3(0.31f, 0.25f, 0.31f), 150, 0.058f, 24, 0.045f, new Color(1f, 0.45f, 0.4f), 79);
    }

    // ================= The neighbourhood =================

    // The street outside the gate, houses across the road and behind, and trees, so the house feels part of a town
    static void BuildNeighbourhood()
    {
        Transform town = new GameObject("Neighbourhood").transform;
        Shapes.Part(PrimitiveType.Cube, "Footpath", new Vector3(0f, 0.06f, GardenFrontZ - 1.2f), new Vector3(80f, 0.12f, 1.8f), PathStone, town, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Road", new Vector3(0f, 0.005f, GardenFrontZ - 5f), new Vector3(80f, 0.01f, 6f), new Color(0.3f, 0.3f, 0.32f), town, false, 0.1f);
        for (float x = -38f; x < 40f; x += 4f)
            Shapes.Part(PrimitiveType.Cube, "Road Line", new Vector3(x, 0.012f, GardenFrontZ - 5f), new Vector3(2f, 0.003f, 0.12f), Color.white, town, false);
        Color[] houseColors = { new Color(0.95f, 0.8f, 0.55f), new Color(0.75f, 0.85f, 0.92f), new Color(0.95f, 0.68f, 0.58f), new Color(0.85f, 0.9f, 0.72f) };
        for (int i = 0; i < 10; i++)
        {
            float width = Rand(5f, 7f), height = Rand(4f, 7f);
            Vector3 across = new Vector3(-30f + i * 6.8f, height / 2f, GardenFrontZ - 12f - Rand(0f, 2f));
            Shapes.Part(PrimitiveType.Cube, "House", across, new Vector3(width, height, 5f), houseColors[i % houseColors.Length], town, false, 0.05f);
            for (int w = 0; w < 2; w++) // windows with warm lights on in the evening
            {
                GameObject window = Shapes.Part(PrimitiveType.Cube, "House Window", across + new Vector3(-1.2f + w * 2.4f, height / 2f - 1.5f, 2.51f), new Vector3(1f, 0.9f, 0.02f), new Color(1f, 0.85f, 0.55f), town, false, 0.5f);
                if ((i + w) % 3 != 0) Shapes.Glow(window, new Color(0.55f, 0.42f, 0.22f));
            }
        }
        for (int i = 0; i < 6; i++)
        {
            BuildTree(town, new Vector3(-12f + i * 5f + Rand(-1f, 1f), 0f, BackZ + 3.5f + Rand(0f, 2f)), Rand(0.9f, 1.2f), true);
            Shapes.Part(PrimitiveType.Cube, "House", new Vector3(-14f + i * 6f, 3f, BackZ + 10f), new Vector3(5f, 6f, 5f), houseColors[i % houseColors.Length], town, false, 0.05f);
        }
        BuildTree(town, new Vector3(MinX - 3f, 0f, -4f), 1.1f, true);
        BuildTree(town, new Vector3(MaxX + 3f, 0f, 2f), 1.0f, true);
    }
}
