using UnityEngine;

// The things blown out of the rubbish bag in "Recycling Rescue!" (JarGlass and JarLid are the two parts of the jam jar)
public enum Recyclable { Newspaper, CerealBox, PlasticBottle, TinCan, GlassBottle, BananaPeel, EggShells, GrassCuttings, JamJar, JarGlass, JarLid }

// Recyclables builds the rubbish from simple shapes, each centred on its parent and standing up
// (bottles and cans are laid on their side by the puzzle). Part names include words like "Paper", "Glass",
// "Tin", "Fruit" or "Crumb" so the texture system leaves their colours alone.
public static class Recyclables
{
    // ---------- Colours ----------
    static readonly Color NewsGrey = new Color(0.9f, 0.89f, 0.85f);
    static readonly Color InkGrey = new Color(0.35f, 0.35f, 0.38f);
    static readonly Color CardOrange = new Color(1f, 0.6f, 0.15f);
    static readonly Color PlasticBlue = new Color(0.55f, 0.8f, 0.97f);
    static readonly Color CapBlue = new Color(0.15f, 0.4f, 0.85f);
    static readonly Color TinSilver = new Color(0.78f, 0.8f, 0.83f);
    static readonly Color TinLabelRed = new Color(0.85f, 0.2f, 0.15f);
    static readonly Color BottleGreen = new Color(0.2f, 0.55f, 0.3f);
    static readonly Color PeelYellow = new Color(0.98f, 0.85f, 0.3f);
    static readonly Color ShellCream = new Color(0.96f, 0.9f, 0.8f);
    static readonly Color Grass = new Color(0.35f, 0.6f, 0.22f);
    static readonly Color JarGlassColour = new Color(0.85f, 0.95f, 0.95f);
    static readonly Color JamRed = new Color(0.6f, 0.05f, 0.12f);
    static readonly Color LidGold = new Color(0.9f, 0.72f, 0.25f);

    // How see-through glass and plastic are
    const float GlassAlpha = 0.6f, PlasticAlpha = 0.55f;

    // Its name in messages, e.g. "the newspaper"
    public static string NameOf(Recyclable thing)
    {
        switch (thing)
        {
            case Recyclable.Newspaper: return "the newspaper";
            case Recyclable.CerealBox: return "the flat cereal box";
            case Recyclable.PlasticBottle: return "the plastic bottle";
            case Recyclable.TinCan: return "the tin can";
            case Recyclable.GlassBottle: return "the glass bottle";
            case Recyclable.BananaPeel: return "the banana peel";
            case Recyclable.EggShells: return "the egg shells";
            case Recyclable.GrassCuttings: return "the grass cuttings";
            case Recyclable.JamJar: return "the jam jar";
            case Recyclable.JarGlass: return "the glass jar";
            default: return "the metal lid";
        }
    }

    // The box it fits in, standing up: width (X), height (Y) and depth (Z), in metres
    public static Vector3 SizeOf(Recyclable thing)
    {
        switch (thing)
        {
            case Recyclable.Newspaper: return new Vector3(0.3f, 0.03f, 0.22f);
            case Recyclable.CerealBox: return new Vector3(0.3f, 0.02f, 0.22f);
            case Recyclable.PlasticBottle: return new Vector3(0.07f, 0.27f, 0.07f);
            case Recyclable.TinCan: return new Vector3(0.08f, 0.11f, 0.08f);
            case Recyclable.GlassBottle: return new Vector3(0.08f, 0.3f, 0.08f);
            case Recyclable.BananaPeel: return new Vector3(0.2f, 0.04f, 0.2f);
            case Recyclable.EggShells: return new Vector3(0.14f, 0.04f, 0.12f);
            case Recyclable.GrassCuttings: return new Vector3(0.3f, 0.08f, 0.25f);
            case Recyclable.JamJar: return new Vector3(0.1f, 0.13f, 0.1f);
            case Recyclable.JarGlass: return new Vector3(0.1f, 0.11f, 0.1f);
            default: return new Vector3(0.1f, 0.03f, 0.1f);
        }
    }

    // Build one thing inside "parent"
    public static void Build(Recyclable thing, Transform parent)
    {
        switch (thing)
        {
            case Recyclable.Newspaper: BuildNewspaper(parent); break;
            case Recyclable.CerealBox: BuildFlatBox(parent); break;
            case Recyclable.PlasticBottle: BuildPlasticBottle(parent); break;
            case Recyclable.TinCan: BuildTinCan(parent); break;
            case Recyclable.GlassBottle: BuildGlassBottle(parent); break;
            case Recyclable.BananaPeel: BuildBananaPeel(parent); break;
            case Recyclable.EggShells: BuildEggShells(parent); break;
            case Recyclable.GrassCuttings: BuildGrassCuttings(parent); break;
            case Recyclable.JamJar: BuildJar(parent, true); break;
            case Recyclable.JarGlass: BuildJar(parent, false); break;
            default: BuildLid(parent, Vector3.zero); break;
        }
    }

    // A folded newspaper lying flat, with a headline and lines of print on top
    static void BuildNewspaper(Transform p)
    {
        Shapes.Part(PrimitiveType.Cube, "Newspaper", Vector3.zero, new Vector3(0.3f, 0.025f, 0.22f), NewsGrey, p, false, 0.1f);
        Transform top = SchoolProps.FlatOn(p, "Newspaper Words", new Vector3(0f, 0.0135f, 0f), 0f);
        SchoolProps.Write(top, "DAILY NEWS", new Vector2(0f, 0.07f), 0.03f, InkGrey);
        for (int line = 0; line < 4; line++)
            Shapes.Part(PrimitiveType.Cube, "Newspaper Print Line", new Vector3(0f, 0.0135f, 0.02f - line * 0.03f), new Vector3(0.24f, 0.001f, 0.008f), InkGrey, p, false, 0.1f);
    }

    // A cereal box squashed flat (ready for recycling)
    static void BuildFlatBox(Transform p)
    {
        Shapes.Part(PrimitiveType.Cube, "Cereal Box Paper", Vector3.zero, new Vector3(0.3f, 0.015f, 0.22f), CardOrange, p, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cereal Panel Paper", new Vector3(0f, 0.0085f, 0.02f), new Vector3(0.2f, 0.002f, 0.1f), Color.white, p, false, 0.3f);
        Transform top = SchoolProps.FlatOn(p, "Cereal Words", new Vector3(0f, 0.0105f, 0.02f), 0f);
        SchoolProps.Write(top, "FLAKES", Vector2.zero, 0.035f, new Color(0.8f, 0.15f, 0.1f));
    }

    // A see-through plastic drinks bottle with a blue cap
    static void BuildPlasticBottle(Transform p)
    {
        GameObject body = Shapes.Part(PrimitiveType.Cylinder, "Plastic Bottle", new Vector3(0f, -0.03f, 0f), new Vector3(0.07f, 0.1f, 0.07f), PlasticBlue, p, false, 0.9f);
        Shapes.SeeThrough(body, PlasticAlpha);
        GameObject neck = Shapes.Part(PrimitiveType.Sphere, "Plastic Bottle", new Vector3(0f, 0.075f, 0f), new Vector3(0.07f, 0.07f, 0.07f), PlasticBlue, p, false, 0.9f);
        Shapes.SeeThrough(neck, PlasticAlpha);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", new Vector3(0f, 0.12f, 0f), new Vector3(0.032f, 0.015f, 0.032f), CapBlue, p, false, 0.5f);
    }

    // A silver tin can with a red label round it
    static void BuildTinCan(Transform p)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Tin Can", Vector3.zero, new Vector3(0.075f, 0.055f, 0.075f), TinSilver, p, false, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Tin Can Label", Vector3.zero, new Vector3(0.077f, 0.035f, 0.077f), TinLabelRed, p, false, 0.4f);
    }

    // A green glass bottle: a round body, sloping shoulders and a long neck
    static void BuildGlassBottle(Transform p)
    {
        GameObject body = Shapes.Part(PrimitiveType.Cylinder, "Glass Bottle", new Vector3(0f, -0.06f, 0f), new Vector3(0.075f, 0.09f, 0.075f), BottleGreen, p, false, 0.95f);
        Shapes.SeeThrough(body, GlassAlpha);
        GameObject shoulders = Shapes.Part(PrimitiveType.Sphere, "Glass Bottle", new Vector3(0f, 0.03f, 0f), new Vector3(0.075f, 0.07f, 0.075f), BottleGreen, p, false, 0.95f);
        Shapes.SeeThrough(shoulders, GlassAlpha);
        GameObject neck = Shapes.Part(PrimitiveType.Cylinder, "Glass Bottle", new Vector3(0f, 0.1f, 0f), new Vector3(0.028f, 0.05f, 0.028f), BottleGreen, p, false, 0.95f);
        Shapes.SeeThrough(neck, GlassAlpha);
    }

    // A banana peel lying flat: three yellow strips spread out like a star, with a brown stalk
    static void BuildBananaPeel(Transform p)
    {
        for (int i = 0; i < 3; i++)
        {
            Quaternion turn = Quaternion.Euler(0f, i * 120f, 0f);
            Shapes.Part(PrimitiveType.Capsule, "Banana Peel Fruit", turn * new Vector3(0f, 0f, 0.05f), new Vector3(0.04f, 0.055f, 0.015f), PeelYellow, (turn * Quaternion.Euler(80f, 0f, 0f)).eulerAngles, p, false, 0.4f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Banana Stalk Fruit", new Vector3(0f, 0.012f, 0f), new Vector3(0.022f, 0.012f, 0.022f), new Color(0.4f, 0.28f, 0.12f), p, false, 0.3f);
    }

    // A few cracked half egg shells
    static void BuildEggShells(Transform p)
    {
        Vector3[] spots = { new Vector3(-0.035f, 0f, 0.02f), new Vector3(0.035f, 0f, 0.03f), new Vector3(0.01f, 0f, -0.035f), new Vector3(-0.04f, 0f, -0.03f) };
        for (int i = 0; i < spots.Length; i++)
            Shapes.Part(PrimitiveType.Sphere, "Egg Shell Crumb", spots[i], new Vector3(0.05f, 0.03f, 0.045f), ShellCream, new Vector3(i * 20f, i * 70f, 0f), p, false, 0.3f);
    }

    // A small heap of freshly cut grass
    static void BuildGrassCuttings(Transform p)
    {
        System.Random random = new System.Random(11);
        for (int i = 0; i < 9; i++)
        {
            Vector3 spot = new Vector3(((float)random.NextDouble() - 0.5f) * 0.2f, -0.015f + (float)random.NextDouble() * 0.03f, ((float)random.NextDouble() - 0.5f) * 0.15f);
            Color shade = Grass * (0.85f + (float)random.NextDouble() * 0.3f);
            Shapes.Part(PrimitiveType.Sphere, "Grass Cuttings", spot, new Vector3(0.1f, 0.05f, 0.09f), shade, p, false, 0.1f);
        }
    }

    // A glass jam jar with a white label (and a golden metal lid when "withLid"; a little jam is left at the bottom)
    static void BuildJar(Transform p, bool withLid)
    {
        GameObject glass = Shapes.Part(PrimitiveType.Cylinder, "Jam Jar Glass", new Vector3(0f, -0.01f, 0f), new Vector3(0.09f, 0.05f, 0.09f), JarGlassColour, p, false, 0.95f);
        Shapes.SeeThrough(glass, GlassAlpha);
        Shapes.Part(PrimitiveType.Cylinder, "Jam Left", new Vector3(0f, -0.045f, 0f), new Vector3(0.08f, 0.012f, 0.08f), JamRed, p, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Jam Jar Label", new Vector3(0f, -0.01f, 0f), new Vector3(0.092f, 0.02f, 0.092f), Color.white, p, false, 0.2f);
        if (withLid) BuildLid(p, new Vector3(0f, 0.05f, 0f));
    }

    // The jar's golden metal screw lid
    static void BuildLid(Transform p, Vector3 at)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Jar Lid Tin", at, new Vector3(0.096f, 0.012f, 0.096f), LidGold, p, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Jar Lid Tin", at + new Vector3(0f, 0.013f, 0f), new Vector3(0.07f, 0.002f, 0.07f), LidGold * 0.9f, p, false, 0.8f);
    }
}
