using UnityEngine;

// SchoolPeople builds everyone in "School Day Secrets":
//   the children in school uniform: Rohan, Meera, Aarav (Rohan's best friend) and Priya (the class monitor),
//   Mrs. Sharma the class teacher (in a sari), Mr. Kapoor the principal (in a suit),
//   and Gopal the school watchman (khaki uniform, cap and whistle).
// Each school puzzle picks four of them and says where they stand.
// All measurements are for an adult body (CharacterBuilder scales kids down).
public static class SchoolPeople
{
    // ---------- Names (as shown on labels and answer buttons) ----------
    public const string Rohan = "Rohan";
    public const string Meera = "Meera";
    public const string Aarav = "Aarav";
    public const string Priya = "Priya";
    public const string Sharma = "Mrs. Sharma";
    public const string Kapoor = "Mr. Kapoor";
    public const string Gopal = "Gopal";

    // ---------- School uniform colours ----------
    static readonly Color UniformShirt = new Color(0.95f, 0.96f, 0.97f);  // white shirt
    public static readonly Color UniformNavy = new Color(0.13f, 0.17f, 0.34f); // trousers, skirt and pinafore
    static readonly Color TieRed = new Color(0.68f, 0.1f, 0.13f);
    static readonly Color TieGold = new Color(0.95f, 0.78f, 0.2f);          // stripes on the tie, the crest
    static readonly Color SchoolShoeBlack = new Color(0.07f, 0.07f, 0.08f);
    static readonly Color SockWhite = new Color(0.93f, 0.93f, 0.95f);
    static readonly Color BeltBlack = new Color(0.08f, 0.08f, 0.08f);
    static readonly Color Brass = new Color(0.85f, 0.7f, 0.3f);
    static readonly Color Silver = new Color(0.78f, 0.8f, 0.83f);
    static readonly Color Black = new Color(0.03f, 0.03f, 0.03f);

    // ---------- Body measurements used for clothes (adult body space, metres) ----------
    const float ChestFrontZ = 0.12f;   // front of the chest
    const float NeckY = 1.5f;          // where a collar sits
    const float BeltY = 0.99f;         // waist height

    // How much higher a name tag floats when someone wears a cap
    const float CapLabelLift = 0.1f;

    // Build one school person by name, standing at "position" and turned to face "lookAt".
    // rightPalm = centre of their right hand (in their body space), for clues placed in their hand.
    public static SuspectNPC Build(string name, Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        switch (name)
        {
            case Rohan: return BuildRohan(position, lookAt, out rightPalm);
            case Meera: return BuildMeera(position, lookAt, out rightPalm);
            case Aarav: return BuildAarav(position, lookAt, out rightPalm);
            case Priya: return BuildPriya(position, lookAt, out rightPalm);
            case Sharma: return BuildSharma(position, lookAt, out rightPalm);
            case Kapoor: return BuildKapoor(position, lookAt, out rightPalm);
            case Gopal: return BuildGopal(position, lookAt, out rightPalm);
            default:
                Debug.LogError("SchoolPeople does not know anyone called " + name);
                return BuildRohan(position, lookAt, out rightPalm);
        }
    }

    // Build one school person by name, for the clean "Meet the suspects" photos
    public static SuspectNPC BuildForPhoto(string name, Vector3 position, Vector3 lookAt)
    {
        return Build(name, position, lookAt, out _);
    }

    // ================= The children =================

    // Rohan at school: a neat uniform (white shirt, red tie, navy trousers), his hands by his sides
    static SuspectNPC BuildRohan(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        PersonStyle style = BoyStyle(Rohan, 0.82f, new Color(0.8f, 0.6f, 0.45f), new Color(0.08f, 0.06f, 0.05f));
        style.face = Faces.Rohan; // the same face in every place (see Faces.cs)
        SuspectNPC rohan = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        AddShirtAndTie(rohan.transform, true);
        AddBelt(rohan.transform);
        return rohan;
    }

    // Meera at school: white shirt, navy pinafore dress, white socks, ponytail; right hand held up in front
    static SuspectNPC BuildMeera(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        PersonStyle style = GirlStyle(Meera, 0.78f, new Color(0.82f, 0.62f, 0.48f), new Color(0.12f, 0.07f, 0.05f));
        style.longHair = true;
        style.rightArmForward = true;
        style.face = Faces.Meera; // the same face in every place (see Faces.cs)
        SuspectNPC meera = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        AddPinafore(meera.transform, style.skin);
        AddShirtAndTie(meera.transform, false);
        return meera;
    }

    // Aarav: Rohan's football-mad best friend. Messy hair, shirt hanging out, tie pulled loose.
    static SuspectNPC BuildAarav(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.1f, 0.07f, 0.05f);
        PersonStyle style = BoyStyle(Aarav, 0.83f, new Color(0.68f, 0.48f, 0.34f), hair);
        style.face = Faces.Aarav; // the same face in every place (see Faces.cs)
        SuspectNPC aarav = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = aarav.transform;

        // Shirt hanging out over his trousers (no belt showing), and a loose, crooked tie
        Shapes.Part(PrimitiveType.Cylinder, "Untucked Shirt", new Vector3(0f, 0.95f, 0f), new Vector3(0.36f, 0.07f, 0.25f), UniformShirt, t, false, 0.08f);
        AddCollar(t);
        Shapes.Part(PrimitiveType.Sphere, "Loose Tie Knot", new Vector3(0.02f, 1.43f, ChestFrontZ + 0.012f), new Vector3(0.045f, 0.04f, 0.03f), TieRed, t, false);
        Shapes.Part(PrimitiveType.Cube, "Loose Tie", new Vector3(0.035f, 1.25f, ChestFrontZ + 0.01f), new Vector3(0.05f, 0.32f, 0.012f), TieRed, new Vector3(0f, 0f, 8f), t, false);
        AddCrest(t);

        // Messy hair: little tufts sticking up all over
        for (int i = 0; i < 6; i++)
        {
            float angle = i * 60f * Mathf.Deg2Rad;
            Vector3 spot = new Vector3(Mathf.Cos(angle) * 0.07f, 0.29f, Mathf.Sin(angle) * 0.07f - 0.01f);
            float tilt = i % 2 == 0 ? 25f : -20f; // each tuft leans a different way
            Shapes.Part(PrimitiveType.Sphere, "Messy Hair Tuft", spot, new Vector3(0.06f, 0.06f, 0.05f), hair, new Vector3(tilt, i * 60f, -tilt), aarav.head, false, 0.35f);
        }

        // A plaster on his knee from playing football
        Shapes.Part(PrimitiveType.Cube, "Plaster", new Vector3(0.1f, 0.52f, 0.07f), new Vector3(0.06f, 0.025f, 0.01f), new Color(0.92f, 0.78f, 0.62f), t, false);
        return aarav;
    }

    // Priya: the class monitor. White shirt, navy pinafore, two plaits with red ribbons and a gold MONITOR badge.
    // Her right hand is held up in front of her.
    static SuspectNPC BuildPriya(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.06f, 0.04f, 0.03f);
        PersonStyle style = GirlStyle(Priya, 0.8f, new Color(0.74f, 0.53f, 0.4f), hair);
        style.face = Faces.Priya; // the same face in every place (see Faces.cs)
        style.rightArmForward = true;
        SuspectNPC priya = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = priya.transform;
        AddPinafore(t, style.skin);
        AddShirtAndTie(t, false);

        // Two plaits hanging behind her shoulders, each tied with a red ribbon
        Color ribbon = new Color(0.85f, 0.1f, 0.15f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Capsule, "Plait", new Vector3(side * 0.1f, 0.0f, -0.07f), new Vector3(0.05f, 0.13f, 0.05f), hair, new Vector3(10f, 0f, side * -6f), priya.head, false, 0.35f);
            Shapes.Part(PrimitiveType.Sphere, "Ribbon", new Vector3(side * 0.112f, -0.12f, -0.09f), new Vector3(0.07f, 0.035f, 0.035f), ribbon, priya.head, false, 0.5f);
        }

        // The gold monitor badge on her pinafore
        Transform badgeSpot = MonitorBadgeHolder(t);
        Shapes.Part(PrimitiveType.Cylinder, "Monitor Badge", Vector3.zero, new Vector3(0.07f, 0.004f, 0.07f), TieGold, new Vector3(90f, 0f, 0f), badgeSpot, false, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Monitor Badge Middle", new Vector3(0f, 0f, 0.003f), new Vector3(0.05f, 0.003f, 0.05f), new Color(0.15f, 0.3f, 0.65f), new Vector3(90f, 0f, 0f), badgeSpot, false, 0.6f);
        Transform words = new GameObject("Badge Words").transform;
        words.SetParent(badgeSpot, false);
        words.localRotation = Quaternion.Euler(0f, 180f, 0f); // readable from the front
        Shapes.Text(words, "MONITOR", new Vector3(0f, 0f, -0.006f), 0.012f, Color.white);
        return priya;
    }

    // Where Priya's monitor badge is (in her body space). Puzzles put foam or paint on it.
    public static readonly Vector3 PriyaBadge = new Vector3(0.08f, 1.24f, ChestFrontZ + 0.02f);

    // A little holder for the badge, so it sits flat on her chest
    static Transform MonitorBadgeHolder(Transform t)
    {
        Transform holder = new GameObject("Badge").transform;
        holder.SetParent(t, false);
        holder.localPosition = PriyaBadge;
        return holder;
    }

    // ================= The grown-ups =================

    // Mrs. Sharma, the class teacher: a peach sari with a gold border, maroon blouse, hair in a bun,
    // glasses on a chain, a red bindi, bangles, and her red marking pen in her right hand.
    static SuspectNPC BuildSharma(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color sari = new Color(0.95f, 0.6f, 0.42f);
        Color border = new Color(0.9f, 0.72f, 0.2f);
        Color blouse = new Color(0.55f, 0.12f, 0.2f);
        Color hair = new Color(0.1f, 0.08f, 0.07f);
        PersonStyle style = new PersonStyle
        {
            name = Sharma, size = 0.93f, skin = new Color(0.78f, 0.58f, 0.44f), hair = hair,
            shirt = blouse, longSleeves = false, pants = sari,
            shoes = new Color(0.45f, 0.28f, 0.15f), soles = new Color(0.3f, 0.2f, 0.12f), rightArmForward = true
        };
        SuspectNPC sharma = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = sharma.transform;

        // The sari: a long skirt to the ankles with a gold border...
        Shapes.Part(PrimitiveType.Cylinder, "Sari Skirt", new Vector3(0f, 0.53f, 0f), new Vector3(0.38f, 0.46f, 0.31f), sari, t, false, 0.15f);
        Shapes.Part(PrimitiveType.Cylinder, "Sari Border", new Vector3(0f, 0.1f, 0f), new Vector3(0.385f, 0.03f, 0.315f), border, t, false, 0.5f);
        for (int i = 0; i < 4; i++) // pleats at the front
            Shapes.Part(PrimitiveType.Cube, "Sari Pleat", new Vector3(-0.045f + i * 0.03f, 0.5f, 0.155f), new Vector3(0.008f, 0.75f, 0.01f), sari * 0.85f, t, false);

        // ...and the "pallu", the end of the sari, across the chest and over the left shoulder down her back
        Shapes.Part(PrimitiveType.Cube, "Sari Pallu Front", new Vector3(-0.02f, 1.2f, ChestFrontZ + 0.012f), new Vector3(0.13f, 0.5f, 0.02f), sari, new Vector3(0f, 0f, -32f), t, false, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Pallu Border", new Vector3(-0.065f, 1.2f, ChestFrontZ + 0.024f), new Vector3(0.02f, 0.5f, 0.005f), border, new Vector3(0f, 0f, -32f), t, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Sari Pallu Back", new Vector3(-0.16f, 1.12f, -0.13f), new Vector3(0.15f, 0.62f, 0.02f), sari, t, false, 0.15f);
        Shapes.Part(PrimitiveType.Sphere, "Pallu Over Shoulder", new Vector3(-0.19f, 1.46f, 0f), new Vector3(0.16f, 0.06f, 0.26f), sari, t, false, 0.15f);

        // Hair in a neat bun, a red bindi, and glasses on a thin gold chain
        Shapes.Part(PrimitiveType.Sphere, "Hair Bun", new Vector3(0f, 0.15f, -0.15f), new Vector3(0.12f, 0.11f, 0.1f), hair, sharma.head, false, 0.35f);
        Shapes.Part(PrimitiveType.Sphere, "Bindi", new Vector3(0f, 0.178f, 0.122f), Vector3.one * 0.012f, new Color(0.85f, 0.05f, 0.1f), sharma.head, false, 0.6f);
        AddGlasses(sharma.head, new Color(0.35f, 0.2f, 0.1f));
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Glasses Chain", new Vector3(side * 0.115f, 0.07f, 0.02f), new Vector3(0.003f, 0.15f, 0.003f), border, new Vector3(-15f, 0f, 0f), sharma.head, false, 0.8f);

        // Gold bangles on her left wrist
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Bangle", leftPalm + new Vector3(0f, 0.07f + i * 0.012f, 0f), new Vector3(0.075f, 0.004f, 0.075f), border, t, false, 0.9f);

        // Her red marking pen, held in her right hand
        Shapes.Part(PrimitiveType.Cylinder, "Red Pen", rightPalm + new Vector3(0f, 0f, 0.02f), new Vector3(0.014f, 0.07f, 0.014f), new Color(0.85f, 0.08f, 0.08f), new Vector3(90f, 0f, 0f), t, false, 0.6f);
        return sharma;
    }

    // Mr. Kapoor, the principal: tall, grey hair, glasses, a navy blazer with a maroon tie,
    // and the big bunch of school keys hanging at his side.
    static SuspectNPC BuildKapoor(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color blazer = new Color(0.14f, 0.17f, 0.27f);
        Color hair = new Color(0.72f, 0.72f, 0.72f);
        PersonStyle style = new PersonStyle
        {
            name = Kapoor, size = 1.04f, skin = new Color(0.74f, 0.55f, 0.41f), hair = hair,
            shirt = blazer, longSleeves = true, pants = new Color(0.36f, 0.37f, 0.4f),
            shoes = new Color(0.05f, 0.05f, 0.05f), soles = new Color(0.04f, 0.04f, 0.04f)
        };
        SuspectNPC kapoor = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = kapoor.transform;

        // White shirt and maroon tie showing in the V of the blazer, with lapels on each side
        Shapes.Part(PrimitiveType.Cube, "Shirt Front", new Vector3(0f, 1.38f, ChestFrontZ + 0.003f), new Vector3(0.11f, 0.2f, 0.01f), UniformShirt, t, false);
        Shapes.Part(PrimitiveType.Cube, "Tie", new Vector3(0f, 1.36f, ChestFrontZ + 0.01f), new Vector3(0.035f, 0.2f, 0.008f), new Color(0.45f, 0.08f, 0.12f), t, false, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Lapel", new Vector3(side * 0.07f, 1.36f, ChestFrontZ + 0.012f), new Vector3(0.05f, 0.24f, 0.012f), blazer * 0.8f, new Vector3(0f, 0f, side * 14f), t, false);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Sphere, "Blazer Button", new Vector3(0f, 1.18f - i * 0.1f, 0.115f), Vector3.one * 0.018f, Black, t, false, 0.7f);

        // The blazer hangs down over his hips, with a white handkerchief in the top pocket
        Shapes.Part(PrimitiveType.Cylinder, "Blazer Hem", new Vector3(0f, 0.95f, 0f), new Vector3(0.37f, 0.08f, 0.26f), blazer, t, false, 0.08f);
        Shapes.Part(PrimitiveType.Cube, "Pocket Square", new Vector3(-0.1f, 1.39f, ChestFrontZ + 0.006f), new Vector3(0.05f, 0.02f, 0.008f), Color.white, t, false);

        // Glasses and a neat grey moustache, on the head so they turn with it
        AddGlasses(kapoor.head, Black);
        Shapes.Part(PrimitiveType.Cube, "Moustache", new Vector3(0f, 0.078f, 0.12f), new Vector3(0.07f, 0.014f, 0.015f), hair * 0.9f, kapoor.head, false);

        BuildKeyBunch(t, new Vector3(0.21f, 0.92f, 0.05f));
        return kapoor;
    }

    // A big metal ring of school keys, hanging from a clip at his belt
    static void BuildKeyBunch(Transform parent, Vector3 position)
    {
        Transform keys = new GameObject("School Keys").transform;
        keys.SetParent(parent, false);
        keys.localPosition = position;
        Shapes.Part(PrimitiveType.Cylinder, "Key Ring", Vector3.zero, new Vector3(0.06f, 0.003f, 0.06f), Silver, new Vector3(0f, 0f, 90f), keys, false, 0.9f);
        for (int i = 0; i < 6; i++)
        {
            float tilt = -40f + i * 16f;
            Color metal = i % 2 == 0 ? Silver : Brass;
            Shapes.Part(PrimitiveType.Cube, "Key", new Vector3(0f, -0.04f, 0f), new Vector3(0.006f, 0.06f, 0.018f), metal, new Vector3(tilt, 0f, 0f), keys, false, 0.9f);
        }
    }

    // Gopal, the watchman: khaki uniform with shoulder straps and pockets, a peaked cap,
    // a whistle on a white cord, a thick black moustache, and a bamboo stick in his left hand.
    static SuspectNPC BuildGopal(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color khaki = new Color(0.62f, 0.55f, 0.37f);
        Color hair = new Color(0.05f, 0.04f, 0.04f);
        PersonStyle style = new PersonStyle
        {
            name = Gopal, size = 0.98f, skin = new Color(0.52f, 0.36f, 0.25f), hair = hair,
            shirt = khaki, longSleeves = false, pants = khaki * 0.88f,
            shoes = Black, soles = Black, leftArmForward = true
        };
        style.pants.a = 1f;
        SuspectNPC gopal = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = gopal.transform;

        // Uniform details: collar, shoulder straps, two chest pockets with flaps, buttons and a black belt with a brass buckle
        AddCollar(t, khaki * 0.95f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Shoulder Strap", new Vector3(side * 0.18f, 1.505f, 0f), new Vector3(0.1f, 0.012f, 0.05f), khaki * 0.8f, t, false);
            Shapes.Part(PrimitiveType.Cube, "Chest Pocket", new Vector3(side * 0.09f, 1.32f, ChestFrontZ + 0.004f), new Vector3(0.09f, 0.1f, 0.01f), khaki * 0.92f, t, false);
            Shapes.Part(PrimitiveType.Cube, "Pocket Flap", new Vector3(side * 0.09f, 1.375f, ChestFrontZ + 0.01f), new Vector3(0.095f, 0.03f, 0.01f), khaki * 0.8f, t, false);
        }
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Button", new Vector3(0f, 1.42f - i * 0.12f, 0.122f), Vector3.one * 0.014f, Brass, t, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Belt", new Vector3(0f, BeltY, 0f), new Vector3(0.35f, 0.045f, 0.23f), BeltBlack, t, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Belt Buckle", new Vector3(0f, BeltY, 0.117f), new Vector3(0.06f, 0.04f, 0.01f), Brass, t, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Name Badge", new Vector3(0.09f, 1.25f, ChestFrontZ + 0.004f), new Vector3(0.08f, 0.02f, 0.006f), Color.white, t, false);

        // Whistle on a white cord, from his collar down to his left pocket
        Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(-0.05f, 1.42f, ChestFrontZ + 0.012f), new Vector3(0.006f, 0.16f, 0.004f), Color.white, new Vector3(0f, 0f, -18f), t, false);
        Shapes.Part(PrimitiveType.Capsule, "Whistle", new Vector3(-0.08f, 1.33f, ChestFrontZ + 0.02f), new Vector3(0.022f, 0.025f, 0.022f), Silver, new Vector3(0f, 0f, 90f), t, false, 0.95f);

        // Thick black moustache and his watchman's cap
        Shapes.Part(PrimitiveType.Sphere, "Moustache", new Vector3(0f, 0.077f, 0.118f), new Vector3(0.11f, 0.026f, 0.028f), hair, gopal.head, false);
        Transform cap = BuildWatchmanCap(gopal.head);
        cap.localPosition = new Vector3(0f, 0.25f, 0.005f);
        gopal.labelHeight += CapLabelLift;

        // A bamboo stick (lathi), held upright in his left hand
        Color bamboo = new Color(0.78f, 0.66f, 0.4f);
        Transform stick = new GameObject("Bamboo Stick").transform;
        stick.SetParent(t, false);
        stick.localPosition = new Vector3(leftPalm.x, 0f, leftPalm.z);
        Shapes.Part(PrimitiveType.Cylinder, "Stick", new Vector3(0f, 0.65f, 0f), new Vector3(0.03f, 0.65f, 0.03f), bamboo, stick, false, 0.3f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Stick Joint", new Vector3(0f, 0.25f + i * 0.3f, 0f), new Vector3(0.034f, 0.006f, 0.034f), bamboo * 0.8f, stick, false);
        return gopal;
    }

    // Name of Gopal's cap object (puzzles find it to take the cap off him)
    public const string CapName = "Watchman Cap";

    // Gopal's khaki peaked cap with a shiny badge. Its middle is at the parent's origin.
    public static Transform BuildWatchmanCap(Transform parent)
    {
        Color capKhaki = new Color(0.55f, 0.49f, 0.32f);
        Transform cap = new GameObject(CapName).transform;
        cap.SetParent(parent, false);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Band", new Vector3(0f, 0f, 0f), new Vector3(0.245f, 0.035f, 0.26f), capKhaki * 0.85f, cap, false);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Top", new Vector3(0f, 0.05f, 0f), new Vector3(0.27f, 0.02f, 0.29f), capKhaki, new Vector3(-4f, 0f, 0f), cap, false);
        Shapes.Part(PrimitiveType.Cube, "Cap Peak", new Vector3(0f, -0.02f, 0.13f), new Vector3(0.2f, 0.012f, 0.09f), Black, new Vector3(18f, 0f, 0f), cap, false, 0.7f);
        Shapes.Part(PrimitiveType.Sphere, "Cap Badge", new Vector3(0f, 0.025f, 0.13f), new Vector3(0.04f, 0.04f, 0.01f), Brass, cap, false, 0.9f);
        return cap;
    }

    // Take Gopal's cap off his head (used when somebody else has "borrowed" it)
    public static void TakeOffCap(SuspectNPC gopal)
    {
        Transform cap = gopal.head.Find(CapName);
        if (cap != null) cap.gameObject.SetActive(false);
        gopal.labelHeight -= CapLabelLift;
    }

    // ================= Uniform pieces =================

    // A boy's uniform look: white short-sleeved shirt, navy trousers, black school shoes
    static PersonStyle BoyStyle(string name, float size, Color skin, Color hair)
    {
        return new PersonStyle
        {
            name = name, size = size, headSize = 1.12f, skin = skin, hair = hair,
            shirt = UniformShirt, longSleeves = false, pants = UniformNavy,
            shoes = SchoolShoeBlack, soles = new Color(0.15f, 0.15f, 0.15f)
        };
    }

    // A girl's uniform look: white shirt, bare legs under a navy skirt (added by AddPinafore), black shoes.
    // The legs use the skin colour, because the skirt covers the top of them.
    static PersonStyle GirlStyle(string name, float size, Color skin, Color hair)
    {
        return new PersonStyle
        {
            name = name, size = size, headSize = 1.12f, skin = skin, hair = hair,
            shirt = UniformShirt, longSleeves = false, pants = skin,
            shoes = SchoolShoeBlack, soles = new Color(0.15f, 0.15f, 0.15f)
        };
    }

    // White collar, red tie with gold stripes, and the school crest on the shirt pocket.
    // A girl's tie is shorter (the pinafore covers the bottom of it).
    static void AddShirtAndTie(Transform t, bool longTie)
    {
        AddCollar(t);
        float length = longTie ? 0.36f : 0.2f;
        Shapes.Part(PrimitiveType.Sphere, "Tie Knot", new Vector3(0f, 1.48f, ChestFrontZ + 0.01f), new Vector3(0.045f, 0.04f, 0.03f), TieRed, t, false);
        Shapes.Part(PrimitiveType.Cube, "Tie", new Vector3(0f, 1.47f - length / 2f, ChestFrontZ + 0.008f), new Vector3(0.055f, length, 0.012f), TieRed, new Vector3(-4f, 0f, 0f), t, false);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Tie Stripe", new Vector3(0f, 1.42f - i * 0.07f, ChestFrontZ + 0.016f), new Vector3(0.056f, 0.008f, 0.004f), TieGold, new Vector3(-4f, 0f, 30f), t, false);
        AddCrest(t);
    }

    // The two points of a shirt collar round the neck
    static void AddCollar(Transform t)
    {
        AddCollar(t, UniformShirt);
    }

    // The two points of a collar, in a chosen colour
    static void AddCollar(Transform t, Color color)
    {
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Collar", new Vector3(side * 0.045f, NeckY, 0.09f), new Vector3(0.07f, 0.045f, 0.02f), color * 0.97f, new Vector3(0f, 0f, side * 28f), t, false);
    }

    // The school crest: a small navy shield with a gold star, on the left of the chest
    static void AddCrest(Transform t)
    {
        Vector3 crest = new Vector3(-0.09f, 1.34f, ChestFrontZ + 0.005f);
        Shapes.Part(PrimitiveType.Cube, "Crest", crest, new Vector3(0.05f, 0.055f, 0.006f), UniformNavy, t, false);
        Shapes.Part(PrimitiveType.Sphere, "Crest Star", crest + new Vector3(0f, 0f, 0.004f), new Vector3(0.022f, 0.022f, 0.004f), TieGold, t, false, 0.7f);
    }

    // A black belt with a silver buckle, for boys' trousers
    static void AddBelt(Transform t)
    {
        Shapes.Part(PrimitiveType.Cube, "Belt", new Vector3(0f, BeltY, 0f), new Vector3(0.35f, 0.04f, 0.23f), BeltBlack, t, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Belt Buckle", new Vector3(0f, BeltY, 0.117f), new Vector3(0.05f, 0.035f, 0.01f), Silver, t, false, 0.9f);
    }

    // A girl's navy pinafore: a pleated skirt to the knee, a bib over the shirt with two straps,
    // and white socks up to just below the knee
    static void AddPinafore(Transform t, Color skin)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Pinafore Skirt", new Vector3(0f, 0.79f, 0f), new Vector3(0.43f, 0.17f, 0.33f), UniformNavy, t, false, 0.1f);
        for (int i = 0; i < 12; i++) // pleats all round the skirt
        {
            float angle = i * 30f;
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Vector3 spot = new Vector3(dir.x * 0.215f, 0.75f, dir.z * 0.165f);
            Shapes.Part(PrimitiveType.Cube, "Pleat", spot, new Vector3(0.006f, 0.24f, 0.006f), UniformNavy * 0.7f, new Vector3(0f, angle, 0f), t, false);
        }
        Shapes.Part(PrimitiveType.Cube, "Pinafore Bib", new Vector3(0f, 1.2f, ChestFrontZ - 0.005f), new Vector3(0.24f, 0.26f, 0.025f), UniformNavy, t, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Pinafore Strap", new Vector3(side * 0.1f, 1.4f, 0.01f), new Vector3(0.04f, 0.02f, 0.25f), UniformNavy, new Vector3(-8f, 0f, 0f), t, false);

        // White socks over the shins
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Sock", new Vector3(side * 0.1f, 0.26f, 0f), new Vector3(0.128f, 0.15f, 0.128f), SockWhite, t, false);
    }

    // Glasses on a head: a thin rim above and below each eye, side arms and a bridge
    static void AddGlasses(Transform head, Color frame)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Glasses Rim Top", new Vector3(side * 0.05f, 0.158f, 0.137f), new Vector3(0.055f, 0.006f, 0.004f), frame, head, false);
            Shapes.Part(PrimitiveType.Cube, "Glasses Rim Bottom", new Vector3(side * 0.05f, 0.122f, 0.137f), new Vector3(0.055f, 0.006f, 0.004f), frame, head, false);
            Shapes.Part(PrimitiveType.Cube, "Glasses Arm", new Vector3(side * 0.11f, 0.15f, 0.06f), new Vector3(0.004f, 0.006f, 0.15f), frame, head, false);
        }
        Shapes.Part(PrimitiveType.Cube, "Glasses Bridge", new Vector3(0f, 0.145f, 0.137f), new Vector3(0.03f, 0.006f, 0.004f), frame, head, false);
    }
}
