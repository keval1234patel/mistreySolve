using UnityEngine;

// RailwayPeople builds everyone at Sunnyvale Junction railway station:
//   the family, off on a train holiday - Rohan (with his cricket bat, of course), Meera (her blue hoodie), Dad (with
//   his coffee), Mom (teal kurta and dupatta) and Dadi (cream sari, shawl, glasses and walking stick) -
//   and the three people who work at the station:
//   Mr. Bose, the station master: a smart white uniform with brass buttons, a black cap with a gold band, round
//     glasses, a neat grey moustache, a whistle on a red cord, and his rolled-up green flag;
//   Lata, who runs the chai stall: a bright marigold sari with a red border, green bangles, a red bindi, her hair in
//     a bun, and her big steel kettle of chai;
//   Mr. Fernandes, the engine driver: blue overalls, a red neckerchief, a blue cap with driving goggles on it,
//     a smudge of soot on his cheek, an oily rag in his pocket, and his long-spouted oil can.
// Each railway puzzle picks four of them and says where they stand.
public static class RailwayPeople
{
    // ---------- Names (as shown on labels and answer buttons) ----------
    public const string Rohan = "Rohan";
    public const string Meera = "Meera";
    public const string Dad = "Dad";
    public const string Mom = "Mom";
    public const string Dadi = "Dadi";
    public const string Bose = "Mr. Bose";
    public const string Lata = "Lata";
    public const string Fernandes = "Mr. Fernandes";

    // ---------- Colours ----------
    static readonly Color Gold = new Color(0.95f, 0.78f, 0.3f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);
    static readonly Color Steel = new Color(0.78f, 0.8f, 0.83f);
    public static readonly Color UniformWhite = new Color(0.95f, 0.95f, 0.92f);
    public static readonly Color FlagGreen = new Color(0.15f, 0.6f, 0.25f);
    public static readonly Color WhistleCordRed = new Color(0.85f, 0.12f, 0.12f);
    public static readonly Color SariMarigold = new Color(1f, 0.62f, 0.12f);
    public static readonly Color OverallBlue = new Color(0.2f, 0.32f, 0.6f);

    // ---------- Body measurements used for clothes (adult body space, metres) ----------
    const float ChestFrontZ = 0.12f;

    // How much higher a name tag floats over a hat
    const float HatLabelLift = 0.1f;

    // Names of things a puzzle may take away from someone
    public const string WhistleName = "Station Master Whistle";
    public const string FlagName = "Green Flag";

    // Build one railway person by name, standing at "position" and turned to face "lookAt".
    // rightPalm = centre of their right hand (in their body space), for clues placed in their hand.
    public static SuspectNPC Build(string name, Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        switch (name)
        {
            case Rohan: return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm);
            case Meera: return PeopleBuilder.BuildMeera(position, lookAt, out rightPalm);
            case Dad: return PeopleBuilder.BuildDad(position, lookAt, out rightPalm); // his "right palm" is where his mug is
            case Mom: return PartyPeople.Build(PartyPeople.Mom, position, lookAt, out rightPalm);
            case Dadi: return PartyPeople.Build(PartyPeople.Dadi, position, lookAt, out rightPalm);
            case Bose: return BuildBose(position, lookAt, out rightPalm);
            case Lata: return BuildLata(position, lookAt, out rightPalm);
            case Fernandes: return BuildFernandes(position, lookAt, out rightPalm);
            default:
                Debug.LogError("RailwayPeople does not know anyone called " + name);
                return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm);
        }
    }

    // Build one railway person by name, for the clean "Meet the suspects" photos
    public static SuspectNPC BuildForPhoto(string name, Vector3 position, Vector3 lookAt)
    {
        return Build(name, position, lookAt, out _);
    }

    // ================= Mr. Bose, the station master =================

    // Mr. Bose: proud of his station and always on time. A smart white uniform with brass buttons and gold shoulder
    // boards, a black cap with a gold band and a badge, round glasses, a neat grey moustache, his whistle on a red cord,
    // and his rolled-up green flag in his left hand.
    static SuspectNPC BuildBose(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color grey = new Color(0.55f, 0.55f, 0.55f);
        PersonStyle style = new PersonStyle
        {
            name = Bose, size = 0.98f, skin = new Color(0.72f, 0.52f, 0.38f), hair = grey,
            shirt = UniformWhite, longSleeves = true, pants = UniformWhite,
            shoes = Black, soles = Black, leftArmForward = true,
        };
        style.face = new FaceShape { width = 1.05f, length = 1.04f, eyeSize = 0.95f, noseSize = 1.1f, browAngle = 4f, browThickness = 1.4f, blush = 0.25f, hairCut = HairCut.SidePart, glasses = true };
        SuspectNPC bose = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = bose.transform;

        // Brass buttons down the front of his jacket, gold boards on his shoulders and a black belt
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Sphere, "Uniform Button", new Vector3(0f, 1.05f + i * 0.09f, ChestFrontZ + 0.01f), Vector3.one * 0.022f, Gold, t, false, 0.9f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Shoulder Board", new Vector3(side * 0.17f, 1.52f, 0f), new Vector3(0.1f, 0.015f, 0.12f), Gold, t, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Belt", new Vector3(0f, 0.99f, 0f), new Vector3(0.38f, 0.04f, 0.25f), Black, t, false, 0.4f);

        // His whistle on a red cord round his neck (in its own group, so a puzzle can take it away)
        Transform whistle = new GameObject(WhistleName).transform;
        whistle.SetParent(t, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(side * 0.035f, 1.39f, ChestFrontZ + 0.012f), new Vector3(0.006f, 0.2f, 0.004f), WhistleCordRed, new Vector3(0f, 0f, side * -14f), whistle, false);
        Shapes.Part(PrimitiveType.Capsule, "Whistle Metal", new Vector3(0f, 1.28f, ChestFrontZ + 0.02f), new Vector3(0.028f, 0.035f, 0.028f), Steel, new Vector3(0f, 0f, 90f), whistle, false, 0.9f);

        // A neat grey moustache
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Moustache", new Vector3(side * 0.03f, 0.075f, 0.122f), new Vector3(0.06f, 0.022f, 0.025f), grey, new Vector3(0f, 0f, side * 10f), bose.head, false, 0.15f);

        // The station master's cap: black, with a gold band, a shiny peak and a gold badge
        Transform cap = new GameObject("Station Master Cap").transform;
        cap.SetParent(bose.head, false);
        cap.localPosition = new Vector3(0f, 0.27f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Top", new Vector3(0f, 0.045f, -0.01f), new Vector3(0.29f, 0.05f, 0.3f), Black, cap, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Band", new Vector3(0f, -0.005f, 0f), new Vector3(0.265f, 0.03f, 0.275f), Gold, cap, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Cap Peak", new Vector3(0f, -0.015f, 0.15f), new Vector3(0.2f, 0.012f, 0.1f), Black, new Vector3(-10f, 0f, 0f), cap, false, 0.8f);
        Shapes.Part(PrimitiveType.Sphere, "Badge", new Vector3(0f, 0.03f, 0.142f), new Vector3(0.045f, 0.045f, 0.01f), Gold, cap, false, 0.9f);
        bose.labelHeight += HatLabelLift;

        // His green flag, rolled up on its stick, held in his left hand
        Transform flag = new GameObject(FlagName).transform;
        flag.SetParent(t, false);
        flag.localPosition = leftPalm;
        flag.localRotation = Quaternion.Euler(25f, 0f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Flag Stick Wood", new Vector3(0f, 0.18f, 0f), new Vector3(0.018f, 0.3f, 0.018f), new Color(0.55f, 0.38f, 0.2f), flag, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Rolled Flag", new Vector3(0f, 0.32f, 0.02f), new Vector3(0.05f, 0.14f, 0.05f), FlagGreen, flag, false, 0.2f);
        return bose;
    }

    // ================= Lata, the chai seller =================

    // Lata: warm, chatty and quick, and her chai is the best in town. A bright marigold sari with a red border and the
    // loose end (pallu) over her shoulder, green glass bangles, a red bindi, her hair in a bun, and her big steel kettle.
    static SuspectNPC BuildLata(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color border = new Color(0.8f, 0.12f, 0.15f);
        Color skin = new Color(0.68f, 0.48f, 0.34f);
        PersonStyle style = new PersonStyle
        {
            name = Lata, size = 0.94f, skin = skin, hair = new Color(0.06f, 0.04f, 0.03f),
            shirt = SariMarigold, longSleeves = false, pants = SariMarigold,
            shoes = new Color(0.55f, 0.3f, 0.15f), soles = Black, longHair = true, leftArmForward = true,
        };
        style.face = new FaceShape { width = 1.04f, length = 1f, eyeSize = 1.05f, noseSize = 0.95f, browAngle = 10f, browThickness = 1.1f, blush = 0.45f, grin = true, eyelashes = true, hairCut = HairCut.MiddleParting };
        SuspectNPC lata = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = lata.transform;

        // The sari: a long pleated skirt down to her feet with a red border at the bottom, and the pallu over her shoulder
        Mesh skirt = SmoothMesh.Loft(new[]
        {
            new SmoothMesh.Ring(0.04f, 0.27f, 0.22f),
            new SmoothMesh.Ring(0.45f, 0.24f, 0.19f),
            new SmoothMesh.Ring(0.85f, 0.2f, 0.15f),
            new SmoothMesh.Ring(1.02f, 0.19f, 0.135f),
        });
        Shapes.MeshPart("Sari Skirt", skirt, Vector3.zero, SariMarigold, t, 0.25f);
        Shapes.Part(PrimitiveType.Cylinder, "Sari Border", new Vector3(0f, 0.08f, 0f), new Vector3(0.545f, 0.04f, 0.445f), border, t, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Sari Pallu", new Vector3(-0.06f, 1.3f, 0.02f), new Vector3(0.14f, 0.5f, 0.27f), SariMarigold * 0.95f, new Vector3(0f, 0f, 25f), t, false, 0.25f);
        Shapes.Part(PrimitiveType.Cube, "Pallu Border", new Vector3(-0.115f, 1.27f, 0.02f), new Vector3(0.03f, 0.5f, 0.272f), border, new Vector3(0f, 0f, 25f), t, false, 0.3f);

        // Green glass bangles on both wrists (just above the hands)
        for (int i = 0; i < 3; i++)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Bangle", rightPalm + new Vector3(0f, 0.08f + i * 0.02f, 0f), new Vector3(0.075f, 0.006f, 0.075f), new Color(0.1f, 0.7f, 0.3f), t, false, 0.95f);
            Shapes.Part(PrimitiveType.Cylinder, "Bangle", leftPalm + new Vector3(0f, 0.02f, -0.07f - i * 0.02f), new Vector3(0.075f, 0.006f, 0.075f), new Color(0.1f, 0.7f, 0.3f), new Vector3(90f, 0f, 0f), t, false, 0.95f);
        }

        // A red bindi, and her hair in a bun at the back
        Shapes.Part(PrimitiveType.Sphere, "Bindi", new Vector3(0f, 0.2f, 0.128f), Vector3.one * 0.016f, new Color(0.85f, 0.05f, 0.1f), lata.head, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Hair Bun", new Vector3(0f, 0.16f, -0.13f), new Vector3(0.12f, 0.11f, 0.1f), style.hair, lata.head, false, 0.3f);

        // Her big steel kettle of chai, in her left hand
        Shapes.Part(PrimitiveType.Cylinder, "Kettle Steel", leftPalm + new Vector3(0f, -0.08f, 0.08f), new Vector3(0.14f, 0.08f, 0.14f), Steel, t, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Kettle Lid Steel", leftPalm + new Vector3(0f, 0.0f, 0.08f), new Vector3(0.1f, 0.04f, 0.1f), Steel, t, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Kettle Spout Steel", leftPalm + new Vector3(0f, -0.06f, 0.18f), new Vector3(0.02f, 0.06f, 0.02f), Steel, new Vector3(50f, 0f, 0f), t, false, 0.9f);
        return lata;
    }

    // ================= Mr. Fernandes, the engine driver =================

    // Mr. Fernandes: the jolly driver of the old steam engine, who loves it like a pet. Blue overalls over a white shirt,
    // a red neckerchief, a blue cap with driving goggles on it, a smudge of soot on his cheek, an oily rag in his pocket,
    // and his long-spouted oil can in his left hand.
    static SuspectNPC BuildFernandes(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        PersonStyle style = new PersonStyle
        {
            name = Fernandes, size = 1.0f, skin = new Color(0.62f, 0.44f, 0.3f), hair = new Color(0.1f, 0.08f, 0.06f),
            shirt = OverallBlue, longSleeves = true, pants = OverallBlue,
            shoes = Black, soles = Black, leftArmForward = true,
        };
        style.face = new FaceShape { width = 1.08f, length = 1.02f, eyeSize = 1.02f, noseSize = 1.15f, browAngle = 12f, browThickness = 1.6f, blush = 0.4f, grin = true, hairCut = HairCut.SidePart };
        SuspectNPC fernandes = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = fernandes.transform;

        // The bib of his overalls with two straps, a front pocket with an oily rag poking out, and a red neckerchief
        Shapes.Part(PrimitiveType.Cube, "Overall Bib", new Vector3(0f, 1.2f, ChestFrontZ + 0.008f), new Vector3(0.26f, 0.28f, 0.01f), OverallBlue * 0.85f, t, false, 0.15f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Overall Strap", new Vector3(side * 0.1f, 1.42f, ChestFrontZ + 0.004f), new Vector3(0.04f, 0.18f, 0.01f), OverallBlue * 0.85f, t, false, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Bib Pocket", new Vector3(0.05f, 1.16f, ChestFrontZ + 0.015f), new Vector3(0.1f, 0.08f, 0.006f), OverallBlue * 0.7f, t, false, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Oily Rag", new Vector3(0.05f, 1.22f, ChestFrontZ + 0.02f), new Vector3(0.07f, 0.06f, 0.01f), new Color(0.75f, 0.7f, 0.6f), new Vector3(0f, 0f, 15f), t, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Neckerchief", new Vector3(0f, 1.47f, ChestFrontZ + 0.01f), new Vector3(0.12f, 0.1f, 0.02f), new Color(0.85f, 0.15f, 0.12f), new Vector3(0f, 0f, 45f), t, false, 0.2f);

        // A smudge of soot on his cheek
        Shapes.Part(PrimitiveType.Sphere, "Soot Smudge", new Vector3(0.07f, 0.1f, 0.11f), new Vector3(0.05f, 0.025f, 0.01f), new Color(0.15f, 0.13f, 0.12f), new Vector3(0f, 30f, 10f), fernandes.head, false, 0.1f);

        // His blue driver's cap with the goggles resting on it
        Transform cap = new GameObject("Driver Cap").transform;
        cap.SetParent(fernandes.head, false);
        cap.localPosition = new Vector3(0f, 0.27f, 0f);
        Shapes.Part(PrimitiveType.Sphere, "Cap Top", new Vector3(0f, 0.02f, -0.01f), new Vector3(0.28f, 0.12f, 0.29f), OverallBlue * 0.9f, cap, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Cap Peak", new Vector3(0f, -0.01f, 0.15f), new Vector3(0.2f, 0.012f, 0.09f), OverallBlue * 0.7f, new Vector3(-8f, 0f, 0f), cap, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Goggle Glass", new Vector3(side * 0.05f, 0.06f, 0.1f), new Vector3(0.06f, 0.012f, 0.06f), new Color(0.6f, 0.8f, 0.9f), new Vector3(70f, 0f, 0f), cap, false, 0.95f);
        Shapes.Part(PrimitiveType.Cube, "Goggle Strap", new Vector3(0f, 0.05f, 0.06f), new Vector3(0.27f, 0.02f, 0.12f), new Color(0.45f, 0.3f, 0.2f), cap, false, 0.3f);
        fernandes.labelHeight += HatLabelLift;

        // His oil can with its long thin spout, in his left hand
        Shapes.Part(PrimitiveType.Cylinder, "Oil Can Tin", leftPalm + new Vector3(0f, -0.07f, 0.06f), new Vector3(0.1f, 0.06f, 0.1f), new Color(0.75f, 0.2f, 0.15f), t, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Oil Can Spout Tin", leftPalm + new Vector3(0f, 0.04f, 0.15f), new Vector3(0.012f, 0.1f, 0.012f), Steel, new Vector3(55f, 0f, 0f), t, false, 0.8f);
        return fernandes;
    }
}
