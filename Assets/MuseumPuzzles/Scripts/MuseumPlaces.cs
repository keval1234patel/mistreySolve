using System.Collections.Generic;
using UnityEngine;

// The places inside the Hilltop City Museum (see MuseumBuilder for the map). Puzzles use the public spots below to put
// their clues in the right place, and the public objects to change something (hide Rexy's egg, set the clock...).
public static partial class MuseumBuilder
{
    // ---------- Rexy the dinosaur ----------
    public const float PlatformTopY = 0.4f;
    public static readonly Vector3 DinoCentre = new Vector3(0f, PlatformTopY, 2f);           // the middle of his platform
    public static readonly Vector3 NestSpot = new Vector3(-2.4f, PlatformTopY, 1.15f);        // his egg's nest, on the platform
    public static readonly Vector3 ToothCaseTop = new Vector3(2.7f, 1.0f, -0.4f);             // the little glass case with his tooth
    public static readonly Vector3 RexySignFoot = new Vector3(-1.4f, 0f, -0.3f);              // the REXY sign in front of him
    public static readonly Vector3 BehindRexy = new Vector3(1.0f, 0f, 4.3f);                  // on the floor behind his platform
    public static Vector3 RexyHeadTop { get; private set; }
    public static GameObject DinoEgg { get; private set; }
    public static GameObject DinoTooth { get; private set; }

    // ---------- Benches and the poster ----------
    public const float BenchSeatY = 0.45f;
    public static readonly Vector3 WestBench = new Vector3(-3.4f, 0f, -3.0f);    // facing north, at Rexy
    public static readonly Vector3 EastBench = new Vector3(3.4f, 0f, -3.0f);
    public static readonly Vector3 PosterSpot = new Vector3(5.0f, 0f, -1.0f);    // the DINOSAUR FACTS board (it faces south)

    // ---------- The desks by the doors ----------
    public static readonly Vector3 InfoDeskTop = new Vector3(-4.5f, 1.04f, -8.2f);
    public static readonly Vector3 GuardDeskTop = new Vector3(4.5f, 0.84f, -8.2f);
    public static Transform BigToyDino { get; private set; }                     // the big green toy dinosaur on the info desk
    public static SchoolProps.WallClock GuardClock { get; private set; }         // the clock above the guard's desk
    public static readonly Vector3 GuardClockSpot = new Vector3(4.5f, 2.6f, MinZ);
    public static List<Renderer> DeskFlowers { get; private set; }               // the red flowers in the guard's vase
    public static readonly Vector3 WaterTap = new Vector3(7.6f, 0.95f, MinZ + 0.38f);   // the drinking fountain's spout

    // ---------- The cafe ----------
    public static readonly Vector3 CafeCounterTop = new Vector3(-11.6f, 1.04f, -5.5f);
    public static readonly Vector3 CafeTableA = new Vector3(-8.6f, 0.78f, -4.0f);       // the top of the north table
    public static readonly Vector3 CafeTableB = new Vector3(-8.6f, 0.78f, -7.2f);       // the top of the south table

    // ---------- Ancient Egypt ----------
    public static readonly Vector3 MummySpot = new Vector3(-13.45f, 0f, 6.6f);   // the mummy case, against the west wall, facing east
    public static readonly Vector3 MummyFront = new Vector3(-12.6f, 0f, 6.6f);   // the floor in front of it
    public static readonly Vector3 PyramidTop = new Vector3(-10.4f, 0.8f, 8.6f);  // the top of the pyramid's plinth
    public static readonly Vector3 CatStatueTop = new Vector3(-10.4f, 0.9f, 4.2f); // the top of the cat statue's plinth
    public static readonly Vector3 EgyptBench = new Vector3(-8.0f, 0f, 6.6f);    // facing west, at the mummy
    public static Transform CatStatue { get; private set; }

    // ---------- The north wall ----------
    public static readonly Vector3 KnightSpot = new Vector3(-4.0f, 0f, 8.9f);    // the knight in armour, facing south
    public static Vector3 KnightHand { get; private set; }                      // his right glove (world)
    public static readonly Vector3 MeteoriteTop = new Vector3(3.6f, 0.8f, 8.4f);

    // ---------- Crowns and jewels ----------
    public static readonly Vector3 CrownCase = new Vector3(8.3f, 0f, 8.3f);      // each case: a plinth (1 m tall) with a glass box on top
    public static readonly Vector3 GemCase = new Vector3(11.0f, 0f, 8.3f);
    public static readonly Vector3 CoinCase = new Vector3(12.9f, 0f, 5.4f);
    public const float CaseTopY = 1.0f, CaseHalf = 0.4f;
    public static readonly Vector3 JewelBin = new Vector3(7.0f, 0f, 5.2f);
    public static readonly Vector3 StaffDoor = new Vector3(MaxX - 0.2f, 0f, 1.2f);  // the STAFF ONLY door, in the east wall

    // ---------- The art gallery ----------
    public static readonly Vector3 GalleryBench = new Vector3(11.0f, 0f, -4.6f);   // facing east, at the paintings
    public static readonly Vector3 SculptureTop = new Vector3(8.6f, 0.9f, -2.4f);
    public static Transform Sculpture { get; private set; }
    public static Transform[] Paintings { get; private set; }   // the pictures (each can be turned upside down)
    public static readonly Vector3[] PaintingSpots =
    {
        new Vector3(MaxX, 2.0f, -1.6f),   // THE SUNNY BOAT
        new Vector3(MaxX, 2.0f, -4.6f),   // THE BIG MOUNTAIN
        new Vector3(MaxX, 2.0f, -7.6f),   // FLOWERS
        new Vector3(10.8f, 2.0f, MinZ),   // NIGHT STARS (on the south wall)
    };

    // ================= Rexy =================

    // Rexy the T. rex: a big skeleton of cream bones on a low stone platform, held up by two thin steel poles, with
    // a red rope round him, his sign, his egg in a nest, and his tooth in its own little glass case
    static void BuildDinosaur()
    {
        Transform area = new GameObject("Dinosaur").transform;
        Shapes.Part(PrimitiveType.Cube, "Dino Platform", new Vector3(0f, PlatformTopY / 2f, 2f), new Vector3(6.4f, PlatformTopY, 2.8f), new Color(0.55f, 0.5f, 0.46f), area, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Platform Edge", new Vector3(0f, PlatformTopY + 0.01f, 2f), new Vector3(6.5f, 0.02f, 2.9f), new Color(0.45f, 0.4f, 0.36f), area, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Sand", new Vector3(0f, PlatformTopY + 0.015f, 2f), new Vector3(6.2f, 0.02f, 2.6f), new Color(0.85f, 0.75f, 0.55f), area, false, 0.05f);

        BuildRexy(area);

        // The red rope on gold posts round the platform
        Vector3[] posts =
        {
            new Vector3(-3.7f, 0f, 0.1f), new Vector3(0f, 0f, 0.1f), new Vector3(3.7f, 0f, 0.1f),
            new Vector3(3.7f, 0f, 3.9f), new Vector3(0f, 0f, 3.9f), new Vector3(-3.7f, 0f, 3.9f),
        };
        for (int i = 0; i < posts.Length; i++)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Rope Post Gold", posts[i] + new Vector3(0f, 0.45f, 0f), new Vector3(0.06f, 0.45f, 0.06f), Gold, area, false, 0.85f);
            Shapes.Part(PrimitiveType.Sphere, "Rope Post Gold", posts[i] + new Vector3(0f, 0.92f, 0f), Vector3.one * 0.1f, Gold, area, false, 0.85f);
            Shapes.Part(PrimitiveType.Cylinder, "Rope Post Gold", posts[i] + new Vector3(0f, 0.02f, 0f), new Vector3(0.28f, 0.02f, 0.28f), Gold, area, false, 0.85f);
            Vector3 a = posts[i] + new Vector3(0f, 0.85f, 0f), b = posts[(i + 1) % posts.Length] + new Vector3(0f, 0.85f, 0f);
            Vector3 middle = (a + b) / 2f + Vector3.down * 0.18f;
            CarnivalProps.Piece(area, "Velvet Rope", a, middle, 0.04f, MuseumRed, 0.2f);
            CarnivalProps.Piece(area, "Velvet Rope", middle, b, 0.04f, MuseumRed, 0.2f);
        }

        CarnivalProps.SignOnPost(area, RexySignFoot, Vector3.back, 0.7f, new Vector2(1.3f, 0.5f), "REXY THE T. REX\n66 million years old!", Color.white, Black, 0.085f);

        // His egg, in a nest of straw on the platform (with a little label)
        Blobs(area, NestSpot + new Vector3(0f, 0.04f, 0f), new Vector3(0.28f, 0.05f, 0.28f), 26, 0.09f, new Color(0.7f, 0.55f, 0.3f), 0.1f, 31);
        DinoEgg = MuseumProps.DinoEgg(area, NestSpot + new Vector3(0f, 0.06f, 0f), 1f);
        Transform eggLabel = SchoolProps.OnSurface(area, "Egg Label", new Vector3(NestSpot.x, 0.2f, 0.59f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Label Plate", new Vector3(0f, 0f, 0.001f), new Vector3(0.6f, 0.14f, 0.004f), Color.white, eggLabel, false, 0.3f);
        SchoolProps.Write(eggLabel, "DINOSAUR EGG", Vector2.zero, 0.07f, Black);

        // His tooth, in a little glass case on a stand in front of him
        Shapes.Part(PrimitiveType.Cube, "Tooth Plinth", new Vector3(ToothCaseTop.x, 0.5f, ToothCaseTop.z), new Vector3(0.45f, 1.0f, 0.45f), Color.white * 0.95f, area, true, 0.3f);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Case Glass", ToothCaseTop + new Vector3(0f, 0.16f, 0f), new Vector3(0.38f, 0.32f, 0.38f), new Color(0.85f, 0.95f, 1f), area, false, 0.95f);
        Shapes.SeeThrough(glass, 0.15f);
        DinoTooth = new GameObject("Rexy's Tooth");
        DinoTooth.transform.SetParent(area, false);
        DinoTooth.transform.localPosition = ToothCaseTop;
        Shapes.Part(PrimitiveType.Cube, "Cushion", new Vector3(0f, 0.02f, 0f), new Vector3(0.2f, 0.04f, 0.2f), MuseumRed, DinoTooth.transform, false, 0.2f);
        Shapes.Part(PrimitiveType.Capsule, "Bone Tooth", new Vector3(0f, 0.13f, 0f), new Vector3(0.06f, 0.09f, 0.06f), new Color(0.95f, 0.9f, 0.78f), new Vector3(0f, 0f, 12f), DinoTooth.transform, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Bone Tooth", new Vector3(-0.01f, 0.22f, 0f), new Vector3(0.035f, 0.05f, 0.035f), new Color(0.95f, 0.9f, 0.78f), DinoTooth.transform, false, 0.5f);
        Transform toothLabel = SchoolProps.OnSurface(area, "Tooth Label", new Vector3(ToothCaseTop.x, 0.8f, ToothCaseTop.z - 0.226f), Vector3.back);
        SchoolProps.Write(toothLabel, "REXY'S TOOTH", Vector2.zero, 0.045f, Black);
    }

    // Rexy's bones, facing east: a long tail, a curved spine with ribs, two big legs, tiny arms and a huge skull
    static void BuildRexy(Transform area)
    {
        Transform rexy = new GameObject("Rexy").transform;
        rexy.SetParent(area, false);
        rexy.localPosition = DinoCentre + new Vector3(-0.2f, 0f, 0f);
        Color bone = BoneColour, dark = BoneColour * 0.8f;

        // The spine: from the tip of the tail, up over the hips, along the back and up the neck to the head
        Vector3[] spine =
        {
            new Vector3(-3.0f, 0.75f, 0f), new Vector3(-2.4f, 1.15f, 0f), new Vector3(-1.7f, 1.55f, 0f), new Vector3(-1.0f, 1.85f, 0f),
            new Vector3(-0.3f, 2.0f, 0f), new Vector3(0.4f, 2.05f, 0f), new Vector3(1.0f, 2.1f, 0f), new Vector3(1.5f, 2.35f, 0f),
            new Vector3(1.8f, 2.6f, 0f),
        };
        for (int i = 0; i + 1 < spine.Length; i++)
        {
            float thick = Mathf.Lerp(0.06f, 0.16f, i / (float)(spine.Length - 2));
            if (i > 5) thick = 0.12f;
            CarnivalProps.Piece(rexy, "Bone Spine", spine[i], spine[i + 1], thick, dark, 0.3f);
            for (int v = 0; v < 3; v++) // the knobbly vertebrae along the top
            {
                Vector3 p = Vector3.Lerp(spine[i], spine[i + 1], v / 3f);
                Shapes.Part(PrimitiveType.Sphere, "Bone Vertebra", p, new Vector3(thick * 1.4f, thick * 1.5f, thick * 1.2f), bone, rexy, false, 0.3f);
                Shapes.Part(PrimitiveType.Cube, "Bone Vertebra", p + new Vector3(0f, thick, 0f), new Vector3(0.03f, thick * 1.2f, 0.04f), bone, rexy, false, 0.3f);
            }
        }

        // The ribs: curved hoops hanging under the back
        for (int i = 0; i < 6; i++)
        {
            float x = -0.5f + i * 0.28f;
            float top = Mathf.Lerp(2.0f, 2.1f, i / 5f);
            float drop = 0.85f - Mathf.Abs(i - 2.5f) * 0.1f;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 a = new Vector3(x, top, side * 0.05f);
                Vector3 b = new Vector3(x + 0.08f, top - drop * 0.45f, side * 0.38f);
                Vector3 c = new Vector3(x + 0.16f, top - drop, side * 0.15f);
                CarnivalProps.Piece(rexy, "Bone Rib", a, b, 0.045f, bone, 0.3f);
                CarnivalProps.Piece(rexy, "Bone Rib", b, c, 0.04f, bone, 0.3f);
            }
        }

        // The hips, and the two big legs: thigh, shin and a three-toed foot
        Shapes.Part(PrimitiveType.Sphere, "Bone Hip", new Vector3(-0.4f, 1.85f, 0f), new Vector3(0.7f, 0.35f, 0.5f), bone, rexy, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            float z = side * 0.33f;
            Vector3 hip = new Vector3(-0.35f, 1.75f, z), knee = new Vector3(0.05f, 1.0f, z), ankle = new Vector3(-0.3f, 0.2f, z);
            CarnivalProps.Piece(rexy, "Bone Thigh", hip, knee, 0.15f, bone, 0.3f);
            CarnivalProps.Piece(rexy, "Bone Shin", knee, ankle, 0.11f, bone, 0.3f);
            Shapes.Part(PrimitiveType.Sphere, "Bone Knee", knee, Vector3.one * 0.17f, dark, rexy, false, 0.3f);
            Shapes.Part(PrimitiveType.Sphere, "Bone Ankle", ankle, Vector3.one * 0.12f, dark, rexy, false, 0.3f);
            for (int toe = -1; toe <= 1; toe++)
                CarnivalProps.Piece(rexy, "Bone Toe", ankle + new Vector3(0f, -0.05f, 0f), new Vector3(0.15f, 0.04f, z + toe * 0.1f), 0.05f, bone, 0.3f);

            // The tiny arms
            Vector3 shoulder = new Vector3(0.95f, 1.85f, side * 0.22f), elbow = new Vector3(1.15f, 1.6f, side * 0.28f);
            CarnivalProps.Piece(rexy, "Bone Arm", shoulder, elbow, 0.05f, bone, 0.3f);
            CarnivalProps.Piece(rexy, "Bone Arm", elbow, elbow + new Vector3(0.15f, 0.05f, 0f), 0.04f, bone, 0.3f);
        }

        // The huge skull, with an open jaw, big teeth and dark eye holes
        Transform head = new GameObject("Rexy Head").transform;
        head.SetParent(rexy, false);
        head.localPosition = new Vector3(2.15f, 2.65f, 0f);
        head.localRotation = Quaternion.Euler(0f, 0f, -8f);
        Shapes.Part(PrimitiveType.Cube, "Bone Skull", new Vector3(0f, 0.05f, 0f), new Vector3(0.85f, 0.38f, 0.36f), bone, head, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Bone Skull", new Vector3(-0.3f, 0.12f, 0f), new Vector3(0.45f, 0.45f, 0.42f), bone, head, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Bone Jaw", new Vector3(0.05f, -0.24f, 0f), new Vector3(0.8f, 0.1f, 0.3f), dark, new Vector3(0f, 0f, -10f), head, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Eye Hole", new Vector3(-0.22f, 0.17f, side * 0.17f), new Vector3(0.13f, 0.11f, 0.06f), new Color(0.2f, 0.16f, 0.12f), head, false, 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Nose Hole", new Vector3(0.36f, 0.15f, side * 0.1f), new Vector3(0.06f, 0.05f, 0.05f), new Color(0.2f, 0.16f, 0.12f), head, false, 0.1f);
            for (int t = 0; t < 6; t++)
            {
                Shapes.Part(PrimitiveType.Cube, "Teeth", new Vector3(0.36f - t * 0.11f, -0.17f, side * 0.15f), new Vector3(0.03f, 0.09f, 0.03f), Color.white, new Vector3(0f, 0f, 10f), head, false, 0.6f);
                Shapes.Part(PrimitiveType.Cube, "Teeth", new Vector3(0.32f - t * 0.11f, -0.2f + t * 0.02f, side * 0.13f), new Vector3(0.025f, 0.07f, 0.025f), Color.white, new Vector3(0f, 0f, -10f), head, false, 0.6f);
            }
        }
        RexyHeadTop = head.TransformPoint(new Vector3(-0.2f, 0.36f, 0f));

        // Two thin steel poles holding him up
        Color steel = new Color(0.55f, 0.57f, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Steel Pole", new Vector3(-0.4f, 0.85f, 0f), new Vector3(0.05f, 0.85f, 0.05f), steel, rexy, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Steel Pole", new Vector3(0.9f, 1.0f, 0f), new Vector3(0.05f, 1.0f, 0.05f), steel, rexy, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Steel Pole", new Vector3(-2.0f, 0.65f, 0f), new Vector3(0.04f, 0.65f, 0.04f), steel, rexy, false, 0.8f);
    }

    // A few little round lumps in a heap (straw, crumbs, pebbles)
    static void Blobs(Transform parent, Vector3 centre, Vector3 spread, int count, float size, Color color, float shine, int seed)
    {
        SchoolProps.Blobs(parent, centre, spread, count, size, color, shine, seed);
    }

    // ================= Benches and the poster =================

    // Two benches in front of Rexy, a bin, and the DINOSAUR FACTS poster on its stand (you can see feet under it)
    static void BuildBenchesAndPoster()
    {
        Transform area = new GameObject("Benches").transform;
        CarnivalProps.Bench(area, WestBench, 0f);
        CarnivalProps.Bench(area, EastBench, 0f);
        CarnivalProps.Bin(area, new Vector3(0f, 0f, -3.6f) + new Vector3(-1.6f, 0f, 0f), new Color(0.25f, 0.35f, 0.3f));

        Transform poster = new GameObject("Poster Stand").transform;
        poster.SetParent(area, false);
        poster.localPosition = PosterSpot;
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Poster Post", new Vector3(side * 0.68f, 1.05f, 0f), new Vector3(0.05f, 1.05f, 0.05f), Black, poster, true, 0.6f);
        Transform board = CarnivalProps.Sign(poster, new Vector3(0f, 1.35f, -0.02f), Vector3.back, new Vector2(1.3f, 1.4f), "", new Color(0.2f, 0.5f, 0.3f), Color.white, 0.1f);
        SchoolProps.Write(board, "DINOSAUR FACTS", new Vector2(0f, 0.55f), 0.1f, new Color(1f, 0.85f, 0.3f));
        SchoolProps.Write(board, "T. rex was\n12 metres long!\n\nIt had\n60 big teeth!\n\nIt lived 66 million\nyears ago.", new Vector2(0f, -0.1f), 0.065f, Color.white);
    }

    // ================= The desks by the doors =================

    // The INFORMATION AND GIFTS desk, west of the doors: a long desk with leaflets and a big toy dinosaur, and a shelf
    // of gifts on the wall behind it
    static void BuildInfoDesk()
    {
        Transform area = new GameObject("Info Desk").transform;
        Vector3 desk = new Vector3(InfoDeskTop.x, 0f, InfoDeskTop.z);
        Shapes.Part(PrimitiveType.Cube, "Info Desk", desk + new Vector3(0f, 0.5f, 0f), new Vector3(2.6f, 1.0f, 0.7f), new Color(0.55f, 0.35f, 0.2f), area, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Desk Top", desk + new Vector3(0f, 1.02f, 0f), new Vector3(2.7f, 0.04f, 0.8f), new Color(0.35f, 0.22f, 0.12f), area, false, 0.6f);
        Transform front = SchoolProps.OnSurface(area, "Desk Front", desk + new Vector3(0f, 0.6f, 0.36f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Label Plate", new Vector3(0f, 0f, 0.001f), new Vector3(1.6f, 0.22f, 0.004f), MuseumRed, front, false, 0.3f);
        SchoolProps.Write(front, "INFORMATION", Vector2.zero, 0.13f, Gold);

        // Leaflets and the big green toy dinosaur on the desk
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Leaflet Paper", InfoDeskTop + new Vector3(-0.9f + i * 0.18f, 0.005f + i * 0.002f, 0.12f), new Vector3(0.15f, 0.004f, 0.21f),
                new[] { new Color(0.3f, 0.6f, 0.95f), new Color(0.95f, 0.6f, 0.2f), new Color(0.4f, 0.8f, 0.4f) }[i], new Vector3(0f, i * 8f - 8f, 0f), area, false, 0.1f);
        BigToyDino = MuseumProps.ToyDino(area, InfoDeskTop + new Vector3(0.85f, 0f, 0f), 200f, 0.9f, new Color(0.35f, 0.75f, 0.35f), "Big Toy Dinosaur");

        // The gift shelf on the wall behind: toy dinosaurs, books and snow globes
        Vector3 shelf = new Vector3(InfoDeskTop.x, 0f, MinZ + 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Shelf Back", shelf + new Vector3(0f, 1.0f, -0.05f), new Vector3(2.4f, 2.0f, 0.06f), Wood, area, true, 0.3f);
        Color[] toyColours = { new Color(0.9f, 0.4f, 0.3f), new Color(0.4f, 0.6f, 0.95f), new Color(0.95f, 0.75f, 0.25f), new Color(0.7f, 0.45f, 0.85f) };
        for (int s = 0; s < 3; s++)
        {
            float y = 0.55f + s * 0.5f;
            Shapes.Part(PrimitiveType.Cube, "Shelf", shelf + new Vector3(0f, y, 0.1f), new Vector3(2.4f, 0.04f, 0.3f), Wood, area, false, 0.3f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 spot = shelf + new Vector3(-0.85f + i * 0.56f, y + 0.02f, 0.12f);
                if (s == 0) MuseumProps.ToyDino(area, spot, 180f, 0.35f, toyColours[i]);
                else if (s == 1) Shapes.Part(PrimitiveType.Cube, "Gift Book", spot + new Vector3(0f, 0.11f, 0f), new Vector3(0.16f, 0.22f, 0.04f), toyColours[3 - i], area, false, 0.2f);
                else
                {
                    GameObject globe = Shapes.Part(PrimitiveType.Sphere, "Snow Globe Glass", spot + new Vector3(0f, 0.1f, 0f), Vector3.one * 0.12f, new Color(0.8f, 0.92f, 1f), area, false, 0.95f);
                    Shapes.SeeThrough(globe, 0.4f);
                    Shapes.Part(PrimitiveType.Cylinder, "Snow Globe Stand", spot + new Vector3(0f, 0.02f, 0f), new Vector3(0.1f, 0.02f, 0.1f), toyColours[i], area, false, 0.4f);
                }
            }
        }
        CarnivalProps.Sign(area, new Vector3(InfoDeskTop.x, 2.4f, MinZ + 0.02f), Vector3.forward, new Vector2(2.2f, 0.36f), "INFO AND GIFTS", new Color(0.15f, 0.55f, 0.55f), Color.white, 0.18f);
    }

    // The guard's desk, east of the doors: two little camera screens, a lamp, a vase of red flowers, the clock on the
    // wall above, a LOST PROPERTY box, and the drinking fountain a little further along the wall
    static void BuildGuardDesk()
    {
        Transform area = new GameObject("Guard Desk").transform;
        Vector3 desk = new Vector3(GuardDeskTop.x, 0f, GuardDeskTop.z);
        Shapes.Part(PrimitiveType.Cube, "Guard Desk", desk + new Vector3(0f, 0.4f, 0f), new Vector3(2.0f, 0.8f, 0.7f), new Color(0.3f, 0.32f, 0.38f), area, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Desk Top", desk + new Vector3(0f, 0.82f, 0f), new Vector3(2.1f, 0.04f, 0.8f), new Color(0.2f, 0.2f, 0.24f), area, false, 0.6f);
        Transform front = SchoolProps.OnSurface(area, "Desk Front", desk + new Vector3(0f, 0.5f, 0.36f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Label Plate", new Vector3(0f, 0f, 0.001f), new Vector3(1.1f, 0.2f, 0.004f), MuseumPeople.GuardNavy, front, false, 0.3f);
        SchoolProps.Write(front, "SECURITY", Vector2.zero, 0.12f, Color.white);

        // Two camera screens at the back of the desk, showing blue-grey pictures of the halls
        for (int i = 0; i < 2; i++)
        {
            Vector3 spot = GuardDeskTop + new Vector3(-0.55f + i * 0.42f, 0f, -0.22f);
            Shapes.Part(PrimitiveType.Cube, "Screen Box", spot + new Vector3(0f, 0.17f, 0f), new Vector3(0.36f, 0.28f, 0.12f), Black, area, false, 0.5f);
            GameObject screen = Shapes.Part(PrimitiveType.Cube, "Screen", spot + new Vector3(0f, 0.17f, 0.062f), new Vector3(0.32f, 0.24f, 0.004f), new Color(0.4f, 0.55f, 0.7f), area, false, 0.8f);
            Shapes.Glow(screen, new Color(0.15f, 0.22f, 0.3f));
        }

        // A vase of red flowers at the east end
        Vector3 vase = GuardDeskTop + new Vector3(0.75f, 0f, -0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Vase", vase + new Vector3(0f, 0.1f, 0f), new Vector3(0.12f, 0.1f, 0.12f), new Color(0.25f, 0.45f, 0.85f), area, false, 0.8f);
        DeskFlowers = new List<Renderer>();
        for (int i = 0; i < 5; i++)
        {
            float a = i * 72f * Mathf.Deg2Rad;
            Vector3 head = vase + new Vector3(Mathf.Cos(a) * 0.07f, 0.36f + (i % 2) * 0.05f, Mathf.Sin(a) * 0.07f);
            CarnivalProps.Piece(area, "Flower Stem", vase + new Vector3(0f, 0.18f, 0f), head, 0.012f, new Color(0.25f, 0.55f, 0.2f), 0.2f);
            GameObject flower = Shapes.Part(PrimitiveType.Sphere, "Flower Petal", head, new Vector3(0.09f, 0.06f, 0.09f), new Color(0.9f, 0.15f, 0.2f), area, false, 0.3f);
            DeskFlowers.Add(flower.GetComponent<Renderer>());
        }

        GuardClock = SchoolProps.BuildWallClock(area, GuardClockSpot, Vector3.forward, 0.28f, 10, 0);
        CarnivalProps.Sign(area, new Vector3(GuardDeskTop.x, 3.25f, MinZ + 0.02f), Vector3.forward, new Vector2(1.6f, 0.32f), "MUSEUM GUARD", MuseumPeople.GuardNavy, Color.white, 0.16f);
        CarnivalProps.Crate(area, new Vector3(6.1f, 0f, -8.9f), 0f, new Vector3(0.6f, 0.45f, 0.45f), "LOST\nPROPERTY");

        // The drinking fountain on the south wall
        Vector3 fountain = new Vector3(WaterTap.x, 0f, MinZ + 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Water Cooler", fountain + new Vector3(0f, 0.42f, 0f), new Vector3(0.45f, 0.84f, 0.35f), new Color(0.78f, 0.8f, 0.83f), area, true, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Water Cooler Bowl", fountain + new Vector3(0f, 0.86f, 0.05f), new Vector3(0.42f, 0.06f, 0.3f), new Color(0.7f, 0.72f, 0.75f), area, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap Metal", WaterTap, new Vector3(0.03f, 0.04f, 0.03f), new Color(0.75f, 0.77f, 0.8f), area, false, 0.9f);
    }

    // ================= The cafe =================

    // The cafe, in the south-west corner: a counter with a cake, muffins and a juice jug (with a shelf of cups on the
    // wall behind), a menu board, and two round tables with chairs
    static void BuildCafe()
    {
        Transform area = new GameObject("Cafe").transform;
        Vector3 counter = new Vector3(CafeCounterTop.x, 0f, CafeCounterTop.z);
        Shapes.Part(PrimitiveType.Cube, "Cafe Counter", counter + new Vector3(0f, 0.5f, 0f), new Vector3(0.7f, 1.0f, 3.0f), new Color(0.95f, 0.6f, 0.45f), area, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Countertop", counter + new Vector3(0f, 1.02f, 0f), new Vector3(0.8f, 0.04f, 3.1f), new Color(0.9f, 0.88f, 0.85f), area, false, 0.7f);

        // On the counter: a big cake on a stand, a plate of muffins and a jug of orange juice
        Vector3 cake = CafeCounterTop + new Vector3(0f, 0f, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Cake Stand", cake + new Vector3(0f, 0.06f, 0f), new Vector3(0.36f, 0.01f, 0.36f), Color.white, area, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Cake Stand", cake + new Vector3(0f, 0.03f, 0f), new Vector3(0.05f, 0.03f, 0.05f), Color.white, area, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Cake", cake + new Vector3(0f, 0.14f, 0f), new Vector3(0.3f, 0.07f, 0.3f), new Color(0.55f, 0.32f, 0.2f), area, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Cake Icing", cake + new Vector3(0f, 0.215f, 0f), new Vector3(0.31f, 0.008f, 0.31f), new Color(1f, 0.92f, 0.95f), area, false, 0.5f);
        Vector3 plate = CafeCounterTop + new Vector3(0f, 0f, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Plate", plate + new Vector3(0f, 0.008f, 0f), new Vector3(0.3f, 0.008f, 0.3f), Color.white, area, false, 0.6f);
        for (int i = 0; i < 4; i++)
        {
            Vector3 m = plate + new Vector3((i % 2 - 0.5f) * 0.12f, 0.04f, (i / 2 - 0.5f) * 0.12f);
            Shapes.Part(PrimitiveType.Cylinder, "Muffin Case", m, new Vector3(0.08f, 0.03f, 0.08f), new Color(0.9f, 0.4f, 0.5f), area, false, 0.3f);
            Shapes.Part(PrimitiveType.Sphere, "Muffin Cake", m + new Vector3(0f, 0.04f, 0f), new Vector3(0.1f, 0.07f, 0.1f), new Color(0.6f, 0.38f, 0.2f), area, false, 0.2f);
        }
        Vector3 jug = CafeCounterTop + new Vector3(0f, 0f, -0.6f);
        GameObject jugGlass = Shapes.Part(PrimitiveType.Cylinder, "Jug Glass", jug + new Vector3(0f, 0.13f, 0f), new Vector3(0.14f, 0.13f, 0.14f), new Color(0.85f, 0.95f, 1f), area, false, 0.95f);
        Shapes.SeeThrough(jugGlass, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Juice", jug + new Vector3(0f, 0.1f, 0f), new Vector3(0.12f, 0.09f, 0.12f), new Color(1f, 0.6f, 0.15f), area, false, 0.6f);

        // A shelf of cups on the west wall, and the menu board above it
        Shapes.Part(PrimitiveType.Cube, "Cafe Shelf", new Vector3(MinX + 0.18f, 1.3f, CafeCounterTop.z), new Vector3(0.3f, 0.04f, 2.4f), Wood, area, false, 0.3f);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Cup", new Vector3(MinX + 0.18f, 1.37f, CafeCounterTop.z - 1f + i * 0.4f), new Vector3(0.09f, 0.05f, 0.09f), i % 2 == 0 ? Color.white : new Color(0.95f, 0.6f, 0.45f), area, false, 0.6f);
        Transform menu = CarnivalProps.Sign(area, new Vector3(MinX + 0.02f, 2.3f, CafeCounterTop.z), Vector3.right, new Vector2(1.8f, 0.9f), "", new Color(0.15f, 0.17f, 0.16f), Color.white, 0.1f);
        SchoolProps.Write(menu, "MUSEUM CAFE", new Vector2(0f, 0.3f), 0.12f, new Color(1f, 0.85f, 0.4f));
        SchoolProps.Write(menu, "Tea      Juice\nCake    Muffins", new Vector2(0f, -0.12f), 0.09f, Color.white);

        // Two round tables, each with two chairs
        foreach (Vector3 top in new[] { CafeTableA, CafeTableB })
        {
            Vector3 foot = new Vector3(top.x, 0f, top.z);
            Shapes.Part(PrimitiveType.Cylinder, "Cafe Table", foot + new Vector3(0f, 0.75f, 0f), new Vector3(0.95f, 0.03f, 0.95f), Color.white, area, false, 0.6f);
            Shapes.Part(PrimitiveType.Cylinder, "Table Leg", foot + new Vector3(0f, 0.37f, 0f), new Vector3(0.08f, 0.37f, 0.08f), new Color(0.3f, 0.3f, 0.32f), area, true, 0.7f);
            Shapes.Part(PrimitiveType.Cylinder, "Table Leg", foot + new Vector3(0f, 0.015f, 0f), new Vector3(0.5f, 0.015f, 0.5f), new Color(0.3f, 0.3f, 0.32f), area, false, 0.7f);
            SchoolProps.Chair(area, foot + new Vector3(-0.75f, 0f, 0f), 90f, new Color(0.95f, 0.6f, 0.45f));
            SchoolProps.Chair(area, foot + new Vector3(0.75f, 0f, 0f), -90f, new Color(0.95f, 0.6f, 0.45f));
        }
    }

    // ================= Ancient Egypt =================

    // The Egypt corner (north-west): the gold mummy case standing against the west wall, a model pyramid and a black
    // cat statue on plinths, picture-writing (hieroglyphs) on the north wall, and a bench facing the mummy
    static void BuildEgypt()
    {
        Transform area = new GameObject("Egypt").transform;
        CarnivalProps.Sign(area, new Vector3(MinX + 0.02f, 3.5f, 6.0f), Vector3.right, new Vector2(2.6f, 0.4f), "ANCIENT EGYPT", new Color(0.85f, 0.7f, 0.35f), new Color(0.15f, 0.25f, 0.55f), 0.2f);

        BuildMummyCase(area);

        // The model pyramid and the cat statue, each on a plinth with a little label
        Shapes.Part(PrimitiveType.Cube, "Plinth", new Vector3(PyramidTop.x, PyramidTop.y / 2f, PyramidTop.z), new Vector3(0.9f, PyramidTop.y, 0.9f), Color.white * 0.95f, area, true, 0.3f);
        MuseumProps.Pyramid(area, PyramidTop, 1.4f);
        PlinthLabel(area, PyramidTop, 0.45f, "PYRAMID MODEL");

        Shapes.Part(PrimitiveType.Cube, "Plinth", new Vector3(CatStatueTop.x, CatStatueTop.y / 2f, CatStatueTop.z), new Vector3(0.6f, CatStatueTop.y, 0.6f), Color.white * 0.95f, area, true, 0.3f);
        CatStatue = MuseumProps.CatStatue(area, CatStatueTop, 90f, 1f);
        PlinthLabel(area, CatStatueTop, 0.3f, "CAT STATUE");

        CarnivalProps.Bench(area, EgyptBench, -90f);
        MuseumProps.PottedPlant(area, new Vector3(-13.3f, 0f, 9.3f), 1.3f, 3);

        // Picture-writing on a sandy panel on the north wall: eyes, birds, waves and suns
        Transform panel = CarnivalProps.Sign(area, new Vector3(-10.6f, 2.3f, MaxZ - 0.02f), Vector3.back, new Vector2(4.2f, 1.1f), "", new Color(0.9f, 0.78f, 0.5f), Black, 0.1f);
        Color ink = new Color(0.2f, 0.25f, 0.5f), red = new Color(0.7f, 0.2f, 0.15f);
        for (int row = 0; row < 2; row++)
            for (int i = 0; i < 7; i++)
            {
                Vector2 c = new Vector2(-1.75f + i * 0.58f, 0.25f - row * 0.5f);
                switch ((i + row * 2) % 4)
                {
                    case 0: // an eye
                        SchoolProps.Circle(panel, c, 0.1f, 0.025f, ink, 16, 0.05f);
                        MuseumProps.Spot(panel, "Glyph", c, 0.06f, 0.004f, ink);
                        break;
                    case 1: // a bird
                        MuseumProps.Spot(panel, "Glyph", c, 0.14f, 0.004f, red);
                        MuseumProps.Spot(panel, "Glyph", c + new Vector2(0.07f, 0.08f), 0.07f, 0.005f, red);
                        SchoolProps.Line(panel, c + new Vector2(-0.03f, -0.07f), c + new Vector2(-0.03f, -0.16f), 0.02f, red);
                        break;
                    case 2: // waves
                        for (int w = 0; w < 2; w++)
                            for (int s = 0; s < 4; s++)
                                SchoolProps.Line(panel, c + new Vector2(-0.16f + s * 0.08f, w * 0.08f), c + new Vector2(-0.12f + s * 0.08f, w * 0.08f + (s % 2 == 0 ? 0.04f : -0.04f)), 0.02f, ink);
                        break;
                    default: // a sun
                        MuseumProps.Spot(panel, "Glyph", c, 0.16f, 0.004f, red);
                        break;
                }
            }
    }

    // The mummy case: a tall gold case shaped like a person, with a blue and gold striped headdress, a gold face,
    // crossed arms and coloured bands, standing on a low step against the west wall and facing east
    static void BuildMummyCase(Transform area)
    {
        Transform mummy = new GameObject("Mummy Case").transform;
        mummy.SetParent(area, false);
        mummy.localPosition = MummySpot;
        mummy.localRotation = Quaternion.Euler(0f, 90f, 0f); // its front (local +Z) faces east
        Color gold = Gold, blue = new Color(0.15f, 0.3f, 0.7f), turquoise = new Color(0.2f, 0.65f, 0.65f);
        Shapes.Part(PrimitiveType.Cube, "Mummy Step", new Vector3(0f, 0.06f, 0f), new Vector3(0.95f, 0.12f, 0.6f), new Color(0.3f, 0.25f, 0.2f), mummy, true, 0.3f);
        Shapes.Part(PrimitiveType.Capsule, "Mummy Gold", new Vector3(0f, 1.05f, 0f), new Vector3(0.72f, 0.95f, 0.45f), gold, mummy, true, 0.75f);
        Shapes.Part(PrimitiveType.Sphere, "Mummy Headdress", new Vector3(0f, 1.62f, -0.02f), new Vector3(0.62f, 0.55f, 0.42f), blue, mummy, false, 0.5f);
        for (int s = 0; s < 6; s++) // gold stripes on the headdress
            Shapes.Part(PrimitiveType.Cube, "Mummy Stripe Gold", new Vector3(0f, 1.38f + s * 0.07f, 0.05f), new Vector3(0.64f - Mathf.Abs(s - 1.5f) * 0.03f, 0.022f, 0.34f), gold, mummy, false, 0.8f);
        Shapes.Part(PrimitiveType.Sphere, "Mummy Face Gold", new Vector3(0f, 1.6f, 0.17f), new Vector3(0.3f, 0.36f, 0.14f), gold, mummy, false, 0.85f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Mummy Eye", new Vector3(side * 0.06f, 1.65f, 0.235f), new Vector3(0.07f, 0.03f, 0.02f), Color.white, mummy, false, 0.5f);
            Shapes.Part(PrimitiveType.Sphere, "Mummy Eye", new Vector3(side * 0.06f, 1.65f, 0.243f), new Vector3(0.03f, 0.03f, 0.01f), Black, mummy, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Mummy Eye", new Vector3(side * 0.08f, 1.69f, 0.24f), new Vector3(0.1f, 0.012f, 0.01f), Black, new Vector3(0f, 0f, side * -8f), mummy, false, 0.5f);
            // the crossed arms, holding a crook and a flail
            Shapes.Part(PrimitiveType.Capsule, "Mummy Arm Gold", new Vector3(side * 0.06f, 1.12f, 0.21f), new Vector3(0.09f, 0.22f, 0.09f), gold * 0.95f, new Vector3(0f, 0f, side * 60f), mummy, false, 0.85f);
            Shapes.Part(PrimitiveType.Cube, "Mummy Rod", new Vector3(side * 0.12f, 1.2f, 0.27f), new Vector3(0.03f, 0.4f, 0.02f), blue, new Vector3(0f, 0f, side * -25f), mummy, false, 0.5f);
        }
        Shapes.Part(PrimitiveType.Cube, "Mummy Beard", new Vector3(0f, 1.4f, 0.2f), new Vector3(0.06f, 0.14f, 0.05f), blue, mummy, false, 0.5f);
        Color[] bands = { turquoise, MuseumRed, blue, gold, turquoise };
        for (int b = 0; b < bands.Length; b++) // the wide collar, and coloured bands down the legs
            Shapes.Part(PrimitiveType.Cube, "Mummy Band", new Vector3(0f, 1.3f - b * 0.04f, 0.2f), new Vector3(0.5f - b * 0.02f, 0.035f, 0.08f), bands[b], mummy, false, 0.5f);
        for (int b = 0; b < 4; b++)
            Shapes.Part(PrimitiveType.Cube, "Mummy Band", new Vector3(0f, 0.85f - b * 0.17f, 0.2f), new Vector3(0.5f - b * 0.04f, 0.05f, 0.1f), b % 2 == 0 ? blue : turquoise, mummy, false, 0.5f);
        Transform label = SchoolProps.OnSurface(mummy, "Mummy Label", new Vector3(0f, 0.06f, 0.301f), Vector3.forward);
        SchoolProps.Write(label, "THE MUMMY OF KING TUT-TUT", Vector2.zero, 0.04f, Gold);
    }

    // A little label on the front (south side) of a plinth
    static void PlinthLabel(Transform area, Vector3 top, float halfDepth, string text)
    {
        Transform label = SchoolProps.OnSurface(area, "Plinth Label", new Vector3(top.x, top.y - 0.2f, top.z - halfDepth - 0.003f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Label Plate", new Vector3(0f, 0f, 0.001f), new Vector3(text.Length * 0.032f + 0.08f, 0.09f, 0.004f), Gold, label, false, 0.6f);
        SchoolProps.Write(label, text, Vector2.zero, 0.045f, Black);
    }

    // ================= The north wall: the knight and the meteorite =================

    // A knight in shining armour on a low step, facing south, his sword point-down in his right hand and a shield on
    // his left arm, with five painted shields on the wall above him
    static void BuildKnight()
    {
        Transform area = new GameObject("Knights").transform;
        CarnivalProps.Sign(area, new Vector3(KnightSpot.x, 3.75f, MaxZ - 0.02f), Vector3.back, new Vector2(2.2f, 0.36f), "KNIGHTS", new Color(0.35f, 0.38f, 0.45f), Color.white, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Knight Plinth", KnightSpot + new Vector3(0f, 0.075f, 0f), new Vector3(0.9f, 0.15f, 0.7f), new Color(0.3f, 0.25f, 0.2f), area, true, 0.3f);

        Transform knight = new GameObject("Knight Armour").transform;
        knight.SetParent(area, false);
        knight.localPosition = KnightSpot + new Vector3(0f, 0.15f, 0f);
        knight.localRotation = Quaternion.Euler(0f, 180f, 0f); // his front (local +Z) faces south
        Color steel = new Color(0.78f, 0.8f, 0.84f), dark = new Color(0.4f, 0.42f, 0.46f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Armour Metal Boot", new Vector3(side * 0.11f, 0.05f, 0.04f), new Vector3(0.12f, 0.1f, 0.24f), dark, knight, false, 0.85f);
            Shapes.Part(PrimitiveType.Cylinder, "Armour Metal Leg", new Vector3(side * 0.11f, 0.45f, 0f), new Vector3(0.12f, 0.36f, 0.12f), steel, knight, false, 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Armour Metal Knee", new Vector3(side * 0.11f, 0.48f, 0.05f), Vector3.one * 0.11f, dark, knight, false, 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Armour Metal Shoulder", new Vector3(side * 0.24f, 1.42f, 0f), new Vector3(0.18f, 0.13f, 0.18f), steel, knight, false, 0.9f);
            Shapes.Part(PrimitiveType.Capsule, "Armour Metal Arm", new Vector3(side * 0.27f, 1.17f, 0.04f), new Vector3(0.1f, 0.2f, 0.1f), steel, new Vector3(-15f, 0f, 0f), knight, false, 0.9f);
        }
        Shapes.Part(PrimitiveType.Cube, "Armour Metal Body", new Vector3(0f, 1.2f, 0f), new Vector3(0.42f, 0.5f, 0.26f), steel, knight, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Armour Metal Body", new Vector3(0f, 1.25f, 0.06f), new Vector3(0.4f, 0.45f, 0.22f), steel, knight, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Armour Metal Skirt", new Vector3(0f, 0.88f, 0f), new Vector3(0.4f, 0.16f, 0.25f), dark, knight, false, 0.85f);
        Shapes.Part(PrimitiveType.Sphere, "Armour Metal Helmet", new Vector3(0f, 1.68f, 0f), new Vector3(0.27f, 0.32f, 0.29f), steel, knight, false, 0.92f);
        for (int slit = 0; slit < 2; slit++)
            Shapes.Part(PrimitiveType.Cube, "Visor Slit", new Vector3(0f, 1.7f - slit * 0.05f, 0.14f), new Vector3(0.18f, 0.014f, 0.01f), Black, knight, false, 0.3f);
        for (int f = 0; f < 4; f++) // a red feather plume on top
            Shapes.Part(PrimitiveType.Sphere, "Plume Feather", new Vector3(0f, 1.86f + f * 0.05f, -0.06f - f * 0.05f), new Vector3(0.06f, 0.08f, 0.12f), MuseumRed * 1.3f, new Vector3(-30f, 0f, 0f), knight, false, 0.2f);

        // His sword, point down, held in his right glove (on the west side, as seen from the front)
        Vector3 hand = new Vector3(-0.3f, 1.0f, 0.12f);
        Shapes.Part(PrimitiveType.Sphere, "Armour Metal Glove", hand, Vector3.one * 0.1f, dark, knight, false, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Sword Blade Steel", hand + new Vector3(0f, -0.45f, 0.06f), new Vector3(0.05f, 0.8f, 0.012f), steel * 1.1f, knight, false, 0.95f);
        Shapes.Part(PrimitiveType.Cube, "Sword Guard Gold", hand + new Vector3(0f, -0.06f, 0.06f), new Vector3(0.22f, 0.03f, 0.03f), Gold, knight, false, 0.9f);
        KnightHand = knight.TransformPoint(hand + new Vector3(0f, 0.04f, 0.04f));

        // His shield on his left arm: red, with a gold lion
        Transform shield = SchoolProps.OnSurface(knight, "Knight Shield", new Vector3(0.34f, 1.05f, 0.14f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Shield Board", new Vector3(0f, 0f, 0.015f), new Vector3(0.3f, 0.4f, 0.03f), MuseumRed, shield, false, 0.5f);
        MuseumProps.Spot(shield, "Shield Gold", new Vector2(0f, 0.02f), 0.14f, 0.002f, Gold);

        // Five painted shields on the wall above
        Color[] shieldColours = { new Color(0.2f, 0.35f, 0.75f), MuseumRed, new Color(0.25f, 0.55f, 0.3f), new Color(0.95f, 0.75f, 0.2f), new Color(0.5f, 0.3f, 0.65f) };
        for (int i = 0; i < 5; i++)
        {
            Transform s = SchoolProps.OnSurface(area, "Wall Shield", new Vector3(KnightSpot.x - 2.2f + i * 1.1f, 2.85f, MaxZ - 0.02f), Vector3.back);
            Shapes.Part(PrimitiveType.Cube, "Shield Board", new Vector3(0f, 0.04f, 0.02f), new Vector3(0.5f, 0.45f, 0.04f), shieldColours[i], s, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Shield Board", new Vector3(0f, -0.22f, 0.02f), new Vector3(0.33f, 0.33f, 0.04f), shieldColours[i], new Vector3(0f, 0f, 45f), s, false, 0.5f);
            MuseumProps.Patch(s, "Shield Cross Gold", new Vector2(0f, 0f), new Vector2(0.06f, 0.55f), 0.001f, Gold);
            MuseumProps.Patch(s, "Shield Cross Gold", new Vector2(0f, 0.05f), new Vector2(0.4f, 0.06f), 0.001f, Gold);
        }
    }

    // A meteorite (a lumpy dark rock from space) on a plinth, with a sign, and a flying reptile skeleton hanging above
    static void BuildMeteorite()
    {
        Transform area = new GameObject("Meteorite").transform;
        Shapes.Part(PrimitiveType.Cube, "Plinth", new Vector3(MeteoriteTop.x, MeteoriteTop.y / 2f, MeteoriteTop.z), new Vector3(0.8f, MeteoriteTop.y, 0.8f), Color.white * 0.95f, area, true, 0.3f);
        Blobs(area, MeteoriteTop + new Vector3(0f, 0.16f, 0f), new Vector3(0.2f, 0.12f, 0.18f), 14, 0.2f, new Color(0.28f, 0.26f, 0.25f), 0.6f, 77);
        Blobs(area, MeteoriteTop + new Vector3(0f, 0.18f, 0f), new Vector3(0.16f, 0.1f, 0.14f), 8, 0.12f, new Color(0.45f, 0.35f, 0.3f), 0.8f, 78);
        PlinthLabel(area, MeteoriteTop, 0.4f, "METEORITE");
        CarnivalProps.Sign(area, new Vector3(MeteoriteTop.x, 2.4f, MaxZ - 0.02f), Vector3.back, new Vector2(1.8f, 0.5f), "A ROCK FROM SPACE!\nIt fell in 1920.", new Color(0.12f, 0.15f, 0.35f), Color.white, 0.1f);

        // The flying reptile: a skeleton with long thin wings, hanging on wires
        Transform flyer = new GameObject("Flying Reptile").transform;
        flyer.SetParent(area, false);
        flyer.localPosition = new Vector3(-6.0f, 3.9f, 1.5f);
        flyer.localRotation = Quaternion.Euler(0f, 30f, 0f);
        Color bone = BoneColour;
        CarnivalProps.Piece(flyer, "Bone Spine", new Vector3(0f, 0f, -0.4f), new Vector3(0f, 0.05f, 0.35f), 0.07f, bone);
        Shapes.Part(PrimitiveType.Cube, "Bone Skull", new Vector3(0f, 0.1f, 0.55f), new Vector3(0.1f, 0.1f, 0.4f), bone, flyer, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Bone Crest", new Vector3(0f, 0.18f, 0.4f), new Vector3(0.03f, 0.08f, 0.3f), bone, new Vector3(-20f, 0f, 0f), flyer, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 shoulder = new Vector3(side * 0.05f, 0.03f, 0.2f), elbow = new Vector3(side * 0.7f, 0.15f, 0.1f), tip = new Vector3(side * 1.7f, 0.05f, -0.15f);
            CarnivalProps.Piece(flyer, "Bone Wing", shoulder, elbow, 0.05f, bone);
            CarnivalProps.Piece(flyer, "Bone Wing", elbow, tip, 0.035f, bone);
            CarnivalProps.Piece(flyer, "Bone Wing", tip, new Vector3(side * 0.1f, 0f, -0.3f), 0.02f, bone);
            CarnivalProps.Piece(area, "Hanging Wire", flyer.TransformPoint(elbow), flyer.TransformPoint(elbow) + Vector3.up * (CeilingY - 3.9f), 0.008f, new Color(0.3f, 0.3f, 0.3f));
        }
    }

    // ================= Crowns and jewels =================

    // The jewel room (north-east): three glass cases on plinths - the Queen's crown, three big gems and gold coins -
    // a sign, a bin, and the STAFF ONLY door in the east wall
    static void BuildJewels()
    {
        Transform area = new GameObject("Jewels").transform;
        CarnivalProps.Sign(area, new Vector3(10.5f, 3.3f, MaxZ - 0.02f), Vector3.back, new Vector2(3.4f, 0.45f), "CROWNS AND JEWELS", new Color(0.4f, 0.2f, 0.5f), Gold, 0.22f);

        Transform crownCase = GlassCase(area, CrownCase, "THE QUEEN'S CROWN");
        Shapes.Part(PrimitiveType.Cube, "Cushion", new Vector3(0f, 0.04f, 0f), new Vector3(0.36f, 0.08f, 0.36f), MuseumRed, crownCase, false, 0.2f);
        MuseumProps.Crown(crownCase, new Vector3(0f, 0.08f, 0f), 1.1f);

        Transform gemCase = GlassCase(area, GemCase, "BIG GEMS");
        Color[] gems = { new Color(0.9f, 0.1f, 0.2f), new Color(0.15f, 0.35f, 0.95f), new Color(0.15f, 0.8f, 0.35f) };
        for (int i = 0; i < 3; i++)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Gem Stand", new Vector3(-0.22f + i * 0.22f, 0.04f, 0f), new Vector3(0.12f, 0.04f, 0.12f), Black, gemCase, false, 0.6f);
            GameObject gem = Shapes.Part(PrimitiveType.Cube, "Gem", new Vector3(-0.22f + i * 0.22f, 0.15f, 0f), Vector3.one * 0.1f, gems[i], new Vector3(45f, 30f + i * 20f, 35f), gemCase, false, 0.95f);
            Shapes.Glow(gem, gems[i] * 0.35f);
            gem.AddComponent<Spinner>().degreesPerSecond = 20f + i * 6f;
        }

        Transform coinCase = GlassCase(area, CoinCase, "GOLD COINS");
        for (int stack = 0; stack < 3; stack++)
            for (int c = 0; c < 4 + stack * 2; c++)
                Shapes.Part(PrimitiveType.Cylinder, "Coin Gold", new Vector3(-0.2f + stack * 0.2f, 0.01f + c * 0.018f, (stack % 2) * 0.1f - 0.05f), new Vector3(0.1f, 0.008f, 0.1f), Gold, coinCase, false, 0.9f);

        CarnivalProps.Bin(area, JewelBin, new Color(0.25f, 0.35f, 0.3f));

        // The STAFF ONLY door
        Shapes.Part(PrimitiveType.Cube, "Door Leaf", new Vector3(MaxX - 0.03f, 1.1f, StaffDoor.z), new Vector3(0.06f, 2.2f, 1.1f), Wood, area, false, 0.35f);
        Shapes.Part(PrimitiveType.Cylinder, "Door Handle Gold", new Vector3(MaxX - 0.08f, 1.05f, StaffDoor.z - 0.4f), new Vector3(0.05f, 0.03f, 0.05f), Gold, new Vector3(0f, 0f, 90f), area, false, 0.9f);
        CarnivalProps.Sign(area, new Vector3(MaxX - 0.07f, 1.75f, StaffDoor.z), Vector3.left, new Vector2(0.7f, 0.22f), "STAFF ONLY", Color.white, MuseumRed, 0.09f);
    }

    // One glass case: a white plinth with a label, a glass box with gold edges on top. Returns a holder at the
    // middle of the plinth's top, for the treasure inside.
    static Transform GlassCase(Transform area, Vector3 foot, string label)
    {
        Shapes.Part(PrimitiveType.Cube, "Plinth", foot + new Vector3(0f, CaseTopY / 2f, 0f), new Vector3(0.9f, CaseTopY, 0.9f), Color.white * 0.95f, area, true, 0.3f);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Case Glass", foot + new Vector3(0f, CaseTopY + 0.3f, 0f), new Vector3(CaseHalf * 2f, 0.6f, CaseHalf * 2f), new Color(0.85f, 0.95f, 1f), area, false, 0.95f);
        Shapes.SeeThrough(glass, 0.14f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Case Frame Gold", foot + new Vector3(x * CaseHalf, CaseTopY + 0.3f, z * CaseHalf), new Vector3(0.025f, 0.6f, 0.025f), Gold, area, false, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Case Frame Gold", foot + new Vector3(0f, CaseTopY + 0.6f, 0f), new Vector3(CaseHalf * 2f + 0.03f, 0.025f, CaseHalf * 2f + 0.03f), Gold, area, false, 0.85f);
        PlinthLabel(area, foot + new Vector3(0f, CaseTopY, 0f), 0.45f, label);
        Transform inside = new GameObject("Case - " + label).transform;
        inside.SetParent(area, false);
        inside.localPosition = foot + new Vector3(0f, CaseTopY, 0f);
        return inside;
    }

    // ================= The art gallery =================

    // The gallery (south-east): four paintings in gold frames with their names, a white stone swan on a plinth, and
    // a bench facing the paintings
    static void BuildGallery()
    {
        Transform area = new GameObject("Gallery").transform;
        CarnivalProps.Sign(area, new Vector3(MaxX - 0.02f, 3.5f, -4.6f), Vector3.left, new Vector2(2.6f, 0.42f), "ART GALLERY", new Color(0.15f, 0.45f, 0.6f), Color.white, 0.22f);

        string[] names = { "THE SUNNY BOAT", "THE BIG MOUNTAIN", "FLOWERS", "NIGHT STARS" };
        Paintings = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            Vector3 outward = i < 3 ? Vector3.left : Vector3.forward;
            Vector3 spot = PaintingSpots[i] + outward * 0.01f;
            Transform holder = SchoolProps.OnSurface(area, "Painting", spot, outward);
            Shapes.Part(PrimitiveType.Cube, "Picture Frame Gold", new Vector3(0f, 0f, -0.025f), new Vector3(1.45f, 1.15f, 0.05f), Gold, holder, false, 0.8f);
            Transform picture = new GameObject("Picture").transform;
            picture.SetParent(holder, false);
            picture.localPosition = new Vector3(0f, 0f, -0.05f);
            MuseumProps.Patch(picture, "Picture Canvas", Vector2.zero, new Vector2(1.25f, 0.95f), 0.001f, Color.white);
            PaintPicture(picture, i);
            Paintings[i] = picture;

            Transform plate = SchoolProps.OnSurface(area, "Painting Name", spot + Vector3.down * 0.78f, outward);
            Shapes.Part(PrimitiveType.Cube, "Label Plate", new Vector3(0f, 0f, 0.001f), new Vector3(0.75f, 0.12f, 0.004f), Gold, plate, false, 0.6f);
            SchoolProps.Write(plate, names[i], Vector2.zero, 0.055f, Black);
        }

        // The stone swan on its plinth
        Shapes.Part(PrimitiveType.Cube, "Statue Plinth", new Vector3(SculptureTop.x, SculptureTop.y / 2f, SculptureTop.z), new Vector3(0.7f, SculptureTop.y, 0.7f), new Color(0.3f, 0.3f, 0.32f), area, true, 0.4f);
        Sculpture = new GameObject("Stone Swan").transform;
        Sculpture.SetParent(area, false);
        Sculpture.localPosition = SculptureTop;
        Sculpture.localRotation = Quaternion.Euler(0f, -60f, 0f);
        Color marble = new Color(0.96f, 0.95f, 0.93f);
        Shapes.Part(PrimitiveType.Sphere, "Stone Body", new Vector3(0f, 0.18f, 0f), new Vector3(0.32f, 0.26f, 0.5f), marble, Sculpture, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Stone Wing", new Vector3(0f, 0.27f, -0.05f), new Vector3(0.36f, 0.14f, 0.4f), marble, new Vector3(-10f, 0f, 0f), Sculpture, false, 0.6f);
        Vector3[] neck = { new Vector3(0f, 0.25f, 0.2f), new Vector3(0f, 0.45f, 0.24f), new Vector3(0f, 0.62f, 0.18f), new Vector3(0f, 0.68f, 0.24f) };
        for (int i = 0; i + 1 < neck.Length; i++)
            CarnivalProps.Piece(Sculpture, "Stone Neck", neck[i], neck[i + 1], 0.07f, marble, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Stone Head", new Vector3(0f, 0.68f, 0.26f), new Vector3(0.08f, 0.08f, 0.12f), marble, Sculpture, false, 0.6f);
        PlinthLabel(area, SculptureTop, 0.35f, "THE SWAN");

        CarnivalProps.Bench(area, GalleryBench, 90f);
        MuseumProps.PottedPlant(area, new Vector3(13.3f, 0f, -9.3f), 1.2f, 9);
    }

    // Paint one of the four gallery pictures (on the canvas, 1.25 m by 0.95 m)
    static void PaintPicture(Transform p, int which)
    {
        switch (which)
        {
            case 0: // THE SUNNY BOAT: a blue sky, an orange sun, the sea, and a little boat with a white sail
                MuseumProps.Patch(p, "Picture Sky", new Vector2(0f, 0.2f), new Vector2(1.25f, 0.55f), 0.002f, new Color(0.6f, 0.82f, 1f));
                MuseumProps.Patch(p, "Picture Sea", new Vector2(0f, -0.24f), new Vector2(1.25f, 0.47f), 0.002f, new Color(0.15f, 0.4f, 0.8f));
                MuseumProps.Spot(p, "Picture Sun", new Vector2(0.4f, 0.28f), 0.26f, 0.003f, new Color(1f, 0.6f, 0.15f));
                MuseumProps.Patch(p, "Picture Boat", new Vector2(-0.15f, -0.12f), new Vector2(0.42f, 0.1f), 0.003f, new Color(0.55f, 0.3f, 0.15f));
                MuseumProps.Patch(p, "Picture Boat", new Vector2(-0.15f, 0.08f), new Vector2(0.025f, 0.32f), 0.003f, new Color(0.4f, 0.25f, 0.12f));
                MuseumProps.Patch(p, "Picture Sail", new Vector2(-0.03f, 0.1f), new Vector2(0.17f, 0.17f), 0.004f, Color.white, 45f);
                break;
            case 1: // THE BIG MOUNTAIN: a grey mountain with a snowy top, green hills in front, and a little cloud
                MuseumProps.Patch(p, "Picture Sky", new Vector2(0f, 0.1f), new Vector2(1.25f, 0.75f), 0.002f, new Color(0.7f, 0.88f, 1f));
                MuseumProps.Patch(p, "Picture Mountain", new Vector2(0f, -0.08f), new Vector2(0.55f, 0.55f), 0.003f, new Color(0.5f, 0.5f, 0.55f), 45f);
                MuseumProps.Patch(p, "Picture Snow", new Vector2(0f, 0.18f), new Vector2(0.18f, 0.18f), 0.004f, Color.white, 45f);
                MuseumProps.Patch(p, "Picture Grass", new Vector2(0f, -0.33f), new Vector2(1.25f, 0.3f), 0.005f, new Color(0.35f, 0.7f, 0.3f));
                MuseumProps.Spot(p, "Picture Cloud", new Vector2(-0.38f, 0.3f), 0.14f, 0.004f, Color.white);
                MuseumProps.Spot(p, "Picture Cloud", new Vector2(-0.29f, 0.32f), 0.18f, 0.004f, Color.white);
                MuseumProps.Spot(p, "Picture Cloud", new Vector2(-0.2f, 0.3f), 0.13f, 0.004f, Color.white);
                MuseumProps.Patch(p, "Picture Tree", new Vector2(0.4f, -0.24f), new Vector2(0.04f, 0.14f), 0.006f, new Color(0.45f, 0.28f, 0.15f));
                MuseumProps.Spot(p, "Picture Tree", new Vector2(0.4f, -0.12f), 0.16f, 0.007f, new Color(0.15f, 0.5f, 0.2f));
                break;
            case 2: // FLOWERS: a blue vase with red, pink and yellow flowers on a yellow wall
                MuseumProps.Patch(p, "Picture Wall", Vector2.zero, new Vector2(1.25f, 0.95f), 0.002f, new Color(1f, 0.88f, 0.5f));
                MuseumProps.Patch(p, "Picture Vase", new Vector2(0f, -0.25f), new Vector2(0.24f, 0.32f), 0.004f, new Color(0.2f, 0.4f, 0.8f));
                Color[] petals = { new Color(0.9f, 0.15f, 0.2f), new Color(1f, 0.5f, 0.7f), new Color(1f, 0.6f, 0.1f), new Color(0.8f, 0.2f, 0.6f), new Color(0.95f, 0.25f, 0.25f) };
                for (int i = 0; i < 5; i++)
                {
                    Vector2 head = new Vector2(-0.24f + i * 0.12f, 0.16f + (i % 2) * 0.1f);
                    SchoolProps.Line(p, new Vector2(0f, -0.1f), head, 0.015f, new Color(0.2f, 0.55f, 0.2f), 0.0035f);
                    MuseumProps.Spot(p, "Picture Petal", head, 0.13f, 0.005f, petals[i]);
                    MuseumProps.Spot(p, "Picture Petal", head, 0.04f, 0.006f, new Color(1f, 0.9f, 0.2f));
                }
                break;
            default: // NIGHT STARS: a dark blue night with a yellow moon, stars and dark hills
                MuseumProps.Patch(p, "Picture Sky", Vector2.zero, new Vector2(1.25f, 0.95f), 0.002f, new Color(0.08f, 0.12f, 0.35f));
                MuseumProps.Spot(p, "Picture Moon", new Vector2(-0.35f, 0.22f), 0.22f, 0.003f, new Color(1f, 0.92f, 0.5f));
                MuseumProps.Spot(p, "Picture Moon", new Vector2(-0.3f, 0.25f), 0.2f, 0.004f, new Color(0.08f, 0.12f, 0.35f));
                for (int i = 0; i < 12; i++)
                    MuseumProps.Spot(p, "Picture Star", new Vector2(-0.1f + (i * 0.37f) % 0.7f, 0.05f + (i * 0.23f) % 0.36f), 0.035f, 0.003f, Color.white);
                MuseumProps.Patch(p, "Picture Hill", new Vector2(0f, -0.38f), new Vector2(1.25f, 0.19f), 0.005f, new Color(0.05f, 0.08f, 0.15f));
                MuseumProps.Spot(p, "Picture Hill", new Vector2(0.25f, -0.27f), 0.4f, 0.004f, new Color(0.05f, 0.08f, 0.15f));
                MuseumProps.Spot(p, "Picture Hill", new Vector2(-0.3f, -0.3f), 0.34f, 0.004f, new Color(0.08f, 0.1f, 0.2f));
                break;
        }
    }

    // ================= Plants and banners =================

    // Potted plants by the doors, and long coloured banners hanging from the ceiling
    static void BuildPlantsAndBanners()
    {
        Transform area = new GameObject("Plants and Banners").transform;
        MuseumProps.PottedPlant(area, new Vector3(-1.9f, 0f, MinZ + 0.5f), 1.1f, 1);
        MuseumProps.PottedPlant(area, new Vector3(1.9f, 0f, MinZ + 0.5f), 1.1f, 2);
        MuseumProps.PottedPlant(area, new Vector3(13.3f, 0f, 9.3f), 1.2f, 4);

        string[] words = { "DINO\nWORLD", "GOLD\nAND\nGEMS", "ART", "EGYPT" };
        Color[] colours = { new Color(0.2f, 0.55f, 0.3f), new Color(0.45f, 0.22f, 0.55f), new Color(0.15f, 0.45f, 0.6f), new Color(0.85f, 0.65f, 0.25f) };
        Vector3[] spots = { new Vector3(-6.5f, 3.9f, -1.5f), new Vector3(6.5f, 3.9f, 3.5f), new Vector3(6.5f, 3.9f, -3.5f), new Vector3(-6.5f, 3.9f, 4.5f) };
        for (int i = 0; i < 4; i++)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Banner Pole Gold", spots[i] + new Vector3(0f, 0.8f, 0f), new Vector3(0.04f, 0.5f, 0.04f), Gold, new Vector3(0f, 0f, 90f), area, false, 0.8f);
            Transform face = CarnivalProps.Sign(area, spots[i], Vector3.back, new Vector2(0.9f, 1.5f), words[i], colours[i], Color.white, 0.16f);
            Transform back = SchoolProps.OnSurface(area, "Banner Back", spots[i] + new Vector3(0f, 0f, 0.035f), Vector3.forward);
            SchoolProps.Write(back, words[i], Vector2.zero, 0.16f, Color.white);
            face.name = "Banner Cloth";
        }
    }
}
