using UnityEngine;

// PartyPeople builds everyone at Meera's birthday party, in their party clothes:
//   Meera (the birthday girl: pink party dress, tiara and sash), Rohan (smart shirt and jeans),
//   Dad (as at home, with his coffee), Aarav (his yellow number-10 football shirt), Priya (purple party dress),
//   Mom (teal kurta and dupatta), Dadi (grandma: cream sari, shawl, glasses and walking stick)
//   and Mr. Mystico, the party magician (cape, top hat, white gloves and magic wand).
// Each party puzzle picks four of them and says where they stand.
// All measurements are for an adult body (CharacterBuilder scales kids down).
public static class PartyPeople
{
    // ---------- Names (as shown on labels and answer buttons) ----------
    public const string Meera = "Meera";
    public const string Rohan = "Rohan";
    public const string Dad = "Dad";
    public const string Aarav = "Aarav";
    public const string Priya = "Priya";
    public const string Mom = "Mom";
    public const string Dadi = "Dadi";
    public const string Mystico = "Mr. Mystico";

    // ---------- Colours ----------
    static readonly Color Gold = new Color(0.95f, 0.78f, 0.3f);
    static readonly Color Silver = new Color(0.85f, 0.87f, 0.9f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);
    static readonly Color Jeans = new Color(0.22f, 0.32f, 0.55f);

    // ---------- Body measurements used for clothes (adult body space, metres) ----------
    const float ChestFrontZ = 0.12f;   // front of the chest
    const float NeckY = 1.5f;          // where a collar sits

    // How much higher a name tag floats over a hat or tiara
    const float TopHatLabelLift = 0.24f;
    const float TiaraLabelLift = 0.06f;

    // Names of things a puzzle may take away from someone
    public const string WandName = "Magic Wand";
    public const string DadiGlassesName = "Dadi's Glasses";

    // Build one party person by name, standing at "position" and turned to face "lookAt".
    // rightPalm = centre of their right hand (in their body space), for clues placed in their hand.
    public static SuspectNPC Build(string name, Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        switch (name)
        {
            case Meera: return BuildMeera(position, lookAt, out rightPalm);
            case Rohan: return BuildRohan(position, lookAt, out rightPalm);
            case Dad: return PeopleBuilder.BuildDad(position, lookAt, out rightPalm); // his "right palm" is where his mug is
            case Aarav: return BuildAarav(position, lookAt, out rightPalm);
            case Priya: return BuildPriya(position, lookAt, out rightPalm);
            case Mom: return BuildMom(position, lookAt, out rightPalm);
            case Dadi: return BuildDadi(position, lookAt, out rightPalm);
            case Mystico: return BuildMystico(position, lookAt, out rightPalm);
            default:
                Debug.LogError("PartyPeople does not know anyone called " + name);
                return BuildRohan(position, lookAt, out rightPalm);
        }
    }

    // Build one party person by name, for the clean "Meet the suspects" photos
    public static SuspectNPC BuildForPhoto(string name, Vector3 position, Vector3 lookAt)
    {
        return Build(name, position, lookAt, out _);
    }

    // ================= The children =================

    // Meera, the birthday girl: a pink party dress with a frilly skirt, a silver tiara and a gold "Birthday Girl" sash.
    // Her right hand is held up in front of her.
    static SuspectNPC BuildMeera(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color dress = new Color(0.97f, 0.52f, 0.72f);
        PersonStyle style = KidStyle(Meera, 0.78f, new Color(0.82f, 0.62f, 0.48f), new Color(0.12f, 0.07f, 0.05f), dress, false);
        style.longHair = true;
        style.rightArmForward = true;
        style.shoes = new Color(0.9f, 0.85f, 0.95f);
        style.face = Faces.Meera; // the same face in every place (see Faces.cs)
        SuspectNPC meera = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = meera.transform;
        AddPartySkirt(t, dress, Color.white);

        // A gold birthday sash across her chest, with a rosette at the shoulder
        Shapes.Part(PrimitiveType.Cube, "Sash", new Vector3(0f, 1.25f, ChestFrontZ + 0.012f), new Vector3(0.07f, 0.42f, 0.012f), Gold, new Vector3(0f, 0f, 38f), t, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Sash Rosette", new Vector3(-0.1f, 1.38f, ChestFrontZ + 0.02f), new Vector3(0.07f, 0.006f, 0.07f), new Color(1f, 0.35f, 0.6f), new Vector3(90f, 0f, 0f), t, false, 0.5f);

        // A sparkly silver tiara with a pink jewel
        Transform tiara = new GameObject("Tiara").transform;
        tiara.SetParent(meera.head, false);
        tiara.localPosition = new Vector3(0f, 0.27f, 0.03f);
        Shapes.Part(PrimitiveType.Cylinder, "Tiara Band", Vector3.zero, new Vector3(0.2f, 0.008f, 0.2f), Silver, tiara, false, 0.95f);
        for (int i = -2; i <= 2; i++)
        {
            float height = i == 0 ? 0.07f : (Mathf.Abs(i) == 1 ? 0.05f : 0.035f);
            Shapes.Part(PrimitiveType.Cube, "Tiara Point", new Vector3(i * 0.03f, height / 2f, 0.09f - Mathf.Abs(i) * 0.012f), new Vector3(0.012f, height, 0.006f), Silver, new Vector3(-10f, i * 12f, 45f), tiara, false, 0.95f);
        }
        GameObject jewel = Shapes.Part(PrimitiveType.Sphere, "Tiara Jewel", new Vector3(0f, 0.035f, 0.098f), Vector3.one * 0.022f, new Color(1f, 0.3f, 0.6f), tiara, false, 0.95f);
        Shapes.Glow(jewel, new Color(0.25f, 0.05f, 0.12f));
        meera.labelHeight += TiaraLabelLift;
        return meera;
    }

    // Rohan at the party: a smart light-blue shirt with a collar and buttons, jeans and white trainers
    static SuspectNPC BuildRohan(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color shirt = new Color(0.55f, 0.72f, 0.92f);
        PersonStyle style = KidStyle(Rohan, 0.82f, new Color(0.8f, 0.6f, 0.45f), new Color(0.08f, 0.06f, 0.05f), shirt, true);
        style.face = Faces.Rohan; // the same face in every place (see Faces.cs)
        style.shoes = Color.white;
        style.soles = new Color(0.85f, 0.2f, 0.2f);
        SuspectNPC rohan = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = rohan.transform;
        AddCollar(t, shirt * 1.08f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Button", new Vector3(0f, 1.42f - i * 0.1f, 0.122f), Vector3.one * 0.014f, Color.white, t, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Belt", new Vector3(0f, 0.99f, 0f), new Vector3(0.35f, 0.04f, 0.23f), new Color(0.3f, 0.2f, 0.12f), t, false, 0.4f);
        return rohan;
    }

    // Aarav at the party: his favourite yellow football shirt with green trim and a big number 10, jeans, messy hair
    static SuspectNPC BuildAarav(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color jersey = new Color(1f, 0.82f, 0.15f);
        Color trim = new Color(0.1f, 0.55f, 0.3f);
        Color hair = new Color(0.1f, 0.07f, 0.05f);
        PersonStyle style = KidStyle(Aarav, 0.83f, new Color(0.68f, 0.48f, 0.34f), hair, jersey, true);
        style.face = Faces.Aarav; // the same face in every place (see Faces.cs)
        style.shoes = new Color(0.15f, 0.15f, 0.15f);
        SuspectNPC aarav = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = aarav.transform;

        Shapes.Part(PrimitiveType.Cylinder, "Jersey Neck", new Vector3(0f, 1.51f, 0f), new Vector3(0.13f, 0.012f, 0.12f), trim, t, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Sleeve Trim", new Vector3(side * 0.24f, 1.2f, 0f), new Vector3(0.112f, 0.012f, 0.112f), trim, t, false);
        Shapes.Part(PrimitiveType.Cylinder, "Untucked Shirt", new Vector3(0f, 0.97f, 0f), new Vector3(0.35f, 0.05f, 0.24f), jersey, t, false, 0.1f);

        // The number 10 on the front and on the back
        Transform front = new GameObject("Number Front").transform;
        front.SetParent(t, false);
        front.localPosition = new Vector3(0f, 1.25f, ChestFrontZ + 0.006f);
        front.localRotation = Quaternion.Euler(0f, 180f, 0f);
        Shapes.Text(front, "10", Vector3.zero, 0.12f, trim);
        Transform back = new GameObject("Number Back").transform;
        back.SetParent(t, false);
        back.localPosition = new Vector3(0f, 1.25f, -ChestFrontZ - 0.006f);
        Shapes.Text(back, "10", Vector3.zero, 0.16f, trim);

        // Messy hair: little tufts sticking up all over
        for (int i = 0; i < 6; i++)
        {
            float angle = i * 60f * Mathf.Deg2Rad;
            float tilt = i % 2 == 0 ? 25f : -20f;
            Shapes.Part(PrimitiveType.Sphere, "Messy Hair Tuft", new Vector3(Mathf.Cos(angle) * 0.07f, 0.29f, Mathf.Sin(angle) * 0.07f - 0.01f), new Vector3(0.06f, 0.06f, 0.05f), hair, new Vector3(tilt, i * 60f, -tilt), aarav.head, false, 0.35f);
        }
        return aarav;
    }

    // Priya at the party: a purple party dress with a frilly skirt, her two plaits with purple ribbons
    static SuspectNPC BuildPriya(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color dress = new Color(0.6f, 0.4f, 0.85f);
        Color hair = new Color(0.06f, 0.04f, 0.03f);
        PersonStyle style = KidStyle(Priya, 0.8f, new Color(0.74f, 0.53f, 0.4f), hair, dress, false);
        style.face = Faces.Priya; // the same face in every place (see Faces.cs)
        style.shoes = new Color(0.95f, 0.95f, 0.95f);
        SuspectNPC priya = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        AddPartySkirt(priya.transform, dress, new Color(0.85f, 0.75f, 1f));
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Capsule, "Plait", new Vector3(side * 0.1f, 0.0f, -0.07f), new Vector3(0.05f, 0.13f, 0.05f), hair, new Vector3(10f, 0f, side * -6f), priya.head, false, 0.35f);
            Shapes.Part(PrimitiveType.Sphere, "Ribbon", new Vector3(side * 0.112f, -0.12f, -0.09f), new Vector3(0.07f, 0.035f, 0.035f), dress * 1.1f, priya.head, false, 0.5f);
        }
        return priya;
    }

    // ================= The grown-ups =================

    // Mom: a teal kurta (a long tunic down to the knees) with a gold border, cream leggings, a pink dupatta
    // (scarf) over her shoulders, long hair, a bindi, gold earrings and bangles
    static SuspectNPC BuildMom(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color kurta = new Color(0.12f, 0.55f, 0.56f);
        Color dupatta = new Color(0.98f, 0.5f, 0.6f);
        PersonStyle style = new PersonStyle
        {
            name = Mom, size = 0.95f, skin = new Color(0.8f, 0.6f, 0.46f), hair = new Color(0.08f, 0.05f, 0.04f),
            shirt = kurta, longSleeves = true, pants = new Color(0.95f, 0.9f, 0.8f), longHair = true,
            shoes = Gold, soles = new Color(0.5f, 0.35f, 0.2f)
        };
        SuspectNPC mom = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = mom.transform;

        // The kurta's long lower part, with a gold border at the bottom
        Shapes.Part(PrimitiveType.Cylinder, "Kurta Skirt", new Vector3(0f, 0.78f, 0f), new Vector3(0.4f, 0.24f, 0.29f), kurta, t, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Kurta Border", new Vector3(0f, 0.55f, 0f), new Vector3(0.405f, 0.02f, 0.295f), Gold, t, false, 0.6f);

        // The dupatta: round the back of the neck and hanging down the front on both sides
        Shapes.Part(PrimitiveType.Capsule, "Dupatta Neck", new Vector3(0f, 1.5f, -0.04f), new Vector3(0.08f, 0.2f, 0.08f), dupatta, new Vector3(0f, 0f, 90f), t, false, 0.2f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Dupatta", new Vector3(side * 0.14f, 1.2f, ChestFrontZ + 0.005f), new Vector3(0.09f, 0.6f, 0.015f), dupatta, new Vector3(0f, 0f, side * 4f), t, false, 0.2f);

        Shapes.Part(PrimitiveType.Sphere, "Bindi", new Vector3(0f, 0.178f, 0.122f), Vector3.one * 0.012f, new Color(0.85f, 0.05f, 0.1f), mom.head, false, 0.6f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Earring", new Vector3(side * 0.125f, 0.07f, 0.01f), Vector3.one * 0.02f, Gold, mom.head, false, 0.9f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Bangle", leftPalm + new Vector3(0f, 0.07f + i * 0.012f, 0f), new Vector3(0.075f, 0.004f, 0.075f), Gold, t, false, 0.9f);
        return mom;
    }

    // Dadi (grandma): a cream sari with a blue border, a maroon knitted shawl, grey hair in a bun,
    // glasses, and a wooden walking stick in her left hand
    static SuspectNPC BuildDadi(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color sari = new Color(0.95f, 0.92f, 0.84f);
        Color border = new Color(0.2f, 0.35f, 0.7f);
        Color shawl = new Color(0.5f, 0.12f, 0.15f);
        Color hair = new Color(0.86f, 0.86f, 0.84f);
        PersonStyle style = new PersonStyle
        {
            name = Dadi, size = 0.88f, skin = new Color(0.72f, 0.55f, 0.42f), hair = hair,
            shirt = new Color(0.6f, 0.72f, 0.9f), longSleeves = false, pants = sari,
            shoes = new Color(0.4f, 0.28f, 0.18f), soles = new Color(0.25f, 0.18f, 0.12f), leftArmForward = true
        };
        SuspectNPC dadi = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = dadi.transform;

        // The sari: a long skirt to the ankles with a blue border, and the end draped over her left shoulder
        Shapes.Part(PrimitiveType.Cylinder, "Sari Skirt", new Vector3(0f, 0.53f, 0f), new Vector3(0.38f, 0.46f, 0.31f), sari, t, false, 0.15f);
        Shapes.Part(PrimitiveType.Cylinder, "Sari Border", new Vector3(0f, 0.1f, 0f), new Vector3(0.385f, 0.03f, 0.315f), border, t, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Sari Pallu Front", new Vector3(-0.02f, 1.2f, ChestFrontZ + 0.012f), new Vector3(0.13f, 0.5f, 0.02f), sari, new Vector3(0f, 0f, -32f), t, false, 0.15f);

        // A knitted shawl round her shoulders, hanging down her back
        Shapes.Part(PrimitiveType.Capsule, "Shawl Shoulders", new Vector3(0f, 1.44f, -0.02f), new Vector3(0.13f, 0.24f, 0.18f), shawl, new Vector3(0f, 0f, 90f), t, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Shawl Back", new Vector3(0f, 1.2f, -0.13f), new Vector3(0.42f, 0.45f, 0.03f), shawl, t, false, 0.05f);
        // ...and its two ends hanging down her front over each shoulder, so you can see it face to face
        // (some clues talk about her dark red knitted shawl), with knitted ribs and a little fringe at the bottom
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 end = new Vector3(side * 0.13f, 1.22f, ChestFrontZ + 0.024f);
            Shapes.Part(PrimitiveType.Cube, "Shawl Front", end, new Vector3(0.1f, 0.5f, 0.02f), shawl, new Vector3(0f, 0f, side * 5f), t, false, 0.05f);
            for (int rib = 0; rib < 6; rib++)
                Shapes.Part(PrimitiveType.Cube, "Shawl Rib", end + new Vector3(side * rib * -0.0035f, 0.2f - rib * 0.08f, 0.011f), new Vector3(0.095f, 0.012f, 0.004f), shawl * 0.8f, new Vector3(0f, 0f, side * 5f), t, false, 0.05f);
            for (int tassel = 0; tassel < 4; tassel++)
                Shapes.Part(PrimitiveType.Cube, "Shawl Fringe", end + new Vector3(-0.036f + tassel * 0.024f + side * 0.02f, -0.29f, 0f), new Vector3(0.008f, 0.06f, 0.008f), shawl * 1.15f, t, false, 0.05f);
        }

        // Grey hair in a bun, and her glasses (in their own group, so a puzzle can take them off)
        Shapes.Part(PrimitiveType.Sphere, "Hair Bun", new Vector3(0f, 0.12f, -0.15f), new Vector3(0.12f, 0.11f, 0.1f), hair, dadi.head, false, 0.3f);
        Transform glasses = new GameObject(DadiGlassesName).transform;
        glasses.SetParent(dadi.head, false);
        AddGlasses(glasses, new Color(0.55f, 0.4f, 0.25f));

        // The walking stick: a straight wooden stick with a curved handle under her hand
        Color wood = new Color(0.45f, 0.28f, 0.15f);
        Transform stick = new GameObject("Walking Stick").transform;
        stick.SetParent(t, false);
        stick.localPosition = new Vector3(leftPalm.x, 0f, leftPalm.z);
        float handleY = leftPalm.y - 0.02f;
        Shapes.Part(PrimitiveType.Cylinder, "Stick", new Vector3(0f, handleY / 2f, 0f), new Vector3(0.025f, handleY / 2f, 0.025f), wood, stick, false, 0.4f);
        Shapes.Part(PrimitiveType.Capsule, "Stick Handle", new Vector3(0f, handleY, 0.04f), new Vector3(0.025f, 0.05f, 0.025f), wood, new Vector3(90f, 0f, 0f), stick, false, 0.4f);
        return dadi;
    }

    // Take Dadi's glasses off (when she has left them somewhere)
    public static void TakeOffGlasses(SuspectNPC dadi)
    {
        Transform glasses = dadi.head.Find(DadiGlassesName);
        if (glasses != null) glasses.gameObject.SetActive(false);
    }

    // Mr. Mystico, the party magician: a black suit with a purple waistcoat, white shirt and red bow tie,
    // a black cape with a red lining and gold stars, a tall top hat, a curly moustache, white gloves,
    // and his magic wand (black with white tips) in his right hand
    static SuspectNPC BuildMystico(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color suit = new Color(0.08f, 0.08f, 0.1f);
        Color capeRed = new Color(0.7f, 0.08f, 0.12f);
        Color hair = new Color(0.07f, 0.05f, 0.05f);
        PersonStyle style = new PersonStyle
        {
            name = Mystico, size = 1.0f, skin = new Color(0.78f, 0.6f, 0.47f), hair = hair,
            shirt = suit, longSleeves = true, pants = suit, shoes = Black, soles = Black, rightArmForward = true
        };
        SuspectNPC mystico = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = mystico.transform;

        // Shirt front, purple waistcoat and red bow tie
        Shapes.Part(PrimitiveType.Cube, "Shirt Front", new Vector3(0f, 1.38f, ChestFrontZ + 0.003f), new Vector3(0.1f, 0.2f, 0.01f), Color.white, t, false);
        Shapes.Part(PrimitiveType.Cube, "Waistcoat", new Vector3(0f, 1.18f, ChestFrontZ - 0.002f), new Vector3(0.24f, 0.3f, 0.02f), new Color(0.45f, 0.2f, 0.6f), t, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Bow Tie", new Vector3(side * 0.03f, 1.47f, ChestFrontZ + 0.015f), new Vector3(0.05f, 0.035f, 0.02f), capeRed, t, false, 0.5f);

        // The cape: black outside, hanging from the shoulders to below the knees, red lining showing at the edges, gold stars
        Shapes.Part(PrimitiveType.Cube, "Cape", new Vector3(0f, 0.95f, -0.16f), new Vector3(0.58f, 1.05f, 0.025f), suit, new Vector3(-4f, 0f, 0f), t, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cape Lining", new Vector3(0f, 0.95f, -0.14f), new Vector3(0.6f, 1.06f, 0.015f), capeRed, new Vector3(-4f, 0f, 0f), t, false, 0.4f);
        Shapes.Part(PrimitiveType.Capsule, "Cape Collar", new Vector3(0f, 1.52f, -0.06f), new Vector3(0.07f, 0.2f, 0.07f), capeRed, new Vector3(0f, 0f, 90f), t, false, 0.4f);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Sphere, "Cape Star", new Vector3(-0.2f + (i % 3) * 0.2f, 0.7f + (i / 3) * 0.4f, -0.18f), new Vector3(0.04f, 0.04f, 0.006f), Gold, t, false, 0.8f);

        // White gloves over both hands
        foreach (Vector3 palm in new[] { leftPalm, rightPalm })
            Shapes.Part(PrimitiveType.Sphere, "Glove", palm, new Vector3(0.065f, 0.1f, 0.1f), Color.white, t, false, 0.3f);

        // A curly black moustache and a tall black top hat with a red band
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Moustache", new Vector3(side * 0.03f, 0.078f, 0.12f), new Vector3(0.06f, 0.016f, 0.02f), hair, new Vector3(0f, 0f, side * -12f), mystico.head, false);
            Shapes.Part(PrimitiveType.Sphere, "Moustache Curl", new Vector3(side * 0.065f, 0.088f, 0.112f), Vector3.one * 0.02f, hair, mystico.head, false);
        }
        Transform hat = new GameObject("Top Hat").transform;
        hat.SetParent(mystico.head, false);
        hat.localPosition = new Vector3(0f, 0.24f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Brim", Vector3.zero, new Vector3(0.34f, 0.006f, 0.34f), suit, hat, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Crown", new Vector3(0f, 0.12f, 0f), new Vector3(0.22f, 0.12f, 0.22f), suit, hat, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Band", new Vector3(0f, 0.03f, 0f), new Vector3(0.225f, 0.025f, 0.225f), capeRed, hat, false, 0.4f);
        mystico.labelHeight += TopHatLabelLift;

        // The magic wand in his gloved right hand, pointing forward and up
        Transform wand = new GameObject(WandName).transform;
        wand.SetParent(t, false);
        wand.localPosition = rightPalm;
        wand.localRotation = Quaternion.Euler(-30f, 0f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Wand Stick", Vector3.zero, new Vector3(0.014f, 0.17f, 0.014f), Black, wand, false, 0.7f);
        for (int end = -1; end <= 1; end += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Wand Tip", new Vector3(0f, end * 0.155f, 0f), new Vector3(0.016f, 0.02f, 0.016f), Color.white, wand, false, 0.7f);
        return mystico;
    }

    // Take Mr. Mystico's wand away (when it has gone missing)
    public static void TakeWand(SuspectNPC mystico)
    {
        Transform wand = mystico.transform.Find(WandName);
        if (wand != null) wand.gameObject.SetActive(false);
    }

    // ================= Clothes pieces =================

    // A child's party look. Dresses: bare legs (skin colour) under a frilly skirt (added by AddPartySkirt).
    static PersonStyle KidStyle(string name, float size, Color skin, Color hair, Color top, bool trousers)
    {
        return new PersonStyle
        {
            name = name, size = size, headSize = 1.12f, skin = skin, hair = hair,
            shirt = top, longSleeves = false, pants = trousers ? Jeans : skin,
            shoes = Black, soles = new Color(0.9f, 0.9f, 0.9f)
        };
    }

    // A flared party skirt to the knees with a frill round the bottom
    static void AddPartySkirt(Transform t, Color dress, Color frill)
    {
        Mesh skirt = SmoothMesh.Loft(new[]
        {
            new SmoothMesh.Ring(0.58f, 0.27f, 0.22f),
            new SmoothMesh.Ring(0.75f, 0.23f, 0.18f),
            new SmoothMesh.Ring(0.92f, 0.18f, 0.125f),
            new SmoothMesh.Ring(1.0f, 0.16f, 0.108f),
        });
        Shapes.MeshPart("Party Skirt", skirt, Vector3.zero, dress, t, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Skirt Frill", new Vector3(0f, 0.585f, 0f), new Vector3(0.56f, 0.025f, 0.46f), frill, t, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Skirt Belt", new Vector3(0f, 0.99f, 0f), new Vector3(0.33f, 0.025f, 0.22f), frill, t, false, 0.4f);
    }

    // The two points of a shirt collar round the neck
    static void AddCollar(Transform t, Color color)
    {
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Collar", new Vector3(side * 0.045f, NeckY, 0.09f), new Vector3(0.07f, 0.045f, 0.02f), color, new Vector3(0f, 0f, side * 28f), t, false);
    }

    // Glasses: a thin rim above and below each eye, side arms and a bridge
    static void AddGlasses(Transform parent, Color frame)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Glasses Rim Top", new Vector3(side * 0.05f, 0.158f, 0.137f), new Vector3(0.055f, 0.006f, 0.004f), frame, parent, false);
            Shapes.Part(PrimitiveType.Cube, "Glasses Rim Bottom", new Vector3(side * 0.05f, 0.122f, 0.137f), new Vector3(0.055f, 0.006f, 0.004f), frame, parent, false);
            Shapes.Part(PrimitiveType.Cube, "Glasses Arm", new Vector3(side * 0.11f, 0.15f, 0.06f), new Vector3(0.004f, 0.006f, 0.15f), frame, parent, false);
        }
        Shapes.Part(PrimitiveType.Cube, "Glasses Bridge", new Vector3(0f, 0.145f, 0.137f), new Vector3(0.03f, 0.006f, 0.004f), frame, parent, false);
    }
}
