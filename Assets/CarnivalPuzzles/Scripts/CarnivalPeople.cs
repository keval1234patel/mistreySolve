using UnityEngine;

// CarnivalPeople builds everyone at the carnival:
//   the family as they look on an evening out - Rohan (white T-shirt; his cricket bat stays at home), Meera (blue hoodie),
//   Dad (with his coffee), Mom (teal kurta and dupatta) and Dadi (cream sari, shawl, glasses and walking stick) -
//   and the three people who work at the carnival:
//   Mr. Singh, the owner, who runs the rides: a saffron turban, a neat beard and a big moustache, a red waistcoat
//     with gold buttons, an OWNER badge, his steel kara (bracelet), a whistle and the bunch of ride keys on his belt;
//   Bubbles the Clown: white face paint, a red nose, a rainbow wig with a tiny green hat, a yellow polka-dot
//     suit, a ruffled collar, giant red shoes, and a balloon dog in his hand;
//   Auntie Rosa, who makes the candy floss and popcorn: a pink-and-white striped apron with her name on it,
//     a paper seller's cap, a pencil behind her ear, gold hoop earrings, and her popcorn scoop.
// Each carnival puzzle picks four of them and says where they stand.
// All measurements are for an adult body (CharacterBuilder scales kids down).
public static class CarnivalPeople
{
    // ---------- Names (as shown on labels and answer buttons) ----------
    public const string Rohan = "Rohan";
    public const string Meera = "Meera";
    public const string Dad = "Dad";
    public const string Mom = "Mom";
    public const string Dadi = "Dadi";
    public const string Singh = "Mr. Singh";
    public const string Bubbles = "Bubbles";
    public const string Rosa = "Auntie Rosa";

    // ---------- Colours ----------
    static readonly Color Gold = new Color(0.95f, 0.78f, 0.3f);
    static readonly Color Steel = new Color(0.78f, 0.8f, 0.83f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);
    public static readonly Color RosaPink = new Color(1f, 0.45f, 0.65f);     // the stripes on Auntie Rosa's apron
    public static readonly Color ClownPaint = new Color(0.97f, 0.96f, 0.95f); // Bubbles' white face paint

    // ---------- Body measurements used for clothes (adult body space, metres) ----------
    const float ChestFrontZ = 0.12f;   // front of the chest

    // How much higher a name tag floats over a hat or turban
    const float TurbanLabelLift = 0.12f;
    const float ClownHatLabelLift = 0.2f;
    const float RosaCapLabelLift = 0.08f;

    // Names of things a puzzle may hide
    public const string HairTieName = "Hair Tie";  // Meera's pink hair tie (on her head)

    // Build one carnival person by name, standing at "position" and turned to face "lookAt".
    // rightPalm = centre of their right hand (in their body space), for clues placed in their hand.
    public static SuspectNPC Build(string name, Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        switch (name)
        {
            case Rohan: return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm, false); // no bat at the carnival
            case Meera: return PeopleBuilder.BuildMeera(position, lookAt, out rightPalm);
            case Dad: return PeopleBuilder.BuildDad(position, lookAt, out rightPalm); // his "right palm" is where his mug is
            case Mom: return PartyPeople.Build(PartyPeople.Mom, position, lookAt, out rightPalm);
            case Dadi: return PartyPeople.Build(PartyPeople.Dadi, position, lookAt, out rightPalm);
            case Singh: return BuildSingh(position, lookAt, out rightPalm);
            case Bubbles: return BuildBubbles(position, lookAt, out rightPalm);
            case Rosa: return BuildRosa(position, lookAt, out rightPalm);
            default:
                Debug.LogError("CarnivalPeople does not know anyone called " + name);
                return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm);
        }
    }

    // Build one carnival person by name, for the clean "Meet the suspects" photos
    public static SuspectNPC BuildForPhoto(string name, Vector3 position, Vector3 lookAt)
    {
        return Build(name, position, lookAt, out _);
    }

    // ================= Mr. Singh, the owner =================

    // Mr. Singh: tall and cheerful. A saffron turban, a neat dark beard with a big moustache, a white shirt
    // under a red waistcoat with gold buttons and a gold OWNER badge, navy trousers, his steel kara on his
    // right wrist, a whistle on a cord, and the big bunch of ride keys hanging from his belt.
    static SuspectNPC BuildSingh(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.1f, 0.08f, 0.07f);
        Color waistcoat = new Color(0.72f, 0.1f, 0.12f);
        Color turban = new Color(0.98f, 0.55f, 0.1f);
        PersonStyle style = new PersonStyle
        {
            name = Singh, size = 1.03f, skin = new Color(0.72f, 0.52f, 0.38f), hair = hair,
            shirt = new Color(0.97f, 0.96f, 0.93f), longSleeves = true, pants = new Color(0.14f, 0.17f, 0.3f),
            shoes = new Color(0.3f, 0.18f, 0.1f), soles = Black,
        };
        style.face = new FaceShape { width = 1.06f, length = 1.04f, noseSize = 1.15f, browThickness = 1.6f, browAngle = 4f, blush = 0.15f };
        style.hairHidden = true; // his hair is under his turban
        SuspectNPC singh = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = singh.transform;

        // The red waistcoat over his shirt, with a row of gold buttons, and his OWNER badge
        Shapes.Part(PrimitiveType.Cube, "Waistcoat", new Vector3(0f, 1.2f, ChestFrontZ - 0.004f), new Vector3(0.36f, 0.42f, 0.03f), waistcoat, t, false, 0.25f);
        Shapes.Part(PrimitiveType.Cube, "Waistcoat Back", new Vector3(0f, 1.2f, -ChestFrontZ + 0.004f), new Vector3(0.36f, 0.42f, 0.03f), waistcoat, t, false, 0.25f);
        Shapes.Part(PrimitiveType.Cube, "Shirt Front", new Vector3(0f, 1.36f, ChestFrontZ + 0.013f), new Vector3(0.07f, 0.14f, 0.004f), new Color(0.97f, 0.96f, 0.93f), t, false);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Button", new Vector3(0f, 1.28f - i * 0.08f, ChestFrontZ + 0.014f), Vector3.one * 0.022f, Gold, t, false, 0.9f);
        Transform badge = SchoolProps.OnSurface(t, "Owner Badge", new Vector3(-0.1f, 1.3f, ChestFrontZ + 0.015f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Badge Plate", new Vector3(0f, 0f, 0.002f), new Vector3(0.1f, 0.035f, 0.004f), Gold, badge, false, 0.9f);
        SchoolProps.Write(badge, "OWNER", Vector2.zero, 0.018f, new Color(0.35f, 0.05f, 0.05f));
        Shapes.Part(PrimitiveType.Cube, "Belt", new Vector3(0f, 0.99f, 0f), new Vector3(0.35f, 0.045f, 0.23f), Black, t, false, 0.4f);

        // A whistle on a cord round his neck
        Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(0.04f, 1.36f, ChestFrontZ + 0.016f), new Vector3(0.006f, 0.22f, 0.004f), new Color(0.2f, 0.4f, 0.9f), new Vector3(0f, 0f, 12f), t, false);
        Shapes.Part(PrimitiveType.Capsule, "Whistle", new Vector3(0.06f, 1.24f, ChestFrontZ + 0.025f), new Vector3(0.025f, 0.03f, 0.025f), Steel, new Vector3(0f, 0f, 90f), t, false, 0.9f);

        // The big bunch of ride keys on his belt (right hip)
        Transform keys = new GameObject("Ride Keys").transform;
        keys.SetParent(t, false);
        keys.localPosition = new Vector3(0.17f, 0.93f, 0.06f);
        Shapes.Part(PrimitiveType.Cylinder, "Key Ring", Vector3.zero, new Vector3(0.06f, 0.004f, 0.06f), Steel, new Vector3(0f, 0f, 90f), keys, false, 0.9f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Key Blade", new Vector3(0.005f, -0.04f, -0.02f + i * 0.013f), new Vector3(0.006f, 0.06f, 0.012f), i % 2 == 0 ? Gold : Steel, new Vector3(i * 8f - 12f, 0f, 0f), keys, false, 0.9f);

        // His steel kara (bracelet) on his right wrist
        Shapes.Part(PrimitiveType.Cylinder, "Kara Bangle", rightPalm + new Vector3(0f, 0.075f, 0f), new Vector3(0.085f, 0.006f, 0.085f), Steel, t, false, 0.95f);

        BuildTurbanAndBeard(singh.head, turban, hair);
        singh.labelHeight += TurbanLabelLift;
        return singh;
    }

    // A neatly tied turban (a round crown with folds crossing at the front) and a full, neat beard with a big moustache
    static void BuildTurbanAndBeard(Transform head, Color turban, Color hair)
    {
        Shapes.Part(PrimitiveType.Sphere, "Turban", new Vector3(0f, 0.26f, -0.005f), new Vector3(0.275f, 0.22f, 0.29f), turban, head, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Turban Back", new Vector3(0f, 0.22f, -0.06f), new Vector3(0.27f, 0.2f, 0.22f), turban * 0.95f, head, false, 0.2f);
        for (int side = -1; side <= 1; side += 2) // the folds cross over each other above the forehead, like a real turban
            Shapes.Part(PrimitiveType.Capsule, "Turban Fold", new Vector3(side * 0.045f, 0.27f, 0.125f), new Vector3(0.035f, 0.1f, 0.03f), turban * 0.88f, new Vector3(-15f, 0f, side * 55f), head, false, 0.2f);
        Shapes.Part(PrimitiveType.Capsule, "Turban Fold", new Vector3(0f, 0.31f, 0.11f), new Vector3(0.035f, 0.11f, 0.03f), turban * 0.92f, new Vector3(-30f, 0f, 90f), head, false, 0.2f);

        // A full, neat beard round the jaw (below the lips, so the mouth still shows when he talks)
        Shapes.Part(PrimitiveType.Sphere, "Beard", new Vector3(0f, 0.005f, 0.055f), new Vector3(0.2f, 0.13f, 0.15f), hair, head, false, 0.2f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Beard Side", new Vector3(side * 0.09f, 0.07f, 0.03f), new Vector3(0.05f, 0.13f, 0.09f), hair, head, false, 0.2f);
            // A big, friendly moustache that curls up at the ends
            Shapes.Part(PrimitiveType.Sphere, "Moustache", new Vector3(side * 0.03f, 0.079f, 0.121f), new Vector3(0.065f, 0.02f, 0.025f), hair, new Vector3(0f, 0f, side * -10f), head, false, 0.2f);
            Shapes.Part(PrimitiveType.Sphere, "Moustache Curl", new Vector3(side * 0.068f, 0.09f, 0.11f), Vector3.one * 0.022f, hair, head, false, 0.2f);
        }
    }

    // ================= Bubbles the Clown =================

    // Bubbles: white face paint with blue diamonds round the eyes and a big red painted smile, a red nose,
    // a curly rainbow wig with a tiny green hat and a flower, a yellow polka-dot suit with red braces,
    // a white ruffled collar, giant red shoes and a balloon dog in his left hand.
    static SuspectNPC BuildBubbles(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color suit = new Color(1f, 0.84f, 0.18f);
        Color wig = new Color(1f, 0.45f, 0.1f);
        PersonStyle style = new PersonStyle
        {
            name = Bubbles, size = 0.97f, skin = ClownPaint, hair = wig,
            shirt = suit, longSleeves = true, pants = new Color(0.2f, 0.45f, 0.92f),
            shoes = new Color(0.9f, 0.1f, 0.12f), soles = Black, leftArmForward = true,
        };
        style.face = new FaceShape { width = 1.04f, eyeSize = 1.15f, noseSize = 0.7f, browAngle = 16f, browThickness = 1.3f, blush = 0f, grin = true };
        SuspectNPC bubbles = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = bubbles.transform;
        Transform head = bubbles.head;

        // Polka dots all over the suit, and red braces
        Color[] dots = { new Color(0.9f, 0.1f, 0.15f), new Color(0.2f, 0.5f, 0.95f), new Color(0.2f, 0.75f, 0.35f) };
        Vector2[] spots = { new Vector2(-0.1f, 1.33f), new Vector2(0.11f, 1.25f), new Vector2(-0.05f, 1.12f), new Vector2(0.06f, 1.4f), new Vector2(0.12f, 1.07f), new Vector2(-0.13f, 1.18f) };
        for (int i = 0; i < spots.Length; i++)
            Shapes.Part(PrimitiveType.Sphere, "Polka Dot", new Vector3(spots[i].x, spots[i].y, ChestFrontZ + 0.006f), new Vector3(0.05f, 0.05f, 0.012f), dots[i % dots.Length], t, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Braces Strap", new Vector3(side * 0.09f, 1.2f, ChestFrontZ + 0.008f), new Vector3(0.035f, 0.5f, 0.01f), new Color(0.9f, 0.1f, 0.15f), t, false, 0.3f);

        // A big white ruffled collar
        for (int i = 0; i < 10; i++)
        {
            float angle = i * 36f * Mathf.Deg2Rad;
            Shapes.Part(PrimitiveType.Sphere, "Ruffle Collar", new Vector3(Mathf.Sin(angle) * 0.13f, 1.52f, Mathf.Cos(angle) * 0.1f), new Vector3(0.09f, 0.05f, 0.09f), Color.white, t, false, 0.2f);
        }

        // Giant floppy red clown shoes over his feet
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Clown Shoe", new Vector3(side * 0.11f, 0.06f, 0.1f), new Vector3(0.17f, 0.12f, 0.42f), new Color(0.9f, 0.1f, 0.12f), t, false, 0.6f);

        // Face paint: blue diamonds round the eyes, a big red smile, and the red nose
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Eye Paint", new Vector3(side * 0.05f, 0.14f, 0.113f), new Vector3(0.042f, 0.042f, 0.01f), new Color(0.2f, 0.45f, 0.95f), new Vector3(0f, 0f, 45f), head, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Mouth Paint", new Vector3(0f, 0.058f, 0.1065f), new Vector3(0.1f, 0.035f, 0.025f), new Color(0.9f, 0.1f, 0.15f), head, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Clown Nose", new Vector3(0f, 0.105f, 0.14f), Vector3.one * 0.05f, new Color(0.95f, 0.05f, 0.08f), head, false, 0.9f);

        // A curly rainbow wig puffing out at the sides, with a tiny green hat and a flower on top
        Color[] curls = { wig, new Color(0.95f, 0.2f, 0.5f), new Color(0.3f, 0.8f, 0.3f), new Color(0.2f, 0.6f, 1f) };
        for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < 4; i++)
                Shapes.Part(PrimitiveType.Sphere, "Wig Hair Curl", new Vector3(side * (0.13f + (i % 2) * 0.03f), 0.12f + i * 0.045f, -0.02f - (i % 2) * 0.03f), Vector3.one * 0.08f, curls[i], head, false, 0.2f);
        Transform hat = new GameObject("Clown Hat").transform;
        hat.SetParent(head, false);
        hat.localPosition = new Vector3(0.02f, 0.3f, 0f);
        hat.localRotation = Quaternion.Euler(0f, 0f, -12f);
        Color hatGreen = new Color(0.2f, 0.6f, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Brim", Vector3.zero, new Vector3(0.16f, 0.006f, 0.16f), hatGreen, hat, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Hat Crown", new Vector3(0f, 0.04f, 0f), new Vector3(0.11f, 0.1f, 0.11f), hatGreen, hat, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Flower", new Vector3(0.045f, 0.06f, 0.035f), Vector3.one * 0.04f, new Color(1f, 0.9f, 0.2f), hat, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Flower", new Vector3(0.045f, 0.06f, 0.055f), Vector3.one * 0.018f, new Color(0.6f, 0.35f, 0.1f), hat, false, 0.4f);
        bubbles.labelHeight += ClownHatLabelLift;

        // A pink balloon dog in his left hand
        BalloonDog(t, leftPalm + new Vector3(0f, 0.12f, 0.02f));
        return bubbles;
    }

    // A twisted balloon dog: long balloon pieces for the body, legs, neck, head, ears and tail
    static void BalloonDog(Transform parent, Vector3 position)
    {
        Transform dog = new GameObject("Balloon Dog").transform;
        dog.SetParent(parent, false);
        dog.localPosition = position;
        Color pink = new Color(1f, 0.4f, 0.7f);
        Shapes.Part(PrimitiveType.Capsule, "Balloon Skin", new Vector3(0f, 0f, 0f), new Vector3(0.05f, 0.08f, 0.05f), pink, new Vector3(0f, 0f, 90f), dog, false, 0.85f);
        for (int side = -1; side <= 1; side += 2)
            for (int end = -1; end <= 1; end += 2)
                Shapes.Part(PrimitiveType.Capsule, "Balloon Skin", new Vector3(end * 0.06f, -0.06f, side * 0.02f), new Vector3(0.04f, 0.05f, 0.04f), pink, dog, false, 0.85f);
        Shapes.Part(PrimitiveType.Capsule, "Balloon Skin", new Vector3(0.08f, 0.06f, 0f), new Vector3(0.04f, 0.05f, 0.04f), pink, new Vector3(0f, 0f, -20f), dog, false, 0.85f);
        Shapes.Part(PrimitiveType.Capsule, "Balloon Skin", new Vector3(0.12f, 0.11f, 0f), new Vector3(0.05f, 0.05f, 0.05f), pink, new Vector3(0f, 0f, 90f), dog, false, 0.85f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Capsule, "Balloon Skin", new Vector3(0.09f, 0.15f, side * 0.025f), new Vector3(0.035f, 0.04f, 0.035f), pink, dog, false, 0.85f);
        Shapes.Part(PrimitiveType.Capsule, "Balloon Skin", new Vector3(-0.1f, 0.04f, 0f), new Vector3(0.03f, 0.04f, 0.03f), pink, new Vector3(0f, 0f, 40f), dog, false, 0.85f);
    }

    // ================= Auntie Rosa, candy floss and popcorn =================

    // Auntie Rosa: a cheerful, motherly lady in her fifties who has sold candy floss at the fair for years.
    // Grown-up height with a comfortable round figure, salt-and-pepper hair in a big bun with a silver streak,
    // smile lines, half-moon reading glasses on a beaded chain, a sky-blue blouse and long skirt, a pink-and-white
    // striped apron with "ROSA" on the pocket, a white paper seller's cap, gold hoop earrings, a pencil behind
    // her ear (for writing orders), and her metal popcorn scoop in her left hand.
    static SuspectNPC BuildRosa(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color blue = new Color(0.35f, 0.62f, 0.88f);
        Color hair = new Color(0.42f, 0.39f, 0.37f);      // salt-and-pepper grey
        Color silver = new Color(0.82f, 0.82f, 0.8f);      // her silver streak
        PersonStyle style = new PersonStyle
        {
            name = Rosa, size = 0.99f, skin = new Color(0.74f, 0.55f, 0.42f), hair = hair,
            shirt = blue, longSleeves = false, pants = blue,
            shoes = new Color(0.95f, 0.95f, 0.95f), soles = new Color(0.5f, 0.5f, 0.5f), leftArmForward = true,
        };
        // A grown-up face: fuller and a little longer, smaller eyes, a bigger nose, a warm smile (no eyelashes)
        style.face = new FaceShape { width = 1.13f, length = 1.04f, eyeSize = 0.9f, noseSize = 1.1f, browAngle = 9f, browThickness = 1.15f, blush = 0.35f, grin = true };
        SuspectNPC rosa = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = rosa.transform;

        // A comfortable round figure under her blouse, and a long skirt down to her ankles
        Shapes.Part(PrimitiveType.Sphere, "Blouse Tummy", new Vector3(0f, 1.12f, 0.04f), new Vector3(0.42f, 0.42f, 0.32f), blue, t, false, 0.08f);
        Shapes.Part(PrimitiveType.Cylinder, "Long Skirt", new Vector3(0f, 0.53f, 0f), new Vector3(0.44f, 0.46f, 0.34f), blue * 0.92f, t, false, 0.1f);

        // The striped apron: pink and white stripes from her chest to her knees, with a pocket and her name
        const float ApronTop = 1.38f, ApronBottom = 0.5f;
        const int Stripes = 9;
        float stripeHeight = (ApronTop - ApronBottom) / Stripes;
        for (int i = 0; i < Stripes; i++)
        {
            float y = ApronBottom + (i + 0.5f) * stripeHeight;
            float z = y > 1.0f ? 0.205f : 0.18f; // the bib hangs over her tummy, the skirt part over the long skirt
            float width = y > 1.0f ? 0.32f : 0.4f;
            Shapes.Part(PrimitiveType.Cube, "Apron", new Vector3(0f, y, z), new Vector3(width, stripeHeight + 0.002f, 0.012f), i % 2 == 0 ? RosaPink : Color.white, t, false, 0.15f);
        }
        Shapes.Part(PrimitiveType.Cube, "Apron Pocket", new Vector3(0f, 0.8f, 0.19f), new Vector3(0.2f, 0.12f, 0.008f), Color.white, t, false, 0.15f);
        Transform pocket = SchoolProps.OnSurface(t, "Apron Name", new Vector3(0f, 0.8f, 0.195f), Vector3.forward);
        SchoolProps.Write(pocket, "ROSA", Vector2.zero, 0.045f, new Color(0.85f, 0.15f, 0.4f));
        Shapes.Part(PrimitiveType.Sphere, "Apron Bow", new Vector3(0f, 1.0f, -0.16f), new Vector3(0.12f, 0.06f, 0.04f), RosaPink, t, false, 0.2f);

        // A big bun with a silver streak running back from her forehead, and gentle smile lines
        Shapes.Part(PrimitiveType.Sphere, "Hair Bun", new Vector3(0f, 0.16f, -0.16f), new Vector3(0.16f, 0.14f, 0.13f), hair, rosa.head, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Hair Streak", new Vector3(0.05f, 0.25f, 0.07f), new Vector3(0.045f, 0.03f, 0.11f), silver, new Vector3(-12f, 0f, 0f), rosa.head, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Hair Streak", new Vector3(0.04f, 0.29f, -0.02f), new Vector3(0.04f, 0.02f, 0.14f), silver, rosa.head, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Cheek Smile Line", new Vector3(side * 0.05f, 0.075f, 0.112f), new Vector3(0.004f, 0.035f, 0.004f), style.skin * 0.8f, new Vector3(0f, 0f, side * 20f), rosa.head, false);

        // Half-moon reading glasses low on her nose, on a beaded chain that hangs round her neck
        Color frame = new Color(0.55f, 0.15f, 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Glasses Rim", new Vector3(side * 0.045f, 0.112f, 0.142f), new Vector3(0.05f, 0.006f, 0.004f), frame, rosa.head, false, 0.6f);
            Shapes.Part(PrimitiveType.Cube, "Glasses Arm", new Vector3(side * 0.142f, 0.13f, 0.07f), new Vector3(0.004f, 0.005f, 0.14f), frame, new Vector3(-8f, 0f, 0f), rosa.head, false, 0.6f);
            for (int b = 0; b < 6; b++) // the beaded chain, from the glasses down round her neck
                Shapes.Part(PrimitiveType.Sphere, "Glasses Chain Bead", new Vector3(side * (0.145f - b * 0.008f), 0.1f - b * 0.03f, 0.03f - b * 0.012f), Vector3.one * 0.01f, Gold, rosa.head, false, 0.8f);
        }
        Shapes.Part(PrimitiveType.Cube, "Glasses Bridge", new Vector3(0f, 0.118f, 0.143f), new Vector3(0.025f, 0.005f, 0.004f), frame, rosa.head, false, 0.6f);
        Transform cap = new GameObject("Paper Cap").transform;
        cap.SetParent(rosa.head, false);
        cap.localPosition = new Vector3(0f, 0.3f, 0.01f);
        Shapes.Part(PrimitiveType.Cube, "Paper Cap Fold", Vector3.zero, new Vector3(0.05f, 0.08f, 0.24f), Color.white, new Vector3(0f, 0f, 0f), cap, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Paper Cap Stripe", new Vector3(0f, -0.03f, 0f), new Vector3(0.055f, 0.015f, 0.242f), RosaPink, cap, false, 0.2f);
        rosa.labelHeight += RosaCapLabelLift;
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Earring", new Vector3(side * 0.128f, 0.06f, 0.01f), new Vector3(0.035f, 0.003f, 0.035f), Gold, new Vector3(0f, 0f, 90f), rosa.head, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Pencil", new Vector3(0.125f, 0.17f, 0.02f), new Vector3(0.012f, 0.07f, 0.012f), new Color(1f, 0.8f, 0.1f), new Vector3(70f, 0f, 0f), rosa.head, false, 0.4f);

        // Her metal popcorn scoop in her left hand, with a little popcorn in it
        Shapes.Part(PrimitiveType.Cube, "Scoop Tin", leftPalm + new Vector3(0f, 0.02f, 0.1f), new Vector3(0.11f, 0.05f, 0.12f), Steel, t, false, 0.8f);
        CarnivalProps.PopcornPile(t, leftPalm + new Vector3(0f, 0.04f, 0.1f), 0.045f, 0.03f, 8, 11);
        return rosa;
    }
}
