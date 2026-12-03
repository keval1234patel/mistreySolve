using UnityEngine;
using UnityEngine.Rendering;

// KitchenBuilder creates the shared kitchen that every puzzle takes place in: room,
// furniture, the three suspects and the player. Then it lets the puzzle add its own
// props, dialogue and clues. Positions are in metres.
// The room is 10 x 10 m, centred on (0, 0, 0). The player starts by the south wall facing north.
//   West wall (-X)  = kitchen counter, stove, sink, fridge
//   North wall (+Z) = garden door, clock, sofa
//   East wall (+X)  = window, bookshelf
//   Middle          = dining table
public static class KitchenBuilder
{
    // ---------- Colours ----------
    static readonly Color TileLight = new Color(0.93f, 0.89f, 0.8f);
    static readonly Color TileDark = new Color(0.72f, 0.42f, 0.32f);
    static readonly Color WallLower = new Color(0.6f, 0.74f, 0.64f);   // sage green
    static readonly Color WallUpper = new Color(0.98f, 0.93f, 0.82f);  // warm cream
    static readonly Color TrimWhite = new Color(0.97f, 0.97f, 0.95f);
    static readonly Color Wood = new Color(0.55f, 0.35f, 0.2f);
    static readonly Color LightWood = new Color(0.78f, 0.6f, 0.4f);
    static readonly Color Granite = new Color(0.2f, 0.2f, 0.22f);
    static readonly Color Steel = new Color(0.78f, 0.8f, 0.83f);
    static readonly Color SofaTeal = new Color(0.18f, 0.45f, 0.5f);
    static readonly Color LeafGreen = new Color(0.2f, 0.55f, 0.25f);

    // Room size
    const float RoomHalf = 5f;        // walls are 5 m from the centre
    const float WallHeight = 3f;
    const float WallThickness = 0.2f;

    // Height of the dining table's top surface
    public const float TableHeight = 0.78f;

    // Where the player starts (suspects turn to face this spot)
    static readonly Vector3 PlayerStart = new Vector3(0f, 0.05f, -4f);

    // Build the kitchen and suspects, then let the puzzle add its own props, dialogue and clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        BuildLights();
        BuildRoom();
        BuildKitchenCounter();
        BuildFridge();
        BuildDiningArea();
        BuildLivingCorner();
        BuildDecorations();

        SuspectNPC rohan = PeopleBuilder.BuildRohan(RohanSpot, PlayerStart, out Vector3 rohanRightPalm);
        SuspectNPC meera = PeopleBuilder.BuildMeera(MeeraSpot, PlayerStart, out Vector3 meeraRightPalm);
        SuspectNPC dad = PeopleBuilder.BuildDad(DadSpot, PlayerStart, out Vector3 dadMug);

        game.Suspects = new[] { rohan, meera, dad };
        game.Player = PeopleBuilder.BuildPlayer(PlayerStart);

        // The puzzle adds everything that is different from one mystery to the next
        puzzle.Build(new PuzzleScene
        {
            game = game, rohan = rohan, meera = meera, dad = dad,
            meeraRightPalm = meeraRightPalm, rohanRightPalm = rohanRightPalm, dadMug = dadMug,
        });
    }

    // ================= Lights =================

    // ---------- How bright the kitchen is (kept a little soft, so the pale walls and tiles don't glare) ----------
    const float AmbientBrightness = 0.82f;    // the soft light everywhere (1 = the old, brighter level)
    const float SunBrightness = 0.75f;        // sunlight through the window (was 0.9)
    const float TableLampBrightness = 0.85f;  // the lamp over the dining table (was 1)
    const float FloorLampBrightness = 0.65f;  // the lamp in the living corner (was 0.8)

    // Soft sunlight, warm ambient light and two lamps
    static void BuildLights()
    {
        // Ambient light: a little blue from above, warm from the sides and floor
        RenderSettings.fog = false; // indoors: no misty distance
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.75f, 0.77f, 0.85f) * AmbientBrightness;
        RenderSettings.ambientEquatorColor = new Color(0.62f, 0.56f, 0.5f) * AmbientBrightness;
        RenderSettings.ambientGroundColor = new Color(0.4f, 0.33f, 0.27f) * AmbientBrightness;

        Light sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = SunBrightness;
        sun.color = new Color(1f, 0.96f, 0.88f);
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

        // Warm light hanging over the dining table
        AddPointLight("Table Lamp Light", new Vector3(0f, 2.2f, 0f), 9f, TableLampBrightness);
    }

    // Create a warm point light
    static void AddPointLight(string name, Vector3 position, float range, float intensity)
    {
        Light lamp = new GameObject(name).AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.range = range;
        lamp.intensity = intensity;
        lamp.color = new Color(1f, 0.85f, 0.65f);
        lamp.transform.position = position;
    }

    // ================= Room =================

    // Checkered tile floor, two-tone walls and a ceiling
    static void BuildRoom()
    {
        // One big floor block to walk on (its collider), covered by coloured tiles (looks only)
        Shapes.Part(PrimitiveType.Cube, "Floor", new Vector3(0f, -0.06f, 0f), new Vector3(10f, 0.1f, 10f), TileLight);
        Transform tiles = new GameObject("Floor Tiles").transform;
        const int TilesPerSide = 10; // 1 m tiles
        for (int x = 0; x < TilesPerSide; x++)
            for (int z = 0; z < TilesPerSide; z++)
            {
                Vector3 pos = new Vector3(x - RoomHalf + 0.5f, -0.005f, z - RoomHalf + 0.5f);
                Color c = (x + z) % 2 == 0 ? TileLight : TileDark;
                Shapes.Part(PrimitiveType.Cube, "Tile", pos, new Vector3(0.99f, 0.01f, 0.99f), c, tiles, false, 0.5f);
            }

        BuildWall("North", new Vector3(0f, 0f, RoomHalf), true);
        BuildWall("South", new Vector3(0f, 0f, -RoomHalf), true);
        BuildWall("East", new Vector3(RoomHalf, 0f, 0f), false);
        BuildWall("West", new Vector3(-RoomHalf, 0f, 0f), false);

        // Ceiling: it casts no shadow, so sunlight still fills the room
        GameObject ceiling = Shapes.Part(PrimitiveType.Cube, "Ceiling", new Vector3(0f, WallHeight + 0.05f, 0f), new Vector3(10f, 0.1f, 10f), TrimWhite);
        ceiling.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
    }

    // One wall: green lower half, cream upper half, white rail and skirting board.
    // alongX = true for walls that run left-right (north/south).
    static void BuildWall(string name, Vector3 centre, bool alongX)
    {
        Transform wall = new GameObject("Wall " + name).transform;
        Vector3 Size(float length, float height, float thick) => alongX ? new Vector3(length, height, thick) : new Vector3(thick, height, length);
        float length = RoomHalf * 2f;

        Shapes.Part(PrimitiveType.Cube, "Lower", centre + Vector3.up * 0.5f, Size(length, 1f, WallThickness), WallLower, wall);
        Shapes.Part(PrimitiveType.Cube, "Upper", centre + Vector3.up * 2f, Size(length, 2f, WallThickness), WallUpper, wall);
        Shapes.Part(PrimitiveType.Cube, "Rail", centre + Vector3.up * 1f, Size(length, 0.06f, WallThickness + 0.04f), TrimWhite, wall, false);
        Shapes.Part(PrimitiveType.Cube, "Skirting", centre + Vector3.up * 0.06f, Size(length, 0.12f, WallThickness + 0.04f), TrimWhite, wall, false);
    }

    // ================= Kitchen (west wall) =================

    // Cabinets, countertop, sink, stove with a pot, coffee machine, fruit bowl and wall cupboards
    static void BuildKitchenCounter()
    {
        Transform k = new GameObject("Kitchen Counter").transform;
        const float FrontX = -4.3f;   // front face of the cabinets
        const float CounterTop = 0.91f;

        // Base cabinets and dark stone countertop (from z = -1 to z = 3)
        Shapes.Part(PrimitiveType.Cube, "Cabinets", new Vector3(-4.6f, 0.43f, 1f), new Vector3(0.6f, 0.86f, 4f), LightWood, k);
        Shapes.Part(PrimitiveType.Cube, "Countertop", new Vector3(-4.57f, 0.885f, 1f), new Vector3(0.66f, 0.05f, 4.04f), Granite, k, true, 0.75f);

        // Cabinet doors with little metal handles
        for (int i = 0; i < 6; i++)
        {
            float z = -0.67f + i * 0.667f;
            Shapes.Part(PrimitiveType.Cube, "Door", new Vector3(FrontX + 0.01f, 0.45f, z), new Vector3(0.02f, 0.7f, 0.6f), Wood, k, false);
            Shapes.Part(PrimitiveType.Cube, "Handle", new Vector3(FrontX + 0.03f, 0.68f, z + 0.22f), new Vector3(0.02f, 0.12f, 0.02f), Steel, k, false, 0.8f);
        }

        // Sink with a tap
        Shapes.Part(PrimitiveType.Cube, "Sink", new Vector3(-4.55f, CounterTop + 0.002f, 2.2f), new Vector3(0.42f, 0.01f, 0.6f), Steel * 0.7f, k, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap", new Vector3(-4.8f, CounterTop + 0.13f, 2.2f), new Vector3(0.03f, 0.13f, 0.03f), Steel, k, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Spout", new Vector3(-4.71f, CounterTop + 0.25f, 2.2f), new Vector3(0.2f, 0.03f, 0.03f), Steel, k, false, 0.9f);

        // Stove top with 4 burners and a cooking pot
        Shapes.Part(PrimitiveType.Cube, "Stove", new Vector3(-4.57f, CounterTop + 0.005f, 0.9f), new Vector3(0.52f, 0.01f, 0.62f), Color.black, k, false, 0.8f);
        for (int x = 0; x < 2; x++)
            for (int z = 0; z < 2; z++)
                Shapes.Part(PrimitiveType.Cylinder, "Burner", new Vector3(-4.7f + x * 0.25f, CounterTop + 0.012f, 0.75f + z * 0.3f), new Vector3(0.14f, 0.003f, 0.14f), new Color(0.3f, 0.3f, 0.3f), k, false);
        Shapes.Part(PrimitiveType.Cylinder, "Pot", new Vector3(-4.45f, CounterTop + 0.1f, 1.05f), new Vector3(0.22f, 0.08f, 0.22f), new Color(0.75f, 0.2f, 0.15f), k, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot Lid", new Vector3(-4.45f, CounterTop + 0.185f, 1.05f), new Vector3(0.23f, 0.005f, 0.23f), Steel, k, false, 0.8f);

        // Coffee machine (Dad's alibi) with a glowing red light, and a mug
        Shapes.Part(PrimitiveType.Cube, "Coffee Machine", new Vector3(-4.62f, CounterTop + 0.2f, -0.4f), new Vector3(0.3f, 0.4f, 0.28f), new Color(0.1f, 0.1f, 0.1f), k, true, 0.6f);
        GameObject led = Shapes.Part(PrimitiveType.Cube, "Power Light", new Vector3(-4.465f, CounterTop + 0.33f, -0.4f), new Vector3(0.01f, 0.02f, 0.02f), Color.red, k, false);
        Shapes.Glow(led, Color.red);
        Shapes.Part(PrimitiveType.Cylinder, "Mug", new Vector3(-4.5f, CounterTop + 0.05f, -0.75f), new Vector3(0.08f, 0.05f, 0.08f), new Color(0.95f, 0.75f, 0.2f), k, false, 0.6f);

        // Fruit bowl with oranges and apples
        Shapes.Part(PrimitiveType.Sphere, "Fruit Bowl", new Vector3(-4.55f, CounterTop + 0.03f, 2.75f), new Vector3(0.28f, 0.1f, 0.28f), new Color(0.3f, 0.5f, 0.8f), k, false, 0.6f);
        Color[] fruitColors = { new Color(1f, 0.55f, 0.1f), new Color(0.8f, 0.1f, 0.1f), new Color(1f, 0.55f, 0.1f), new Color(0.5f, 0.8f, 0.2f) };
        for (int i = 0; i < fruitColors.Length; i++)
        {
            Vector3 offset = Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0.06f, 0f, 0f);
            Shapes.Part(PrimitiveType.Sphere, "Fruit", new Vector3(-4.55f, CounterTop + 0.09f, 2.75f) + offset, Vector3.one * 0.08f, fruitColors[i], k, false, 0.5f);
        }

        // Wall cupboards above the counter
        Shapes.Part(PrimitiveType.Cube, "Wall Cupboards", new Vector3(-4.72f, 2.1f, 1f), new Vector3(0.36f, 0.7f, 4f), LightWood, k);
        for (int i = 0; i < 6; i++)
        {
            float z = -0.67f + i * 0.667f;
            Shapes.Part(PrimitiveType.Cube, "Cupboard Door", new Vector3(-4.535f, 2.1f, z), new Vector3(0.02f, 0.62f, 0.6f), Wood, k, false);
            Shapes.Part(PrimitiveType.Cube, "Handle", new Vector3(-4.515f, 1.86f, z + 0.22f), new Vector3(0.02f, 0.12f, 0.02f), Steel, k, false, 0.8f);
        }
    }

    // A silver fridge with handles and colourful magnets
    // The fridge, so a puzzle can change it (for example open its door)
    public static Transform FridgeRoot { get; private set; }

    static void BuildFridge()
    {
        Transform f = new GameObject("Fridge").transform;
        FridgeRoot = f;
        Shapes.Part(PrimitiveType.Cube, "Body", new Vector3(-4.45f, 1f, -2.5f), new Vector3(0.8f, 2f, 0.8f), Steel, f, true, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Door Gap", new Vector3(-4.045f, 1.3f, -2.5f), new Vector3(0.01f, 0.02f, 0.78f), Color.black, f, false);
        Shapes.Part(PrimitiveType.Cube, "Top Handle", new Vector3(-4.03f, 1.6f, -2.2f), new Vector3(0.03f, 0.4f, 0.04f), Granite, f, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Bottom Handle", new Vector3(-4.03f, 0.95f, -2.2f), new Vector3(0.03f, 0.5f, 0.04f), Granite, f, false, 0.8f);

        Color[] magnets = { Color.red, Color.yellow, new Color(0.2f, 0.5f, 1f), new Color(0.3f, 0.8f, 0.3f) };
        for (int i = 0; i < magnets.Length; i++)
            Shapes.Part(PrimitiveType.Cube, "Magnet", new Vector3(-4.045f, 1.5f + (i % 2) * 0.15f, -2.75f + i * 0.1f), new Vector3(0.015f, 0.06f, 0.06f), magnets[i], f, false, 0.6f);

        // A child's drawing stuck on the fridge
        Shapes.Part(PrimitiveType.Cube, "Drawing", new Vector3(-4.048f, 1.7f, -2.55f), new Vector3(0.005f, 0.28f, 0.22f), Color.white, f, false);
    }

    // ================= Dining area (middle) =================

    // Table with a red runner and three chairs (the flower vase is added by the puzzle)
    static void BuildDiningArea()
    {
        Transform d = new GameObject("Dining Area").transform;

        // Table top and 4 legs
        Shapes.Part(PrimitiveType.Cube, "Table Top", new Vector3(0f, TableHeight - 0.03f, 0f), new Vector3(1.6f, 0.06f, 1f), Wood, d, true, 0.4f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(x * 0.7f, 0.37f, z * 0.4f), new Vector3(0.07f, 0.74f, 0.07f), Wood, d);

        // Table runner (a cloth strip down the middle)
        Shapes.Part(PrimitiveType.Cube, "Table Runner", new Vector3(0f, TableHeight + 0.003f, 0f), new Vector3(1.62f, 0.006f, 0.4f), new Color(0.75f, 0.15f, 0.15f), d, false);

        // Chairs on three sides (the north side is left open for the footprints)
        BuildChair(d, new Vector3(-1.15f, 0f, 0f), 90f);
        BuildChair(d, new Vector3(1.15f, 0f, 0f), -90f);
        BuildChair(d, new Vector3(0f, 0f, -0.85f), 0f);

        // Hanging lamp over the table: cord and a glowing shade
        Shapes.Part(PrimitiveType.Cylinder, "Lamp Cord", new Vector3(0f, 2.7f, 0f), new Vector3(0.01f, 0.3f, 0.01f), Color.black, d, false);
        GameObject shade = Shapes.Part(PrimitiveType.Sphere, "Lamp Shade", new Vector3(0f, 2.35f, 0f), new Vector3(0.45f, 0.22f, 0.45f), new Color(1f, 0.9f, 0.7f), d, false);
        Shapes.Glow(shade, new Color(0.9f, 0.75f, 0.5f));
    }

    // Mom's blue flower vase with three flowers, standing on the dining table
    public static void BuildFlowerVase()
    {
        Transform d = new GameObject("Flower Vase").transform;
        Vector3 vase = new Vector3(-0.55f, TableHeight, 0.25f);
        Shapes.Part(PrimitiveType.Cylinder, "Vase", vase + Vector3.up * 0.1f, new Vector3(0.09f, 0.1f, 0.09f), new Color(0.3f, 0.45f, 0.85f), d, false, 0.8f);
        Color[] flowers = { new Color(1f, 0.4f, 0.6f), Color.yellow, new Color(1f, 0.5f, 0.2f) };
        for (int i = 0; i < flowers.Length; i++)
        {
            Vector3 offset = new Vector3((i - 1) * 0.04f, 0f, (i % 2) * 0.03f);
            Shapes.Part(PrimitiveType.Cylinder, "Stem", vase + offset + Vector3.up * 0.26f, new Vector3(0.008f, 0.08f, 0.008f), LeafGreen, d, false);
            Shapes.Part(PrimitiveType.Sphere, "Flower", vase + offset + Vector3.up * 0.35f, Vector3.one * 0.06f, flowers[i], d, false);
        }
    }

    // ---------- Wall clock ----------
    static readonly Vector3 ClockCentre = new Vector3(0f, 2.2f, 4.855f); // middle of the clock (hands sit just in front of the face)
    const float HourHandLength = 0.1f;
    const float MinuteHandLength = 0.15f;
    const int DefaultClockHours = 2; // the clock shows 2 o'clock unless a puzzle sets another time
    static Transform clockHourHand, clockMinuteHand;

    // Set the wall clock's hands, e.g. SetClockTime(3, 30) for half past three (used by time puzzles)
    public static void SetClockTime(int hours, int minutes)
    {
        float minuteAngle = minutes * 6f;                       // 360 degrees / 60 minutes
        float hourAngle = (hours % 12) * 30f + minutes * 0.5f;  // 360 / 12 hours, plus a little for the minutes
        PlaceClockHand(clockHourHand, hourAngle, HourHandLength, true);
        PlaceClockHand(clockMinuteHand, minuteAngle, MinuteHandLength, false);
    }

    // Point one hand "clockwiseDegrees" round from 12 o'clock, with one end in the middle of the clock.
    // lengthAlongX: the hour hand is long in its X direction, the minute hand in its Y direction.
    static void PlaceClockHand(Transform hand, float clockwiseDegrees, float length, bool lengthAlongX)
    {
        float radians = clockwiseDegrees * Mathf.Deg2Rad;
        Vector3 direction = new Vector3(Mathf.Sin(radians), Mathf.Cos(radians), 0f); // seen from the room: right = +X, up = +Y
        hand.localPosition = ClockCentre + direction * (length / 2f);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        hand.localRotation = Quaternion.Euler(0f, 0f, lengthAlongX ? angle : angle - 90f);
    }

    // A wooden chair. yaw = which way the seat faces (degrees)
    public static void BuildChair(Transform parent, Vector3 position, float yaw)
    {
        Transform chair = new GameObject("Chair").transform;
        chair.SetParent(parent, false);
        chair.localPosition = position;
        chair.localRotation = Quaternion.Euler(0f, yaw, 0f);

        Shapes.Part(PrimitiveType.Cube, "Seat", new Vector3(0f, 0.45f, 0f), new Vector3(0.44f, 0.05f, 0.44f), LightWood, chair);
        Shapes.Part(PrimitiveType.Cube, "Cushion", new Vector3(0f, 0.485f, 0f), new Vector3(0.38f, 0.03f, 0.38f), new Color(0.85f, 0.65f, 0.2f), chair, false);
        Shapes.Part(PrimitiveType.Cube, "Back", new Vector3(0f, 0.75f, -0.2f), new Vector3(0.44f, 0.5f, 0.04f), LightWood, chair);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Leg", new Vector3(x * 0.19f, 0.22f, z * 0.19f), new Vector3(0.04f, 0.44f, 0.04f), LightWood, chair);
    }

    // ================= Living corner (north-east) =================

    // Sofa with cushions, a rug, a floor lamp and a bookshelf
    static void BuildLivingCorner()
    {
        Transform l = new GameObject("Living Corner").transform;

        // Rug in front of the sofa: red border, cream middle, red pattern
        Shapes.Part(PrimitiveType.Cube, "Rug", new Vector3(3.3f, 0.004f, 3.3f), new Vector3(2.4f, 0.008f, 1.4f), new Color(0.6f, 0.15f, 0.15f), l, false);
        Shapes.Part(PrimitiveType.Cube, "Rug Middle", new Vector3(3.3f, 0.009f, 3.3f), new Vector3(2.1f, 0.008f, 1.1f), new Color(0.92f, 0.85f, 0.7f), l, false);
        Shapes.Part(PrimitiveType.Cube, "Rug Pattern", new Vector3(3.3f, 0.013f, 3.3f), new Vector3(1.2f, 0.008f, 0.4f), new Color(0.6f, 0.15f, 0.15f), l, false);

        // Sofa raised on legs, so there is a gap underneath 
        Shapes.Part(PrimitiveType.Cube, "Sofa Seat", new Vector3(3.3f, 0.45f, 4.4f), new Vector3(2.2f, 0.25f, 0.8f), SofaTeal, l);
        Shapes.Part(PrimitiveType.Cube, "Sofa Back", new Vector3(3.3f, 0.85f, 4.75f), new Vector3(2.2f, 0.6f, 0.15f), SofaTeal, l);
        Shapes.Part(PrimitiveType.Cube, "Sofa Arm", new Vector3(2.25f, 0.65f, 4.4f), new Vector3(0.15f, 0.4f, 0.8f), SofaTeal * 0.85f, l);
        Shapes.Part(PrimitiveType.Cube, "Sofa Arm", new Vector3(4.35f, 0.65f, 4.4f), new Vector3(0.15f, 0.4f, 0.8f), SofaTeal * 0.85f, l);
        for (int x = 0; x < 2; x++)
            for (int z = 0; z < 2; z++)
                Shapes.Part(PrimitiveType.Cube, "Sofa Leg", new Vector3(2.3f + x * 2f, 0.16f, 4.1f + z * 0.6f), new Vector3(0.08f, 0.32f, 0.08f), Wood, l);

        // Cushions and Meera's book left open on the sofa (her alibi)
        Shapes.Part(PrimitiveType.Sphere, "Cushion", new Vector3(2.7f, 0.75f, 4.55f), new Vector3(0.4f, 0.35f, 0.15f), new Color(0.95f, 0.7f, 0.2f), new Vector3(-10f, 0f, 0f), l, false);
        Shapes.Part(PrimitiveType.Sphere, "Cushion", new Vector3(3.9f, 0.75f, 4.55f), new Vector3(0.4f, 0.35f, 0.15f), new Color(0.95f, 0.45f, 0.4f), new Vector3(-10f, 0f, 0f), l, false);
        Shapes.Part(PrimitiveType.Cube, "Book Cover", new Vector3(3.4f, 0.58f, 4.25f), new Vector3(0.36f, 0.015f, 0.26f), new Color(0.2f, 0.3f, 0.7f), new Vector3(0f, 15f, 0f), l, false);
        Shapes.Part(PrimitiveType.Cube, "Book Pages", new Vector3(3.4f, 0.59f, 4.25f), new Vector3(0.34f, 0.01f, 0.24f), Color.white, new Vector3(0f, 15f, 0f), l, false);

        // Floor lamp in the corner with its own warm light
        Shapes.Part(PrimitiveType.Cylinder, "Lamp Base", new Vector3(4.55f, 0.02f, 4.55f), new Vector3(0.3f, 0.02f, 0.3f), Granite, l);
        Shapes.Part(PrimitiveType.Cylinder, "Lamp Pole", new Vector3(4.55f, 0.8f, 4.55f), new Vector3(0.03f, 0.78f, 0.03f), Steel, l, false, 0.8f);
        GameObject shade = Shapes.Part(PrimitiveType.Cylinder, "Lamp Shade", new Vector3(4.55f, 1.65f, 4.55f), new Vector3(0.4f, 0.15f, 0.4f), new Color(1f, 0.93f, 0.8f), l, false);
        Shapes.Glow(shade, new Color(0.8f, 0.65f, 0.4f));
        AddPointLight("Floor Lamp Light", new Vector3(4.4f, 1.6f, 4.4f), 4f, FloorLampBrightness);

        BuildBookshelf(l, new Vector3(4.7f, 0f, 1.8f));
    }

    // A bookshelf against the east wall filled with colourful books
    static void BuildBookshelf(Transform parent, Vector3 position)
    {
        Transform shelf = new GameObject("Bookshelf").transform;
        shelf.SetParent(parent, false);
        shelf.localPosition = position;

        const float Height = 1.8f, Width = 1.2f, Depth = 0.36f;
        const int ShelfCount = 4;

        Shapes.Part(PrimitiveType.Cube, "Back Panel", new Vector3(0.15f, Height / 2f, 0f), new Vector3(0.04f, Height, Width), Wood, shelf);
        Shapes.Part(PrimitiveType.Cube, "Side", new Vector3(0f, Height / 2f, -Width / 2f), new Vector3(Depth, Height, 0.04f), Wood, shelf);
        Shapes.Part(PrimitiveType.Cube, "Side", new Vector3(0f, Height / 2f, Width / 2f), new Vector3(Depth, Height, 0.04f), Wood, shelf);

        Color[] bookColors =
        {
            new Color(0.8f, 0.2f, 0.2f), new Color(0.2f, 0.4f, 0.8f), new Color(0.95f, 0.75f, 0.2f),
            new Color(0.3f, 0.65f, 0.35f), new Color(0.55f, 0.3f, 0.65f), new Color(0.95f, 0.5f, 0.2f)
        };

        for (int s = 0; s <= ShelfCount; s++)
        {
            float y = s * (Height / ShelfCount);
            Shapes.Part(PrimitiveType.Cube, "Shelf", new Vector3(0f, y + 0.015f, 0f), new Vector3(Depth, 0.03f, Width), Wood, shelf);
            if (s == ShelfCount) break; // nothing goes on top of the top shelf

            // A row of books of slightly different sizes (worked out from the numbers, not random)
            float z = -Width / 2f + 0.06f;
            for (int b = 0; z < Width / 2f - 0.12f; b++)
            {
                float thickness = 0.05f + (b % 3) * 0.015f;
                float bookHeight = 0.26f + ((b + s) % 4) * 0.03f;
                Color c = bookColors[(b + s * 2) % bookColors.Length];
                Shapes.Part(PrimitiveType.Cube, "Book", new Vector3(-0.02f, y + 0.03f + bookHeight / 2f, z + thickness / 2f), new Vector3(0.26f, bookHeight, thickness), c, shelf, false, 0.3f);
                z += thickness + 0.005f;
            }
        }
    }

    // ================= Decorations =================

    // Door, window with curtains, clock, pictures, plant and party balloons
    static void BuildDecorations()
    {
        Transform d = new GameObject("Decorations").transform;

        // Garden door on the north wall (Rohan says he came in from outside)
        Shapes.Part(PrimitiveType.Cube, "Garden Door", new Vector3(-3f, 1.05f, 4.88f), new Vector3(1f, 2.1f, 0.06f), Wood, d);
        Shapes.Part(PrimitiveType.Cube, "Door Window", new Vector3(-3f, 1.6f, 4.843f), new Vector3(0.6f, 0.6f, 0.01f), new Color(0.6f, 0.85f, 1f), d, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Door Knob", new Vector3(-2.65f, 1f, 4.83f), Vector3.one * 0.07f, new Color(0.9f, 0.75f, 0.3f), d, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Door Mat", new Vector3(-3f, 0.006f, 4.4f), new Vector3(1f, 0.012f, 0.6f), new Color(0.45f, 0.3f, 0.2f), d, false);

        // Window on the east wall with white frame, bright "sky" glass and yellow curtains
        Shapes.Part(PrimitiveType.Cube, "Window Frame", new Vector3(4.88f, 1.7f, -1.2f), new Vector3(0.06f, 1.3f, 1.7f), TrimWhite, d, false);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Window Glass", new Vector3(4.85f, 1.7f, -1.2f), new Vector3(0.02f, 1.1f, 1.5f), new Color(0.6f, 0.85f, 1f), d, false, 0.9f);
        Shapes.Glow(glass, new Color(0.35f, 0.5f, 0.6f));
        Shapes.Part(PrimitiveType.Cube, "Window Bar", new Vector3(4.84f, 1.7f, -1.2f), new Vector3(0.02f, 1.1f, 0.04f), TrimWhite, d, false);
        Shapes.Part(PrimitiveType.Cube, "Window Bar", new Vector3(4.84f, 1.7f, -1.2f), new Vector3(0.02f, 0.04f, 1.5f), TrimWhite, d, false);
        Shapes.Part(PrimitiveType.Cube, "Curtain", new Vector3(4.8f, 1.65f, -2.2f), new Vector3(0.06f, 1.6f, 0.35f), new Color(0.98f, 0.85f, 0.4f), d, false);
        Shapes.Part(PrimitiveType.Cube, "Curtain", new Vector3(4.8f, 1.65f, -0.2f), new Vector3(0.06f, 1.6f, 0.35f), new Color(0.98f, 0.85f, 0.4f), d, false);

        // Wall clock on the north wall
        Shapes.Part(PrimitiveType.Cylinder, "Clock Rim", new Vector3(0f, 2.2f, 4.885f), new Vector3(0.46f, 0.01f, 0.46f), Granite, new Vector3(90f, 0f, 0f), d, false);
        Shapes.Part(PrimitiveType.Cylinder, "Clock Face", new Vector3(0f, 2.2f, 4.87f), new Vector3(0.4f, 0.01f, 0.4f), Color.white, new Vector3(90f, 0f, 0f), d, false);
        clockHourHand = Shapes.Part(PrimitiveType.Cube, "Hour Hand", ClockCentre, new Vector3(HourHandLength, 0.015f, 0.005f), Color.black, d, false).transform;
        clockMinuteHand = Shapes.Part(PrimitiveType.Cube, "Minute Hand", ClockCentre, new Vector3(0.012f, MinuteHandLength, 0.005f), Color.black, d, false).transform;
        SetClockTime(DefaultClockHours, 0);

        // Two framed pictures on the south wall (a simple sky-and-grass landscape)
        for (int i = -1; i <= 1; i += 2)
        {
            Vector3 pos = new Vector3(i * 2f, 1.75f, -4.88f);
            Shapes.Part(PrimitiveType.Cube, "Picture Frame", pos, new Vector3(0.9f, 0.65f, 0.04f), Wood, d, false);
            Shapes.Part(PrimitiveType.Cube, "Picture Sky", pos + new Vector3(0f, 0.08f, 0.02f), new Vector3(0.8f, 0.4f, 0.01f), new Color(0.55f, 0.75f, 0.95f), d, false);
            Shapes.Part(PrimitiveType.Cube, "Picture Grass", pos + new Vector3(0f, -0.2f, 0.02f), new Vector3(0.8f, 0.16f, 0.01f), new Color(0.35f, 0.65f, 0.3f), d, false);
            Shapes.Part(PrimitiveType.Sphere, "Picture Sun", pos + new Vector3(i * 0.25f, 0.18f, 0.03f), new Vector3(0.1f, 0.1f, 0.01f), Color.yellow, d, false);
        }

        // Potted plant in the south-east corner
        Vector3 pot = new Vector3(4.4f, 0f, -4.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Plant Pot", pot + Vector3.up * 0.2f, new Vector3(0.4f, 0.2f, 0.4f), new Color(0.75f, 0.4f, 0.25f), d);
        for (int i = 0; i < 5; i++)
        {
            Vector3 offset = Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0.12f, 0f, 0f);
            Shapes.Part(PrimitiveType.Sphere, "Leaves", pot + offset + Vector3.up * (0.55f + (i % 2) * 0.2f), new Vector3(0.3f, 0.35f, 0.3f), LeafGreen * (0.85f + 0.05f * i), d, false);
        }

        // Party balloons tied in the south-west corner (the party is tonight!)
        Color[] balloonColors = { new Color(0.95f, 0.3f, 0.4f), new Color(0.3f, 0.6f, 0.95f), new Color(1f, 0.85f, 0.2f) };
        for (int i = 0; i < balloonColors.Length; i++)
        {
            Vector3 top = new Vector3(-4.3f + i * 0.25f, 2.1f + (i % 2) * 0.2f, -4.3f + (i % 2) * 0.2f);
            Shapes.Part(PrimitiveType.Sphere, "Balloon", top, new Vector3(0.3f, 0.36f, 0.3f), balloonColors[i], d, false, 0.8f);
            Shapes.Part(PrimitiveType.Cylinder, "String", new Vector3(top.x, top.y / 2f, top.z), new Vector3(0.005f, top.y / 2f - 0.18f, 0.005f), Color.white, d, false);
        }
    }

    // ================= Suspects =================

    // Where each family member stands in the kitchen
    static readonly Vector3 RohanSpot = new Vector3(-2.5f, 0f, 2.5f);
    static readonly Vector3 MeeraSpot = new Vector3(2.2f, 0f, 3f);
    static readonly Vector3 DadSpot = new Vector3(-3.6f, 0f, -0.8f);

    // Old name kept so the kitchen puzzles still work: the ball now lives in PeopleBuilder
    public static Transform BuildCricketBall(Transform parent, Vector3 position) => PeopleBuilder.BuildCricketBall(parent, position);

    // Old name kept so the kitchen puzzles still work: now in PeopleBuilder
    public static SuspectNPC SetupSuspect(SuspectNPC npc, AudioClip voice, string line) => PeopleBuilder.SetupSuspect(npc, voice, line);
}
