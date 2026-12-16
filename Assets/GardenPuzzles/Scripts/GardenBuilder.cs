using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// GardenBuilder creates the family's back garden that every "Garden Detectives" puzzle takes
// place in: lawn, patio, paths, fences, the back of the house, shed, pond, flower beds,
// vegetable beds, swing, bench, trees, sky and sunshine. Then it puts the four suspects
// (Rohan, Meera, Dad and Raju the gardener) in the garden and lets the puzzle add its clues.
// Positions are in metres. The player starts on the patio by the house, looking north.
//   South (-Z) = back wall of the house, with the patio in front of it
//   West  (-X) = big tree, pond, bench, compost bin, and the shed in the north-west corner
//   North (+Z) = vegetable bed with strawberries, pumpkin patch in the north-east corner
//   East  (+X) = tulip bed along the fence, swing, side path and gate to the car
public static class GardenBuilder
{
    // ---------- Garden size ----------
    const float MinX = -8f, MaxX = 8f;       // west and east fences
    const float HouseZ = -6.2f;              // the back wall of the house
    const float MaxZ = 10f;                  // north fence
    const float FenceHeight = 1.8f;
    const float FencePostGap = 2f;           // a post every 2 m

    // ---------- Colours ----------
    static readonly Color LawnLight = new Color(0.36f, 0.58f, 0.21f);
    static readonly Color LawnDark = new Color(0.31f, 0.52f, 0.18f);   // mowing stripes
    static readonly Color GrassBlade = new Color(0.3f, 0.5f, 0.17f);
    static readonly Color Soil = new Color(0.27f, 0.18f, 0.11f);
    public static readonly Color WetSoil = new Color(0.2f, 0.13f, 0.08f);
    static readonly Color PatioStone = new Color(0.78f, 0.72f, 0.62f);
    static readonly Color PathStone = new Color(0.7f, 0.68f, 0.64f);
    static readonly Color Gravel = new Color(0.66f, 0.63f, 0.58f);
    static readonly Color FenceWood = new Color(0.52f, 0.37f, 0.24f);
    static readonly Color ShedWood = new Color(0.55f, 0.4f, 0.27f);
    static readonly Color DarkWood = new Color(0.36f, 0.24f, 0.15f);
    static readonly Color Brick = new Color(0.62f, 0.33f, 0.25f);
    static readonly Color Mortar = new Color(0.78f, 0.74f, 0.68f);
    static readonly Color WhiteFrame = new Color(0.95f, 0.95f, 0.93f);
    static readonly Color RoofTiles = new Color(0.33f, 0.29f, 0.28f);
    static readonly Color RoofFelt = new Color(0.2f, 0.26f, 0.22f);
    static readonly Color Stone = new Color(0.6f, 0.59f, 0.56f);
    static readonly Color LeafGreen = new Color(0.2f, 0.45f, 0.18f);
    static readonly Color DeepLeaf = new Color(0.14f, 0.34f, 0.13f);
    static readonly Color Bark = new Color(0.36f, 0.26f, 0.18f);
    static readonly Color PondWaterColor = new Color(0.14f, 0.27f, 0.25f);
    static readonly Color PuddleColor = new Color(0.42f, 0.5f, 0.58f);
    static readonly Color Metal = new Color(0.5f, 0.52f, 0.55f);
    public static readonly Color PumpkinOrange = new Color(0.95f, 0.5f, 0.1f);

    // How shiny things are
    const float WaterShine = 0.95f;
    const float MatteShine = 0.05f;

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 PlayerStart = new Vector3(0f, 0.05f, -4.6f);

    // Suspects' spots (they all turn to face the player's start)
    static readonly Vector3 RohanSpot = new Vector3(-0.9f, 0f, 1.6f);
    static readonly Vector3 MeeraSpot = new Vector3(2.7f, 0f, 0.9f);   // by the swing; at 1.8,0.8 she stood right in front of Raju and hid his name label
    static readonly Vector3 DadSpot = new Vector3(-1.8f, 0f, -3.0f);
    static readonly Vector3 RajuSpot = new Vector3(3.4f, 0f, 5.4f);

    // Flower bed with tulips along the east fence
    public const float TulipBedMinX = 6.5f, TulipBedMaxX = 7.75f, TulipBedMinZ = -1f, TulipBedMaxZ = 5.2f;
    public const float BedSoilTop = 0.05f;                                   // top of the soil in ground-level beds
    public static readonly Vector3 GnomeSpot = new Vector3(6.85f, BedSoilTop, 4.5f);

    // Garden tap on the house wall, and the patio table
    public static readonly Vector3 TapPosition = new Vector3(-2.5f, 0.65f, HouseZ + 0.17f);
    public static readonly Vector3 PatioTableTop = new Vector3(2.3f, 0.75f, -5f);
    public static readonly Vector3 BackDoorStep = new Vector3(0f, 0f, HouseZ + 0.35f);

    // Pond (west), and the bench beside it (east of the pond, facing the lawn)
    public static readonly Vector3 PondCentre = new Vector3(-4.6f, 0f, 1.2f);
    public static readonly Vector3 BenchSeat = new Vector3(-2.55f, 0.46f, 1.2f);

    // Swing (east of the lawn)
    public static readonly Vector3 SwingCentre = new Vector3(4f, 0f, 3f);

    // Shed (north-west corner): its front wall with the door faces south
    public static readonly Vector3 ShedCentre = new Vector3(-5.6f, 0f, 7.6f);
    const float ShedWidth = 2.6f, ShedDepth = 2f, ShedWallHeight = 2.1f, ShedFloor = 0.12f;
    const float ShedDoorWidth = 0.9f, ShedDoorHeight = 1.85f;
    public static float ShedFrontZ => ShedCentre.z - ShedDepth / 2f;
    public static readonly Vector3 ShedHook = new Vector3(-4.6f, 1.55f, 6.56f);   // hook on the front wall, right of the door
    public static readonly Vector3 ShedLockLocal = new Vector3(-0.82f, 1.0f, -0.05f); // the lock, in the door's own space

    // Vegetable bed (strawberries and lettuces) and pumpkin patch along the north fence
    public static readonly Vector3 VegBedCentre = new Vector3(2.6f, 0f, 8.45f);
    public const float VegBedSoilTop = 0.28f;
    public static readonly Vector3 PumpkinPatchCentre = new Vector3(6.45f, 0f, 8f);
    public static readonly Vector3 PrizePumpkinSpot = new Vector3(6.35f, BedSoilTop, 7.9f);

    // Gravel side path from the patio to the gate in the east fence (the way to the car)
    public const float SidePathZ = -3.5f; // lines up with the gap in the east fence where the gate is
    public const float SidePathMinX = 3.5f;

    // Bush by the north fence (a kite gets stuck in it in one puzzle)
    public static readonly Vector3 KiteBush = new Vector3(-2.6f, 0f, 9.3f);

    // ---------- Things a puzzle can change (filled in every time the garden is built) ----------
    public static List<Transform> Tulips { get; private set; }   // every tulip (a puzzle can squash some)
    public static Transform StrawberryFruit { get; private set; } // all the red strawberries (a puzzle can remove them)
    public static Transform Gnome { get; private set; }           // Mom's garden gnome, Mr. Whiskers
    public static Transform HoseCoil { get; private set; }        // the hose rolled up on its reel
    public static Transform ShedDoor { get; private set; }        // the shed door's hinge (turn it to open the door)
    public static Transform PrizePumpkin { get; private set; }    // Dad's giant pumpkin in the patch
    public static List<Renderer> PondWater { get; private set; }  // the pond's water surfaces (a puzzle can make them cloudy)

    // Random numbers with a fixed start, so the garden looks the same every time
    static System.Random random;
    static float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Build the garden and suspects, then let the puzzle add its own props, dialogue and clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        const int GardenSeed = 2026;
        random = new System.Random(GardenSeed);
        Tulips = new List<Transform>();
        PondWater = new List<Renderer>();

        BuildSkyAndLight();
        BuildGround();
        BuildPatio();
        BuildPaths();
        BuildHouseWall();
        BuildFences();
        BuildTulipBed();
        BuildVegetableBed();
        BuildPumpkinPatch();
        BuildShed();
        BuildPond();
        BuildBench();
        BuildSwing();
        BuildPatioTable();
        BuildTapAndHose();
        BuildTreesAndBushes();
        BuildExtras();
        BuildLawnDetails();
        BuildBeyondTheFence();

        // The four suspects
        SuspectNPC rohan = PeopleBuilder.BuildRohan(RohanSpot, PlayerStart, out Vector3 rohanRightPalm);
        SuspectNPC meera = PeopleBuilder.BuildMeera(MeeraSpot, PlayerStart, out Vector3 meeraRightPalm);
        SuspectNPC dad = PeopleBuilder.BuildDad(DadSpot, PlayerStart, out Vector3 dadMug);
        SuspectNPC raju = PeopleBuilder.BuildRaju(RajuSpot, PlayerStart, out Vector3 rajuRightPalm, out Transform rajuHat);

        game.Suspects = new[] { rohan, meera, dad, raju };
        game.Player = PeopleBuilder.BuildPlayer(PlayerStart);
        UseSkyOnCamera(game.Player);

        // The puzzle adds everything that is different from one mystery to the next
        puzzle.Build(new PuzzleScene
        {
            game = game, rohan = rohan, meera = meera, dad = dad, raju = raju,
            meeraRightPalm = meeraRightPalm, rohanRightPalm = rohanRightPalm, dadMug = dadMug,
            rajuRightPalm = rajuRightPalm, rajuHat = rajuHat,
        });
    }

    // ================= Sky and light =================

    // A sunny afternoon: blue sky with a sun, warm sunlight with soft shadows, a light haze far away
    static void BuildSkyAndLight()
    {
        // Light coming from all around: blue from the sky, green-ish from the grass
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.56f, 0.66f, 0.8f);
        RenderSettings.ambientEquatorColor = new Color(0.5f, 0.55f, 0.47f);
        RenderSettings.ambientGroundColor = new Color(0.26f, 0.28f, 0.18f);

        // Soft haze in the distance makes the garden look deep and real
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.008f;
        RenderSettings.fogColor = new Color(0.72f, 0.8f, 0.9f);

        // The sun: warm, from behind the player's shoulder, with soft shadows
        Light sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.color = new Color(1f, 0.95f, 0.85f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.8f;
        sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        QualitySettings.shadowDistance = 35f; // shadows across the whole garden

        // A real sky with a sun disc (Unity's built-in procedural sky)
        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material sky = new Material(skyShader);
            sky.SetFloat("_SunSize", 0.04f);
            sky.SetFloat("_AtmosphereThickness", 0.9f);
            sky.SetColor("_SkyTint", new Color(0.45f, 0.6f, 0.8f));
            sky.SetColor("_GroundColor", new Color(0.4f, 0.42f, 0.38f));
            sky.SetFloat("_Exposure", 1.3f);
            RenderSettings.skybox = sky;
        }
        RenderSettings.sun = sun;

        BuildClouds();
    }

    // Use the sky on the player's camera (or a plain sky-blue colour if the sky could not be made)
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

    // Fluffy white clouds high up and far away (groups of soft white balls)
    static void BuildClouds()
    {
        Transform clouds = new GameObject("Clouds").transform;
        const int CloudCount = 8;
        for (int c = 0; c < CloudCount; c++)
        {
            float angle = c * (360f / CloudCount) + Rand(-15f, 15f);
            float distance = Rand(70f, 110f);
            Vector3 centre = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, distance) + Vector3.up * Rand(32f, 45f);
            int puffs = 4 + c % 3;
            for (int p = 0; p < puffs; p++)
            {
                Vector3 offset = new Vector3(Rand(-9f, 9f), Rand(-1.5f, 2f), Rand(-4f, 4f));
                float size = Rand(7f, 12f);
                GameObject puff = Shapes.Part(PrimitiveType.Sphere, "Cloud Puff", centre + offset, new Vector3(size * 1.4f, size * 0.6f, size), Color.white, clouds, false, 0f);
                Shapes.Glow(puff, new Color(0.55f, 0.57f, 0.6f)); // glows a little so it stays bright white
                puff.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }

    // ================= Ground =================

    // The lawn: a big ground block to walk on, with light and dark mowing stripes on top
    static void BuildGround()
    {
        float lengthZ = MaxZ - HouseZ;
        float centreZ = (MaxZ + HouseZ) / 2f;

        // The block the player walks on (its collider). Soil-coloured, only seen at the very edges.
        Shapes.Part(PrimitiveType.Cube, "Ground", new Vector3(0f, -0.06f, centreZ), new Vector3(MaxX - MinX + 0.4f, 0.1f, lengthZ + 0.4f), Soil);

        // Mowing stripes running north-south, 2 m wide
        Transform lawn = new GameObject("Lawn").transform;
        const float StripeWidth = 2f;
        int stripes = Mathf.RoundToInt((MaxX - MinX) / StripeWidth);
        for (int i = 0; i < stripes; i++)
        {
            float x = MinX + StripeWidth / 2f + i * StripeWidth;
            Color c = i % 2 == 0 ? LawnLight : LawnDark;
            Shapes.Part(PrimitiveType.Cube, "Lawn Stripe", new Vector3(x, -0.005f, centreZ), new Vector3(StripeWidth, 0.02f, lengthZ), c, lawn, false, MatteShine);
        }
    }

    // True if a spot is on the open lawn (not on the patio, a path, a bed, the pond or the shed).
    // Used to decide where little grass tufts and daisies may grow.
    static bool IsOpenLawn(float x, float z)
    {
        if (z < -3.6f && x > -3.7f && x < 3.7f) return false;                          // patio
        if (Mathf.Abs(x) < 0.75f && z < 6.2f) return false;                            // main path
        if (z > 5.6f && z < 6.8f && x < 0.7f && x > -6f) return false;                 // path to the shed
        if (Mathf.Abs(z - SidePathZ) < 0.75f && x > SidePathMinX - 0.2f) return false;  // gravel side path
        if (x > TulipBedMinX - 0.2f && z > TulipBedMinZ - 0.2f && z < TulipBedMaxZ + 0.2f) return false; // tulip bed
        if (x > 5f && z > 6.2f) return false;                                          // pumpkin patch
        if (x > 0.6f && x < 4.6f && z > 7.4f) return false;                            // vegetable bed
        if (x < -4.1f && z > 6.4f) return false;                                       // shed
        if (new Vector2(x - PondCentre.x, z - PondCentre.z).magnitude < 1.9f) return false; // pond
        if (x < -6.6f && z > 4.6f && z < 6.2f) return false;                           // compost bin
        return true;
    }

    // ================= Patio and paths =================

    // Sandstone patio slabs in front of the house, each a slightly different shade
    static void BuildPatio()
    {
        Transform patio = new GameObject("Patio").transform;
        const float SlabX = 0.7f, SlabZ = 0.6f, Gap = 0.02f;
        for (float x = -3.5f + SlabX / 2f; x < 3.5f; x += SlabX)
            for (float z = HouseZ + SlabZ / 2f; z < -3.7f; z += SlabZ)
            {
                Color shade = PatioStone * Rand(0.9f, 1.05f);
                shade.a = 1f;
                Shapes.Part(PrimitiveType.Cube, "Patio Slab", new Vector3(x, 0.015f, z), new Vector3(SlabX - Gap, 0.03f, SlabZ - Gap), shade, patio, false, 0.2f);
            }
    }

    // The paved path from the patio up the lawn and round to the shed, and the gravel side path to the gate
    static void BuildPaths()
    {
        Transform paths = new GameObject("Paths").transform;

        // Main path going north: rectangular paving slabs
        for (float z = -3.45f; z < 6.0f; z += 0.52f)
            PathSlab(paths, new Vector3(0f, 0.012f, z), new Vector3(0.98f, 0.025f, 0.5f));

        // Path turning west to the shed door
        for (float x = -0.75f; x > -6f; x -= 0.52f)
            PathSlab(paths, new Vector3(x, 0.012f, 6.15f), new Vector3(0.5f, 0.025f, 0.9f));

        // Gravel side path to the gate (the way out to the car), with little pebbles on top
        float length = MaxX - SidePathMinX;
        Shapes.Part(PrimitiveType.Cube, "Gravel Path", new Vector3(SidePathMinX + length / 2f, 0.008f, SidePathZ), new Vector3(length, 0.02f, 1f), Gravel, paths, false, 0.1f);
        for (int i = 0; i < 70; i++)
        {
            Vector3 spot = new Vector3(Rand(SidePathMinX + 0.05f, MaxX - 0.1f), 0.02f, SidePathZ + Rand(-0.45f, 0.45f));
            Color pebble = Gravel * Rand(0.75f, 1.15f);
            pebble.a = 1f;
            Shapes.Part(PrimitiveType.Sphere, "Pebble", spot, new Vector3(Rand(0.03f, 0.06f), 0.02f, Rand(0.03f, 0.06f)), pebble, paths, false, 0.2f);
        }
    }

    // One paving slab, a slightly different grey each time
    static void PathSlab(Transform parent, Vector3 position, Vector3 size)
    {
        Color shade = PathStone * Rand(0.9f, 1.06f);
        shade.a = 1f;
        Shapes.Part(PrimitiveType.Cube, "Path Slab", position, size, shade, parent, false, 0.2f);
    }

    // ================= The back of the house =================

    // Brick wall with mortar lines, a back door, two windows, a gutter, a roof and an outdoor light
    static void BuildHouseWall()
    {
        Transform house = new GameObject("House").transform;
        const float WallHeight = 3.2f;
        float width = MaxX - MinX + 0.4f;
        float faceZ = HouseZ;

        // The wall itself (solid, so the player cannot walk into the house)
        Shapes.Part(PrimitiveType.Cube, "Brick Wall", new Vector3(0f, WallHeight / 2f, faceZ - 0.15f), new Vector3(width, WallHeight, 0.3f), Brick, house, true, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Plinth", new Vector3(0f, 0.15f, faceZ + 0.005f), new Vector3(width, 0.3f, 0.02f), Brick * 0.75f, house, false);

        // Mortar lines between the rows of bricks
        for (float y = 0.3f; y < WallHeight; y += 0.075f * 3f)
            Shapes.Part(PrimitiveType.Cube, "Mortar Line", new Vector3(0f, y, faceZ + 0.003f), new Vector3(width, 0.012f, 0.004f), Mortar, house, false);

        // Back door: white frame, white door with a glass top, a handle and a stone step
        Shapes.Part(PrimitiveType.Cube, "Door Frame", new Vector3(0f, 1.08f, faceZ + 0.02f), new Vector3(1.05f, 2.16f, 0.04f), WhiteFrame, house, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Back Door", new Vector3(0f, 1.05f, faceZ + 0.04f), new Vector3(0.9f, 2.05f, 0.04f), new Color(0.92f, 0.92f, 0.9f), house, false, 0.4f);
        GameObject doorGlass = Shapes.Part(PrimitiveType.Cube, "Door Glass", new Vector3(0f, 1.55f, faceZ + 0.065f), new Vector3(0.6f, 0.75f, 0.01f), new Color(0.45f, 0.6f, 0.7f), house, false, 0.95f);
        Shapes.Glow(doorGlass, new Color(0.08f, 0.1f, 0.12f));
        Shapes.Part(PrimitiveType.Cube, "Door Handle", new Vector3(0.33f, 1f, faceZ + 0.08f), new Vector3(0.12f, 0.025f, 0.03f), Metal, house, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Door Step", new Vector3(0f, 0.06f, faceZ + 0.2f), new Vector3(1.3f, 0.12f, 0.4f), Stone, house, false, 0.15f);

        // Two windows, one on each side of the door
        for (int side = -1; side <= 1; side += 2)
            BuildHouseWindow(house, new Vector3(side * 4.5f, 1.6f, faceZ));

        // Gutter along the top and a drainpipe down the west end
        Shapes.Part(PrimitiveType.Cube, "Gutter", new Vector3(0f, WallHeight + 0.05f, faceZ + 0.08f), new Vector3(width, 0.1f, 0.12f), new Color(0.3f, 0.3f, 0.32f), house, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Drainpipe", new Vector3(-7.6f, WallHeight / 2f, faceZ + 0.07f), new Vector3(0.08f, WallHeight / 2f, 0.08f), new Color(0.3f, 0.3f, 0.32f), house, false, 0.5f);

        // Tiled roof sloping up and away from the garden
        // (tilting +32 degrees around X lifts the far, house-side end of the slab)
        Shapes.Part(PrimitiveType.Cube, "Roof", new Vector3(0f, WallHeight + 0.95f, faceZ - 1.45f), new Vector3(width + 0.2f, 0.12f, 3.6f), RoofTiles, new Vector3(32f, 0f, 0f), house, false, 0.2f);

        // Outdoor lantern next to the back door
        Shapes.Part(PrimitiveType.Cube, "Lantern", new Vector3(0.8f, 2.05f, faceZ + 0.08f), new Vector3(0.12f, 0.2f, 0.12f), new Color(0.12f, 0.12f, 0.12f), house, false, 0.6f);
        GameObject lanternGlass = Shapes.Part(PrimitiveType.Cube, "Lantern Glass", new Vector3(0.8f, 2.05f, faceZ + 0.145f), new Vector3(0.08f, 0.14f, 0.01f), new Color(1f, 0.92f, 0.7f), house, false);
        Shapes.Glow(lanternGlass, new Color(0.4f, 0.35f, 0.2f));

        // A climbing plant growing up the wall between the door and the east window
        for (int i = 0; i < 9; i++)
        {
            Vector3 spot = new Vector3(2.1f + Rand(-0.35f, 0.35f), 0.3f + i * 0.28f, faceZ + 0.08f);
            Color leaf = LeafGreen * Rand(0.8f, 1.15f);
            leaf.a = 1f;
            Shapes.Part(PrimitiveType.Sphere, "Climbing Leaves", spot, new Vector3(Rand(0.35f, 0.5f), Rand(0.3f, 0.4f), 0.15f), leaf, house, false, 0.1f);
        }
    }

    // One house window: white frame, a dark glass that reflects the sky, a cross bar and a sill
    static void BuildHouseWindow(Transform parent, Vector3 centre)
    {
        Shapes.Part(PrimitiveType.Cube, "Window Frame", centre + new Vector3(0f, 0f, 0.02f), new Vector3(1.4f, 1.15f, 0.04f), WhiteFrame, parent, false, 0.4f);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Window Glass", centre + new Vector3(0f, 0f, 0.045f), new Vector3(1.25f, 1f, 0.01f), new Color(0.4f, 0.52f, 0.62f), parent, false, 0.97f);
        Shapes.Glow(glass, new Color(0.06f, 0.08f, 0.1f));
        Shapes.Part(PrimitiveType.Cube, "Window Bar", centre + new Vector3(0f, 0f, 0.055f), new Vector3(0.05f, 1f, 0.02f), WhiteFrame, parent, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Window Bar", centre + new Vector3(0f, 0.1f, 0.055f), new Vector3(1.25f, 0.05f, 0.02f), WhiteFrame, parent, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Window Sill", centre + new Vector3(0f, -0.62f, 0.08f), new Vector3(1.55f, 0.06f, 0.16f), Stone, parent, false, 0.2f);

        // A window box of red flowers under the sill
        Shapes.Part(PrimitiveType.Cube, "Window Box", centre + new Vector3(0f, -0.75f, 0.15f), new Vector3(1.2f, 0.18f, 0.2f), DarkWood, parent, false);
        for (int i = 0; i < 7; i++)
        {
            Vector3 spot = centre + new Vector3(-0.5f + i * 0.17f, -0.6f, 0.15f);
            Shapes.Part(PrimitiveType.Sphere, "Window Box Leaves", spot, new Vector3(0.16f, 0.1f, 0.14f), LeafGreen, parent, false);
            Shapes.Part(PrimitiveType.Sphere, "Window Box Flower", spot + new Vector3(0.02f, 0.05f, 0.03f), Vector3.one * 0.06f, new Color(0.9f, 0.15f, 0.2f), parent, false, 0.3f);
        }
    }

    // ================= Fences =================

    // Wooden panel fences on the west, north and east sides, with a gate on the east side
    static void BuildFences()
    {
        Transform fences = new GameObject("Fences").transform;

        // West fence (runs south-north), north fence (runs west-east), east fence (runs south-north)
        BuildFenceLine(fences, new Vector3(MinX, 0f, HouseZ), new Vector3(MinX, 0f, MaxZ), -1f, 0f);
        BuildFenceLine(fences, new Vector3(MinX, 0f, MaxZ), new Vector3(MaxX, 0f, MaxZ), 0f, 1f);
        BuildFenceLine(fences, new Vector3(MaxX, 0f, HouseZ), new Vector3(MaxX, 0f, MaxZ), 1f, 0f);

        // Invisible walls along each fence so the player stays in the garden
        Shapes.Part(PrimitiveType.Cube, "Fence Blocker West", new Vector3(MinX - 0.05f, 1f, (HouseZ + MaxZ) / 2f), new Vector3(0.1f, 2f, MaxZ - HouseZ), Color.clear, fences).GetComponent<Renderer>().enabled = false;
        Shapes.Part(PrimitiveType.Cube, "Fence Blocker North", new Vector3(0f, 1f, MaxZ + 0.05f), new Vector3(MaxX - MinX, 2f, 0.1f), Color.clear, fences).GetComponent<Renderer>().enabled = false;
        Shapes.Part(PrimitiveType.Cube, "Fence Blocker East", new Vector3(MaxX + 0.05f, 1f, (HouseZ + MaxZ) / 2f), new Vector3(0.1f, 2f, MaxZ - HouseZ), Color.clear, fences).GetComponent<Renderer>().enabled = false;

        BuildGate(fences, new Vector3(MaxX - 0.04f, 0f, SidePathZ));
    }

    // One straight fence from "from" to "to": posts every 2 m with board panels between them.
    // (outX, outZ) points out of the garden, so the boards' lines are drawn on the inside face.
    static void BuildFenceLine(Transform parent, Vector3 from, Vector3 to, float outX, float outZ)
    {
        Vector3 along = (to - from).normalized;
        Vector3 inward = new Vector3(-outX, 0f, -outZ);
        float length = Vector3.Distance(from, to);
        bool runsAlongX = Mathf.Abs(along.x) > 0.5f;
        int panels = Mathf.CeilToInt(length / FencePostGap);
        float panelLength = length / panels;

        for (int p = 0; p < panels; p++)
        {
            Vector3 start = from + along * (p * panelLength);
            Vector3 middle = start + along * (panelLength / 2f);

            // Skip the panel where the gate is
            if (!runsAlongX && outX > 0f && Mathf.Abs(middle.z - SidePathZ) < panelLength / 2f) continue;

            // The panel: one board wall in a slightly different brown each time
            Color wood = FenceWood * Rand(0.88f, 1.08f);
            wood.a = 1f;
            Vector3 panelSize = runsAlongX ? new Vector3(panelLength, FenceHeight - 0.1f, 0.03f) : new Vector3(0.03f, FenceHeight - 0.1f, panelLength);
            Shapes.Part(PrimitiveType.Cube, "Fence Panel", middle + Vector3.up * (FenceHeight / 2f + 0.05f), panelSize, wood, parent, false, 0.05f);

            // Darker gaps between the vertical boards, on the inside face
            const float BoardWidth = 0.2f;
            for (float d = BoardWidth; d < panelLength - 0.05f; d += BoardWidth)
            {
                Vector3 line = start + along * d + inward * 0.017f + Vector3.up * (FenceHeight / 2f + 0.05f);
                Vector3 lineSize = runsAlongX ? new Vector3(0.012f, FenceHeight - 0.12f, 0.004f) : new Vector3(0.004f, FenceHeight - 0.12f, 0.012f);
                Shapes.Part(PrimitiveType.Cube, "Board Gap", line, lineSize, wood * 0.65f, parent, false);
            }

            // Two horizontal rails on the inside
            for (int r = 0; r < 2; r++)
            {
                Vector3 rail = middle + inward * 0.035f + Vector3.up * (0.35f + r * 1.05f);
                Vector3 railSize = runsAlongX ? new Vector3(panelLength, 0.08f, 0.04f) : new Vector3(0.04f, 0.08f, panelLength);
                Shapes.Part(PrimitiveType.Cube, "Fence Rail", rail, railSize, wood * 0.85f, parent, false);
            }
        }

        // Posts with little caps, at both ends of every panel
        for (int p = 0; p <= panels; p++)
        {
            Vector3 post = from + along * (p * panelLength);
            Shapes.Part(PrimitiveType.Cube, "Fence Post", post + Vector3.up * (FenceHeight / 2f + 0.05f), new Vector3(0.1f, FenceHeight + 0.1f, 0.1f), DarkWood, parent, false);
            Shapes.Part(PrimitiveType.Cube, "Post Cap", post + Vector3.up * (FenceHeight + 0.12f), new Vector3(0.14f, 0.04f, 0.14f), DarkWood * 0.9f, parent, false);
        }
    }

    // The wooden side gate in the east fence, with a Z-shaped brace and a black latch
    static void BuildGate(Transform parent, Vector3 centre)
    {
        Color gateWood = FenceWood * 1.12f;
        gateWood.a = 1f;
        const float GateWidth = 1.72f; // fills the 1.8 m gap between two fence posts
        Shapes.Part(PrimitiveType.Cube, "Gate", centre + Vector3.up * 0.9f, new Vector3(0.04f, 1.6f, GateWidth), gateWood, parent, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Gate Rail", centre + new Vector3(-0.03f, 0.35f, 0f), new Vector3(0.03f, 0.1f, GateWidth - 0.05f), gateWood * 0.85f, parent, false);
        Shapes.Part(PrimitiveType.Cube, "Gate Rail", centre + new Vector3(-0.03f, 1.45f, 0f), new Vector3(0.03f, 0.1f, GateWidth - 0.05f), gateWood * 0.85f, parent, false);
        Shapes.Part(PrimitiveType.Cube, "Gate Brace", centre + new Vector3(-0.03f, 0.9f, 0f), new Vector3(0.03f, 0.1f, 1.9f), gateWood * 0.85f, new Vector3(-33f, 0f, 0f), parent, false);
        Shapes.Part(PrimitiveType.Cube, "Gate Latch", centre + new Vector3(-0.05f, 1.05f, GateWidth / 2f - 0.15f), new Vector3(0.03f, 0.04f, 0.2f), new Color(0.08f, 0.08f, 0.08f), parent, false, 0.6f);
    }

    // ================= Flower bed with tulips =================

    // The tulip bed along the east fence: dark soil, a wooden edge, three rows of colourful tulips,
    // and Mom's garden gnome
    static void BuildTulipBed()
    {
        Transform bed = new GameObject("Tulip Bed").transform;
        float sizeX = TulipBedMaxX - TulipBedMinX, sizeZ = TulipBedMaxZ - TulipBedMinZ;
        Vector3 centre = new Vector3((TulipBedMinX + TulipBedMaxX) / 2f, 0f, (TulipBedMinZ + TulipBedMaxZ) / 2f);

        Shapes.Part(PrimitiveType.Cube, "Bed Soil", centre + Vector3.up * (BedSoilTop / 2f), new Vector3(sizeX, BedSoilTop, sizeZ), Soil, bed, false, MatteShine);
        Shapes.Part(PrimitiveType.Cube, "Bed Edge", new Vector3(TulipBedMinX, 0.05f, centre.z), new Vector3(0.05f, 0.1f, sizeZ), DarkWood, bed, false);
        Shapes.Part(PrimitiveType.Cube, "Bed Edge", new Vector3(centre.x, 0.05f, TulipBedMinZ), new Vector3(sizeX, 0.1f, 0.05f), DarkWood, bed, false);
        Shapes.Part(PrimitiveType.Cube, "Bed Edge", new Vector3(centre.x, 0.05f, TulipBedMaxZ), new Vector3(sizeX, 0.1f, 0.05f), DarkWood, bed, false);

        Color[] tulipColors =
        {
            new Color(0.9f, 0.1f, 0.15f), new Color(1f, 0.85f, 0.15f), new Color(0.95f, 0.45f, 0.65f),
            new Color(0.55f, 0.25f, 0.65f), new Color(1f, 0.5f, 0.1f), new Color(0.98f, 0.96f, 0.92f),
        };

        // Three rows; skip the spot where the gnome stands
        float[] rowsX = { 6.8f, 7.15f, 7.5f };
        int colourIndex = 0;
        for (int row = 0; row < rowsX.Length; row++)
            for (float z = TulipBedMinZ + 0.3f + row * 0.12f; z < TulipBedMaxZ - 0.2f; z += 0.36f)
            {
                Vector3 spot = new Vector3(rowsX[row] + Rand(-0.05f, 0.05f), BedSoilTop, z);
                if (Vector3.Distance(new Vector3(spot.x, 0f, spot.z), new Vector3(GnomeSpot.x, 0f, GnomeSpot.z)) < 0.3f) continue;
                Tulips.Add(BuildTulip(bed, spot, tulipColors[colourIndex++ % tulipColors.Length]));
            }

        Gnome = BuildGnome(null, GnomeSpot, -90f); // faces west, towards the lawn
    }

    // One tulip: a stem, two long leaves and a cup-shaped flower made of three petals
    static Transform BuildTulip(Transform parent, Vector3 position, Color flowerColor)
    {
        Transform tulip = new GameObject("Tulip").transform;
        tulip.SetParent(parent, false);
        tulip.localPosition = position;
        tulip.localRotation = Quaternion.Euler(Rand(-6f, 6f), Rand(0f, 360f), Rand(-6f, 6f));
        float height = Rand(0.9f, 1.1f);
        tulip.localScale = Vector3.one * height;

        Shapes.Part(PrimitiveType.Cylinder, "Stem", new Vector3(0f, 0.17f, 0f), new Vector3(0.012f, 0.17f, 0.012f), LeafGreen, tulip, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Tulip Leaf", new Vector3(side * 0.025f, 0.1f, 0f), new Vector3(0.045f, 0.2f, 0.012f), LeafGreen * 1.1f, new Vector3(0f, 0f, side * -18f), tulip, false, 0.3f);

        // The flower: a cup with three petal tips around it
        Shapes.Part(PrimitiveType.Sphere, "Flower Cup", new Vector3(0f, 0.37f, 0f), new Vector3(0.055f, 0.075f, 0.055f), flowerColor, tulip, false, 0.35f);
        for (int p = 0; p < 3; p++)
        {
            Vector3 dir = Quaternion.Euler(0f, p * 120f, 0f) * Vector3.forward;
            Shapes.Part(PrimitiveType.Sphere, "Petal", new Vector3(0f, 0.385f, 0f) + dir * 0.02f, new Vector3(0.035f, 0.07f, 0.02f), flowerColor * 0.95f, Quaternion.LookRotation(dir).eulerAngles, tulip, false, 0.35f);
        }
        return tulip;
    }

    // How much bigger than the squashed patch the ring of bent-over tulips is
    const float BentRingScale = 1.5f;

    // Squash every tulip near a spot flat onto the soil (used when someone has trampled them).
    // Tulips inside "radius" lie completely flat; the ones just outside it are bent over halfway,
    // so the damaged patch clearly stands out from the straight tulips around it.
    public static void FlattenTulipsNear(Vector3 centre, float radius)
    {
        foreach (Transform tulip in Tulips)
        {
            Vector3 flat = tulip.position - centre;
            flat.y = 0f;
            float distance = flat.magnitude;
            if (distance > radius * BentRingScale) continue;

            // Every squashed tulip falls away from the middle of the patch (where the foot landed)
            Vector3 away = flat.sqrMagnitude > 0.0001f ? flat.normalized : Vector3.forward;
            if (distance <= radius)
            {
                // Completely flat on the soil, squashed thin
                tulip.rotation = Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(away, Vector3.down, 0.05f).normalized);
                tulip.position = new Vector3(tulip.position.x, BedSoilTop + 0.012f, tulip.position.z);
                tulip.localScale = new Vector3(tulip.localScale.x * 1.2f, tulip.localScale.y * 0.95f, tulip.localScale.z * 0.35f);
            }
            else
            {
                // Bent over halfway, as if knocked sideways
                tulip.rotation = Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(away, Vector3.up, 0.45f).normalized);
            }
        }
    }

    // Mom's garden gnome "Mr. Whiskers": boots, blue trousers, red coat, belt, white beard and a pointy red hat.
    // yaw = which way he faces (degrees). Returns the gnome so a puzzle can move him.
    public static Transform BuildGnome(Transform parent, Vector3 position, float yaw)
    {
        Color coat = new Color(0.8f, 0.12f, 0.1f);
        Color trousers = new Color(0.2f, 0.3f, 0.65f);
        Color face = new Color(0.95f, 0.75f, 0.62f);

        Transform gnome = new GameObject("Garden Gnome").transform;
        gnome.SetParent(parent, false);
        gnome.localPosition = position;
        gnome.localRotation = Quaternion.Euler(0f, yaw, 0f);

        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Gnome Boot", new Vector3(side * 0.04f, 0.02f, 0.02f), new Vector3(0.06f, 0.04f, 0.09f), new Color(0.15f, 0.1f, 0.07f), gnome, false, 0.5f);
            Shapes.Part(PrimitiveType.Cylinder, "Gnome Leg", new Vector3(side * 0.04f, 0.07f, 0f), new Vector3(0.05f, 0.045f, 0.05f), trousers, gnome, false, 0.5f);
            Shapes.Part(PrimitiveType.Capsule, "Gnome Arm", new Vector3(side * 0.085f, 0.18f, 0.02f), new Vector3(0.04f, 0.06f, 0.04f), coat, new Vector3(-20f, 0f, side * 15f), gnome, false, 0.5f);
        }
        Shapes.Part(PrimitiveType.Sphere, "Gnome Coat", new Vector3(0f, 0.18f, 0f), new Vector3(0.16f, 0.2f, 0.14f), coat, gnome, false, 0.55f);
        Shapes.Part(PrimitiveType.Cylinder, "Gnome Belt", new Vector3(0f, 0.15f, 0f), new Vector3(0.15f, 0.012f, 0.135f), new Color(0.12f, 0.08f, 0.05f), gnome, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Gnome Face", new Vector3(0f, 0.31f, 0.01f), new Vector3(0.1f, 0.1f, 0.1f), face, gnome, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Gnome Nose", new Vector3(0f, 0.305f, 0.06f), Vector3.one * 0.03f, face * 0.95f, gnome, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Gnome Beard", new Vector3(0f, 0.255f, 0.045f), new Vector3(0.1f, 0.12f, 0.06f), Color.white, gnome, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Gnome Eye", new Vector3(side * 0.02f, 0.325f, 0.055f), Vector3.one * 0.012f, Color.black, gnome, false, 0.8f);

        // Pointy hat: discs that get smaller towards the top, leaning back a little
        const int HatSteps = 6;
        for (int i = 0; i < HatSteps; i++)
        {
            float t = i / (float)HatSteps;
            float radius = Mathf.Lerp(0.115f, 0.015f, t);
            Shapes.Part(PrimitiveType.Cylinder, "Gnome Hat", new Vector3(0f, 0.36f + i * 0.03f, -0.01f - i * 0.006f), new Vector3(radius, 0.016f, radius), coat, gnome, false, 0.55f);
        }
        return gnome;
    }

    // ================= Vegetable bed =================

    // A raised wooden bed with strawberry plants (west half) and lettuces (east half)
    static void BuildVegetableBed()
    {
        Transform bed = new GameObject("Vegetable Bed").transform;
        Vector3 c = VegBedCentre;
        const float SizeX = 3.6f, SizeZ = 1.7f, Height = 0.3f;

        // Wooden sides (solid) and the soil inside
        Shapes.Part(PrimitiveType.Cube, "Bed Side", c + new Vector3(0f, Height / 2f, -SizeZ / 2f), new Vector3(SizeX, Height, 0.06f), DarkWood, bed);
        Shapes.Part(PrimitiveType.Cube, "Bed Side", c + new Vector3(0f, Height / 2f, SizeZ / 2f), new Vector3(SizeX, Height, 0.06f), DarkWood, bed);
        Shapes.Part(PrimitiveType.Cube, "Bed Side", c + new Vector3(-SizeX / 2f, Height / 2f, 0f), new Vector3(0.06f, Height, SizeZ), DarkWood, bed);
        Shapes.Part(PrimitiveType.Cube, "Bed Side", c + new Vector3(SizeX / 2f, Height / 2f, 0f), new Vector3(0.06f, Height, SizeZ), DarkWood, bed);
        Shapes.Part(PrimitiveType.Cube, "Bed Soil", c + new Vector3(0f, VegBedSoilTop - 0.04f, 0f), new Vector3(SizeX - 0.06f, 0.08f, SizeZ - 0.06f), Soil, bed, false, MatteShine);
        Shapes.Part(PrimitiveType.Cube, "Bed Plank Top", c + new Vector3(0f, Height + 0.01f, -SizeZ / 2f), new Vector3(SizeX + 0.06f, 0.02f, 0.1f), DarkWood * 1.15f, bed, false);

        // Strawberry plants: 2 rows of 4. All the red berries share one parent, so a puzzle can remove them.
        StrawberryFruit = new GameObject("Strawberries").transform;
        StrawberryFruit.SetParent(bed, false);
        for (int row = 0; row < 2; row++)
            for (int i = 0; i < 4; i++)
                BuildStrawberryPlant(bed, new Vector3(c.x - 1.45f + i * 0.4f, VegBedSoilTop, c.z - 0.35f + row * 0.7f));

        // Lettuces: 2 rows of 3, made of layers of pale green leaves
        for (int row = 0; row < 2; row++)
            for (int i = 0; i < 3; i++)
                BuildLettuce(bed, new Vector3(c.x + 0.45f + i * 0.45f, VegBedSoilTop, c.z - 0.35f + row * 0.7f));

        // A small label stick at the end of the strawberry rows
        Shapes.Part(PrimitiveType.Cube, "Plant Label", new Vector3(c.x - 1.7f, VegBedSoilTop + 0.08f, c.z - 0.6f), new Vector3(0.05f, 0.16f, 0.01f), Color.white, bed, false);
    }

    // One strawberry plant: a clump of toothed green leaves with red berries hanging at the edge
    static void BuildStrawberryPlant(Transform parent, Vector3 position)
    {
        for (int i = 0; i < 6; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * 60f + Rand(-10f, 10f), 0f) * Vector3.forward;
            Shapes.Part(PrimitiveType.Sphere, "Strawberry Leaf", position + dir * 0.07f + Vector3.up * 0.06f, new Vector3(0.09f, 0.03f, 0.08f), LeafGreen * Rand(0.95f, 1.2f), new Vector3(Rand(-25f, -10f), i * 60f, 0f), parent, false, 0.3f);
        }
        for (int b = 0; b < 3; b++)
        {
            Vector3 dir = Quaternion.Euler(0f, b * 120f + 30f, 0f) * Vector3.forward;
            Vector3 berry = position + dir * 0.12f + Vector3.up * 0.025f;
            Shapes.Part(PrimitiveType.Sphere, "Strawberry", berry, new Vector3(0.032f, 0.042f, 0.032f), new Color(0.85f, 0.08f, 0.1f), new Vector3(15f, 0f, 0f), StrawberryFruit, false, 0.6f);
            Shapes.Part(PrimitiveType.Cylinder, "Strawberry Top", berry + Vector3.up * 0.02f, new Vector3(0.028f, 0.004f, 0.028f), LeafGreen, StrawberryFruit, false);
        }
    }

    // One lettuce: layers of round pale leaves
    static void BuildLettuce(Transform parent, Vector3 position)
    {
        Color lettuce = new Color(0.55f, 0.78f, 0.35f);
        Shapes.Part(PrimitiveType.Sphere, "Lettuce Heart", position + Vector3.up * 0.07f, new Vector3(0.14f, 0.12f, 0.14f), lettuce * 1.1f, parent, false, 0.35f);
        for (int i = 0; i < 6; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward;
            Shapes.Part(PrimitiveType.Sphere, "Lettuce Leaf", position + dir * 0.08f + Vector3.up * 0.05f, new Vector3(0.13f, 0.06f, 0.1f), lettuce, new Vector3(-30f, i * 60f, 0f), parent, false, 0.35f);
        }
    }

    // ================= Pumpkin patch =================

    // A ground-level patch in the north-east corner with big pumpkin leaves, curly vines,
    // two small pumpkins and Dad's GIANT prize pumpkin with its sign
    static void BuildPumpkinPatch()
    {
        Transform patch = new GameObject("Pumpkin Patch").transform;
        Vector3 c = PumpkinPatchCentre;
        Shapes.Part(PrimitiveType.Cube, "Patch Soil", c + Vector3.up * (BedSoilTop / 2f), new Vector3(2.5f, BedSoilTop, 3.2f), Soil, patch, false, MatteShine);

        // Big round leaves spread over the patch
        for (int i = 0; i < 16; i++)
        {
            Vector3 spot = c + new Vector3(Rand(-1.1f, 1.1f), BedSoilTop + Rand(0.06f, 0.18f), Rand(-1.45f, 1.45f));
            if (Vector3.Distance(new Vector3(spot.x, 0f, spot.z), new Vector3(PrizePumpkinSpot.x, 0f, PrizePumpkinSpot.z)) < 0.6f) continue;
            Color leaf = DeepLeaf * Rand(0.95f, 1.3f);
            leaf.a = 1f;
            Shapes.Part(PrimitiveType.Sphere, "Pumpkin Leaf", spot, new Vector3(Rand(0.3f, 0.42f), 0.03f, Rand(0.28f, 0.38f)), leaf, new Vector3(Rand(-20f, 20f), Rand(0f, 360f), 0f), patch, false, 0.25f);
            Shapes.Part(PrimitiveType.Cylinder, "Leaf Stalk", spot + Vector3.down * 0.06f, new Vector3(0.015f, 0.06f, 0.015f), LeafGreen, patch, false);
        }

        // Curly vines along the soil
        for (int i = 0; i < 6; i++)
        {
            Vector3 spot = c + new Vector3(Rand(-1f, 1f), BedSoilTop + 0.015f, Rand(-1.3f, 1.3f));
            Shapes.Part(PrimitiveType.Cylinder, "Vine", spot, new Vector3(0.02f, 0.4f, 0.02f), LeafGreen * 0.9f, new Vector3(90f, Rand(0f, 360f), 0f), patch, false);
        }

        // Two small pumpkins
        BuildPumpkin(patch, c + new Vector3(-0.8f, BedSoilTop, -1.1f), 0.28f);
        BuildPumpkin(patch, c + new Vector3(0.75f, BedSoilTop, 1.0f), 0.22f);

        // Dad's giant prize pumpkin, with a wooden sign
        PrizePumpkin = BuildPumpkin(null, PrizePumpkinSpot, 0.85f);
        BuildSign(patch, PrizePumpkinSpot + new Vector3(-0.8f, 0f, -0.55f), "Prize Pumpkin Sign");
    }

    // A pumpkin: a ring of orange lobes round a middle, with a brown stalk. size = width in metres.
    // Returns the pumpkin so a puzzle can move it.
    public static Transform BuildPumpkin(Transform parent, Vector3 position, float size)
    {
        Transform pumpkin = new GameObject("Pumpkin").transform;
        pumpkin.SetParent(parent, false);
        pumpkin.localPosition = position;

        float height = size * 0.75f;
        Shapes.Part(PrimitiveType.Sphere, "Pumpkin Middle", new Vector3(0f, height / 2f, 0f), new Vector3(size * 0.85f, height, size * 0.85f), PumpkinOrange * 0.95f, pumpkin, false, 0.45f);
        const int Lobes = 8;
        for (int i = 0; i < Lobes; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * (360f / Lobes), 0f) * Vector3.forward;
            Color lobe = PumpkinOrange * (i % 2 == 0 ? 1f : 0.92f);
            lobe.a = 1f;
            Shapes.Part(PrimitiveType.Sphere, "Pumpkin Lobe", new Vector3(0f, height / 2f, 0f) + dir * (size * 0.22f), new Vector3(size * 0.45f, height * 0.97f, size * 0.45f), lobe, pumpkin, false, 0.45f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Pumpkin Stalk", new Vector3(0f, height + size * 0.04f, 0f), new Vector3(size * 0.08f, size * 0.07f, size * 0.08f), new Color(0.4f, 0.32f, 0.15f), new Vector3(10f, 0f, 8f), pumpkin, false);
        return pumpkin;
    }

    // A small wooden sign on a stake (a blank white board, the clue texts say what is written on it)
    static void BuildSign(Transform parent, Vector3 groundSpot, string name)
    {
        Shapes.Part(PrimitiveType.Cube, name + " Stake", groundSpot + Vector3.up * 0.25f, new Vector3(0.04f, 0.5f, 0.04f), DarkWood, parent, false);
        Shapes.Part(PrimitiveType.Cube, name, groundSpot + Vector3.up * 0.48f, new Vector3(0.36f, 0.2f, 0.02f), new Color(0.95f, 0.92f, 0.82f), new Vector3(0f, 35f, 0f), parent, false);
        Shapes.Part(PrimitiveType.Cube, name + " Writing", groundSpot + new Vector3(0f, 0.49f, -0.008f), new Vector3(0.26f, 0.03f, 0.005f), new Color(0.15f, 0.35f, 0.15f), new Vector3(0f, 35f, 0f), parent, false);
    }

    // ================= Shed =================

    // A wooden garden shed with board walls, a pitched felt roof, a window and a door that can open
    static void BuildShed()
    {
        Transform shed = new GameObject("Shed").transform;
        Vector3 c = ShedCentre;
        float halfW = ShedWidth / 2f, halfD = ShedDepth / 2f;
        float frontZ = c.z - halfD, backZ = c.z + halfD;
        float doorLeft = c.x - ShedDoorWidth / 2f, doorRight = c.x + ShedDoorWidth / 2f;
        const float Wall = 0.08f;

        // Base and floor
        Shapes.Part(PrimitiveType.Cube, "Shed Base", c + Vector3.up * (ShedFloor / 2f), new Vector3(ShedWidth + 0.1f, ShedFloor, ShedDepth + 0.1f), DarkWood, shed);

        // Back wall and side walls (solid)
        float wallMid = ShedFloor + ShedWallHeight / 2f;
        Shapes.Part(PrimitiveType.Cube, "Shed Back Wall", new Vector3(c.x, wallMid, backZ), new Vector3(ShedWidth, ShedWallHeight, Wall), ShedWood, shed, true, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Shed West Wall", new Vector3(c.x - halfW, wallMid, c.z), new Vector3(Wall, ShedWallHeight, ShedDepth), ShedWood, shed, true, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Shed East Wall", new Vector3(c.x + halfW, wallMid, c.z), new Vector3(Wall, ShedWallHeight, ShedDepth), ShedWood, shed, true, 0.05f);

        // Front wall in three pieces around the doorway
        float leftWidth = doorLeft - (c.x - halfW), rightWidth = (c.x + halfW) - doorRight;
        Shapes.Part(PrimitiveType.Cube, "Shed Front Left", new Vector3(c.x - halfW + leftWidth / 2f, wallMid, frontZ), new Vector3(leftWidth, ShedWallHeight, Wall), ShedWood, shed, true, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Shed Front Right", new Vector3(doorRight + rightWidth / 2f, wallMid, frontZ), new Vector3(rightWidth, ShedWallHeight, Wall), ShedWood, shed, true, 0.05f);
        float aboveDoor = ShedWallHeight - ShedDoorHeight;
        Shapes.Part(PrimitiveType.Cube, "Shed Above Door", new Vector3(c.x, ShedFloor + ShedDoorHeight + aboveDoor / 2f, frontZ), new Vector3(ShedDoorWidth, aboveDoor, Wall), ShedWood, shed, true, 0.05f);

        // Board lines on the outside of the walls (the overlapping planks of a real shed)
        for (float y = ShedFloor + 0.15f; y < ShedFloor + ShedWallHeight; y += 0.15f)
        {
            Color line = ShedWood * 0.7f;
            Shapes.Part(PrimitiveType.Cube, "Plank Line", new Vector3(c.x, y, backZ + Wall / 2f + 0.002f), new Vector3(ShedWidth, 0.012f, 0.004f), line, shed, false);
            Shapes.Part(PrimitiveType.Cube, "Plank Line", new Vector3(c.x - halfW - Wall / 2f - 0.002f, y, c.z), new Vector3(0.004f, 0.012f, ShedDepth), line, shed, false);
            Shapes.Part(PrimitiveType.Cube, "Plank Line", new Vector3(c.x + halfW + Wall / 2f + 0.002f, y, c.z), new Vector3(0.004f, 0.012f, ShedDepth), line, shed, false);
            if (y < ShedFloor + ShedDoorHeight)
            {
                Shapes.Part(PrimitiveType.Cube, "Plank Line", new Vector3(c.x - halfW + leftWidth / 2f, y, frontZ - Wall / 2f - 0.002f), new Vector3(leftWidth, 0.012f, 0.004f), line, shed, false);
                Shapes.Part(PrimitiveType.Cube, "Plank Line", new Vector3(doorRight + rightWidth / 2f, y, frontZ - Wall / 2f - 0.002f), new Vector3(rightWidth, 0.012f, 0.004f), line, shed, false);
            }
        }

        // Corner posts and a door frame
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
                Shapes.Part(PrimitiveType.Cube, "Shed Corner", new Vector3(c.x + sx * halfW, wallMid, c.z + sz * halfD), new Vector3(0.1f, ShedWallHeight, 0.1f), DarkWood, shed, false);
        Shapes.Part(PrimitiveType.Cube, "Door Frame", new Vector3(doorLeft - 0.03f, ShedFloor + ShedDoorHeight / 2f, frontZ - 0.05f), new Vector3(0.06f, ShedDoorHeight, 0.03f), DarkWood, shed, false);
        Shapes.Part(PrimitiveType.Cube, "Door Frame", new Vector3(doorRight + 0.03f, ShedFloor + ShedDoorHeight / 2f, frontZ - 0.05f), new Vector3(0.06f, ShedDoorHeight, 0.03f), DarkWood, shed, false);

        // Pitched roof: two sloping sheets of green roofing felt, with triangles filling the ends
        const float RoofTilt = 25f;
        float roofTop = ShedFloor + ShedWallHeight;
        const float RoofOverhang = 0.3f;
        float tan = Mathf.Tan(RoofTilt * Mathf.Deg2Rad);
        float halfSpan = halfD + RoofOverhang;                       // ridge to the edge of the roof, seen from above
        float slopeLength = halfSpan / Mathf.Cos(RoofTilt * Mathf.Deg2Rad);
        float rise = halfD * tan;                                    // how high the ridge is above the walls
        for (int side = -1; side <= 1; side += 2)
        {
            // Each sheet goes from the ridge down past the wall; its middle is half-way along
            float middleHeight = roofTop + rise - (halfSpan / 2f) * tan + 0.03f;
            Vector3 middle = new Vector3(c.x, middleHeight, c.z + side * halfSpan / 2f);
            Shapes.Part(PrimitiveType.Cube, "Shed Roof", middle, new Vector3(ShedWidth + 0.4f, 0.05f, slopeLength), RoofFelt, new Vector3(side * RoofTilt, 0f, 0f), shed, false, 0.15f);
        }
        Shapes.Part(PrimitiveType.Cube, "Roof Ridge", new Vector3(c.x, roofTop + rise + 0.05f, c.z), new Vector3(ShedWidth + 0.42f, 0.05f, 0.1f), RoofFelt * 0.8f, shed, false);

        // The triangle at each end under the roof: a diamond, squashed to the roof's shape
        // (its bottom half hides inside the wall, the top half fills the gap under the roof)
        for (int side = -1; side <= 1; side += 2)
        {
            Transform gable = new GameObject("Gable").transform;
            gable.SetParent(shed, false);
            gable.localPosition = new Vector3(c.x + side * halfW, roofTop, c.z);
            gable.localScale = new Vector3(1f, rise, halfD);
            Shapes.Part(PrimitiveType.Cube, "Gable Board", Vector3.zero, new Vector3(Wall, Mathf.Sqrt(2f), Mathf.Sqrt(2f)), ShedWood, new Vector3(45f, 0f, 0f), gable, false, 0.05f);
        }

        // Window on the east wall: frame, dark glass and a cross bar
        Vector3 window = new Vector3(c.x + halfW + Wall / 2f + 0.01f, ShedFloor + 1.35f, c.z);
        Shapes.Part(PrimitiveType.Cube, "Shed Window Frame", window, new Vector3(0.03f, 0.55f, 0.75f), WhiteFrame * 0.9f, shed, false);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Shed Window Glass", window + new Vector3(0.01f, 0f, 0f), new Vector3(0.01f, 0.45f, 0.65f), new Color(0.25f, 0.32f, 0.36f), shed, false, 0.95f);
        Shapes.Glow(glass, new Color(0.04f, 0.05f, 0.06f));
        Shapes.Part(PrimitiveType.Cube, "Shed Window Bar", window + new Vector3(0.018f, 0f, 0f), new Vector3(0.01f, 0.45f, 0.03f), WhiteFrame * 0.9f, shed, false);

        BuildShedDoor(new Vector3(doorRight, ShedFloor, frontZ - Wall / 2f));
        BuildShedInside(shed);

        // The hook on the front wall, to the right of the door
        Shapes.Part(PrimitiveType.Cube, "Hook Plate", ShedHook + new Vector3(0f, 0.03f, -0.005f), new Vector3(0.04f, 0.08f, 0.01f), Metal * 0.8f, shed, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Hook", ShedHook + new Vector3(0f, 0f, -0.04f), new Vector3(0.012f, 0.04f, 0.012f), Metal * 0.8f, new Vector3(90f, 0f, 0f), shed, false, 0.6f);
    }

    // The shed door, built on a hinge at its RIGHT edge (the door reaches to the left, -X, from the hinge).
    // Hinged on that side, the open door's outside (with the lock) faces the garden, where the player is.
    // Closed by default; OpenShedDoor swings it out.
    static void BuildShedDoor(Vector3 hingePosition)
    {
        ShedDoor = new GameObject("Shed Door Hinge").transform;
        ShedDoor.position = hingePosition;
        float middle = -ShedDoorWidth / 2f;

        Color doorWood = ShedWood * 0.92f;
        doorWood.a = 1f;
        Shapes.Part(PrimitiveType.Cube, "Shed Door", new Vector3(middle, ShedDoorHeight / 2f, -0.02f), new Vector3(ShedDoorWidth - 0.02f, ShedDoorHeight - 0.02f, 0.04f), doorWood, ShedDoor, true, 0.05f);
        for (int i = 1; i < 5; i++)
            Shapes.Part(PrimitiveType.Cube, "Door Plank Line", new Vector3(-i * ShedDoorWidth / 5f, ShedDoorHeight / 2f, -0.042f), new Vector3(0.01f, ShedDoorHeight - 0.04f, 0.004f), doorWood * 0.7f, ShedDoor, false);

        // Z-shaped brace
        Shapes.Part(PrimitiveType.Cube, "Door Brace", new Vector3(middle, 0.3f, -0.05f), new Vector3(ShedDoorWidth - 0.06f, 0.1f, 0.02f), DarkWood, ShedDoor, false);
        Shapes.Part(PrimitiveType.Cube, "Door Brace", new Vector3(middle, ShedDoorHeight - 0.3f, -0.05f), new Vector3(ShedDoorWidth - 0.06f, 0.1f, 0.02f), DarkWood, ShedDoor, false);
        float diagonal = Mathf.Sqrt(Mathf.Pow(ShedDoorWidth - 0.1f, 2f) + Mathf.Pow(ShedDoorHeight - 0.6f, 2f));
        float braceAngle = Mathf.Atan2(ShedDoorHeight - 0.6f, ShedDoorWidth - 0.1f) * Mathf.Rad2Deg;
        Shapes.Part(PrimitiveType.Cube, "Door Brace", new Vector3(middle, ShedDoorHeight / 2f, -0.05f), new Vector3(diagonal, 0.09f, 0.02f), DarkWood, new Vector3(0f, 0f, -braceAngle), ShedDoor, false);

        // Black handle and the metal lock plate on the far (left) side, and black hinges near the hinge side
        Color black = new Color(0.08f, 0.08f, 0.08f);
        Shapes.Part(PrimitiveType.Cube, "Door Handle", new Vector3(-0.8f, 1.15f, -0.07f), new Vector3(0.03f, 0.16f, 0.03f), black, ShedDoor, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Lock Plate", ShedLockLocal + new Vector3(0f, 0f, 0.015f), new Vector3(0.06f, 0.1f, 0.01f), Metal, ShedDoor, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Keyhole", ShedLockLocal + new Vector3(0f, 0f, 0.008f), new Vector3(0.008f, 0.02f, 0.004f), black, ShedDoor, false);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Door Hinge", new Vector3(-0.12f, 0.3f + i * (ShedDoorHeight - 0.6f), -0.065f), new Vector3(0.22f, 0.04f, 0.01f), black, ShedDoor, false, 0.5f);
    }

    // Swing the shed door open by this many degrees (0 = shut, 100 = wide open), outwards into the garden
    public static void OpenShedDoor(float degrees)
    {
        ShedDoor.rotation = Quaternion.Euler(0f, -degrees, 0f); // turning this way swings the free edge out (towards -Z)
    }

    // Inside the shed: a shelf of flower pots, a sack of compost, and tools leaning on the wall
    static void BuildShedInside(Transform shed)
    {
        Vector3 c = ShedCentre;
        float backZ = c.z + ShedDepth / 2f - 0.25f;
        Color terracotta = new Color(0.75f, 0.4f, 0.25f);

        // Shelf along the back wall with pots
        Shapes.Part(PrimitiveType.Cube, "Shed Shelf", new Vector3(c.x, ShedFloor + 1.1f, backZ), new Vector3(2.2f, 0.04f, 0.35f), DarkWood, shed, false);
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Flower Pot", new Vector3(c.x - 0.9f + i * 0.42f, ShedFloor + 1.2f, backZ), new Vector3(0.18f, 0.08f, 0.18f), terracotta, shed, false, 0.2f);

        // A compost sack in the west corner
        Shapes.Part(PrimitiveType.Capsule, "Compost Sack", new Vector3(c.x - 0.95f, ShedFloor + 0.3f, backZ - 0.1f), new Vector3(0.45f, 0.3f, 0.3f), new Color(0.2f, 0.32f, 0.2f), shed, false, 0.3f);

        // A spade and a fork leaning against the back wall
        Shapes.Part(PrimitiveType.Cylinder, "Spade Handle", new Vector3(c.x + 0.7f, ShedFloor + 0.65f, backZ + 0.05f), new Vector3(0.03f, 0.55f, 0.03f), new Color(0.62f, 0.45f, 0.28f), new Vector3(-10f, 0f, 0f), shed, false);
        Shapes.Part(PrimitiveType.Cube, "Spade Blade", new Vector3(c.x + 0.7f, ShedFloor + 0.12f, backZ - 0.03f), new Vector3(0.18f, 0.25f, 0.015f), Metal, new Vector3(-10f, 0f, 0f), shed, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Fork Handle", new Vector3(c.x + 0.95f, ShedFloor + 0.65f, backZ + 0.05f), new Vector3(0.03f, 0.55f, 0.03f), new Color(0.62f, 0.45f, 0.28f), new Vector3(-10f, 0f, 0f), shed, false);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Fork Prong", new Vector3(c.x + 0.89f + i * 0.04f, ShedFloor + 0.12f, backZ - 0.03f), new Vector3(0.012f, 0.25f, 0.012f), Metal, new Vector3(-10f, 0f, 0f), shed, false, 0.7f);
    }

    // ================= Pond =================

    // A natural pond: an uneven water shape, a ring of stones, lily pads, goldfish and reeds
    static void BuildPond()
    {
        Transform pond = new GameObject("Pond").transform;
        Vector3 c = PondCentre;

        // The water: two overlapping ovals make a natural, uneven shape
        Shapes.Part(PrimitiveType.Cylinder, "Pond Bottom", c + Vector3.up * 0.005f, new Vector3(2.7f, 0.005f, 2.1f), new Color(0.08f, 0.12f, 0.08f), pond, false);
        PondWater.Add(Shapes.Part(PrimitiveType.Cylinder, "Pond Water", c + Vector3.up * 0.025f, new Vector3(2.6f, 0.005f, 2f), PondWaterColor, pond, false, WaterShine).GetComponent<Renderer>());
        PondWater.Add(Shapes.Part(PrimitiveType.Cylinder, "Pond Water", c + new Vector3(0.75f, 0.026f, 0.55f), new Vector3(1.4f, 0.005f, 1.2f), PondWaterColor, pond, false, WaterShine).GetComponent<Renderer>());

        // Stones all the way round the edge
        const int StoneCount = 26;
        for (int i = 0; i < StoneCount; i++)
        {
            float angle = i * (360f / StoneCount) * Mathf.Deg2Rad;
            Vector3 edge = new Vector3(Mathf.Cos(angle) * 1.38f, 0f, Mathf.Sin(angle) * 1.08f);
            if (Mathf.Cos(angle) > 0.2f && Mathf.Sin(angle) > 0.2f) edge *= 1.15f; // bulge where the second oval is
            Color stone = Stone * Rand(0.8f, 1.1f);
            stone.a = 1f;
            Shapes.Part(PrimitiveType.Sphere, "Pond Stone", c + edge + Vector3.up * 0.04f, new Vector3(Rand(0.28f, 0.38f), Rand(0.1f, 0.16f), Rand(0.22f, 0.3f)), stone, new Vector3(0f, -angle * Mathf.Rad2Deg, 0f), pond, false, 0.2f);
        }

        // Lily pads and one pink water-lily flower
        Vector3[] pads = { new Vector3(-0.5f, 0f, 0.3f), new Vector3(0.3f, 0f, -0.4f), new Vector3(0.9f, 0f, 0.6f), new Vector3(-0.2f, 0f, -0.1f) };
        foreach (Vector3 pad in pads)
            Shapes.Part(PrimitiveType.Cylinder, "Lily Pad", c + pad + Vector3.up * 0.031f, new Vector3(0.26f, 0.003f, 0.24f), new Color(0.25f, 0.5f, 0.2f), pond, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Water Lily", c + pads[0] + Vector3.up * 0.05f, new Vector3(0.08f, 0.04f, 0.08f), new Color(0.98f, 0.7f, 0.8f), pond, false, 0.4f);

        // Goldfish swimming just under the surface
        Vector3[] fish = { new Vector3(0.1f, 0f, 0.5f), new Vector3(-0.7f, 0f, -0.3f), new Vector3(0.6f, 0f, 0.1f), new Vector3(1.0f, 0f, 0.9f) };
        for (int i = 0; i < fish.Length; i++)
        {
            Transform goldfish = new GameObject("Goldfish").transform;
            goldfish.SetParent(pond, false);
            goldfish.localPosition = c + fish[i] + Vector3.up * 0.022f;
            goldfish.localRotation = Quaternion.Euler(0f, i * 70f, 0f);
            Shapes.Part(PrimitiveType.Capsule, "Fish Body", Vector3.zero, new Vector3(0.05f, 0.07f, 0.035f), new Color(1f, 0.45f, 0.05f), new Vector3(90f, 0f, 0f), goldfish, false, 0.7f);
            Shapes.Part(PrimitiveType.Cube, "Fish Tail", new Vector3(0f, 0f, -0.08f), new Vector3(0.05f, 0.005f, 0.04f), new Color(1f, 0.55f, 0.15f), new Vector3(0f, 45f, 0f), goldfish, false, 0.7f);
        }

        // A clump of reeds and two bulrushes on the far side
        Vector3 reeds = c + new Vector3(-1.2f, 0f, -0.7f);
        for (int i = 0; i < 12; i++)
        {
            float h = Rand(0.5f, 0.9f);
            Vector3 spot = reeds + new Vector3(Rand(-0.25f, 0.25f), h / 2f, Rand(-0.2f, 0.2f));
            Shapes.Part(PrimitiveType.Cylinder, "Reed", spot, new Vector3(0.015f, h / 2f, 0.015f), LeafGreen * 1.1f, new Vector3(Rand(-8f, 8f), 0f, Rand(-8f, 8f)), pond, false);
        }
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Capsule, "Bulrush", reeds + new Vector3(i * 0.15f - 0.05f, 0.9f, 0f), new Vector3(0.04f, 0.08f, 0.04f), new Color(0.35f, 0.22f, 0.12f), pond, false);

        // Invisible wall so the player walks round the pond, not into it
        Shapes.Part(PrimitiveType.Cube, "Pond Blocker", c + new Vector3(0.2f, 0.3f, 0.15f), new Vector3(2.6f, 0.6f, 2f), Color.clear, pond).GetComponent<Renderer>().enabled = false;
    }

    // ================= Bench, swing, patio table =================

    // A wooden garden bench with dark metal legs, east of the pond and facing the lawn
    static void BuildBench()
    {
        Transform bench = new GameObject("Bench").transform;
        bench.position = new Vector3(BenchSeat.x, 0f, BenchSeat.z);
        bench.rotation = Quaternion.Euler(0f, 90f, 0f); // the seat faces east (+X)
        Color slat = new Color(0.6f, 0.43f, 0.27f);
        Color iron = new Color(0.12f, 0.12f, 0.12f);

        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Seat Slat", new Vector3(0f, 0.45f, -0.12f + i * 0.13f), new Vector3(1.4f, 0.03f, 0.11f), slat, bench, i == 1, 0.2f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Back Slat", new Vector3(0f, 0.6f + i * 0.13f, -0.22f), new Vector3(1.4f, 0.1f, 0.03f), slat, new Vector3(-10f, 0f, 0f), bench, false, 0.2f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Bench Leg", new Vector3(side * 0.62f, 0.22f, 0.12f), new Vector3(0.05f, 0.45f, 0.05f), iron, bench, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Bench Leg", new Vector3(side * 0.62f, 0.45f, -0.22f), new Vector3(0.05f, 0.9f, 0.05f), iron, new Vector3(-10f, 0f, 0f), bench, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Bench Arm", new Vector3(side * 0.66f, 0.65f, -0.03f), new Vector3(0.06f, 0.04f, 0.42f), iron, bench, false, 0.5f);
        }
    }

    // A wooden A-frame swing with a plank seat hanging from two ropes
    static void BuildSwing()
    {
        Transform swing = new GameObject("Swing").transform;
        swing.position = SwingCentre;
        Color log = new Color(0.55f, 0.4f, 0.26f);
        const float BeamHeight = 2.1f, HalfWidth = 0.9f;

        Shapes.Part(PrimitiveType.Cylinder, "Top Beam", new Vector3(0f, BeamHeight, 0f), new Vector3(0.1f, HalfWidth + 0.1f, 0.1f), log, new Vector3(0f, 0f, 90f), swing, false, 0.15f);
        for (int side = -1; side <= 1; side += 2)
            for (int leg = -1; leg <= 1; leg += 2)
                Shapes.Part(PrimitiveType.Cylinder, "Swing Leg", new Vector3(side * HalfWidth, BeamHeight / 2f, leg * 0.38f), new Vector3(0.09f, BeamHeight / 2f + 0.05f, 0.09f), log, new Vector3(-leg * 20f, 0f, 0f), swing, true, 0.15f); // tops lean in to meet the beam

        // Ropes and the seat
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Swing Rope", new Vector3(side * 0.24f, (BeamHeight + 0.47f) / 2f, 0f), new Vector3(0.015f, (BeamHeight - 0.47f) / 2f, 0.015f), new Color(0.82f, 0.75f, 0.6f), swing, false);
        Shapes.Part(PrimitiveType.Cube, "Swing Seat", new Vector3(0f, 0.45f, 0f), new Vector3(0.6f, 0.04f, 0.22f), new Color(0.8f, 0.2f, 0.15f), swing, false, 0.4f);

        // Worn-out patch of grass under the swing, where feet scrape the ground
        Shapes.Part(PrimitiveType.Cylinder, "Worn Grass", new Vector3(0f, 0.008f, 0f), new Vector3(0.9f, 0.002f, 0.6f), new Color(0.45f, 0.42f, 0.25f), swing, false, MatteShine);
    }

    // A round metal patio table with two chairs (newspapers and notes are put on it by puzzles)
    static void BuildPatioTable()
    {
        Transform table = new GameObject("Patio Table").transform;
        Vector3 top = PatioTableTop;
        Color tableMetal = new Color(0.2f, 0.22f, 0.24f);
        Shapes.Part(PrimitiveType.Cylinder, "Table Top", new Vector3(top.x, top.y - 0.015f, top.z), new Vector3(0.9f, 0.015f, 0.9f), tableMetal, table, true, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Table Leg", new Vector3(top.x, top.y / 2f, top.z), new Vector3(0.05f, top.y / 2f, 0.05f), tableMetal, table, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Table Foot", new Vector3(top.x, 0.03f, top.z), new Vector3(0.5f, 0.02f, 0.5f), tableMetal, table, false, 0.6f);
        KitchenBuilder.BuildChair(table, new Vector3(top.x - 0.75f, 0.03f, top.z), 90f);
        KitchenBuilder.BuildChair(table, new Vector3(top.x + 0.75f, 0.03f, top.z), -90f);

        // Flower pots at the corners of the patio
        for (int side = -1; side <= 1; side += 2)
            BuildFlowerPot(new Vector3(side * 3.25f, 0.03f, HouseZ + 0.4f), side < 0 ? new Color(0.95f, 0.3f, 0.5f) : new Color(1f, 0.8f, 0.2f));
    }

    // A big terracotta pot full of flowers
    static void BuildFlowerPot(Vector3 position, Color flowerColor)
    {
        Transform pot = new GameObject("Flower Pot").transform;
        pot.position = position;
        Color terracotta = new Color(0.75f, 0.4f, 0.25f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot", new Vector3(0f, 0.22f, 0f), new Vector3(0.45f, 0.22f, 0.45f), terracotta, pot, true, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot Rim", new Vector3(0f, 0.44f, 0f), new Vector3(0.5f, 0.03f, 0.5f), terracotta * 0.9f, pot, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Pot Leaves", new Vector3(0f, 0.58f, 0f), new Vector3(0.55f, 0.35f, 0.55f), LeafGreen, pot, false, 0.15f);
        for (int i = 0; i < 9; i++)
        {
            Vector3 dir = Quaternion.Euler(Rand(-70f, -20f), i * 40f, 0f) * Vector3.forward;
            Shapes.Part(PrimitiveType.Sphere, "Pot Flower", new Vector3(0f, 0.58f, 0f) + dir * 0.26f, Vector3.one * 0.07f, flowerColor, pot, false, 0.3f);
        }
    }

    // ================= Tap and hose =================

    // The garden tap on the house wall and the green hose rolled up on its reel below it
    static void BuildTapAndHose()
    {
        Transform tap = new GameObject("Garden Tap").transform;
        Vector3 t = TapPosition;
        Color brass = new Color(0.8f, 0.65f, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap Pipe", t + new Vector3(0f, 0f, -0.06f), new Vector3(0.04f, 0.06f, 0.04f), brass, new Vector3(90f, 0f, 0f), tap, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap Spout", t + new Vector3(0f, -0.05f, 0.02f), new Vector3(0.035f, 0.05f, 0.035f), brass, tap, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Tap Handle", t + new Vector3(0f, 0.05f, 0f), new Vector3(0.09f, 0.015f, 0.02f), new Color(0.75f, 0.15f, 0.1f), tap, false, 0.5f);

        // Reel stand on the patio below the tap
        Vector3 reel = new Vector3(t.x, 0.35f, HouseZ + 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Reel Stand", reel + new Vector3(0f, -0.15f, 0f), new Vector3(0.5f, 0.4f, 0.12f), new Color(0.15f, 0.35f, 0.2f), tap, false, 0.4f);

        // The hose rolled up (a puzzle can hide it when the hose has been pulled out)
        HoseCoil = new GameObject("Hose Coil").transform;
        HoseCoil.SetParent(tap, false);
        Shapes.Part(PrimitiveType.Cylinder, "Hose Roll", reel + new Vector3(0f, 0.12f, 0.06f), new Vector3(0.46f, 0.06f, 0.46f), new Color(0.15f, 0.55f, 0.2f), new Vector3(90f, 0f, 0f), HoseCoil, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Reel Middle", reel + new Vector3(0f, 0.12f, 0.1f), new Vector3(0.18f, 0.04f, 0.18f), new Color(0.2f, 0.2f, 0.2f), new Vector3(90f, 0f, 0f), HoseCoil, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Hose To Tap", new Vector3(t.x + 0.1f, (t.y + reel.y) / 2f + 0.1f, HouseZ + 0.15f), new Vector3(0.03f, 0.18f, 0.03f), new Color(0.15f, 0.55f, 0.2f), HoseCoil, false, 0.5f);
    }

    // A puddle of water on the ground: a flat, shiny, grey-blue oval (used by puzzles)
    public static GameObject BuildPuddle(Transform parent, Vector3 centre, Vector2 size)
    {
        return Shapes.Part(PrimitiveType.Cylinder, "Puddle", centre + Vector3.up * 0.012f, new Vector3(size.x, 0.002f, size.y), PuddleColor, parent, false, WaterShine);
    }

    // ================= Trees and bushes =================

    // A big shady tree, a silver birch, and bushes along the fences (one by the north fence for the kite)
    static void BuildTreesAndBushes()
    {
        BuildTree(new Vector3(-6.6f, 0f, -3.8f), 1.1f);
        BuildBirch(new Vector3(-7.1f, 0f, 3.6f));

        Vector3[] bushes =
        {
            new Vector3(-7.4f, 0f, -0.8f), new Vector3(-7.4f, 0f, 1.8f), KiteBush, new Vector3(-1.1f, 0f, 9.4f),
            new Vector3(0.1f, 0f, 9.45f), new Vector3(7.4f, 0f, -4.9f), new Vector3(-3.6f, 0f, 9.5f),
        };
        foreach (Vector3 spot in bushes) BuildBush(null, spot, Rand(0.9f, 1.2f));
    }

    // A tree with a thick trunk, a few branches and a big leafy crown made of many green balls
    public static void BuildTree(Vector3 position, float size)
    {
        Transform tree = new GameObject("Tree").transform;
        tree.position = position;
        tree.localScale = Vector3.one * size;

        Shapes.Part(PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 1.3f, 0f), new Vector3(0.38f, 1.3f, 0.38f), Bark, tree, true, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Trunk Base", new Vector3(0f, 0.15f, 0f), new Vector3(0.55f, 0.15f, 0.55f), Bark * 0.9f, tree, false, 0.05f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Branch", new Vector3(0f, 2.6f, 0f) + Quaternion.Euler(0f, i * 90f + 20f, 0f) * new Vector3(0f, 0f, 0.5f), new Vector3(0.14f, 0.7f, 0.14f), Bark, Quaternion.Euler(0f, i * 90f + 20f, 0f).eulerAngles + new Vector3(40f, 0f, 0f), tree, false, 0.05f);

        for (int i = 0; i < 14; i++)
        {
            Vector3 spot = new Vector3(Rand(-1.6f, 1.6f), Rand(3.1f, 4.6f), Rand(-1.6f, 1.6f));
            float s = Rand(1.3f, 2f);
            Color leaf = Color.Lerp(DeepLeaf, LeafGreen, Rand(0f, 1f));
            Shapes.Part(PrimitiveType.Sphere, "Tree Leaves", spot, new Vector3(s, s * 0.8f, s), leaf, tree, false, 0.1f);
        }
    }

    // A slim silver birch: white trunk with black marks and a light, airy crown
    static void BuildBirch(Vector3 position)
    {
        Transform tree = new GameObject("Birch Tree").transform;
        tree.position = position;
        Shapes.Part(PrimitiveType.Cylinder, "Birch Trunk", new Vector3(0f, 2f, 0f), new Vector3(0.18f, 2f, 0.18f), new Color(0.92f, 0.9f, 0.86f), tree, true, 0.15f);
        for (int i = 0; i < 8; i++)
            Shapes.Part(PrimitiveType.Cube, "Birch Mark", new Vector3(0f, 0.4f + i * 0.45f, 0f), new Vector3(0.185f, 0.03f, 0.1f), new Color(0.15f, 0.15f, 0.15f), new Vector3(0f, i * 50f, 0f), tree, false);
        for (int i = 0; i < 9; i++)
        {
            Vector3 spot = new Vector3(Rand(-0.9f, 0.9f), Rand(3.2f, 5f), Rand(-0.9f, 0.9f));
            Shapes.Part(PrimitiveType.Sphere, "Birch Leaves", spot, Vector3.one * Rand(0.9f, 1.3f), new Color(0.45f, 0.65f, 0.25f), tree, false, 0.1f);
        }
    }

    // A round bush made of several leafy balls. Returns it, so a puzzle can hang things in it.
    public static Transform BuildBush(Transform parent, Vector3 position, float size)
    {
        Transform bush = new GameObject("Bush").transform;
        bush.SetParent(parent, false);
        bush.localPosition = position;
        for (int i = 0; i < 6; i++)
        {
            Vector3 spot = new Vector3(Rand(-0.45f, 0.45f), Rand(0.35f, 0.75f), Rand(-0.3f, 0.3f)) * size;
            float s = Rand(0.6f, 0.9f) * size;
            Color leaf = Color.Lerp(DeepLeaf, LeafGreen, Rand(0.2f, 0.9f));
            Shapes.Part(PrimitiveType.Sphere, "Bush Leaves", spot, new Vector3(s, s * 0.85f, s), leaf, bush, false, 0.1f);
        }
        return bush;
    }

    // ================= Extras =================

    // A stone bird bath and a slatted wooden compost bin
    static void BuildExtras()
    {
        // Bird bath on the lawn
        Transform bath = new GameObject("Bird Bath").transform;
        bath.position = new Vector3(1.7f, 0f, 4.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Bath Base", new Vector3(0f, 0.04f, 0f), new Vector3(0.35f, 0.04f, 0.35f), Stone, bath, true, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Bath Pillar", new Vector3(0f, 0.4f, 0f), new Vector3(0.14f, 0.35f, 0.14f), Stone, bath, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Bath Bowl", new Vector3(0f, 0.8f, 0f), new Vector3(0.6f, 0.15f, 0.6f), Stone, bath, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Bath Water", new Vector3(0f, 0.86f, 0f), new Vector3(0.48f, 0.004f, 0.48f), new Color(0.4f, 0.55f, 0.6f), bath, false, WaterShine);

        // Compost bin by the west fence
        Transform bin = new GameObject("Compost Bin").transform;
        bin.position = new Vector3(-7.25f, 0f, 5.4f);
        Shapes.Part(PrimitiveType.Cube, "Compost Heap", new Vector3(0f, 0.3f, 0f), new Vector3(0.9f, 0.6f, 0.9f), new Color(0.3f, 0.22f, 0.12f), bin, true);
        for (int i = 0; i < 5; i++)
        {
            float y = 0.1f + i * 0.17f;
            Shapes.Part(PrimitiveType.Cube, "Bin Slat", new Vector3(0f, y, -0.47f), new Vector3(1f, 0.12f, 0.03f), FenceWood, bin, false);
            Shapes.Part(PrimitiveType.Cube, "Bin Slat", new Vector3(0f, y, 0.47f), new Vector3(1f, 0.12f, 0.03f), FenceWood, bin, false);
            Shapes.Part(PrimitiveType.Cube, "Bin Slat", new Vector3(0.48f, y, 0f), new Vector3(0.03f, 0.12f, 0.96f), FenceWood, bin, false);
        }

        // Water butt (rain barrel) behind the east corner of the shed
        Shapes.Part(PrimitiveType.Cylinder, "Water Butt", new Vector3(-3.95f, 0.45f, 8.95f), new Vector3(0.6f, 0.45f, 0.6f), new Color(0.18f, 0.3f, 0.2f), null, true, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Water Butt Lid", new Vector3(-3.95f, 0.91f, 8.95f), new Vector3(0.62f, 0.02f, 0.62f), new Color(0.12f, 0.2f, 0.14f), null, false, 0.4f);
    }

    // Longer grass tufts along the fences and the edges of beds, and a few daisies on the lawn
    static void BuildLawnDetails()
    {
        Transform details = new GameObject("Lawn Details").transform;

        // Tufts of longer grass where the lawnmower can't reach: close to the fences
        int placed = 0;
        for (int tries = 0; tries < 900 && placed < 150; tries++)
        {
            float x = Rand(MinX + 0.15f, MaxX - 0.15f);
            float z = Rand(-3.5f, MaxZ - 0.15f);
            bool nearFence = x < MinX + 0.8f || x > MaxX - 0.8f || z > MaxZ - 0.8f;
            if (!nearFence || !IsOpenLawn(x, z)) continue;
            BuildGrassTuft(details, new Vector3(x, 0f, z));
            placed++;
        }

        // Little white daisies dotted about the lawn
        for (int i = 0; i < 45; i++)
        {
            float x = Rand(MinX + 0.5f, MaxX - 0.5f), z = Rand(-3.4f, MaxZ - 0.5f);
            if (!IsOpenLawn(x, z)) continue;
            Shapes.Part(PrimitiveType.Cylinder, "Daisy", new Vector3(x, 0.012f, z), new Vector3(0.035f, 0.002f, 0.035f), Color.white, details, false, 0.2f);
            Shapes.Part(PrimitiveType.Cylinder, "Daisy Middle", new Vector3(x, 0.014f, z), new Vector3(0.012f, 0.002f, 0.012f), new Color(1f, 0.85f, 0.1f), details, false, 0.2f);
        }
    }

    // A small tuft of thin grass blades sticking up at different angles
    static void BuildGrassTuft(Transform parent, Vector3 position)
    {
        for (int i = 0; i < 4; i++)
        {
            float h = Rand(0.07f, 0.14f);
            Color blade = GrassBlade * Rand(0.85f, 1.2f);
            blade.a = 1f;
            Shapes.Part(PrimitiveType.Cube, "Grass Blade", position + new Vector3(Rand(-0.04f, 0.04f), h / 2f, Rand(-0.04f, 0.04f)), new Vector3(0.012f, h, 0.004f), blade, new Vector3(Rand(-25f, 25f), Rand(0f, 180f), Rand(-25f, 25f)), parent, false, 0.1f);
        }
    }

    // Tall trees in the neighbours' gardens and a neighbour's roof, seen over the fences
    static void BuildBeyondTheFence()
    {
        Vector3[] trees =
        {
            new Vector3(-6f, 0f, 13f), new Vector3(-1.5f, 0f, 14f), new Vector3(3.5f, 0f, 12.5f), new Vector3(8f, 0f, 14.5f),
            new Vector3(-11f, 0f, 7f), new Vector3(-11.5f, 0f, 0f), new Vector3(-10.5f, 0f, -5f),
            new Vector3(11f, 0f, 8f), new Vector3(11.5f, 0f, 1.5f), new Vector3(10.5f, 0f, -4f),
        };
        foreach (Vector3 spot in trees) BuildTree(spot, Rand(1.1f, 1.5f));

        // The neighbour's house behind the north fence: wall and a dark roof
        Transform house = new GameObject("Neighbour's House").transform;
        Shapes.Part(PrimitiveType.Cube, "Neighbour Wall", new Vector3(-2f, 2.5f, 20f), new Vector3(9f, 5f, 6f), new Color(0.85f, 0.8f, 0.7f), house, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Neighbour Roof", new Vector3(-2f, 5.6f, 20f), new Vector3(9.4f, 4.4f, 4.4f), RoofTiles, new Vector3(45f, 0f, 0f), house, false, 0.15f);
        for (int i = 0; i < 3; i++)
        {
            GameObject window = Shapes.Part(PrimitiveType.Cube, "Neighbour Window", new Vector3(-5f + i * 3f, 3.3f, 16.98f), new Vector3(1f, 1f, 0.02f), new Color(0.35f, 0.45f, 0.55f), house, false, 0.9f);
            Shapes.Glow(window, new Color(0.05f, 0.06f, 0.08f));
        }
    }

    // ================= Shared garden props =================

    // Raju's green metal wheelbarrow: a deep tray, a front wheel, two legs and long handles.
    // yaw = which way the wheel points (degrees). Returns a spot on the tray floor, so puzzles can
    // fill it (leaves, weeds...) by putting things in the returned transform.
    public static Transform BuildWheelbarrow(Vector3 position, float yaw)
    {
        Transform barrow = new GameObject("Wheelbarrow").transform;
        barrow.position = position;
        barrow.rotation = Quaternion.Euler(0f, yaw, 0f);
        Color tray = new Color(0.18f, 0.48f, 0.3f);
        Color black = new Color(0.08f, 0.08f, 0.08f);

        // The tray: a floor and four sloping sides
        Shapes.Part(PrimitiveType.Cube, "Tray Floor", new Vector3(0f, 0.45f, 0f), new Vector3(0.5f, 0.03f, 0.7f), tray, barrow, false, 0.5f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Tray Side", new Vector3(side * 0.3f, 0.57f, 0f), new Vector3(0.03f, 0.26f, 0.8f), tray, new Vector3(0f, 0f, side * -15f), barrow, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Tray End", new Vector3(0f, 0.57f, side * 0.4f), new Vector3(0.62f, 0.26f, 0.03f), tray, new Vector3(side * 18f, 0f, 0f), barrow, false, 0.5f);
        }

        // Front wheel with a black tyre and a grey hub
        Shapes.Part(PrimitiveType.Cylinder, "Tyre", new Vector3(0f, 0.19f, 0.55f), new Vector3(0.38f, 0.04f, 0.38f), black, new Vector3(0f, 0f, 90f), barrow, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Hub", new Vector3(0f, 0.19f, 0.55f), new Vector3(0.12f, 0.05f, 0.12f), Metal, new Vector3(0f, 0f, 90f), barrow, false, 0.7f);

        // Frame bars from the wheel to the handles, two legs and black rubber grips
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Frame Bar", new Vector3(side * 0.2f, 0.38f, -0.1f), new Vector3(0.03f, 0.7f, 0.03f), Metal, new Vector3(80f, side * -8f, 0f), barrow, false, 0.6f);
            Shapes.Part(PrimitiveType.Cylinder, "Leg", new Vector3(side * 0.22f, 0.18f, -0.3f), new Vector3(0.03f, 0.18f, 0.03f), Metal, barrow, false, 0.6f);
            Shapes.Part(PrimitiveType.Cylinder, "Handle Grip", new Vector3(side * 0.27f, 0.5f, -0.88f), new Vector3(0.04f, 0.08f, 0.04f), black, new Vector3(80f, 0f, 0f), barrow, false, 0.3f);
        }

        Transform contents = new GameObject("Wheelbarrow Contents").transform;
        contents.SetParent(barrow, false);
        contents.localPosition = new Vector3(0f, 0.465f, 0f);
        return contents;
    }

    // A pile of autumn leaves (orange, brown and yellow) heaped in a container or on the ground
    public static void BuildLeafPile(Transform parent, Vector3 position, Vector3 size)
    {
        Color[] leafColors = { new Color(0.75f, 0.4f, 0.12f), new Color(0.55f, 0.32f, 0.15f), new Color(0.85f, 0.65f, 0.2f), new Color(0.45f, 0.5f, 0.2f) };
        Shapes.Part(PrimitiveType.Sphere, "Leaf Heap", position + Vector3.up * size.y * 0.4f, size, leafColors[1], parent, false, 0.1f);
        for (int i = 0; i < 18; i++)
        {
            Vector3 spot = position + new Vector3(Rand(-0.45f, 0.45f) * size.x, Rand(0.4f, 0.85f) * size.y, Rand(-0.45f, 0.45f) * size.z);
            Shapes.Part(PrimitiveType.Cube, "Leaf", spot, new Vector3(0.07f, 0.005f, 0.05f), leafColors[i % leafColors.Length], new Vector3(Rand(-40f, 40f), Rand(0f, 360f), Rand(-40f, 40f)), parent, false, 0.1f);
        }
    }

    // A sheet of paper lying flat (a note, a drawing, a newspaper). Returns it so a puzzle can draw on it.
    public static Transform BuildPaper(Transform parent, Vector3 position, Vector2 size, float yaw, Color color)
    {
        Transform paper = new GameObject("Paper").transform;
        paper.SetParent(parent, false);
        paper.localPosition = position;
        paper.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Sheet", new Vector3(0f, 0.002f, 0f), new Vector3(size.x, 0.003f, size.y), color, paper, false, 0.1f);
        return paper;
    }
}
