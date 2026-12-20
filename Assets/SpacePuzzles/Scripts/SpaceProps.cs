using UnityEngine;

// SpaceProps builds the small things found on the space station, made from simple shapes, so the station and its
// puzzles look the same everywhere: space-food pouches, juice pouches, moon rocks, space helmets and suits, planets,
// tomato plants, and Bolt, the station's little hovering robot.
public static class SpaceProps
{
    // ---------- Colours ----------
    public static readonly Color MoonGrey = new Color(0.55f, 0.55f, 0.55f);
    public static readonly Color MoonDust = new Color(0.68f, 0.68f, 0.66f);
    public static readonly Color SuitWhite = new Color(0.92f, 0.93f, 0.95f);
    public static readonly Color VisorGold = new Color(0.95f, 0.75f, 0.3f);
    public static readonly Color TomatoRed = new Color(0.9f, 0.15f, 0.1f);
    public static readonly Color LeafGreen = new Color(0.3f, 0.65f, 0.3f);
    public static readonly Color ScreenBlue = new Color(0.3f, 0.75f, 0.95f);
    static readonly Color Steel = new Color(0.78f, 0.8f, 0.83f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);

    // A space-food pouch: a flat foil bag with a coloured label and a picture word, standing up. Returns it.
    public static Transform FoodPouch(Transform parent, Vector3 position, float yaw, Color label, string word)
    {
        Transform pouch = new GameObject("Food Pouch").transform;
        pouch.SetParent(parent, false);
        pouch.localPosition = position;
        pouch.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Pouch Foil", new Vector3(0f, 0.09f, 0f), new Vector3(0.12f, 0.18f, 0.03f), Steel, pouch, false, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Pouch Label", new Vector3(0f, 0.08f, -0.016f), new Vector3(0.1f, 0.1f, 0.004f), label, pouch, false, 0.4f);
        if (word != "")
        {
            Transform words = SchoolProps.OnSurface(pouch, "Pouch Words", new Vector3(0f, 0.08f, -0.019f), Vector3.back);
            SchoolProps.Write(words, word, Vector2.zero, 0.018f, Color.white);
        }
        return pouch;
    }

    // An empty, torn-open food pouch, lying flat (with crumbs)
    public static void EmptyPouch(Transform parent, Vector3 position, float yaw, Color label)
    {
        Transform pouch = new GameObject("Empty Pouch").transform;
        pouch.SetParent(parent, false);
        pouch.localPosition = position;
        pouch.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Pouch Foil", new Vector3(0f, 0.006f, 0f), new Vector3(0.12f, 0.01f, 0.17f), Steel, new Vector3(0f, 0f, 3f), pouch, false, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Pouch Label", new Vector3(0f, 0.012f, 0.01f), new Vector3(0.1f, 0.003f, 0.09f), label, pouch, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Torn Top Foil", new Vector3(0.02f, 0.015f, -0.09f), new Vector3(0.06f, 0.004f, 0.04f), Steel, new Vector3(25f, 30f, 0f), pouch, false, 0.85f);
    }

    // A juice pouch with a straw. Returns it.
    public static Transform JuicePouch(Transform parent, Vector3 position, Color juice)
    {
        Transform pouch = new GameObject("Juice Pouch").transform;
        pouch.SetParent(parent, false);
        pouch.localPosition = position;
        Shapes.Part(PrimitiveType.Cube, "Juice Pouch Foil", new Vector3(0f, 0.07f, 0f), new Vector3(0.09f, 0.14f, 0.04f), juice, pouch, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Straw", new Vector3(0.02f, 0.17f, 0f), new Vector3(0.012f, 0.04f, 0.012f), Color.white, pouch, false, 0.4f);
        return pouch;
    }

    // A lumpy grey moon rock. Returns it.
    public static Transform MoonRock(Transform parent, Vector3 position, float size)
    {
        Transform rock = new GameObject("Moon Rock").transform;
        rock.SetParent(parent, false);
        rock.localPosition = position;
        Shapes.Part(PrimitiveType.Sphere, "Moon Rock Stone", new Vector3(0f, size * 0.4f, 0f), new Vector3(size, size * 0.8f, size * 0.85f), MoonGrey, new Vector3(10f, 30f, 0f), rock, false, 0.15f);
        Shapes.Part(PrimitiveType.Sphere, "Moon Rock Stone", new Vector3(size * 0.25f, size * 0.55f, 0f), new Vector3(size * 0.6f, size * 0.5f, size * 0.55f), MoonGrey * 0.9f, rock, false, 0.15f);
        for (int i = 0; i < 3; i++) // little craters
            Shapes.Part(PrimitiveType.Sphere, "Crater", Quaternion.Euler(0f, i * 110f, 0f) * new Vector3(0f, size * 0.45f, size * 0.38f), Vector3.one * size * 0.18f, MoonGrey * 0.7f, rock, false, 0.1f);
        return rock;
    }

    // A white space helmet with a shiny gold visor (its visor faces along yaw). Returns it.
    public static Transform Helmet(Transform parent, Vector3 position, float yaw, Color stripe)
    {
        Transform helmet = new GameObject("Space Helmet").transform;
        helmet.SetParent(parent, false);
        helmet.localPosition = position;
        helmet.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Sphere, "Helmet Shell", new Vector3(0f, 0.16f, 0f), Vector3.one * 0.32f, SuitWhite, helmet, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Helmet Visor Gold", new Vector3(0f, 0.17f, 0.07f), new Vector3(0.24f, 0.2f, 0.2f), VisorGold, helmet, false, 0.98f);
        Shapes.Part(PrimitiveType.Cylinder, "Helmet Ring", new Vector3(0f, 0.02f, 0f), new Vector3(0.3f, 0.025f, 0.3f), stripe, helmet, false, 0.6f);
        return helmet;
    }

    // A white space suit hanging on a peg (arms down, legs down, a coloured stripe and a backpack)
    public static Transform HangingSuit(Transform parent, Vector3 peg, Color stripe, string name)
    {
        Transform suit = new GameObject("Space Suit").transform;
        suit.SetParent(parent, false);
        suit.localPosition = peg;
        Shapes.Part(PrimitiveType.Capsule, "Suit Body", new Vector3(0f, -0.4f, 0f), new Vector3(0.42f, 0.38f, 0.26f), SuitWhite, suit, false, 0.4f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Capsule, "Suit Arm", new Vector3(side * 0.27f, -0.45f, 0f), new Vector3(0.13f, 0.3f, 0.13f), SuitWhite, suit, false, 0.4f);
            Shapes.Part(PrimitiveType.Capsule, "Suit Leg", new Vector3(side * 0.1f, -1.05f, 0f), new Vector3(0.15f, 0.32f, 0.15f), SuitWhite, suit, false, 0.4f);
            Shapes.Part(PrimitiveType.Sphere, "Suit Glove", new Vector3(side * 0.27f, -0.75f, 0f), Vector3.one * 0.1f, stripe, suit, false, 0.4f);
        }
        Shapes.Part(PrimitiveType.Cube, "Suit Stripe", new Vector3(0f, -0.35f, -0.131f), new Vector3(0.43f, 0.05f, 0.01f), stripe, suit, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Suit Backpack", new Vector3(0f, -0.35f, 0.17f), new Vector3(0.34f, 0.42f, 0.12f), SuitWhite * 0.9f, suit, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Suit Peg Steel", new Vector3(0f, 0.02f, 0.05f), new Vector3(0.04f, 0.06f, 0.04f), Steel, new Vector3(90f, 0f, 0f), suit, false, 0.8f);
        if (name != "")
        {
            Transform tag = SchoolProps.OnSurface(suit, "Suit Name", new Vector3(0f, -0.2f, -0.135f), Vector3.back);
            SchoolProps.Write(tag, name, Vector2.zero, 0.045f, Black);
        }
        return suit;
    }

    // A planet ball (rings = Saturn's rings). Returns it, centred on "position".
    public static Transform Planet(Transform parent, Vector3 position, float size, Color colour, Color band, bool rings)
    {
        Transform planet = new GameObject("Planet").transform;
        planet.SetParent(parent, false);
        planet.localPosition = position;
        Shapes.Part(PrimitiveType.Sphere, "Planet Paint", Vector3.zero, Vector3.one * size, colour, planet, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Planet Band", Vector3.zero, new Vector3(size * 1.005f, size * 0.25f, size * 1.005f), band, planet, false, 0.4f);
        if (rings) Shapes.Part(PrimitiveType.Cylinder, "Planet Rings", Vector3.zero, new Vector3(size * 2.0f, 0.004f, size * 2.0f), new Color(0.9f, 0.8f, 0.6f), new Vector3(20f, 0f, 0f), planet, false, 0.4f);
        return planet;
    }

    // A potted tomato plant with red tomatoes (count = how many tomatoes are still on it). Returns it.
    public static Transform TomatoPlant(Transform parent, Vector3 position, int count)
    {
        Transform plant = new GameObject("Tomato Plant").transform;
        plant.SetParent(parent, false);
        plant.localPosition = position;
        Shapes.Part(PrimitiveType.Cylinder, "Plant Pot", new Vector3(0f, 0.1f, 0f), new Vector3(0.24f, 0.1f, 0.24f), new Color(0.85f, 0.85f, 0.88f), plant, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot Soil", new Vector3(0f, 0.2f, 0f), new Vector3(0.21f, 0.004f, 0.21f), new Color(0.28f, 0.19f, 0.12f), plant, false, 0.05f);
        PlacePlants.BuildTomatoLeaves(plant, 0.2f);
        for (int i = 0; i < count; i++)
        {
            const float Size = 0.07f;
            Vector3 spot = Quaternion.Euler(0f, i * (360f / Mathf.Max(1, count)), 0f) * new Vector3(0f, 0.42f + (i % 2) * 0.08f, 0.16f);
            GameObject tomato = Shapes.Part(PrimitiveType.Sphere, "Tomato", spot, Vector3.one * Size, TomatoRed, plant, false, 0.7f);
            PlacePlants.BuildTomatoTop(tomato.transform);
            PlacePlants.BuildStalk(plant, new Vector3(0f, 0.52f, 0f), spot + Vector3.up * Size * 0.9f, 0.004f);
        }
        return plant;
    }

    // Bolt, the station's little robot: a round silver body, a glass dome head with a glowing face screen, two arms
    // and an antenna. eyes = the screen (puzzles can change what it shows). Returns it (RailwayMotion-style bobbing is in
    // SpaceMotion).
    public static Transform Robot(Transform parent, Vector3 position, float yaw, out TextMesh face)
    {
        Transform robot = new GameObject("Bolt the Robot").transform;
        robot.SetParent(parent, false);
        robot.localPosition = position;
        robot.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Robot Body Steel", new Vector3(0f, 0.3f, 0f), new Vector3(0.42f, 0.25f, 0.42f), Steel, robot, false, 0.85f);
        Shapes.Part(PrimitiveType.Sphere, "Robot Bottom Steel", new Vector3(0f, 0.08f, 0f), new Vector3(0.42f, 0.2f, 0.42f), Steel * 0.9f, robot, false, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Robot Stripe", new Vector3(0f, 0.38f, 0f), new Vector3(0.425f, 0.03f, 0.425f), new Color(0.95f, 0.55f, 0.15f), robot, false, 0.5f);
        GameObject dome = Shapes.Part(PrimitiveType.Sphere, "Robot Dome Glass", new Vector3(0f, 0.58f, 0f), Vector3.one * 0.34f, new Color(0.7f, 0.85f, 0.95f), robot, false, 0.95f);
        Shapes.SeeThrough(dome, 0.5f);
        GameObject screen = Shapes.Part(PrimitiveType.Cube, "Robot Face Screen", new Vector3(0f, 0.58f, 0.13f), new Vector3(0.2f, 0.12f, 0.02f), new Color(0.05f, 0.1f, 0.15f), robot, false, 0.9f);
        Transform faceHolder = SchoolProps.OnSurface(robot, "Robot Face", new Vector3(0f, 0.58f, 0.141f), Vector3.forward);
        face = SchoolProps.Write(faceHolder, "^_^", Vector2.zero, 0.07f, ScreenBlue);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Robot Arm Steel", new Vector3(side * 0.25f, 0.28f, 0.03f), new Vector3(0.04f, 0.12f, 0.04f), Steel, new Vector3(20f, 0f, side * 30f), robot, false, 0.85f);
            Shapes.Part(PrimitiveType.Sphere, "Robot Hand", new Vector3(side * 0.31f, 0.17f, 0.07f), Vector3.one * 0.06f, new Color(0.95f, 0.55f, 0.15f), robot, false, 0.5f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Robot Antenna Steel", new Vector3(0f, 0.8f, 0f), new Vector3(0.012f, 0.06f, 0.012f), Steel, robot, false, 0.85f);
        GameObject bulb = Shapes.Part(PrimitiveType.Sphere, "Antenna Light", new Vector3(0f, 0.88f, 0f), Vector3.one * 0.04f, new Color(1f, 0.3f, 0.3f), robot, false, 0.8f);
        Shapes.Glow(bulb, new Color(0.8f, 0.1f, 0.1f));
        return robot;
    }

    // A small grey handprint or smudge of moon dust on a surface holder
    public static void DustSmudge(Transform surface, Vector2 at, float size)
    {
        Shapes.Part(PrimitiveType.Sphere, "Dust Smudge", new Vector3(at.x, at.y, -0.002f), new Vector3(size, size * 0.8f, 0.004f), MoonDust, surface, false, 0.1f);
    }
}
