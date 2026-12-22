using UnityEngine;

// RailwayPlaces builds the station building and everything on the platform (the other half of RailwayBuilder):
//   the parcel office, the waiting room with its benches and ceiling fan, the ticket office window, the DEPARTURES
//   board, the station master's office with the whistle hook, Lata's tea stall, the bookstall, the drinking-water
//   tap, the fire buckets, benches, bins, the weighing machine, the luggage trolley and the pigeons.
public static partial class RailwayBuilder
{
    // ---------- Colours ----------
    static readonly Color WallCream = new Color(0.93f, 0.85f, 0.68f);
    static readonly Color DadoRed = new Color(0.6f, 0.2f, 0.15f);
    static readonly Color RoofTiles = new Color(0.55f, 0.25f, 0.18f);
    static readonly Color DoorGreen = new Color(0.18f, 0.42f, 0.32f);
    static readonly Color StallBlue = new Color(0.2f, 0.5f, 0.65f);
    static readonly Color CounterWood = new Color(0.72f, 0.55f, 0.35f);
    static readonly Color FireRed = new Color(0.85f, 0.12f, 0.1f);
    static readonly Color SteelGrey = new Color(0.78f, 0.8f, 0.83f);

    // ---------- Places that puzzles use ----------
    public const float WaitingRoomMinX = -14f, WaitingRoomMaxX = -6f, WaitingRoomBackZ = -11f;
    public static readonly Vector3 WaitingRoomCentre = new Vector3(-10f, 0f, -8.5f);
    public static readonly Vector3 TicketLedgeTop = new Vector3(-3.5f, 1.05f, -5.75f);       // the little shelf under the ticket window
    public static readonly Vector3 TimetableCentre = new Vector3(0.5f, 2.1f, BuildingFrontZ); // the DEPARTURES board
    public const float OfficeDoorX = 4f;
    public static readonly Vector3 WhistleHook = new Vector3(5.0f, 1.65f, BuildingFrontZ - 0.03f + 0.08f);
    public static readonly Vector3 ChaiCounterTop = new Vector3(8.5f, 1.0f, -4.8f);
    public static readonly Vector3 BehindChaiCounter = new Vector3(8.5f, 0f, -5.5f);         // where Lata stands
    public static readonly Vector3 BookCounterTop = new Vector3(13.5f, 1.0f, -5.0f); // the top of the counter wood
    public static readonly Vector3 WaterTap = new Vector3(17.2f, 0.95f, BuildingFrontZ + 0.12f);
    public static readonly Vector3 FireBucketsSpot = new Vector3(18.8f, 0f, -5.65f);
    public static readonly Vector3 TrolleySpot = new Vector3(-16.5f, 0f, -2.2f);             // the luggage trolley
    public const float TrolleyDeckY = 0.45f;
    public static readonly Vector3 WeighingMachineSpot = new Vector3(-5.4f, 0f, -5.4f);
    public static readonly Vector3[] PlatformBenches = { new Vector3(-13f, 0f, -3f), new Vector3(1.5f, 0f, -3f), new Vector3(15f, 0f, -3f) };
    public static readonly Vector3[] WaitingBenches = { new Vector3(-12.2f, 0f, -10.4f), new Vector3(-9.8f, 0f, -10.4f), new Vector3(-7.4f, 0f, -10.4f) };
    public const float BenchSeatY = 0.47f;
    public static readonly Vector3[] Bins = { new Vector3(-12.6f, 0f, 0.45f), new Vector3(6.6f, 0f, 0.45f) };

    // ---------- Things a puzzle can change ----------
    public static Transform TimetableBoard { get; private set; }  // the DEPARTURES board's surface (to write new times)
    public static Transform TimetableTimes { get; private set; }  // the usual departure times on it
    public static Transform ChaiGlasses { get; private set; }     // the tray of tea glasses on Lata's counter
    public static Transform SamosaBasket { get; private set; }    // Lata's basket of samosas
    public static Transform BookRack { get; private set; }        // the books on the bookstall's shelves
    public static Transform LuggageTrolley { get; private set; }  // the flat luggage trolley (it can be moved)
    public static Transform WeighingMachine { get; private set; }

    // The usual departures written on the board
    public const string UsualTimetable = "10:30   HILL QUEEN        2\n11:00   SUNNYVALE EXP.   1\n12:15   COAST MAIL        2";

    // ================= The station building =================

    // A long cream building with a red dado and a tiled roof. From west to east: the parcel office, the open waiting
    // room, the ticket office, the DEPARTURES board, the station master's office, and a plain wall behind the stalls
    // with the drinking-water tap and the fire buckets at the east end
    static void BuildStationBuilding()
    {
        Transform b = new GameObject("Station Building").transform;
        float midZ = (BuildingFrontZ + BuildingBackZ) / 2f, depth = BuildingFrontZ - BuildingBackZ;

        // Two solid blocks either side of the open waiting room, and the roof over the whole building
        Block(b, WallCream, BuildingMinX, WaitingRoomMinX, BuildingBackZ, BuildingFrontZ, 0f, BuildingHeight);
        Block(b, WallCream, WaitingRoomMaxX, BuildingMaxX, BuildingBackZ, BuildingFrontZ, 0f, BuildingHeight);
        Shapes.Part(PrimitiveType.Cube, "Building Roof Tiles", new Vector3(0f, BuildingHeight + 0.1f, midZ), new Vector3(BuildingMaxX - BuildingMinX + 0.4f, 0.2f, depth + 0.4f), RoofTiles, b, false, 0.2f);
        foreach (float x0 in new[] { BuildingMinX, WaitingRoomMaxX })
        {
            float x1 = x0 == BuildingMinX ? WaitingRoomMinX : BuildingMaxX;
            Shapes.Part(PrimitiveType.Cube, "Dado Paint", new Vector3((x0 + x1) / 2f, 0.5f, BuildingFrontZ + 0.005f), new Vector3(x1 - x0, 1f, 0.01f), DadoRed, b, false, 0.2f);
        }

        BuildWaitingRoom(b);

        // The parcel office: a grey roller shutter and its sign
        Shapes.Part(PrimitiveType.Cube, "Parcel Shutter", new Vector3(-17f, 1.2f, BuildingFrontZ + 0.012f), new Vector3(2.6f, 2.4f, 0.02f), new Color(0.55f, 0.57f, 0.6f), b, false, 0.6f);
        for (float y = 0.15f; y < 2.4f; y += 0.15f)
            Shapes.Part(PrimitiveType.Cube, "Shutter Line", new Vector3(-17f, y, BuildingFrontZ + 0.024f), new Vector3(2.6f, 0.015f, 0.005f), new Color(0.42f, 0.44f, 0.47f), b, false, 0.5f);
        WallSign(b, new Vector3(-17f, 2.95f, BuildingFrontZ), "PARCEL OFFICE", 2.6f, Cream, DoorGreen);

        // The ticket office window: a frame, dark glass with bars, a little ledge, and the TICKETS sign
        Vector3 window = new Vector3(TicketLedgeTop.x, 1.45f, BuildingFrontZ);
        Shapes.Part(PrimitiveType.Cube, "Ticket Window Frame", window + new Vector3(0f, 0f, 0.015f), new Vector3(1.3f, 0.95f, 0.03f), DoorGreen, b, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Ticket Window Glass", window + new Vector3(0f, 0f, 0.035f), new Vector3(1.1f, 0.75f, 0.01f), new Color(0.18f, 0.22f, 0.26f), b, false, 0.9f);
        for (float x = -0.45f; x <= 0.46f; x += 0.15f)
            Shapes.Part(PrimitiveType.Cube, "Window Bar", window + new Vector3(x, 0f, 0.045f), new Vector3(0.02f, 0.75f, 0.01f), SteelGrey, b, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Ticket Ledge Wood", TicketLedgeTop + new Vector3(0f, -0.025f, 0f), new Vector3(1.3f, 0.05f, 0.3f), CounterWood, b, true, 0.3f);
        WallSign(b, new Vector3(TicketLedgeTop.x, 2.6f, BuildingFrontZ), "TICKETS", 1.6f, Cream, DoorGreen);

        // The DEPARTURES board: a dark green board with white chalk-like letters
        TimetableBoard = SchoolProps.OnSurface(b, "Departures Board", TimetableCentre + new Vector3(0f, 0f, 0.03f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Board Frame Wood", new Vector3(0f, 0f, 0.01f), new Vector3(2.8f, 1.8f, 0.02f), CounterWood * 0.8f, TimetableBoard, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Board Paint", new Vector3(0f, 0f, -0.002f), new Vector3(2.6f, 1.6f, 0.01f), new Color(0.12f, 0.25f, 0.2f), TimetableBoard, false, 0.2f);
        SchoolProps.Write(TimetableBoard, "DEPARTURES", new Vector2(0f, 0.6f), 0.16f, RailwayProps.SignYellow).transform.localPosition += new Vector3(0f, 0f, -0.006f);
        SchoolProps.Write(TimetableBoard, "TIME     TRAIN               PLATFORM", new Vector2(0f, 0.36f), 0.075f, new Color(0.8f, 0.85f, 0.8f)).transform.localPosition += new Vector3(0f, 0f, -0.006f);
        TimetableTimes = SchoolProps.Write(TimetableBoard, UsualTimetable, new Vector2(0f, -0.2f), 0.11f, Color.white).transform;
        TimetableTimes.localPosition += new Vector3(0f, 0f, -0.006f);

        // The station master's office: a green door with a brass knob and a sign, and the brass whistle hook
        Shapes.Part(PrimitiveType.Cube, "Office Door", new Vector3(OfficeDoorX, 1.1f, BuildingFrontZ + 0.015f), new Vector3(1.0f, 2.2f, 0.03f), DoorGreen, b, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Door Knob Brass", new Vector3(OfficeDoorX + 0.35f, 1.05f, BuildingFrontZ + 0.05f), Vector3.one * 0.07f, Brass, b, false, 0.9f);
        WallSign(b, new Vector3(OfficeDoorX, 2.55f, BuildingFrontZ), "STATION MASTER", 1.9f, Cream, DoorGreen);
        Shapes.Part(PrimitiveType.Cube, "Hook Plate Brass", new Vector3(WhistleHook.x, WhistleHook.y, BuildingFrontZ + 0.01f), new Vector3(0.08f, 0.12f, 0.02f), Brass, b, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Hook Brass", new Vector3(WhistleHook.x, WhistleHook.y - 0.03f, BuildingFrontZ + 0.05f), new Vector3(0.015f, 0.04f, 0.015f), Brass, new Vector3(90f, 0f, 0f), b, false, 0.9f);

        // A few posters on the wall behind the stalls, and the drinking-water tap with its basin and sign
        WallSign(b, new Vector3(12.0f, 3.5f, BuildingFrontZ), "VISIT THE HILLS!", 1.8f, new Color(0.3f, 0.6f, 0.85f), Color.white);
        Shapes.Part(PrimitiveType.Cube, "Basin Steel", new Vector3(WaterTap.x, 0.75f, BuildingFrontZ + 0.2f), new Vector3(0.7f, 0.1f, 0.4f), SteelGrey, b, true, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap Pipe Brass", new Vector3(WaterTap.x, WaterTap.y, BuildingFrontZ + 0.06f), new Vector3(0.04f, 0.06f, 0.04f), Brass, new Vector3(90f, 0f, 0f), b, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap Spout Brass", WaterTap + new Vector3(0f, -0.05f, 0.04f), new Vector3(0.03f, 0.05f, 0.03f), Brass, b, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Tap Handle", WaterTap + new Vector3(0f, 0.05f, 0f), new Vector3(0.08f, 0.015f, 0.02f), FireRed, b, false, 0.5f);
        WallSign(b, new Vector3(WaterTap.x, 1.6f, BuildingFrontZ), "DRINKING WATER", 1.6f, Color.white, new Color(0.2f, 0.45f, 0.8f));

        // The red fire buckets on their stand
        Vector3 f = FireBucketsSpot;
        Shapes.Part(PrimitiveType.Cube, "Fire Stand", f + new Vector3(0f, 1.0f, 0.2f), new Vector3(1.3f, 0.08f, 0.15f), FireRed, b, false, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Fire Stand Leg", f + new Vector3(side * 0.6f, 0.5f, 0.2f), new Vector3(0.06f, 1f, 0.06f), FireRed, b, false, 0.4f);
        for (int i = 0; i < 4; i++)
        {
            Vector3 bucket = f + new Vector3(-0.45f + i * 0.3f, 0.78f, 0.12f);
            Shapes.Part(PrimitiveType.Cylinder, "Fire Bucket", bucket, new Vector3(0.24f, 0.13f, 0.24f), FireRed, b, false, 0.6f);
            Shapes.Part(PrimitiveType.Cylinder, "Fire Bucket Sand", bucket + new Vector3(0f, 0.12f, 0f), new Vector3(0.22f, 0.005f, 0.22f), new Color(0.85f, 0.75f, 0.55f), b, false, 0.05f);
        }
        WallSign(b, new Vector3(f.x, 1.5f, BuildingFrontZ), "FIRE", 0.8f, Color.white, FireRed);
    }

    // The waiting room: an open front with two pillars, cream walls, three benches along the back wall, a clock,
    // a sign, and a ceiling fan (RailwayMotion turns it)
    static void BuildWaitingRoom(Transform b)
    {
        Transform room = new GameObject("Waiting Room").transform;
        room.SetParent(b, false);
        const float Ceiling = 3.6f;
        float midX = (WaitingRoomMinX + WaitingRoomMaxX) / 2f;
        Block(room, WallCream, WaitingRoomMinX, WaitingRoomMaxX, BuildingBackZ, WaitingRoomBackZ, 0f, BuildingHeight);  // the back wall
        Block(room, WallCream, WaitingRoomMinX, WaitingRoomMaxX, WaitingRoomBackZ, BuildingFrontZ, Ceiling, BuildingHeight); // above the ceiling
        Shapes.Part(PrimitiveType.Cube, "Waiting Room Floor Tiles", new Vector3(midX, 0.004f, (WaitingRoomBackZ + BuildingFrontZ) / 2f), new Vector3(WaitingRoomMaxX - WaitingRoomMinX, 0.006f, BuildingFrontZ - WaitingRoomBackZ), new Color(0.78f, 0.72f, 0.62f), room, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Dado Paint", new Vector3(midX, 0.5f, WaitingRoomBackZ + 0.005f), new Vector3(WaitingRoomMaxX - WaitingRoomMinX, 1f, 0.01f), DadoRed, room, false, 0.2f);
        foreach (float x in new[] { -11.3f, -8.7f })
            Shapes.Part(PrimitiveType.Cube, "Waiting Room Pillar", new Vector3(x, Ceiling / 2f, BuildingFrontZ - 0.15f), new Vector3(0.35f, Ceiling, 0.35f), WallCream, room, true, 0.2f);
        WallSign(room, new Vector3(midX, Ceiling + 0.3f, BuildingFrontZ), "WAITING ROOM", 2.6f, Cream, DoorGreen);
        foreach (Vector3 bench in WaitingBenches)
            CarnivalProps.Bench(room, bench, 0f);
        SchoolProps.BuildWallClock(room, new Vector3(midX, 2.6f, WaitingRoomBackZ), Vector3.forward, 0.25f, 10, 0);
        CarnivalProps.Glow(room, new Vector3(midX, Ceiling - 0.4f, -8.5f), new Color(1f, 0.92f, 0.78f), 7f, 0.5f);

        // The ceiling fan: a rod and three long blades
        Shapes.Part(PrimitiveType.Cylinder, "Fan Rod", new Vector3(midX, Ceiling - 0.25f, -8.5f), new Vector3(0.04f, 0.25f, 0.04f), new Color(0.3f, 0.3f, 0.3f), room, false, 0.5f);
        Transform fan = new GameObject("Ceiling Fan").transform;
        fan.SetParent(room, false);
        fan.localPosition = new Vector3(midX, Ceiling - 0.55f, -8.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Fan Middle", Vector3.zero, new Vector3(0.2f, 0.06f, 0.2f), new Color(0.85f, 0.85f, 0.8f), fan, false, 0.5f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Fan Blade", Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0f, 0.55f), new Vector3(0.14f, 0.015f, 0.9f), new Color(0.85f, 0.85f, 0.8f), new Vector3(0f, i * 120f, 0f), fan, false, 0.5f);
        Motion.fan = fan;
    }

    // ================= Lata's tea stall =================

    // A little blue stall against the building with a striped awning: a wooden counter with the stove and big kettle,
    // a tray of tea glasses, a basket of samosas and jars of biscuits, the price list, and the LATA'S TEA sign
    static void BuildChaiStall()
    {
        Transform s = new GameObject("Chai Stall").transform;
        BuildStallFrame(s, 6.5f, 10.5f, -4.6f, StallBlue, new Color(1f, 0.55f, 0.15f), "LATA'S TEA");
        Vector3 top = ChaiCounterTop;

        // The stove with the big kettle on it
        Shapes.Part(PrimitiveType.Cube, "Stove", top + new Vector3(1.4f, 0.06f, -0.05f), new Vector3(0.4f, 0.12f, 0.3f), new Color(0.15f, 0.15f, 0.15f), s, false, 0.5f);
        GameObject flame = Shapes.Part(PrimitiveType.Cylinder, "Stove Flame", top + new Vector3(1.4f, 0.125f, -0.05f), new Vector3(0.16f, 0.01f, 0.16f), new Color(0.3f, 0.55f, 1f), s, false, 0.6f);
        Shapes.Glow(flame, new Color(0.15f, 0.3f, 0.8f));
        Shapes.Part(PrimitiveType.Cylinder, "Big Kettle Steel", top + new Vector3(1.4f, 0.27f, -0.05f), new Vector3(0.28f, 0.14f, 0.28f), SteelGrey, s, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Kettle Spout Steel", top + new Vector3(1.2f, 0.32f, -0.05f), new Vector3(0.035f, 0.1f, 0.035f), SteelGrey, new Vector3(0f, 0f, 50f), s, false, 0.9f);

        // The tray of tea glasses (a puzzle can take some away), the samosas, and two jars of biscuits
        ChaiGlasses = new GameObject("Chai Glasses").transform;
        ChaiGlasses.SetParent(s, false);
        Shapes.Part(PrimitiveType.Cube, "Tray Steel", top + new Vector3(-1.2f, 0.008f, 0f), new Vector3(0.5f, 0.015f, 0.32f), SteelGrey, ChaiGlasses, false, 0.9f);
        for (int i = 0; i < 6; i++)
            RailwayProps.ChaiGlass(ChaiGlasses, top + new Vector3(-1.38f + (i % 3) * 0.17f, 0.016f, -0.07f + (i / 3) * 0.14f), true);
        SamosaBasket = RailwayProps.SamosaBasket(s, top + new Vector3(0f, 0f, 0f), 6);
        for (int j = 0; j < 2; j++)
        {
            GameObject jar = Shapes.Part(PrimitiveType.Cylinder, "Biscuit Jar Glass", top + new Vector3(-0.55f + j * 0.18f, 0.11f, -0.1f), new Vector3(0.14f, 0.11f, 0.14f), new Color(0.85f, 0.92f, 0.95f), s, false, 0.95f);
            Shapes.SeeThrough(jar, 0.4f);
            Shapes.Part(PrimitiveType.Cylinder, "Biscuits", top + new Vector3(-0.55f + j * 0.18f, 0.08f, -0.1f), new Vector3(0.11f, 0.07f, 0.11f), new Color(0.85f, 0.65f, 0.35f), s, false, 0.2f);
        }

        // The price list on the front of the counter
        Transform price = SchoolProps.OnSurface(s, "Price List", new Vector3(top.x, 0.6f, -4.59f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Price Board Paint", new Vector3(0f, 0f, 0.005f), new Vector3(1.6f, 0.4f, 0.01f), Color.white, price, false, 0.2f);
        SchoolProps.Write(price, "TEA  10     SAMOSA  15", Vector2.zero, 0.1f, new Color(0.75f, 0.2f, 0.1f));
    }

    // ================= The bookstall =================

    // A bookstall against the building: a counter with comics and a little toy train on it, and shelves of colourful
    // books on the wall behind
    static void BuildBookstall()
    {
        Transform s = new GameObject("Bookstall").transform;
        BuildStallFrame(s, 11.1f, 15.9f, -4.8f, new Color(0.55f, 0.25f, 0.45f), new Color(0.95f, 0.85f, 0.3f), "BOOKS & TOYS");
        Vector3 top = BookCounterTop;
        Color[] covers = { new Color(0.85f, 0.2f, 0.2f), new Color(0.2f, 0.5f, 0.85f), new Color(0.95f, 0.8f, 0.2f), new Color(0.3f, 0.7f, 0.35f), new Color(0.6f, 0.3f, 0.7f), new Color(1f, 0.55f, 0.2f) };

        // Comics fanned out on the counter
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Cube, "Comic Paper", top + new Vector3(-1.6f + i * 0.28f, 0.006f + i * 0.002f, -0.05f), new Vector3(0.22f, 0.006f, 0.3f), covers[i % covers.Length], new Vector3(0f, -10f + i * 6f, 0f), s, false, 0.3f);
        // A little red toy train on the counter
        Vector3 toy = top + new Vector3(1.4f, 0f, -0.05f);
        Shapes.Part(PrimitiveType.Cube, "Toy Train Paint", toy + new Vector3(0f, 0.05f, 0f), new Vector3(0.22f, 0.07f, 0.09f), new Color(0.85f, 0.15f, 0.15f), s, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Toy Chimney Paint", toy + new Vector3(0.07f, 0.11f, 0f), new Vector3(0.03f, 0.03f, 0.03f), Black, s, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Toy Cab Paint", toy + new Vector3(-0.07f, 0.12f, 0f), new Vector3(0.08f, 0.08f, 0.09f), new Color(0.2f, 0.4f, 0.85f), s, false, 0.6f);

        // Shelves of books on the wall behind
        BookRack = new GameObject("Book Rack").transform;
        BookRack.SetParent(s, false);
        for (int shelf = 0; shelf < 3; shelf++)
        {
            float y = 1.3f + shelf * 0.45f;
            Shapes.Part(PrimitiveType.Cube, "Shelf Wood", new Vector3(top.x, y, BuildingFrontZ + 0.15f), new Vector3(4.4f, 0.03f, 0.28f), CounterWood, BookRack, false, 0.3f);
            for (float x = top.x - 2.1f; x < top.x + 2.1f; x += Rand(0.07f, 0.11f))
            {
                float h = Rand(0.22f, 0.34f);
                Shapes.Part(PrimitiveType.Cube, "Book Cover", new Vector3(x, y + 0.015f + h / 2f, BuildingFrontZ + 0.15f), new Vector3(0.055f, h, 0.2f), covers[(int)(Rand(0f, 5.99f))], BookRack, false, 0.3f);
            }
        }
    }

    // A stall's frame: low side walls, a counter across the front, posts, a striped awning and a sign on top.
    // x0..x1 = its width along the building, front = the z of its counter's front
    static void BuildStallFrame(Transform s, float x0, float x1, float front, Color paint, Color stripe, string name)
    {
        float mid = (x0 + x1) / 2f;
        float depth = front - BuildingFrontZ;        // from the wall out to the front of the counter
        const float AwningOverhang = 0.3f;           // the awning reaches a little past the counter
        Shapes.Part(PrimitiveType.Cube, "Stall Counter", new Vector3(mid, 0.47f, front - 0.2f), new Vector3(x1 - x0 - 0.2f, 0.94f, 0.4f), paint, s, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Counter Top Wood", new Vector3(mid, 0.97f, front - 0.25f), new Vector3(x1 - x0 - 0.1f, 0.06f, 0.6f), CounterWood, s, false, 0.4f);
        foreach (float x in new[] { x0, x1 })
        {
            Shapes.Part(PrimitiveType.Cube, "Stall Side", new Vector3(x, 0.5f, BuildingFrontZ + depth / 2f), new Vector3(0.1f, 1f, depth), paint, s, true, 0.4f);
            Shapes.Part(PrimitiveType.Cube, "Stall Post", new Vector3(x, 1.75f, front), new Vector3(0.08f, 1.5f, 0.08f), paint * 0.85f, s, false, 0.4f);
        }
        // The striped awning, sloping down from the wall to past the counter
        int stripes = Mathf.RoundToInt((x1 - x0) / 0.4f);
        float w = (x1 - x0) / stripes;
        float awningDepth = depth + AwningOverhang;
        for (int i = 0; i < stripes; i++)
            Shapes.Part(PrimitiveType.Cube, "Awning Cloth", new Vector3(x0 + w * (i + 0.5f), 2.45f, BuildingFrontZ + awningDepth / 2f), new Vector3(w, 0.03f, awningDepth), i % 2 == 0 ? stripe : Color.white, new Vector3(12f, 0f, 0f), s, false, 0.2f);
        WallSign(s, new Vector3(mid, 3.05f, BuildingFrontZ), name, Mathf.Min(x1 - x0 - 0.4f, 3.2f), stripe, Black);
    }

    // ================= On the platform =================

    // Benches facing the train, bins, the weighing machine, the luggage trolley, platform-number signs, the yellow-line
    // warnings painted on the floor, and a few pigeons pecking about
    static void BuildPlatformThings()
    {
        Transform p = new GameObject("Platform Things").transform;
        foreach (Vector3 bench in PlatformBenches) CarnivalProps.Bench(p, bench, 0f);
        foreach (Vector3 bin in Bins) CarnivalProps.Bin(p, bin, DoorGreen);

        // The red weighing machine ("Weigh yourself!") with its round dial
        WeighingMachine = new GameObject("Weighing Machine").transform;
        WeighingMachine.SetParent(p, false);
        WeighingMachine.localPosition = WeighingMachineSpot;
        Shapes.Part(PrimitiveType.Cube, "Scale Plate", new Vector3(0f, 0.06f, 0.15f), new Vector3(0.5f, 0.12f, 0.45f), new Color(0.3f, 0.3f, 0.3f), WeighingMachine, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Scale Column", new Vector3(0f, 0.8f, -0.12f), new Vector3(0.4f, 1.6f, 0.25f), FireRed, WeighingMachine, true, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Scale Dial Face", new Vector3(0f, 1.35f, 0.01f), new Vector3(0.3f, 0.01f, 0.3f), Color.white, new Vector3(90f, 0f, 0f), WeighingMachine, false, 0.6f);
        Transform dial = SchoolProps.OnSurface(WeighingMachine, "Scale Words", new Vector3(0f, 1.0f, 0.006f), Vector3.forward);
        SchoolProps.Write(dial, "WEIGH\nYOURSELF!", Vector2.zero, 0.05f, Color.white);

        // The flat luggage trolley: a wooden deck on four wheels, with a handle at the west end
        LuggageTrolley = new GameObject("Luggage Trolley").transform;
        LuggageTrolley.SetParent(p, false);
        LuggageTrolley.localPosition = TrolleySpot;
        Shapes.Part(PrimitiveType.Cube, "Trolley Deck Wood", new Vector3(0f, TrolleyDeckY - 0.03f, 0f), new Vector3(1.8f, 0.06f, 0.9f), CounterWood, LuggageTrolley, true, 0.3f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cylinder, "Trolley Wheel", new Vector3(x * 0.7f, 0.15f, z * 0.42f), new Vector3(0.3f, 0.03f, 0.3f), Black, new Vector3(90f, 0f, 0f), LuggageTrolley, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Trolley Handle", new Vector3(-1.05f, 0.85f, 0f), new Vector3(0.04f, 0.45f, 0.04f), SteelGrey, new Vector3(90f, 0f, 0f), LuggageTrolley, false, 0.8f);
        for (int z = -1; z <= 1; z += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Trolley Handle", new Vector3(-0.98f, 0.65f, z * 0.45f), new Vector3(0.03f, 0.22f, 0.03f), SteelGrey, new Vector3(0f, 0f, 20f), LuggageTrolley, false, 0.8f);

        // Platform-number signs at both ends, and "please stand behind the yellow line" painted on the floor
        foreach (float x in new[] { PlatformMinX + 1.2f, PlatformMaxX - 1.2f })
            RailwayProps.StationSign(p, new Vector3(x, 0f, -0.5f), Vector3.back, 1.9f, "PLATFORM 1", 1.4f);
        foreach (float x in new[] { -7f, 11f })
        {
            Transform words = SchoolProps.FlatOn(p, "Floor Words", new Vector3(x, 0.013f, 1.1f), 0f);
            SchoolProps.Write(words, "PLEASE STAND BEHIND THE YELLOW LINE", Vector2.zero, 0.11f, RailwayProps.SignYellow);
        }

        // A few pigeons pecking about (RailwayMotion bobs their heads)
        Vector3[] pigeons = { new Vector3(-6.2f, 0f, -1.2f), new Vector3(3.6f, 0f, 0.3f), new Vector3(12.4f, 0f, -1.6f), new Vector3(-18.2f, 0f, 0.1f) };
        for (int i = 0; i < pigeons.Length; i++)
        {
            RailwayProps.Pigeon(p, pigeons[i], i * 95f, out Transform head);
            Motion.pigeonHeads.Add(head);
        }
    }

    // ================= Small helpers =================

    // A solid block of the building from (x0, z0) to (x1, z1), from y0 up to y1
    static void Block(Transform parent, Color color, float x0, float x1, float z0, float z1, float y0, float y1)
    {
        Shapes.Part(PrimitiveType.Cube, "Building Wall", new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, (z0 + z1) / 2f), new Vector3(x1 - x0, y1 - y0, z1 - z0), color, parent, true, 0.15f);
    }

    // A sign board on the front of the building (facing the platform)
    static void WallSign(Transform parent, Vector3 centre, string text, float width, Color board, Color ink)
    {
        CarnivalProps.Sign(parent, new Vector3(centre.x, centre.y, BuildingFrontZ + 0.03f), Vector3.forward, new Vector2(width, 0.4f), text, board, ink, 0.17f);
    }
}
