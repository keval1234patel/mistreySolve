using UnityEngine;

// ZooPeople builds everyone at Sunny Hills Zoo:
//   the family, on a day out at the zoo - Rohan (no cricket bat today), Meera, Dad (with his coffee), Mom and Dadi -
//   and the three people who work at the zoo:
//   Keeper Tara, the zookeeper: a khaki shirt and trousers, a wide safari hat, a green neck scarf, a name tag
//     and a walkie-talkie on her belt;
//   Mr. Gupta, who runs the gift shop: grey hair, glasses, a big moustache, a red waistcoat over a white shirt;
//   Leo, the zoo guide: a bright green T-shirt with a paw print, an orange cap and a backpack.
// Each zoo puzzle picks four of them and says where they stand.
public static class ZooPeople
{
    // ---------- Names (as shown on labels and answer buttons) ----------
    public const string Rohan = "Rohan";
    public const string Meera = "Meera";
    public const string Dad = "Dad";
    public const string Mom = "Mom";
    public const string Dadi = "Dadi";
    public const string Tara = "Keeper Tara";
    public const string Gupta = "Mr. Gupta";
    public const string Leo = "Leo";

    // ---------- Colours ----------
    public static readonly Color Khaki = new Color(0.72f, 0.65f, 0.45f);
    public static readonly Color GuideGreen = new Color(0.45f, 0.78f, 0.25f);
    public static readonly Color CapOrange = new Color(1f, 0.55f, 0.12f);
    public static readonly Color WaistcoatRed = new Color(0.7f, 0.15f, 0.15f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);

    // ---------- Body measurements used for clothes (adult body space, metres) ----------
    const float ChestFrontZ = 0.12f;
    const float HatLabelLift = 0.12f;   // how much higher a name label floats over a hat

    // Build one zoo person by name, standing at "position" and turned to face "lookAt".
    // rightPalm = centre of their right hand (in their body space), for clues placed in their hand.
    public static SuspectNPC Build(string name, Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        switch (name)
        {
            case Rohan: return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm, false);
            case Meera: return PeopleBuilder.BuildMeera(position, lookAt, out rightPalm);
            case Dad: return PeopleBuilder.BuildDad(position, lookAt, out rightPalm); // his "right palm" is where his mug is
            case Mom: return PartyPeople.Build(PartyPeople.Mom, position, lookAt, out rightPalm);
            case Dadi: return PartyPeople.Build(PartyPeople.Dadi, position, lookAt, out rightPalm);
            case Tara: return BuildTara(position, lookAt, out rightPalm);
            case Gupta: return BuildGupta(position, lookAt, out rightPalm);
            case Leo: return BuildLeo(position, lookAt, out rightPalm);
            default:
                Debug.LogError("ZooPeople does not know anyone called " + name);
                return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm, false);
        }
    }

    // Build one zoo person by name, for the clean "Meet the suspects" photos
    public static SuspectNPC BuildForPhoto(string name, Vector3 position, Vector3 lookAt)
    {
        return Build(name, position, lookAt, out _);
    }

    // A name tag on the chest
    static void NameTag(Transform t, string name, Color plate, Color ink)
    {
        Transform tag = SchoolProps.OnSurface(t, "Name Tag", new Vector3(-0.08f, 1.3f, ChestFrontZ + 0.012f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Tag Plate", new Vector3(0f, 0f, -0.001f), new Vector3(0.12f, 0.035f, 0.004f), plate, tag, false, 0.4f);
        SchoolProps.Write(tag, name, Vector2.zero, 0.022f, ink).transform.localPosition += new Vector3(0f, 0f, -0.003f);
    }

    // ================= Keeper Tara =================

    // Keeper Tara: cheerful, brave and kind, and she knows every animal by name. A khaki uniform with pockets,
    // a wide safari hat, a green scarf, a name tag and a walkie-talkie on her belt.
    static SuspectNPC BuildTara(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        PersonStyle style = new PersonStyle
        {
            name = Tara, size = 0.96f, skin = new Color(0.72f, 0.52f, 0.37f), hair = new Color(0.1f, 0.06f, 0.04f),
            shirt = Khaki, longSleeves = false, pants = Khaki * 0.85f, longHair = true,
            shoes = new Color(0.35f, 0.22f, 0.12f), soles = Black,
        };
        style.face = new FaceShape { width = 0.98f, length = 1.02f, eyeSize = 1.05f, noseSize = 0.95f, browAngle = 9f, browThickness = 1.1f, blush = 0.4f, grin = true, eyelashes = true, hairCut = HairCut.MiddleParting };
        SuspectNPC tara = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = tara.transform;

        // Shirt pockets, a green scarf round her neck, a brown belt with a walkie-talkie, and her name tag
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Shirt Pocket", new Vector3(side * 0.09f, 1.22f, ChestFrontZ + 0.01f), new Vector3(0.08f, 0.08f, 0.01f), Khaki * 0.9f, t, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Neck Scarf", new Vector3(0f, 1.47f, 0f), new Vector3(0.2f, 0.035f, 0.2f), ZooBuilder.ZooGreen, t, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Scarf Knot", new Vector3(0f, 1.43f, 0.1f), new Vector3(0.06f, 0.05f, 0.04f), ZooBuilder.ZooGreen, t, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Belt", new Vector3(0f, 0.99f, 0f), new Vector3(0.38f, 0.05f, 0.25f), new Color(0.4f, 0.25f, 0.12f), t, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Walkie Talkie", new Vector3(0.17f, 0.96f, 0.08f), new Vector3(0.05f, 0.12f, 0.035f), Black, t, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Walkie Aerial", new Vector3(0.18f, 1.06f, 0.08f), new Vector3(0.01f, 0.05f, 0.01f), Black, t, false, 0.6f);
        NameTag(t, "TARA", Color.white, ZooBuilder.ZooGreen);

        // The safari hat: a wide brim and a round top with a green band
        Transform hat = new GameObject("Safari Hat").transform;
        hat.SetParent(tara.head, false);
        hat.localPosition = new Vector3(0f, 0.2f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Brim", Vector3.zero, new Vector3(0.42f, 0.01f, 0.42f), Khaki * 1.05f, hat, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Hat Top", new Vector3(0f, 0.06f, 0f), new Vector3(0.27f, 0.16f, 0.27f), Khaki * 1.05f, hat, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Band", new Vector3(0f, 0.025f, 0f), new Vector3(0.275f, 0.02f, 0.275f), ZooBuilder.ZooGreen, hat, false, 0.2f);
        tara.labelHeight += HatLabelLift;
        return tara;
    }

    // ================= Mr. Gupta =================

    // Mr. Gupta: chatty and jolly, and he loves selling cuddly toys. Grey hair, round glasses, a big moustache,
    // a red waistcoat with gold buttons over a white shirt, and a badge saying GIFT SHOP.
    static SuspectNPC BuildGupta(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.62f, 0.6f, 0.58f);
        PersonStyle style = new PersonStyle
        {
            name = Gupta, size = 0.98f, skin = new Color(0.76f, 0.57f, 0.42f), hair = hair,
            shirt = Color.white, longSleeves = true, pants = new Color(0.25f, 0.22f, 0.2f),
            shoes = new Color(0.3f, 0.18f, 0.1f), soles = Black,
        };
        style.face = new FaceShape { width = 1.14f, length = 1.0f, eyeSize = 0.95f, noseSize = 1.15f, browAngle = 12f, browThickness = 1.5f, blush = 0.45f, grin = true, hairCut = HairCut.SidePart, glasses = true };
        SuspectNPC gupta = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = gupta.transform;

        // The red waistcoat (two front panels and the back) with gold buttons
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Waistcoat", new Vector3(side * 0.08f, 1.2f, ChestFrontZ + 0.012f), new Vector3(0.12f, 0.42f, 0.02f), WaistcoatRed, t, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Waistcoat", new Vector3(0f, 1.2f, -0.12f), new Vector3(0.34f, 0.42f, 0.02f), WaistcoatRed, t, false, 0.3f);
        for (int b = 0; b < 3; b++)
            Shapes.Part(PrimitiveType.Sphere, "Button Gold", new Vector3(0.015f, 1.08f + b * 0.1f, ChestFrontZ + 0.025f), Vector3.one * 0.022f, ZooBuilder.SunYellow, t, false, 0.9f);
        NameTag(t, "GIFT SHOP", ZooBuilder.SunYellow, WaistcoatRed);

        // A big grey moustache
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Moustache", new Vector3(side * 0.04f, 0.075f, 0.122f), new Vector3(0.08f, 0.03f, 0.03f), hair * 0.9f, new Vector3(0f, 0f, side * -10f), gupta.head, false, 0.2f);
        return gupta;
    }

    // ================= Leo, the zoo guide =================

    // Leo: young, friendly and full of animal facts. A bright green T-shirt with a paw print on it, an orange cap
    // with a peak, a lanyard with his guide card, and a little backpack.
    static SuspectNPC BuildLeo(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.25f, 0.15f, 0.08f);
        PersonStyle style = new PersonStyle
        {
            name = Leo, size = 0.95f, skin = new Color(0.86f, 0.68f, 0.52f), hair = hair,
            shirt = GuideGreen, longSleeves = false, pants = Khaki,
            shoes = Color.white, soles = new Color(0.3f, 0.3f, 0.32f),
        };
        style.face = new FaceShape { width = 0.96f, length = 1.03f, eyeSize = 1.08f, noseSize = 1.0f, browAngle = 10f, browThickness = 1.1f, blush = 0.35f, grin = true, hairCut = HairCut.Spiky };
        SuspectNPC leo = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = leo.transform;

        // A white paw print on his T-shirt
        Vector3 paw = new Vector3(0.0f, 1.22f, ChestFrontZ + 0.012f);
        Shapes.Part(PrimitiveType.Sphere, "Paw Print", paw, new Vector3(0.07f, 0.06f, 0.01f), Color.white, t, false, 0.2f);
        for (int toe = 0; toe < 4; toe++)
            Shapes.Part(PrimitiveType.Sphere, "Paw Toe", paw + new Vector3(-0.045f + toe * 0.03f, 0.05f + (toe == 1 || toe == 2 ? 0.015f : 0f), 0f), new Vector3(0.025f, 0.025f, 0.01f), Color.white, t, false, 0.2f);

        // His lanyard and guide card, and the backpack straps and bag
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Lanyard", new Vector3(side * 0.05f, 1.4f, ChestFrontZ + 0.015f), new Vector3(0.012f, 0.16f, 0.005f), CapOrange, new Vector3(0f, 0f, side * 15f), t, false, 0.2f);
        Transform card = SchoolProps.OnSurface(t, "Guide Card", new Vector3(0.0f, 1.3f, ChestFrontZ + 0.025f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Card", new Vector3(0f, -0.01f, -0.001f), new Vector3(0.07f, 0.06f, 0.004f), Color.white, card, false, 0.4f);
        SchoolProps.Write(card, "GUIDE", new Vector2(0f, -0.01f), 0.014f, ZooBuilder.ZooGreen).transform.localPosition += new Vector3(0f, 0f, -0.003f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Backpack Strap", new Vector3(side * 0.11f, 1.3f, 0.02f), new Vector3(0.04f, 0.3f, 0.24f), CapOrange * 0.8f, t, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Backpack", new Vector3(0f, 1.2f, -0.2f), new Vector3(0.28f, 0.34f, 0.14f), CapOrange * 0.85f, t, false, 0.2f);

        // The orange cap with its peak
        Transform cap = new GameObject("Guide Cap").transform;
        cap.SetParent(leo.head, false);
        cap.localPosition = new Vector3(0f, 0.17f, 0f);
        Shapes.Part(PrimitiveType.Sphere, "Cap Top", new Vector3(0f, 0.04f, -0.01f), new Vector3(0.27f, 0.17f, 0.28f), CapOrange, cap, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cap Peak", new Vector3(0f, 0.0f, 0.17f), new Vector3(0.22f, 0.015f, 0.14f), CapOrange * 0.9f, new Vector3(-8f, 0f, 0f), cap, false, 0.3f);
        leo.labelHeight += HatLabelLift * 0.5f;
        return leo;
    }
}
