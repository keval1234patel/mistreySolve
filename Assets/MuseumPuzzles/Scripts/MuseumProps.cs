using UnityEngine;

// MuseumProps builds the small things of the Hilltop City Museum that several puzzles share: toy dinosaurs, a gold
// crown, a model pyramid, a cat statue, a dinosaur egg, a fossil shell, little paintings, a magnifying glass,
// a torch, potted plants and flat painted pictures. Nothing here has a collider unless it says so, so the player
// can always click the clue areas round them.
public static class MuseumProps
{
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);

    // ---------- Flat painted pictures (on a surface holder from SchoolProps.OnSurface) ----------

    // A flat painted rectangle on a picture: depth = how far in front of the canvas (bigger = on top)
    public static GameObject Patch(Transform surface, string name, Vector2 centre, Vector2 size, float depth, Color color, float turn = 0f)
    {
        return Shapes.Part(PrimitiveType.Cube, name, new Vector3(centre.x, centre.y, -depth), new Vector3(size.x, size.y, 0.002f), color, new Vector3(0f, 0f, turn), surface, false, 0.2f);
    }

    // A flat painted round spot on a picture
    public static GameObject Spot(Transform surface, string name, Vector2 centre, float diameter, float depth, Color color)
    {
        return Shapes.Part(PrimitiveType.Cylinder, name, new Vector3(centre.x, centre.y, -depth), new Vector3(diameter, 0.001f, diameter), color, new Vector3(90f, 0f, 0f), surface, false, 0.2f);
    }

    // ---------- Toys and treasures ----------

    // A cuddly toy dinosaur standing at "position" (its feet), facing along yaw. size 1 = about 0.5 m long.
    public static Transform ToyDino(Transform parent, Vector3 position, float yaw, float size, Color body, string name = "Toy Dinosaur")
    {
        Transform dino = new GameObject(name).transform;
        dino.SetParent(parent, false);
        dino.localPosition = position;
        dino.localRotation = Quaternion.Euler(0f, yaw, 0f);
        dino.localScale = Vector3.one * size;
        Color spikes = new Color(1f, 0.8f, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Toy Fur", new Vector3(0f, 0.2f, 0f), new Vector3(0.22f, 0.2f, 0.3f), body, dino, false, 0.1f);
        Shapes.Part(PrimitiveType.Capsule, "Toy Fur", new Vector3(0f, 0.32f, 0.14f), new Vector3(0.09f, 0.1f, 0.09f), body, new Vector3(30f, 0f, 0f), dino, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Toy Fur", new Vector3(0f, 0.42f, 0.2f), new Vector3(0.13f, 0.11f, 0.17f), body, dino, false, 0.1f);
        Shapes.Part(PrimitiveType.Capsule, "Toy Fur", new Vector3(0f, 0.15f, -0.22f), new Vector3(0.08f, 0.14f, 0.08f), body, new Vector3(-70f, 0f, 0f), dino, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Toy Eye", new Vector3(side * 0.05f, 0.45f, 0.26f), Vector3.one * 0.028f, Black, dino, false, 0.8f);
            for (int leg = 0; leg < 2; leg++)
                Shapes.Part(PrimitiveType.Capsule, "Toy Fur", new Vector3(side * 0.07f, 0.06f, leg == 0 ? 0.07f : -0.07f), new Vector3(0.07f, 0.06f, 0.07f), body * 0.9f, dino, false, 0.1f);
        }
        for (int s = 0; s < 4; s++)
            Shapes.Part(PrimitiveType.Cube, "Toy Spike", new Vector3(0f, 0.31f - s * 0.03f, 0.04f - s * 0.08f), new Vector3(0.02f, 0.05f, 0.05f), spikes, new Vector3(45f, 0f, 0f), dino, false, 0.3f);
        return dino;
    }

    // A gold crown with red and blue gems, sitting at "position" (its bottom). size 1 = 0.24 m across.
    public static Transform Crown(Transform parent, Vector3 position, float size, string name = "Crown")
    {
        Transform crown = new GameObject(name).transform;
        crown.SetParent(parent, false);
        crown.localPosition = position;
        crown.localScale = Vector3.one * size;
        Color gold = MuseumBuilder.Gold;
        Shapes.Part(PrimitiveType.Cylinder, "Crown Gold", new Vector3(0f, 0.04f, 0f), new Vector3(0.24f, 0.04f, 0.24f), gold, crown, false, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Crown Velvet", new Vector3(0f, 0.07f, 0f), new Vector3(0.21f, 0.06f, 0.21f), new Color(0.6f, 0.1f, 0.15f), crown, false, 0.2f);
        for (int i = 0; i < 6; i++)
        {
            float a = i * 60f * Mathf.Deg2Rad;
            Vector3 rim = new Vector3(Mathf.Cos(a) * 0.115f, 0.1f, Mathf.Sin(a) * 0.115f);
            Shapes.Part(PrimitiveType.Cube, "Crown Gold", rim, new Vector3(0.045f, 0.09f, 0.012f), gold, new Vector3(0f, -i * 60f + 90f, 0f), crown, false, 0.85f);
            Shapes.Part(PrimitiveType.Sphere, "Crown Gold", rim + new Vector3(0f, 0.055f, 0f), Vector3.one * 0.03f, gold, crown, false, 0.85f);
            Color gem = i % 2 == 0 ? new Color(0.9f, 0.1f, 0.15f) : new Color(0.15f, 0.35f, 0.95f);
            GameObject jewel = Shapes.Part(PrimitiveType.Sphere, "Crown Jewel", new Vector3(Mathf.Cos(a) * 0.123f, 0.04f, Mathf.Sin(a) * 0.123f), Vector3.one * 0.03f, gem, crown, false, 0.95f);
            Shapes.Glow(jewel, gem * 0.25f);
        }
        return crown;
    }

    // A model pyramid made of sandy steps, standing at "position". size 1 = 0.5 m wide at the bottom.
    public static Transform Pyramid(Transform parent, Vector3 position, float size, string name = "Model Pyramid")
    {
        Transform pyramid = new GameObject(name).transform;
        pyramid.SetParent(parent, false);
        pyramid.localPosition = position;
        pyramid.localScale = Vector3.one * size;
        const int Steps = 7;
        for (int i = 0; i < Steps; i++)
        {
            float w = 0.5f * (1f - i / (float)Steps);
            Shapes.Part(PrimitiveType.Cube, "Model Step", new Vector3(0f, 0.025f + i * 0.05f, 0f), new Vector3(w, 0.05f, w), new Color(0.9f, 0.78f, 0.5f) * (1f - i * 0.02f), pyramid, false, 0.1f);
        }
        return pyramid;
    }

    // A black cat statue from Ancient Egypt, sitting up straight, with a gold collar and earring.
    // position = where it sits, yaw = which way it looks, size 1 = about 0.6 m tall.
    public static Transform CatStatue(Transform parent, Vector3 position, float yaw, float size, string name = "Cat Statue")
    {
        Transform cat = new GameObject(name).transform;
        cat.SetParent(parent, false);
        cat.localPosition = position;
        cat.localRotation = Quaternion.Euler(0f, yaw, 0f);
        cat.localScale = Vector3.one * size;
        Color stone = new Color(0.12f, 0.12f, 0.14f);
        Color gold = MuseumBuilder.Gold;
        Shapes.Part(PrimitiveType.Sphere, "Statue Body", new Vector3(0f, 0.18f, -0.03f), new Vector3(0.2f, 0.36f, 0.26f), stone, cat, false, 0.7f);
        Shapes.Part(PrimitiveType.Capsule, "Statue Body", new Vector3(0f, 0.36f, 0.02f), new Vector3(0.13f, 0.12f, 0.13f), stone, cat, false, 0.7f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Capsule, "Statue Leg", new Vector3(side * 0.04f, 0.11f, 0.08f), new Vector3(0.05f, 0.11f, 0.05f), stone, cat, false, 0.7f);
            Shapes.Part(PrimitiveType.Cube, "Statue Ear", new Vector3(side * 0.045f, 0.56f, 0.03f), new Vector3(0.04f, 0.07f, 0.02f), stone, new Vector3(0f, 0f, side * -12f), cat, false, 0.7f);
            GameObject eye = Shapes.Part(PrimitiveType.Sphere, "Statue Eye", new Vector3(side * 0.03f, 0.5f, 0.09f), new Vector3(0.025f, 0.015f, 0.01f), new Color(0.3f, 0.8f, 0.4f), cat, false, 0.9f);
            Shapes.Glow(eye, new Color(0.1f, 0.3f, 0.12f));
        }
        Shapes.Part(PrimitiveType.Sphere, "Statue Head", new Vector3(0f, 0.49f, 0.04f), new Vector3(0.13f, 0.12f, 0.12f), stone, cat, false, 0.7f);
        Shapes.Part(PrimitiveType.Capsule, "Statue Tail", new Vector3(0.08f, 0.02f, 0.02f), new Vector3(0.03f, 0.1f, 0.03f), stone, new Vector3(90f, 30f, 0f), cat, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Gold Collar", new Vector3(0f, 0.41f, 0.025f), new Vector3(0.12f, 0.012f, 0.12f), gold, cat, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Gold Earring", new Vector3(0.06f, 0.52f, 0.04f), Vector3.one * 0.02f, gold, cat, false, 0.9f);
        return cat;
    }

    // A big dinosaur egg: cream with brown speckles, standing on its end at "position" (its bottom)
    public static GameObject DinoEgg(Transform parent, Vector3 position, float size, string name = "Dinosaur Egg")
    {
        GameObject egg = new GameObject(name);
        egg.transform.SetParent(parent, false);
        egg.transform.localPosition = position;
        egg.transform.localScale = Vector3.one * size;
        Shapes.Part(PrimitiveType.Sphere, "Egg Shell", new Vector3(0f, 0.15f, 0f), new Vector3(0.21f, 0.3f, 0.21f), new Color(0.93f, 0.88f, 0.76f), egg.transform, false, 0.3f);
        System.Random r = new System.Random(5);
        for (int i = 0; i < 14; i++)
        {
            float a = (float)r.NextDouble() * Mathf.PI * 2f, h = 0.05f + (float)r.NextDouble() * 0.2f;
            float across = 0.105f * Mathf.Sqrt(Mathf.Max(0.05f, 1f - Mathf.Pow((h - 0.15f) / 0.15f, 2f)));
            Shapes.Part(PrimitiveType.Sphere, "Egg Speckle", new Vector3(Mathf.Cos(a) * across, h, Mathf.Sin(a) * across), Vector3.one * 0.018f, new Color(0.55f, 0.4f, 0.28f), egg.transform, false, 0.2f);
        }
        return egg;
    }

    // A fossil shell: a grey stone disc with a spiral on it, lying flat
    public static Transform FossilShell(Transform parent, Vector3 position, float yaw, string name = "Fossil Shell")
    {
        Transform shell = new GameObject(name).transform;
        shell.SetParent(parent, false);
        shell.localPosition = position;
        shell.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color stone = new Color(0.62f, 0.58f, 0.52f);
        Shapes.Part(PrimitiveType.Cylinder, "Fossil Stone", new Vector3(0f, 0.03f, 0f), new Vector3(0.24f, 0.03f, 0.24f), stone, shell, false, 0.2f);
        Transform top = SchoolProps.FlatOn(shell, "Fossil Spiral", new Vector3(0f, 0.061f, 0f), 0f);
        for (int ring = 1; ring <= 4; ring++)
            SchoolProps.Circle(top, new Vector2(ring * 0.006f, 0f), ring * 0.024f, 0.006f, stone * 0.6f, 20);
        return shell;
    }

    // A little painting in a gold frame, leaning back a bit, standing at "position" (its bottom edge)
    public static Transform SmallPainting(Transform parent, Vector3 position, float yaw, string name = "Small Painting")
    {
        Transform painting = new GameObject(name).transform;
        painting.SetParent(parent, false);
        painting.localPosition = position;
        painting.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Transform board = new GameObject("Painting Board").transform;
        board.SetParent(painting, false);
        board.localPosition = new Vector3(0f, 0.17f, 0f);
        board.localRotation = Quaternion.Euler(-12f, 0f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Picture Frame Gold", Vector3.zero, new Vector3(0.42f, 0.34f, 0.03f), MuseumBuilder.Gold, board, false, 0.8f);
        Transform front = SchoolProps.OnSurface(board, "Picture", new Vector3(0f, 0f, 0.016f), Vector3.forward);
        Patch(front, "Picture Sky", new Vector2(0f, 0.04f), new Vector2(0.36f, 0.2f), 0.001f, new Color(0.55f, 0.8f, 1f));
        Patch(front, "Picture Grass", new Vector2(0f, -0.09f), new Vector2(0.36f, 0.08f), 0.002f, new Color(0.35f, 0.7f, 0.3f));
        Spot(front, "Picture Sun", new Vector2(0.11f, 0.08f), 0.07f, 0.003f, new Color(1f, 0.8f, 0.2f));
        Patch(front, "Picture House", new Vector2(-0.07f, -0.03f), new Vector2(0.09f, 0.08f), 0.003f, new Color(0.9f, 0.3f, 0.25f));
        Shapes.Part(PrimitiveType.Cube, "Painting Stand", new Vector3(0f, 0.12f, -0.09f), new Vector3(0.03f, 0.25f, 0.02f), MuseumBuilder.Wood, new Vector3(25f, 0f, 0f), painting, false, 0.3f);
        return painting;
    }

    // A magnifying glass lying flat: a black handle and a gold ring round the glass
    public static Transform MagnifyingGlass(Transform parent, Vector3 position, float yaw, string name = "Magnifying Glass")
    {
        Transform glass = new GameObject(name).transform;
        glass.SetParent(parent, false);
        glass.localPosition = position;
        glass.localRotation = Quaternion.Euler(0f, yaw, 0f);
        CarnivalProps.TossRing(glass, new Vector3(0f, 0.012f, 0.08f), 0.07f, MuseumBuilder.Gold, Vector3.zero);
        GameObject lens = Shapes.Part(PrimitiveType.Cylinder, "Lens Glass", new Vector3(0f, 0.012f, 0.08f), new Vector3(0.13f, 0.004f, 0.13f), new Color(0.8f, 0.92f, 1f), glass, false, 0.98f);
        Shapes.SeeThrough(lens, 0.45f);
        Shapes.Part(PrimitiveType.Cube, "Magnifier Handle", new Vector3(0f, 0.012f, -0.05f), new Vector3(0.03f, 0.022f, 0.13f), Black, glass, false, 0.5f);
        return glass;
    }

    // A big black torch lying on its side
    public static Transform Torch(Transform parent, Vector3 position, float yaw, string name = "Torch")
    {
        Transform torch = new GameObject(name).transform;
        torch.SetParent(parent, false);
        torch.localPosition = position;
        torch.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Torch Metal", new Vector3(0f, 0.035f, 0f), new Vector3(0.06f, 0.1f, 0.06f), Black, new Vector3(90f, 0f, 0f), torch, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Torch Metal", new Vector3(0f, 0.045f, 0.12f), new Vector3(0.09f, 0.03f, 0.09f), Black, new Vector3(90f, 0f, 0f), torch, false, 0.6f);
        GameObject lens = Shapes.Part(PrimitiveType.Cylinder, "Torch Lens", new Vector3(0f, 0.045f, 0.152f), new Vector3(0.075f, 0.003f, 0.075f), new Color(1f, 0.95f, 0.7f), new Vector3(90f, 0f, 0f), torch, false, 0.9f);
        Shapes.Glow(lens, new Color(0.5f, 0.45f, 0.3f));
        Shapes.Part(PrimitiveType.Cube, "Torch Button", new Vector3(0f, 0.07f, 0.02f), new Vector3(0.02f, 0.012f, 0.03f), new Color(0.9f, 0.2f, 0.2f), torch, false, 0.5f);
        return torch;
    }

    // A potted plant: a big round pot with a bush of leaves in it
    public static void PottedPlant(Transform parent, Vector3 position, float size, int seed)
    {
        Transform plant = new GameObject("Potted Plant").transform;
        plant.SetParent(parent, false);
        plant.localPosition = position;
        plant.localScale = Vector3.one * size;
        Shapes.Part(PrimitiveType.Cylinder, "Plant Pot", new Vector3(0f, 0.25f, 0f), new Vector3(0.5f, 0.25f, 0.5f), new Color(0.75f, 0.45f, 0.3f), plant, true, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot Soil", new Vector3(0f, 0.5f, 0f), new Vector3(0.44f, 0.01f, 0.44f), new Color(0.3f, 0.2f, 0.12f), plant, false, 0.1f);
        System.Random r = new System.Random(seed);
        for (int i = 0; i < 9; i++)
        {
            float a = i * 40f;
            float tilt = 25f + (float)r.NextDouble() * 30f;
            Quaternion turn = Quaternion.Euler(-tilt, a, 0f);
            Vector3 dir = turn * Vector3.up;
            Shapes.Part(PrimitiveType.Sphere, "Plant Leaf", new Vector3(0f, 0.55f, 0f) + dir * 0.35f, new Vector3(0.16f, 0.55f, 0.05f), new Color(0.2f, 0.55f, 0.25f) * (0.85f + (float)r.NextDouble() * 0.3f), turn.eulerAngles, plant, false, 0.3f);
        }
    }
}
