using UnityEngine;

// MuseumPeople builds everyone at the Hilltop City Museum:
//   the family, on a day out at the museum - Rohan (no cricket bat today), Meera, Dad (with his coffee), Mom and Dadi -
//   and the three people who work at the museum:
//   Mr. Das, the museum guard: a navy blue uniform with a peaked cap, a silver badge, a grey moustache and a torch
//     on his belt;
//   Dr. Iyer, the curator (she looks after all the treasures): grey hair in a bun, glasses, a purple jacket and a
//     pearl necklace;
//   Nina, the museum guide: a bright teal T-shirt with a little dinosaur on it, a yellow hair band and a guide card.
// Each museum puzzle picks four of them and says where they stand.
public static class MuseumPeople
{
    // ---------- Names (as shown on labels and answer buttons) ----------
    public const string Rohan = "Rohan";
    public const string Meera = "Meera";
    public const string Dad = "Dad";
    public const string Mom = "Mom";
    public const string Dadi = "Dadi";
    public const string Das = "Mr. Das";
    public const string Iyer = "Dr. Iyer";
    public const string Nina = "Nina";

    // ---------- Colours ----------
    public static readonly Color GuardNavy = new Color(0.14f, 0.2f, 0.38f);
    public static readonly Color CuratorPurple = new Color(0.45f, 0.22f, 0.5f);
    public static readonly Color GuideTeal = new Color(0.15f, 0.68f, 0.66f);
    public static readonly Color BandYellow = new Color(1f, 0.82f, 0.2f);
    static readonly Color Silver = new Color(0.82f, 0.84f, 0.88f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);

    // ---------- Body measurements used for clothes (adult body space, metres) ----------
    const float ChestFrontZ = 0.12f;
    const float HatLabelLift = 0.12f;   // how much higher a name label floats over a hat

    // Build one museum person by name, standing at "position" and turned to face "lookAt".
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
            case Das: return BuildDas(position, lookAt, out rightPalm);
            case Iyer: return BuildIyer(position, lookAt, out rightPalm);
            case Nina: return BuildNina(position, lookAt, out rightPalm);
            default:
                Debug.LogError("MuseumPeople does not know anyone called " + name);
                return PeopleBuilder.BuildRohan(position, lookAt, out rightPalm, false);
        }
    }

    // Build one museum person by name, for the clean "Meet the suspects" photos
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

    // ================= Mr. Das, the guard =================

    // Mr. Das: careful, kind and a little sleepy after lunch. He knows every corner of the museum. A navy blue
    // uniform with a peaked cap, a silver badge, a grey moustache, a black belt and a torch.
    static SuspectNPC BuildDas(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.4f, 0.38f, 0.36f);
        PersonStyle style = new PersonStyle
        {
            name = Das, size = 1.0f, skin = new Color(0.66f, 0.47f, 0.33f), hair = hair,
            shirt = new Color(0.55f, 0.68f, 0.88f), longSleeves = true, pants = GuardNavy,
            shoes = Black, soles = Black,
        };
        style.face = new FaceShape { width = 1.1f, length = 1.02f, eyeSize = 0.95f, noseSize = 1.12f, browAngle = 8f, browThickness = 1.5f, blush = 0.3f, grin = true, hairCut = HairCut.SidePart };
        SuspectNPC das = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = das.transform;

        // The navy jacket front (two panels) with silver buttons, a silver badge and a black belt with a torch
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Jacket", new Vector3(side * 0.085f, 1.2f, ChestFrontZ + 0.012f), new Vector3(0.13f, 0.42f, 0.02f), GuardNavy, t, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Jacket", new Vector3(0f, 1.2f, -0.12f), new Vector3(0.34f, 0.42f, 0.02f), GuardNavy, t, false, 0.3f);
        for (int b = 0; b < 3; b++)
            Shapes.Part(PrimitiveType.Sphere, "Button Silver", new Vector3(0.02f, 1.08f + b * 0.1f, ChestFrontZ + 0.026f), Vector3.one * 0.022f, Silver, t, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Badge Silver", new Vector3(0.1f, 1.3f, ChestFrontZ + 0.025f), new Vector3(0.06f, 0.004f, 0.06f), Silver, new Vector3(90f, 0f, 0f), t, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Belt", new Vector3(0f, 0.99f, 0f), new Vector3(0.38f, 0.05f, 0.25f), Black, t, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Torch Metal", new Vector3(0.19f, 0.95f, 0.05f), new Vector3(0.04f, 0.08f, 0.04f), Black, t, false, 0.7f);
        NameTag(t, "GUARD", Silver, GuardNavy);

        // A grey moustache
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Moustache", new Vector3(side * 0.035f, 0.075f, 0.122f), new Vector3(0.07f, 0.025f, 0.03f), hair * 0.9f, new Vector3(0f, 0f, side * -8f), das.head, false, 0.2f);

        // The peaked guard cap: a flat navy top, a black peak and a silver badge
        Transform cap = new GameObject("Guard Cap").transform;
        cap.SetParent(das.head, false);
        cap.localPosition = new Vector3(0f, 0.17f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Band", new Vector3(0f, 0.0f, 0f), new Vector3(0.26f, 0.04f, 0.27f), Black, cap, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Cap Top", new Vector3(0f, 0.06f, -0.01f), new Vector3(0.31f, 0.03f, 0.32f), GuardNavy, cap, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cap Peak", new Vector3(0f, -0.02f, 0.16f), new Vector3(0.22f, 0.015f, 0.1f), Black, new Vector3(-10f, 0f, 0f), cap, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Badge Silver", new Vector3(0f, 0.04f, 0.135f), new Vector3(0.045f, 0.045f, 0.015f), Silver, cap, false, 0.9f);
        das.labelHeight += HatLabelLift;
        return das;
    }

    // ================= Dr. Iyer, the curator =================

    // Dr. Iyer: clever, calm and very proud of her museum. She knows the story of every treasure. Grey hair in a
    // bun, round glasses, a purple jacket over a white top, a pearl necklace and a CURATOR card.
    static SuspectNPC BuildIyer(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.55f, 0.53f, 0.52f);
        PersonStyle style = new PersonStyle
        {
            name = Iyer, size = 0.95f, skin = new Color(0.7f, 0.5f, 0.36f), hair = hair,
            shirt = CuratorPurple, longSleeves = true, pants = new Color(0.25f, 0.24f, 0.28f), longHair = false,
            shoes = new Color(0.35f, 0.15f, 0.2f), soles = Black,
        };
        style.face = new FaceShape { width = 0.97f, length = 1.04f, eyeSize = 1.0f, noseSize = 0.98f, browAngle = 6f, browThickness = 1.0f, blush = 0.35f, grin = true, eyelashes = true, hairCut = HairCut.MiddleParting, glasses = true, glassesColor = new Color(0.45f, 0.2f, 0.35f) };
        SuspectNPC iyer = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = iyer.transform;

        // A white top showing between the jacket fronts, and a pearl necklace
        Shapes.Part(PrimitiveType.Cube, "Shirt Front", new Vector3(0f, 1.3f, ChestFrontZ + 0.006f), new Vector3(0.09f, 0.2f, 0.01f), Color.white, t, false, 0.2f);
        for (int p = 0; p < 9; p++)
        {
            float a = (p - 4) * 0.28f;
            Shapes.Part(PrimitiveType.Sphere, "Pearl", new Vector3(Mathf.Sin(a) * 0.09f, 1.4f - Mathf.Cos(a) * 0.05f + 0.05f, ChestFrontZ + 0.02f), Vector3.one * 0.022f, new Color(0.98f, 0.96f, 0.92f), t, false, 0.9f);
        }

        // Her CURATOR card on a purple ribbon
        Transform card = SchoolProps.OnSurface(t, "Curator Card", new Vector3(0.1f, 1.2f, ChestFrontZ + 0.02f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Card", new Vector3(0f, 0f, -0.001f), new Vector3(0.08f, 0.05f, 0.004f), Color.white, card, false, 0.4f);
        SchoolProps.Write(card, "CURATOR", Vector2.zero, 0.012f, CuratorPurple).transform.localPosition += new Vector3(0f, 0f, -0.003f);

        // Her hair, pulled back into a round bun
        Shapes.Part(PrimitiveType.Sphere, "Hair Bun", new Vector3(0f, 0.12f, -0.16f), new Vector3(0.14f, 0.13f, 0.12f), hair, iyer.head, false, 0.2f);
        return iyer;
    }

    // ================= Nina, the museum guide =================

    // Nina: young, bubbly and full of fun facts. She loves dinosaurs most of all. A teal T-shirt with a little
    // dinosaur on it, a yellow hair band, a lanyard with her guide card, and white trainers.
    static SuspectNPC BuildNina(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hair = new Color(0.12f, 0.07f, 0.05f);
        PersonStyle style = new PersonStyle
        {
            name = Nina, size = 0.93f, skin = new Color(0.8f, 0.6f, 0.45f), hair = hair,
            shirt = GuideTeal, longSleeves = false, pants = new Color(0.2f, 0.25f, 0.42f), longHair = true,
            shoes = Color.white, soles = new Color(0.3f, 0.3f, 0.32f),
        };
        style.face = new FaceShape { width = 0.95f, length = 1.0f, eyeSize = 1.1f, noseSize = 0.92f, browAngle = 10f, browThickness = 1.0f, blush = 0.45f, grin = true, eyelashes = true, hairCut = HairCut.Fringe };
        SuspectNPC nina = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = nina.transform;

        // A little white dinosaur on her T-shirt: a body, a long neck and head, a tail and four legs
        Transform dino = new GameObject("Shirt Dinosaur").transform;
        dino.SetParent(t, false);
        dino.localPosition = new Vector3(-0.02f, 1.18f, ChestFrontZ + 0.012f);
        Color white = Color.white;
        Shapes.Part(PrimitiveType.Sphere, "Shirt Print", Vector3.zero, new Vector3(0.08f, 0.045f, 0.008f), white, dino, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Shirt Print", new Vector3(0.045f, 0.04f, 0f), new Vector3(0.015f, 0.06f, 0.008f), white, new Vector3(0f, 0f, -20f), dino, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Shirt Print", new Vector3(0.06f, 0.075f, 0f), new Vector3(0.03f, 0.02f, 0.008f), white, dino, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Shirt Print", new Vector3(-0.055f, -0.005f, 0f), new Vector3(0.05f, 0.012f, 0.008f), white, new Vector3(0f, 0f, 15f), dino, false, 0.2f);
        for (int leg = 0; leg < 4; leg++)
            Shapes.Part(PrimitiveType.Cube, "Shirt Print", new Vector3(-0.025f + leg * 0.017f, -0.03f, 0f), new Vector3(0.01f, 0.025f, 0.008f), white, dino, false, 0.2f);

        // Her lanyard and GUIDE card
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Lanyard", new Vector3(side * 0.05f, 1.4f, ChestFrontZ + 0.016f), new Vector3(0.012f, 0.16f, 0.005f), BandYellow, new Vector3(0f, 0f, side * 15f), t, false, 0.2f);
        Transform card = SchoolProps.OnSurface(t, "Guide Card", new Vector3(0.0f, 1.3f, ChestFrontZ + 0.026f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Card", new Vector3(0f, -0.01f, -0.001f), new Vector3(0.07f, 0.06f, 0.004f), Color.white, card, false, 0.4f);
        SchoolProps.Write(card, "GUIDE", new Vector2(0f, -0.01f), 0.014f, GuideTeal * 0.8f).transform.localPosition += new Vector3(0f, 0f, -0.003f);

        // A yellow hair band over the top of her head
        for (int i = 0; i <= 8; i++)
        {
            float a = (i - 4) * 18f;
            Vector3 spot = new Vector3(Mathf.Sin(a * Mathf.Deg2Rad) * 0.14f, 0.06f + Mathf.Cos(a * Mathf.Deg2Rad) * 0.13f, 0.03f);
            Shapes.Part(PrimitiveType.Cube, "Hair Band", spot, new Vector3(0.05f, 0.016f, 0.03f), BandYellow, new Vector3(0f, 0f, -a), nina.head, false, 0.4f);
        }
        return nina;
    }
}
