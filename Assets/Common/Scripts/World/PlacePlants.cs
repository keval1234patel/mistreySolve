using System.Collections.Generic;
using UnityEngine;

// PlacePlants makes the natural-looking plants that are used all over the game: shady trees, trees far away,
// palm trees, plants in pots, flowers in vases, flower beds, hedges, grass, tomato plants and salad.
// (The plants that grow only in the back garden are in GardenPlants.)
// Every plant uses its own random numbers, so changing a plant never moves anything else in a place.
// Shapes that are used many times are made once and shared, to keep the game quick on a phone.
public static class PlacePlants
{
    // ---------- Colours ----------
    static readonly Color StemGreen = new Color(0.24f, 0.44f, 0.17f);
    static readonly Color FlowerMiddle = new Color(0.98f, 0.8f, 0.2f);
    static readonly Color PalmBark = new Color(0.5f, 0.4f, 0.29f);
    static readonly Color PalmGreen = new Color(0.2f, 0.44f, 0.15f);
    static readonly Color TomatoGreen = new Color(0.2f, 0.46f, 0.17f);
    static readonly Color SaladGreen = new Color(0.36f, 0.62f, 0.2f);
    static readonly Color SaladHeart = new Color(0.58f, 0.76f, 0.34f);

    // A number between min and max
    static float Pick(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);

    // A colour made lighter or darker
    static Color Shade(Color color, float amount)
    {
        Color c = color * amount;
        c.a = 1f;
        return c;
    }

    // ================= Trees =================

    // A natural trunk with roots and branches, "height" metres to where the branches end (the trunk of a tree
    // in the garden is 3.4 m). width = how thick it is (1 = as in the garden).
    public static void BuildTrunk(Transform parent, Vector3 foot, float height, float width, Color bark, float turn)
    {
        const float GardenTrunkHeight = 3.4f;
        Transform holder = new GameObject("Tree Wood").transform;
        holder.SetParent(parent, false);
        holder.localPosition = foot;
        holder.localRotation = Quaternion.Euler(0f, turn, 0f);
        holder.localScale = new Vector3(width, height / GardenTrunkHeight, width);
        GardenPlants.BuildTreeWood(holder, bark);
    }

    static Mesh treeCrown;

    // The whole leafy top of a tree that stands far away, as one shape: 1 metre wide and 1 metre tall
    static Mesh TreeCrown
    {
        get
        {
            if (treeCrown != null) return treeCrown;
            // Where each ball of leaves is in the crown (x, y, z) and how big it is (w)
            Vector4[] balls =
            {
                new Vector4(0f, 0.05f, 0f, 0.6f), new Vector4(0.24f, -0.14f, 0.12f, 0.44f), new Vector4(-0.23f, -0.12f, 0.13f, 0.43f),
                new Vector4(0.03f, -0.16f, -0.26f, 0.43f), new Vector4(0.02f, -0.05f, 0.28f, 0.4f), new Vector4(-0.2f, 0.08f, -0.17f, 0.42f),
                new Vector4(0.2f, 0.12f, -0.14f, 0.42f), new Vector4(-0.1f, 0.26f, 0.07f, 0.42f), new Vector4(0.13f, 0.24f, 0.08f, 0.38f),
            };
            CombineInstance[] parts = new CombineInstance[balls.Length];
            for (int i = 0; i < balls.Length; i++)
                parts[i] = new CombineInstance
                {
                    mesh = GardenPlants.FarTreeBall,
                    transform = Matrix4x4.TRS(balls[i], Quaternion.Euler(0f, i * 75f, 0f), Vector3.one * balls[i].w),
                };
            treeCrown = new Mesh { name = "Tree Crown" };
            treeCrown.CombineMeshes(parts, true, true);
            return treeCrown;
        }
    }

    // The leafy top of a tree that stands far away. middle = the middle of its leaves, size = how big they are
    public static void BuildFarCrown(Transform parent, Vector3 middle, Vector3 size, Color leaf, float turn)
    {
        leaf.a = 1f;
        GardenPlants.BuildLeafyBall("Tree Leaves", TreeCrown, parent, middle, size, leaf, turn);
    }

    // An acacia: a trunk that forks into branches, each holding a flat roof of leaves. tops = the middle of every roof
    public static void BuildAcacia(Transform parent, Vector3 foot, Vector3[] tops, Vector3 topSize, Color bark, Color leaf)
    {
        PlantSculpture wood = new PlantSculpture();
        float fork = tops[0].y * 0.5f;
        wood.AddTurned(Vector3.zero, Vector3.up, new[] { 0f, 0.1f, 0.4f, fork, fork + 0.12f }, new[] { 0.24f, 0.17f, 0.13f, 0.11f, 0.03f });
        for (int i = 0; i < tops.Length; i++)
        {
            Vector3 top = tops[i];
            Vector3 pull = new Vector3(top.x * 0.25f, Mathf.Lerp(fork, top.y, 0.55f), top.z * 0.25f);
            wood.AddTube(PlantSculpture.Arch(Vector3.up * (fork - 0.1f), pull, top), 0.085f, 0.03f, 8);
            // Thinner branches that spread out under the leaves
            for (int b = 0; b < 4; b++)
            {
                Vector3 outward = PlantSculpture.Direction(b * 90f + i * 40f);
                Vector3 start = Vector3.Lerp(pull, top, 0.55f);
                wood.AddTube(PlantSculpture.Arch(start, start + Vector3.up * 0.2f + outward * 0.15f, top + outward * topSize.x * 0.28f), 0.03f, 0.012f, 6);
            }
            GardenPlants.BuildLeafyBall("Acacia Leaves", GardenPlants.TreeBall, parent, foot + top, topSize, Shade(leaf, 0.92f + i * 0.08f), i * 75f);
        }
        wood.Place("Acacia Trunk", foot, bark, parent, 0.05f);
    }

    // ================= Palm trees =================

    static Mesh palmFrond;

    // A palm's trunk through the points of "path": rough rings, and a wide foot
    public static void BuildPalmTrunk(Transform palm, Vector3[] path, float footRadius, float topRadius)
    {
        PlantSculpture light = new PlantSculpture(), dark = new PlantSculpture();
        for (int i = 0; i < path.Length - 1; i++)
        {
            float t = i / (float)(path.Length - 1);
            float radius = Mathf.Lerp(footRadius, topRadius, t) * (1f + 0.7f * Mathf.Exp(-t * 14f)); // wider at the foot
            Vector3 along = path[i + 1] - path[i];
            float length = along.magnitude;
            // Every ring is an old leaf scar: a little wider at its top
            (i % 2 == 0 ? light : dark).AddTurned(path[i], along / length, new[] { 0f, length * 0.75f, length * 1.02f }, new[] { radius * 0.93f, radius * 1.06f, radius * 0.9f });
        }
        light.Place("Palm Trunk", Vector3.zero, PalmBark, palm, 0.05f);
        dark.Place("Palm Trunk", Vector3.zero, Shade(PalmBark, 0.82f), palm, 0.05f);
    }

    // One feathery palm leaf: it arches out from its parent along +Z, with many thin leaflets on both sides
    public static void BuildPalmFrond(Transform frond, int number)
    {
        if (palmFrond == null)
        {
            const int Pairs = 24;
            PlantSculpture shape = new PlantSculpture();
            Vector3[] rib = PlantSculpture.Arch(Vector3.zero, new Vector3(0f, 0.75f, 1.05f), new Vector3(0f, -0.55f, 2.15f));
            shape.AddTube(rib, 0.022f, 0.005f, 5);
            for (int i = 0; i < Pairs; i++)
            {
                float t = 0.12f + 0.86f * i / (Pairs - 1f);
                float at = t * (rib.Length - 1);
                int before = Mathf.Min((int)at, rib.Length - 2);
                Vector3 spot = Vector3.Lerp(rib[before], rib[before + 1], at - before);
                float length = 0.62f * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.16f + t * 0.76f)), 0.7f);
                float steep = Mathf.Atan2(rib[before].y - rib[before + 1].y, rib[before + 1].z - rib[before].z) * Mathf.Rad2Deg;
                for (int side = -1; side <= 1; side += 2)
                    shape.AddCurvedLeaf(spot, side * Mathf.Lerp(72f, 28f, t), 6f - steep * 0.35f, -62f, length, 0.024f, 0.35f, 0f, 0.4f, 0f, 4, 3);
            }
            palmFrond = shape.ToMesh("Palm Leaf");
        }
        GameObject leaf = Shapes.MeshPart("Palm Leaf", palmFrond, Vector3.zero, Shade(PalmGreen, 0.88f + number % 3 * 0.14f), frond, 0.25f);
        // Upper leaves stand up more, lower ones hang down
        leaf.transform.localRotation = Quaternion.Euler(number % 3 == 0 ? -24f : number % 3 == 1 ? 0f : 22f, 0f, 0f);
        leaf.transform.localScale = Vector3.one * (number % 3 == 0 ? 0.9f : 1f);
    }

    // ================= Plants in pots =================

    // A leafy house plant: long pointed leaves that stand up in the middle and arch over at the outside.
    // soil = where it grows, height and spread = how tall it is and how far it reaches from the middle.
    public static void BuildLeafyPlant(string name, Transform parent, Vector3 soil, float height, float spread, int leafCount, float halfWidth, Color color, int seed)
    {
        System.Random random = new System.Random(seed);
        PlantSculpture dark = new PlantSculpture(), light = new PlantSculpture();
        for (int i = 0; i < leafCount; i++)
        {
            float outside = (i + 0.5f) / leafCount;                 // 0 = the middle leaf, 1 = an outside one
            float angle = i * 137.5f + Pick(random, -12f, 12f);
            float length = Mathf.Lerp(height * 1.02f, Mathf.Sqrt(spread * spread + height * height * 0.16f) * 1.12f, outside) * Pick(random, 0.9f, 1.05f);
            float startTilt = Mathf.Lerp(88f, 72f, outside), endTilt = Mathf.Lerp(68f, -42f, outside) + Pick(random, -8f, 8f);
            Vector3 start = PlantSculpture.Direction(angle) * spread * 0.1f * outside;
            (i % 3 == 0 ? light : dark).AddCurvedLeaf(start, angle, startTilt, endTilt, length, halfWidth * Pick(random, 0.85f, 1.1f), 0.5f, 0f, 0.35f, 0f, 9, 3);
        }
        Transform plant = dark.Place(name, soil, color, parent, 0.3f).transform;
        light.Place("Plant Leaves", Vector3.zero, Shade(color, 1.3f), plant, 0.3f);
    }

    // A tall house plant (a rubber plant): a few stems with big oval leaves all the way up
    public static void BuildTallLeafPlant(string name, Transform parent, Vector3 soil, float height, float spread, Color color, int seed)
    {
        const int Stems = 3, LeavesPerStem = 13;
        System.Random random = new System.Random(seed);
        PlantSculpture stems = new PlantSculpture(), dark = new PlantSculpture(), light = new PlantSculpture();
        for (int s = 0; s < Stems; s++)
        {
            float reach = height * (1f - s * 0.16f);
            Vector3 lean = PlantSculpture.Direction(s * 120f + 30f) * spread * 0.28f;
            Vector3[] path = PlantSculpture.Arch(lean * 0.3f, lean + Vector3.up * reach * 0.5f, lean * 0.8f + Vector3.up * reach * 0.93f);
            stems.AddTube(path, 0.011f, 0.005f, 6);
            for (int i = 0; i < LeavesPerStem; i++)
            {
                float t = 0.12f + 0.88f * i / (LeavesPerStem - 1f);
                Vector3 spot = path[Mathf.Min((int)(t * (path.Length - 1)), path.Length - 1)];
                float angle = i * 137.5f + s * 50f;
                float tilt = Mathf.Lerp(18f, 72f, t * t) + Pick(random, -8f, 8f);
                (i % 3 == 0 ? light : dark).AddCurvedLeaf(spot, angle, tilt, tilt - 48f, spread * Pick(random, 0.72f, 0.9f), spread * 0.24f, 0.45f, 0f, 0.25f, 0f, 8, 5);
            }
        }
        Transform plant = dark.Place(name, soil, color, parent, 0.45f).transform;
        light.Place("Plant Leaves", Vector3.zero, Shade(color, 1.3f), plant, 0.45f);
        stems.Place("Plant Stems", Vector3.zero, StemGreen, plant, 0.2f);
    }

    // Fresh mint: short stems with pairs of toothed leaves
    public static void BuildMint(Transform parent, Vector3 soil, float height, float spread, Color color, int seed)
    {
        System.Random random = new System.Random(seed);
        PlantSculpture leaves = new PlantSculpture(), stems = new PlantSculpture();
        const int Stems = 7, Pairs = 3;
        for (int s = 0; s < Stems; s++)
        {
            Vector3 outward = PlantSculpture.Direction(s * 137.5f) * spread * 0.55f * Mathf.Sqrt(s / (float)Stems);
            Vector3 top = outward + Vector3.up * height * Pick(random, 0.75f, 1f);
            stems.AddTube(new[] { outward * 0.5f, top }, height * 0.02f, height * 0.015f);
            for (int p = 0; p < Pairs; p++)
            {
                Vector3 spot = Vector3.Lerp(outward * 0.5f, top, 0.4f + 0.6f * p / (Pairs - 1f));
                for (int side = 0; side < 2; side++)
                {
                    Quaternion facing = Quaternion.Euler(0f, s * 50f + p * 90f + side * 180f, 0f) * Quaternion.Euler(p == Pairs - 1 ? -38f : -12f, 0f, 0f);
                    leaves.AddLeaflet(spot, facing, spread * 0.5f, spread * 0.17f);
                }
            }
        }
        leaves.Place("Mint Leaves", soil, color, parent, 0.3f);
        stems.Place("Mint Stems", soil, StemGreen, parent, 0.2f);
    }

    // A few loose toothed mint leaves lying flat (in a drink)
    public static void BuildLooseMint(Transform parent, float y, float spread, int count, Color color)
    {
        PlantSculpture leaves = new PlantSculpture();
        for (int i = 0; i < count; i++)
            leaves.AddLeaflet(PlantSculpture.Direction(i * 360f / count + 90f) * spread * 0.35f + Vector3.up * y, Quaternion.Euler(0f, i * 360f / count + 60f, 0f), spread * 0.65f, spread * 0.24f);
        leaves.Place("Mint Leaves", Vector3.zero, color, parent, 0.4f);
    }

    // ================= Cut flowers =================

    // One open flower with two rings of petals, at its parent's origin, looking along "up". Returns its petals
    // (so a puzzle can change their colour).
    public static Renderer BuildBloom(string name, Transform parent, Vector3 position, Vector3 up, float radius, Color color)
    {
        PlantSculpture petals = new PlantSculpture(), middle = new PlantSculpture();
        Quaternion frame = Quaternion.FromToRotation(Vector3.up, up);
        for (int i = 0; i < 9; i++)
            petals.AddPetal(Vector3.zero, frame * Quaternion.Euler(-14f, i * 40f, 0f), radius, radius * 0.3f, false);
        for (int i = 0; i < 7; i++)
            petals.AddPetal(up * radius * 0.06f, frame * Quaternion.Euler(-40f, i * 360f / 7f + 15f, 0f), radius * 0.7f, radius * 0.24f, false);
        middle.AddDome(up * radius * 0.12f, up, radius * 0.3f, radius * 0.26f);
        GameObject flower = petals.Place(name, position, color, parent, 0.2f);
        middle.Place("Flower Middle", Vector3.zero, FlowerMiddle, flower.transform, 0.1f);
        return flower.GetComponent<Renderer>();
    }

    // A cut flower: a bent green stem with two leaves from "bottom" to "top", and the flower on its end
    public static Renderer BuildCutFlower(string name, Transform parent, Vector3 bottom, Vector3 top, Vector3 facing, float radius, Color color, int number)
    {
        PlantSculpture green = new PlantSculpture();
        Vector3 along = top - bottom;
        float length = along.magnitude;
        green.AddTube(PlantSculpture.Arch(bottom, bottom + along * 0.6f, top), length * 0.016f + 0.0012f, length * 0.012f + 0.001f, 6);
        // The leaves lie along the stem, so they also look right on a flower that lies on the floor
        Quaternion turn = Quaternion.LookRotation(along, Mathf.Abs(along.normalized.y) > 0.9f ? Vector3.forward : Vector3.up);
        for (int i = 0; i < 2; i++)
            green.AddPetal(bottom + along * (0.45f + i * 0.2f), turn * Quaternion.Euler(0f, (i * 2 - 1) * 32f + number * 5f, 0f), length * 0.34f, length * 0.06f, false);
        green.Place("Flower Stem", Vector3.zero, StemGreen, parent, 0.2f);
        return BuildBloom(name, parent, top, facing.normalized, radius, color);
    }

    // ================= Flower beds =================

    // Flowers growing at the given spots (on the soil), each on a little rosette of leaves.
    // colors = the colour of every flower. All flowers of one colour are one shape.
    public static void BuildBedFlowers(Transform parent, List<Vector3> spots, List<Color> colors, float height, float flowerRadius, int seed)
    {
        System.Random random = new System.Random(seed);
        PlantSculpture green = new PlantSculpture(), middles = new PlantSculpture();
        Dictionary<Color, PlantSculpture> petals = new Dictionary<Color, PlantSculpture>();
        for (int i = 0; i < spots.Count; i++)
        {
            if (!petals.ContainsKey(colors[i])) petals[colors[i]] = new PlantSculpture();
            for (int l = 0; l < 7; l++)
                green.AddCurvedLeaf(spots[i], l * 51f + Pick(random, -15f, 15f), Pick(random, 40f, 66f), Pick(random, -15f, 10f), height * Pick(random, 0.6f, 0.85f), height * 0.13f, 0.5f, 0f, 0.3f, 0f, 6, 3);
            for (int f = 0; f < 2; f++) // two flowers on every plant, one a little lower
            {
                Vector3 lean = PlantSculpture.Direction(Pick(random, 0f, 360f)) * height * (f == 0 ? 0.08f : 0.42f);
                Vector3 top = spots[i] + lean + Vector3.up * height * (f == 0 ? Pick(random, 0.9f, 1.05f) : Pick(random, 0.65f, 0.8f));
                green.AddTube(PlantSculpture.Arch(spots[i], spots[i] + Vector3.up * height * 0.5f, top), height * 0.014f, height * 0.01f);
                Vector3 up = (Vector3.up + lean / height + new Vector3(Pick(random, -0.25f, 0.25f), 0f, Pick(random, -0.25f, 0.25f))).normalized;
                PlantSculpture.AddFlower(petals[colors[i]], middles, top, up, 7, flowerRadius * (f == 0 ? 1f : 0.8f), flowerRadius * 0.36f);
            }
        }
        green.Place("Flower Leaves", Vector3.zero, StemGreen, parent, 0.15f);
        foreach (KeyValuePair<Color, PlantSculpture> color in petals) color.Value.Place("Flower Petals", Vector3.zero, color.Key, parent, 0.15f);
        middles.Place("Flower Middles", Vector3.zero, FlowerMiddle, parent, 0.1f);
    }

    // ================= Hedges and grass =================

    // The leaves on a trimmed box hedge (the plain box is already there). size = the size of the box, yaw = its turn.
    // Leaves grow on its top, its two ends, and the long side that looks towards "seenFrom".
    // bothSides = on the other long side too (only needed where a player can see it).
    public static void BuildHedgeLeaves(Transform parent, Vector3 middle, Vector3 size, float yaw, Vector3 seenFrom, bool bothSides, Color color, int seed)
    {
        const float LeafGap = 0.115f; // one leaf in every square of this size
        System.Random random = new System.Random(seed);
        PlantSculpture dark = new PlantSculpture(), light = new PlantSculpture();
        Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
        Vector3 half = size / 2f;
        float side = Vector3.Dot(turn * Vector3.right, seenFrom - middle) > 0f ? 1f : -1f;
        for (float z = -half.z; z < half.z; z += LeafGap)
        {
            for (float y = -half.y + 0.05f; y < half.y; y += LeafGap)
            {
                AddHedgeLeaf(new Vector3(side * half.x, y, z), Vector3.right * side);
                if (bothSides) AddHedgeLeaf(new Vector3(-side * half.x, y, z), Vector3.left * side);
            }
            for (float x = -half.x; x < half.x; x += LeafGap)
                AddHedgeLeaf(new Vector3(x, half.y, z), Vector3.up);
        }
        for (float x = -half.x; x < half.x; x += LeafGap)
            for (float y = -half.y + 0.05f; y < half.y; y += LeafGap)
                for (int end = -1; end <= 1; end += 2)
                    AddHedgeLeaf(new Vector3(x, y, end * half.z), Vector3.forward * end);
        dark.Place("Hedge Leaves", middle, color, parent, 0.15f);
        light.Place("Hedge Leaves", middle, Shade(color, 1.28f), parent, 0.15f);

        void AddHedgeLeaf(Vector3 spot, Vector3 outward)
        {
            spot += new Vector3(Pick(random, -0.06f, 0.06f), Pick(random, -0.06f, 0.06f), Pick(random, -0.06f, 0.06f));
            Vector3 tip = outward * Pick(random, 0.25f, 0.6f) + Vector3.down * 0.4f + new Vector3(Pick(random, -1f, 1f), Pick(random, -0.6f, 0.6f), Pick(random, -1f, 1f));
            Quaternion facing = Quaternion.LookRotation(turn * Vector3.ProjectOnPlane(tip, outward).normalized + turn * outward * 0.45f, turn * outward);
            (random.Next(3) == 0 ? light : dark).AddDiamondLeaf(turn * spot, facing, Pick(random, 0.16f, 0.22f));
        }
    }

    // One tuft of long grass, "height" metres tall, added to the shared grass shapes
    public static void AddTallGrass(PlantSculpture dark, PlantSculpture light, Vector3 foot, float height, float width, int blades, System.Random random)
    {
        for (int i = 0; i < blades; i++)
        {
            Vector3 bottom = foot + PlantSculpture.Direction(Pick(random, 0f, 360f)) * width * Pick(random, 0f, 1f);
            (i % 3 == 0 ? light : dark).AddBlade(bottom, Pick(random, 0f, 360f), height * Pick(random, 0.65f, 1f), height * 0.02f + 0.002f, height * Pick(random, 0.1f, 0.5f));
        }
    }

    // ================= The space garden =================

    // A tomato plant: a stem on a thin cane, with big leaves made of toothed leaflets. Its leaves leave gaps at the
    // sides between the heights 0.36 and 0.53 m, where the tomatoes hang, so every tomato (or cut stem) can be seen.
    public static void BuildTomatoLeaves(Transform plant, float soilHeight)
    {
        System.Random random = new System.Random(12);
        PlantSculpture leaves = new PlantSculpture(), stems = new PlantSculpture(), cane = new PlantSculpture();
        const float Top = 0.67f;
        stems.AddTube(PlantSculpture.Arch(new Vector3(0f, soilHeight, 0f), new Vector3(0.02f, 0.35f, 0.01f), new Vector3(0f, Top, 0f)), 0.009f, 0.004f, 6);
        cane.AddTube(new[] { new Vector3(-0.018f, soilHeight, -0.01f), new Vector3(-0.014f, Top + 0.03f, -0.008f) }, 0.004f, 0.004f);

        float[] heights = { 0.25f, 0.27f, 0.3f, 0.585f, 0.605f, 0.625f, 0.645f, 0.67f };
        for (int i = 0; i < heights.Length; i++)
        {
            bool low = heights[i] < 0.4f;
            float angle = i * 137.5f + Pick(random, -10f, 10f);
            Vector3 start = new Vector3(0f, heights[i], 0f), outward = PlantSculpture.Direction(angle);
            float reach = low ? 0.17f : Mathf.Lerp(0.19f, 0.1f, (i - 3) / 4f);
            Vector3[] rib = PlantSculpture.Arch(start, start + outward * reach * 0.5f + Vector3.up * 0.05f, start + outward * reach + Vector3.up * (low ? -0.03f : 0.015f));
            stems.AddTube(rib, 0.0035f, 0.0015f);
            for (int p = 1; p <= 3; p++) // pairs of leaflets, and one at the end
            {
                Vector3 spot = rib[p * 3];
                for (int side = -1; side <= 1; side += 2)
                    leaves.AddLeaflet(spot, Quaternion.Euler(12f, angle + side * 62f, 0f), reach * Mathf.Lerp(0.5f, 0.36f, p / 3f), reach * 0.16f);
            }
            leaves.AddLeaflet(rib[rib.Length - 1], Quaternion.Euler(14f, angle, 0f), reach * 0.5f, reach * 0.2f);
        }
        leaves.Place("Plant Leaves", Vector3.zero, TomatoGreen, plant, 0.15f);
        stems.Place("Plant Stem", Vector3.zero, Shade(TomatoGreen, 1.2f), plant, 0.2f);
        cane.Place("Plant Cane", Vector3.zero, new Color(0.72f, 0.58f, 0.36f), plant, 0.1f);
    }

    static Mesh tomatoTop;

    // The little green star on top of a tomato, and the short stalk it hangs from (a part of the tomato)
    public static void BuildTomatoTop(Transform tomato)
    {
        if (tomatoTop == null)
        {
            // Measured for a tomato 1 metre wide, because it takes its tomato's size
            PlantSculpture green = new PlantSculpture();
            for (int i = 0; i < 5; i++)
                green.AddCurvedLeaf(Vector3.up * 0.49f, i * 72f, 8f, -38f, 0.42f, 0.075f, 0.3f, 0f, -0.2f, 0f, 6, 3);
            green.AddTube(new[] { Vector3.up * 0.46f, Vector3.up * 0.95f }, 0.055f, 0.045f);
            tomatoTop = green.ToMesh("Tomato Top");
        }
        Shapes.MeshPart("Tomato Leaf", tomatoTop, Vector3.zero, Shade(TomatoGreen, 1.2f), tomato, 0.15f);
    }

    // A thin green stalk from the plant to something that hangs on it
    public static void BuildStalk(Transform parent, Vector3 from, Vector3 to, float radius)
    {
        PlantSculpture stalk = new PlantSculpture();
        stalk.AddTube(PlantSculpture.Arch(from, (from + to) / 2f + Vector3.up * 0.03f, to), radius, radius * 0.8f);
        stalk.Place("Plant Stalk", Vector3.zero, Shade(TomatoGreen, 1.2f), parent, 0.2f);
    }

    // A shelf full of young lettuces in rows along z. size = how big the area is, height = how tall they may grow.
    // No lettuce grows at "keepClear" (measured like "middle"), because a puzzle puts something there.
    public static void BuildSaladShelf(Transform parent, Vector3 middle, Vector2 size, int rows, int perRow, float height, Vector3 keepClear, int seed)
    {
        System.Random random = new System.Random(seed);
        PlantSculpture outer = new PlantSculpture(), heart = new PlantSculpture();
        for (int row = 0; row < rows; row++)
            for (int i = 0; i < perRow; i++)
            {
                Vector3 spot = new Vector3(((row + 0.5f) / rows - 0.5f) * size.x, 0f, ((i + 0.5f + (row % 2 == 0 ? 0f : 0.25f)) / perRow - 0.5f) * size.y)
                    + new Vector3(Pick(random, -0.015f, 0.015f), 0f, Pick(random, -0.02f, 0.02f));
                const float ClearSize = 0.27f;
                if (Vector3.Distance(middle + spot, keepClear) < ClearSize) continue;
                float s = height * Pick(random, 0.85f, 1.1f), turn = Pick(random, 0f, 360f);
                for (int l = 0; l < 6; l++)
                    outer.AddCurvedLeaf(spot, turn + l * 60f, 22f, 62f, s * 1.25f, s * 0.5f, 0.65f, 0.35f, 0.3f, 0.14f, 6, 5, Pick(random, 0f, 6f));
                for (int l = 0; l < 5; l++)
                    heart.AddCurvedLeaf(spot, turn + 30f + l * 72f, 52f, 112f, s * 1.15f, s * 0.42f, 0.6f, 0.35f, 0.3f, 0.12f, 6, 5, Pick(random, 0f, 6f));
            }
        outer.Place("Lettuce Leaves", middle, SaladGreen, parent, 0.2f);
        heart.Place("Lettuce Heart", middle, SaladHeart, parent, 0.2f);
    }

    // ================= Picked leaves =================

    // A heap of fresh leaves on thin twigs (food for the giraffes). radius = how wide the heap is
    public static void BuildLeafHeap(string name, Transform parent, Vector3 middle, float radius, int leafCount, float leafLength, Color color, int seed)
    {
        System.Random random = new System.Random(seed);
        PlantSculpture dark = new PlantSculpture(), light = new PlantSculpture(), twigs = new PlantSculpture();
        for (int i = 0; i < leafCount; i++)
        {
            float outside = Mathf.Sqrt((i + 0.5f) / leafCount);
            float angle = i * 137.5f;
            Vector3 spot = PlantSculpture.Direction(angle) * radius * 0.62f * outside + Vector3.up * radius * 0.45f * (1f - outside * outside);
            (i % 3 == 0 ? light : dark).AddCurvedLeaf(spot, angle + Pick(random, -60f, 60f), Pick(random, 10f, 50f), Pick(random, -35f, 5f), leafLength * Pick(random, 0.8f, 1.15f), leafLength * 0.24f, 0.45f, 0f, 0.3f, 0f, 6, 3);
            if (i % 5 == 0) twigs.AddTube(new[] { spot - PlantSculpture.Direction(angle) * leafLength, spot + Vector3.up * 0.005f }, leafLength * 0.035f, leafLength * 0.02f);
        }
        dark.Place(name, middle, color, parent, 0.25f);
        light.Place(name, middle, Shade(color, 1.25f), parent, 0.25f);
        twigs.Place("Leaf Twigs", middle, new Color(0.42f, 0.3f, 0.18f), parent, 0.05f);
    }

    // A plant that fell out of its pot: a bent stem from its roots, lying along "along", with leaves and a few flowers
    public static void BuildFallenPlant(Transform parent, Vector3 roots, Vector3 along, Color color, Color flowerColor, int seed)
    {
        System.Random random = new System.Random(seed);
        PlantSculpture dark = new PlantSculpture(), light = new PlantSculpture(), stems = new PlantSculpture();
        PlantSculpture petals = new PlantSculpture(), middles = new PlantSculpture();
        float length = along.magnitude;
        float yaw = Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg;
        for (int s = 0; s < 4; s++) // four stems, spread out like a fan
        {
            Vector3 outward = PlantSculpture.Direction(yaw + (s - 1.5f) * 24f);
            float reach = length * Pick(random, 0.8f, 1f);
            Vector3[] path = PlantSculpture.Arch(Vector3.zero, outward * reach * 0.5f + Vector3.up * length * 0.28f, outward * reach + Vector3.up * 0.02f);
            stems.AddTube(path, 0.007f, 0.003f);
            for (int i = 2; i < path.Length; i++)
                for (int side = -1; side <= 1; side += 2)
                    (random.Next(3) == 0 ? light : dark).AddCurvedLeaf(path[i], yaw + (s - 1.5f) * 24f + side * Pick(random, 35f, 75f), Pick(random, 5f, 40f), Pick(random, -30f, 0f), length * Pick(random, 0.2f, 0.28f), length * 0.065f, 0.5f, 0f, 0.3f, 0f, 6, 3);
            PlantSculpture.AddFlower(petals, middles, path[path.Length - 2] + Vector3.up * 0.035f, (Vector3.up + outward * 0.5f).normalized, 6, 0.042f, 0.018f);
        }
        dark.Place("Fallen Leaves", roots, color, parent, 0.2f);
        light.Place("Fallen Leaves", roots, Shade(color, 1.3f), parent, 0.2f);
        stems.Place("Fallen Stems", roots, StemGreen, parent, 0.2f);
        petals.Place("Fallen Flower Petals", roots, flowerColor, parent, 0.15f);
        middles.Place("Fallen Flower Middles", roots, FlowerMiddle, parent, 0.1f);
    }
}
