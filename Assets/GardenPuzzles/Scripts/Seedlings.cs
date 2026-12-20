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

    // The stem, the leaves and the flower on top (shapes from PlantSculpture, so they look like real flowers)
    static void BuildPlant(Seedling flower, Transform plant, float height)
    {
        float stemTop = height * (flower == Seedling.Bluebell ? 0.9f : 0.75f);
        Vector3 head = new Vector3(0f, stemTop, 0f);
        PlantSculpture green = new PlantSculpture(), petals = new PlantSculpture(), middle = new PlantSculpture();

        if (flower != Seedling.Lavender) green.AddTube(new[] { Vector3.zero, head }, 0.006f, 0.005f, 7);
        bool longLeaves = flower == Seedling.Tulip || flower == Seedling.Bluebell;
        for (int i = 0; i < 4; i++)
        {
            if (longLeaves) green.AddCurvedLeaf(Vector3.zero, i * 90f + 45f, 80f, 25f, stemTop * 0.75f, 0.011f, 0.42f, 0f, 0.6f);
            else green.AddCurvedLeaf(new Vector3(0f, stemTop * (0.15f + i * 0.14f), 0f), i * 180f + 90f + i * 15f, 50f, -10f, 0.06f - i * 0.006f, 0.015f, 0.45f, 0f, 0.4f);
        }

        Color petalColor, middleColor = DaisyYellow;
        switch (flower)
        {
            case Seedling.Sunflower:
                // A big flat yellow flower facing forward: two rings of pointed petals round a brown middle
                AddFacingPetals(petals, head + new Vector3(0f, 0.04f, -0.008f), 14, 0f, 0.085f, 0.013f, -9f);
                AddFacingPetals(petals, head + new Vector3(0f, 0.04f, -0.011f), 14, 13f, 0.074f, 0.012f, -1f);
                middle.AddDome(head + new Vector3(0f, 0.04f, -0.012f), Vector3.back, 0.034f, 0.015f);
                green.AddTube(PlantSculpture.Arch(head, head + new Vector3(0f, 0.045f, 0.012f), head + new Vector3(0f, 0.04f, -0.008f)), 0.005f, 0.005f, 7);
                green.AddDome(head + new Vector3(0f, 0.04f, -0.007f), Vector3.forward, 0.026f, 0.012f);
                petalColor = SunflowerYellow;
                middleColor = SunflowerBrown;
                break;
            case Seedling.Tulip:
                // A red cup of six petals
                GardenPlants.AddTulipCup(petals, head, 0.95f, 98f);
                petalColor = TulipRed;
                break;
            case Seedling.Bluebell:
                // Little blue bells hanging from a bent tip
                green.AddTube(PlantSculpture.Arch(head, head + new Vector3(0.015f, 0.025f, 0f), head + new Vector3(0.062f, -0.055f, 0f)), 0.004f, 0.002f);
                for (int i = 0; i < 5; i++)
                {
                    Vector3 top = head + new Vector3(0.012f + i * 0.012f, 0.006f - i * 0.02f, (i % 2 - 0.5f) * 0.02f);
                    petals.AddTurned(top, Vector3.down, new[] { 0f, 0.004f, 0.018f, 0.028f, 0.034f }, new[] { 0.002f, 0.009f, 0.012f, 0.013f, 0.019f });
                    middle.AddDome(top + Vector3.down * 0.034f, Vector3.down, 0.005f, 0.008f);
                }
                petalColor = BluebellBlue;
                break;
            case Seedling.Lavender:
                // Thin stems, each with a spike of many tiny purple flowers
                for (int i = 0; i < 5; i++)
                {
                    Vector3 top = new Vector3((i - 2) * 0.017f, height * (0.62f - Mathf.Abs(i - 2) * 0.05f), (i % 2 - 0.5f) * 0.02f);
                    green.AddTube(new[] { new Vector3((i - 2) * 0.004f, 0f, 0f), top }, 0.003f, 0.002f);
                    for (int ring = 0; ring < 6; ring++)
                        for (int n = 0; n < 5; n++)
                        {
                            Vector3 outward = PlantSculpture.Direction(n * 72f + ring * 36f);
                            petals.AddDome(top + Vector3.up * ring * 0.013f + outward * 0.004f, (outward + Vector3.up * 0.6f).normalized, 0.006f * (1f - ring * 0.09f), 0.009f * (1f - ring * 0.09f));
                        }
                }
                petalColor = LavenderPurple;
                break;
            case Seedling.Marigold:
                // A round, fluffy orange pompom: rings of wavy petals, flat outside and standing up in the middle
                for (int ring = 0; ring < 5; ring++)
                    for (int i = 0; i < 11 - ring; i++)
                        petals.AddCurvedLeaf(head + Vector3.up * ring * 0.005f, i * 360f / (11 - ring) + ring * 17f, 5f + ring * 17f, 35f + ring * 15f, 0.043f - ring * 0.003f, 0.012f, 0.75f, 0.6f, 0.3f, 0.25f, 5, 5, i);
                petalColor = MarigoldOrange;
                break;
            default:
                // A small white daisy with a yellow middle
                AddFacingPetals(petals, head + new Vector3(0f, 0.02f, -0.005f), 13, 0f, 0.038f, 0.006f, -2f);
                middle.AddDome(head + new Vector3(0f, 0.02f, -0.006f), Vector3.back, 0.011f, 0.007f);
                green.AddTube(PlantSculpture.Arch(head, head + new Vector3(0f, 0.022f, 0.006f), head + new Vector3(0f, 0.02f, -0.004f)), 0.005f, 0.004f, 7);
                petalColor = Color.white;
                break;
        }

        green.Place("Plant Leaves", Vector3.zero, flower == Seedling.Lavender ? Stem : LeafGreen, plant, 0.2f);
        petals.Place("Flower Petal", Vector3.zero, petalColor, plant, 0.3f);
        if (!middle.IsEmpty) middle.Place("Flower Middle", Vector3.zero, middleColor, plant, 0.3f);
    }

    // A ring of petals on a flower that looks forward (-Z). lean = how far the petals bend forward (degrees)
    static void AddFacingPetals(PlantSculpture petals, Vector3 middle, int count, float turn, float length, float halfWidth, float lean)
    {
        Quaternion forward = Quaternion.FromToRotation(Vector3.up, Vector3.back);
        for (int i = 0; i < count; i++)
            petals.AddPetal(middle, forward * Quaternion.Euler(-lean, turn + i * 360f / count, 0f), length, halfWidth, false);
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
