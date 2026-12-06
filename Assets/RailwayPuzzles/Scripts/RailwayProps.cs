using UnityEngine;

// RailwayProps builds the small things found round the railway station, made from simple shapes, so the station
// and its puzzles look the same everywhere: suitcases, parcels, mail bags, glasses of chai, samosas, pigeons,
// the station master's whistle, lumps of coal and station signs.
public static class RailwayProps
{
    // ---------- Colours ----------
    public static readonly Color ChaiBrown = new Color(0.72f, 0.5f, 0.3f);
    public static readonly Color SamosaGold = new Color(0.85f, 0.62f, 0.28f);
    public static readonly Color ParcelBrown = new Color(0.7f, 0.52f, 0.32f);
    public static readonly Color MailRed = new Color(0.75f, 0.12f, 0.12f);
    public static readonly Color Coal = new Color(0.08f, 0.08f, 0.09f);
    public static readonly Color Soot = new Color(0.12f, 0.11f, 0.1f);
    public static readonly Color SignYellow = new Color(1f, 0.85f, 0.15f);
    static readonly Color Steel = new Color(0.78f, 0.8f, 0.83f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);
    static readonly Color PigeonGrey = new Color(0.55f, 0.57f, 0.62f);

    // A suitcase standing up (its handle on top). size = width, height, depth. Returns it.
    public static Transform Suitcase(Transform parent, Vector3 position, float yaw, Color color, Vector3 size)
    {
        Transform suitcase = new GameObject("Suitcase").transform;
        suitcase.SetParent(parent, false);
        suitcase.localPosition = position;
        suitcase.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Suitcase Body", new Vector3(0f, size.y / 2f, 0f), size, color, suitcase, false, 0.45f);
        for (int side = -1; side <= 1; side += 2) // two straps round it
            Shapes.Part(PrimitiveType.Cube, "Suitcase Strap", new Vector3(side * size.x * 0.25f, size.y / 2f, 0f), new Vector3(0.03f, size.y + 0.004f, size.z + 0.004f), color * 0.7f, suitcase, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Suitcase Handle", new Vector3(0f, size.y + 0.025f, 0f), new Vector3(size.x * 0.35f, 0.025f, 0.025f), Black, suitcase, false, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Suitcase Corner Brass", new Vector3(side * (size.x / 2f - 0.02f), size.y - 0.02f, 0f), new Vector3(0.04f, 0.04f, size.z + 0.006f), new Color(0.9f, 0.75f, 0.35f), suitcase, false, 0.85f);
        return suitcase;
    }

    // A luggage tag on a string, hanging on the side of something: a coloured card with words on it
    public static void LuggageTag(Transform parent, Vector3 position, Vector3 outward, Color card, string text)
    {
        Transform tag = SchoolProps.OnSurface(parent, "Luggage Tag", position, outward);
        Shapes.Part(PrimitiveType.Cube, "Tag Card", new Vector3(0f, 0f, -0.002f), new Vector3(0.09f, 0.055f, 0.003f), card, tag, false, 0.2f);
        if (text != "") SchoolProps.Write(tag, text, Vector2.zero, 0.016f, Black).transform.localPosition += new Vector3(0f, 0f, -0.002f);
    }

    // A brown paper parcel tied with string, with a label on top (and an optional coloured sticker). Returns it.
    public static Transform Parcel(Transform parent, Vector3 position, float yaw, Vector3 size, string label, Color sticker)
    {
        Transform parcel = new GameObject("Parcel").transform;
        parcel.SetParent(parent, false);
        parcel.localPosition = position;
        parcel.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Parcel Paper", new Vector3(0f, size.y / 2f, 0f), size, ParcelBrown, parcel, false, 0.15f);
        Color twine = new Color(0.9f, 0.85f, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Parcel String", new Vector3(0f, size.y / 2f, 0f), new Vector3(0.008f, size.y + 0.004f, size.z + 0.004f), twine, parcel, false);
        Shapes.Part(PrimitiveType.Cube, "Parcel String", new Vector3(0f, size.y / 2f, 0f), new Vector3(size.x + 0.004f, size.y + 0.004f, 0.008f), twine, parcel, false);
        if (label != "")
        {
            // A label across most of the top, big enough to read a town's name
            Transform top = SchoolProps.FlatOn(parcel, "Parcel Label", new Vector3(0f, size.y + 0.002f, 0f), 0f);
            Shapes.Part(PrimitiveType.Cube, "Label Paper", new Vector3(0f, 0f, -0.001f), new Vector3(size.x * 0.88f, size.z * 0.45f, 0.002f), sticker, top, false, 0.2f);
            SchoolProps.Write(top, label, Vector2.zero, Mathf.Min(0.035f, size.x * 0.085f), Black).transform.localPosition += new Vector3(0f, 0f, -0.002f);
        }
        return parcel;
    }

    // A red canvas mail bag, tied at the top. Returns it.
    public static Transform MailBag(Transform parent, Vector3 position, float yaw)
    {
        Transform bag = new GameObject("Mail Bag").transform;
        bag.SetParent(parent, false);
        bag.localPosition = position;
        bag.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Sphere, "Mail Bag Canvas", new Vector3(0f, 0.28f, 0f), new Vector3(0.45f, 0.58f, 0.38f), MailRed, bag, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Mail Bag Neck", new Vector3(0f, 0.6f, 0f), new Vector3(0.12f, 0.06f, 0.12f), MailRed * 0.85f, bag, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Mail Bag Tie", new Vector3(0f, 0.57f, 0f), new Vector3(0.13f, 0.015f, 0.13f), new Color(0.9f, 0.85f, 0.7f), bag, false);
        Transform words = SchoolProps.OnSurface(bag, "Mail Words", new Vector3(0f, 0.3f, -0.19f), Vector3.back);
        SchoolProps.Write(words, "MAIL", Vector2.zero, 0.06f, Color.white);
        return bag;
    }

    // A small glass of milky chai ("cutting chai"). full = with chai in it, or an empty glass with a brown ring.
    public static Transform ChaiGlass(Transform parent, Vector3 position, bool full)
    {
        Transform glass = new GameObject("Chai Glass").transform;
        glass.SetParent(parent, false);
        glass.localPosition = position;
        GameObject cup = Shapes.Part(PrimitiveType.Cylinder, "Chai Glass Glass", new Vector3(0f, 0.04f, 0f), new Vector3(0.055f, 0.04f, 0.055f), new Color(0.85f, 0.92f, 0.95f), glass, false, 0.95f);
        Shapes.SeeThrough(cup, 0.45f);
        if (full) Shapes.Part(PrimitiveType.Cylinder, "Chai", new Vector3(0f, 0.03f, 0f), new Vector3(0.05f, 0.028f, 0.05f), ChaiBrown, glass, false, 0.5f);
        else Shapes.Part(PrimitiveType.Cylinder, "Chai Ring", new Vector3(0f, 0.005f, 0f), new Vector3(0.05f, 0.004f, 0.05f), ChaiBrown, glass, false, 0.5f);
        return glass;
    }

    // A triangle samosa, golden and crispy, lying on its side
    public static void Samosa(Transform parent, Vector3 position, float yaw)
    {
        Transform samosa = new GameObject("Samosa").transform;
        samosa.SetParent(parent, false);
        samosa.localPosition = position;
        samosa.localRotation = Quaternion.Euler(0f, yaw, 0f);
        for (int i = 0; i < 3; i++) // three fat "sides" leaning together make a little pyramid
            Shapes.Part(PrimitiveType.Sphere, "Samosa Pastry", Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0.025f, 0.02f), new Vector3(0.07f, 0.05f, 0.04f), SamosaGold * (0.95f + i * 0.04f), new Vector3(-20f, i * 120f, 0f), samosa, false, 0.35f);
    }

    // A wicker basket, with some samosas in it (count = how many are left)
    public static Transform SamosaBasket(Transform parent, Vector3 position, int count)
    {
        Transform basket = new GameObject("Samosa Basket").transform;
        basket.SetParent(parent, false);
        basket.localPosition = position;
        Color wicker = new Color(0.72f, 0.55f, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Basket Wicker", new Vector3(0f, 0.05f, 0f), new Vector3(0.32f, 0.05f, 0.32f), wicker, basket, false, 0.15f);
        Shapes.Part(PrimitiveType.Cylinder, "Basket Rim", new Vector3(0f, 0.1f, 0f), new Vector3(0.34f, 0.01f, 0.34f), wicker * 0.85f, basket, false, 0.15f);
        Shapes.Part(PrimitiveType.Cylinder, "Basket Cloth", new Vector3(0f, 0.095f, 0f), new Vector3(0.29f, 0.004f, 0.29f), new Color(0.95f, 0.9f, 0.85f), basket, false, 0.1f);
        for (int i = 0; i < count; i++)
            Samosa(basket, Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0f, 0.1f, i == 0 ? 0f : 0.08f), i * 40f);
        return basket;
    }

    // A grey pigeon standing on the ground. head = its head (RailwayMotion bobs it up and down as it pecks).
    public static Transform Pigeon(Transform parent, Vector3 position, float yaw, out Transform head)
    {
        Transform pigeon = new GameObject("Pigeon").transform;
        pigeon.SetParent(parent, false);
        pigeon.localPosition = position;
        pigeon.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Sphere, "Pigeon Body", new Vector3(0f, 0.09f, 0f), new Vector3(0.1f, 0.1f, 0.18f), PigeonGrey, pigeon, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Pigeon Neck", new Vector3(0f, 0.13f, 0.06f), new Vector3(0.07f, 0.07f, 0.07f), new Color(0.35f, 0.55f, 0.5f), pigeon, false, 0.7f); // a shiny green-purple neck
        Shapes.Part(PrimitiveType.Cube, "Pigeon Tail", new Vector3(0f, 0.08f, -0.11f), new Vector3(0.07f, 0.015f, 0.08f), PigeonGrey * 0.7f, new Vector3(-15f, 0f, 0f), pigeon, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Pigeon Leg", new Vector3(side * 0.02f, 0.025f, 0.01f), new Vector3(0.008f, 0.025f, 0.008f), new Color(0.85f, 0.35f, 0.35f), pigeon, false);
        head = new GameObject("Pigeon Head").transform;
        head.SetParent(pigeon, false);
        head.localPosition = new Vector3(0f, 0.17f, 0.09f);
        Shapes.Part(PrimitiveType.Sphere, "Pigeon Head", Vector3.zero, Vector3.one * 0.05f, PigeonGrey, head, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Pigeon Beak", new Vector3(0f, -0.005f, 0.03f), new Vector3(0.012f, 0.01f, 0.025f), new Color(0.3f, 0.28f, 0.25f), head, false, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Pigeon Eye", new Vector3(side * 0.02f, 0.008f, 0.012f), Vector3.one * 0.01f, new Color(0.9f, 0.45f, 0.1f), head, false, 0.8f);
        return pigeon;
    }

    // The station master's steel whistle on its red cord, lying down
    public static Transform Whistle(Transform parent, Vector3 position, float yaw)
    {
        Transform whistle = new GameObject("Whistle").transform;
        whistle.SetParent(parent, false);
        whistle.localPosition = position;
        whistle.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Capsule, "Whistle Metal", new Vector3(0f, 0.015f, 0f), new Vector3(0.03f, 0.035f, 0.03f), Steel, new Vector3(0f, 0f, 90f), whistle, false, 0.9f);
        for (int i = 0; i < 5; i++) // the cord, lying in a loop
        {
            float a = i * 72f * Mathf.Deg2Rad;
            Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(-0.08f + Mathf.Cos(a) * 0.05f, 0.004f, Mathf.Sin(a) * 0.05f), new Vector3(0.006f, 0.004f, 0.07f), RailwayPeople.WhistleCordRed, new Vector3(0f, i * 72f, 0f), whistle, false);
        }
        return whistle;
    }

    // A little heap of black lumps of coal
    public static void CoalLumps(Transform parent, Vector3 centre, Vector3 spread, int count, int seed)
    {
        SchoolProps.Blobs(parent, centre, spread, count, 0.06f, Coal, 0.5f, seed);
    }

    // Sooty black footprints from "from" to "to"
    public static void SootyFootprints(Transform parent, Vector3 from, Vector3 to, int count)
    {
        CarnivalProps.FootPrints(parent, from, to, count, 0.26f, 0.1f, Soot);
    }

    // A yellow station-name board with black letters, on two posts (or hanging, if height > 2.5)
    public static Transform StationSign(Transform parent, Vector3 foot, Vector3 outward, float height, string text, float width)
    {
        return CarnivalProps.SignOnPost(parent, foot, outward, height, new Vector2(width, 0.55f), text, SignYellow, Black, 0.2f);
    }

    // A folded newspaper lying flat, with a headline (yaw = which way the top of the writing points)
    public static Transform Newspaper(Transform parent, Vector3 position, float yaw, string headline)
    {
        Transform paper = SchoolProps.Note(parent, position, yaw, new Vector2(0.3f, 0.4f), "", 0.02f, Black);
        SchoolProps.Write(paper, headline, new Vector2(0f, 0.14f), 0.03f, Black);
        for (int i = 0; i < 6; i++)
            SchoolProps.Line(paper, new Vector2(-0.12f, 0.08f - i * 0.04f), new Vector2(0.12f, 0.08f - i * 0.04f), 0.008f, new Color(0.5f, 0.5f, 0.5f), 0.001f);
        return paper;
    }
}
