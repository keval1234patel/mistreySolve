using UnityEngine;

// ZooPlaces builds everything inside Sunny Hills Zoo (see ZooBuilder.cs for the map), and keeps the spots and
// things that puzzles use: counter tops, benches, signs, the keeper's notice board, the clocks, and so on.
public static partial class ZooBuilder
{
    // ---------- Spots that puzzles use ----------
    public const float BenchSeatY = 0.47f;                                              // the top of a park bench seat
    public static readonly Vector3 GiftCounterTop = new Vector3(-4.95f, 1.0f, -11.5f);   // Mr. Gupta's counter
    public static readonly Vector3 KioskCounterTop = new Vector3(4.85f, 1.0f, -11.5f);   // the snack kiosk's counter
    public static readonly Vector3 StatueTop = new Vector3(-3.0f, 0.8f, -6.6f);          // the top of the lion statue's stone block
    public static readonly Vector3 MapBoardSpot = new Vector3(3.2f, 0f, -6.8f);          // the foot of the zoo map board
    public static readonly Vector3 PicnicTableTop = new Vector3(11.5f, 0.75f, -11.5f);
    public static readonly Vector3 MonkeyCentre = new Vector3(-10.5f, 0f, -4.5f);        // the middle of Monkey Island
    public static readonly Vector3 PenguinCentre = new Vector3(10.5f, 0f, -4.5f);        // the middle of the penguin pool
    public const float IslandFenceRadius = 3.5f, PenguinFenceRadius = 3.4f;
    public static readonly Vector3 ParrotSpot = new Vector3(-13.8f, 0f, 5.7f);           // the middle of the parrot perch
    public static readonly Vector3 KeeperTableTop = new Vector3(-6.2f, 0.8f, 3.9f);      // the feeding table by the keeper's hut
    public static readonly Vector3 HutDoor = new Vector3(-9.4f, 0f, 4.75f);
    public static readonly Vector3 FountainCentre = new Vector3(0f, 0f, 5.5f);
    public const float FountainRimY = 0.5f, FountainRadius = 1.5f;
    public static readonly Vector3 FountainBench = new Vector3(-2.7f, 0f, 5.5f);         // the bench west of the fountain
    public static readonly Vector3 FountainBenchEast = new Vector3(2.7f, 0f, 5.5f);
    public static readonly Vector3 PondCentre = new Vector3(8.5f, 0f, 5.5f);
    public const float PondRadius = 2.0f, PondFenceRadius = 2.4f;
    public static readonly Vector3 DuckBench = new Vector3(8.5f, 0f, 2.7f);              // the bench in front of the duck pond
    public static readonly Vector3 PhotoBoardSpot = new Vector3(13.9f, 0f, 5.5f);
    public static readonly Vector3 HayFeeder = new Vector3(-3.0f, 0f, 13.4f);            // the tall pole with hay for the giraffes

    // The signs in front of each animal (where their posts stand)
    public static readonly Vector3 MonkeySignSpot = new Vector3(-9.0f, 0f, -0.75f);
    public static readonly Vector3 PenguinSignSpot = new Vector3(9.0f, 0f, -0.75f);
    public static readonly Vector3 ParrotSignSpot = new Vector3(-12.2f, 0f, 3.1f);
    public static readonly Vector3 ElephantSignSpot = new Vector3(-10.8f, 0f, 11.75f);
    public static readonly Vector3 GiraffeSignSpot = new Vector3(2.4f, 0f, 11.75f);
    public static readonly Vector3 LionSignSpot = new Vector3(9.0f, 0f, 11.75f);
    public const float SignHeight = 1.0f;          // how tall the sign posts are (the board sits on top)

    // ---------- Things that puzzles change ----------
    public static TextMesh KeeperBoardText { get; private set; }     // the keeper's notice board on the hut
    public static SchoolProps.WallClock HutClock { get; private set; }
    public static SchoolProps.WallClock ShopClock { get; private set; }
    public static Transform Statue { get; private set; }             // the stone lion on his block
    public static Vector3 StatueHead => StatueTop + new Vector3(0.42f, 0.52f, 0f);
    public static Transform BigToyGiraffe { get; private set; }      // the big cuddly giraffe outside the gift shop
    public static Transform KioskBalloon { get; private set; }       // the red balloon tied to the snack kiosk
    public static Transform Penguins { get; private set; }           // the group of four penguins
    public static Transform FountainWater { get; private set; }      // the water in the fountain's bowl
    public static GameObject CarrotCrate { get; private set; }       // the crate of carrots on the feeding table

    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);
    static readonly Color WaterBlue = new Color(0.3f, 0.62f, 0.85f);
    static readonly Color Stone = new Color(0.66f, 0.63f, 0.58f);
    static readonly Color Ochre = new Color(0.86f, 0.68f, 0.45f);
    static readonly Color Cream = new Color(0.97f, 0.94f, 0.85f);
    static readonly Color ShopRed = new Color(0.85f, 0.25f, 0.22f);
    static readonly Color SkyBlue = new Color(0.25f, 0.55f, 0.9f);

    // A flat disc of water (seen through a little) at height y
    static GameObject Water(Transform parent, Vector3 centre, float radius, float y)
    {
        GameObject water = Shapes.Part(PrimitiveType.Cylinder, "Water", new Vector3(centre.x, y, centre.z), new Vector3(radius * 2f, 0.01f, radius * 2f), WaterBlue, parent, false, 0.95f);
        Shapes.Glow(water, new Color(0.03f, 0.08f, 0.12f));
        return water;
    }

    // A sign on a post at the side of a path, for one of the animals
    static void AnimalSign(Transform parent, Vector3 foot, Vector3 outward, string words, Color board)
    {
        CarnivalProps.SignOnPost(parent, foot, outward, SignHeight, new Vector2(1.5f, 0.5f), words, board, Color.white, 0.2f);
    }

    // ================= South: the gift shop and the lion statue =================

    // Mr. Gupta's gift shop: a little shop open at the front (east), with a striped awning, a long counter,
    // shelves of cuddly toys and T-shirts, a clock, and a big cuddly giraffe outside
    static void BuildGiftShop()
    {
        Transform shop = new GameObject("Gift Shop").transform;
        const float BackX = -9.2f, FrontX = -4.6f, SouthZ = -13.6f, NorthZ = -9.4f, Height = 2.8f;
        Shapes.Part(PrimitiveType.Cube, "Shop Wall", new Vector3(BackX, Height / 2f, (SouthZ + NorthZ) / 2f), new Vector3(0.2f, Height, NorthZ - SouthZ), Cream, shop, true, 0.2f);
        foreach (float z in new[] { SouthZ, NorthZ })
            Shapes.Part(PrimitiveType.Cube, "Shop Wall", new Vector3((BackX + FrontX) / 2f, Height / 2f, z), new Vector3(FrontX - BackX, Height, 0.2f), Cream, shop, true, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Shop Floor", new Vector3((BackX + FrontX) / 2f, 0.01f, (SouthZ + NorthZ) / 2f), new Vector3(FrontX - BackX, 0.02f, NorthZ - SouthZ), new Color(0.7f, 0.55f, 0.4f), shop, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Shop Roof", new Vector3((BackX + FrontX) / 2f - 0.1f, Height + 0.1f, (SouthZ + NorthZ) / 2f), new Vector3(FrontX - BackX + 0.6f, 0.2f, NorthZ - SouthZ + 0.6f), ZooGreen, shop, false, 0.3f);

        // A red-and-white striped awning over the front, and the shop's sign
        for (int i = 0; i < 8; i++)
            Shapes.Part(PrimitiveType.Cube, "Awning Stripe", new Vector3(FrontX + 0.4f, Height - 0.15f, SouthZ + 0.26f + i * 0.52f), new Vector3(0.9f, 0.04f, 0.52f), i % 2 == 0 ? ShopRed : Color.white, new Vector3(0f, 0f, -18f), shop, false, 0.3f);
        Transform sign = CarnivalProps.Sign(shop, new Vector3(FrontX + 0.02f, Height + 0.45f, (SouthZ + NorthZ) / 2f), Vector3.right, new Vector2(2.6f, 0.55f), "", SunYellow, ShopRed, 0.3f);
        SchoolProps.Write(sign, "GIFT SHOP", Vector2.zero, 0.32f, ShopRed);
        foreach (float z in new[] { SouthZ + 0.25f, NorthZ - 0.25f }) // two pillars at the front corners
            Shapes.Part(PrimitiveType.Cube, "Shop Pillar", new Vector3(FrontX - 0.1f, Height / 2f, z), new Vector3(0.4f, Height, 0.4f), Cream, shop, true, 0.2f);
        ShopClock = SchoolProps.BuildWallClock(shop, new Vector3(FrontX + 0.1f, 2.15f, NorthZ - 0.25f), Vector3.right, 0.17f, 10, 0);

        // The long counter across the front (nobody can walk into the shop - Mr. Gupta stands behind it)
        Shapes.Part(PrimitiveType.Cube, "Shop Counter", new Vector3(GiftCounterTop.x, 0.5f, GiftCounterTop.z), new Vector3(0.6f, 1.0f, NorthZ - SouthZ - 0.2f), new Color(0.6f, 0.4f, 0.25f), shop, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Counter Top", new Vector3(GiftCounterTop.x, 0.99f, GiftCounterTop.z), new Vector3(0.66f, 0.03f, NorthZ - SouthZ - 0.1f), SunYellow, shop, false, 0.4f);
        Transform front = SchoolProps.OnSurface(shop, "Counter Front", new Vector3(GiftCounterTop.x + 0.31f, 0.6f, GiftCounterTop.z), Vector3.right);
        SchoolProps.Write(front, "Toys  *  Hats  *  T-shirts", Vector2.zero, 0.09f, ZooGreen);

        // Shelves on the back wall, full of cuddly animals and T-shirts
        for (int s = 0; s < 3; s++)
        {
            float y = 0.7f + s * 0.6f;
            Shapes.Part(PrimitiveType.Cube, "Shop Shelf", new Vector3(BackX + 0.3f, y, (SouthZ + NorthZ) / 2f), new Vector3(0.4f, 0.04f, 3.6f), new Color(0.6f, 0.4f, 0.25f), shop, false, 0.3f);
            for (int i = 0; i < 5; i++)
            {
                Vector3 p = new Vector3(BackX + 0.3f, y + 0.02f, SouthZ + 0.6f + i * 0.75f);
                switch ((i + s) % 4)
                {
                    case 0: CarnivalProps.TeddyBear(shop, p, 0.8f, new Color(0.7f, 0.5f, 0.3f), 90f); break;
                    case 1: ZooProps.Penguin(shop, p, 90f, 0.3f); break;
                    case 2: ZooProps.Monkey(shop, p, 90f, 0.45f, out _); break;
                    default:
                        Shapes.Part(PrimitiveType.Cube, "Folded T-shirt", p + new Vector3(0f, 0.04f, 0f), new Vector3(0.3f, 0.08f, 0.3f), i % 2 == 0 ? SkyBlue : SunYellow, shop, false, 0.1f);
                        break;
                }
            }
        }

        // The big cuddly giraffe standing outside the shop
        BigToyGiraffe = ZooProps.Giraffe(null, new Vector3(-4.1f, 0f, -9.0f), 90f, 0.3f, out _);
        BigToyGiraffe.name = "Big Toy Giraffe";
    }

    // The stone lion statue beside the main path: a lion lying on a stone block, with a name plate
    static void BuildLionStatue()
    {
        Transform statue = new GameObject("Lion Statue").transform;
        Shapes.Part(PrimitiveType.Cube, "Statue Block", StatueTop + new Vector3(0f, -0.4f, 0f), new Vector3(1.0f, 0.8f, 1.5f), Stone * 0.9f, statue, true, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Statue Block Top", StatueTop + new Vector3(0f, -0.03f, 0f), new Vector3(1.1f, 0.06f, 1.6f), Stone, statue, false, 0.2f);
        Transform plate = SchoolProps.OnSurface(statue, "Name Plate", StatueTop + new Vector3(0.51f, -0.4f, 0f), Vector3.right);
        Shapes.Part(PrimitiveType.Cube, "Plate Gold", new Vector3(0f, 0f, 0.002f), new Vector3(0.9f, 0.26f, 0.006f), new Color(0.85f, 0.7f, 0.3f), plate, false, 0.8f);
        SchoolProps.Write(plate, "ROARY THE LION", Vector2.zero, 0.09f, Black);

        // The lion himself, all in grey stone, lying down and looking at the path
        Statue = ZooProps.Lion(statue, StatueTop, 90f, 0.75f, true, true, out _);
        foreach (Renderer part in Statue.GetComponentsInChildren<Renderer>())
            if (!part.name.StartsWith("Eye")) part.material.color = Stone * (part.name.Contains("Mane") ? 0.9f : 1.05f);
    }

    // ================= South: the snack kiosk, the map board and the picnic table =================

    // The snack kiosk: a little hut open at the front (west), with a red-and-white awning, a menu board,
    // a popcorn machine and a juice tap on the counter, and a red balloon tied to the corner
    static void BuildSnackKiosk()
    {
        Transform kiosk = new GameObject("Snack Kiosk").transform;
        const float FrontX = 4.6f, BackX = 8.4f, SouthZ = -13.2f, NorthZ = -9.8f, Height = 2.6f;
        Color wall = new Color(0.98f, 0.85f, 0.55f);
        Shapes.Part(PrimitiveType.Cube, "Kiosk Wall", new Vector3(BackX, Height / 2f, (SouthZ + NorthZ) / 2f), new Vector3(0.2f, Height, NorthZ - SouthZ), wall, kiosk, true, 0.2f);
        foreach (float z in new[] { SouthZ, NorthZ })
            Shapes.Part(PrimitiveType.Cube, "Kiosk Wall", new Vector3((BackX + FrontX) / 2f, Height / 2f, z), new Vector3(BackX - FrontX, Height, 0.2f), wall, kiosk, true, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Kiosk Roof", new Vector3((BackX + FrontX) / 2f, Height + 0.1f, (SouthZ + NorthZ) / 2f), new Vector3(BackX - FrontX + 0.6f, 0.2f, NorthZ - SouthZ + 0.6f), ShopRed, kiosk, false, 0.3f);
        for (int i = 0; i < 7; i++)
            Shapes.Part(PrimitiveType.Cube, "Awning Stripe", new Vector3(FrontX - 0.4f, Height - 0.15f, SouthZ + 0.24f + i * 0.49f), new Vector3(0.9f, 0.04f, 0.49f), i % 2 == 0 ? ShopRed : Color.white, new Vector3(0f, 0f, 18f), kiosk, false, 0.3f);
        Transform menu = CarnivalProps.Sign(kiosk, new Vector3(FrontX - 0.02f, Height + 0.5f, (SouthZ + NorthZ) / 2f), Vector3.left, new Vector2(2.6f, 0.7f), "", Color.white, ShopRed, 0.2f);
        SchoolProps.Write(menu, "SNACKS", new Vector2(0f, 0.14f), 0.25f, ShopRed);
        SchoolProps.Write(menu, "Ice cream * Popcorn * Juice", new Vector2(0f, -0.17f), 0.12f, ZooGreen);

        // The counter, the popcorn machine and the juice tap
        Shapes.Part(PrimitiveType.Cube, "Kiosk Counter", new Vector3(KioskCounterTop.x, 0.5f, KioskCounterTop.z), new Vector3(0.5f, 1.0f, NorthZ - SouthZ - 0.2f), ShopRed * 0.9f, kiosk, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Counter Top", new Vector3(KioskCounterTop.x, 0.99f, KioskCounterTop.z), new Vector3(0.56f, 0.03f, NorthZ - SouthZ - 0.1f), Color.white, kiosk, false, 0.4f);
        Vector3 popcorn = KioskCounterTop + new Vector3(0.05f, 0f, -1.1f);
        Shapes.Part(PrimitiveType.Cube, "Popcorn Machine", popcorn + new Vector3(0f, 0.05f, 0f), new Vector3(0.4f, 0.1f, 0.4f), ShopRed, kiosk, false, 0.4f);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Popcorn Glass", popcorn + new Vector3(0f, 0.3f, 0f), new Vector3(0.38f, 0.4f, 0.38f), new Color(0.85f, 0.95f, 1f), kiosk, false, 0.95f);
        Shapes.SeeThrough(glass, 0.2f);
        CarnivalProps.PopcornPile(kiosk, popcorn + new Vector3(0f, 0.1f, 0f), 0.16f, 0.12f, 30, 5);
        Shapes.Part(PrimitiveType.Cube, "Popcorn Machine Top", popcorn + new Vector3(0f, 0.52f, 0f), new Vector3(0.42f, 0.05f, 0.42f), ShopRed, kiosk, false, 0.4f);
        Vector3 juice = KioskCounterTop + new Vector3(0.05f, 0f, 1.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Juice Jar", juice + new Vector3(0f, 0.22f, 0f), new Vector3(0.3f, 0.2f, 0.3f), new Color(1f, 0.6f, 0.15f), kiosk, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Juice Tap", juice + new Vector3(-0.17f, 0.08f, 0f), new Vector3(0.04f, 0.05f, 0.04f), new Color(0.7f, 0.7f, 0.72f), new Vector3(0f, 0f, 90f), kiosk, false, 0.8f);

        // A red balloon tied to the front corner
        KioskBalloon = CarnivalProps.Balloon(kiosk, new Vector3(FrontX - 0.2f, 1.6f, NorthZ + 0.1f), new Color(0.9f, 0.15f, 0.15f), 0.9f);
        KioskBalloon.name = "Kiosk Balloon";
    }

    // The zoo map board beside the main path: a big painted map with every place on it
    static void BuildMapBoard()
    {
        Transform map = new GameObject("Zoo Map").transform;
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Map Post", MapBoardSpot + new Vector3(0.05f, 0.9f, side * 0.9f), new Vector3(0.08f, 0.9f, 0.08f), ZooProps.Wood, map, true, 0.2f);
        Transform board = CarnivalProps.Sign(map, MapBoardSpot + new Vector3(0f, 1.45f, 0f), Vector3.left, new Vector2(1.9f, 1.3f), "", new Color(0.55f, 0.78f, 0.45f), Black, 0.1f);
        SchoolProps.Write(board, "ZOO MAP", new Vector2(0f, 0.53f), 0.13f, Black);

        // The map seen from the south: the board's right is east, its top is north
        void Place(string name, float x, float z, Color colour)
        {
            Vector2 p = new Vector2(x / 17f * 0.85f, -0.55f + (z + 15f) / 33f * 1.0f);
            Shapes.Part(PrimitiveType.Cube, "Map Patch", new Vector3(p.x, p.y, -0.003f), new Vector3(0.36f, 0.13f, 0.004f), colour, board, false, 0.2f);
            SchoolProps.Write(board, name, p, 0.045f, Black).transform.localPosition += new Vector3(0f, 0f, -0.004f);
        }
        Shapes.Part(PrimitiveType.Cube, "Map Path", new Vector3(0f, -0.08f, -0.002f), new Vector3(0.08f, 0.9f, 0.003f), PathSand, board, false, 0.2f);
        Place("Elephants", -10f, 15f, new Color(0.75f, 0.75f, 0.8f));
        Place("Giraffes", 0.5f, 15f, GiraffeColour);
        Place("Lions", 11f, 15f, new Color(0.95f, 0.65f, 0.3f));
        Place("Parrots", -14f, 5.5f, new Color(0.95f, 0.4f, 0.4f));
        Place("Keeper hut", -7.6f, 5.5f, new Color(0.8f, 0.65f, 0.45f));
        Place("Fountain", 0f, 5.5f, new Color(0.6f, 0.8f, 0.95f));
        Place("Duck pond", 8.5f, 5.5f, new Color(0.6f, 0.8f, 0.95f));
        Place("Monkeys", -10.5f, -4.5f, new Color(0.7f, 0.55f, 0.35f));
        Place("Penguins", 10.5f, -4.5f, new Color(0.85f, 0.92f, 1f));
        Place("Gift shop", -7f, -11.5f, SunYellow);
        Place("Snacks", 6.5f, -11.5f, new Color(1f, 0.6f, 0.6f));
        Place("You are here", 0f, -13.5f, Color.white);
    }

    static readonly Color GiraffeColour = new Color(1f, 0.85f, 0.45f);

    // A picnic table with two benches and a big striped umbrella
    static void BuildPicnicTable()
    {
        Transform picnic = new GameObject("Picnic Table").transform;
        Color wood = new Color(0.62f, 0.42f, 0.24f);
        Shapes.Part(PrimitiveType.Cube, "Picnic Top", PicnicTableTop + new Vector3(0f, -0.03f, 0f), new Vector3(1.8f, 0.06f, 0.9f), wood, picnic, true, 0.2f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Picnic Leg", new Vector3(PicnicTableTop.x + side * 0.75f, 0.36f, PicnicTableTop.z), new Vector3(0.08f, 0.72f, 1.5f), wood * 0.9f, picnic, false, 0.2f);
            Shapes.Part(PrimitiveType.Cube, "Picnic Seat", new Vector3(PicnicTableTop.x, 0.45f, PicnicTableTop.z + side * 0.7f), new Vector3(1.8f, 0.05f, 0.3f), wood, picnic, true, 0.2f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Umbrella Pole", PicnicTableTop + new Vector3(0f, 0.6f, 0f), new Vector3(0.05f, 0.65f, 0.05f), Color.white, picnic, false, 0.5f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * 45f;
            Shapes.Part(PrimitiveType.Cube, "Umbrella Cloth", PicnicTableTop + new Vector3(0f, 1.3f, 0f) + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, -0.15f, 0.6f), new Vector3(0.5f, 0.03f, 1.2f), i % 2 == 0 ? SunYellow : ZooGreen, new Vector3(-15f, a, 0f), picnic, false, 0.2f);
        }
    }

    // ================= Monkey Island and the penguin pool =================

    // Monkey Island: a round grassy island in a moat, with a big tree, a climbing pole with a platform,
    // a rope between them, some rocks, and three cheeky monkeys. A wooden fence goes all round.
    static void BuildMonkeyIsland()
    {
        Transform island = new GameObject("Monkey Island").transform;
        Vector3 c = MonkeyCentre;
        Water(island, c, 3.1f, 0.02f);
        Shapes.Part(PrimitiveType.Sphere, "Island", c, new Vector3(3.8f, 1.0f, 3.8f), new Color(0.45f, 0.62f, 0.3f), island, false, 0.05f);
        ZooProps.Tree(island, c + new Vector3(0.4f, 0.3f, 0.3f), 4.2f, 31);
        Vector3 pole = c + new Vector3(-1.1f, 0f, -0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Climbing Pole", pole + new Vector3(0f, 1.1f, 0f), new Vector3(0.12f, 1.1f, 0.12f), ZooProps.Wood, island, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Monkey Platform", pole + new Vector3(0f, 2.2f, 0f), new Vector3(0.8f, 0.05f, 0.8f), ZooProps.Wood, island, false, 0.2f);
        CarnivalProps.Piece(island, "Monkey Rope", pole + new Vector3(0f, 2.0f, 0f), c + new Vector3(0.3f, 2.2f, 0.2f), 0.04f, new Color(0.8f, 0.7f, 0.5f));
        for (int i = 0; i < 4; i++)
        {
            float a = i * 1.6f + 0.4f;
            Shapes.Part(PrimitiveType.Sphere, "Rock", c + new Vector3(Mathf.Cos(a) * 1.3f, 0.35f, Mathf.Sin(a) * 1.3f), new Vector3(0.6f, 0.4f, 0.5f), Stone, island, false, 0.1f);
        }
        RoundFence(island, c, IslandFenceRadius, 1.0f, 16, ZooProps.Wood, false);
        AnimalSign(island, MonkeySignSpot, Vector3.forward, "MONKEY ISLAND", new Color(0.55f, 0.35f, 0.2f));

        // The three monkeys: one on the platform, one on the island, one on a rock. They bob, and one waves.
        Transform m1 = ZooProps.Monkey(island, pole + new Vector3(0f, 2.25f, 0f), 60f, 1f, out Transform wave);
        Transform m2 = ZooProps.Monkey(island, c + new Vector3(1.0f, 0.38f, 1.0f), 45f, 1f, out _);
        Transform m3 = ZooProps.Monkey(island, c + new Vector3(1.25f, 0.36f, -0.75f), 100f, 0.85f, out Transform scratch);
        Motion.AddBob(m1, 0.05f, 2.2f);
        Motion.AddBob(m2, 0.08f, 3.0f);
        Motion.AddBob(m3, 0.04f, 2.6f);
        Motion.AddSwing(wave, Vector3.right, 40f, 3f);
        Motion.AddSwing(scratch, Vector3.forward, 20f, 4f);
    }

    // The penguin pool: blue water, white ice rocks with a slide, and four penguins (they wobble), behind a low
    // glass fence
    static void BuildPenguinPool()
    {
        Transform pool = new GameObject("Penguin Pool").transform;
        Vector3 c = PenguinCentre;
        Shapes.Part(PrimitiveType.Cylinder, "Pool Edge", c + new Vector3(0f, 0.06f, 0f), new Vector3(6.6f, 0.06f, 6.6f), new Color(0.9f, 0.93f, 0.96f), pool, false, 0.3f);
        Water(pool, c, 3.0f, 0.13f);
        Color ice = new Color(0.92f, 0.96f, 1f);
        Shapes.Part(PrimitiveType.Sphere, "Ice Rock", c + new Vector3(1.4f, 0.2f, -1.2f), new Vector3(2.0f, 1.2f, 1.6f), ice, pool, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Ice Rock", c + new Vector3(-0.4f, 0.15f, -1.9f), new Vector3(1.6f, 0.8f, 1.1f), ice, pool, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Penguin Slide", c + new Vector3(0.4f, 0.45f, -0.6f), new Vector3(0.5f, 0.05f, 1.5f), SkyBlue, new Vector3(-25f, -30f, 0f), pool, false, 0.7f);

        // Four penguins: two on the ice rock, two at the water's edge. They wobble from side to side.
        Penguins = new GameObject("Penguins").transform;
        Penguins.SetParent(pool, false);
        Vector3[] spots = { c + new Vector3(1.2f, 0.78f, -1.1f), c + new Vector3(1.8f, 0.7f, -1.5f), c + new Vector3(-0.9f, 0.13f, 1.1f), c + new Vector3(-1.7f, 0.13f, 0.3f) };
        float[] yaws = { -30f, -60f, -20f, -70f };
        for (int i = 0; i < spots.Length; i++)
        {
            Transform penguin = ZooProps.Penguin(Penguins, spots[i], yaws[i], i == 1 ? 0.8f : 1f);
            Motion.AddSwing(penguin, Vector3.forward, 7f, 3f + i * 0.4f);
        }

        RoundFence(pool, c, PenguinFenceRadius, 1.1f, 16, Color.white, true);
        AnimalSign(pool, PenguinSignSpot, Vector3.forward, "PENGUIN POOL", SkyBlue);
    }

    // ================= Second row: parrots, the keeper's hut, the fountain, the duck pond, the photo board =================

    // The parrot perch: a wooden frame with two perches and three bright parrots, inside a low rail
    static void BuildParrotPerch()
    {
        Transform perch = new GameObject("Parrot Perch").transform;
        Vector3 c = ParrotSpot;
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Perch Post", c + new Vector3(side * 0.8f, 1.0f, 0f), new Vector3(0.1f, 1.0f, 0.1f), ZooProps.Wood, perch, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Perch Bar", c + new Vector3(0f, 1.9f, 0f), new Vector3(0.06f, 0.85f, 0.06f), ZooProps.Wood, new Vector3(0f, 0f, 90f), perch, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Perch Bar", c + new Vector3(0f, 1.3f, 0f), new Vector3(0.05f, 0.85f, 0.05f), ZooProps.Wood, new Vector3(0f, 0f, 90f), perch, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Seed Tray", c + new Vector3(0f, 0.8f, 0f), new Vector3(0.5f, 0.04f, 0.5f), SunYellow, perch, false, 0.3f);
        Transform p1 = ZooProps.Parrot(perch, c + new Vector3(-0.45f, 1.93f, 0f), 180f, 1f, new Color(0.9f, 0.15f, 0.15f), new Color(0.15f, 0.4f, 0.9f));
        Transform p2 = ZooProps.Parrot(perch, c + new Vector3(0.35f, 1.93f, 0f), 170f, 1f, new Color(0.2f, 0.5f, 0.95f), new Color(1f, 0.8f, 0.15f));
        Transform p3 = ZooProps.Parrot(perch, c + new Vector3(0f, 1.33f, 0f), 190f, 1f, new Color(0.2f, 0.75f, 0.3f), new Color(0.95f, 0.3f, 0.2f));
        Motion.AddBob(p1, 0.03f, 3f);
        Motion.AddBob(p2, 0.03f, 2.5f);
        Motion.AddBob(p3, 0.03f, 3.5f);
        Railing(perch, c + new Vector3(-1.3f, 0f, -1.1f), c + new Vector3(1.3f, 0f, -1.1f), false);
        Railing(perch, c + new Vector3(-1.3f, 0f, 1.1f), c + new Vector3(1.3f, 0f, 1.1f), false);
        Railing(perch, c + new Vector3(-1.3f, 0f, -1.1f), c + new Vector3(-1.3f, 0f, 1.1f), false);
        Railing(perch, c + new Vector3(1.3f, 0f, -1.1f), c + new Vector3(1.3f, 0f, 1.1f), false);
        AnimalSign(perch, ParrotSignSpot, Vector3.back, "PARROTS", new Color(0.85f, 0.25f, 0.25f));
    }

    // Keeper Tara's hut: a little wooden hut with a green roof, a door, a notice board with the feeding times,
    // a clock, and the feeding table outside (with a crate of carrots)
    static void BuildKeeperHut()
    {
        Transform hut = new GameObject("Keeper Hut").transform;
        const float WestX = -10.2f, EastX = -6.8f, SouthZ = 4.8f, NorthZ = 7.6f, Height = 2.5f;
        Color plank = new Color(0.68f, 0.5f, 0.32f);
        Shapes.Part(PrimitiveType.Cube, "Hut Walls", new Vector3((WestX + EastX) / 2f, Height / 2f, (SouthZ + NorthZ) / 2f), new Vector3(EastX - WestX, Height, NorthZ - SouthZ), plank, hut, true, 0.15f);
        for (int i = 1; i < 8; i++) // plank lines on the front
            Shapes.Part(PrimitiveType.Cube, "Plank Line", new Vector3((WestX + EastX) / 2f, i * 0.31f, SouthZ - 0.005f), new Vector3(EastX - WestX, 0.015f, 0.01f), plank * 0.8f, hut, false, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Hut Roof", new Vector3((WestX + EastX) / 2f, Height + 0.15f, (SouthZ + NorthZ) / 2f), new Vector3(EastX - WestX + 0.6f, 0.3f, NorthZ - SouthZ + 0.6f), ZooGreen, hut, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Hut Door", HutDoor + new Vector3(0f, 0.95f, -0.02f), new Vector3(0.9f, 1.9f, 0.06f), new Color(0.4f, 0.26f, 0.15f), hut, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Door Knob", HutDoor + new Vector3(0.32f, 0.95f, -0.07f), Vector3.one * 0.06f, SunYellow, hut, false, 0.8f);
        CarnivalProps.Sign(hut, new Vector3(HutDoor.x, 2.2f, SouthZ - 0.03f), Vector3.back, new Vector2(1.3f, 0.3f), "KEEPER'S HUT", ZooGreen, Color.white, 0.14f);

        // The notice board, and the clock above it
        Transform board = CarnivalProps.Sign(hut, new Vector3(-7.9f, 1.35f, SouthZ - 0.03f), Vector3.back, new Vector2(1.3f, 0.9f), "", new Color(0.75f, 0.55f, 0.35f), Black, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Notice Paper", new Vector3(0f, 0f, -0.002f), new Vector3(1.15f, 0.78f, 0.004f), Color.white, board, false, 0.1f);
        KeeperBoardText = SchoolProps.Write(board, "FEEDING TIMES\nPenguins 10:00\nMonkeys 11:00\nGiraffes 12:00\nLions 2:00", Vector2.zero, 0.08f, Black);
        KeeperBoardText.transform.localPosition += new Vector3(0f, 0f, -0.006f);
        HutClock = SchoolProps.BuildWallClock(hut, new Vector3(-7.9f, 2.15f, SouthZ), Vector3.back, 0.18f, 10, 0);

        // The feeding table, with a crate of carrots on it
        Color tableWood = new Color(0.55f, 0.38f, 0.22f);
        Shapes.Part(PrimitiveType.Cube, "Feeding Table", KeeperTableTop + new Vector3(0f, -0.03f, 0f), new Vector3(1.6f, 0.06f, 0.7f), tableWood, hut, true, 0.2f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(KeeperTableTop.x + x * 0.72f, 0.4f, KeeperTableTop.z + z * 0.28f), new Vector3(0.06f, 0.8f, 0.06f), tableWood * 0.9f, hut, false, 0.2f);
        CarrotCrate = new GameObject("Carrot Crate");
        CarrotCrate.transform.SetParent(hut, false);
        CarrotCrate.transform.localPosition = KeeperTableTop + new Vector3(-0.55f, 0f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Crate", new Vector3(0f, 0.08f, 0f), new Vector3(0.4f, 0.16f, 0.3f), new Color(0.75f, 0.6f, 0.4f), CarrotCrate.transform, false, 0.1f);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Capsule, "Carrot", new Vector3(-0.12f + (i % 3) * 0.12f, 0.17f, -0.06f + (i / 3) * 0.12f), new Vector3(0.04f, 0.09f, 0.04f), new Color(1f, 0.5f, 0.1f), new Vector3(90f, i * 20f, 0f), CarrotCrate.transform, false, 0.3f);

        // A broom leaning on the hut, and a coiled hose on the west wall
        Shapes.Part(PrimitiveType.Cylinder, "Broom Handle", new Vector3(EastX + 0.1f, 0.75f, SouthZ + 0.3f), new Vector3(0.03f, 0.75f, 0.03f), ZooProps.Wood, new Vector3(0f, 0f, -10f), hut, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Broom Head", new Vector3(EastX + 0.22f, 0.08f, SouthZ + 0.3f), new Vector3(0.1f, 0.16f, 0.3f), new Color(0.85f, 0.7f, 0.3f), hut, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Hose Reel", new Vector3(WestX - 0.1f, 1.0f, 6.2f), new Vector3(0.6f, 0.08f, 0.6f), new Color(0.2f, 0.6f, 0.25f), new Vector3(0f, 0f, 90f), hut, false, 0.4f);
    }

    // The fountain in the middle of the plaza: a round stone basin, a column with a bowl, and splashing water,
    // with a bench on each side
    static void BuildFountain()
    {
        Transform fountain = new GameObject("Fountain").transform;
        Vector3 c = FountainCentre;
        Shapes.Part(PrimitiveType.Cylinder, "Fountain Basin", c + new Vector3(0f, FountainRimY / 2f, 0f), new Vector3(FountainRadius * 2f, FountainRimY / 2f, FountainRadius * 2f), Stone, fountain, true, 0.3f);
        GameObject pool = Water(fountain, c, FountainRadius - 0.12f, FountainRimY + 0.005f);
        pool.name = "Fountain Water";
        FountainWater = pool.transform;
        Shapes.Part(PrimitiveType.Cylinder, "Fountain Column", c + new Vector3(0f, 0.9f, 0f), new Vector3(0.25f, 0.45f, 0.25f), Stone, fountain, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Fountain Bowl", c + new Vector3(0f, 1.38f, 0f), new Vector3(0.9f, 0.06f, 0.9f), Stone, fountain, false, 0.3f);
        GameObject jet = Shapes.Part(PrimitiveType.Capsule, "Fountain Jet", c + new Vector3(0f, 1.6f, 0f), new Vector3(0.12f, 0.3f, 0.12f), new Color(0.75f, 0.9f, 1f), fountain, false, 0.95f);
        Shapes.SeeThrough(jet, 0.55f);
        Motion.AddBob(jet.transform, 0.12f, 4f);
        for (int i = 0; i < 6; i++) // water falling from the bowl
        {
            float a = i * Mathf.PI / 3f;
            GameObject fall = Shapes.Part(PrimitiveType.Cylinder, "Falling Water", c + new Vector3(Mathf.Cos(a) * 0.43f, 1.0f, Mathf.Sin(a) * 0.43f), new Vector3(0.05f, 0.38f, 0.05f), new Color(0.75f, 0.9f, 1f), fountain, false, 0.95f);
            Shapes.SeeThrough(fall, 0.45f);
        }
        CarnivalProps.Bench(fountain, FountainBench, 90f);
        CarnivalProps.Bench(fountain, FountainBenchEast, -90f);
        foreach (Vector3 pot in new[] { new Vector3(-3.2f, 0f, 2.9f), new Vector3(3.2f, 0f, 2.9f), new Vector3(-3.2f, 0f, 8.1f), new Vector3(3.2f, 0f, 8.1f) })
        {
            Shapes.Part(PrimitiveType.Cylinder, "Flower Pot", pot + new Vector3(0f, 0.25f, 0f), new Vector3(0.6f, 0.25f, 0.6f), new Color(0.8f, 0.45f, 0.3f), fountain, true, 0.2f);
            Shapes.Part(PrimitiveType.Cylinder, "Pot Soil", pot + new Vector3(0f, 0.5f, 0f), new Vector3(0.54f, 0.005f, 0.54f), new Color(0.3f, 0.2f, 0.12f), fountain, false, 0.05f);
            Color flowers = pot.x * (pot.z - 5f) > 0f ? new Color(1f, 0.35f, 0.45f) : new Color(1f, 0.8f, 0.25f); // red and yellow pots, corner to corner
            GardenPlants.BuildFlowerClump("Pot Leaves", fountain, pot + new Vector3(0f, 0.58f, 0f), new Vector3(0.28f, 0.17f, 0.28f), 130, 0.05f, 24, 0.04f, flowers, 90);
        }
    }

    // The duck pond: water with lily pads and reeds, three ducks paddling round, a low fence and a bench
    static void BuildDuckPond()
    {
        Transform pond = new GameObject("Duck Pond").transform;
        Vector3 c = PondCentre;
        Shapes.Part(PrimitiveType.Cylinder, "Pond Edge", c + new Vector3(0f, 0.02f, 0f), new Vector3(PondRadius * 2f + 0.3f, 0.02f, PondRadius * 2f + 0.3f), new Color(0.55f, 0.48f, 0.38f), pond, false, 0.1f);
        Water(pond, c, PondRadius, 0.045f);
        for (int i = 0; i < 5; i++) // lily pads
        {
            float a = i * 1.3f;
            GardenPlants.BuildLilyPad(pond, c + new Vector3(Mathf.Cos(a) * 1.4f, 0.072f, Mathf.Sin(a) * 1.4f), 0.17f, i * 80f);
            if (i % 2 == 0)
                GardenPlants.BuildWaterLily(pond, c + new Vector3(Mathf.Cos(a) * 1.4f, 0.076f, Mathf.Sin(a) * 1.4f));
        }
        for (int i = 0; i < 14; i++) // reeds at the back
        {
            float a = Mathf.PI * (0.2f + i * 0.045f);
            Vector3 foot = c + new Vector3(Mathf.Cos(a) * 1.85f, 0.03f, Mathf.Sin(a) * 1.85f);
            for (int b = 0; b < 3; b++) // three long leaves in every bunch, leaning different ways
                GardenPlants.BuildReed(pond, foot + PlantSculpture.Direction(b * 120f + i * 40f) * 0.05f, 0.62f + (i * 2 + b * 3) % 5 * 0.05f, new Vector3(b * 5f - 4f, b * 120f + i * 47f, 0f));
            if (i % 3 == 0) GardenPlants.BuildBulrush(pond, foot, 0.78f);
        }
        bool[] white = { true, false, true };
        for (int i = 0; i < 3; i++)
        {
            Transform duck = ZooProps.Duck(pond, c, 0f, white[i]);
            Motion.AddPaddle(duck, c + new Vector3(0f, 0.045f, 0f), 0.7f + i * 0.35f, (i % 2 == 0 ? 0.25f : -0.2f));
        }
        RoundFence(pond, c, PondFenceRadius, 0.6f, 14, ZooProps.Wood, false);
        CarnivalProps.Bench(pond, DuckBench, 0f);
        AnimalSign(pond, new Vector3(5.9f, 0f, 3.0f), Vector3.back, "DUCK POND", new Color(0.3f, 0.6f, 0.75f));
    }

    // The animal photo board: a big cartoon tiger painted on a jungle-green board, with a hole where its face should be,
    // for funny photos. Its striped orange head goes round the hole, with round ears and a white muzzle and whiskers
    // below it; its striped body, white tummy, paws and tail are below the head, standing on painted grass.
    static void BuildPhotoBoard()
    {
        Transform photo = new GameObject("Photo Board").transform;
        Vector3 c = PhotoBoardSpot;
        Color orange = new Color(1f, 0.55f, 0.12f), jungle = new Color(0.36f, 0.66f, 0.32f), white = new Color(0.98f, 0.97f, 0.93f);
        const float HoleBottom = 1.12f, HoleTop = 1.5f, HoleHalf = 0.19f, Width = 2.0f, Bottom = 0.2f, Top = 2.2f;
        // The board, built round the face hole (left, right, below and above it)
        Shapes.Part(PrimitiveType.Cube, "Photo Board", new Vector3(c.x, (Bottom + Top) / 2f, c.z - (Width / 2f + HoleHalf) / 2f), new Vector3(0.06f, Top - Bottom, Width / 2f - HoleHalf), jungle, photo, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Photo Board", new Vector3(c.x, (Bottom + Top) / 2f, c.z + (Width / 2f + HoleHalf) / 2f), new Vector3(0.06f, Top - Bottom, Width / 2f - HoleHalf), jungle, photo, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Photo Board", new Vector3(c.x, (Bottom + HoleBottom) / 2f, c.z), new Vector3(0.06f, HoleBottom - Bottom, HoleHalf * 2f), jungle, photo, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Photo Board", new Vector3(c.x, (HoleTop + Top) / 2f, c.z), new Vector3(0.06f, Top - HoleTop, HoleHalf * 2f), jungle, photo, true, 0.3f);

        // The painting on the front (west side). Flat painted shapes, nearer layers a little further out (more negative z)
        Transform face = SchoolProps.OnSurface(photo, "Tiger Picture", new Vector3(c.x - 0.035f, 0f, c.z), Vector3.left);
        const float Paint = 0.004f;
        float midY = (HoleBottom + HoleTop) / 2f;
        // Grass along the bottom
        Shapes.Part(PrimitiveType.Cube, "Tiger Grass", new Vector3(0f, Bottom + 0.08f, 0.002f), new Vector3(Width, 0.16f, Paint), jungle * 0.7f, face, false, 0.3f);

        // The body (behind the head), its white tummy, paws, stripes and a curly striped tail
        Shapes.Part(PrimitiveType.Sphere, "Tiger Body", new Vector3(0f, 0.62f, 0f), new Vector3(1.1f, 0.75f, Paint), orange, face, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Tiger Tummy", new Vector3(0f, 0.56f, -0.004f), new Vector3(0.46f, 0.5f, Paint), white, face, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Tiger Paw", new Vector3(side * 0.3f, 0.3f, -0.008f), new Vector3(0.28f, 0.15f, Paint), white, face, false, 0.3f);
            for (int s = 0; s < 3; s++) // body stripes, curving round the sides
                Shapes.Part(PrimitiveType.Cube, "Tiger Stripe", new Vector3(side * (0.34f + s * 0.06f), 0.48f + s * 0.14f, -0.006f), new Vector3(0.05f, 0.2f, Paint), Black, new Vector3(0f, 0f, side * (35f + s * 10f)), face, false, 0.3f);
        }
        for (int t = 0; t < 4; t++) // the tail, rising from the body on the left (as you look at it), with black bands
        {
            Vector3 at = new Vector3(-0.58f - t * 0.09f, 0.62f + t * 0.1f, -0.002f);
            Shapes.Part(PrimitiveType.Sphere, "Tiger Tail", at, new Vector3(0.12f, 0.12f, Paint), orange, face, false, 0.3f);
            if (t % 2 == 1) Shapes.Part(PrimitiveType.Cube, "Tiger Stripe", at + new Vector3(0f, 0f, -0.004f), new Vector3(0.035f, 0.12f, Paint), Black, new Vector3(0f, 0f, 45f), face, false, 0.3f);
        }
        Shapes.Part(PrimitiveType.Sphere, "Tiger Tail Tip", new Vector3(-0.58f - 4 * 0.09f, 0.62f + 4 * 0.1f, -0.002f), new Vector3(0.11f, 0.11f, Paint), Black, face, false, 0.3f);

        // The head, round the face hole: a band above it, one each side, rounded top corners and fluffy white cheeks
        Shapes.Part(PrimitiveType.Cube, "Tiger Head", new Vector3(0f, HoleTop + 0.12f, -0.004f), new Vector3(0.66f, 0.24f, Paint), orange, face, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Tiger Head", new Vector3(side * (HoleHalf + 0.12f), midY, -0.004f), new Vector3(0.24f, HoleTop - HoleBottom, Paint), orange, face, false, 0.3f);
            Shapes.Part(PrimitiveType.Sphere, "Tiger Head", new Vector3(side * 0.3f, HoleTop + 0.12f, -0.004f), new Vector3(0.26f, 0.26f, Paint), orange, face, false, 0.3f);
            Shapes.Part(PrimitiveType.Sphere, "Tiger Cheek", new Vector3(side * 0.42f, midY - 0.1f, -0.008f), new Vector3(0.2f, 0.3f, Paint), white, face, false, 0.3f);
            // Round ears with a black rim and a white middle
            Vector3 ear = new Vector3(side * 0.3f, HoleTop + 0.3f, -0.002f);
            Shapes.Part(PrimitiveType.Sphere, "Tiger Ear", ear, new Vector3(0.22f, 0.22f, Paint), Black, face, false, 0.3f);
            Shapes.Part(PrimitiveType.Sphere, "Tiger Ear", ear + new Vector3(0f, 0f, -0.003f), new Vector3(0.17f, 0.17f, Paint), orange, face, false, 0.3f);
            Shapes.Part(PrimitiveType.Sphere, "Tiger Ear Inside", ear + new Vector3(0f, -0.01f, -0.006f), new Vector3(0.09f, 0.09f, Paint), white, face, false, 0.3f);
            // Stripes on the sides of the head
            for (int s = 0; s < 2; s++)
                Shapes.Part(PrimitiveType.Cube, "Tiger Stripe", new Vector3(side * (HoleHalf + 0.15f), midY + 0.08f + s * 0.1f, -0.01f), new Vector3(0.16f, 0.035f, Paint), Black, new Vector3(0f, 0f, side * -15f), face, false, 0.3f);
        }
        for (int s = -1; s <= 1; s++) // stripes on the forehead
            Shapes.Part(PrimitiveType.Cube, "Tiger Stripe", new Vector3(s * 0.09f, HoleTop + 0.13f, -0.008f), new Vector3(0.035f, 0.14f - Mathf.Abs(s) * 0.03f, Paint), Black, new Vector3(0f, 0f, s * -12f), face, false, 0.3f);

        // The white muzzle under the hole, with a pink nose and whiskers
        Shapes.Part(PrimitiveType.Sphere, "Tiger Muzzle", new Vector3(0f, HoleBottom - 0.145f, -0.01f), new Vector3(0.56f, 0.26f, Paint), white, face, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Tiger Nose", new Vector3(0f, HoleBottom - 0.03f, -0.014f), new Vector3(0.1f, 0.06f, Paint), new Color(0.95f, 0.5f, 0.55f), face, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            for (int w = 0; w < 3; w++)
                Shapes.Part(PrimitiveType.Cube, "Tiger Whisker", new Vector3(side * 0.3f, HoleBottom - 0.07f - w * 0.05f, -0.014f), new Vector3(0.28f, 0.012f, Paint), Black, new Vector3(0f, 0f, side * (w - 1) * -12f), face, false, 0.3f);

        SchoolProps.Write(face, "SAY ROAR!", new Vector2(0f, Top - 0.15f), 0.13f, Black).transform.localPosition += new Vector3(0f, 0f, -0.006f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Board Leg", new Vector3(c.x + 0.25f, 0.5f, c.z + side * 0.85f), new Vector3(0.07f, 0.5f, 0.07f), ZooProps.Wood, new Vector3(0f, 0f, 25f), photo, false, 0.2f);
    }

    // ================= North: the elephants, the giraffes and the lions =================

    // The elephant yard: a log fence, the elephant house with its big arched door, a pool, a pile of hay,
    // a big elephant and Ellie the baby elephant (their trunks swing)
    static void BuildElephantYard()
    {
        Transform yard = new GameObject("Elephant Yard").transform;
        const float WestX = -16.6f, EastX = -5.2f;
        Shapes.Part(PrimitiveType.Cube, "Yard Earth", new Vector3((WestX + EastX) / 2f, 0.008f, (NorthFenceZ + MaxZ) / 2f), new Vector3(EastX - WestX, 0.01f, MaxZ - NorthFenceZ), new Color(0.72f, 0.6f, 0.42f), yard, false, 0.05f);
        LogFence(yard, new Vector3(MinX, 0f, NorthFenceZ), new Vector3(EastX, 0f, NorthFenceZ), 1.2f);

        // The elephant house: sandy walls, a big dark arched doorway and a red roof
        Vector3 house = new Vector3(-13.0f, 0f, 16.4f);
        Shapes.Part(PrimitiveType.Cube, "Elephant House", house + new Vector3(0f, 1.8f, 0f), new Vector3(5.0f, 3.6f, 2.6f), Ochre, yard, false, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Elephant House Roof", house + new Vector3(0f, 3.75f, 0f), new Vector3(5.4f, 0.3f, 3.0f), new Color(0.7f, 0.3f, 0.2f), yard, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Big Doorway", house + new Vector3(0f, 1.2f, -1.31f), new Vector3(1.8f, 2.4f, 0.04f), new Color(0.2f, 0.14f, 0.1f), yard, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Door Arch", house + new Vector3(0f, 2.4f, -1.31f), new Vector3(1.8f, 0.02f, 1.8f), new Color(0.2f, 0.14f, 0.1f), new Vector3(90f, 0f, 0f), yard, false, 0.1f);
        Water(yard, new Vector3(-7.4f, 0f, 16.0f), 1.4f, 0.03f);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Sphere, "Hay", new Vector3(-15.4f + (i % 3) * 0.45f, 0.2f + (i / 3) * 0.25f, 13.6f + (i % 2) * 0.3f), new Vector3(0.7f, 0.4f, 0.6f), new Color(0.9f, 0.78f, 0.4f), yard, false, 0.05f);

        Transform big = ZooProps.Elephant(yard, new Vector3(-10.2f, 0f, 15.1f), 165f, 1f, out Transform bigTrunk);
        Transform baby = ZooProps.Elephant(yard, new Vector3(-7.7f, 0f, 13.9f), 200f, 0.55f, out Transform babyTrunk);
        baby.name = "Ellie the Baby Elephant";
        Motion.AddSwing(bigTrunk, Vector3.forward, 12f, 0.8f);
        Motion.AddSwing(babyTrunk, Vector3.forward, 18f, 1.3f);
        Motion.AddSwing(big, Vector3.up, 3f, 0.3f);
        AnimalSign(yard, ElephantSignSpot, Vector3.back, "ELEPHANTS", new Color(0.5f, 0.5f, 0.56f));

        // Stone walls between the yards (and so nobody climbs round the end of the fence)
        StoneWall(yard, -4.7f);
        StoneWall(yard, 5.7f);
    }

    // The giraffe yard: a tall wooden fence, an acacia tree, a tall pole with a basket of hay, and two giraffes
    static void BuildGiraffeYard()
    {
        Transform yard = new GameObject("Giraffe Yard").transform;
        const float WestX = -4.2f, EastX = 5.2f;
        Shapes.Part(PrimitiveType.Cube, "Yard Earth", new Vector3((WestX + EastX) / 2f, 0.008f, (NorthFenceZ + MaxZ) / 2f), new Vector3(EastX - WestX, 0.01f, MaxZ - NorthFenceZ), new Color(0.78f, 0.68f, 0.45f), yard, false, 0.05f);
        LogFence(yard, new Vector3(WestX, 0f, NorthFenceZ), new Vector3(EastX, 0f, NorthFenceZ), 1.8f);
        ZooProps.AcaciaTree(yard, new Vector3(2.9f, 0f, 16.3f), 3.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Hay Pole", HayFeeder + new Vector3(0f, 1.6f, 0f), new Vector3(0.1f, 1.6f, 0.1f), ZooProps.Wood, yard, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Hay Basket", HayFeeder + new Vector3(0f, 3.25f, 0f), new Vector3(0.7f, 0.2f, 0.7f), new Color(0.4f, 0.3f, 0.2f), yard, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Hay", HayFeeder + new Vector3(0f, 3.45f, 0f), new Vector3(0.7f, 0.3f, 0.7f), new Color(0.9f, 0.78f, 0.4f), yard, false, 0.05f);

        Transform g1 = ZooProps.Giraffe(yard, new Vector3(-1.4f, 0f, 14.8f), 200f, 1f, out Transform neck1);
        Transform g2 = ZooProps.Giraffe(yard, new Vector3(2.3f, 0f, 14.3f), 155f, 0.85f, out Transform neck2);
        Motion.AddSwing(neck1, Vector3.right, 6f, 0.5f);
        Motion.AddSwing(neck2, Vector3.forward, 5f, 0.4f);
        AnimalSign(yard, GiraffeSignSpot, Vector3.back, "GIRAFFES", new Color(0.85f, 0.6f, 0.2f));
    }

    // The lion den: a tall glass wall at the front, a big pile of rocks with the lion asleep on top, and the lioness
    static void BuildLionDen()
    {
        Transform den = new GameObject("Lion Den").transform;
        const float WestX = 6.2f, EastX = 16.6f;
        Shapes.Part(PrimitiveType.Cube, "Den Earth", new Vector3((WestX + EastX) / 2f, 0.008f, (NorthFenceZ + MaxZ) / 2f), new Vector3(EastX - WestX, 0.01f, MaxZ - NorthFenceZ), new Color(0.75f, 0.62f, 0.4f), den, false, 0.05f);
        const float GlassHeight = 2.3f;
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Den Glass", new Vector3((WestX + MaxX) / 2f, GlassHeight / 2f, NorthFenceZ), new Vector3(MaxX - WestX, GlassHeight, 0.04f), new Color(0.75f, 0.9f, 1f), den, true, 0.95f);
        Shapes.SeeThrough(glass, 0.12f);
        for (float x = WestX; x <= EastX + 0.01f; x += (EastX - WestX) / 5f)
            Shapes.Part(PrimitiveType.Cube, "Glass Frame", new Vector3(x, GlassHeight / 2f, NorthFenceZ), new Vector3(0.1f, GlassHeight, 0.1f), RailGreen, den, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Glass Frame", new Vector3((WestX + EastX) / 2f, GlassHeight, NorthFenceZ), new Vector3(EastX - WestX, 0.1f, 0.12f), RailGreen, den, false, 0.4f);

        // The rocks, the sleeping lion on top, the lioness, a log and tufts of tall grass
        Color rock = new Color(0.62f, 0.52f, 0.42f);
        Shapes.Part(PrimitiveType.Sphere, "Big Rock", new Vector3(11.4f, 0.3f, 15.8f), new Vector3(3.6f, 1.6f, 2.6f), rock, den, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Big Rock", new Vector3(13.4f, 0.2f, 16.6f), new Vector3(2.4f, 1.6f, 2.0f), rock * 0.92f, den, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Rock", new Vector3(9.3f, 0.15f, 16.6f), new Vector3(1.5f, 0.8f, 1.2f), rock * 1.05f, den, false, 0.1f);
        ZooProps.Lion(den, new Vector3(11.2f, 1.02f, 15.5f), 190f, 1f, true, true, out Transform lionTail);
        ZooProps.Lion(den, new Vector3(8.6f, 0f, 14.2f), 200f, 0.85f, false, false, out Transform lionessTail);
        Motion.AddSwing(lionTail, Vector3.up, 25f, 1.1f);
        Motion.AddSwing(lionessTail, Vector3.up, 30f, 1.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Log", new Vector3(14.6f, 0.2f, 13.6f), new Vector3(0.4f, 1.0f, 0.4f), new Color(0.45f, 0.3f, 0.18f), new Vector3(0f, 30f, 90f), den, false, 0.1f);
        System.Random grassRandom = new System.Random(17);
        PlantSculpture darkGrass = new PlantSculpture(), lightGrass = new PlantSculpture();
        for (int i = 0; i < 10; i++)
            PlacePlants.AddTallGrass(darkGrass, lightGrass, new Vector3(7f + i * 0.95f, 0f, 17.4f - (i % 3) * 0.2f), 0.7f, 0.14f, 26, grassRandom);
        darkGrass.Place("Tall Grass", Vector3.zero, new Color(0.66f, 0.58f, 0.28f), den, 0.05f);
        lightGrass.Place("Tall Grass", Vector3.zero, new Color(0.82f, 0.74f, 0.42f), den, 0.05f);
        AnimalSign(den, LionSignSpot, Vector3.back, "LIONS", new Color(0.8f, 0.45f, 0.15f));
    }

    // A wooden log fence from a to b ("height" tall), with an invisible wall along it
    static void LogFence(Transform parent, Vector3 a, Vector3 b, float height)
    {
        Vector3 along = b - a;
        float length = along.magnitude;
        Vector3 direction = along / length;
        for (float d = 0f; d <= length + 0.01f; d += 1.2f)
            Shapes.Part(PrimitiveType.Cylinder, "Fence Log Post", a + direction * d + Vector3.up * (height / 2f + 0.05f), new Vector3(0.16f, height / 2f + 0.05f, 0.16f), ZooProps.Wood * 0.9f, parent, false, 0.15f);
        int rails = height > 1.5f ? 4 : 3;
        for (int r = 0; r < rails; r++)
            Shapes.Part(PrimitiveType.Cylinder, "Fence Log", (a + b) / 2f + Vector3.up * (0.3f + r * (height - 0.3f) / (rails - 1)), new Vector3(0.1f, length / 2f, 0.1f), ZooProps.Wood, new Vector3(0f, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg, 0f) + new Vector3(90f, 0f, 0f), parent, false, 0.15f);
        Blocker(parent, (a + b) / 2f + Vector3.up * 1f, new Vector3(0.2f, 2f, length), Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg);
    }

    // A thick stone wall between two yards, running north from the fence to the back of the zoo
    static void StoneWall(Transform parent, float x)
    {
        Shapes.Part(PrimitiveType.Cube, "Stone Wall", new Vector3(x, 0.8f, (NorthFenceZ + MaxZ) / 2f), new Vector3(1.0f, 1.6f, MaxZ - NorthFenceZ), Stone, parent, true, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Wall Top", new Vector3(x, 1.63f, (NorthFenceZ + MaxZ) / 2f), new Vector3(1.1f, 0.06f, MaxZ - NorthFenceZ + 0.1f), Stone * 0.9f, parent, false, 0.15f);
        GardenPlants.BuildLeafyBall("Wall Bush", GardenPlants.TreeBall, parent, new Vector3(x, 1.8f, NorthFenceZ + 0.4f), new Vector3(1.2f, 0.7f, 0.9f), new Color(0.25f, 0.48f, 0.2f), 0f);
    }

    // A signpost at the crossing, with arrows to the animals
    static void BuildSignposts()
    {
        Transform post = new GameObject("Signpost").transform;
        Vector3 foot = new Vector3(2.3f, 0f, -0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Signpost Pole", foot + new Vector3(0f, 1.3f, 0f), new Vector3(0.1f, 1.3f, 0.1f), ZooProps.Wood, post, true, 0.2f);
        string[] words = { "MONKEYS", "PENGUINS", "GIRAFFES", "GIFT SHOP" };
        Vector3[] points = { Vector3.left, Vector3.right, Vector3.forward, Vector3.back };
        Color[] colours = { new Color(0.55f, 0.35f, 0.2f), SkyBlue, new Color(0.85f, 0.6f, 0.2f), ShopRed };
        for (int i = 0; i < words.Length; i++)
        {
            Vector3 dir = points[i];
            Vector3 side = Vector3.Cross(Vector3.up, dir);   // the arrow board faces sideways (readable from the path)
            Vector3 centre = foot + new Vector3(0f, 2.3f - i * 0.3f, 0f) + dir * 0.55f;
            CarnivalProps.Sign(post, centre, side, new Vector2(1.0f, 0.22f), words[i], colours[i], Color.white, 0.1f);
            CarnivalProps.Sign(post, centre, -side, new Vector2(1.0f, 0.22f), words[i], colours[i], Color.white, 0.1f);
        }
    }
}
