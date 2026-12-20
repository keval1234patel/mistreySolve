using System.Collections.Generic;
using UnityEngine;

// GardenPlants makes the natural-looking plants of the back garden: lettuces, pumpkin vines, tulips, the
// climbing plant on the house, flowers in pots and window boxes, pond plants, leafy bushes and tree tops,
// grass tufts and daisies. (The strawberries are in StrawberryPlants.)
// Every plant uses its own random numbers, so changing a plant never moves anything else in the garden.
// Shapes that are used many times (leafy balls, tulips, reeds) are made once and shared, to keep the game quick.
public static class GardenPlants
{
    // ---------- Colours ----------
    static readonly Color LettuceOuter = new Color(0.25f, 0.46f, 0.12f);
    static readonly Color LettuceInner = new Color(0.42f, 0.62f, 0.2f);
    static readonly Color LettuceRib = new Color(0.66f, 0.76f, 0.45f);
    static readonly Color PumpkinLeaf = new Color(0.13f, 0.34f, 0.1f);
    static readonly Color PumpkinVein = new Color(0.36f, 0.52f, 0.24f);
    static readonly Color VineGreen = new Color(0.27f, 0.42f, 0.14f);
    static readonly Color PumpkinFlower = new Color(0.98f, 0.66f, 0.08f);
    static readonly Color TulipGreen = new Color(0.22f, 0.45f, 0.2f);
    static readonly Color IvyDark = new Color(0.14f, 0.36f, 0.12f);
    static readonly Color IvyLight = new Color(0.24f, 0.5f, 0.17f);
    static readonly Color Twig = new Color(0.36f, 0.25f, 0.15f);
    static readonly Color FlowerMiddle = new Color(0.98f, 0.8f, 0.2f);
    static readonly Color LilyPadGreen = new Color(0.22f, 0.46f, 0.17f);
    static readonly Color LilyPink = new Color(0.98f, 0.66f, 0.78f);
    static readonly Color ReedGreen = new Color(0.27f, 0.47f, 0.18f);
    static readonly Color BulrushBrown = new Color(0.35f, 0.22f, 0.12f);

    // A number between min and max
    static float Pick(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);

    // ================= Lettuce =================

    // One lettuce: rings of wavy leaves, dark and spread out at the bottom, pale and curled up in the middle
    public static void BuildLettuce(Transform parent, Vector3 position, int seed)
    {
        System.Random random = new System.Random(seed);
        PlantSculpture outer = new PlantSculpture(), inner = new PlantSculpture(), ribs = new PlantSculpture();

        float turn = Pick(random, 0f, 360f);
        AddLettuceRing(outer, ribs, random, turn, 6, 8f, 42f, 0.18f, 0.088f, 0.13f);
        AddLettuceRing(outer, ribs, random, turn + 30f, 5, 30f, 82f, 0.16f, 0.085f, 0.12f);
        AddLettuceRing(inner, ribs, random, turn + 55f, 5, 46f, 122f, 0.15f, 0.075f, 0.1f);
        AddLettuceRing(inner, null, random, turn + 10f, 4, 60f, 165f, 0.135f, 0.058f, 0.08f);

        outer.Place("Lettuce Leaves", position, LettuceOuter, parent, 0.2f);
        inner.Place("Lettuce Heart", position, LettuceInner, parent, 0.2f);
        ribs.Place("Lettuce Ribs", position, LettuceRib, parent, 0.2f);
    }

    // One ring of lettuce leaves. The leaves start at one tilt and curl up to another (degrees).
    static void AddLettuceRing(PlantSculpture leaves, PlantSculpture ribs, System.Random random, float turn, int count,
        float startTilt, float endTilt, float length, float halfWidth, float ruffle)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = turn + i * 360f / count + Pick(random, -8f, 8f);
            float size = Pick(random, 0.9f, 1.08f);
            float tilt = Pick(random, -5f, 5f);
            Vector3 start = PlantSculpture.Direction(angle) * 0.012f + Vector3.up * 0.015f;
            leaves.AddCurvedLeaf(start, angle, startTilt + tilt, endTilt + tilt, length * size, halfWidth * size, 0.62f, 0.3f, 0.3f, ruffle, 12, 11, Pick(random, 0f, 6f));
            // The thick pale rib up the middle of the leaf
            if (ribs != null)
                ribs.AddCurvedLeaf(start + Vector3.up * 0.002f, angle, startTilt + tilt, endTilt + tilt, length * size * 0.75f, 0.008f, 0.1f, 0.05f, -0.5f);
        }
    }

    // ================= Pumpkin vines =================

    // The vines of the pumpkin patch, measured from the middle of the patch (x = east, z = north).
    // Two plants grow in the soil. Their vines creep along the ground, and some end at a pumpkin.
    static readonly Vector2[][] PumpkinVines =
    {
        // The plant in the south-east: to the small pumpkin in front, along the front edge, and to the one at the back
        new[] { new Vector2(0.78f, -0.6f), new Vector2(0.35f, -0.8f), new Vector2(-0.15f, -0.88f), new Vector2(-0.45f, -1f), new Vector2(-0.69f, -1.08f) },
        new[] { new Vector2(0.78f, -0.6f), new Vector2(0.9f, -1.0f), new Vector2(0.6f, -1.32f), new Vector2(0.1f, -1.3f), new Vector2(-0.3f, -1.4f) },
        new[] { new Vector2(0.78f, -0.6f), new Vector2(0.95f, -0.15f), new Vector2(0.8f, 0.3f), new Vector2(0.95f, 0.65f), new Vector2(0.78f, 0.92f) },
        // The plant in the north-west: to the giant pumpkin, along the back edge, and down the west side
        new[] { new Vector2(-0.8f, 0.75f), new Vector2(-0.55f, 0.85f), new Vector2(-0.35f, 0.65f), new Vector2(-0.22f, 0.36f) },
        new[] { new Vector2(-0.8f, 0.75f), new Vector2(-0.6f, 1.2f), new Vector2(-0.1f, 1.3f), new Vector2(0.35f, 1.2f) },
        new[] { new Vector2(-0.8f, 0.75f), new Vector2(-1.0f, 0.4f), new Vector2(-0.9f, 0.05f), new Vector2(-1.05f, -0.25f) },
    };

    // No leaf may grow here, so every pumpkin and the sign can be seen: x, z (from the middle of the patch) and size.
    static readonly Vector3[] KeepClear =
    {
        new Vector3(-0.8f, -1.1f, 0.27f), new Vector3(-0.9f, -1.45f, 0.25f),   // the small pumpkin in front, and the view to it
        new Vector3(0.75f, 1.0f, 0.25f), new Vector3(0.62f, 0.72f, 0.22f),     // the small pumpkin at the back, and the view to it
        new Vector3(-0.1f, -0.1f, 0.62f), new Vector3(-0.35f, -0.6f, 0.25f),   // the giant pumpkin, and the view to it
        new Vector3(-0.9f, -0.65f, 0.28f),                                      // its sign
    };

    // The leaves, vines, flowers and curly tendrils of the pumpkin patch
    public static void BuildPumpkinVines(Transform parent, Vector3 middle)
    {
        const float LeafGap = 0.17f;      // a leaf about this often along the vine
        const float LeafLobes = 0.15f, LeafDroop = 0.16f;
        System.Random random = new System.Random(31);
        PlantSculpture leaves = new PlantSculpture(), veins = new PlantSculpture(), vines = new PlantSculpture();
        PlantSculpture flowers = new PlantSculpture(), flowerMiddles = new PlantSculpture();

        int leafNumber = 0;
        foreach (Vector2[] corners in PumpkinVines)
        {
            Vector3[] path = SmoothPath(corners, 8, random);
            vines.AddTube(path, 0.014f, 0.008f, 7);

            float sinceLeaf = LeafGap * 0.5f;
            for (int i = 1; i < path.Length; i++)
            {
                Vector3 along = path[i] - path[i - 1];
                sinceLeaf += along.magnitude;
                if (sinceLeaf < LeafGap) continue;
                sinceLeaf = 0f;
                leafNumber++;

                // Leaves stand on their own stalks, left and right of the vine in turn
                float side = leafNumber % 2 == 0 ? 1f : -1f;
                float outAngle = Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg + side * Pick(random, 50f, 85f);
                float size = Pick(random, 0.11f, 0.165f);
                float height = Pick(random, 0.1f, 0.21f);
                Vector3 outward = PlantSculpture.Direction(outAngle);
                Vector3 top = path[i] + outward * Pick(random, 0.06f, 0.15f) + Vector3.up * height;
                if (!IsClear(top, size * 0.75f)) continue;

                vines.AddTube(PlantSculpture.Arch(path[i], path[i] + outward * 0.02f + Vector3.up * height * 0.8f, top), 0.007f, 0.005f);
                Quaternion facing = Quaternion.Euler(Pick(random, 5f, 24f), outAngle, Pick(random, -10f, 10f));
                leaves.AddLobedLeaf(top, facing, size, LeafLobes, LeafDroop);
                veins.AddLobedVeins(top, facing, size, LeafLobes, LeafDroop, size * 0.018f);

                // Now and then a curly tendril, or a big yellow flower
                if (leafNumber % 3 == 0) vines.AddTube(Tendril(path[i], outAngle + 180f, random), 0.0035f, 0.0015f);
                if (leafNumber % 6 == 1) AddPumpkinFlower(flowers, flowerMiddles, vines, path[i] - outward * 0.05f, random);
            }
        }

        leaves.Place("Pumpkin Leaves", middle, PumpkinLeaf, parent, 0.15f);
        veins.Place("Pumpkin Leaf Veins", middle, PumpkinVein, parent, 0.15f);
        vines.Place("Pumpkin Vines", middle, VineGreen, parent, 0.15f);
        flowers.Place("Pumpkin Flowers", middle, PumpkinFlower, parent, 0.15f);
        flowerMiddles.Place("Pumpkin Flower Middles", middle, FlowerMiddle, parent, 0.15f);
    }

    // One loose pumpkin leaf lying flat (some get stuck in the wheelbarrow)
    public static void BuildLoosePumpkinLeaf(Transform parent, Vector3 position, float size)
    {
        PlantSculpture leaf = new PlantSculpture(), veins = new PlantSculpture();
        Quaternion facing = Quaternion.Euler(0f, 60f, 0f);
        leaf.AddLobedLeaf(Vector3.up * 0.015f, facing, size, 0.15f, 0.08f);
        veins.AddLobedVeins(Vector3.up * 0.015f, facing, size, 0.15f, 0.08f, size * 0.018f);
        leaf.Place("Pumpkin Leaf", position, PumpkinLeaf, parent, 0.15f);
        veins.Place("Pumpkin Leaf Veins", position, PumpkinVein, parent, 0.15f);
    }

    static bool IsClear(Vector3 spot, float size)
    {
        foreach (Vector3 clear in KeepClear)
            if (Vector2.Distance(new Vector2(spot.x, spot.z), new Vector2(clear.x, clear.y)) < clear.z + size * 0.6f) return false;
        return true;
    }

    // A big trumpet-shaped flower on a short stalk
    static void AddPumpkinFlower(PlantSculpture petals, PlantSculpture middles, PlantSculpture stalks, Vector3 bottom, System.Random random)
    {
        Vector3 top = bottom + Vector3.up * Pick(random, 0.07f, 0.1f);
        if (!IsClear(top, 0.05f)) return;
        stalks.AddTube(new[] { bottom, top }, 0.005f, 0.006f);
        for (int i = 0; i < 5; i++)
            petals.AddCurvedLeaf(top, i * 72f, 75f, 5f, 0.085f, 0.028f, 0.55f, 0f, 0.3f);
        middles.AddDome(top + Vector3.up * 0.015f, Vector3.up, 0.009f, 0.03f);
    }

    // A thin curly tendril, like a spring
    static Vector3[] Tendril(Vector3 start, float angle, System.Random random)
    {
        Vector3 outward = PlantSculpture.Direction(angle), across = PlantSculpture.Direction(angle + 90f);
        Vector3[] path = new Vector3[26];
        float turns = Pick(random, 2f, 3f);
        for (int i = 0; i < path.Length; i++)
        {
            float t = i / (float)(path.Length - 1);
            float curl = t * turns * Mathf.PI * 2f;
            path[i] = start + outward * t * 0.15f + Vector3.up * (0.02f + t * 0.05f + Mathf.Sin(curl) * 0.016f * t) + across * (Mathf.Cos(curl) - 1f) * 0.016f * t;
        }
        return path;
    }

    // A smooth, slightly wobbly path over the soil through the corner points
    static Vector3[] SmoothPath(Vector2[] corners, int steps, System.Random random)
    {
        List<Vector3> path = new List<Vector3>();
        for (int i = 0; i < corners.Length - 1; i++)
        {
            Vector2 before = corners[Mathf.Max(i - 1, 0)], a = corners[i], b = corners[i + 1], after = corners[Mathf.Min(i + 2, corners.Length - 1)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps;
                Vector2 p = 0.5f * (2f * a + (b - before) * t + (2f * before - 5f * a + 4f * b - after) * t * t + (3f * a - before - 3f * b + after) * t * t * t);
                path.Add(new Vector3(p.x, 0.012f + Pick(random, 0f, 0.008f), p.y));
            }
        }
        Vector2 last = corners[corners.Length - 1];
        path.Add(new Vector3(last.x, 0.03f, last.y));
        return path.ToArray();
    }

    // ================= Tulips =================

    const int TulipKinds = 3; // three slightly different tulips, used in turn
    const float TulipFlowerHeight = 0.335f;
    static readonly Mesh[] tulipStems = new Mesh[TulipKinds], tulipCups = new Mesh[TulipKinds];

    // A tulip's stem with long curved leaves, and its cup of six petals. The tulip stands at its parent's origin.
    public static void BuildTulip(Transform tulip, int number, Color flowerColor)
    {
        int kind = number % TulipKinds;
        if (tulipStems[kind] == null || tulipCups[kind] == null) MakeTulipMeshes(kind);
        Shapes.MeshPart("Stem", tulipStems[kind], Vector3.zero, TulipGreen, tulip, 0.25f);
        Shapes.MeshPart("Petal", tulipCups[kind], new Vector3(0f, TulipFlowerHeight, 0f), flowerColor, tulip, 0.35f);
    }

    static void MakeTulipMeshes(int kind)
    {
        System.Random random = new System.Random(50 + kind);
        PlantSculpture green = new PlantSculpture(), cup = new PlantSculpture();
        green.AddTube(PlantSculpture.Arch(Vector3.zero, new Vector3(0.018f, 0.18f, 0.008f), new Vector3(0f, TulipFlowerHeight + 0.004f, 0f)), 0.0065f, 0.005f, 7);
        for (int i = 0; i < 3; i++)
            green.AddCurvedLeaf(Vector3.zero, i * 125f + Pick(random, -20f, 20f), Pick(random, 80f, 86f), Pick(random, 15f, 50f),
                Pick(random, 0.2f, 0.28f), Pick(random, 0.019f, 0.025f), 0.42f, 0f, 0.7f, 0.1f, 10, 5, i);
        AddTulipCup(cup, Vector3.zero, 1f, Pick(random, 94f, 104f));
        tulipStems[kind] = green.ToMesh("Tulip Stem");
        tulipCups[kind] = cup.ToMesh("Tulip Cup");
    }

    // Six petals in two rings, forming a cup. endTilt = how far the tips lean in (90 = straight up)
    public static void AddTulipCup(PlantSculpture petals, Vector3 bottom, float size, float endTilt)
    {
        for (int i = 0; i < 6; i++)
        {
            bool outside = i % 2 == 0;
            petals.AddCurvedLeaf(bottom, i * 60f, outside ? 12f : 22f, endTilt, (outside ? 0.088f : 0.09f) * size, 0.026f * size, 0.5f, 0.12f, 0.45f, 0f, 9, 5);
        }
    }

    // ================= Climbing plant, pots and window boxes =================

    // An ivy growing up the house wall: thin brown stems with many pointed leaves. The wall faces north (+Z).
    public static void BuildClimber(Transform parent, Vector3 foot, float height, float halfWidth)
    {
        System.Random random = new System.Random(64);
        PlantSculpture stems = new PlantSculpture(), dark = new PlantSculpture(), light = new PlantSculpture();

        const int Stems = 5, Steps = 22;
        for (int s = 0; s < Stems; s++)
        {
            float reach = height * Pick(random, 0.72f, 1f);
            float lean = (s - (Stems - 1) / 2f) / ((Stems - 1) / 2f) * halfWidth * 0.7f;
            float wobble = Pick(random, 0f, 6f);
            Vector3[] path = new Vector3[Steps];
            for (int i = 0; i < Steps; i++)
            {
                float t = i / (float)(Steps - 1);
                path[i] = new Vector3(lean * Mathf.Sqrt(t) + Mathf.Sin(t * 8f + wobble) * 0.06f * t + s * 0.012f, t * reach, 0.015f);

                // Three leaves at every step, fewer near the top
                int leaves = i == 0 ? 0 : t > 0.85f ? 1 : 3;
                for (int n = 0; n < leaves; n++)
                {
                    Vector3 spot = path[i] + new Vector3(Pick(random, -0.13f, 0.13f), Pick(random, -0.07f, 0.07f), Pick(random, 0.02f, 0.07f));
                    float size = Pick(random, 0.05f, 0.08f) * (1.1f - t * 0.35f);
                    Vector3 tip = new Vector3(Pick(random, -0.9f, 0.9f), -1f, 0.25f);                       // leaves hang down...
                    Vector3 face = new Vector3(Pick(random, -0.35f, 0.35f), Pick(random, 0.1f, 0.6f), 1f);  // ...and look out from the wall
                    (random.Next(3) == 0 ? light : dark).AddLobedLeaf(spot, Facing(tip, face), size, 0.2f, 0.12f, 20, false);
                }
            }
            stems.AddTube(path, 0.011f, 0.004f);
        }

        stems.Place("Climbing Stems", foot, Twig, parent, 0.05f);
        dark.Place("Climbing Leaves", foot, IvyDark, parent, 0.25f);
        light.Place("Climbing Leaves", foot, IvyLight, parent, 0.25f);
    }

    // A round clump of leaves with flowers on top, for pots and window boxes. halfSize = half its size each way.
    // "name" is the name of the leaves ("Pot Leaves" sway in the breeze; the flowers move with them).
    public static void BuildFlowerClump(string name, Transform parent, Vector3 middle, Vector3 halfSize, int leafCount, float leafSize,
        int flowerCount, float flowerSize, Color flowerColor, int seed)
    {
        System.Random random = new System.Random(seed);
        PlantSculpture dark = new PlantSculpture(), light = new PlantSculpture(), petals = new PlantSculpture(), middles = new PlantSculpture();

        for (int i = 0; i < leafCount; i++)
        {
            Vector3 outward = DomePoint(i, leafCount, -0.25f, random);
            Vector3 spot = Vector3.Scale(outward, halfSize) * Pick(random, 0.82f, 1f);
            Vector3 face = outward + Vector3.up * 0.5f + RandomPoint(random) * 0.45f;
            Vector3 tip = outward + Vector3.down * 0.7f + RandomPoint(random) * 0.6f;
            (i % 3 == 0 ? light : dark).AddLobedLeaf(spot, Facing(tip, face), leafSize * Pick(random, 0.8f, 1.2f), 0.08f, 0.15f, 15);
        }
        for (int i = 0; i < flowerCount; i++)
        {
            Vector3 outward = DomePoint(i, flowerCount, 0.05f, random);
            Vector3 up = (outward + Vector3.up * 0.4f + RandomPoint(random) * 0.2f).normalized;
            Vector3 spot = Vector3.Scale(outward, halfSize) + up * leafSize * 0.3f;
            PlantSculpture.AddFlower(petals, middles, spot, up, 5, flowerSize, flowerSize * 0.52f);
        }

        Transform leaves = dark.Place(name, middle, IvyDark, parent, 0.2f).transform;
        light.Place("Flower Leaves", Vector3.zero, IvyLight, leaves, 0.2f);
        petals.Place("Flower Petals", Vector3.zero, flowerColor, leaves, 0.15f);
        middles.Place("Flower Middles", Vector3.zero, FlowerMiddle, leaves, 0.15f);
        // A dark inside, so you can't look through the gaps between the leaves
        Color shade = IvyDark * 0.55f;
        shade.a = 1f;
        Shapes.Part(PrimitiveType.Sphere, "Flower Shade", Vector3.zero, halfSize * 1.35f, shade, leaves, false, 0f);
    }

    // The turn of a leaf whose tip points towards "tip" and whose top side looks towards "face"
    static Quaternion Facing(Vector3 tip, Vector3 face) => Quaternion.LookRotation(Vector3.ProjectOnPlane(tip, face), face);

    // Points spread evenly over a ball, from the top down to the height "lowest" (-1 = the whole ball)
    static Vector3 DomePoint(int number, int count, float lowest, System.Random random)
    {
        float y = Mathf.Lerp(1f, lowest, (number + 0.5f) / count);
        float angle = number * 137.5f + Pick(random, -15f, 15f);
        return PlantSculpture.Direction(angle) * Mathf.Sqrt(1f - y * y) + Vector3.up * y;
    }

    static Vector3 RandomPoint(System.Random random) => new Vector3(Pick(random, -1f, 1f), Pick(random, -1f, 1f), Pick(random, -1f, 1f));

    // ================= Pond plants =================

    // A lily pad floating on the water
    public static void BuildLilyPad(Transform parent, Vector3 position, float radius, float turn)
    {
        PlantSculpture pad = new PlantSculpture();
        pad.AddLilyPad(Vector3.zero, radius, turn);
        pad.Place("Lily Pad", position, LilyPadGreen, parent, 0.45f);
    }

    // A pink water lily: three rings of pointed petals round a yellow middle
    public static void BuildWaterLily(Transform parent, Vector3 position)
    {
        PlantSculpture petals = new PlantSculpture(), middle = new PlantSculpture();
        int[] counts = { 9, 8, 6 };
        float[] startTilts = { 10f, 35f, 60f }, endTilts = { 35f, 62f, 80f }, lengths = { 0.085f, 0.075f, 0.058f };
        for (int ring = 0; ring < counts.Length; ring++)
            for (int i = 0; i < counts[ring]; i++)
                petals.AddCurvedLeaf(Vector3.zero, i * 360f / counts[ring] + ring * 17f, startTilts[ring], endTilts[ring], lengths[ring], 0.017f, 0.5f, 0f, 0.5f);
        middle.AddDome(Vector3.up * 0.004f, Vector3.up, 0.016f, 0.024f);
        petals.Place("Water Lily", position, LilyPink, parent, 0.3f);
        middle.Place("Water Lily Middle", position, FlowerMiddle, parent, 0.2f);
    }

    static Mesh reedMesh;

    // One long reed leaf, bending at the top. It grows from "position", so it sways from the bottom.
    public static void BuildReed(Transform parent, Vector3 position, float height, Vector3 tilt)
    {
        if (reedMesh == null)
        {
            PlantSculpture blade = new PlantSculpture();
            blade.AddCurvedLeaf(Vector3.zero, 0f, 89f, 62f, 1f, 0.013f, 0.35f, 0f, 0.6f, 0f, 9, 3);
            reedMesh = blade.ToMesh("Reed");
        }
        GameObject reed = Shapes.MeshPart("Reed", reedMesh, position, ReedGreen, parent, 0.2f);
        reed.transform.localScale = new Vector3(1f, height, height);
        reed.transform.localRotation = Quaternion.Euler(tilt);
    }

    // One bulrush: a long stem with a brown, velvety head and a thin tip
    public static void BuildBulrush(Transform parent, Vector3 position, float height)
    {
        PlantSculpture stem = new PlantSculpture(), head = new PlantSculpture();
        stem.AddTube(new[] { Vector3.zero, Vector3.up * height * 0.5f, Vector3.up * (height + 0.09f) }, 0.006f, 0.002f);
        head.AddTurned(Vector3.up * (height - 0.14f), Vector3.up, new[] { 0f, 0.006f, 0.02f, 0.15f, 0.165f, 0.172f }, new[] { 0.002f, 0.012f, 0.018f, 0.018f, 0.012f, 0.002f });
        Transform bulrush = stem.Place("Bulrush", position, ReedGreen, parent, 0.2f).transform;
        head.Place("Bulrush Head", Vector3.zero, BulrushBrown, bulrush, 0.05f);
    }

    // ================= Bushes and trees =================

    static Mesh bushBall, treeBall, farTreeBall;

    // One ball of leaves, 1 metre wide (scale it to the size you need). It has many real leaves on a darker inside.
    public static Mesh BushBall => bushBall != null ? bushBall : bushBall = MakeLeafyBall(330, 0.17f, 1);
    public static Mesh TreeBall => treeBall != null ? treeBall : treeBall = MakeLeafyBall(420, 0.15f, 2);
    // For trees far away, with fewer and bigger leaves
    public static Mesh FarTreeBall => farTreeBall != null ? farTreeBall : farTreeBall = MakeLeafyBall(170, 0.22f, 3);

    // Put a ball of leaves somewhere
    public static void BuildLeafyBall(string name, Mesh ball, Transform parent, Vector3 position, Vector3 scale, Color color, float turn)
    {
        GameObject leaves = Shapes.MeshPart(name, ball, position, color, parent, 0.1f);
        leaves.transform.localScale = scale;
        leaves.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
    }

    static Mesh MakeLeafyBall(int leafCount, float leafLength, int seed)
    {
        const float InsideRadius = 0.41f;
        System.Random random = new System.Random(seed);
        List<Vector3> points = new List<Vector3>(), normals = new List<Vector3>();
        List<int> triangles = new List<int>();

        // The inside: a simple ball. Its normals lean down, so it is darker than the leaves on it (like shade).
        const int Across = 12, Rows = 8;
        for (int r = 0; r <= Rows; r++)
            for (int a = 0; a <= Across; a++)
            {
                float up = Mathf.PI * (r / (float)Rows - 0.5f);
                Vector3 outward = PlantSculpture.Direction(a * 360f / Across) * Mathf.Cos(up) + Vector3.up * Mathf.Sin(up);
                points.Add(outward * InsideRadius);
                normals.Add((outward * 0.6f + Vector3.down).normalized);
            }
        for (int r = 0; r < Rows; r++)
            for (int a = 0; a < Across; a++)
            {
                int p = r * (Across + 1) + a, above = p + Across + 1;
                triangles.AddRange(new[] { p, p + 1, above, p + 1, above + 1, above });
            }

        // The leaves: each a small folded diamond, lying loosely over the ball like roof tiles, tip a little outwards
        for (int i = 0; i < leafCount; i++)
        {
            Vector3 outward = DomePoint(i, leafCount, -1f, random);
            Vector3 tip = Vector3.ProjectOnPlane(RandomPoint(random) + Vector3.down * 0.4f, outward).normalized * 0.85f + outward * Pick(random, 0.25f, 0.6f);
            tip.Normalize();
            Vector3 side = Vector3.Cross(outward, tip).normalized;
            float length = leafLength * Pick(random, 0.75f, 1.2f), half = length * 0.3f;
            Vector3 start = outward * (InsideRadius - 0.005f);
            Vector3 face = Vector3.Cross(tip, side).normalized;
            Vector3 softNormal = (outward + face * 0.7f).normalized;

            int first = points.Count;
            points.Add(start);
            points.Add(start + tip * length * 0.45f - side * half + face * half * 0.35f);
            points.Add(start + tip * length);
            points.Add(start + tip * length * 0.45f + side * half + face * half * 0.35f);
            // The two halves catch the light a little differently, which shows the fold
            normals.Add(softNormal);
            normals.Add((softNormal + side * 0.35f).normalized);
            normals.Add(softNormal);
            normals.Add((softNormal - side * 0.35f).normalized);
            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }

        Mesh mesh = new Mesh { name = "Leafy Ball" };
        mesh.SetVertices(points);
        mesh.SetNormals(normals);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    static Mesh treeWood;

    // A tree's trunk, wider at the roots, with branches that reach up into the leaves
    public static void BuildTreeWood(Transform tree, Color bark)
    {
        if (treeWood == null)
        {
            PlantSculpture wood = new PlantSculpture();
            wood.AddTurned(Vector3.zero, Vector3.up, new[] { 0f, 0.08f, 0.22f, 0.5f, 1.1f, 1.9f, 2.6f, 3.4f }, new[] { 0.36f, 0.29f, 0.235f, 0.205f, 0.185f, 0.17f, 0.15f, 0.07f });
            for (int i = 0; i < 6; i++) // roots
            {
                Vector3 outward = PlantSculpture.Direction(i * 60f + 15f);
                wood.AddTube(PlantSculpture.Arch(outward * 0.12f + Vector3.up * 0.3f, outward * 0.26f + Vector3.up * 0.05f, PlantSculpture.Direction(i * 60f + 5f) * 0.52f - Vector3.up * 0.02f), 0.1f, 0.03f, 8);
            }
            for (int i = 0; i < 6; i++) // branches
            {
                Vector3 outward = PlantSculpture.Direction(i * 60f + 20f);
                float low = 2f + i % 3 * 0.25f;
                wood.AddTube(PlantSculpture.Arch(Vector3.up * low, outward * 0.45f + Vector3.up * (low + 0.45f), outward * 1.05f + Vector3.up * (low + 1.5f)), 0.085f, 0.035f, 8);
            }
            treeWood = wood.ToMesh("Tree Wood");
        }
        Shapes.MeshPart("Tree Wood", treeWood, Vector3.zero, bark, tree, 0.05f);
    }

    // A birch's slim white trunk with a few thin branches and dark marks
    public static void BuildBirchWood(Transform tree, Color white, Color marks)
    {
        System.Random random = new System.Random(9);
        PlantSculpture wood = new PlantSculpture();
        wood.AddTurned(Vector3.zero, Vector3.up, new[] { 0f, 0.1f, 0.4f, 2f, 3.4f, 4.6f }, new[] { 0.135f, 0.11f, 0.095f, 0.08f, 0.06f, 0.025f });
        for (int i = 0; i < 6; i++)
        {
            Vector3 outward = PlantSculpture.Direction(i * 137f);
            float low = 2.4f + i * 0.25f;
            wood.AddTube(PlantSculpture.Arch(Vector3.up * low, outward * 0.25f + Vector3.up * (low + 0.35f), outward * 0.65f + Vector3.up * (low + 0.9f)), 0.03f, 0.012f, 6);
        }
        wood.Place("Birch Wood", Vector3.zero, white, tree, 0.15f);

        for (int i = 0; i < 16; i++)
        {
            float y = 0.2f + i * 0.19f;
            float radius = Mathf.Lerp(0.1f, 0.066f, y / 3.4f);
            float angle = i * 137.5f;
            Vector3 size = new Vector3(Pick(random, 0.07f, 0.12f), Pick(random, 0.014f, 0.03f), 0.035f);
            Shapes.Part(PrimitiveType.Sphere, "Birch Mark", PlantSculpture.Direction(angle) * radius * 0.86f + Vector3.up * y, size, marks, new Vector3(0f, angle, 0f), tree, false, 0.05f);
        }
    }

    // ================= Lawn =================

    // Add one tuft of long grass to the shared grass shapes (all the garden's tufts are joined together)
    public static void AddGrassTuft(PlantSculpture dark, PlantSculpture light, Vector3 position, System.Random random)
    {
        for (int i = 0; i < 9; i++)
        {
            Vector3 bottom = position + new Vector3(Pick(random, -0.035f, 0.035f), 0f, Pick(random, -0.035f, 0.035f));
            (i % 3 == 0 ? light : dark).AddBlade(bottom, Pick(random, 0f, 360f), Pick(random, 0.07f, 0.15f), Pick(random, 0.004f, 0.0065f), Pick(random, 0.02f, 0.07f));
        }
    }

    // Add one little daisy to the shared daisy shapes: a short stalk, white petals and a yellow middle
    public static void AddDaisy(PlantSculpture green, PlantSculpture petals, PlantSculpture middles, Vector3 position, System.Random random)
    {
        Vector3 up = new Vector3(Pick(random, -0.25f, 0.25f), 1f, Pick(random, -0.25f, 0.25f)).normalized;
        Vector3 top = position + up * Pick(random, 0.03f, 0.045f);
        green.AddTube(new[] { position, top }, 0.002f, 0.002f);
        for (int i = 0; i < 4; i++)
            green.AddCurvedLeaf(position, i * 90f + Pick(random, -20f, 20f), 25f, 5f, 0.032f, 0.007f, 0.7f, 0.3f, 0.2f, 0f, 4);
        PlantSculpture.AddFlower(petals, middles, top, up, 10, 0.025f, 0.0055f);
    }
}
