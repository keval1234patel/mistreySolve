using UnityEngine;

// BeachPeople builds everyone on the beach:
//   the family on holiday - Rohan (white T-shirt and his cricket bat, ready for beach cricket), Meera (a yellow
//   sundress and a straw sun hat), Dad (with his coffee, of course), Mom (teal kurta and dupatta) and Dadi
//   (cream sari, shawl, glasses and walking stick) - and the three people who work on the beach:
//   Kiran, the lifeguard: red LIFEGUARD top, yellow shorts, sunglasses pushed up on her head, white sun cream
//     on her nose, a whistle on a cord, and her red rescue float;
//   Uncle Joe, the ice-cream man: round and jolly, a white shirt, a red bow tie, a mint-green apron with an
//     ice-cream cone on it, a white cap, and his ice-cream scoop;
//   Captain Pinto, the old fisherman who loves to tell tall tales: a big white beard, a navy captain's cap with
//     a gold anchor, a blue-and-white striped shirt, an anchor tattoo, yellow rubber boots and his fishing rod.
// Each beach puzzle picks four of them and says where they stand.
public static class BeachPeople
{
    // ---------- Names (as shown on labels and answer buttons) ----------
    public const string Rohan = "Rohan";
    public const string Meera = "Meera";
    public const string Dad = "Dad";
    public const string Mom = "Mom";
    public const string Dadi = "Dadi";
    public const string Kiran = "Kiran";
    public const string Joe = "Uncle Joe";
    public const string Pinto = "Captain Pinto";

    // ---------- Colours ----------
    static readonly Color Gold = new Color(0.95f, 0.78f, 0.3f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);
    public static readonly Color LifeguardRed = new Color(0.9f, 0.12f, 0.12f);
    public static readonly Color JoeApron = new Color(0.55f, 0.9f, 0.75f);
    public static readonly Color BootYellow = new Color(1f, 0.82f, 0.1f);

    // ---------- Body measurements used for clothes (adult body space, metres) ----------
    const float ChestFrontZ = 0.12f;

    // How much higher a name tag floats over a hat
    const float HatLabelLift = 0.1f;

    // Names of things a puzzle may take away from someone
    public const string WhistleName = "Lifeguard Whistle";

    // Build one beach person by name, standing at "position" and turned to face "lookAt".
    // rightPalm = centre of their right hand (in their body space), for clues placed in their hand.
    public static SuspectNPC Build(string name, Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        switch (name)
        {
            case Rohan: return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm);
            case Meera: return BuildMeera(position, lookAt, out rightPalm);
            case Dad: return PeopleBuilder.BuildDad(position, lookAt, out rightPalm); // his "right palm" is where his mug is
            case Mom: return PartyPeople.Build(PartyPeople.Mom, position, lookAt, out rightPalm);
            case Dadi: return PartyPeople.Build(PartyPeople.Dadi, position, lookAt, out rightPalm);
            case Kiran: return BuildKiran(position, lookAt, out rightPalm);
            case Joe: return BuildJoe(position, lookAt, out rightPalm);
            case Pinto: return BuildPinto(position, lookAt, out rightPalm);
            default:
                Debug.LogError("BeachPeople does not know anyone called " + name);
                return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm);
        }
    }

    // Build one beach person by name, for the clean "Meet the suspects" photos
    public static SuspectNPC BuildForPhoto(string name, Vector3 position, Vector3 lookAt)
    {
        return Build(name, position, lookAt, out _);
    }

    // ================= Meera on the beach =================

    // Meera: a yellow sundress with little white flowers, pink sandals and a wide straw sun hat with a pink ribbon.
    // Her right hand is held up in front of her.
    static SuspectNPC BuildMeera(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color dress = new Color(1f, 0.85f, 0.3f);
        Color skin = new Color(0.82f, 0.62f, 0.48f);
        PersonStyle style = new PersonStyle
        {
            name = Meera, size = 0.78f, headSize = 1.12f, skin = skin, hair = new Color(0.12f, 0.07f, 0.05f),
            eyes = new Color(0.25f, 0.13f, 0.06f), shirt = dress, longSleeves = false, pants = skin,
            shoes = new Color(1f, 0.5f, 0.7f), soles = Color.white, longHair = true, rightArmForward = true,
        };
        style.face = Faces.Meera; // the same face in every place (see Faces.cs)
        SuspectNPC meera = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = meera.transform;

        // The flared skirt of the sundress, with little white flowers
        Mesh skirt = SmoothMesh.Loft(new[]
        {
            new SmoothMesh.Ring(0.6f, 0.26f, 0.21f),
            new SmoothMesh.Ring(0.76f, 0.22f, 0.17f),
            new SmoothMesh.Ring(0.92f, 0.18f, 0.125f),
            new SmoothMesh.Ring(1.0f, 0.16f, 0.108f),
        });
        Shapes.MeshPart("Sundress Skirt", skirt, Vector3.zero, dress, t, 0.2f);
        Vector3[] flowers = { new Vector3(-0.1f, 0.8f, 0.17f), new Vector3(0.12f, 0.7f, 0.2f), new Vector3(0.02f, 0.9f, 0.14f), new Vector3(0.08f, 1.25f, ChestFrontZ + 0.005f), new Vector3(-0.08f, 1.35f, ChestFrontZ + 0.005f) };
        foreach (Vector3 f in flowers)
            Shapes.Part(PrimitiveType.Sphere, "Flower", f, new Vector3(0.04f, 0.04f, 0.01f), Color.white, t, false, 0.3f);

        // The straw sun hat with a pink ribbon
        Transform hat = new GameObject("Sun Hat").transform;
        hat.SetParent(meera.head, false);
        hat.localPosition = new Vector3(0f, 0.27f, 0f);
        Color straw = new Color(0.95f, 0.85f, 0.55f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Brim", Vector3.zero, new Vector3(0.46f, 0.008f, 0.46f), straw, hat, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Hat Crown", new Vector3(0f, 0.04f, 0f), new Vector3(0.26f, 0.14f, 0.26f), straw, hat, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Ribbon", new Vector3(0f, 0.02f, 0f), new Vector3(0.255f, 0.018f, 0.255f), new Color(1f, 0.45f, 0.65f), hat, false, 0.4f);
        meera.labelHeight += HatLabelLift * 0.6f;
        return meera;
    }

    // ================= Kiran, the lifeguard =================

    // Kiran: sporty and quick, always watching the water. A red top with LIFEGUARD on it, yellow shorts,
    // red sandals, her ponytail, sunglasses pushed up on her head, a stripe of white sun cream on her nose,
    // a whistle on a cord round her neck, and the red rescue float hanging from her left hand.
    static SuspectNPC BuildKiran(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color skin = new Color(0.66f, 0.46f, 0.32f);
        Color shorts = new Color(1f, 0.8f, 0.1f);
        PersonStyle style = new PersonStyle
        {
            name = Kiran, size = 0.97f, skin = skin, hair = new Color(0.06f, 0.04f, 0.03f),
            shirt = LifeguardRed, longSleeves = false, pants = skin, longHair = true,
            shoes = LifeguardRed, soles = Black,
        };
        style.face = new FaceShape { width = 0.98f, length = 1.03f, eyeSize = 1.02f, noseSize = 0.92f, browAngle = 2f, browThickness = 1.25f, blush = 0.3f, eyelashes = true, hairCut = HairCut.SidePart };
        SuspectNPC kiran = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = kiran.transform;

        // Yellow shorts over her hips and the tops of her legs
        Shapes.Part(PrimitiveType.Cylinder, "Shorts", new Vector3(0f, 0.93f, 0f), new Vector3(0.37f, 0.09f, 0.26f), shorts, t, false, 0.15f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Shorts", new Vector3(side * 0.1f, 0.78f, 0f), new Vector3(0.18f, 0.1f, 0.18f), shorts, t, false, 0.15f);

        // LIFEGUARD in big letters on the front and the back of her top
        Transform front = SchoolProps.OnSurface(t, "Top Words", new Vector3(0f, 1.27f, ChestFrontZ + 0.008f), Vector3.forward);
        SchoolProps.Write(front, "LIFEGUARD", Vector2.zero, 0.045f, Color.white);
        Shapes.Part(PrimitiveType.Cube, "Top Cross", new Vector3(0f, 1.38f, ChestFrontZ + 0.006f), new Vector3(0.05f, 0.015f, 0.004f), Color.white, t, false);
        Shapes.Part(PrimitiveType.Cube, "Top Cross", new Vector3(0f, 1.38f, ChestFrontZ + 0.006f), new Vector3(0.015f, 0.05f, 0.004f), Color.white, t, false);
        Transform back = SchoolProps.OnSurface(t, "Top Words", new Vector3(0f, 1.27f, -ChestFrontZ - 0.008f), Vector3.back);
        SchoolProps.Write(back, "LIFEGUARD", Vector2.zero, 0.055f, Color.white);

        // The whistle on its cord (in its own group, so a puzzle can take it away)
        Transform whistle = new GameObject(WhistleName).transform;
        whistle.SetParent(t, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(side * 0.035f, 1.39f, ChestFrontZ + 0.012f), new Vector3(0.006f, 0.2f, 0.004f), new Color(0.15f, 0.3f, 0.85f), new Vector3(0f, 0f, side * -14f), whistle, false);
        Shapes.Part(PrimitiveType.Capsule, "Whistle", new Vector3(0f, 1.28f, ChestFrontZ + 0.02f), new Vector3(0.03f, 0.035f, 0.03f), new Color(0.15f, 0.3f, 0.85f), new Vector3(0f, 0f, 90f), whistle, false, 0.7f);

        // Sunglasses pushed up on her head, and white sun cream on her nose
        Transform head = kiran.head;
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Sun Glasses", new Vector3(side * 0.05f, 0.27f, 0.1f), new Vector3(0.06f, 0.035f, 0.02f), Black, new Vector3(-50f, 0f, 0f), head, false, 0.95f);
        Shapes.Part(PrimitiveType.Cube, "Sun Glasses", new Vector3(0f, 0.28f, 0.105f), new Vector3(0.03f, 0.008f, 0.008f), Black, head, false, 0.95f);
        Shapes.Part(PrimitiveType.Sphere, "Nose Cream", new Vector3(0f, 0.115f, 0.13f), new Vector3(0.028f, 0.035f, 0.012f), Color.white, head, false, 0.3f);

        // The red rescue float, hanging by its strap from her left hand
        Shapes.Part(PrimitiveType.Cube, "Float Strap", leftPalm + new Vector3(0f, -0.12f, 0.02f), new Vector3(0.015f, 0.22f, 0.015f), Black, t, false);
        Shapes.Part(PrimitiveType.Capsule, "Rescue Float", leftPalm + new Vector3(-0.03f, -0.48f, 0.06f), new Vector3(0.13f, 0.28f, 0.1f), LifeguardRed, t, false, 0.5f);
        Transform floatWords = SchoolProps.OnSurface(t, "Float Words", leftPalm + new Vector3(-0.03f, -0.48f, 0.112f), Vector3.forward);
        floatWords.localRotation *= Quaternion.Euler(0f, 0f, 90f);
        SchoolProps.Write(floatWords, "RESCUE", Vector2.zero, 0.035f, Color.white);
        return kiran;
    }

    // ================= Uncle Joe, the ice-cream man =================

    // Uncle Joe: round, jolly and always laughing. A white shirt with a red bow tie, a mint-green apron with a
    // pink ice-cream cone on it, navy trousers, a white peaked cap with a pink band, and his scoop in his left hand.
    static SuspectNPC BuildJoe(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color shirt = new Color(0.97f, 0.97f, 0.95f);
        Color pink = new Color(1f, 0.55f, 0.72f);
        PersonStyle style = new PersonStyle
        {
            name = Joe, size = 1.0f, skin = new Color(0.8f, 0.6f, 0.45f), hair = new Color(0.25f, 0.22f, 0.2f),
            shirt = shirt, longSleeves = false, pants = new Color(0.15f, 0.2f, 0.4f),
            shoes = Black, soles = Black, leftArmForward = true,
        };
        style.face = new FaceShape { width = 1.15f, length = 0.98f, eyeSize = 1.05f, noseSize = 1.12f, browAngle = 12f, browThickness = 1.5f, blush = 0.5f, grin = true, hairCut = HairCut.SidePart };
        SuspectNPC joe = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = joe.transform;

        // A round tummy under the shirt, the apron over it, and a red bow tie
        Shapes.Part(PrimitiveType.Sphere, "Shirt Tummy", new Vector3(0f, 1.1f, 0.04f), new Vector3(0.4f, 0.38f, 0.3f), shirt, t, false, 0.08f);
        Shapes.Part(PrimitiveType.Cube, "Apron", new Vector3(0f, 1.18f, 0.19f), new Vector3(0.3f, 0.32f, 0.02f), JoeApron, t, false, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Apron", new Vector3(0f, 0.8f, 0.17f), new Vector3(0.4f, 0.42f, 0.02f), JoeApron, t, false, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Apron Strap", new Vector3(0f, 1.42f, 0.14f), new Vector3(0.22f, 0.025f, 0.01f), JoeApron, t, false, 0.15f);
        // The pink ice-cream cone printed on the apron
        Shapes.Part(PrimitiveType.Sphere, "Apron Cone Scoop", new Vector3(0f, 0.92f, 0.183f), new Vector3(0.1f, 0.08f, 0.01f), pink, t, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Apron Cone", new Vector3(0f, 0.83f, 0.183f), new Vector3(0.06f, 0.1f, 0.01f), new Color(0.85f, 0.62f, 0.32f), new Vector3(0f, 0f, 45f), t, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Bow Tie", new Vector3(side * 0.03f, 1.48f, ChestFrontZ + 0.02f), new Vector3(0.05f, 0.035f, 0.02f), new Color(0.85f, 0.1f, 0.15f), t, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Belt", new Vector3(0f, 0.99f, 0f), new Vector3(0.38f, 0.04f, 0.25f), Black, t, false, 0.4f);

        // His white ice-cream cap with a pink band and a little cone badge
        Transform cap = new GameObject("Ice Cream Cap").transform;
        cap.SetParent(joe.head, false);
        cap.localPosition = new Vector3(0f, 0.27f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Top", new Vector3(0f, 0.04f, 0f), new Vector3(0.27f, 0.05f, 0.27f), Color.white, cap, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Band", new Vector3(0f, 0.0f, 0f), new Vector3(0.275f, 0.025f, 0.275f), pink, cap, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cap Peak", new Vector3(0f, -0.01f, 0.15f), new Vector3(0.18f, 0.01f, 0.1f), Black, new Vector3(-8f, 0f, 0f), cap, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Badge", new Vector3(0f, 0.02f, 0.138f), new Vector3(0.035f, 0.035f, 0.01f), pink, cap, false, 0.5f);
        joe.labelHeight += HatLabelLift;

        // His ice-cream scoop, with a pink scoop of strawberry ice cream in it
        Shapes.Part(PrimitiveType.Cylinder, "Scoop Handle Tin", leftPalm + new Vector3(0f, 0f, 0.06f), new Vector3(0.025f, 0.06f, 0.025f), new Color(0.75f, 0.77f, 0.8f), new Vector3(90f, 0f, 0f), t, false, 0.8f);
        Shapes.Part(PrimitiveType.Sphere, "Ice Cream Scoop", leftPalm + new Vector3(0f, 0.01f, 0.15f), Vector3.one * 0.07f, pink, t, false, 0.5f);
        return joe;
    }

    // ================= Captain Pinto, the old fisherman =================

    // Captain Pinto: an old fisherman with a hundred tall tales. A big bushy white beard and moustache, rosy cheeks,
    // a navy captain's cap with a gold anchor, a blue-and-white striped shirt, an anchor tattoo on his arm,
    // rolled-up trousers, yellow rubber boots, and his fishing rod in his left hand.
    static SuspectNPC BuildPinto(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color white = new Color(0.93f, 0.93f, 0.9f);
        Color navy = new Color(0.12f, 0.18f, 0.38f);
        PersonStyle style = new PersonStyle
        {
            name = Pinto, size = 0.97f, skin = new Color(0.7f, 0.5f, 0.36f), hair = white,
            shirt = Color.white, longSleeves = false, pants = new Color(0.32f, 0.36f, 0.42f),
            shoes = BootYellow, soles = new Color(0.3f, 0.3f, 0.3f), leftArmForward = true,
        };
        style.face = new FaceShape { width = 1.03f, length = 1.06f, eyeSize = 0.9f, noseSize = 1.28f, earSize = 1.1f, browAngle = 14f, browThickness = 1.9f, blush = 0.5f };
        SuspectNPC pinto = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = pinto.transform;

        // Navy stripes round his shirt
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Shirt Stripe", new Vector3(0f, 1.05f + i * 0.075f, 0f), new Vector3(0.395f, 0.014f, 0.255f), navy, t, false, 0.1f);

        // Tall yellow rubber boots, over his rolled-up trousers
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Rubber Boot", new Vector3(side * 0.1f, 0.24f, 0.005f), new Vector3(0.13f, 0.2f, 0.13f), BootYellow, t, false, 0.7f);
            Shapes.Part(PrimitiveType.Cylinder, "Trouser Roll", new Vector3(side * 0.1f, 0.47f, 0.005f), new Vector3(0.135f, 0.03f, 0.135f), style.pants * 1.15f, t, false, 0.1f);
        }

        // A little blue anchor tattoo on his right forearm
        Transform tattoo = SchoolProps.OnSurface(t, "Anchor Tattoo", new Vector3(0.24f, 1.0f, 0.04f), Vector3.forward);
        SchoolProps.Line(tattoo, new Vector2(0f, -0.025f), new Vector2(0f, 0.025f), 0.006f, new Color(0.2f, 0.3f, 0.6f), 0.002f);
        SchoolProps.Line(tattoo, new Vector2(-0.018f, -0.02f), new Vector2(0.018f, -0.02f), 0.006f, new Color(0.2f, 0.3f, 0.6f), 0.002f);
        SchoolProps.Line(tattoo, new Vector2(-0.01f, 0.018f), new Vector2(0.01f, 0.018f), 0.005f, new Color(0.2f, 0.3f, 0.6f), 0.002f);

        // A big bushy white beard and moustache
        Transform head = pinto.head;
        Shapes.Part(PrimitiveType.Sphere, "Beard", new Vector3(0f, 0.0f, 0.06f), new Vector3(0.23f, 0.18f, 0.16f), white, head, false, 0.15f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Beard Side", new Vector3(side * 0.095f, 0.07f, 0.03f), new Vector3(0.06f, 0.15f, 0.1f), white, head, false, 0.15f);
            Shapes.Part(PrimitiveType.Sphere, "Moustache", new Vector3(side * 0.035f, 0.077f, 0.122f), new Vector3(0.075f, 0.028f, 0.03f), white, new Vector3(0f, 0f, side * 12f), head, false, 0.15f);
        }

        // The captain's cap: a navy crown, a black peak and a gold anchor badge
        Transform cap = new GameObject("Captain Cap").transform;
        cap.SetParent(head, false);
        cap.localPosition = new Vector3(0f, 0.27f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Top", new Vector3(0f, 0.045f, -0.01f), new Vector3(0.28f, 0.05f, 0.29f), navy, cap, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Band", new Vector3(0f, -0.005f, 0f), new Vector3(0.26f, 0.03f, 0.27f), Black, cap, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Cap Peak", new Vector3(0f, -0.015f, 0.15f), new Vector3(0.2f, 0.012f, 0.1f), Black, new Vector3(-10f, 0f, 0f), cap, false, 0.7f);
        Shapes.Part(PrimitiveType.Sphere, "Badge", new Vector3(0f, 0.03f, 0.138f), new Vector3(0.045f, 0.045f, 0.01f), Gold, cap, false, 0.9f);
        pinto.labelHeight += HatLabelLift;

        // His fishing rod, held in his left hand, pointing up and forward, with the line hanging down
        Transform rod = new GameObject("Fishing Rod").transform;
        rod.SetParent(t, false);
        rod.localPosition = leftPalm;
        rod.localRotation = Quaternion.Euler(35f, 0f, 0f); // tipped forward
        Shapes.Part(PrimitiveType.Cylinder, "Rod Stick", new Vector3(0f, 0.6f, 0f), new Vector3(0.025f, 0.85f, 0.025f), new Color(0.3f, 0.2f, 0.12f), rod, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Rod Reel", new Vector3(0.04f, 0.05f, 0f), new Vector3(0.08f, 0.02f, 0.08f), new Color(0.75f, 0.77f, 0.8f), new Vector3(0f, 0f, 90f), rod, false, 0.8f);
        Vector3 tip = rod.localPosition + rod.localRotation * new Vector3(0f, 1.45f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Fishing Line", tip + new Vector3(0f, -0.45f, 0f), new Vector3(0.003f, 0.9f, 0.003f), Color.white, t, false);
        Shapes.Part(PrimitiveType.Sphere, "Fishing Float", tip + new Vector3(0f, -0.9f, 0f), Vector3.one * 0.04f, new Color(0.95f, 0.2f, 0.15f), t, false, 0.6f);
        return pinto;
    }
}
