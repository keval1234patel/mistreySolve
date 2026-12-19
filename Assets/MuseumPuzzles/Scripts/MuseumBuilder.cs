using UnityEngine;
using UnityEngine.Rendering;

// MuseumBuilder creates the Hilltop City Museum, one big, bright hall full of treasures. Every "Museum Mysteries"
// puzzle happens here. Positions are in metres; X = east, Z = north. The player starts just inside the big front
// doors (in the middle of the south wall), looking north along the red carpet at Rexy the dinosaur.
//   Middle: Rexy, a huge T. rex skeleton on a low platform, with his dinosaur egg in a nest and his tooth in a case;
//           two benches in front of him, and a DINOSAUR FACTS poster board
//   North-west: Ancient Egypt - the gold mummy case, a model pyramid and a black cat statue, with a bench
//   North wall: a knight in shining armour with five shields above him, and a meteorite (a rock from space)
//   North-east: Crowns and Jewels - three glass cases: a crown, big gems and gold coins
//   South-east: the art gallery - four paintings, a stone swan, and a bench
//   South-west: the cafe - a counter with cakes and juice, and two round tables
//   South wall: the front doors, the INFORMATION AND GIFTS desk (west) and the guard's desk with the clock (east)
// This file builds the hall and the light; MuseumPlaces.cs builds everything inside the hall.
public static partial class MuseumBuilder
{
    // ---------- Sizes ----------
    public const float MinX = -14f, MaxX = 14f, MinZ = -10f, MaxZ = 10f;
    public const float CeilingY = 5f;
    const float WallThickness = 0.3f;

    // ---------- Colours ----------
    static readonly Color MarbleCream = new Color(0.88f, 0.85f, 0.8f);
    static readonly Color MarbleDark = new Color(0.62f, 0.55f, 0.5f);
    public static readonly Color WallCream = new Color(0.95f, 0.9f, 0.8f);
    public static readonly Color MuseumRed = new Color(0.62f, 0.12f, 0.16f);
    public static readonly Color Gold = new Color(0.95f, 0.75f, 0.28f);
    public static readonly Color Wood = new Color(0.45f, 0.28f, 0.16f);
    public static readonly Color BoneColour = new Color(0.9f, 0.84f, 0.7f);
    public static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 PlayerStartSpot = new Vector3(0f, 0f, -6.2f);   // the default player start
    public static readonly Vector3 FrontDoor = new Vector3(0f, 0f, MinZ + 0.2f);    // on the floor, just inside the doors

    // Random numbers with a fixed start, so the museum looks the same every time
    static System.Random random;
    static float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Build the whole museum and the puzzle's four people, then let the puzzle add its clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        random = new System.Random(1888);
        MuseumPuzzle museumPuzzle = (MuseumPuzzle)puzzle;

        BuildLight();
        BuildHall();

        BuildDinosaur();
        BuildBenchesAndPoster();
        BuildInfoDesk();
        BuildGuardDesk();
        BuildCafe();
        BuildEgypt();
        BuildKnight();
        BuildMeteorite();
        BuildJewels();
        BuildGallery();
        BuildPlantsAndBanners();

        PuzzleScene scene = museumPuzzle.PlaceCastAndPlayer(game, MuseumPeople.Build);
        UseWallsOnCamera(game.Player);
        puzzle.Build(scene);
    }

    // ================= Light =================

    // ---------- How bright the museum is ----------
    const float AmbientBrightness = 0.66f;   // the soft, warm light everywhere inside
    const float SunBrightness = 0.55f;       // daylight coming down through the skylights
    const float CeilingLightRange = 10f, CeilingLightIntensity = 0.65f;

    // Bright, warm museum lighting: soft light everywhere, daylight from the skylights, and lamps on the ceiling
    static void BuildLight()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(1f, 0.96f, 0.88f) * AmbientBrightness;
        RenderSettings.fog = false;
        RenderSettings.skybox = null;

        Light sun = new GameObject("Skylight Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = SunBrightness;
        sun.color = new Color(1f, 0.97f, 0.9f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.5f;
        sun.transform.rotation = Quaternion.Euler(65f, 30f, 0f); // shining steeply down through the roof windows
        QualitySettings.shadowDistance = 40f;
        RenderSettings.sun = sun;

        Transform lamps = new GameObject("Ceiling Lights").transform;
        for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z += 2)
                CarnivalProps.Glow(lamps, new Vector3(x * 9f, CeilingY - 0.5f, z * 5f), new Color(1f, 0.95f, 0.85f), CeilingLightRange, CeilingLightIntensity);
    }

    // Indoors: the camera shows a soft cream colour wherever there is nothing (it is never seen, the walls are closed)
    static void UseWallsOnCamera(PlayerController player)
    {
        Camera cam = player.GetComponentInChildren<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = WallCream * 0.8f;
    }

    // ================= The hall =================

    // The big hall: a cream and brown marble floor with a red carpet from the doors to Rexy, cream walls with red
    // trim and white pillars, a ceiling with glowing skylights, the big wooden front doors, and the museum's name
    static void BuildHall()
    {
        Transform hall = new GameObject("Museum Hall").transform;
        float width = MaxX - MinX, depth = MaxZ - MinZ;

        // The marble floor: big cream squares with darker lines between them
        Shapes.Part(PrimitiveType.Cube, "Floor Marble", new Vector3(0f, -0.1f, 0f), new Vector3(width + 1f, 0.2f, depth + 1f), MarbleCream, hall, true, 0.75f);
        for (float x = MinX + 2f; x < MaxX; x += 2f)
            Shapes.Part(PrimitiveType.Cube, "Floor Line", new Vector3(x, 0.002f, 0f), new Vector3(0.04f, 0.002f, depth), MarbleDark, hall, false, 0.6f);
        for (float z = MinZ + 2f; z < MaxZ; z += 2f)
            Shapes.Part(PrimitiveType.Cube, "Floor Line", new Vector3(0f, 0.002f, z), new Vector3(width, 0.002f, 0.04f), MarbleDark, hall, false, 0.6f);

        // The red carpet from the front doors to Rexy, with gold edges
        Shapes.Part(PrimitiveType.Cube, "Carpet Runner", new Vector3(0f, 0.006f, (MinZ - 0.6f) / 2f), new Vector3(2.2f, 0.01f, -0.6f - MinZ), MuseumRed, hall, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Carpet Border", new Vector3(side * 1.12f, 0.007f, (MinZ - 0.6f) / 2f), new Vector3(0.07f, 0.01f, -0.6f - MinZ), Gold, hall, false, 0.4f);

        // The ceiling with glowing skylights
        Shapes.Part(PrimitiveType.Cube, "Ceiling", new Vector3(0f, CeilingY + 0.1f, 0f), new Vector3(width + 1f, 0.2f, depth + 1f), WallCream * 0.95f, hall, false, 0.2f);
        for (int x = -2; x <= 2; x++)
            for (int z = -1; z <= 1; z++)
            {
                GameObject sky = Shapes.Part(PrimitiveType.Cube, "Skylight Glass", new Vector3(x * 5.5f, CeilingY - 0.01f, z * 6f), new Vector3(3f, 0.02f, 2.2f), new Color(0.85f, 0.93f, 1f), hall, false, 0.3f);
                Shapes.Glow(sky, new Color(0.6f, 0.66f, 0.72f));
                Shapes.Part(PrimitiveType.Cube, "Skylight Frame", new Vector3(x * 5.5f, CeilingY - 0.02f, z * 6f), new Vector3(3.15f, 0.015f, 0.08f), WallCream * 0.8f, hall, false, 0.3f);
            }

        // The four walls (with colliders, so nobody walks through them)
        Wall(hall, new Vector3(MinX - WallThickness / 2f, CeilingY / 2f, 0f), new Vector3(WallThickness, CeilingY, depth));
        Wall(hall, new Vector3(MaxX + WallThickness / 2f, CeilingY / 2f, 0f), new Vector3(WallThickness, CeilingY, depth));
        Wall(hall, new Vector3(0f, CeilingY / 2f, MinZ - WallThickness / 2f), new Vector3(width, CeilingY, WallThickness));
        Wall(hall, new Vector3(0f, CeilingY / 2f, MaxZ + WallThickness / 2f), new Vector3(width, CeilingY, WallThickness));

        // Red trim along the bottom of every wall, and a gold line near the top
        Shapes.Part(PrimitiveType.Cube, "Wall Trim", new Vector3(MinX + 0.01f, 0.15f, 0f), new Vector3(0.02f, 0.3f, depth), MuseumRed, hall, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Wall Trim", new Vector3(MaxX - 0.01f, 0.15f, 0f), new Vector3(0.02f, 0.3f, depth), MuseumRed, hall, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Wall Trim", new Vector3(0f, 0.15f, MinZ + 0.01f), new Vector3(width, 0.3f, 0.02f), MuseumRed, hall, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Wall Trim", new Vector3(0f, 0.15f, MaxZ - 0.01f), new Vector3(width, 0.3f, 0.02f), MuseumRed, hall, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Wall Gold Line", new Vector3(MinX + 0.01f, 4.5f, 0f), new Vector3(0.02f, 0.06f, depth), Gold, hall, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Wall Gold Line", new Vector3(MaxX - 0.01f, 4.5f, 0f), new Vector3(0.02f, 0.06f, depth), Gold, hall, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Wall Gold Line", new Vector3(0f, 4.5f, MinZ + 0.01f), new Vector3(width, 0.06f, 0.02f), Gold, hall, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Wall Gold Line", new Vector3(0f, 4.5f, MaxZ - 0.01f), new Vector3(width, 0.06f, 0.02f), Gold, hall, false, 0.6f);

        // White half-pillars standing against the side walls
        for (float z = -7.5f; z <= 7.6f; z += 5f)
            for (int side = -1; side <= 1; side += 2)
                if (side < 0 || z > 0f) // (no pillars on the gallery wall: the paintings hang there)
                    Shapes.Part(PrimitiveType.Cylinder, "Pillar", new Vector3(side * (MaxX - 0.05f), CeilingY / 2f, z), new Vector3(0.4f, CeilingY / 2f, 0.4f), Color.white * 0.97f, hall, false, 0.4f);

        BuildFrontDoors(hall);

        // The museum's name, high on the north wall
        CarnivalProps.Sign(hall, new Vector3(0f, 4.05f, MaxZ - 0.02f), Vector3.back, new Vector2(5.2f, 0.55f), "HILLTOP CITY MUSEUM", MuseumRed, Gold, 0.3f);
    }

    // The big wooden front doors in the middle of the south wall (always shut: the visitors are already inside),
    // the opening times next to them, and a WELCOME sign above
    static void BuildFrontDoors(Transform hall)
    {
        float z = MinZ + 0.03f;
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Door Leaf", new Vector3(side * 0.65f, 1.45f, z), new Vector3(1.26f, 2.9f, 0.06f), Wood, hall, false, 0.35f);
            for (int panel = 0; panel < 2; panel++)
                Shapes.Part(PrimitiveType.Cube, "Door Panel", new Vector3(side * 0.65f, 0.85f + panel * 1.2f, z + 0.035f), new Vector3(0.9f, 0.95f, 0.02f), Wood * 0.85f, hall, false, 0.35f);
            Shapes.Part(PrimitiveType.Cylinder, "Door Handle Gold", new Vector3(side * 0.12f, 1.4f, z + 0.07f), new Vector3(0.04f, 0.18f, 0.04f), Gold, hall, false, 0.9f);
        }
        Shapes.Part(PrimitiveType.Cube, "Door Frame", new Vector3(0f, 2.98f, z), new Vector3(2.8f, 0.16f, 0.1f), Wood * 0.7f, hall, false, 0.35f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Door Frame", new Vector3(side * 1.36f, 1.45f, z), new Vector3(0.1f, 2.9f, 0.1f), Wood * 0.7f, hall, false, 0.35f);
        CarnivalProps.Sign(hall, new Vector3(0f, 3.4f, MinZ + 0.02f), Vector3.forward, new Vector2(2.2f, 0.4f), "WELCOME!", MuseumRed, Gold, 0.24f);
        CarnivalProps.Sign(hall, new Vector3(2.1f, 1.7f, MinZ + 0.02f), Vector3.forward, new Vector2(0.7f, 0.5f), "MUSEUM OPEN\n9:00 to 5:00", Color.white, Black, 0.07f);
        Shapes.Part(PrimitiveType.Cube, "Door Mat", new Vector3(0f, 0.008f, MinZ + 0.7f), new Vector3(2.4f, 0.012f, 1.0f), new Color(0.3f, 0.22f, 0.15f), hall, false, 0.1f);
    }

    // One wall block (with a collider, so nobody walks through it)
    static void Wall(Transform parent, Vector3 centre, Vector3 size)
    {
        Shapes.Part(PrimitiveType.Cube, "Wall", centre, size, WallCream, parent, true, 0.2f);
    }
}
