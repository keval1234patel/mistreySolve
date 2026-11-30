using UnityEngine;

// The inside of every room of Sunrise Public School (the other half of SchoolBuilder):
//   Class 5B     - a raised platform with the teacher's desk, the blackboard, rows of wooden desks
//                  with benches, a steel cupboard, charts on the walls, a clock and ceiling fans
//   Science Lab  - two long black-topped lab benches with sinks and equipment, Mr. Bones the skeleton,
//                  a shelf of jars, and the science-fair table with the projects for tomorrow
//   Principal's office - a big desk, the trophy cabinet with glass doors, bookshelf and visitor chairs
//   Staff room   - a long table with chairs, a tea corner and the teachers' lockers
public static partial class SchoolBuilder
{
    // ---------- Class 5B ----------
    public const float DaisTop = FloorY + 0.15f;                           // the teacher's raised platform
    public static readonly Vector3 TeacherDeskTop = new Vector3(-11.5f, DaisTop + 0.76f, 7f);
    public static readonly Vector3 TeacherChairSpot = new Vector3(-12.25f, DaisTop, 7f); // faces east, towards the class
    public const float BlackboardFaceX = MinX + WallThickness / 2f + 0.04f; // the front of the blackboard
    public static readonly Vector3 BlackboardCentre = new Vector3(BlackboardFaceX, FloorY + 1.75f, 7f);
    public static readonly float[] DeskRowsX = { -9.3f, -7.9f, -6.5f, -5.1f }; // front row (nearest the board) first
    public static readonly float[] DeskColumnsZ = { 4.45f, 7f, 9.55f };        // south, middle and north column
    public const float DeskWidth = 1.0f;                                       // each dual desk, along Z (two children side by side)

    // Where people stand in the two aisles between the desk columns: right beside the desks on the
    // aisle's south side, not in the middle, so the player can always walk past them (the aisles are ~1.55 m wide)
    public const float SouthAisleStandZ = 5.25f;  // aisle between the south and middle columns
    public const float NorthAisleStandZ = 7.8f;   // aisle between the middle and north columns
    public const float DeskTopY = FloorY + 0.72f;
    public static readonly Vector3 CupboardSpot = new Vector3(-12.6f, FloorY, 10.35f);  // the steel cupboard (its doors face east)
    public const float CupboardHeight = 1.9f;

    // The top of one student desk (row 0 = front row), and the bench seat behind it
    public static Vector3 DeskTop(int row, int column) => new Vector3(DeskRowsX[row], DeskTopY, DeskColumnsZ[column]);
    public static Vector3 BenchSeat(int row, int column) => new Vector3(DeskRowsX[row] + 0.5f, FloorY + 0.42f, DeskColumnsZ[column]);

    // ---------- Science lab ----------
    public static readonly float[] LabBenchesZ = { 5.6f, 8.3f };
    public const float LabBenchTopY = FloorY + 0.9f;
    public static readonly Vector3 SkeletonSpot = new Vector3(3.3f, FloorY, 10.2f);
    public static readonly Vector3 ScienceTableTop = new Vector3(-1.6f, FloorY + 0.75f, 10.0f);
    public static readonly Vector3 VolcanoSpot = new Vector3(-1.95f, FloorY + 0.75f, 10.0f);

    // ---------- Principal's office ----------
    public static readonly Vector3 OfficeDeskTop = new Vector3(6.5f, FloorY + 0.78f, 8.4f);
    public const float TrophyCabinetFrontX = 4.55f;                                     // the glass doors (facing east)
    public static readonly Vector3 TrophyShelfMiddle = new Vector3(4.33f, FloorY + 1.0f, 9.2f); // where the cricket trophy stands

    // ---------- Staff room ----------
    public static readonly Vector3 StaffTableTop = new Vector3(11f, FloorY + 0.76f, 7.4f);

    // ---------- Things a puzzle can change (filled in every time the school is built) ----------
    public static Transform Blackboard { get; private set; }            // a surface on the board to draw on (x = north, y = up)
    public static SchoolProps.WallClock ClassroomClock { get; private set; }
    public static Transform CupboardLeftDoor { get; private set; }      // the steel cupboard's doors (turn them to open)
    public static Transform CupboardRightDoor { get; private set; }
    public static Transform Skeleton { get; private set; }              // Mr. Bones on his stand in the lab
    public static Transform Volcano { get; private set; }               // Meera's volcano on the science-fair table
    public static Transform CricketTrophy { get; private set; }         // the cricket trophy in the office cabinet
    public static Transform AttendanceRegister { get; private set; }    // Mrs. Sharma's red register on her desk

    // The colour of Mrs. Sharma's attendance register
    public static readonly Color RegisterRed = new Color(0.72f, 0.12f, 0.12f);

    // Colours used inside the rooms
    static readonly Color DeskWood = new Color(0.62f, 0.42f, 0.24f);
    static readonly Color LabTop = new Color(0.12f, 0.12f, 0.13f);
    static readonly Color CupboardGrey = new Color(0.55f, 0.6f, 0.62f);
    static readonly Color BoardGreen = new Color(0.13f, 0.27f, 0.2f);

    // Open the steel cupboard's doors by this many degrees (0 = closed)
    public static void OpenCupboard(float degrees)
    {
        CupboardLeftDoor.localRotation = Quaternion.Euler(0f, degrees, 0f);
        CupboardRightDoor.localRotation = Quaternion.Euler(0f, -degrees, 0f);
    }

    // ================= Class 5B =================

    static void BuildClassroom()
    {
        Transform room = new GameObject("Class 5B").transform;
        const float West = MinX + WallThickness / 2f, East = ClassroomEastX - WallThickness / 2f;
        const float South = RoomFrontZ + WallThickness / 2f, North = RoomBackZ - WallThickness / 2f;

        // Grey stone-chip floor with a pattern of lines
        RoomFloor(room, West, East, South, North, new Color(0.62f, 0.62f, 0.6f), 1.0f);

        // The teacher's platform, desk and chair, and the blackboard on the west wall
        Shapes.Part(PrimitiveType.Cube, "Dais", new Vector3(-11.75f, FloorY + 0.075f, 7f), new Vector3(2.3f, 0.15f, 5.4f), new Color(0.5f, 0.35f, 0.22f), room, true, 0.25f);
        TeacherDesk(room, new Vector3(TeacherDeskTop.x, DaisTop, TeacherDeskTop.z));
        SchoolProps.Chair(room, TeacherChairSpot, 90f, DeskWood * 0.9f);
        BuildBlackboard(room);
        ClassroomClock = SchoolClock(room, new Vector3(West, FloorY + 2.75f, 7f), Vector3.right, 0.2f);

        // Four rows of desks in three columns, all facing the blackboard (west)
        for (int row = 0; row < DeskRowsX.Length; row++)
            for (int column = 0; column < DeskColumnsZ.Length; column++)
                StudentDesk(room, new Vector3(DeskRowsX[row], FloorY, DeskColumnsZ[column]), row * 3 + column);

        BuildSteelCupboard(room);

        // Charts on the walls
        WallChart(room, new Vector3(-8f, FloorY + 1.9f, North), Vector3.back, new Vector2(1.4f, 0.9f), new Color(1f, 0.95f, 0.75f), "A B C D E F G\nH I J K L M N\nO P Q R S T U\nV W X Y Z", 0.11f);
        WallChart(room, new Vector3(-11.8f, FloorY + 1.9f, North), Vector3.back, new Vector2(1.2f, 0.85f), new Color(0.12f, 0.12f, 0.3f), "OUR SOLAR\nSYSTEM", 0.12f, Color.white);
        DrawPlanetsOn(room, new Vector3(-11.8f, FloorY + 1.9f, North));
        BuildWorldMap(room, new Vector3(-4.2f, FloorY + 1.9f, North));
        WallChart(room, new Vector3(East, FloorY + 1.9f, 7f), Vector3.left, new Vector2(1.3f, 0.9f), Color.white,
            "TIME TABLE - 5B\nMon  Maths  English\nTue  Science  Art\nWed  Hindi  Sports", 0.07f);
        WallChart(room, new Vector3(East, FloorY + 1.9f, 9.2f), Vector3.left, new Vector2(0.9f, 0.8f), new Color(0.85f, 0.95f, 0.85f),
            "CLASS RULES\n1. Be kind\n2. Listen\n3. Keep it tidy!", 0.075f);

        // Little plants on the inside window sills, a dustbin by the door, ceiling fans and lights
        foreach (float x in new[] { -10.5f, -7.5f })
            SmallPlant(room, new Vector3(x + 0.35f, FloorY + WindowSill + 0.04f, South + 0.1f));
        Dustbin(room, new Vector3(-3.55f, FloorY, 3.6f), new Color(0.85f, 0.5f, 0.1f));
        CeilingFan(room, new Vector3(-9.2f, FloorY + RoomHeight, 5.8f));
        CeilingFan(room, new Vector3(-6.2f, FloorY + RoomHeight, 8.2f));
        RoomLight(room, new Vector3(-9.5f, FloorY + 2.9f, 7f), 8f, 0.9f);
        RoomLight(room, new Vector3(-5.5f, FloorY + 2.9f, 7f), 8f, 0.9f);
    }

    // The teacher's wooden desk with a register, a pen stand, a box of chalk and a pile of exercise books
    static void TeacherDesk(Transform parent, Vector3 floorSpot)
    {
        const float Height = 0.76f;
        Shapes.Part(PrimitiveType.Cube, "Teacher Desk Top", floorSpot + new Vector3(0f, Height - 0.02f, 0f), new Vector3(0.75f, 0.04f, 1.4f), DeskWood, parent, true, 0.35f);
        Shapes.Part(PrimitiveType.Cube, "Desk Front Panel", floorSpot + new Vector3(0.33f, Height / 2f, 0f), new Vector3(0.03f, Height - 0.06f, 1.36f), DeskWood * 0.85f, parent, true, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Desk Side", floorSpot + new Vector3(0f, Height / 2f, side * 0.68f), new Vector3(0.7f, Height - 0.04f, 0.04f), DeskWood * 0.85f, parent, false, 0.3f);

        Vector3 top = floorSpot + Vector3.up * Height;
        AttendanceRegister = SchoolProps.ClosedBook(parent, top + new Vector3(-0.1f, 0f, -0.35f), 90f, RegisterRed, "ATTENDANCE");
        Shapes.Part(PrimitiveType.Cylinder, "Pen Stand", top + new Vector3(-0.2f, 0.06f, 0.5f), new Vector3(0.07f, 0.06f, 0.07f), new Color(0.2f, 0.45f, 0.7f), parent, false, 0.5f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Pen", top + new Vector3(-0.2f + (i - 1) * 0.012f, 0.15f, 0.5f), new Vector3(0.01f, 0.07f, 0.01f), i == 0 ? new Color(0.85f, 0.1f, 0.1f) : SchoolProps.Ink, new Vector3(0f, 0f, (i - 1) * 8f), parent, false);
        Shapes.Part(PrimitiveType.Cube, "Chalk Box", top + new Vector3(0.05f, 0.025f, 0.45f), new Vector3(0.1f, 0.05f, 0.14f), Color.white, parent, false);
        for (int i = 0; i < 4; i++)
            SchoolProps.ClosedBook(parent, top + new Vector3(0.05f, 0.012f * i, 0.1f), 90f + i * 4f, i % 2 == 0 ? new Color(0.85f, 0.45f, 0.1f) : new Color(0.25f, 0.5f, 0.3f), "");
    }

    // The green blackboard in a wooden frame, with a chalk ledge, chalk and a duster
    static void BuildBlackboard(Transform parent)
    {
        const float Width = 3.6f, Height = 1.2f;
        Vector3 centre = BlackboardCentre;
        Shapes.Part(PrimitiveType.Cube, "Board Frame", centre + new Vector3(-0.025f, 0f, 0f), new Vector3(0.04f, Height + 0.12f, Width + 0.12f), FrameWood, parent, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Blackboard", centre + new Vector3(-0.015f, 0f, 0f), new Vector3(0.03f, Height, Width), BoardGreen, parent, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Chalk Ledge", centre + new Vector3(0.04f, -Height / 2f - 0.05f, 0f), new Vector3(0.1f, 0.03f, Width), FrameWood, parent, false, 0.3f);

        // Faint smudges where the board has been wiped before, and today's date in the corner
        Blackboard = SchoolProps.OnSurface(parent, "Blackboard Surface", centre, Vector3.right);
        for (int i = 0; i < 6; i++)
            SchoolProps.Line(Blackboard, new Vector2(Rand(-1.5f, 1.5f), Rand(-0.45f, 0.45f)), new Vector2(Rand(-1.5f, 1.5f), Rand(-0.45f, 0.45f)), Rand(0.08f, 0.16f), BoardGreen * 1.25f, 0.001f);
        SchoolProps.Write(Blackboard, "Date: 14 July", new Vector2(1.25f, 0.48f), 0.07f, SchoolProps.ChalkWhite);

        // Chalk pieces and a duster on the ledge
        Vector3 ledge = centre + new Vector3(0.05f, -Height / 2f - 0.03f, 0f);
        SchoolProps.Chalk(parent, ledge + new Vector3(0f, 0.008f, -1.2f), 0f, SchoolProps.ChalkWhite);
        SchoolProps.Chalk(parent, ledge + new Vector3(0f, 0.008f, -1.1f), 10f, SchoolProps.ChalkWhite);
        Shapes.Part(PrimitiveType.Cube, "Duster", ledge + new Vector3(0f, 0.025f, 1.1f), new Vector3(0.06f, 0.04f, 0.14f), new Color(0.35f, 0.22f, 0.12f), parent, false);
        Shapes.Part(PrimitiveType.Cube, "Duster Felt", ledge + new Vector3(0f, 0.004f, 1.1f), new Vector3(0.062f, 0.008f, 0.142f), new Color(0.85f, 0.85f, 0.82f), parent, false);
    }

    // One dual desk (for two children) with its bench behind it. index makes each desk's books a little different.
    static void StudentDesk(Transform parent, Vector3 floorSpot, int index)
    {
        Transform desk = new GameObject("Student Desk").transform;
        desk.SetParent(parent, false);
        desk.localPosition = floorSpot;
        const float TopHeight = 0.72f, Width = DeskWidth, Depth = 0.45f;

        // The desk: a sloping top with a book shelf under it and a front panel facing the board
        Shapes.Part(PrimitiveType.Cube, "Desk Top", new Vector3(0f, TopHeight - 0.015f, 0f), new Vector3(Depth, 0.03f, Width), DeskWood, desk, true, 0.35f);
        Shapes.Part(PrimitiveType.Cube, "Desk Shelf", new Vector3(0.02f, TopHeight - 0.18f, 0f), new Vector3(Depth - 0.06f, 0.02f, Width - 0.06f), DeskWood * 0.8f, desk, false);
        Shapes.Part(PrimitiveType.Cube, "Desk Front", new Vector3(-Depth / 2f + 0.015f, TopHeight / 2f, 0f), new Vector3(0.03f, TopHeight - 0.03f, Width), DeskWood * 0.85f, desk, true, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Desk Side", new Vector3(0f, TopHeight / 2f, side * (Width / 2f - 0.02f)), new Vector3(Depth, TopHeight - 0.03f, 0.04f), DeskWood * 0.85f, desk, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Pen Groove", new Vector3(0.18f, TopHeight + 0.001f, 0f), new Vector3(0.03f, 0.002f, Width - 0.1f), DeskWood * 0.7f, desk, false);

        // The bench behind the desk
        Shapes.Part(PrimitiveType.Cube, "Bench Seat", new Vector3(0.5f, 0.42f, 0f), new Vector3(0.3f, 0.04f, Width), DeskWood, desk, true, 0.35f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Bench Leg", new Vector3(0.5f, 0.2f, side * (Width / 2f - 0.05f)), new Vector3(0.26f, 0.4f, 0.04f), DeskWood * 0.85f, desk, false);

        // A few books on the shelf under the desk, different on every desk
        Color[] covers = { new Color(0.8f, 0.3f, 0.2f), new Color(0.2f, 0.45f, 0.75f), new Color(0.3f, 0.6f, 0.3f), new Color(0.9f, 0.75f, 0.2f) };
        for (int i = 0; i < 1 + index % 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Shelf Book", new Vector3(0.02f, TopHeight - 0.16f + i * 0.015f, -0.3f + i * 0.25f), new Vector3(0.22f, 0.014f, 0.17f), covers[(index + i) % covers.Length], desk, false);
    }

    // The steel cupboard (almirah) in the corner, with two doors on hinges, shelves inside and a handle
    static void BuildSteelCupboard(Transform parent)
    {
        Vector3 spot = CupboardSpot;
        const float Depth = 0.5f, Width = 0.9f;
        float frontX = spot.x + Depth / 2f;

        // The body: back, sides, top and bottom, so it is hollow inside
        Shapes.Part(PrimitiveType.Cube, "Cupboard Back", new Vector3(spot.x - Depth / 2f + 0.01f, FloorY + CupboardHeight / 2f, spot.z), new Vector3(0.02f, CupboardHeight, Width), CupboardGrey, parent, true, 0.55f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Cupboard Side", new Vector3(spot.x, FloorY + CupboardHeight / 2f, spot.z + side * (Width / 2f - 0.01f)), new Vector3(Depth, CupboardHeight, 0.02f), CupboardGrey, parent, true, 0.55f);
        Shapes.Part(PrimitiveType.Cube, "Cupboard Top", new Vector3(spot.x, FloorY + CupboardHeight - 0.01f, spot.z), new Vector3(Depth, 0.02f, Width), CupboardGrey, parent, true, 0.55f);
        Shapes.Part(PrimitiveType.Cube, "Cupboard Bottom", new Vector3(spot.x, FloorY + 0.06f, spot.z), new Vector3(Depth, 0.12f, Width), CupboardGrey * 0.85f, parent, true, 0.55f);
        for (int i = 1; i <= 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Cupboard Shelf", new Vector3(spot.x, FloorY + 0.12f + i * 0.43f, spot.z), new Vector3(Depth - 0.04f, 0.015f, Width - 0.04f), CupboardGrey * 0.95f, parent, false, 0.5f);

        // Things kept inside: piles of chart paper, a box of chalk, old exercise books
        Shapes.Part(PrimitiveType.Cube, "Chart Paper Pile", new Vector3(spot.x, FloorY + 1.42f, spot.z), new Vector3(0.38f, 0.05f, 0.6f), new Color(0.95f, 0.85f, 0.7f), parent, false);
        Shapes.Part(PrimitiveType.Cube, "Old Books", new Vector3(spot.x, FloorY + 1.03f, spot.z + 0.2f), new Vector3(0.3f, 0.12f, 0.3f), new Color(0.5f, 0.35f, 0.6f), parent, false);

        // Two doors, each turning on its hinge at the outer edge (opened by OpenCupboard)
        CupboardLeftDoor = CupboardDoor(parent, new Vector3(frontX, FloorY, spot.z - Width / 2f), 1f);
        CupboardRightDoor = CupboardDoor(parent, new Vector3(frontX, FloorY, spot.z + Width / 2f), -1f);
    }

    // One cupboard door. hinge = its outer edge; towardMiddle = +1 if the door reaches north from the hinge, -1 south.
    static Transform CupboardDoor(Transform parent, Vector3 hinge, float towardMiddle)
    {
        Transform door = new GameObject("Cupboard Door").transform;
        door.SetParent(parent, false);
        door.localPosition = hinge;
        const float DoorWidth = 0.45f;
        Shapes.Part(PrimitiveType.Cube, "Door Panel", new Vector3(0.012f, CupboardHeight / 2f, towardMiddle * DoorWidth / 2f), new Vector3(0.02f, CupboardHeight - 0.02f, DoorWidth - 0.01f), CupboardGrey * 1.05f, door, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Door Line", new Vector3(0.024f, CupboardHeight * 0.55f, towardMiddle * DoorWidth / 2f), new Vector3(0.004f, 0.02f, DoorWidth - 0.12f), CupboardGrey * 0.8f, door, false);
        Shapes.Part(PrimitiveType.Cube, "Door Handle", new Vector3(0.035f, 1.05f, towardMiddle * (DoorWidth - 0.05f)), new Vector3(0.02f, 0.18f, 0.025f), new Color(0.85f, 0.85f, 0.88f), door, false, 0.9f);
        return door;
    }

    // A painted chart on a wall: coloured paper with writing on it
    static void WallChart(Transform parent, Vector3 centre, Vector3 outward, Vector2 size, Color paper, string text, float letterHeight)
    {
        WallChart(parent, centre, outward, size, paper, text, letterHeight, SchoolProps.Ink);
    }

    // A chart with a chosen ink colour
    static void WallChart(Transform parent, Vector3 centre, Vector3 outward, Vector2 size, Color paper, string text, float letterHeight, Color ink)
    {
        Transform chart = SchoolProps.OnSurface(parent, "Wall Chart", centre, outward);
        Shapes.Part(PrimitiveType.Cube, "Chart Paper", new Vector3(0f, 0f, -0.002f), new Vector3(size.x, size.y, 0.004f), paper, chart, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Chart Border", new Vector3(0f, 0f, -0.001f), new Vector3(size.x + 0.04f, size.y + 0.04f, 0.002f), Maroon, chart, false);
        if (text != "") SchoolProps.Write(chart, text, new Vector2(0f, 0.02f), letterHeight, ink).transform.localPosition += new Vector3(0f, 0f, -0.002f);
    }

    // Little coloured planets on the solar-system chart
    static void DrawPlanetsOn(Transform parent, Vector3 chartCentre)
    {
        Transform chart = SchoolProps.OnSurface(parent, "Planets", chartCentre, Vector3.back);
        Color[] planets = { new Color(1f, 0.8f, 0.2f), new Color(0.6f, 0.6f, 0.6f), new Color(0.95f, 0.7f, 0.4f), new Color(0.3f, 0.5f, 0.9f), new Color(0.85f, 0.35f, 0.2f), new Color(0.9f, 0.75f, 0.55f) };
        for (int i = 0; i < planets.Length; i++)
        {
            float size = i == 0 ? 0.14f : 0.04f + (i % 3) * 0.02f;
            Shapes.Part(PrimitiveType.Sphere, "Planet", new Vector3(-0.48f + i * 0.18f, -0.25f, -0.01f), new Vector3(size, size, 0.01f), planets[i], chart, false, 0.3f);
        }
    }

    // A world map: blue sea with green and brown land shapes
    static void BuildWorldMap(Transform parent, Vector3 centre)
    {
        Transform map = SchoolProps.OnSurface(parent, "World Map", centre, Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Map Frame", new Vector3(0f, 0f, -0.002f), new Vector3(1.24f, 0.78f, 0.004f), FrameWood, map, false);
        Shapes.Part(PrimitiveType.Cube, "Sea", new Vector3(0f, 0f, -0.005f), new Vector3(1.18f, 0.72f, 0.002f), new Color(0.45f, 0.65f, 0.9f), map, false);
        Vector3[] land = { new Vector3(-0.38f, 0.12f, 0.22f), new Vector3(-0.3f, -0.18f, 0.12f), new Vector3(0.05f, 0.1f, 0.18f), new Vector3(0.08f, -0.12f, 0.12f), new Vector3(0.3f, 0.12f, 0.26f), new Vector3(0.42f, -0.22f, 0.1f) };
        foreach (Vector3 l in land)
            Shapes.Part(PrimitiveType.Sphere, "Land", new Vector3(l.x, l.y, -0.008f), new Vector3(l.z * 1.4f, l.z, 0.003f), new Color(0.45f, 0.65f, 0.3f), map, false);
        SchoolProps.Write(map, "WORLD MAP", new Vector2(0f, 0.3f), 0.06f, Color.white).transform.localPosition += new Vector3(0f, 0f, -0.006f);
    }

    // A small potted plant (on a window sill)
    static void SmallPlant(Transform parent, Vector3 position)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Small Pot", position + new Vector3(0f, 0.06f, 0f), new Vector3(0.12f, 0.06f, 0.12f), new Color(0.75f, 0.38f, 0.22f), parent, false, 0.2f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Small Leaves", position + new Vector3(Mathf.Cos(i * 1.6f) * 0.04f, 0.16f + i * 0.02f, Mathf.Sin(i * 1.6f) * 0.04f), new Vector3(0.09f, 0.08f, 0.09f), Leaves, parent, false, 0.15f);
    }

    // A ceiling fan with three spinning blades
    static void CeilingFan(Transform parent, Vector3 ceilingPoint)
    {
        Color fanWhite = new Color(0.9f, 0.9f, 0.88f);
        Shapes.Part(PrimitiveType.Cylinder, "Fan Rod", ceilingPoint + new Vector3(0f, -0.2f, 0f), new Vector3(0.03f, 0.2f, 0.03f), fanWhite, parent, false, 0.5f);
        Transform rotor = new GameObject("Fan Rotor").transform;
        rotor.SetParent(parent, false);
        rotor.localPosition = ceilingPoint + new Vector3(0f, -0.45f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Fan Motor", Vector3.zero, new Vector3(0.22f, 0.06f, 0.22f), fanWhite, rotor, false, 0.5f);
        for (int i = 0; i < 3; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward;
            Shapes.Part(PrimitiveType.Cube, "Fan Blade", dir * 0.45f, new Vector3(0.14f, 0.01f, 0.7f), fanWhite * 0.95f, new Vector3(6f, i * 120f, 0f), rotor, false, 0.4f);
        }
        rotor.gameObject.AddComponent<Spinner>().degreesPerSecond = 280f;
    }

    // A floor covering for a room (only for looks), with lines every "tile" metres
    static void RoomFloor(Transform parent, float west, float east, float south, float north, Color color, float tile)
    {
        float y = FloorY + 0.002f;
        Shapes.Part(PrimitiveType.Cube, "Room Floor", new Vector3((west + east) / 2f, y, (south + north) / 2f), new Vector3(east - west, 0.004f, north - south), color, parent, false, 0.35f);
        for (float x = west + tile; x < east - 0.05f; x += tile)
            Shapes.Part(PrimitiveType.Cube, "Floor Line", new Vector3(x, y + 0.003f, (south + north) / 2f), new Vector3(0.008f, 0.002f, north - south), color * 0.85f, parent, false);
        for (float z = south + tile; z < north - 0.05f; z += tile)
            Shapes.Part(PrimitiveType.Cube, "Floor Line", new Vector3((west + east) / 2f, y + 0.003f, z), new Vector3(east - west, 0.002f, 0.008f), color * 0.85f, parent, false);
    }

    // ================= Science lab =================

    static void BuildScienceLab()
    {
        Transform lab = new GameObject("Science Lab").transform;
        const float West = ClassroomEastX + WallThickness / 2f, East = LabEastX - WallThickness / 2f;
        const float South = RoomFrontZ + WallThickness / 2f, North = RoomBackZ - WallThickness / 2f;
        RoomFloor(lab, West, East, South, North, new Color(0.88f, 0.88f, 0.86f), 0.5f);

        foreach (float z in LabBenchesZ) LabBench(lab, z);

        // Mr. Bones on his stand in the corner, looking at the door
        Skeleton = SchoolProps.Skeleton(lab, SkeletonSpot, -135f, false, out _);
        WallChart(lab, new Vector3(East, FloorY + 2.1f, SkeletonSpot.z), Vector3.left, new Vector2(0.6f, 0.2f), Color.white, "MR. BONES", 0.08f);

        // Tall shelf of jars on the west wall, periodic table and a safety poster
        JarShelf(lab, new Vector3(West + 0.2f, FloorY, 7f));
        WallChart(lab, new Vector3(0.5f, FloorY + 1.8f, North), Vector3.back, new Vector2(1.4f, 0.9f), Color.white, "", 0.08f);
        PeriodicSquares(lab, new Vector3(0.5f, FloorY + 1.75f, North));
        Transform title = SchoolProps.OnSurface(lab, "Periodic Title", new Vector3(0.5f, FloorY + 2.14f, North), Vector3.back);
        SchoolProps.Write(title, "PERIODIC TABLE", Vector2.zero, 0.07f, SchoolProps.Ink).transform.localPosition += new Vector3(0f, 0f, -0.004f);
        WallChart(lab, new Vector3(East, FloorY + 1.8f, 6.5f), Vector3.left, new Vector2(0.8f, 0.9f), new Color(1f, 0.9f, 0.3f), "SAFETY\nFIRST!\nWear your\ngoggles", 0.09f);

        // The science-fair table, with Meera's volcano and Aarav's planets ready for tomorrow
        ScienceFairTable(lab);

        CeilingFan(lab, new Vector3(0.5f, FloorY + RoomHeight, 7f));
        RoomLight(lab, new Vector3(-1f, FloorY + 2.9f, 7f), 8f, 0.9f);
        RoomLight(lab, new Vector3(2.5f, FloorY + 2.9f, 7f), 7f, 0.7f);
    }

    // One long lab bench: wooden cupboards, a black top, a sink and tap at the east end, stools, and equipment
    static void LabBench(Transform parent, float z)
    {
        const float MinBenchX = -2.2f, MaxBenchX = 2.6f, Depth = 0.8f;
        float midX = (MinBenchX + MaxBenchX) / 2f, length = MaxBenchX - MinBenchX;
        Shapes.Part(PrimitiveType.Cube, "Bench Cupboards", new Vector3(midX, FloorY + 0.43f, z), new Vector3(length - 0.04f, 0.86f, Depth - 0.06f), DeskWood * 0.9f, parent, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Black Bench Top", new Vector3(midX, LabBenchTopY - 0.02f, z), new Vector3(length, 0.04f, Depth), LabTop, parent, true, 0.65f);
        for (float x = MinBenchX + 0.6f; x < MaxBenchX; x += 1.2f) // cupboard doors on the south side
            Shapes.Part(PrimitiveType.Cube, "Bench Door Line", new Vector3(x, FloorY + 0.45f, z - Depth / 2f + 0.025f), new Vector3(0.01f, 0.7f, 0.01f), DeskWood * 0.6f, parent, false);

        // Sink and a tall curved tap
        Shapes.Part(PrimitiveType.Cube, "Sink", new Vector3(2.15f, LabBenchTopY + 0.001f, z), new Vector3(0.4f, 0.003f, 0.35f), Steel * 0.8f, parent, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap Pipe", new Vector3(2.15f, LabBenchTopY + 0.15f, z + 0.25f), new Vector3(0.025f, 0.15f, 0.025f), Steel, parent, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap Spout", new Vector3(2.15f, LabBenchTopY + 0.3f, z + 0.17f), new Vector3(0.022f, 0.08f, 0.022f), Steel, new Vector3(90f, 0f, 0f), parent, false, 0.9f);

        // Stools along the south side
        foreach (float x in new[] { -1.6f, -0.4f, 0.8f, 1.9f })
        {
            Vector3 stool = new Vector3(x, FloorY, z - 0.7f);
            Shapes.Part(PrimitiveType.Cylinder, "Stool Seat", stool + new Vector3(0f, 0.62f, 0f), new Vector3(0.32f, 0.02f, 0.32f), DeskWood, parent, true, 0.3f);
            for (int leg = 0; leg < 3; leg++)
            {
                Vector3 dir = Quaternion.Euler(0f, leg * 120f, 0f) * Vector3.forward;
                Shapes.Part(PrimitiveType.Cylinder, "Stool Leg", stool + dir * 0.1f + Vector3.up * 0.3f, new Vector3(0.025f, 0.31f, 0.025f), GrillGrey, Quaternion.FromToRotation(Vector3.up, Vector3.up * 6f - dir).eulerAngles, parent, false, 0.6f);
            }
        }

        // Equipment: coloured liquids in beakers and flasks, a test-tube rack, a burner and a microscope
        Color[] liquids = { new Color(0.3f, 0.6f, 0.95f), new Color(0.4f, 0.85f, 0.35f), new Color(0.95f, 0.5f, 0.2f) };
        for (int i = 0; i < 3; i++)
            Beaker(parent, new Vector3(-1.9f + i * 0.2f, LabBenchTopY, z + 0.15f), liquids[i]);
        TestTubeRack(parent, new Vector3(-0.5f, LabBenchTopY, z + 0.2f));
        Shapes.Part(PrimitiveType.Cylinder, "Burner Base", new Vector3(0.4f, LabBenchTopY + 0.01f, z + 0.1f), new Vector3(0.1f, 0.01f, 0.1f), GrillGrey, parent, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Burner Tube", new Vector3(0.4f, LabBenchTopY + 0.08f, z + 0.1f), new Vector3(0.03f, 0.07f, 0.03f), Steel, parent, false, 0.8f);
        Microscope(parent, new Vector3(1.2f, LabBenchTopY, z + 0.1f));
    }

    // A glass beaker with a coloured liquid inside
    static void Beaker(Transform parent, Vector3 bottom, Color liquid)
    {
        GameObject glass = Shapes.Part(PrimitiveType.Cylinder, "Beaker", bottom + new Vector3(0f, 0.06f, 0f), new Vector3(0.08f, 0.06f, 0.08f), new Color(0.85f, 0.92f, 0.95f), parent, false, 0.95f);
        Shapes.SeeThrough(glass, 0.35f);
        Shapes.Part(PrimitiveType.Cylinder, "Liquid", bottom + new Vector3(0f, 0.035f, 0f), new Vector3(0.07f, 0.035f, 0.07f), liquid, parent, false, 0.8f);
    }

    // A wooden rack holding a row of test tubes with coloured liquids
    static void TestTubeRack(Transform parent, Vector3 bottom)
    {
        Shapes.Part(PrimitiveType.Cube, "Rack", bottom + new Vector3(0f, 0.05f, 0f), new Vector3(0.3f, 0.02f, 0.08f), DeskWood, parent, false);
        Shapes.Part(PrimitiveType.Cube, "Rack Base", bottom + new Vector3(0f, 0.005f, 0f), new Vector3(0.3f, 0.01f, 0.08f), DeskWood, parent, false);
        Color[] liquids = { new Color(0.9f, 0.2f, 0.3f), new Color(0.3f, 0.5f, 0.95f), new Color(0.95f, 0.85f, 0.2f), new Color(0.4f, 0.85f, 0.4f), new Color(0.7f, 0.3f, 0.9f) };
        for (int i = 0; i < 5; i++)
        {
            Vector3 tube = bottom + new Vector3(-0.12f + i * 0.06f, 0.07f, 0f);
            Shapes.Part(PrimitiveType.Cylinder, "Test Tube", tube, new Vector3(0.022f, 0.065f, 0.022f), new Color(0.9f, 0.95f, 0.97f), parent, false, 0.9f);
            Shapes.Part(PrimitiveType.Cylinder, "Tube Liquid", tube - new Vector3(0f, 0.025f, 0f), new Vector3(0.024f, 0.035f, 0.024f), liquids[i], parent, false, 0.8f);
        }
    }

    // A small microscope: base, arm, tube and eyepiece
    static void Microscope(Transform parent, Vector3 bottom)
    {
        Color body = new Color(0.15f, 0.15f, 0.18f);
        Shapes.Part(PrimitiveType.Cube, "Microscope Base", bottom + new Vector3(0f, 0.015f, 0f), new Vector3(0.14f, 0.03f, 0.18f), body, parent, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Microscope Arm", bottom + new Vector3(0f, 0.15f, -0.06f), new Vector3(0.04f, 0.25f, 0.04f), body, new Vector3(-10f, 0f, 0f), parent, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Microscope Stage", bottom + new Vector3(0f, 0.1f, 0.01f), new Vector3(0.1f, 0.01f, 0.1f), body, parent, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Microscope Tube", bottom + new Vector3(0f, 0.22f, 0.01f), new Vector3(0.04f, 0.08f, 0.04f), Color.white, new Vector3(-15f, 0f, 0f), parent, false, 0.7f);
    }

    // A tall wooden shelf against the west wall full of glass jars with coloured things inside
    static void JarShelf(Transform parent, Vector3 floorSpot)
    {
        const float Depth = 0.4f, Width = 1.8f, Height = 2f;
        Shapes.Part(PrimitiveType.Cube, "Shelf Back", floorSpot + new Vector3(-Depth / 2f + 0.01f, Height / 2f, 0f), new Vector3(0.02f, Height, Width), DeskWood * 0.85f, parent, true, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Shelf Side", floorSpot + new Vector3(0f, Height / 2f, side * Width / 2f), new Vector3(Depth, Height, 0.03f), DeskWood, parent, true, 0.3f);
        Color[] jarStuff = { new Color(0.85f, 0.75f, 0.4f), new Color(0.4f, 0.7f, 0.35f), new Color(0.8f, 0.3f, 0.25f), new Color(0.35f, 0.5f, 0.85f), new Color(0.95f, 0.95f, 0.9f) };
        for (int shelf = 0; shelf < 4; shelf++)
        {
            float y = 0.2f + shelf * 0.5f;
            Shapes.Part(PrimitiveType.Cube, "Shelf", floorSpot + new Vector3(0f, y, 0f), new Vector3(Depth, 0.025f, Width), DeskWood, parent, false, 0.3f);
            for (int j = 0; j < 5; j++)
            {
                Vector3 jar = floorSpot + new Vector3(0f, y + 0.1f, -0.7f + j * 0.35f);
                Shapes.Part(PrimitiveType.Cylinder, "Jar Contents", jar + new Vector3(0f, -0.02f, 0f), new Vector3(0.11f, 0.06f, 0.11f), jarStuff[(shelf + j) % jarStuff.Length], parent, false, 0.3f);
                GameObject glass = Shapes.Part(PrimitiveType.Cylinder, "Jar", jar, new Vector3(0.13f, 0.09f, 0.13f), new Color(0.85f, 0.92f, 0.95f), parent, false, 0.95f);
                Shapes.SeeThrough(glass, 0.3f);
                Shapes.Part(PrimitiveType.Cylinder, "Jar Lid", jar + new Vector3(0f, 0.095f, 0f), new Vector3(0.12f, 0.01f, 0.12f), new Color(0.75f, 0.2f, 0.2f), parent, false, 0.5f);
            }
        }
    }

    // A grid of coloured squares on the periodic table chart
    static void PeriodicSquares(Transform parent, Vector3 chartCentre)
    {
        Transform chart = SchoolProps.OnSurface(parent, "Periodic Squares", chartCentre, Vector3.back);
        Color[] colors = { new Color(0.95f, 0.6f, 0.6f), new Color(0.6f, 0.8f, 0.95f), new Color(0.7f, 0.9f, 0.6f), new Color(1f, 0.85f, 0.5f) };
        for (int row = 0; row < 5; row++)
            for (int col = 0; col < 12; col++)
            {
                if (row < 2 && col > 1 && col < 10) continue; // the gap at the top, like a real periodic table
                Shapes.Part(PrimitiveType.Cube, "Element", new Vector3(-0.6f + col * 0.11f, 0.17f - row * 0.11f, -0.006f), new Vector3(0.095f, 0.095f, 0.002f), colors[(row + col) % colors.Length], chart, false);
            }
    }

    // The science-fair table with the children's projects and their name cards
    static void ScienceFairTable(Transform parent)
    {
        Vector3 top = ScienceTableTop;
        Shapes.Part(PrimitiveType.Cube, "Science Table Top", top + new Vector3(0f, -0.02f, 0f), new Vector3(1.7f, 0.04f, 0.7f), DeskWood, parent, true, 0.35f);
        Shapes.Part(PrimitiveType.Cube, "Table Cloth Front", top + new Vector3(0f, -0.25f, -0.355f), new Vector3(1.72f, 0.45f, 0.01f), new Color(0.2f, 0.35f, 0.7f), parent, false, 0.1f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(top.x + x * 0.78f, FloorY + (top.y - FloorY) / 2f, top.z + z * 0.3f), new Vector3(0.04f, top.y - FloorY - 0.04f, 0.04f), DeskWood * 0.85f, parent, false);
        Transform banner = SchoolProps.OnSurface(parent, "Science Fair Banner", top + new Vector3(0f, -0.2f, -0.362f), Vector3.back);
        SchoolProps.Write(banner, "SCIENCE FAIR", Vector2.zero, 0.09f, Color.white);

        Volcano = SchoolProps.Volcano(parent, VolcanoSpot, false);
        NameCard(parent, VolcanoSpot + new Vector3(0f, 0f, -0.28f), "Meera: Volcano");

        // Aarav's planets: coloured balls on sticks round a yellow sun
        Vector3 planets = top + new Vector3(0.45f, 0f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Planets Board", planets + new Vector3(0f, 0.01f, 0f), new Vector3(0.5f, 0.02f, 0.4f), new Color(0.1f, 0.1f, 0.25f), parent, false);
        Shapes.Part(PrimitiveType.Sphere, "Sun Ball", planets + new Vector3(0f, 0.2f, 0f), Vector3.one * 0.12f, new Color(1f, 0.8f, 0.15f), parent, false, 0.4f);
        Color[] planetColors = { new Color(0.6f, 0.6f, 0.6f), new Color(0.95f, 0.7f, 0.4f), new Color(0.3f, 0.5f, 0.9f), new Color(0.85f, 0.35f, 0.2f) };
        for (int i = 0; i < 4; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * 80f + 30f, 0f) * Vector3.forward;
            Vector3 planet = planets + dir * (0.08f + i * 0.035f) + Vector3.up * 0.15f;
            Shapes.Part(PrimitiveType.Cylinder, "Planet Stick", new Vector3(planet.x, planets.y + 0.07f, planet.z), new Vector3(0.006f, 0.07f, 0.006f), Color.white, parent, false);
            Shapes.Part(PrimitiveType.Sphere, "Planet Ball", planet, Vector3.one * (0.03f + i * 0.006f), planetColors[i], parent, false, 0.4f);
        }
        NameCard(parent, planets + new Vector3(0f, 0f, -0.25f), "Aarav: Planets");
    }

    // A little folded name card standing on a table, readable from the south
    static void NameCard(Transform parent, Vector3 position, string text)
    {
        Shapes.Part(PrimitiveType.Cube, "Name Card", position + new Vector3(0f, 0.035f, 0f), new Vector3(0.22f, 0.07f, 0.003f), Color.white, new Vector3(-15f, 0f, 0f), parent, false);
        Transform words = SchoolProps.OnSurface(parent, "Name Card Words", position + new Vector3(0f, 0.035f, -0.006f), Quaternion.Euler(-15f, 0f, 0f) * Vector3.back);
        SchoolProps.Write(words, text, Vector2.zero, 0.022f, SchoolProps.Ink);
    }

    // ================= The principal's office =================

    static void BuildOffice()
    {
        Transform office = new GameObject("Principal's Office").transform;
        const float West = LabEastX + WallThickness / 2f, East = OfficeEastX - WallThickness / 2f;
        const float South = RoomFrontZ + WallThickness / 2f, North = RoomBackZ - WallThickness / 2f;
        RoomFloor(office, West, East, South, North, new Color(0.6f, 0.42f, 0.3f), 0.6f);

        // A red carpet in front of the desk
        Shapes.Part(PrimitiveType.Cube, "Carpet", new Vector3(6.5f, FloorY + 0.008f, 7f), new Vector3(2.6f, 0.006f, 2.2f), new Color(0.55f, 0.12f, 0.15f), office, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Carpet Border", new Vector3(6.5f, FloorY + 0.006f, 7f), new Vector3(2.8f, 0.004f, 2.4f), new Color(0.85f, 0.7f, 0.3f), office, false, 0.05f);

        OfficeDesk(office);
        BuildTrophyCabinet(office);

        // Big leather chair behind the desk, two visitor chairs in front of it
        Vector3 chair = new Vector3(OfficeDeskTop.x, FloorY, OfficeDeskTop.z + 0.9f);
        Color leather = new Color(0.12f, 0.1f, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Principal Chair Seat", chair + new Vector3(0f, 0.48f, 0f), new Vector3(0.55f, 0.1f, 0.5f), leather, office, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Principal Chair Back", chair + new Vector3(0f, 0.95f, 0.23f), new Vector3(0.55f, 0.85f, 0.1f), leather, office, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Chair Stem", chair + new Vector3(0f, 0.22f, 0f), new Vector3(0.06f, 0.2f, 0.06f), Steel, office, false, 0.8f);
        SchoolProps.Chair(office, new Vector3(5.9f, FloorY, 7.45f), 0f, DeskWood);
        SchoolProps.Chair(office, new Vector3(7.1f, FloorY, 7.45f), 0f, DeskWood);

        // Bookshelf, filing cabinet, a framed certificate, a clock, a plant
        Bookshelf(office, new Vector3(East - 0.2f, FloorY, 5.6f));
        Shapes.Part(PrimitiveType.Cube, "Filing Cabinet", new Vector3(8.55f, FloorY + 0.65f, 10.4f), new Vector3(0.5f, 1.3f, 0.5f), CupboardGrey, office, true, 0.6f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Drawer Handle", new Vector3(8.55f, FloorY + 0.35f + i * 0.4f, 10.14f), new Vector3(0.12f, 0.02f, 0.02f), Steel, office, false, 0.9f);
        WallChart(office, new Vector3(East, FloorY + 1.9f, 8.6f), Vector3.left, new Vector2(0.7f, 0.5f), new Color(1f, 0.97f, 0.85f), "BEST SCHOOL\nAWARD", 0.06f);
        SchoolClock(office, new Vector3(East, FloorY + 2.6f, 5.6f), Vector3.left, 0.18f);
        FlowerPot(office, new Vector3(4.55f, FloorY, 3.55f), 0.8f);

        CeilingFan(office, new Vector3(6.5f, FloorY + RoomHeight, 6.5f));
        RoomLight(office, new Vector3(6.5f, FloorY + 2.9f, 8f), 7f, 0.9f);
    }

    // The principal's big wooden desk with a name plate, telephone, files, a pen stand and a desk bell
    static void OfficeDesk(Transform parent)
    {
        Vector3 top = OfficeDeskTop;
        Color desk = new Color(0.45f, 0.28f, 0.16f);
        Shapes.Part(PrimitiveType.Cube, "Office Desk Top", top + new Vector3(0f, -0.025f, 0f), new Vector3(1.8f, 0.05f, 0.85f), desk, parent, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Desk Glass", top + new Vector3(0f, 0.002f, 0f), new Vector3(1.7f, 0.004f, 0.75f), new Color(0.6f, 0.75f, 0.7f), parent, false, 0.95f);
        Shapes.Part(PrimitiveType.Cube, "Desk Front Panel", new Vector3(top.x, FloorY + 0.38f, top.z - 0.4f), new Vector3(1.76f, 0.72f, 0.04f), desk * 0.85f, parent, true, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Desk Drawers", new Vector3(top.x + side * 0.7f, FloorY + 0.38f, top.z), new Vector3(0.4f, 0.74f, 0.8f), desk * 0.9f, parent, true, 0.4f);

        // Name plate on the front edge, facing the visitors
        Vector3 plate = top + new Vector3(0f, 0.04f, -0.32f);
        Shapes.Part(PrimitiveType.Cube, "Name Plate", plate, new Vector3(0.45f, 0.08f, 0.04f), new Color(0.1f, 0.1f, 0.1f), parent, false, 0.6f);
        Transform words = SchoolProps.OnSurface(parent, "Name Plate Words", plate + new Vector3(0f, 0f, -0.021f), Vector3.back);
        SchoolProps.Write(words, "MR. R. KAPOOR - PRINCIPAL", Vector2.zero, 0.03f, SchoolProps.Gold);

        // Things on the desk
        Shapes.Part(PrimitiveType.Cube, "Telephone", top + new Vector3(0.65f, 0.04f, 0.15f), new Vector3(0.18f, 0.07f, 0.2f), new Color(0.15f, 0.15f, 0.15f), parent, false, 0.6f);
        Shapes.Part(PrimitiveType.Capsule, "Phone Handset", top + new Vector3(0.65f, 0.09f, 0.15f), new Vector3(0.04f, 0.09f, 0.04f), new Color(0.15f, 0.15f, 0.15f), new Vector3(90f, 0f, 0f), parent, false, 0.6f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "File", top + new Vector3(-0.65f, 0.012f + i * 0.022f, 0.15f), new Vector3(0.25f, 0.02f, 0.32f), i == 1 ? new Color(0.85f, 0.7f, 0.3f) : new Color(0.4f, 0.25f, 0.5f), new Vector3(0f, i * 5f, 0f), parent, false);
        Shapes.Part(PrimitiveType.Cylinder, "Pen Stand", top + new Vector3(-0.3f, 0.06f, 0.28f), new Vector3(0.07f, 0.06f, 0.07f), new Color(0.35f, 0.2f, 0.1f), parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Desk Bell", top + new Vector3(0.3f, 0.025f, 0.25f), new Vector3(0.07f, 0.05f, 0.07f), Steel, parent, false, 0.9f);
    }

    // The trophy cabinet: a wooden case against the west wall with glass doors, three shelves of
    // trophies, shields and medals, and the cricket trophy in the middle of the middle shelf
    static void BuildTrophyCabinet(Transform parent)
    {
        const float Depth = 0.45f, Width = 1.8f, Height = 1.9f;
        float backX = TrophyCabinetFrontX - Depth;
        float midX = backX + Depth / 2f;
        float z = TrophyShelfMiddle.z;
        Color wood = new Color(0.42f, 0.26f, 0.15f);

        Shapes.Part(PrimitiveType.Cube, "Cabinet Back", new Vector3(backX + 0.01f, FloorY + Height / 2f, z), new Vector3(0.02f, Height, Width), wood * 0.8f, parent, true, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Cabinet Side", new Vector3(midX, FloorY + Height / 2f, z + side * Width / 2f), new Vector3(Depth, Height, 0.04f), wood, parent, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Cabinet Top", new Vector3(midX, FloorY + Height, z), new Vector3(Depth + 0.04f, 0.05f, Width + 0.04f), wood, parent, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Cabinet Bottom", new Vector3(midX, FloorY + 0.05f, z), new Vector3(Depth, 0.1f, Width), wood, parent, true, 0.4f);
        float[] shelves = { 0.55f, 1.0f, 1.45f };
        foreach (float y in shelves)
            Shapes.Part(PrimitiveType.Cube, "Glass Shelf", new Vector3(midX, FloorY + y - 0.01f, z), new Vector3(Depth - 0.04f, 0.02f, Width - 0.06f), wood * 1.1f, parent, false, 0.6f);

        // Trophies: a big gold cup on top, cups and shields on the shelves, the cricket trophy in the middle
        SchoolProps.Trophy(parent, new Vector3(midX, FloorY + 0.1f, z - 0.5f), 1.2f, new Color(0.8f, 0.8f, 0.85f), false);
        SchoolProps.ShieldTrophy(parent, new Vector3(midX - 0.05f, FloorY + 0.1f, z + 0.45f), 90f);
        SchoolProps.Trophy(parent, new Vector3(midX, FloorY + 0.55f, z - 0.55f), 0.9f, new Color(0.8f, 0.5f, 0.25f), false);
        SchoolProps.ShieldTrophy(parent, new Vector3(midX - 0.05f, FloorY + 0.55f, z + 0.5f), 90f);
        CricketTrophy = SchoolProps.Trophy(parent, TrophyShelfMiddle, 1.25f, SchoolProps.Gold, true);
        CricketTrophy.localRotation = Quaternion.Euler(0f, 90f, 0f); // its name plate faces the glass doors
        SchoolProps.Trophy(parent, new Vector3(midX, FloorY + 1.45f, z - 0.5f), 0.85f, SchoolProps.Gold, false);
        SchoolProps.Trophy(parent, new Vector3(midX, FloorY + 1.45f, z + 0.5f), 0.85f, new Color(0.8f, 0.8f, 0.85f), false);

        // Two glass doors on the front, with a wooden frame and a little brass lock in the middle
        for (int side = -1; side <= 1; side += 2)
        {
            float doorZ = z + side * Width / 4f;
            GameObject glass = Shapes.Part(PrimitiveType.Cube, "Cabinet Glass", new Vector3(TrophyCabinetFrontX, FloorY + Height / 2f + 0.05f, doorZ), new Vector3(0.008f, Height - 0.2f, Width / 2f - 0.06f), new Color(0.8f, 0.9f, 0.95f), parent, false, 0.98f);
            Shapes.SeeThrough(glass, 0.18f);
            Shapes.Part(PrimitiveType.Cube, "Door Frame", new Vector3(TrophyCabinetFrontX, FloorY + Height / 2f + 0.05f, doorZ + side * (Width / 4f - 0.03f)), new Vector3(0.025f, Height - 0.15f, 0.04f), wood, parent, false, 0.4f);
        }
        Shapes.Part(PrimitiveType.Cube, "Middle Frame", new Vector3(TrophyCabinetFrontX, FloorY + Height / 2f + 0.05f, z), new Vector3(0.025f, Height - 0.15f, 0.05f), wood, parent, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Cabinet Lock", new Vector3(TrophyCabinetFrontX + 0.015f, FloorY + 1.15f, z), new Vector3(0.01f, 0.05f, 0.03f), Brass, parent, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Cabinet Blocker", new Vector3(TrophyCabinetFrontX, FloorY + Height / 2f, z), new Vector3(0.02f, Height, Width), Color.clear, parent).GetComponent<Renderer>().enabled = false;
    }

    // A wooden bookshelf full of books against a wall (facing west)
    static void Bookshelf(Transform parent, Vector3 floorSpot)
    {
        const float Width = 1.4f, Height = 1.9f, Depth = 0.35f;
        Color wood = new Color(0.45f, 0.28f, 0.16f);
        Shapes.Part(PrimitiveType.Cube, "Bookshelf", floorSpot + new Vector3(0.05f, Height / 2f, 0f), new Vector3(Depth - 0.1f, Height, Width), wood * 0.8f, parent, true, 0.3f);
        Color[] covers = { new Color(0.7f, 0.15f, 0.15f), new Color(0.15f, 0.3f, 0.6f), new Color(0.2f, 0.5f, 0.3f), new Color(0.85f, 0.7f, 0.25f), new Color(0.4f, 0.25f, 0.5f) };
        for (int shelf = 0; shelf < 4; shelf++)
        {
            float y = 0.1f + shelf * 0.45f;
            Shapes.Part(PrimitiveType.Cube, "Shelf", floorSpot + new Vector3(-0.05f, y, 0f), new Vector3(Depth, 0.025f, Width), wood, parent, false, 0.3f);
            for (int b = 0; b < 12; b++)
            {
                float bookHeight = 0.25f + Rand(0f, 0.1f);
                Shapes.Part(PrimitiveType.Cube, "Book", floorSpot + new Vector3(-0.06f, y + 0.0125f + bookHeight / 2f, -0.62f + b * 0.105f), new Vector3(0.22f, bookHeight, 0.08f), covers[(b + shelf) % covers.Length], parent, false, 0.2f);
            }
        }
    }

    // ================= Staff room =================

    static void BuildStaffRoom()
    {
        Transform staff = new GameObject("Staff Room").transform;
        const float West = OfficeEastX + WallThickness / 2f, East = MaxX - WallThickness / 2f;
        const float South = RoomFrontZ + WallThickness / 2f, North = RoomBackZ - WallThickness / 2f;
        RoomFloor(staff, West, East, South, North, new Color(0.7f, 0.68f, 0.62f), 0.6f);

        // The long table with chairs on both sides, a pile of homework books and a water jug
        Vector3 top = StaffTableTop;
        Shapes.Part(PrimitiveType.Cube, "Staff Table Top", top + new Vector3(0f, -0.02f, 0f), new Vector3(1.3f, 0.04f, 2.6f), DeskWood, staff, true, 0.4f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(top.x + x * 0.58f, FloorY + (top.y - FloorY) / 2f, top.z + z * 1.2f), new Vector3(0.05f, top.y - FloorY - 0.04f, 0.05f), DeskWood * 0.85f, staff, false);
        foreach (float z in new[] { 6.6f, 7.4f, 8.2f })
        {
            SchoolProps.Chair(staff, new Vector3(top.x - 0.95f, FloorY, z), 90f, new Color(0.3f, 0.4f, 0.55f));
            SchoolProps.Chair(staff, new Vector3(top.x + 0.95f, FloorY, z), -90f, new Color(0.3f, 0.4f, 0.55f));
        }
        for (int i = 0; i < 6; i++)
            SchoolProps.ClosedBook(staff, top + new Vector3(-0.3f, 0.012f * i, 1.0f), 90f + (i % 2) * 6f, i % 2 == 0 ? new Color(0.85f, 0.45f, 0.1f) : new Color(0.2f, 0.45f, 0.7f), "");
        Shapes.Part(PrimitiveType.Cylinder, "Water Jug", top + new Vector3(0.2f, 0.12f, -1.0f), new Vector3(0.12f, 0.12f, 0.12f), Steel, staff, false, 0.9f);

        // The tea corner: a small table with a kettle, cups and a tin of biscuits
        Vector3 tea = new Vector3(12.45f, FloorY, 5.2f);
        Shapes.Part(PrimitiveType.Cube, "Tea Table", tea + new Vector3(0f, 0.4f, 0f), new Vector3(0.6f, 0.8f, 1.0f), DeskWood * 0.9f, staff, true, 0.3f);
        Vector3 teaTop = tea + Vector3.up * 0.8f;
        Shapes.Part(PrimitiveType.Cylinder, "Kettle", teaTop + new Vector3(0f, 0.1f, -0.25f), new Vector3(0.18f, 0.1f, 0.18f), Steel, staff, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Kettle Handle", teaTop + new Vector3(0f, 0.23f, -0.25f), new Vector3(0.03f, 0.03f, 0.14f), new Color(0.1f, 0.1f, 0.1f), staff, false);
        for (int i = 0; i < 3; i++)
            SchoolProps.Teacup(staff, teaTop + new Vector3(-0.1f + (i % 2) * 0.15f, 0f, 0.05f + i * 0.14f), Color.white);
        Shapes.Part(PrimitiveType.Cylinder, "Biscuit Tin", teaTop + new Vector3(0.12f, 0.05f, -0.05f), new Vector3(0.15f, 0.05f, 0.15f), new Color(0.75f, 0.15f, 0.15f), staff, false, 0.7f);

        // Steel lockers for the teachers along the north wall, with name labels
        string[] names = { "SHARMA", "KAPOOR", "VERMA", "GUPTA", "KHAN", "IYER", "ROY", "DAS" };
        for (int i = 0; i < names.Length; i++)
        {
            Vector3 locker = new Vector3(West + 0.25f + i * 0.43f, FloorY + 0.9f, North - 0.25f);
            Shapes.Part(PrimitiveType.Cube, "Locker", locker, new Vector3(0.42f, 1.8f, 0.5f), CupboardGrey * (i % 2 == 0 ? 1f : 0.93f), staff, true, 0.55f);
            Shapes.Part(PrimitiveType.Cube, "Locker Handle", locker + new Vector3(0.14f, 0f, -0.255f), new Vector3(0.025f, 0.12f, 0.02f), Steel, staff, false, 0.9f);
            Transform label = SchoolProps.OnSurface(staff, "Locker Label", locker + new Vector3(0f, 0.6f, -0.252f), Vector3.back);
            Shapes.Part(PrimitiveType.Cube, "Label", new Vector3(0f, 0f, -0.001f), new Vector3(0.3f, 0.07f, 0.002f), Color.white, label, false);
            SchoolProps.Write(label, names[i], Vector2.zero, 0.04f, SchoolProps.Ink);
        }

        // A notice board and a clock on the west wall
        WallChart(staff, new Vector3(West, FloorY + 1.7f, 7.4f), Vector3.right, new Vector2(1.2f, 0.8f), new Color(0.72f, 0.55f, 0.36f), "STAFF NOTICES\nMeeting: Friday 3:00\nExam papers due!", 0.07f, Color.white);
        SchoolClock(staff, new Vector3(West, FloorY + 2.6f, 5f), Vector3.right, 0.18f);

        CeilingFan(staff, new Vector3(11f, FloorY + RoomHeight, 7.4f));
        RoomLight(staff, new Vector3(11f, FloorY + 2.9f, 7f), 7f, 0.9f);
    }
}
