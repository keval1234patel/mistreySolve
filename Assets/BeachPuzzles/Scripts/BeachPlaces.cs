using System.Collections.Generic;
using UnityEngine;

// The places on the beach (part of BeachBuilder):
//   five painted beach huts, Uncle Joe's ice-cream van on the promenade, the lifeguard tower with its swim flags
//   and tide board, the sandcastle contest and the judges' table with the golden spade trophy, the family's picnic,
//   beach cricket, the rock pools, the wooden pier and Captain Pinto's rowing boat.
public static partial class BeachBuilder
{
    // ---------- Where things are ----------
    public static readonly Vector3 VanSpot = new Vector3(7f, 0f, -7.6f);            // the middle of the ice-cream van
    public static readonly Vector3 VanHatch = new Vector3(7f, 1.25f, -6.5f);         // the serving hatch (on the beach side)
    public static readonly Vector3 TowerSpot = new Vector3(0f, 0f, 7.4f);            // the lifeguard tower
    public static readonly Vector3 TideBoardFoot = new Vector3(-1.7f, 0f, 6.2f);     // the tide board on its post
    public static readonly Vector3 CastleSpot = new Vector3(-5.6f, 0f, 4.6f);        // Meera's sandcastle
    public static readonly Vector3 JudgesTableTop = new Vector3(-4.4f, 0.76f, 1.5f); // the top of the judges' table
    public static readonly Vector3 PicnicSpot = new Vector3(4.4f, 0f, 4.0f);         // under the picnic umbrella
    public static readonly Vector3 NearStumps = new Vector3(15.6f, 0f, -0.6f);       // the cricket stumps nearer the promenade
    public static readonly Vector3 FarStumps = new Vector3(15.6f, 0f, 5.2f);
    public static readonly Vector3 BoatSpot = new Vector3(15.4f, 0f, 8.8f);          // Captain Pinto's boat on the sand
    public const float PierX = 10.5f;                                                // the middle of the pier
    const float PierHalfWidth = 1.5f;
    public const float PierDeckY = 0.9f;                                             // the top of the pier's boards
    const float PierStartZ = 8.5f, PierEndZ = 34f, RampStartZ = 6.2f;
    public static readonly Vector3 PierLadderTop = new Vector3(PierX + PierHalfWidth, PierDeckY, 15.5f);
    static readonly float[] HutX = { -16f, -13.6f, -11.2f, -8.8f, -6.4f };
    const float HutZ = -2.4f;

    // ---------- Things a puzzle can change ----------
    public static Transform MeerasCastle { get; private set; }
    public static Transform Trophy { get; private set; }           // the golden spade on the judges' table
    public static Transform TideBoard { get; private set; }        // the tide board's surface (to write new times)
    public static Transform TideTimes { get; private set; }        // the usual tide times on it
    public static Transform CoolBox { get; private set; }
    public static Transform Stumps { get; private set; }           // the near cricket stumps
    public static Transform PintosBoat { get; private set; }
    static readonly List<Transform> swimFlags = new List<Transform>();
    public static List<Transform> SwimFlags => swimFlags;
    static readonly List<Transform> hutDoors = new List<Transform>();

    // The door of a beach hut (1 to 5), to paint or write on
    public static Transform HutDoor(int number) => hutDoors[number - 1];

    // The spot in front of a beach hut's door, on the sand
    public static Vector3 HutFront(int number) => new Vector3(HutX[number - 1], 0f, HutZ + 1.6f);

    static readonly Color Wood = new Color(0.6f, 0.42f, 0.26f);

    // ================= Beach huts =================

    // Five beach huts in a row on the sand, painted pink, yellow, blue, mint and orange, numbered 1 to 5
    // (number 3, the blue one, is the family's)
    static void BuildBeachHuts()
    {
        Transform huts = new GameObject("Beach Huts").transform;
        Color[] paints = { new Color(1f, 0.6f, 0.7f), new Color(1f, 0.85f, 0.35f), new Color(0.45f, 0.7f, 0.95f), new Color(0.55f, 0.88f, 0.72f), new Color(1f, 0.65f, 0.35f) };
        for (int i = 0; i < HutX.Length; i++)
            hutDoors.Add(BeachProps.BeachHut(huts, new Vector3(HutX[i], 0f, HutZ), 0f, paints[i], i + 1));
        BeachProps.Towel(huts, new Vector3(-11.2f, 0.16f, -0.95f), 0f, new Vector2(0.9f, 0.3f), new Color(0.2f, 0.45f, 0.85f), Color.white); // a mat on the family's step
        BeachProps.ToyBucket(huts, new Vector3(-13.6f, 0f, -0.6f), BeachProps.BeachColors[1]);
    }

    // ================= Uncle Joe's ice-cream van =================

    // A pastel-pink van with a serving hatch on the beach side, a striped awning, a giant ice-cream cone on its roof,
    // a menu board, wheels and a little cone sign by the hatch
    static void BuildIceCreamVan()
    {
        Transform van = new GameObject("Ice Cream Van").transform;
        van.localPosition = VanSpot;
        Color pink = new Color(1f, 0.75f, 0.82f);
        Color mint = new Color(0.6f, 0.92f, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Van Body", new Vector3(0f, 1.35f, 0f), new Vector3(4.2f, 1.9f, 2.1f), pink, van, true, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Van Cab", new Vector3(2.6f, 1.05f, 0f), new Vector3(1.1f, 1.3f, 2.0f), pink, van, true, 0.6f);
        GameObject windscreen = Shapes.Part(PrimitiveType.Cube, "Van Windscreen", new Vector3(3.16f, 1.35f, 0f), new Vector3(0.03f, 0.6f, 1.7f), new Color(0.6f, 0.75f, 0.85f), van, false, 0.95f);
        Shapes.Glow(windscreen, new Color(0.1f, 0.12f, 0.14f));
        Shapes.Part(PrimitiveType.Cube, "Van Stripe", new Vector3(0.5f, 0.6f, 0f), new Vector3(5.3f, 0.2f, 2.12f), mint, van, false, 0.6f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
            {
                Shapes.Part(PrimitiveType.Cylinder, "Van Wheel Tyre", new Vector3(x * 1.5f + 0.5f, 0.38f, z * 1.0f), new Vector3(0.76f, 0.12f, 0.76f), new Color(0.1f, 0.1f, 0.1f), new Vector3(90f, 0f, 0f), van, false, 0.2f);
                Shapes.Part(PrimitiveType.Cylinder, "Van Wheel Hub", new Vector3(x * 1.5f + 0.5f, 0.38f, z * 1.07f), new Vector3(0.3f, 0.02f, 0.3f), Color.white, new Vector3(90f, 0f, 0f), van, false, 0.8f);
            }

        // The serving hatch on the beach side, with a counter, a striped awning above it and a menu board
        GameObject hatch = Shapes.Part(PrimitiveType.Cube, "Van Hatch Opening", new Vector3(-0.3f, 1.55f, 1.06f), new Vector3(2.2f, 0.9f, 0.02f), new Color(0.25f, 0.2f, 0.22f), van, false, 0.3f);
        Shapes.Glow(hatch, new Color(0.08f, 0.06f, 0.06f));
        Shapes.Part(PrimitiveType.Cube, "Van Counter Top", new Vector3(-0.3f, 1.1f, 1.2f), new Vector3(2.3f, 0.06f, 0.3f), Color.white, van, false, 0.5f);
        for (int s = 0; s < 7; s++)
            Shapes.Part(PrimitiveType.Cube, "Awning Cloth", new Vector3(-1.5f + s * 0.4f, 2.18f, 1.4f), new Vector3(0.4f, 0.04f, 0.7f), s % 2 == 0 ? mint : Color.white, new Vector3(25f, 0f, 0f), van, false, 0.3f);
        CarnivalProps.Sign(van, new Vector3(1.4f, 1.55f, 1.07f), Vector3.forward, new Vector2(0.75f, 0.9f), "MENU\nVanilla\nStrawberry\nChocolate\nMango\nMint", Color.white, new Color(0.8f, 0.2f, 0.45f), 0.07f);
        CarnivalProps.Sign(van, new Vector3(-0.3f, 2.6f, 1.07f), Vector3.forward, new Vector2(3.2f, 0.45f), "UNCLE JOE'S ICE CREAM", pink * 1.05f, new Color(0.55f, 0.15f, 0.35f), 0.24f);
        for (int i = 0; i < 4; i++) // a few cones waiting in a holder on the counter
            BeachProps.IceCreamCone(van, new Vector3(-1.1f + i * 0.22f, 1.14f, 1.25f), new[] { BeachProps.BeachColors[(i + 4) % 6] }, Vector3.zero);

        // The giant ice-cream cone on the roof
        Shapes.Part(PrimitiveType.Cylinder, "Giant Wafer Cone", new Vector3(-0.3f, 2.75f, 0f), new Vector3(0.45f, 0.4f, 0.45f), new Color(0.85f, 0.62f, 0.32f), van, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Giant Scoop", new Vector3(-0.3f, 3.35f, 0f), Vector3.one * 0.7f, new Color(1f, 0.6f, 0.75f), van, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Giant Cherry", new Vector3(-0.3f, 3.75f, 0f), Vector3.one * 0.18f, new Color(0.9f, 0.1f, 0.15f), van, false, 0.8f);
    }

    // ================= Lifeguard tower and flags =================

    // A tall wooden lifeguard tower: four legs, a ladder, a lookout platform with a chair and a sunshade,
    // a red flag on top, a life ring, the tide board on a post beside it, and the red-and-yellow swim flags by the water
    static void BuildLifeguardTower()
    {
        Transform tower = new GameObject("Lifeguard Tower").transform;
        tower.localPosition = TowerSpot;
        Color paint = Color.white;
        const float Deck = 2.1f;
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Tower Leg", new Vector3(x * 0.75f, Deck / 2f, z * 0.75f), new Vector3(0.14f, Deck, 0.14f), paint, tower, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Tower Deck", new Vector3(0f, Deck, 0f), new Vector3(1.8f, 0.1f, 1.8f), Wood, tower, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Tower Rail", new Vector3(0f, Deck + 0.5f, 0.88f), new Vector3(1.8f, 0.06f, 0.06f), paint, tower, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Tower Rail", new Vector3(side * 0.88f, Deck + 0.5f, 0f), new Vector3(0.06f, 0.06f, 1.8f), paint, tower, false, 0.3f);
        // The ladder up the south side
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Ladder Rail", new Vector3(side * 0.3f, Deck / 2f, -1.05f), new Vector3(0.06f, Deck + 0.2f, 0.06f), paint, new Vector3(-12f, 0f, 0f), tower, false, 0.3f);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Cube, "Ladder Step", new Vector3(0f, 0.3f + i * 0.33f, -1.13f + i * 0.07f), new Vector3(0.6f, 0.05f, 0.08f), Wood, tower, false, 0.3f);
        // The lifeguard's chair, a red-and-white sunshade, the red flag and a sign
        Shapes.Part(PrimitiveType.Cube, "Chair Seat", new Vector3(0f, Deck + 0.45f, -0.2f), new Vector3(0.6f, 0.06f, 0.5f), BeachPeople.LifeguardRed, tower, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Chair Back", new Vector3(0f, Deck + 0.75f, -0.45f), new Vector3(0.6f, 0.6f, 0.06f), BeachPeople.LifeguardRed, tower, false, 0.3f);
        for (int s = 0; s < 6; s++)
            Shapes.Part(PrimitiveType.Cube, "Sunshade Cloth", new Vector3(-0.85f + s * 0.34f, Deck + 1.8f, 0f), new Vector3(0.34f, 0.04f, 2.0f), s % 2 == 0 ? BeachPeople.LifeguardRed : Color.white, tower, false, 0.3f);
        for (int x = -1; x <= 1; x += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Sunshade Pole", new Vector3(x * 0.85f, Deck + 0.9f, 0.85f), new Vector3(0.04f, 0.9f, 0.04f), paint, tower, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Flag Pole", new Vector3(0.85f, Deck + 2.4f, -0.85f), new Vector3(0.04f, 1.2f, 0.04f), paint, tower, false, 0.3f);
        Transform cloth = new GameObject("Flag Cloth").transform;
        cloth.SetParent(tower, false);
        cloth.localPosition = new Vector3(0.85f, Deck + 3.3f, -0.85f);
        Shapes.Part(PrimitiveType.Cube, "Flag Red", new Vector3(0.3f, 0f, 0f), new Vector3(0.6f, 0.35f, 0.015f), BeachPeople.LifeguardRed, cloth, false, 0.2f);
        CarnivalProps.Sign(tower, new Vector3(0f, Deck - 0.3f, -0.9f), Vector3.back, new Vector2(1.5f, 0.35f), "LIFEGUARD", BeachPeople.LifeguardRed, Color.white, 0.22f);
        BeachProps.LifeRing(tower, new Vector3(0.82f, 1.2f, 0f), Vector3.right);
        BeachProps.Seagull(tower, new Vector3(-0.5f, Deck + 1.82f, 0.4f), 60f, true, out _, out _);

        // The tide board on its post, with today's tide times
        TideBoard = CarnivalProps.SignOnPost(null, TideBoardFoot, Vector3.back, 1.2f, new Vector2(1.1f, 0.8f), "", new Color(0.2f, 0.45f, 0.8f), Color.white, 0.07f);
        SchoolProps.Write(TideBoard, "TIDE TIMES", new Vector2(0f, 0.28f), 0.09f, Color.white);
        TideTimes = new GameObject("Tide Times").transform;
        TideTimes.SetParent(TideBoard, false);
        SchoolProps.Write(TideTimes, "High tide  9:00 am\nLow tide  3:15 pm\nHigh tide  9:30 pm", new Vector2(0f, -0.08f), 0.065f, Color.white);

        // The swim flags: swim between the red-and-yellow flags!
        swimFlags.Add(BeachProps.SwimFlag(null, new Vector3(-3.6f, 0f, 9.4f))); // just past where the wave foam reaches
        swimFlags.Add(BeachProps.SwimFlag(null, new Vector3(3.6f, 0f, 9.4f)));
    }

    // ================= Sandcastle contest =================

    // A roped-off square of sand with three sandcastles in it (Meera's is the biggest), the contest sign,
    // and the judges' table with the golden spade trophy on a stand
    static void BuildSandcastleContest()
    {
        Transform contest = new GameObject("Sandcastle Contest").transform;
        Vector3 min = new Vector3(-7.4f, 0f, 2.6f), max = new Vector3(-2.2f, 0f, 7.4f);
        Vector3[] corners = { min, new Vector3(max.x, 0f, min.z), max, new Vector3(min.x, 0f, max.z) };
        for (int i = 0; i < 4; i++)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Rope Post", corners[i] + new Vector3(0f, 0.4f, 0f), new Vector3(0.06f, 0.4f, 0.06f), Wood, contest, false, 0.2f);
            CarnivalProps.Piece(contest, "Rope", corners[i] + new Vector3(0f, 0.7f, 0f), corners[(i + 1) % 4] + new Vector3(0f, 0.7f, 0f), 0.025f, new Color(0.85f, 0.75f, 0.5f), 0.1f);
        }
        MeerasCastle = BeachProps.Sandcastle(contest, CastleSpot, 1.6f, "MEERA", new Color(1f, 0.45f, 0.7f));
        BeachProps.Sandcastle(contest, new Vector3(-3.4f, 0f, 6.2f), 1.1f, "TEAM 2", new Color(0.3f, 0.6f, 0.95f));
        BeachProps.Sandcastle(contest, new Vector3(-6.4f, 0f, 6.6f), 0.9f, "TEAM 3", new Color(0.3f, 0.8f, 0.45f));
        BeachProps.ToyBucket(contest, new Vector3(-4.2f, 0f, 3.4f), BeachProps.BeachColors[2]);

        // The judges' table, with a white cloth, the trophy and the contest sign
        Vector3 table = JudgesTableTop;
        Shapes.Part(PrimitiveType.Cube, "Table Top", table + new Vector3(0f, -0.02f, 0f), new Vector3(1.6f, 0.04f, 0.7f), Color.white, contest, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Table Cloth Front", table + new Vector3(0f, -0.25f, -0.36f), new Vector3(1.6f, 0.45f, 0.01f), new Color(0.2f, 0.45f, 0.85f), contest, false, 0.1f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", table + new Vector3(x * 0.72f, -0.38f, z * 0.3f), new Vector3(0.05f, 0.76f, 0.05f), Color.white, contest, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Trophy Stand", table + new Vector3(0f, 0.04f, 0f), new Vector3(0.24f, 0.04f, 0.24f), new Color(0.2f, 0.2f, 0.22f), contest, false, 0.6f);
        Trophy = new GameObject("Golden Spade Trophy").transform;
        Trophy.SetParent(contest, false);
        Trophy.localPosition = table + new Vector3(0f, 0.08f, 0f);
        Color gold = new Color(1f, 0.8f, 0.25f);
        Shapes.Part(PrimitiveType.Cube, "Trophy Gold Blade", new Vector3(0f, 0.32f, 0f), new Vector3(0.16f, 0.2f, 0.02f), gold, Trophy, false, 0.95f);
        Shapes.Part(PrimitiveType.Cylinder, "Trophy Gold Handle", new Vector3(0f, 0.1f, 0f), new Vector3(0.03f, 0.12f, 0.03f), gold, Trophy, false, 0.95f);
        Shapes.Part(PrimitiveType.Cube, "Trophy Gold Grip", new Vector3(0f, 0.0f, 0f), new Vector3(0.1f, 0.03f, 0.03f), gold, Trophy, false, 0.95f);
        CarnivalProps.SignOnPost(contest, new Vector3(-6.0f, 0f, 1.3f), Vector3.back, 1.1f, new Vector2(1.6f, 0.6f), "SANDCASTLE\nCONTEST\nPrizes at 4:00!", Color.white, new Color(0.85f, 0.3f, 0.2f), 0.09f);
    }

    // ================= The family's picnic =================

    // A big striped umbrella, two towels, the cool box, the picnic basket, Dad's newspaper and a toy bucket
    static void BuildPicnic()
    {
        Transform picnic = new GameObject("Family Picnic").transform;
        BeachProps.Umbrella(picnic, PicnicSpot, new Color(0.95f, 0.3f, 0.3f), Color.white, 6f);
        BeachProps.Towel(picnic, PicnicSpot + new Vector3(-0.6f, 0f, -0.4f), 10f, new Vector2(0.9f, 1.8f), new Color(0.2f, 0.6f, 0.95f), Color.white);
        BeachProps.Towel(picnic, PicnicSpot + new Vector3(0.6f, 0f, -0.3f), -8f, new Vector2(0.9f, 1.8f), new Color(1f, 0.6f, 0.2f), new Color(1f, 0.9f, 0.4f));
        CoolBox = BeachProps.CoolBox(picnic, PicnicSpot + new Vector3(1.1f, 0f, 0.6f), 20f, false);
        BeachProps.PicnicBasket(picnic, PicnicSpot + new Vector3(-1.2f, 0f, 0.7f), -15f);
        BeachProps.ToyBucket(picnic, PicnicSpot + new Vector3(0.2f, 0f, 1.2f), BeachProps.BeachColors[4]);
        Transform paper = SchoolProps.Note(picnic, PicnicSpot + new Vector3(0.5f, 0.015f, 0.2f), 170f, new Vector2(0.3f, 0.4f), "", 0.02f, SchoolProps.Ink);
        SchoolProps.Write(paper, "BEACH TIMES", new Vector2(0f, 0.15f), 0.035f, Color.black);
        for (int i = 0; i < 6; i++)
            SchoolProps.Line(paper, new Vector2(-0.12f, 0.08f - i * 0.04f), new Vector2(0.12f, 0.08f - i * 0.04f), 0.008f, new Color(0.5f, 0.5f, 0.5f), 0.001f);
    }

    // ================= Beach cricket =================

    // Two sets of stumps on the sand near the boat, with a worn strip between them where everyone runs
    static void BuildCricket()
    {
        Transform cricket = new GameObject("Beach Cricket").transform;
        Stumps = BeachProps.CricketStumps(cricket, NearStumps);
        BeachProps.CricketStumps(cricket, FarStumps);
        Shapes.Part(PrimitiveType.Cube, "Wet Sand", (NearStumps + FarStumps) / 2f + new Vector3(0f, 0.003f, 0f), new Vector3(1.2f, 0.004f, 5.6f), BeachProps.SandColor * 0.93f, cricket, false, 0.05f);
        PeopleBuilder.BuildCricketBall(cricket, FarStumps + new Vector3(0.6f, 0.036f, 0.4f));
    }

    // ================= Rock pools =================

    // Big rocks at the west end of the beach, with little pools of clear water between them (starfish and shells inside)
    static void BuildRockPools()
    {
        Transform rocks = new GameObject("Rock Pools").transform;
        for (int i = 0; i < 14; i++)
        {
            Vector3 spot = new Vector3(Rand(-18.8f, -14.6f), 0f, Rand(2.5f, 12f));
            float size = Rand(0.8f, 2.2f);
            Shapes.Part(PrimitiveType.Sphere, "Rock", spot, new Vector3(size * Rand(1f, 1.5f), size * 0.7f, size), new Color(0.5f, 0.47f, 0.42f) * Rand(0.85f, 1.1f), rocks, true, 0.15f);
        }
        foreach (Vector3 pool in new[] { new Vector3(-14.8f, 0.01f, 6.4f), new Vector3(-15.6f, 0.01f, 9.6f) })
        {
            GameObject water = Shapes.Part(PrimitiveType.Cylinder, "Rock Pool Water", pool, new Vector3(1.4f, 0.01f, 1.1f), new Color(0.35f, 0.7f, 0.75f), rocks, false, 0.95f);
            Shapes.SeeThrough(water, 0.6f);
            BeachProps.Starfish(rocks, pool + new Vector3(0.2f, -0.005f, 0.1f), new Color(1f, 0.45f, 0.3f), 30f);
            BeachProps.Shell(rocks, pool + new Vector3(-0.3f, 0f, -0.2f), new Color(0.95f, 0.85f, 0.8f), 60f);
        }
    }

    // ================= The pier =================

    // A long wooden pier out over the sea: a ramp up from the sand, a board deck on posts, railings with lamp posts,
    // a ladder down to the water, a bench at the end, and seagulls sitting on the rail posts
    static void BuildPier()
    {
        Transform pier = new GameObject("Pier").transform;
        float w = PierHalfWidth;
        float length = PierEndZ - PierStartZ;
        Color boards = new Color(0.62f, 0.48f, 0.34f);

        // The ramp up from the sand, and the deck
        float rampLength = PierStartZ - RampStartZ;
        float rampAngle = Mathf.Atan2(PierDeckY, rampLength) * Mathf.Rad2Deg;
        float rampSlope = Mathf.Sqrt(rampLength * rampLength + PierDeckY * PierDeckY);
        Shapes.Part(PrimitiveType.Cube, "Pier Deck", new Vector3(PierX, PierDeckY / 2f - 0.05f, (RampStartZ + PierStartZ) / 2f), new Vector3(w * 2f, 0.1f, rampSlope), boards, new Vector3(-rampAngle, 0f, 0f), pier, true, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Pier Deck", new Vector3(PierX, PierDeckY - 0.06f, (PierStartZ + PierEndZ) / 2f), new Vector3(w * 2f, 0.12f, length), boards, pier, true, 0.2f);
        for (float z = PierStartZ; z < PierEndZ; z += 0.3f) // the gaps between the boards
            Shapes.Part(PrimitiveType.Cube, "Pier Board Line", new Vector3(PierX, PierDeckY + 0.001f, z), new Vector3(w * 2f, 0.002f, 0.02f), boards * 0.75f, pier, false);

        // The posts underneath, standing in the sea (and on the sand at the start)
        for (float z = PierStartZ; z <= PierEndZ; z += 2.5f)
            for (int side = -1; side <= 1; side += 2)
                Shapes.Part(PrimitiveType.Cylinder, "Pier Post", new Vector3(PierX + side * (w - 0.1f), (PierDeckY - 1.5f) / 2f, z), new Vector3(0.22f, (PierDeckY + 1.5f) / 2f, 0.22f), new Color(0.4f, 0.3f, 0.2f), pier, false, 0.2f);

        // Railings on both sides (with invisible walls), lamp posts, and a rail across the end
        for (int side = -1; side <= 1; side += 2)
        {
            float x = PierX + side * (w - 0.04f);
            for (int r = 0; r < 2; r++)
                Shapes.Part(PrimitiveType.Cube, "Pier Rail", new Vector3(x, PierDeckY + 0.5f + r * 0.45f, (PierStartZ + PierEndZ) / 2f), new Vector3(0.06f, 0.06f, length), Color.white, pier, false, 0.3f);
            for (float z = PierStartZ; z <= PierEndZ; z += 2f)
                Shapes.Part(PrimitiveType.Cube, "Pier Rail Post", new Vector3(x, PierDeckY + 0.5f, z), new Vector3(0.08f, 1.0f, 0.08f), Color.white, pier, false, 0.3f);
            Blocker(pier, new Vector3(x + side * 0.05f, 1.5f, (RampStartZ + PierEndZ) / 2f), new Vector3(0.15f, 3f, PierEndZ - RampStartZ));
            for (float z = PierStartZ + 4f; z < PierEndZ; z += 8f)
                CarnivalProps.LampPost(pier, new Vector3(x, PierDeckY, z), false);
        }
        Shapes.Part(PrimitiveType.Cube, "Pier Rail", new Vector3(PierX, PierDeckY + 0.95f, PierEndZ), new Vector3(w * 2f, 0.06f, 0.06f), Color.white, pier, false, 0.3f);
        Blocker(pier, new Vector3(PierX, 1.5f, PierEndZ + 0.05f), new Vector3(w * 2f, 3f, 0.15f));
        CarnivalProps.Bench(pier, new Vector3(PierX, PierDeckY, PierEndZ - 1.2f), 0f);

        // The ladder down to the water on the east side (a gap in the rail there)
        Vector3 ladder = PierLadderTop;
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Ladder Rail Metal", ladder + new Vector3(0.06f, -0.5f, side * 0.25f), new Vector3(0.05f, 1.9f, 0.05f), new Color(0.7f, 0.72f, 0.75f), pier, false, 0.7f);
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Cube, "Ladder Step Metal", ladder + new Vector3(0.06f, -1.3f + i * 0.33f, 0f), new Vector3(0.05f, 0.04f, 0.5f), new Color(0.7f, 0.72f, 0.75f), pier, false, 0.7f);

        // Seagulls sitting on the rail posts
        BeachProps.Seagull(pier, new Vector3(PierX + w - 0.04f, PierDeckY + 1.0f, 20f), -90f, true, out _, out _);
        BeachProps.Seagull(pier, new Vector3(PierX - w + 0.04f, PierDeckY + 1.0f, 26f), 90f, true, out _, out _);

        // A sign at the start of the pier
        CarnivalProps.SignOnPost(pier, new Vector3(PierX - w - 0.4f, 0f, RampStartZ - 0.2f), Vector3.back, 1.4f, new Vector2(1.1f, 0.4f), "THE PIER", Color.white, RailBlue, 0.15f);
    }

    // ================= Captain Pinto's boat =================

    // His blue rowing boat, "SEAGULL", pulled up on the sand, with a fishing net, a lobster pot, a bucket of fish
    // and a rope tied to a stake
    static void BuildPintosBoat()
    {
        Transform spot = new GameObject("Captain Pinto's Spot").transform;
        PintosBoat = BeachProps.RowingBoat(spot, BoatSpot, 8f, "SEAGULL", new Color(0.2f, 0.45f, 0.8f));
        // A fishing net spread over the side, a lobster pot and a bucket of fish
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Cube, "Fishing Net", BoatSpot + new Vector3(-0.9f, 0.05f + i * 0.02f, -0.6f + i * 0.25f), new Vector3(0.6f, 0.02f, 0.3f), new Color(0.35f, 0.55f, 0.45f), new Vector3(0f, i * 20f, 10f), spot, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Lobster Pot Net", BoatSpot + new Vector3(1.2f, 0.25f, -1.2f), new Vector3(0.5f, 0.25f, 0.5f), new Color(0.6f, 0.5f, 0.35f), spot, false, 0.1f);
        Transform bucket = CarnivalProps.Bucket(spot, BoatSpot + new Vector3(1.2f, 0f, 0.2f), false);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Capsule, "Fish", new Vector3(-0.05f + i * 0.05f, 0.28f, 0f), new Vector3(0.05f, 0.09f, 0.03f), new Color(0.7f, 0.75f, 0.8f), new Vector3(0f, i * 40f, 80f), bucket, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Boat Stake", BoatSpot + new Vector3(0f, 0.25f, -2.4f), new Vector3(0.06f, 0.25f, 0.06f), Wood, spot, false, 0.2f);
        CarnivalProps.Piece(spot, "Boat Rope", BoatSpot + new Vector3(0f, 0.45f, -2.4f), BoatSpot + new Vector3(0f, 0.5f, -1.5f), 0.03f, new Color(0.85f, 0.75f, 0.5f), 0.1f);
    }
}
