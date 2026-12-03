using UnityEngine;

// The six flower seedlings of "Planting Day!"
public enum Seedling { Sunflower, Tulip, Bluebell, Lavender, Marigold, Daisy }

// Seedlings builds a flower seedling in a little terracotta pot, and the matching picture for its marker stick.
// A seedling is built standing up, centred on its parent; its pot and its plant are kept in two groups,
// so the pot can disappear and the plant can grow once it is planted (see SeedlingGrowth).
public static class Seedlings
{
    // ---------- Colours ----------
    static readonly Color Terracotta = new Color(0.76f, 0.42f, 0.26f);
    static readonly Color PotSoil = new Color(0.25f, 0.17f, 0.1f);
    static readonly Color Stem = new Color(0.3f, 0.55f, 0.2f);
    static readonly Color LeafGreen = new Color(0.32f, 0.62f, 0.25f);
    public static readonly Color SunflowerYellow = new Color(1f, 0.82f, 0.1f);
    static readonly Color SunflowerBrown = new Color(0.4f, 0.24f, 0.1f);
    public static readonly Color TulipRed = new Color(0.9f, 0.12f, 0.15f);
    public static readonly Color BluebellBlue = new Color(0.3f, 0.45f, 0.95f);
    public static readonly Color LavenderPurple = new Color(0.6f, 0.4f, 0.85f);
    public static readonly Color MarigoldOrange = new Color(1f, 0.55f, 0.1f);
    static readonly Color DaisyYellow = new Color(1f, 0.85f, 0.2f);

    const float PotHeight = 0.1f, PotWidth = 0.12f;

    // Its name in messages, e.g. "the sunflower"
    public static string NameOf(Seedling flower) => "the " + flower.ToString().ToLower();

    // Its name on its marker stick, e.g. "SUNFLOWER"
    public static string MarkerWord(Seedling flower) => flower.ToString().ToUpper();

    // What it looks like, in words a child can picture
    public static string LookOf(Seedling flower)
    {
        switch (flower)
        {
            case Seedling.Sunflower: return "a BIG, tall yellow flower with a brown middle";
            case Seedling.Tulip: return "a red cup-shaped flower";
            case Seedling.Bluebell: return "little blue bells hanging down";
            case Seedling.Lavender: return "thin purple spikes";
            case Seedling.Marigold: return "a round, fluffy orange flower";
            default: return "a SMALL white flower with a yellow middle";
        }
    }

    // How tall the pot and its plant are together (metres)
    public static float HeightOf(Seedling flower)
    {
        switch (flower)
        {
            case Seedling.Sunflower: return 0.55f;
            case Seedling.Tulip: return 0.34f;
            case Seedling.Bluebell: return 0.3f;
            case Seedling.Lavender: return 0.32f;
            case Seedling.Marigold: return 0.28f;
            default: return 0.22f;
        }
    }

    // The box it fits in (metres)
    public static Vector3 SizeOf(Seedling flower) => new Vector3(Mathf.Max(PotWidth, flower == Seedling.Sunflower ? 0.2f : 0.14f), HeightOf(flower), PotWidth + 0.02f);

    // Build the seedling in its pot inside "parent". Returns the pot (which disappears once planted) and the plant (which grows).
    public static void Build(Seedling flower, Transform parent, out GameObject pot, out Transform plant)
    {
        float bottom = -HeightOf(flower) / 2f;

        Transform potGroup = new GameObject("Seedling Pot").transform;
        potGroup.SetParent(parent, false);
        potGroup.localPosition = new Vector3(0f, bottom, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Plant Pot", new Vector3(0f, PotHeight / 2f, 0f), new Vector3(PotWidth, PotHeight / 2f, PotWidth), Terracotta, potGroup, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Plant Pot", new Vector3(0f, PotHeight, 0f), new Vector3(PotWidth + 0.02f, 0.012f, PotWidth + 0.02f), Terracotta * 1.05f, potGroup, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot Soil", new Vector3(0f, PotHeight + 0.01f, 0f), new Vector3(PotWidth - 0.01f, 0.004f, PotWidth - 0.01f), PotSoil, potGroup, false, 0.05f);
        pot = potGroup.gameObject;

        // The plant grows from the top of the pot's soil (its pivot is there, so it grows upwards)
        plant = new GameObject("Seedling Plant").transform;
        plant.SetParent(parent, false);
        plant.localPosition = new Vector3(0f, bottom + PotHeight + 0.01f, 0f);
        float plantHeight = HeightOf(flower) - PotHeight - 0.01f;
        BuildPlant(flower, plant, plantHeight);
    }

    // The stem, two leaves and the flower on top
    static void BuildPlant(Seedling flower, Transform plant, float height)
    {
        float stemTop = height * (flower == Seedling.Bluebell ? 0.9f : 0.75f);
        if (flower != Seedling.Lavender)
            Shapes.Part(PrimitiveType.Cylinder, "Stem", new Vector3(0f, stemTop / 2f, 0f), new Vector3(0.012f, stemTop / 2f, 0.012f), Stem, plant, false, 0.2f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Plant Leaves", new Vector3(side * 0.03f, stemTop * 0.3f, 0f), new Vector3(0.05f, 0.016f, 0.025f), LeafGreen, new Vector3(0f, 0f, side * -25f), plant, false, 0.2f);

        Vector3 head = new Vector3(0f, stemTop, 0f);
        switch (flower)
        {
            case Seedling.Sunflower:
                // A big flat yellow flower facing forward, with a brown middle
                for (int i = 0; i < 10; i++)
                {
                    Quaternion turn = Quaternion.Euler(0f, 0f, i * 36f);
                    Shapes.Part(PrimitiveType.Sphere, "Flower Petal", head + turn * new Vector3(0f, 0.055f, 0f) + new Vector3(0f, 0.04f, -0.01f), new Vector3(0.035f, 0.06f, 0.01f), SunflowerYellow, turn.eulerAngles, plant, false, 0.3f);
                }
                Shapes.Part(PrimitiveType.Sphere, "Flower Middle", head + new Vector3(0f, 0.04f, -0.018f), new Vector3(0.07f, 0.07f, 0.025f), SunflowerBrown, plant, false, 0.3f);
                break;
            case Seedling.Tulip:
                // A red cup of three petals
                for (int i = 0; i < 3; i++)
                    Shapes.Part(PrimitiveType.Sphere, "Flower Petal", head + Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0.012f, 0.035f, 0f), new Vector3(0.035f, 0.07f, 0.035f), TulipRed, plant, false, 0.4f);
                break;
            case Seedling.Bluebell:
                // Little blue bells hanging from a bent tip
                for (int i = 0; i < 4; i++)
                    Shapes.Part(PrimitiveType.Sphere, "Flower Petal", head + new Vector3(0.025f + i * 0.012f, -0.02f - i * 0.03f, 0f), new Vector3(0.028f, 0.035f, 0.028f), BluebellBlue, plant, false, 0.4f);
                Shapes.Part(PrimitiveType.Cylinder, "Stem", head + new Vector3(0.02f, -0.02f, 0f), new Vector3(0.008f, 0.03f, 0.008f), Stem, new Vector3(0f, 0f, -40f), plant, false, 0.2f);
                break;
            case Seedling.Lavender:
                // Three thin stems, each with a purple spike
                for (int i = -1; i <= 1; i++)
                {
                    Vector3 top = new Vector3(i * 0.025f, height * 0.6f, 0f);
                    Shapes.Part(PrimitiveType.Cylinder, "Stem", top / 2f, new Vector3(0.008f, top.y / 2f, 0.008f), Stem, new Vector3(0f, 0f, -i * 6f), plant, false, 0.2f);
                    Shapes.Part(PrimitiveType.Capsule, "Flower Petal", top + new Vector3(0f, 0.04f, 0f), new Vector3(0.022f, 0.05f, 0.022f), LavenderPurple, plant, false, 0.3f);
                }
                break;
            case Seedling.Marigold:
                // A round, fluffy orange pompom
                Shapes.Part(PrimitiveType.Sphere, "Flower Petal", head + new Vector3(0f, 0.03f, 0f), new Vector3(0.075f, 0.065f, 0.075f), MarigoldOrange, plant, false, 0.2f);
                Shapes.Part(PrimitiveType.Sphere, "Flower Petal", head + new Vector3(0f, 0.05f, 0f), new Vector3(0.05f, 0.04f, 0.05f), MarigoldOrange * 1.08f, plant, false, 0.2f);
                break;
            default:
                // A small white daisy with a yellow middle
                for (int i = 0; i < 8; i++)
                {
                    Quaternion turn = Quaternion.Euler(0f, 0f, i * 45f);
                    Shapes.Part(PrimitiveType.Sphere, "Flower Petal", head + turn * new Vector3(0f, 0.022f, 0f) + new Vector3(0f, 0.02f, -0.005f), new Vector3(0.014f, 0.03f, 0.006f), Color.white, turn.eulerAngles, plant, false, 0.3f);
                }
                Shapes.Part(PrimitiveType.Sphere, "Flower Middle", head + new Vector3(0f, 0.02f, -0.008f), new Vector3(0.02f, 0.02f, 0.01f), DaisyYellow, plant, false, 0.3f);
                break;
        }
    }

    // The flower's picture on its marker stick (flat, in the marker's own space, around "at")
    public static void DrawMarkerPicture(Seedling flower, Transform marker, Vector3 at)
    {
        Color petal; Color middle; float size;
        switch (flower)
        {
            case Seedling.Sunflower: petal = SunflowerYellow; middle = SunflowerBrown; size = 0.08f; break;
            case Seedling.Tulip: petal = TulipRed; middle = TulipRed * 0.8f; size = 0.06f; break;
            case Seedling.Bluebell: petal = BluebellBlue; middle = BluebellBlue * 0.8f; size = 0.055f; break;
            case Seedling.Lavender: petal = LavenderPurple; middle = LavenderPurple * 0.85f; size = 0.055f; break;
            case Seedling.Marigold: petal = MarigoldOrange; middle = MarigoldOrange * 0.85f; size = 0.065f; break;
            default: petal = Color.white; middle = DaisyYellow; size = 0.045f; break;
        }
        // A stalk, a round flower and its middle (painted, so they glow with the marker)
        Shapes.Part(PrimitiveType.Cube, "Marker Picture Paint", at + new Vector3(0f, -size * 0.7f, 0f), new Vector3(0.006f, size, 0.003f), Stem, marker, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Marker Picture Paint", at, new Vector3(size, size, 0.004f), petal, marker, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Marker Picture Paint", at + new Vector3(0f, 0f, -0.002f), new Vector3(size * 0.4f, size * 0.4f, 0.004f), middle, marker, false, 0.3f);
    }
}
