using UnityEngine;

// StrawberryPlants makes natural-looking strawberry plants for the vegetable bed: thin arching stalks
// with toothed leaves in groups of three, white flowers with yellow middles, and red berries that hang
// down at the edge, each with tiny seeds and a green star-shaped cap.
// All the parts of one colour in a plant are joined into one shape, so a plant is quick to draw on a phone.
public static class StrawberryPlants
{
    // ---------- Colours ----------
    static readonly Color DarkLeaf = new Color(0.1f, 0.29f, 0.08f);
    static readonly Color YoungLeaf = new Color(0.17f, 0.39f, 0.11f);
    static readonly Color Stalk = new Color(0.25f, 0.37f, 0.13f);
    static readonly Color BerryRed = new Color(0.8f, 0.04f, 0.06f);
    static readonly Color BerryFlesh = new Color(0.95f, 0.5f, 0.45f); // the paler inside of a bitten berry
    static readonly Color SeedYellow = new Color(0.9f, 0.7f, 0.25f);
    static readonly Color CapGreen = new Color(0.2f, 0.43f, 0.12f);
    static readonly Color PetalWhite = new Color(0.93f, 0.93f, 0.9f);
    static readonly Color FlowerYellow = new Color(0.95f, 0.75f, 0.12f);

    // ---------- Sizes (metres) ----------
    const float BerryLength = 0.056f;
    const float BerryRadius = 0.023f;
    const float CapRadius = 0.026f;
    const float StalkRadius = 0.0025f;

    // ---------- How many of each thing a plant has ----------
    const int OuterLeaves = 7;  // spread out low, all the way round
    const int InnerLeaves = 4;  // young ones standing up in the middle

    // Where the berries hang (degrees round the plant: 180 = towards the player's side of the bed)
    static readonly float[] BerryAngles = { 122f, 162f, 200f, 240f };

    // Build one plant. The berries go under "fruit", so a puzzle can hide them all; everything else goes under "parent".
    public static void Build(Transform parent, Transform fruit, Vector3 position, int seed)
    {
        System.Random random = new System.Random(seed);
        float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

        PlantSculpture darkLeaves = new PlantSculpture(), youngLeaves = new PlantSculpture(), stalks = new PlantSculpture();
        PlantSculpture petals = new PlantSculpture(), flowerMiddles = new PlantSculpture();
        PlantSculpture berries = new PlantSculpture(), seeds = new PlantSculpture(), caps = new PlantSculpture();

        // Big leaves all round the plant, arching outwards
        float turn = Rand(0f, 360f);
        for (int i = 0; i < OuterLeaves; i++)
        {
            float angle = turn + i * 360f / OuterLeaves + Rand(-14f, 14f);
            AddLeaf(darkLeaves, stalks, angle, Rand(0.085f, 0.115f), Rand(0.075f, 0.11f), Rand(0.062f, 0.074f), Rand(12f, 28f));
        }

        // Younger, lighter leaves standing up in the middle
        for (int i = 0; i < InnerLeaves; i++)
        {
            float angle = turn + 25f + i * 360f / InnerLeaves + Rand(-20f, 20f);
            AddLeaf(youngLeaves, stalks, angle, Rand(0.025f, 0.05f), Rand(0.13f, 0.16f), Rand(0.048f, 0.06f), Rand(-5f, 15f));
        }

        // Berries on thin stalks that bend over the leaves and hang down at the edge
        foreach (float berryAngle in BerryAngles)
        {
            Vector3 outward = PlantSculpture.Direction(berryAngle + Rand(-10f, 10f));
            Vector3 end = outward * Rand(0.185f, 0.215f) + Vector3.up * Rand(0.066f, 0.082f);
            stalks.AddTube(PlantSculpture.Arch(Vector3.up * 0.01f, outward * 0.12f + Vector3.up * 0.17f, end), StalkRadius, StalkRadius * 0.7f);
            Vector3 hang = (Vector3.down + outward * Rand(0.05f, 0.35f)).normalized;
            AddBerry(berries, seeds, caps, end, hang, Rand(0.85f, 1.08f), Rand(0f, 360f));
        }

        // Two small white flowers just above the leaves
        for (int i = 0; i < 2; i++)
        {
            Vector3 outward = PlantSculpture.Direction(130f + i * 95f + Rand(-20f, 20f));
            Vector3 end = outward * Rand(0.07f, 0.11f) + Vector3.up * Rand(0.165f, 0.185f);
            stalks.AddTube(PlantSculpture.Arch(Vector3.up * 0.01f, outward * 0.03f + Vector3.up * 0.12f, end), StalkRadius, StalkRadius * 0.7f);
            PlantSculpture.AddFlower(petals, flowerMiddles, end, (Vector3.up + outward * 0.6f).normalized, 5, 0.017f, 0.0085f);
        }

        darkLeaves.Place("Strawberry Leaves", position, DarkLeaf, parent, 0.25f);
        youngLeaves.Place("Strawberry Young Leaves", position, YoungLeaf, parent, 0.25f);
        stalks.Place("Strawberry Stalks", position, Stalk, parent, 0.15f);
        petals.Place("Strawberry Flower", position, PetalWhite, parent, 0.1f);
        flowerMiddles.Place("Strawberry Flower Middle", position, FlowerYellow, parent, 0.1f);
        berries.Place("Strawberry", position, BerryRed, fruit, 0.6f);
        seeds.Place("Strawberry Seeds", position, SeedYellow, fruit, 0.3f);
        caps.Place("Strawberry Top", position, CapGreen, fruit, 0.2f);
    }

    // Just the green star-shaped top of an eaten strawberry, lying tipped over, with a little red left under it
    public static void BuildEatenTop(Transform parent, Vector3 position, Vector3 rotation, float size)
    {
        Quaternion turn = Quaternion.Euler(rotation);
        PlantSculpture cap = new PlantSculpture(), red = new PlantSculpture();
        AddCap(cap, Vector3.zero, turn * Vector3.down, size, 0f);
        red.AddDome(turn * Vector3.down * 0.001f, turn * Vector3.down, CapRadius * 0.55f * size, 0.007f * size);
        cap.Place("Strawberry Top", position, CapGreen, parent, 0.2f);
        red.Place("Strawberry Top Red", position, BerryRed, parent, 0.5f);
    }

    // A strawberry with its pointed end bitten off, so the pale inside shows
    public static void BuildHalfEaten(Transform parent, Vector3 position, Vector3 rotation, float size)
    {
        Vector3 down = Quaternion.Euler(rotation) * Vector3.down;
        PlantSculpture berry = new PlantSculpture(), seeds = new PlantSculpture(), cap = new PlantSculpture(), inside = new PlantSculpture();
        const float Eaten = 0.5f; // how much of the berry is left
        AddBerry(berry, seeds, cap, Vector3.zero, down, size, 0f, Eaten);
        inside.AddDome(down * BerryLength * size * Eaten, down, BerryWidth(Eaten) * size, 0.002f);
        berry.Place("Half-eaten Strawberry", position, BerryRed, parent, 0.6f);
        seeds.Place("Strawberry Seeds", position, SeedYellow, parent, 0.3f);
        cap.Place("Strawberry Top", position, CapGreen, parent, 0.2f);
        inside.Place("Strawberry Inside", position, BerryFlesh, parent, 0.4f);
    }

    // ================= The parts of a plant =================

    // One leaf: an arching stalk with three toothed leaflets at its end, like a real strawberry leaf.
    // droop = how many degrees the leaf tips down at the end (negative = up)
    static void AddLeaf(PlantSculpture leaves, PlantSculpture stalks, float angle, float reach, float height, float size, float droop)
    {
        Vector3 outward = PlantSculpture.Direction(angle);
        Vector3 end = outward * reach + Vector3.up * height;
        stalks.AddTube(PlantSculpture.Arch(Vector3.up * 0.005f, outward * reach * 0.35f + Vector3.up * height * 0.9f, end), StalkRadius, StalkRadius * 0.8f);

        Quaternion facing = Quaternion.Euler(droop, angle, 0f);
        leaves.AddLeaflet(end, facing, size, size * 0.42f);
        for (int side = -1; side <= 1; side += 2)
            leaves.AddLeaflet(end, facing * Quaternion.Euler(6f, side * 82f, 0f), size * 0.88f, size * 0.38f);
    }

    // One berry hanging from "top" in the direction "down". left = how much of it is there (1 = a whole berry)
    static void AddBerry(PlantSculpture berries, PlantSculpture seeds, PlantSculpture caps, Vector3 top, Vector3 down, float size, float turn, float left = 1f)
    {
        const int Rings = 9;
        float[] heights = new float[Rings], widths = new float[Rings];
        for (int i = 0; i < Rings; i++)
        {
            float along = i / (float)(Rings - 1) * left;
            heights[i] = along * BerryLength * size;
            widths[i] = BerryWidth(along) * size;
        }
        berries.AddTurned(top, down, heights, widths);

        // Rows of tiny seeds, every other row shifted half a step
        const int SeedRows = 6;
        Quaternion frame = Quaternion.FromToRotation(Vector3.up, down);
        for (int row = 0; row < SeedRows; row++)
        {
            float along = 0.2f + row * 0.13f;
            if (along > left - 0.05f) break;
            int count = row < 3 ? 9 : 7;
            for (int i = 0; i < count; i++)
            {
                Vector3 side = frame * PlantSculpture.Direction(turn + (i + (row % 2) * 0.5f) * 360f / count);
                Vector3 spot = top + down * along * BerryLength * size + side * BerryWidth(along) * size;
                seeds.AddSeed(spot, side, down, 0.0021f * size);
            }
        }

        AddCap(caps, top, down, size, turn);
    }

    // How wide a berry is at a point along it (0 = the top, 1 = the pointed end)
    static float BerryWidth(float along)
    {
        // Round shoulders near the top, then narrowing to a soft point
        float shoulders = Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow(1f - Mathf.Min(along / 0.3f, 1f), 2f)));
        float point = along < 0.3f ? 1f : Mathf.Pow(Mathf.Max(0f, Mathf.Cos((along - 0.3f) / 0.7f * Mathf.PI * 0.5f)), 0.75f);
        return BerryRadius * (0.35f + 0.65f * shoulders) * point;
    }

    // The green cap: narrow pointed leaves in a star, curling up a little at the tips
    static void AddCap(PlantSculpture caps, Vector3 top, Vector3 down, float size, float turn)
    {
        const int Points = 8;
        Quaternion frame = Quaternion.FromToRotation(Vector3.up, -down);
        for (int i = 0; i < Points; i++)
        {
            Quaternion facing = frame * Quaternion.Euler(8f, turn + i * 360f / Points, 0f);
            caps.AddPetal(top - down * 0.0065f * size, facing, CapRadius * size * (i % 2 == 0 ? 1f : 0.85f), CapRadius * 0.26f * size, true);
        }
        caps.AddTube(new[] { top, top - down * 0.016f * size }, StalkRadius * 1.1f, StalkRadius);
    }
}
