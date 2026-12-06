using UnityEngine;

// SpacePeople builds everyone on Star Base Seven, the space station:
//   the family, visiting space for a holiday - Rohan (with his cricket bat - he wants to try a space shot), Meera (her
//   blue hoodie), Dad (with his coffee, even in space), Mom (teal kurta and dupatta) and Dadi (cream sari, shawl,
//   glasses and walking stick) - and the three people who live and work on the station:
//   Commander Asha, the station commander: a navy-blue jumpsuit with gold stripes on the shoulders, a mission patch,
//     a name tag, short hair, and a headset with a little microphone;
//   Dr. Osei, the scientist: a white lab coat over an orange jumpsuit, round glasses, a short beard, and his tablet;
//   Chef Marco, the space cook: a green jumpsuit, a white apron, a tall chef's hat, a curly moustache, and his ladle.
// Each space puzzle picks four of them and says where they stand.
public static class SpacePeople
{
    // ---------- Names (as shown on labels and answer buttons) ----------
    public const string Rohan = "Rohan";
    public const string Meera = "Meera";
    public const string Dad = "Dad";
    public const string Mom = "Mom";
    public const string Dadi = "Dadi";
    public const string Asha = "Commander Asha";
    public const string Osei = "Dr. Osei";
    public const string Marco = "Chef Marco";

    // ---------- Colours ----------
    static readonly Color Gold = new Color(0.95f, 0.78f, 0.3f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);
    static readonly Color Steel = new Color(0.78f, 0.8f, 0.83f);
    public static readonly Color CommanderBlue = new Color(0.12f, 0.2f, 0.42f);
    public static readonly Color ScienceOrange = new Color(0.95f, 0.5f, 0.15f);
    public static readonly Color CookGreen = new Color(0.25f, 0.55f, 0.4f);

    // ---------- Body measurements used for clothes (adult body space, metres) ----------
    const float ChestFrontZ = 0.12f;

    // How much higher a name tag floats over a hat
    const float HatLabelLift = 0.1f;

    // Build one space person by name, standing at "position" and turned to face "lookAt".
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
            case Asha: return BuildAsha(position, lookAt, out rightPalm);
            case Osei: return BuildOsei(position, lookAt, out rightPalm);
            case Marco: return BuildMarco(position, lookAt, out rightPalm);
            default:
                Debug.LogError("SpacePeople does not know anyone called " + name);
                return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm);
        }
    }

    // Build one space person by name, for the clean "Meet the suspects" photos
    public static SuspectNPC BuildForPhoto(string name, Vector3 position, Vector3 lookAt)
    {
        return Build(name, position, lookAt, out _);
    }

    // A round mission patch on the chest: a coloured disc with a little gold star
    static void MissionPatch(Transform t, Vector3 position, Color colour)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Mission Patch", position, new Vector3(0.08f, 0.004f, 0.08f), colour, new Vector3(90f, 0f, 0f), t, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Patch Star", position + new Vector3(0f, 0f, 0.004f), new Vector3(0.03f, 0.03f, 0.004f), Gold, t, false, 0.8f);
    }

    // A name tag on the chest
    static void NameTag(Transform t, string name)
    {
        Transform tag = SchoolProps.OnSurface(t, "Name Tag", new Vector3(-0.08f, 1.3f, ChestFrontZ + 0.012f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Tag Plate", new Vector3(0f, 0f, -0.001f), new Vector3(0.11f, 0.035f, 0.004f), Color.white, tag, false, 0.4f);
        SchoolProps.Write(tag, name, Vector2.zero, 0.022f, Black).transform.localPosition += new Vector3(0f, 0f, -0.003f);
    }

    // ================= Commander Asha =================

    // Commander Asha: calm, kind and in charge of everything on the station. A navy-blue jumpsuit with gold stripes on
    // the shoulders, a mission patch, a name tag, short hair, and a headset with a little microphone.
    static SuspectNPC BuildAsha(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        PersonStyle style = new PersonStyle
        {
            name = Asha, size = 0.97f, skin = new Color(0.66f, 0.47f, 0.33f), hair = new Color(0.07f, 0.05f, 0.04f),
            shirt = CommanderBlue, longSleeves = true, pants = CommanderBlue,
            shoes = new Color(0.85f, 0.85f, 0.88f), soles = Black,
        };
        style.face = new FaceShape { width = 0.98f, length = 1.04f, eyeSize = 1.02f, noseSize = 0.95f, browAngle = 4f, browThickness = 1.3f, blush = 0.3f, eyelashes = true, hairCut = HairCut.SidePart };
        SuspectNPC asha = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = asha.transform;

        // Gold stripes on her shoulders, the mission patch, her name tag and a silver belt
        for (int side = -1; side <= 1; side += 2)
            for (int s = 0; s < 3; s++)
                Shapes.Part(PrimitiveType.Cube, "Commander Stripe", new Vector3(side * 0.17f, 1.53f, -0.04f + s * 0.04f), new Vector3(0.1f, 0.012f, 0.018f), Gold, t, false, 0.8f);
        MissionPatch(t, new Vector3(0.09f, 1.32f, ChestFrontZ + 0.012f), new Color(0.85f, 0.2f, 0.2f));
        NameTag(t, "ASHA");
        Shapes.Part(PrimitiveType.Cube, "Belt Steel", new Vector3(0f, 0.99f, 0f), new Vector3(0.38f, 0.05f, 0.25f), Steel, t, false, 0.8f);

        // Her headset: a band over her head, an ear piece and a little microphone in front of her mouth
        Transform head = asha.head;
        Shapes.Part(PrimitiveType.Cube, "Headset Band", new Vector3(0f, 0.27f, 0f), new Vector3(0.27f, 0.02f, 0.03f), Black, head, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Headset Ear", new Vector3(0.135f, 0.12f, 0f), new Vector3(0.07f, 0.02f, 0.07f), Black, new Vector3(0f, 0f, 90f), head, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Headset Arm", new Vector3(0.12f, 0.07f, 0.07f), new Vector3(0.012f, 0.012f, 0.13f), Black, new Vector3(0f, -25f, 0f), head, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Microphone", new Vector3(0.07f, 0.06f, 0.13f), Vector3.one * 0.025f, Black, head, false, 0.5f);
        return asha;
    }

    // ================= Dr. Osei, the scientist =================

    // Dr. Osei: curious about absolutely everything, and always in the middle of an experiment. A white lab coat over
    // an orange jumpsuit, round glasses, a short neat beard, and his tablet in his left hand.
    static SuspectNPC BuildOsei(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.08f, 0.06f, 0.05f);
        PersonStyle style = new PersonStyle
        {
            name = Osei, size = 1.0f, skin = new Color(0.4f, 0.27f, 0.19f), hair = hair,
            shirt = ScienceOrange, longSleeves = true, pants = ScienceOrange,
            shoes = Black, soles = Black, leftArmForward = true,
        };
        style.face = new FaceShape { width = 1.04f, length = 1.06f, eyeSize = 1.0f, noseSize = 1.12f, browAngle = 10f, browThickness = 1.4f, blush = 0.15f, grin = true, hairCut = HairCut.Fringe, glasses = true };
        SuspectNPC osei = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = osei.transform;

        // The white lab coat: two front panels, a long back and its pockets (with pens!)
        Color coat = new Color(0.96f, 0.96f, 0.95f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Lab Coat", new Vector3(side * 0.12f, 1.05f, ChestFrontZ + 0.015f), new Vector3(0.14f, 0.85f, 0.02f), coat, t, false, 0.2f);
            Shapes.Part(PrimitiveType.Cube, "Coat Pocket", new Vector3(side * 0.12f, 0.85f, ChestFrontZ + 0.028f), new Vector3(0.1f, 0.1f, 0.008f), coat * 0.95f, t, false, 0.2f);
        }
        Shapes.Part(PrimitiveType.Cube, "Lab Coat", new Vector3(0f, 1.05f, -0.12f), new Vector3(0.4f, 0.85f, 0.02f), coat, t, false, 0.2f);
        for (int p = 0; p < 2; p++)
            Shapes.Part(PrimitiveType.Cylinder, "Pen", new Vector3(-0.15f + p * 0.03f, 1.36f, ChestFrontZ + 0.03f), new Vector3(0.012f, 0.05f, 0.012f), p == 0 ? new Color(0.2f, 0.3f, 0.85f) : new Color(0.85f, 0.15f, 0.15f), t, false, 0.5f);
        NameTag(t, "DR. OSEI");

        // A short, neat beard
        Shapes.Part(PrimitiveType.Sphere, "Beard", new Vector3(0f, 0.02f, 0.07f), new Vector3(0.19f, 0.12f, 0.13f), hair, osei.head, false, 0.15f);

        // His tablet, held in his left hand, its screen glowing
        Shapes.Part(PrimitiveType.Cube, "Tablet", leftPalm + new Vector3(0f, 0.03f, 0.07f), new Vector3(0.18f, 0.012f, 0.24f), Black, new Vector3(-30f, 0f, 0f), t, false, 0.8f);
        GameObject screen = Shapes.Part(PrimitiveType.Cube, "Tablet Screen", leftPalm + new Vector3(0f, 0.037f, 0.072f), new Vector3(0.16f, 0.004f, 0.21f), new Color(0.3f, 0.7f, 0.95f), new Vector3(-30f, 0f, 0f), t, false, 0.9f);
        Shapes.Glow(screen, new Color(0.15f, 0.35f, 0.5f));
        return osei;
    }

    // ================= Chef Marco, the space cook =================

    // Chef Marco: loud, cheerful and proud of his space food. A green jumpsuit, a white apron, a tall puffy chef's hat,
    // a big curly moustache, and his ladle in his left hand.
    static SuspectNPC BuildMarco(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.15f, 0.1f, 0.07f);
        PersonStyle style = new PersonStyle
        {
            name = Marco, size = 1.0f, skin = new Color(0.82f, 0.64f, 0.5f), hair = hair,
            shirt = CookGreen, longSleeves = false, pants = CookGreen,
            shoes = Black, soles = Black, leftArmForward = true,
        };
        style.face = new FaceShape { width = 1.12f, length = 1.0f, eyeSize = 1.0f, noseSize = 1.2f, browAngle = 12f, browThickness = 1.6f, blush = 0.55f, grin = true, hairCut = HairCut.SidePart };
        SuspectNPC marco = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = marco.transform;

        // A white apron with a tie round the middle
        Shapes.Part(PrimitiveType.Cube, "Apron", new Vector3(0f, 1.15f, ChestFrontZ + 0.012f), new Vector3(0.28f, 0.34f, 0.02f), Color.white, t, false, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Apron", new Vector3(0f, 0.78f, 0.15f), new Vector3(0.38f, 0.44f, 0.02f), Color.white, t, false, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Apron Tie", new Vector3(0f, 0.99f, 0f), new Vector3(0.39f, 0.03f, 0.26f), Color.white, t, false, 0.15f);
        NameTag(t, "MARCO");

        // A big curly moustache
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Moustache", new Vector3(side * 0.04f, 0.075f, 0.122f), new Vector3(0.08f, 0.028f, 0.03f), hair, new Vector3(0f, 0f, side * -12f), marco.head, false, 0.2f);
            Shapes.Part(PrimitiveType.Sphere, "Moustache Curl", new Vector3(side * 0.085f, 0.09f, 0.11f), Vector3.one * 0.022f, hair, marco.head, false, 0.2f);
        }

        // The tall, puffy chef's hat
        Transform hat = new GameObject("Chef Hat").transform;
        hat.SetParent(marco.head, false);
        hat.localPosition = new Vector3(0f, 0.27f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Band", new Vector3(0f, 0.02f, 0f), new Vector3(0.27f, 0.05f, 0.27f), Color.white, hat, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Hat Puff", new Vector3(0f, 0.16f, 0f), new Vector3(0.34f, 0.24f, 0.34f), Color.white, hat, false, 0.2f);
        marco.labelHeight += HatLabelLift * 2f;

        // His ladle, held in his left hand
        Shapes.Part(PrimitiveType.Cylinder, "Ladle Handle Steel", leftPalm + new Vector3(0f, 0.08f, 0.04f), new Vector3(0.018f, 0.14f, 0.018f), Steel, new Vector3(-20f, 0f, 0f), t, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Ladle Bowl Steel", leftPalm + new Vector3(0f, -0.06f, 0.0f), new Vector3(0.08f, 0.05f, 0.08f), Steel, t, false, 0.9f);
        return marco;
    }
}
