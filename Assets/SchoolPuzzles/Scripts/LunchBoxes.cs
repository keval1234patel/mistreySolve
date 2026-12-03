using UnityEngine;

// The four lunches of "Lunch Box Mix-Up!", named after what is inside
public enum Lunch { Mango, Chicken, PeanutButter, Veggie }

// LunchBoxes builds the four lunch boxes. They all look exactly the same on the outside (the name stickers came off!),
// so they are built open, with their lids tipped back, to show what is inside. Each box is centred on its parent.
public static class LunchBoxes
{
    // ---------- Colours ----------
    static readonly Color BoxBlue = new Color(0.2f, 0.5f, 0.85f);
    static readonly Color Bread = new Color(0.95f, 0.85f, 0.6f);
    static readonly Color Crust = new Color(0.8f, 0.58f, 0.3f);
    static readonly Color CheeseYellow = new Color(1f, 0.85f, 0.3f);
    static readonly Color ChickenBrown = new Color(0.72f, 0.48f, 0.28f);
    static readonly Color PeanutButter = new Color(0.62f, 0.4f, 0.18f);
    static readonly Color Tortilla = new Color(0.95f, 0.88f, 0.65f);
    static readonly Color Lettuce = new Color(0.4f, 0.75f, 0.3f);
    static readonly Color MangoOrange = new Color(1f, 0.65f, 0.15f);
    static readonly Color AppleRed = new Color(0.85f, 0.12f, 0.12f);
    static readonly Color BananaYellow = new Color(1f, 0.88f, 0.25f);
    static readonly Color GrapePurple = new Color(0.45f, 0.2f, 0.5f);

    // The size of a lunch box (with its open lid standing up at the back)
    public static readonly Vector3 Size = new Vector3(0.24f, 0.16f, 0.18f);
    const float BoxHeight = 0.07f;

    // Its name in messages
    public static string NameOf(Lunch lunch)
    {
        switch (lunch)
        {
            case Lunch.Mango: return "the lunch box with mango";
            case Lunch.Chicken: return "the lunch box with a chicken sandwich";
            case Lunch.PeanutButter: return "the lunch box with a peanut butter sandwich";
            default: return "the lunch box with a veggie wrap";
        }
    }

    // What you see when you look inside
    public static string Inside(Lunch lunch)
    {
        switch (lunch)
        {
            case Lunch.Mango: return "mango slices and a cheese sandwich";
            case Lunch.Chicken: return "a big chicken sandwich and an apple";
            case Lunch.PeanutButter: return "a peanut butter sandwich and a banana";
            default: return "a veggie wrap (no meat, no nuts) and some grapes";
        }
    }

    // Build one open lunch box with its lunch inside
    public static void Build(Lunch lunch, Transform parent)
    {
        float bottom = -Size.y / 2f;
        // The box: a blue tray with sides, and its lid tipped open at the back
        Shapes.Part(PrimitiveType.Cube, "Lunch Box Paint", new Vector3(0f, bottom + 0.005f, 0f), new Vector3(Size.x, 0.01f, Size.z - 0.03f), BoxBlue, parent, false, 0.5f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Lunch Box Paint", new Vector3(side * (Size.x / 2f - 0.005f), bottom + BoxHeight / 2f, 0f), new Vector3(0.01f, BoxHeight, Size.z - 0.03f), BoxBlue, parent, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Lunch Box Paint", new Vector3(0f, bottom + BoxHeight / 2f, side * (Size.z / 2f - 0.02f)), new Vector3(Size.x, BoxHeight, 0.01f), BoxBlue, parent, false, 0.5f);
        }
        Shapes.Part(PrimitiveType.Cube, "Lunch Box Lid Paint", new Vector3(0f, bottom + BoxHeight + 0.06f, Size.z / 2f - 0.005f), new Vector3(Size.x, 0.012f, Size.z - 0.03f), BoxBlue * 0.9f, new Vector3(-80f, 0f, 0f), parent, false, 0.5f);

        // The lunch inside: a sandwich (or wrap) on the left and fruit on the right
        Vector3 left = new Vector3(-0.05f, bottom + 0.03f, 0f), right = new Vector3(0.065f, bottom + 0.03f, 0f);
        switch (lunch)
        {
            case Lunch.Mango:
                Sandwich(parent, left, CheeseYellow);
                for (int i = 0; i < 3; i++)
                    Shapes.Part(PrimitiveType.Sphere, "Mango Fruit", right + new Vector3(0f, 0f, -0.035f + i * 0.035f), new Vector3(0.07f, 0.025f, 0.03f), MangoOrange, new Vector3(0f, 20f, 0f), parent, false, 0.6f);
                break;
            case Lunch.Chicken:
                Sandwich(parent, left, ChickenBrown);
                for (int i = 0; i < 3; i++) // bits of chicken poking out
                    Shapes.Part(PrimitiveType.Sphere, "Chicken Crumb", left + new Vector3(-0.035f + i * 0.035f, 0.01f, -0.04f), new Vector3(0.025f, 0.015f, 0.02f), ChickenBrown, parent, false, 0.3f);
                Shapes.Part(PrimitiveType.Sphere, "Apple Fruit", right + new Vector3(0f, 0.01f, 0f), Vector3.one * 0.06f, AppleRed, parent, false, 0.7f);
                break;
            case Lunch.PeanutButter:
                Sandwich(parent, left, PeanutButter);
                Shapes.Part(PrimitiveType.Capsule, "Banana Fruit", right, new Vector3(0.03f, 0.06f, 0.03f), BananaYellow, new Vector3(90f, 15f, 0f), parent, false, 0.5f);
                break;
            default:
                Shapes.Part(PrimitiveType.Capsule, "Veggie Wrap Bread", left, new Vector3(0.05f, 0.06f, 0.05f), Tortilla, new Vector3(90f, 0f, 0f), parent, false, 0.2f);
                for (int end = -1; end <= 1; end += 2)
                    Shapes.Part(PrimitiveType.Sphere, "Wrap Lettuce Fruit", left + new Vector3(0f, 0.005f, end * 0.06f), new Vector3(0.045f, 0.035f, 0.015f), Lettuce, parent, false, 0.4f);
                for (int i = 0; i < 6; i++)
                    Shapes.Part(PrimitiveType.Sphere, "Grape Fruit", right + new Vector3((i % 2) * 0.022f - 0.011f, (i / 4) * 0.015f, (i / 2) * 0.022f - 0.022f), Vector3.one * 0.024f, GrapePurple, parent, false, 0.7f);
                break;
        }
    }

    // A square sandwich: two slices of bread with the filling showing between them
    static void Sandwich(Transform parent, Vector3 at, Color filling)
    {
        Shapes.Part(PrimitiveType.Cube, "Sandwich Bread", at + new Vector3(0f, -0.012f, 0f), new Vector3(0.09f, 0.012f, 0.09f), Bread, parent, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Sandwich Filling Bread", at, new Vector3(0.094f, 0.012f, 0.094f), filling, parent, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Sandwich Bread", at + new Vector3(0f, 0.012f, 0f), new Vector3(0.09f, 0.012f, 0.09f), Bread, parent, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Sandwich Crust Bread", at + new Vector3(0f, 0.019f, 0f), new Vector3(0.092f, 0.002f, 0.092f), Crust, parent, false, 0.1f);
    }
}
