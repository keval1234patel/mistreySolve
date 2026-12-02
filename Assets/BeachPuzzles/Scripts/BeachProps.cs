using UnityEngine;

// BeachProps builds the things found at the beach: striped umbrellas and towels, sandcastles (and a knocked-down
// one), spades and buckets, seagulls, crabs, palm trees, beach huts, a message in a bottle, the lifeguard's
// swim flags, a cool box and a picnic basket, sandwiches, ice-cream cones, boats, a kite, shells and starfish,
// cricket stumps, a life ring and bare footprints.
// BeachBuilder uses them to make the beach, and the puzzles use them for their clues.
// Positions are local to the parent (or world positions when the parent is null), in metres.
// (For writing on things it uses the helpers in SchoolProps; for signs and footprints, CarnivalProps.)
public static class BeachProps
{
    // ---------- Colours ----------
    public static readonly Color SandColor = new Color(0.88f, 0.77f, 0.56f); // warm golden sand (not too pale, so it does not dazzle)
    public static readonly Color WetSandColor = new Color(0.72f, 0.6f, 0.42f);
    public static readonly Color[] BeachColors =
    {
        new Color(0.95f, 0.25f, 0.3f), new Color(1f, 0.8f, 0.2f), new Color(0.2f, 0.6f, 0.95f),
        new Color(0.3f, 0.8f, 0.55f), new Color(1f, 0.55f, 0.75f), new Color(1f, 0.6f, 0.2f),
    };
    public static readonly Color GullWhite = new Color(0.97f, 0.97f, 0.95f);
    public static readonly Color GullGrey = new Color(0.62f, 0.65f, 0.7f);
    static readonly Color Beak = new Color(1f, 0.75f, 0.15f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);
    static readonly Color Wood = new Color(0.6f, 0.42f, 0.26f);

    // ================= Umbrellas, towels and picnics =================

    // A big beach umbrella: a wooden pole and a round canopy of coloured stripes
    public static Transform Umbrella(Transform parent, Vector3 position, Color a, Color b, float tilt)
    {
        Transform umbrella = new GameObject("Beach Umbrella").transform;
        umbrella.SetParent(parent, false);
        umbrella.localPosition = position;
        umbrella.localRotation = Quaternion.Euler(tilt, 0f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Umbrella Pole", new Vector3(0f, 1.1f, 0f), new Vector3(0.05f, 1.1f, 0.05f), Color.white, umbrella, true, 0.4f);
        const int Panels = 12;
        for (int i = 0; i < Panels; i++)
        {
            float angle = (i + 0.5f) * 360f / Panels;
            Vector3 middle = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 2.18f, 0.55f);
            Shapes.Part(PrimitiveType.Cube, "Umbrella Cloth", middle, new Vector3(0.6f, 0.02f, 1.15f), i % 2 == 0 ? a : b, new Vector3(14f, angle, 0f), umbrella, false, 0.2f);
        }
        Shapes.Part(PrimitiveType.Sphere, "Umbrella Top", new Vector3(0f, 2.33f, 0f), Vector3.one * 0.08f, a, umbrella, false, 0.5f);
        return umbrella;
    }

    // A beach towel lying flat, with two colours of stripes
    public static void Towel(Transform parent, Vector3 position, float yaw, Vector2 size, Color a, Color b)
    {
        Transform towel = new GameObject("Towel").transform;
        towel.SetParent(parent, false);
        towel.localPosition = position;
        towel.localRotation = Quaternion.Euler(0f, yaw, 0f);
        const int Stripes = 6;
        for (int i = 0; i < Stripes; i++)
            Shapes.Part(PrimitiveType.Cube, "Beach Towel", new Vector3(0f, 0.006f, -size.y / 2f + (i + 0.5f) * size.y / Stripes), new Vector3(size.x, 0.012f, size.y / Stripes), i % 2 == 0 ? a : b, towel, false, 0.05f);
    }

    // A cool box (blue with a white lid), shut or open
    public static Transform CoolBox(Transform parent, Vector3 position, float yaw, bool open)
    {
        Transform box = new GameObject("Cool Box").transform;
        box.SetParent(parent, false);
        box.localPosition = position;
        box.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color blue = new Color(0.2f, 0.45f, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Cool Box Plastic", new Vector3(0f, 0.17f, 0f), new Vector3(0.55f, 0.34f, 0.36f), blue, box, true, 0.5f);
        if (open) Shapes.Part(PrimitiveType.Cube, "Cool Box Lid", new Vector3(0f, 0.38f, -0.2f), new Vector3(0.57f, 0.05f, 0.38f), Color.white, new Vector3(-75f, 0f, 0f), box, false, 0.5f);
        else Shapes.Part(PrimitiveType.Cube, "Cool Box Lid", new Vector3(0f, 0.36f, 0f), new Vector3(0.57f, 0.05f, 0.38f), Color.white, box, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Cool Box Handle", new Vector3(0f, 0.42f, 0f), new Vector3(0.3f, 0.03f, 0.03f), Color.white, box, false, 0.5f);
        return box;
    }

    // A wicker picnic basket with a lid and a handle
    public static void PicnicBasket(Transform parent, Vector3 position, float yaw)
    {
        Transform basket = new GameObject("Picnic Basket").transform;
        basket.SetParent(parent, false);
        basket.localPosition = position;
        basket.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color wicker = new Color(0.78f, 0.58f, 0.32f);
        Shapes.Part(PrimitiveType.Cube, "Basket Wicker", new Vector3(0f, 0.13f, 0f), new Vector3(0.45f, 0.26f, 0.3f), wicker, basket, false, 0.1f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Basket Weave", new Vector3(0f, 0.04f + i * 0.06f, 0.151f), new Vector3(0.45f, 0.012f, 0.003f), wicker * 0.8f, basket, false);
        Shapes.Part(PrimitiveType.Cube, "Basket Lid", new Vector3(0f, 0.27f, 0f), new Vector3(0.47f, 0.025f, 0.32f), wicker * 0.9f, basket, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Basket Handle", new Vector3(0f, 0.36f, 0f), new Vector3(0.3f, 0.02f, 0.025f), wicker * 0.7f, basket, false);
        Shapes.Part(PrimitiveType.Cube, "Picnic Cloth Corner", new Vector3(0.18f, 0.27f, 0.13f), new Vector3(0.1f, 0.02f, 0.1f), new Color(0.9f, 0.2f, 0.25f), new Vector3(0f, 45f, 0f), basket, false);
    }

    // A triangle sandwich: two slices of bread with cheese and cucumber showing in the middle
    public static void Sandwich(Transform parent, Vector3 position, float yaw, float scale = 1f)
    {
        Transform sandwich = new GameObject("Sandwich").transform;
        sandwich.SetParent(parent, false);
        sandwich.localPosition = position;
        sandwich.localRotation = Quaternion.Euler(0f, yaw, 0f);
        sandwich.localScale = Vector3.one * scale;
        Color bread = new Color(0.96f, 0.88f, 0.68f);
        for (int layer = 0; layer < 2; layer++)
            Shapes.Part(PrimitiveType.Cube, "Bread", new Vector3(0f, 0.006f + layer * 0.022f, 0f), new Vector3(0.08f, 0.012f, 0.08f), bread, new Vector3(0f, 45f, 0f), sandwich, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Cheese", new Vector3(0f, 0.017f, 0f), new Vector3(0.082f, 0.008f, 0.082f), new Color(1f, 0.82f, 0.3f), new Vector3(0f, 45f, 0f), sandwich, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Cucumber", new Vector3(0.02f, 0.017f, 0.02f), new Vector3(0.05f, 0.004f, 0.05f), new Color(0.4f, 0.75f, 0.35f), sandwich, false, 0.4f);
    }

    // An ice-cream cone with one or two scoops (colours of the scoops)
    public static Transform IceCreamCone(Transform parent, Vector3 position, Color[] scoops, Vector3 rotation)
    {
        Transform cone = new GameObject("Ice Cream Cone").transform;
        cone.SetParent(parent, false);
        cone.localPosition = position;
        cone.localRotation = Quaternion.Euler(rotation);
        Shapes.Part(PrimitiveType.Cylinder, "Wafer Cone", new Vector3(0f, 0.06f, 0f), new Vector3(0.045f, 0.06f, 0.045f), new Color(0.85f, 0.62f, 0.32f), cone, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Wafer Tip", new Vector3(0f, 0.0f, 0f), Vector3.one * 0.03f, new Color(0.85f, 0.62f, 0.32f), cone, false, 0.2f);
        for (int i = 0; i < scoops.Length; i++)
            Shapes.Part(PrimitiveType.Sphere, "Ice Cream Scoop", new Vector3(0f, 0.14f + i * 0.055f, 0f), Vector3.one * 0.07f, scoops[i], cone, false, 0.5f);
        return cone;
    }

    // ================= Sandcastles, spades and buckets =================

    // A proper sandcastle: a square base, four round towers with battlements, walls between them,
    // a big keep in the middle, a moat round it and a little flag (with a name on it) on top
    public static Transform Sandcastle(Transform parent, Vector3 position, float size, string flagName, Color flag)
    {
        Transform castle = new GameObject("Sandcastle").transform;
        castle.SetParent(parent, false);
        castle.localPosition = position;
        castle.localScale = Vector3.one * size;
        Color sand = SandColor * 0.95f;
        sand.a = 1f;
        Shapes.Part(PrimitiveType.Cylinder, "Moat Wet Sand", new Vector3(0f, 0.003f, 0f), new Vector3(1.25f, 0.003f, 1.25f), WetSandColor, castle, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Castle Sand Base", new Vector3(0f, 0.08f, 0f), new Vector3(0.8f, 0.16f, 0.8f), sand, castle, true, 0.05f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
            {
                Vector3 corner = new Vector3(x * 0.34f, 0f, z * 0.34f);
                Shapes.Part(PrimitiveType.Cylinder, "Castle Sand Tower", corner + new Vector3(0f, 0.3f, 0f), new Vector3(0.18f, 0.15f, 0.18f), sand, castle, false, 0.05f);
                for (int b = 0; b < 4; b++) // little battlements round the top of each tower
                    Shapes.Part(PrimitiveType.Cube, "Castle Sand Battlement", corner + Quaternion.Euler(0f, b * 90f + 45f, 0f) * new Vector3(0f, 0.47f, 0.07f), new Vector3(0.05f, 0.04f, 0.04f), sand, castle, false, 0.05f);
            }
        foreach (Vector3 wall in new[] { new Vector3(0f, 0f, 0.34f), new Vector3(0f, 0f, -0.34f), new Vector3(0.34f, 0f, 0f), new Vector3(-0.34f, 0f, 0f) })
            Shapes.Part(PrimitiveType.Cube, "Castle Sand Wall", wall + new Vector3(0f, 0.22f, 0f), Mathf.Abs(wall.z) > 0f ? new Vector3(0.5f, 0.1f, 0.06f) : new Vector3(0.06f, 0.1f, 0.5f), sand, castle, false, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Castle Sand Keep", new Vector3(0f, 0.36f, 0f), new Vector3(0.28f, 0.2f, 0.28f), sand, castle, false, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Castle Sand Keep Top", new Vector3(0f, 0.59f, 0f), new Vector3(0.18f, 0.03f, 0.18f), sand, castle, false, 0.05f);
        // A few shells pressed into the walls, and the flag
        for (int i = 0; i < 4; i++)
            Shell(castle, Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0f, 0.12f, 0.41f), BeachColors[(i + 4) % 6] * 0.9f + Color.white * 0.1f, i * 90f);
        Shapes.Part(PrimitiveType.Cylinder, "Flag Stick", new Vector3(0f, 0.74f, 0f), new Vector3(0.012f, 0.13f, 0.012f), Wood, castle, false);
        Shapes.Part(PrimitiveType.Cube, "Castle Flag", new Vector3(0.07f, 0.82f, 0f), new Vector3(0.14f, 0.08f, 0.004f), flag, castle, false, 0.2f);
        if (flagName != "")
        {
            Transform words = SchoolProps.OnSurface(castle, "Flag Name", new Vector3(0.07f, 0.82f, -0.003f), Vector3.back);
            SchoolProps.Write(words, flagName, Vector2.zero, 0.035f, Color.white);
            Transform back = SchoolProps.OnSurface(castle, "Flag Name", new Vector3(0.07f, 0.82f, 0.003f), Vector3.forward);
            SchoolProps.Write(back, flagName, Vector2.zero, 0.035f, Color.white);
        }
        return castle;
    }

    // A sandcastle that has been knocked flat: lumpy heaps of sand, broken walls and one tower still standing
    public static Transform SandcastleRuin(Transform parent, Vector3 position, float size, int seed)
    {
        Transform ruin = new GameObject("Sandcastle Ruin").transform;
        ruin.SetParent(parent, false);
        ruin.localPosition = position;
        ruin.localScale = Vector3.one * size;
        System.Random r = new System.Random(seed);
        Color sand = SandColor * 0.95f;
        sand.a = 1f;
        Shapes.Part(PrimitiveType.Cylinder, "Moat Wet Sand", new Vector3(0f, 0.003f, 0f), new Vector3(1.25f, 0.003f, 1.25f), WetSandColor, ruin, false, 0.6f);
        for (int i = 0; i < 9; i++)
        {
            Vector3 spot = new Vector3(((float)r.NextDouble() - 0.5f) * 0.9f, 0.04f, ((float)r.NextDouble() - 0.5f) * 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Castle Sand Heap", spot, new Vector3(0.25f + (float)r.NextDouble() * 0.2f, 0.12f, 0.25f + (float)r.NextDouble() * 0.2f), sand, ruin, false, 0.05f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Castle Sand Tower", new Vector3(-0.34f, 0.2f, 0.34f), new Vector3(0.18f, 0.12f, 0.18f), sand, ruin, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Castle Sand Wall", new Vector3(-0.1f, 0.08f, 0.34f), new Vector3(0.3f, 0.08f, 0.06f), sand, new Vector3(0f, 0f, 12f), ruin, false, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Flag Stick", new Vector3(0.2f, 0.03f, -0.1f), new Vector3(0.012f, 0.13f, 0.012f), Wood, new Vector3(0f, 0f, 80f), ruin, false);
        Shapes.Part(PrimitiveType.Cube, "Castle Flag", new Vector3(0.32f, 0.02f, -0.1f), new Vector3(0.14f, 0.004f, 0.08f), new Color(1f, 0.45f, 0.7f), ruin, false, 0.2f);
        return ruin;
    }

    // A toy (or garden) spade lying on the sand, with a name on its handle if wanted
    public static Transform Spade(Transform parent, Vector3 position, float yaw, Color color, string label, bool big)
    {
        Transform spade = new GameObject("Spade").transform;
        spade.SetParent(parent, false);
        spade.localPosition = position;
        spade.localRotation = Quaternion.Euler(0f, yaw, 0f);
        spade.localScale = Vector3.one * (big ? 2.2f : 1f);
        Shapes.Part(PrimitiveType.Cube, "Spade Blade", new Vector3(0f, 0.01f, 0.09f), new Vector3(0.1f, 0.01f, 0.12f), big ? new Color(0.6f, 0.62f, 0.66f) : color, spade, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Spade Handle", new Vector3(0f, 0.012f, -0.08f), new Vector3(0.025f, 0.018f, 0.24f), big ? Wood : color, spade, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Spade Grip", new Vector3(0f, 0.012f, -0.2f), new Vector3(0.07f, 0.02f, 0.025f), big ? Wood : color, spade, false, 0.5f);
        if (label != "")
        {
            Transform words = SchoolProps.FlatOn(spade, "Spade Name", new Vector3(0f, 0.022f, -0.08f), 0f);
            words.localRotation = Quaternion.Euler(90f, 0f, 90f); // the name runs along the handle
            SchoolProps.Write(words, label, Vector2.zero, 0.016f, Color.white);
        }
        return spade;
    }

    // A small seaside bucket with a handle
    public static void ToyBucket(Transform parent, Vector3 position, Color color)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Toy Bucket", position + new Vector3(0f, 0.08f, 0f), new Vector3(0.16f, 0.08f, 0.16f), color, parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Toy Bucket Rim", position + new Vector3(0f, 0.16f, 0f), new Vector3(0.18f, 0.01f, 0.18f), color * 0.85f, parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Toy Bucket Handle", position + new Vector3(0f, 0.22f, 0f), new Vector3(0.16f, 0.008f, 0.008f), color * 0.85f, parent, false, 0.5f);
    }

    // ================= Animals =================

    // A seagull: white body, grey wings, yellow beak and legs. Its head is its own group ("Gull Head") so it can bob.
    // standing = on its legs (on a post or the sand); otherwise it is for flying (wings out, no legs).
    public static Transform Seagull(Transform parent, Vector3 position, float yaw, bool standing, out Transform leftWing, out Transform rightWing)
    {
        Transform gull = new GameObject("Seagull").transform;
        gull.SetParent(parent, false);
        gull.localPosition = position;
        gull.localRotation = Quaternion.Euler(0f, yaw, 0f);
        float bodyY = standing ? 0.16f : 0f;
        Shapes.Part(PrimitiveType.Sphere, "Gull Body", new Vector3(0f, bodyY, 0f), new Vector3(0.16f, 0.15f, 0.32f), GullWhite, gull, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Gull Tail", new Vector3(0f, bodyY + 0.02f, -0.19f), new Vector3(0.1f, 0.02f, 0.1f), GullGrey * 0.6f, new Vector3(-10f, 0f, 0f), gull, false, 0.3f);
        Transform head = new GameObject("Gull Head").transform;
        head.SetParent(gull, false);
        head.localPosition = new Vector3(0f, bodyY + 0.08f, 0.13f);
        Shapes.Part(PrimitiveType.Sphere, "Gull Face", new Vector3(0f, 0.03f, 0.03f), Vector3.one * 0.1f, GullWhite, head, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Gull Beak", new Vector3(0f, 0.025f, 0.1f), new Vector3(0.025f, 0.025f, 0.07f), Beak, head, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Gull Beak Spot", new Vector3(0f, 0.015f, 0.12f), Vector3.one * 0.014f, new Color(0.85f, 0.15f, 0.1f), head, false, 0.5f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Gull Eye", new Vector3(side * 0.035f, 0.045f, 0.06f), Vector3.one * 0.014f, Black, head, false, 0.9f);

        // Wings on hinges at the body's sides (folded when standing, spread when flying)
        Transform[] wings = new Transform[2];
        for (int i = 0; i < 2; i++)
        {
            float side = i == 0 ? -1f : 1f;
            Transform hinge = new GameObject("Wing Hinge").transform;
            hinge.SetParent(gull, false);
            hinge.localPosition = new Vector3(side * 0.06f, bodyY + 0.04f, -0.02f);
            if (standing)
            {
                Shapes.Part(PrimitiveType.Sphere, "Gull Wing", new Vector3(side * 0.02f, 0f, -0.04f), new Vector3(0.05f, 0.1f, 0.3f), GullGrey, hinge, false, 0.3f);
                Shapes.Part(PrimitiveType.Cube, "Gull Wing Tip", new Vector3(side * 0.02f, 0f, -0.2f), new Vector3(0.03f, 0.04f, 0.1f), Black, hinge, false, 0.3f);
            }
            else
            {
                Shapes.Part(PrimitiveType.Cube, "Gull Wing", new Vector3(side * 0.22f, 0f, 0f), new Vector3(0.44f, 0.015f, 0.16f), GullGrey, hinge, false, 0.3f);
                Shapes.Part(PrimitiveType.Cube, "Gull Wing Tip", new Vector3(side * 0.48f, 0f, -0.02f), new Vector3(0.1f, 0.016f, 0.12f), Black, hinge, false, 0.3f);
            }
            wings[i] = hinge;
        }
        leftWing = wings[0];
        rightWing = wings[1];
        if (standing)
            for (int side = -1; side <= 1; side += 2)
                Shapes.Part(PrimitiveType.Cylinder, "Gull Leg", new Vector3(side * 0.03f, 0.05f, 0f), new Vector3(0.012f, 0.05f, 0.012f), Beak, gull, false, 0.4f);
        return gull;
    }

    // A little red crab with two claws, eyes on stalks and six legs. Its legs are in a group ("Crab Legs") so they can wiggle.
    public static Transform Crab(Transform parent, Vector3 position, float yaw)
    {
        Transform crab = new GameObject("Crab").transform;
        crab.SetParent(parent, false);
        crab.localPosition = position;
        crab.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color red = new Color(0.9f, 0.3f, 0.15f);
        Shapes.Part(PrimitiveType.Sphere, "Crab Shell", new Vector3(0f, 0.05f, 0f), new Vector3(0.16f, 0.06f, 0.12f), red, crab, false, 0.6f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Crab Eye Stalk", new Vector3(side * 0.025f, 0.09f, 0.04f), new Vector3(0.008f, 0.02f, 0.008f), red, crab, false, 0.5f);
            Shapes.Part(PrimitiveType.Sphere, "Crab Eye", new Vector3(side * 0.025f, 0.115f, 0.04f), Vector3.one * 0.016f, Black, crab, false, 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Crab Claw", new Vector3(side * 0.1f, 0.06f, 0.08f), new Vector3(0.05f, 0.035f, 0.06f), red, new Vector3(0f, side * 30f, 0f), crab, false, 0.6f);
        }
        Transform legs = new GameObject("Crab Legs").transform;
        legs.SetParent(crab, false);
        for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < 3; i++)
                Shapes.Part(PrimitiveType.Cube, "Crab Leg", new Vector3(side * 0.1f, 0.03f, -0.03f + i * 0.03f), new Vector3(0.08f, 0.01f, 0.01f), red * 0.9f, new Vector3(0f, 0f, side * -30f), legs, false, 0.5f);
        return crab;
    }

    // A starfish lying on the sand or in a rock pool
    public static void Starfish(Transform parent, Vector3 position, Color color, float yaw)
    {
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Sphere, "Starfish Arm", position + Quaternion.Euler(0f, yaw + i * 72f, 0f) * new Vector3(0f, 0.01f, 0.05f), new Vector3(0.04f, 0.015f, 0.1f), color, new Vector3(0f, yaw + i * 72f, 0f), parent, false, 0.3f);
    }

    // A seashell lying on the sand (a little ridged fan)
    public static void Shell(Transform parent, Vector3 position, Color color, float yaw)
    {
        Shapes.Part(PrimitiveType.Sphere, "Seashell", position, new Vector3(0.05f, 0.02f, 0.045f), color, new Vector3(0f, yaw, 0f), parent, false, 0.6f);
        for (int i = -1; i <= 1; i++)
            Shapes.Part(PrimitiveType.Cube, "Seashell Ridge", position + Quaternion.Euler(0f, yaw + i * 30f, 0f) * new Vector3(0f, 0.008f, 0.005f), new Vector3(0.004f, 0.006f, 0.04f), color * 0.85f, new Vector3(0f, yaw + i * 30f, 0f), parent, false, 0.6f);
    }

    // ================= Trees, huts and boats =================

    // A palm tree: a tall, gently curving trunk of rings, a crown of long drooping leaves ("Palm Leaf", so they sway),
    // and a few coconuts
    public static Transform PalmTree(Transform parent, Vector3 position, float height, float leanYaw)
    {
        Transform palm = new GameObject("Palm Tree").transform;
        palm.SetParent(parent, false);
        palm.localPosition = position;
        palm.localRotation = Quaternion.Euler(0f, leanYaw, 0f);
        const int Rings = 10;
        Vector3 top = Vector3.zero;
        for (int i = 0; i < Rings; i++)
        {
            float t = (i + 0.5f) / Rings;
            Vector3 spot = new Vector3(0f, t * height, t * t * height * 0.18f); // the trunk curves forward as it rises
            Shapes.Part(PrimitiveType.Cylinder, "Palm Trunk", spot, new Vector3(0.28f - t * 0.08f, height / Rings / 2f + 0.02f, 0.28f - t * 0.08f), new Color(0.55f, 0.42f, 0.28f) * (i % 2 == 0 ? 1f : 0.88f), palm, i == 0, 0.1f);
            top = spot;
        }
        Transform crown = new GameObject("Palm Crown").transform;
        crown.SetParent(palm, false);
        crown.localPosition = top + Vector3.up * 0.2f;
        Color leaf = new Color(0.25f, 0.55f, 0.22f);
        for (int i = 0; i < 9; i++)
        {
            float angle = i * 40f;
            Transform frond = new GameObject("Palm Frond").transform;
            frond.SetParent(crown, false);
            frond.localRotation = Quaternion.Euler(0f, angle, 0f);
            for (int s = 0; s < 4; s++) // each leaf droops more towards its tip
            {
                float droop = 10f + s * 16f;
                Vector3 spot = new Vector3(0f, 0.1f - s * s * 0.07f, 0.35f + s * 0.5f);
                Shapes.Part(PrimitiveType.Cube, "Palm Leaf", spot, new Vector3(0.5f - s * 0.08f, 0.02f, 0.55f), leaf * (0.9f + (i % 3) * 0.08f), new Vector3(droop, 0f, 0f), frond, false, 0.2f);
            }
        }
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Sphere, "Coconut", top + new Vector3(Mathf.Cos(i * 2.1f) * 0.15f, 0.05f, Mathf.Sin(i * 2.1f) * 0.15f), Vector3.one * 0.18f, new Color(0.4f, 0.28f, 0.15f), palm, false, 0.3f);
        return palm;
    }

    // A painted wooden beach hut with a pointed roof, a big number on its door and a little step.
    // The door faces "doorYaw". Returns the door's surface (to write or paint on it).
    public static Transform BeachHut(Transform parent, Vector3 position, float doorYaw, Color paint, int number)
    {
        Transform hut = new GameObject("Beach Hut " + number).transform;
        hut.SetParent(parent, false);
        hut.localPosition = position;
        hut.localRotation = Quaternion.Euler(0f, doorYaw, 0f);
        const float W = 2f, D = 2.2f, H = 2.4f;
        Shapes.Part(PrimitiveType.Cube, "Hut Shed Board", new Vector3(0f, H / 2f + 0.15f, 0f), new Vector3(W, H, D), paint, hut, true, 0.2f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Hut Shed Roof", new Vector3(side * W / 4f, H + 0.42f, 0f), new Vector3(W / 2f + 0.25f, 0.08f, D + 0.3f), Color.white, new Vector3(0f, 0f, side * -28f), hut, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Hut Shed Gable", new Vector3(0f, H + 0.3f, D / 2f - 0.02f), new Vector3(W * 0.8f, 0.45f, 0.04f), paint, hut, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Hut Step", new Vector3(0f, 0.08f, D / 2f + 0.2f), new Vector3(1.2f, 0.16f, 0.4f), new Color(0.65f, 0.55f, 0.42f), hut, true, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Hut Stilt Base", new Vector3(0f, 0.075f, 0f), new Vector3(W, 0.15f, D), new Color(0.45f, 0.35f, 0.25f), hut, false, 0.2f);

        // The door: white frame, a panel in a lighter shade, a knob and the big number
        Shapes.Part(PrimitiveType.Cube, "Hut Door Frame", new Vector3(0f, 1.15f, D / 2f + 0.01f), new Vector3(1.0f, 1.9f, 0.03f), Color.white, hut, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Hut Door Panel", new Vector3(0f, 1.15f, D / 2f + 0.025f), new Vector3(0.85f, 1.78f, 0.02f), Color.Lerp(paint, Color.white, 0.3f), hut, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Door Knob", new Vector3(0.32f, 1.1f, D / 2f + 0.045f), Vector3.one * 0.05f, new Color(0.85f, 0.7f, 0.3f), hut, false, 0.9f);
        Transform door = SchoolProps.OnSurface(hut, "Hut Door", new Vector3(0f, 1.15f, D / 2f + 0.036f), Vector3.forward);
        SchoolProps.Write(door, number.ToString(), new Vector2(0f, 0.62f), 0.22f, paint * 0.6f);
        return door;
    }

    // A wooden rowing boat sitting on the sand (or floating), with seats, oars and its name painted on the side
    public static Transform RowingBoat(Transform parent, Vector3 position, float yaw, string name, Color paint)
    {
        Transform boat = new GameObject("Rowing Boat").transform;
        boat.SetParent(parent, false);
        boat.localPosition = position;
        boat.localRotation = Quaternion.Euler(0f, yaw, 0f);
        const float L = 3.2f;
        Shapes.Part(PrimitiveType.Capsule, "Boat Hull", new Vector3(0f, 0.3f, 0f), new Vector3(1.2f, L / 2f, 0.6f), paint, new Vector3(90f, 0f, 0f), boat, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Boat Inside", new Vector3(0f, 0.55f, 0f), new Vector3(1.0f, 0.04f, L * 0.75f), new Color(0.62f, 0.45f, 0.28f), boat, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Boat Stripe", new Vector3(0f, 0.5f, 0f), new Vector3(1.22f, 0.06f, L * 0.8f), Color.white, boat, false, 0.5f);
        for (int i = -1; i <= 1; i++)
            Shapes.Part(PrimitiveType.Cube, "Boat Bench Seat", new Vector3(0f, 0.6f, i * 0.75f), new Vector3(1.0f, 0.05f, 0.25f), new Color(0.7f, 0.52f, 0.32f), boat, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Oar Blade", new Vector3(side * 0.3f, 0.66f, -0.2f), new Vector3(0.05f, 0.03f, 1.8f), Wood, new Vector3(0f, side * 6f, 0f), boat, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            Transform words = SchoolProps.OnSurface(boat, "Boat Name", new Vector3(side * 0.61f, 0.36f, 0.6f), new Vector3(side, 0f, 0f));
            SchoolProps.Write(words, name, Vector2.zero, 0.12f, Color.white);
        }
        return boat;
    }

    // A sailing boat out on the sea, with a white hull and a coloured sail (it bobs on the waves: see BeachMotion)
    public static Transform Sailboat(Transform parent, Vector3 position, float yaw, Color sail)
    {
        Transform boat = new GameObject("Sailboat").transform;
        boat.SetParent(parent, false);
        boat.localPosition = position;
        boat.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Capsule, "Sailboat Hull", new Vector3(0f, 0.25f, 0f), new Vector3(1.4f, 2.2f, 0.7f), Color.white, new Vector3(90f, 0f, 0f), boat, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Sailboat Mast", new Vector3(0f, 3f, 0f), new Vector3(0.1f, 2.6f, 0.1f), Color.white, boat, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Sailboat Sail", new Vector3(0f, 3.2f, -0.8f), new Vector3(0.04f, 4.2f, 1.6f), sail, new Vector3(-8f, 0f, 0f), boat, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Sailboat Jib", new Vector3(0f, 2.6f, 0.9f), new Vector3(0.04f, 3f, 1.0f), Color.white, new Vector3(12f, 0f, 0f), boat, false, 0.2f);
        return boat;
    }

    // A bright kite with a long tail of bows (it dances in the wind: see BeachMotion)
    public static Transform Kite(Transform parent, Vector3 position)
    {
        Transform kite = new GameObject("Kite").transform;
        kite.SetParent(parent, false);
        kite.localPosition = position;
        Color[] quarters = { BeachColors[0], BeachColors[1], BeachColors[2], BeachColors[3] };
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Kite Cloth", Quaternion.Euler(0f, 0f, i * 90f) * new Vector3(0.28f, 0.28f, 0f), new Vector3(0.56f, 0.56f, 0.02f), quarters[i], new Vector3(0f, 0f, 45f + i * 90f), kite, false, 0.3f);
        for (int i = 0; i < 8; i++)
        {
            Vector3 spot = new Vector3(Mathf.Sin(i * 0.8f) * 0.15f, -0.9f - i * 0.28f, 0f);
            Shapes.Part(PrimitiveType.Cube, "Kite Tail Bow", spot, new Vector3(0.14f, 0.07f, 0.01f), BeachColors[(i + 2) % 6], new Vector3(0f, 0f, i * 20f), kite, false, 0.3f);
        }
        return kite;
    }

    // ================= Beach things =================

    // A lifeguard's swim flag: red on top and yellow underneath, on a pole stuck in the sand.
    // Swimmers should always swim between two of these.
    public static Transform SwimFlag(Transform parent, Vector3 position)
    {
        Transform flag = new GameObject("Swim Flag").transform;
        flag.SetParent(parent, false);
        flag.localPosition = position;
        Shapes.Part(PrimitiveType.Cylinder, "Flag Pole", new Vector3(0f, 1.1f, 0f), new Vector3(0.05f, 1.1f, 0.05f), Color.white, flag, true, 0.4f);
        Transform cloth = new GameObject("Flag Cloth").transform; // CarnivalMotion-style flutter is done by BeachMotion
        cloth.SetParent(flag, false);
        cloth.localPosition = new Vector3(0f, 1.95f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Flag Red", new Vector3(0.3f, 0.1f, 0f), new Vector3(0.6f, 0.2f, 0.015f), new Color(0.95f, 0.15f, 0.12f), cloth, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Flag Yellow", new Vector3(0.3f, -0.1f, 0f), new Vector3(0.6f, 0.2f, 0.015f), new Color(1f, 0.85f, 0.1f), cloth, false, 0.2f);
        return flag;
    }

    // A glass bottle lying on the sand, with a cork and a rolled-up message inside
    public static Transform MessageBottle(Transform parent, Vector3 position, float yaw)
    {
        Transform bottle = new GameObject("Message Bottle").transform;
        bottle.SetParent(parent, false);
        bottle.localPosition = position;
        bottle.localRotation = Quaternion.Euler(0f, yaw, 0f);
        GameObject glass = Shapes.Part(PrimitiveType.Cylinder, "Bottle Glass", new Vector3(0f, 0.045f, 0f), new Vector3(0.09f, 0.12f, 0.09f), new Color(0.5f, 0.8f, 0.6f), new Vector3(90f, 0f, 0f), bottle, false, 0.95f);
        Shapes.SeeThrough(glass, 0.45f);
        GameObject neck = Shapes.Part(PrimitiveType.Cylinder, "Bottle Glass Neck", new Vector3(0f, 0.045f, 0.16f), new Vector3(0.035f, 0.05f, 0.035f), new Color(0.5f, 0.8f, 0.6f), new Vector3(90f, 0f, 0f), bottle, false, 0.95f);
        Shapes.SeeThrough(neck, 0.45f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Cork", new Vector3(0f, 0.045f, 0.22f), new Vector3(0.03f, 0.02f, 0.03f), new Color(0.75f, 0.55f, 0.35f), new Vector3(90f, 0f, 0f), bottle, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Rolled Paper", new Vector3(0f, 0.045f, 0f), new Vector3(0.05f, 0.09f, 0.05f), new Color(0.97f, 0.93f, 0.8f), new Vector3(90f, 0f, 0f), bottle, false, 0.1f);
        return bottle;
    }

    // Three cricket stumps with two bails on top, stuck in the sand (the wicket faces along Z)
    public static Transform CricketStumps(Transform parent, Vector3 position)
    {
        Transform stumps = new GameObject("Cricket Stumps").transform;
        stumps.SetParent(parent, false);
        stumps.localPosition = position;
        Color willow = new Color(0.92f, 0.85f, 0.65f);
        for (int i = -1; i <= 1; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Stump Stick", new Vector3(i * 0.1f, 0.36f, 0f), new Vector3(0.035f, 0.36f, 0.035f), willow, stumps, false, 0.4f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Bail Stick", new Vector3(-0.05f + i * 0.1f, 0.73f, 0f), new Vector3(0.1f, 0.02f, 0.02f), willow, stumps, false, 0.4f);
        return stumps;
    }

    // A red-and-white life ring hanging on something, facing "outward"
    public static void LifeRing(Transform parent, Vector3 position, Vector3 outward)
    {
        Transform ring = SchoolProps.OnSurface(parent, "Life Ring", position, outward);
        const int Pieces = 12;
        for (int i = 0; i < Pieces; i++)
        {
            float angle = i * 360f / Pieces;
            Vector3 spot = Quaternion.Euler(0f, 0f, angle) * new Vector3(0.2f, 0f, -0.04f);
            Shapes.Part(PrimitiveType.Cube, "Life Ring Foam", spot, new Vector3(0.09f, 0.12f, 0.08f), (i / 3) % 2 == 0 ? new Color(0.95f, 0.15f, 0.12f) : Color.white, new Vector3(0f, 0f, angle), ring, false, 0.5f);
        }
    }

    // A trail of bare footprints (a heel and five little toes each), left and right in turn
    public static void BareFootPrints(Transform parent, Vector3 from, Vector3 to, int count, float size, Color color)
    {
        Vector3 along = to - from;
        along.y = 0f;
        float yaw = Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg;
        Vector3 sideways = Vector3.Cross(Vector3.up, along.normalized);
        for (int i = 0; i < count; i++)
        {
            float t = count == 1 ? 0.5f : i / (float)(count - 1);
            float side = i % 2 == 0 ? -1f : 1f;
            Vector3 spot = Vector3.Lerp(from, to, t) + sideways * side * 0.1f * size;
            spot.y = from.y + 0.004f;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Shapes.Part(PrimitiveType.Sphere, "Footprint Mark", spot, new Vector3(0.09f, 0.004f, 0.2f) * size, color, new Vector3(0f, yaw, 0f), parent, false, 0.3f);
            for (int toe = 0; toe < 5; toe++)
            {
                Vector3 toeSpot = spot + turn * new Vector3((toe - 2) * 0.022f * size - side * 0.005f, 0f, (0.125f - Mathf.Abs(toe - 1.5f) * 0.008f) * size);
                Shapes.Part(PrimitiveType.Sphere, "Footprint Mark", toeSpot, new Vector3(0.02f, 0.004f, 0.025f) * size * (toe == 0 || toe == 4 ? 0.8f : 1f), color, parent, false, 0.3f);
            }
        }
    }
}
