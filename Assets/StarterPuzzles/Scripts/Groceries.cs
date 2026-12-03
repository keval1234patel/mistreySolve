using UnityEngine;

// The eight things from the shopping bags in "Pack Away the Shopping!"
public enum Grocery { Milk, Cheese, Eggs, IceCream, Apples, Bananas, Cereal, Bread }

// Groceries builds the shopping from simple shapes. Each thing is built standing up, centred on its parent,
// with its front facing -Z (so its writing faces whoever is looking at that side).
// Part names include words like "Paper", "Label", "Fruit" or "Cream" so the texture system leaves their colours alone.
public static class Groceries
{
    // ---------- Colours ----------
    static readonly Color MilkBlue = new Color(0.25f, 0.5f, 0.9f);
    static readonly Color CheeseYellow = new Color(1f, 0.82f, 0.25f);
    static readonly Color EggBox = new Color(0.82f, 0.76f, 0.62f);
    static readonly Color IceCreamPink = new Color(1f, 0.7f, 0.8f);
    static readonly Color AppleRed = new Color(0.85f, 0.12f, 0.12f);
    static readonly Color AppleGreen = new Color(0.5f, 0.8f, 0.2f);
    static readonly Color BananaYellow = new Color(1f, 0.88f, 0.25f);
    static readonly Color CerealOrange = new Color(1f, 0.58f, 0.12f);
    static readonly Color BreadGold = new Color(0.86f, 0.62f, 0.3f);
    static readonly Color BreadCrust = new Color(0.72f, 0.45f, 0.2f);
    static readonly Color StemBrown = new Color(0.4f, 0.25f, 0.12f);

    // Its name in messages, e.g. "the milk"
    public static string NameOf(Grocery thing)
    {
        switch (thing)
        {
            case Grocery.Milk: return "the milk";
            case Grocery.Cheese: return "the cheese";
            case Grocery.Eggs: return "the eggs";
            case Grocery.IceCream: return "the ice cream";
            case Grocery.Apples: return "the apples";
            case Grocery.Bananas: return "the bananas";
            case Grocery.Cereal: return "the cereal";
            default: return "the bread";
        }
    }

    // The box it fits in: width (X), height (Y) and depth (Z), in metres
    public static Vector3 SizeOf(Grocery thing)
    {
        switch (thing)
        {
            case Grocery.Milk: return new Vector3(0.1f, 0.26f, 0.1f);
            case Grocery.Cheese: return new Vector3(0.16f, 0.07f, 0.11f);
            case Grocery.Eggs: return new Vector3(0.22f, 0.1f, 0.11f);
            case Grocery.IceCream: return new Vector3(0.16f, 0.11f, 0.16f);
            case Grocery.Apples: return new Vector3(0.17f, 0.13f, 0.15f);
            case Grocery.Bananas: return new Vector3(0.22f, 0.08f, 0.13f);
            case Grocery.Cereal: return new Vector3(0.2f, 0.28f, 0.07f);
            default: return new Vector3(0.28f, 0.15f, 0.13f);
        }
    }

    // Build one thing inside "parent"
    public static void Build(Grocery thing, Transform parent)
    {
        switch (thing)
        {
            case Grocery.Milk: BuildMilk(parent); break;
            case Grocery.Cheese: BuildCheese(parent); break;
            case Grocery.Eggs: BuildEggs(parent); break;
            case Grocery.IceCream: BuildIceCream(parent); break;
            case Grocery.Apples: BuildApples(parent); break;
            case Grocery.Bananas: BuildBananas(parent); break;
            case Grocery.Cereal: BuildCereal(parent); break;
            default: BuildBread(parent); break;
        }
    }

    // Words printed on the front of a packet
    static void Print(Transform parent, string words, Vector3 front, float letterHeight, Color colour)
    {
        Transform face = SchoolProps.OnSurface(parent, "Packet Words", front, Vector3.back);
        SchoolProps.Write(face, words, Vector2.zero, letterHeight, colour);
    }

    // A milk carton: white with a blue band, a pointed top and "MILK" on the front
    static void BuildMilk(Transform p)
    {
        Shapes.Part(PrimitiveType.Cube, "Milk Carton Paper", new Vector3(0f, -0.04f, 0f), new Vector3(0.09f, 0.18f, 0.09f), Color.white, p, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Milk Band Paper", new Vector3(0f, -0.08f, 0f), new Vector3(0.092f, 0.05f, 0.092f), MilkBlue, p, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Milk Top Paper", new Vector3(0f, 0.075f, 0f), new Vector3(0.064f, 0.064f, 0.09f), Color.white, new Vector3(0f, 0f, 45f), p, false, 0.3f);
        Print(p, "MILK", new Vector3(0f, -0.01f, -0.046f), 0.03f, MilkBlue);
    }

    // A block of yellow cheese with holes
    static void BuildCheese(Transform p)
    {
        Shapes.Part(PrimitiveType.Cube, "Cheese Block Label", Vector3.zero, new Vector3(0.16f, 0.07f, 0.11f), CheeseYellow, p, false, 0.3f);
        Vector3[] holes = { new Vector3(-0.04f, 0.01f, -0.054f), new Vector3(0.03f, -0.015f, -0.054f), new Vector3(0.05f, 0.035f, 0.02f), new Vector3(-0.03f, 0.035f, -0.02f) };
        foreach (Vector3 hole in holes)
            Shapes.Part(PrimitiveType.Sphere, "Cheese Hole", hole, Vector3.one * 0.022f, CheeseYellow * 0.8f, p, false, 0.2f);
    }

    // A box of six eggs (you can see the egg bumps on its lid)
    static void BuildEggs(Transform p)
    {
        Shapes.Part(PrimitiveType.Cube, "Egg Box Paper", new Vector3(0f, -0.02f, 0f), new Vector3(0.22f, 0.06f, 0.11f), EggBox, p, false, 0.1f);
        for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Sphere, "Egg Box Bump Paper", new Vector3(x * 0.07f, 0.012f, z * 0.027f), new Vector3(0.06f, 0.05f, 0.045f), EggBox, p, false, 0.1f);
        Print(p, "EGGS", new Vector3(0f, -0.02f, -0.056f), 0.028f, new Color(0.5f, 0.3f, 0.15f));
    }

    // A pink tub of strawberry ice cream with a white lid and a chocolate stripe
    static void BuildIceCream(Transform p)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Ice Cream Tub", new Vector3(0f, -0.01f, 0f), new Vector3(0.15f, 0.045f, 0.15f), IceCreamPink, p, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Ice Cream Stripe", new Vector3(0f, -0.01f, 0f), new Vector3(0.153f, 0.012f, 0.153f), new Color(0.4f, 0.22f, 0.1f), p, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Ice Cream Lid", new Vector3(0f, 0.04f, 0f), new Vector3(0.158f, 0.008f, 0.158f), Color.white, p, false, 0.5f);
    }

    // Four apples (three red, one green) in a little heap
    static void BuildApples(Transform p)
    {
        Vector3[] spots = { new Vector3(-0.04f, -0.025f, 0.02f), new Vector3(0.042f, -0.025f, 0.03f), new Vector3(0f, -0.025f, -0.038f), new Vector3(0.005f, 0.03f, 0.005f) };
        for (int i = 0; i < spots.Length; i++)
        {
            Shapes.Part(PrimitiveType.Sphere, "Apples", spots[i], Vector3.one * 0.075f, i == 3 ? AppleGreen : AppleRed, p, false, 0.7f);
            Shapes.Part(PrimitiveType.Cylinder, "Apple Stem", spots[i] + new Vector3(0f, 0.04f, 0f), new Vector3(0.006f, 0.01f, 0.006f), StemBrown, p, false, 0.2f);
        }
    }

    // A bunch of three bananas, fanned out, with brown tips
    static void BuildBananas(Transform p)
    {
        for (int i = -1; i <= 1; i++)
        {
            Vector3 spot = new Vector3(0f, -0.005f + Mathf.Abs(i) * 0.005f, i * 0.035f);
            Shapes.Part(PrimitiveType.Capsule, "Banana Fruit", spot, new Vector3(0.04f, 0.1f, 0.04f), BananaYellow, new Vector3(0f, i * 12f, 78f), p, false, 0.5f);
            Shapes.Part(PrimitiveType.Sphere, "Banana Tip Fruit", spot + new Vector3(0.1f, 0.02f, i * 0.02f), Vector3.one * 0.015f, StemBrown, p, false, 0.3f);
        }
    }

    // A tall, bright box of cereal with a white panel on the front
    static void BuildCereal(Transform p)
    {
        Shapes.Part(PrimitiveType.Cube, "Cereal Box", Vector3.zero, new Vector3(0.2f, 0.28f, 0.07f), CerealOrange, p, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cereal Panel Paper", new Vector3(0f, 0.05f, -0.036f), new Vector3(0.16f, 0.1f, 0.002f), Color.white, p, false, 0.3f);
        Print(p, "CRUNCHY\nFLAKES", new Vector3(0f, 0.05f, -0.038f), 0.03f, new Color(0.8f, 0.15f, 0.1f));
        SchoolProps.Blobs(p, new Vector3(0f, -0.07f, -0.037f), new Vector3(0.1f, 0.05f, 0.002f), 6, 0.022f, new Color(1f, 0.85f, 0.4f), 0.3f, 4);
    }

    // A loaf of bread: a golden base with a rounded, darker crust on top and three cuts across it
    static void BuildBread(Transform p)
    {
        Shapes.Part(PrimitiveType.Cube, "Bread", new Vector3(0f, -0.035f, 0f), new Vector3(0.26f, 0.08f, 0.12f), BreadGold, p, false, 0.2f);
        Shapes.Part(PrimitiveType.Capsule, "Bread Crust", new Vector3(0f, 0.005f, 0f), new Vector3(0.12f, 0.13f, 0.12f), BreadCrust, new Vector3(0f, 0f, 90f), p, false, 0.3f);
        for (int i = -1; i <= 1; i++)
            Shapes.Part(PrimitiveType.Cube, "Bread Cut", new Vector3(i * 0.07f, 0.062f, 0f), new Vector3(0.012f, 0.006f, 0.08f), BreadGold * 1.1f, new Vector3(0f, 30f, 0f), p, false, 0.2f);
    }
}
