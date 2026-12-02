using UnityEngine;

// PeopleBuilder builds the characters every place can use: the family (Rohan, Meera, Dad),
// Raju the gardener, and the first-person player. Each place (kitchen, garden...) only
// decides WHERE they stand. Positions are in metres; "lookAt" is the spot each person turns to face.
public static class PeopleBuilder
{
    // ================= Rohan =================

    // Rohan: kid brother, clean WHITE T-shirt, holding his cricket bat in his left hand.
    // rightPalm = centre of his free right hand (in his body space), for puzzles that add clues there.
    // withBat = false leaves the bat at home (e.g. at the carnival, where he wouldn't carry it).
    public static SuspectNPC BuildRohan(Vector3 position, Vector3 lookAt, out Vector3 rightPalm, bool withBat = true)
    {
        Color skin = new Color(0.8f, 0.6f, 0.45f);
        PersonStyle style = new PersonStyle
        {
            name = "Rohan", size = 0.82f, headSize = 1.12f, skin = skin, hair = new Color(0.08f, 0.06f, 0.05f),
            shirt = Color.white, longSleeves = false, pants = new Color(0.25f, 0.35f, 0.6f),
            shoes = new Color(0.8f, 0.15f, 0.15f), soles = Color.white
        };
        style.face = Faces.Rohan; // the same face in every place (see Faces.cs)
        SuspectNPC rohan = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = rohan.transform;

        // Round T-shirt collar
        Shapes.Part(PrimitiveType.Cylinder, "T-shirt Collar", new Vector3(0f, 1.525f, 0f), new Vector3(0.12f, 0.01f, 0.12f), new Color(0.9f, 0.9f, 0.92f), t, false);

        // Grass stains on his knees from playing cricket outside
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Grass Stain", new Vector3(side * 0.1f, 0.5f, 0.065f), new Vector3(0.07f, 0.06f, 0.02f), new Color(0.3f, 0.55f, 0.2f), t, false);

        // His fingers hold the bat handle; the toe of the bat rests on the floor
        if (withBat)
        {
            Vector3 grip = leftPalm + new Vector3(0f, -0.03f, 0f);
            BuildCricketBat(t, grip, new Vector3(0.2f, 1f, -0.15f));
        }

        return rohan;
    }

    // A proper cricket bat: flat willow blade with a curved back ridge, sloping shoulders,
    // a splice, a rubber-gripped handle, stickers and red marks from the ball.
    // grip = where the hand holds it; leanDirection = which way the bat points (toe to handle).
    static void BuildCricketBat(Transform parent, Vector3 grip, Vector3 leanDirection)
    {
        Color willow = new Color(0.93f, 0.82f, 0.6f);
        Color gripColor = new Color(0.1f, 0.1f, 0.1f);
        Color gripStripe = new Color(0.8f, 0.1f, 0.1f);
        const float GripHeight = 0.8f;     // how far up the bat (from the toe) the hand holds it
        const float WillowShine = 0.35f;   // polished wood

        Transform bat = new GameObject("Cricket Bat").transform;
        bat.SetParent(parent, false);
        Vector3 axis = leanDirection.normalized;
        bat.localRotation = Quaternion.FromToRotation(Vector3.up, axis);
        bat.localPosition = grip - axis * GripHeight; // puts the toe on the floor

        // All measurements below go up from the toe (y), with the flat face pointing forward (+z)
        Shapes.Part(PrimitiveType.Cube, "Blade", new Vector3(0f, 0.29f, 0.005f), new Vector3(0.108f, 0.56f, 0.022f), willow, bat, false, WillowShine);
        Shapes.Part(PrimitiveType.Capsule, "Back Ridge", new Vector3(0f, 0.27f, -0.012f), new Vector3(0.08f, 0.22f, 0.05f), willow, bat, false, WillowShine);
        Shapes.Part(PrimitiveType.Cube, "Toe Guard", new Vector3(0f, 0.006f, 0.005f), new Vector3(0.11f, 0.012f, 0.024f), willow * 0.8f, bat, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Shoulder", new Vector3(side * 0.033f, 0.58f, 0.005f), new Vector3(0.05f, 0.03f, 0.022f), willow, new Vector3(0f, 0f, side * -25f), bat, false, WillowShine);
        Shapes.Part(PrimitiveType.Cube, "Splice", new Vector3(0f, 0.61f, 0.003f), new Vector3(0.028f, 0.07f, 0.02f), willow * 0.9f, bat, false, WillowShine);

        // Handle with rubber grip, red stripes and an end cap
        Shapes.Part(PrimitiveType.Cylinder, "Handle Grip", new Vector3(0f, 0.73f, 0f), new Vector3(0.032f, 0.13f, 0.032f), gripColor, bat, false, 0.2f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Grip Stripe", new Vector3(0f, 0.64f + i * 0.06f, 0f), new Vector3(0.034f, 0.003f, 0.034f), gripStripe, bat, false);
        Shapes.Part(PrimitiveType.Cylinder, "Handle Cap", new Vector3(0f, 0.862f, 0f), new Vector3(0.034f, 0.006f, 0.034f), gripColor, bat, false);

        // Maker's stickers on the face and red ball marks from playing
        Shapes.Part(PrimitiveType.Cube, "Sticker", new Vector3(0f, 0.42f, 0.0165f), new Vector3(0.08f, 0.1f, 0.002f), new Color(0.1f, 0.3f, 0.7f), bat, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Sticker Stripe", new Vector3(0f, 0.42f, 0.0177f), new Vector3(0.06f, 0.02f, 0.002f), gripStripe, bat, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Toe Sticker", new Vector3(0f, 0.07f, 0.0165f), new Vector3(0.09f, 0.03f, 0.002f), gripStripe, bat, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Ball Mark", new Vector3(0.02f, 0.2f, 0.0165f), new Vector3(0.016f, 0.016f, 0.002f), gripStripe * 0.9f, bat, false);
        Shapes.Part(PrimitiveType.Sphere, "Ball Mark", new Vector3(-0.025f, 0.15f, 0.0165f), new Vector3(0.014f, 0.014f, 0.002f), gripStripe * 0.9f, bat, false);
    }

    // A red leather cricket ball with its raised cream seam
    public static Transform BuildCricketBall(Transform parent, Vector3 position)
    {
        Transform ball = new GameObject("Cricket Ball").transform;
        ball.SetParent(parent, false);
        ball.localPosition = position;
        ball.localRotation = Quaternion.Euler(0f, 30f, 0f);

        Shapes.Part(PrimitiveType.Sphere, "Leather", Vector3.zero, Vector3.one * 0.072f, new Color(0.7f, 0.08f, 0.08f), ball, false, 0.75f);
        Shapes.Part(PrimitiveType.Cylinder, "Seam", Vector3.zero, new Vector3(0.0735f, 0.002f, 0.0735f), new Color(0.95f, 0.9f, 0.8f), new Vector3(90f, 0f, 0f), ball, false);
        return ball;
    }

    // ================= Meera =================

    // Meera: kid sister, BLUE hoodie, long hair, right hand held up in front of her (puzzles use it).
    // rightPalm = centre of her raised right hand (in her body space).
    public static SuspectNPC BuildMeera(Vector3 position, Vector3 lookAt, out Vector3 rightPalm)
    {
        Color hoodie = new Color(0.15f, 0.35f, 0.85f);
        PersonStyle style = new PersonStyle
        {
            name = "Meera", size = 0.78f, headSize = 1.12f, skin = new Color(0.82f, 0.62f, 0.48f), hair = new Color(0.12f, 0.07f, 0.05f),
            eyes = new Color(0.25f, 0.13f, 0.06f), shirt = hoodie, longSleeves = true, pants = new Color(0.15f, 0.15f, 0.2f),
            shoes = new Color(0.95f, 0.45f, 0.6f), soles = Color.white, longHair = true, rightArmForward = true
        };
        style.face = Faces.Meera; // the same face in every place (see Faces.cs)
        SuspectNPC meera = CharacterBuilder.Build(style, position, lookAt, out _, out rightPalm);
        Transform t = meera.transform;

        // Hoodie details: hood behind the neck, front pocket and white drawstrings
        Shapes.Part(PrimitiveType.Sphere, "Hood", new Vector3(0f, 1.5f, -0.12f), new Vector3(0.32f, 0.18f, 0.16f), hoodie * 0.9f, t, false);
        Shapes.Part(PrimitiveType.Cube, "Pocket", new Vector3(0f, 1.06f, 0.11f), new Vector3(0.24f, 0.12f, 0.02f), hoodie * 0.8f, t, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Drawstring", new Vector3(side * 0.04f, 1.42f, 0.125f), new Vector3(0.01f, 0.06f, 0.01f), Color.white, t, false);

        return meera;
    }

    // Where the front of Meera's hoodie pocket is (in her body space), for clues put in her pocket
    public static readonly Vector3 MeeraPocket = new Vector3(0f, 1.06f, 0.12f);

    // ================= Dad =================

    // Dad: tall, glasses and moustache, green collared shirt, holding a coffee mug.
    // mugPosition = centre of the mug in his hand (in his body space).
    public static SuspectNPC BuildDad(Vector3 position, Vector3 lookAt, out Vector3 mugPosition)
    {
        Color shirt = new Color(0.3f, 0.55f, 0.38f);
        PersonStyle style = new PersonStyle
        {
            name = "Dad", size = 1f, skin = new Color(0.76f, 0.56f, 0.42f), hair = new Color(0.22f, 0.2f, 0.2f),
            shirt = shirt, longSleeves = true, pants = new Color(0.7f, 0.62f, 0.45f),
            shoes = new Color(0.1f, 0.1f, 0.11f), soles = new Color(0.05f, 0.05f, 0.05f), rightArmForward = true // black shoes, so mud shows on them
        };
        SuspectNPC dad = CharacterBuilder.Build(style, position, lookAt, out _, out Vector3 rightPalm);
        Transform t = dad.transform;

        // Shirt collar, buttons and belt
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Collar", new Vector3(side * 0.05f, 1.5f, 0.09f), new Vector3(0.08f, 0.05f, 0.02f), shirt * 1.2f, new Vector3(0f, 0f, side * 25f), t, false);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Button", new Vector3(0f, 1.42f - i * 0.12f, 0.12f), Vector3.one * 0.015f, Color.white, t, false);
        Shapes.Part(PrimitiveType.Cube, "Belt", new Vector3(0f, 0.99f, 0f), new Vector3(0.35f, 0.04f, 0.23f), new Color(0.2f, 0.12f, 0.08f), t, false);

        // Glasses and moustache, attached to the head so they turn with it
        // Each lens frame = a thin top and bottom rim, so his eyes still show through
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Glasses Rim Top", new Vector3(side * 0.05f, 0.158f, 0.137f), new Vector3(0.055f, 0.006f, 0.004f), Color.black, dad.head, false);
            Shapes.Part(PrimitiveType.Cube, "Glasses Rim Bottom", new Vector3(side * 0.05f, 0.122f, 0.137f), new Vector3(0.055f, 0.006f, 0.004f), Color.black, dad.head, false);
            Shapes.Part(PrimitiveType.Cube, "Glasses Arm", new Vector3(side * 0.11f, 0.15f, 0.06f), new Vector3(0.004f, 0.006f, 0.15f), Color.black, dad.head, false);
        }
        Shapes.Part(PrimitiveType.Cube, "Glasses Bridge", new Vector3(0f, 0.145f, 0.137f), new Vector3(0.03f, 0.006f, 0.004f), Color.black, dad.head, false);
        Shapes.Part(PrimitiveType.Cube, "Moustache", new Vector3(0f, 0.078f, 0.12f), new Vector3(0.08f, 0.015f, 0.015f), style.hair, dad.head, false);

        // Coffee mug in his right hand, with coffee inside and a handle
        // The mug sits just inside his hand, which wraps around the handle
        mugPosition = rightPalm + new Vector3(-0.065f, 0f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Mug", mugPosition, new Vector3(0.08f, 0.05f, 0.08f), Color.white, t, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Coffee", mugPosition + Vector3.up * 0.049f, new Vector3(0.07f, 0.002f, 0.07f), new Color(0.3f, 0.18f, 0.1f), t, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Mug Handle", mugPosition + new Vector3(0.045f, 0f, 0f), new Vector3(0.015f, 0.05f, 0.03f), Color.white, t, false);

        return dad;
    }

    // ================= Raju the gardener =================

    // Colours of Raju's clothes
    static readonly Color RajuShirt = new Color(0.68f, 0.24f, 0.2f);      // red-brown checked work shirt
    static readonly Color RajuOveralls = new Color(0.42f, 0.44f, 0.24f);  // olive-green gardening overalls
    static readonly Color StrawColor = new Color(0.86f, 0.74f, 0.45f);    // straw hat
    static readonly Color HatBand = new Color(0.25f, 0.35f, 0.2f);
    const float RajuHatLabelLift = 0.15f; // how much higher his name tag floats because of the hat (metres)

    // Raju: the family's friendly gardener. Straw hat, olive overalls over a red work shirt,
    // a grey moustache, and a garden rake in his left hand. His right hand is free.
    //   rightPalm = centre of his free right hand (in his body space)
    //   hat       = his straw hat (a puzzle can hide it, e.g. when he left it on the shed hook)
    public static SuspectNPC BuildRaju(Vector3 position, Vector3 lookAt, out Vector3 rightPalm, out Transform hat)
    {
        PersonStyle style = new PersonStyle
        {
            name = "Raju", size = 0.97f, skin = new Color(0.58f, 0.4f, 0.28f), hair = new Color(0.35f, 0.33f, 0.32f),
            shirt = RajuShirt, longSleeves = true, pants = RajuOveralls,
            shoes = new Color(0.35f, 0.22f, 0.12f), soles = new Color(0.15f, 0.1f, 0.07f), leftArmForward = true
        };
        SuspectNPC raju = CharacterBuilder.Build(style, position, lookAt, out Vector3 leftPalm, out rightPalm);
        Transform t = raju.transform;

        // Overalls: a bib over the chest, two shoulder straps with metal buttons, and a front pocket
        Shapes.Part(PrimitiveType.Cube, "Overalls Bib", new Vector3(0f, 1.18f, 0.105f), new Vector3(0.26f, 0.28f, 0.04f), RajuOveralls, t, false, 0.08f);
        Shapes.Part(PrimitiveType.Cube, "Bib Pocket", new Vector3(0f, 1.22f, 0.127f), new Vector3(0.12f, 0.1f, 0.005f), RajuOveralls * 0.85f, t, false);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Overalls Strap", new Vector3(side * 0.1f, 1.38f, 0.02f), new Vector3(0.045f, 0.03f, 0.25f), RajuOveralls, new Vector3(-10f, 0f, 0f), t, false);
            Shapes.Part(PrimitiveType.Cylinder, "Strap Button", new Vector3(side * 0.1f, 1.31f, 0.128f), new Vector3(0.025f, 0.003f, 0.025f), new Color(0.8f, 0.75f, 0.6f), new Vector3(90f, 0f, 0f), t, false, 0.8f);
        }

        // Checked shirt: a few darker stripes across the sleeves
        for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < 3; i++)
                Shapes.Part(PrimitiveType.Cylinder, "Shirt Check", new Vector3(side * 0.24f, 1.22f + i * 0.08f, 0f), new Vector3(0.104f, 0.008f, 0.104f), RajuShirt * 0.7f, t, false);

        // Grey moustache and bushy eyebrows, on the head so they turn with it
        Shapes.Part(PrimitiveType.Sphere, "Moustache", new Vector3(0f, 0.078f, 0.118f), new Vector3(0.1f, 0.022f, 0.025f), style.hair, raju.head, false);

        hat = BuildStrawHat(raju.head);
        raju.labelHeight += RajuHatLabelLift; // float his name tag above the hat, not on it

        // A wooden garden rake held upright in his left hand, teeth on the ground
        BuildRake(t, leftPalm + new Vector3(0f, -0.03f, 0f));

        return raju;
    }

    // A wide straw hat with a green band, sitting on top of the head
    static Transform BuildStrawHat(Transform head)
    {
        Transform hat = BuildStrawHatOnly(head);
        hat.localPosition = new Vector3(0f, 0.25f, -0.005f);
        hat.localRotation = Quaternion.Euler(-5f, 0f, 0f); // tipped back a little
        return hat;
    }

    // Just the straw hat, with its middle at the parent's origin (puzzles use it to hang a hat on a hook)
    public static Transform BuildStrawHatOnly(Transform parent)
    {
        Transform hat = new GameObject("Straw Hat").transform;
        hat.SetParent(parent, false);

        Shapes.Part(PrimitiveType.Cylinder, "Brim", Vector3.zero, new Vector3(0.44f, 0.006f, 0.44f), StrawColor, hat, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Crown", new Vector3(0f, 0.05f, 0f), new Vector3(0.22f, 0.05f, 0.22f), StrawColor, hat, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Crown Top", new Vector3(0f, 0.1f, 0f), new Vector3(0.22f, 0.04f, 0.22f), StrawColor * 0.95f, hat, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Band", new Vector3(0f, 0.02f, 0f), new Vector3(0.225f, 0.015f, 0.225f), HatBand, hat, false);
        return hat;
    }

    // A long-handled garden rake: wooden pole, metal head with teeth pointing down to the ground
    static void BuildRake(Transform parent, Vector3 grip)
    {
        Color poleWood = new Color(0.62f, 0.45f, 0.28f);
        Color metal = new Color(0.45f, 0.47f, 0.5f);
        const float PoleLength = 1.45f;

        Transform rake = new GameObject("Rake").transform;
        rake.SetParent(parent, false);
        // Stand it up next to his hand, leaning very slightly forward
        rake.localPosition = new Vector3(grip.x, 0f, grip.z);
        rake.localRotation = Quaternion.Euler(4f, 0f, 0f);

        Shapes.Part(PrimitiveType.Cylinder, "Rake Pole", new Vector3(0f, 0.08f + PoleLength / 2f, 0f), new Vector3(0.03f, PoleLength / 2f, 0.03f), poleWood, rake, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Rake Head", new Vector3(0f, 0.08f, 0f), new Vector3(0.4f, 0.025f, 0.03f), metal, rake, false, 0.6f);
        for (int i = 0; i < 10; i++)
            Shapes.Part(PrimitiveType.Cube, "Rake Tooth", new Vector3(-0.18f + i * 0.04f, 0.035f, 0.01f), new Vector3(0.008f, 0.07f, 0.008f), metal, rake, false, 0.6f);
    }

    // ================= Shared helpers =================

    // Build one of the family or Raju by name (used for the clean "Meet the suspects" photos)
    public static SuspectNPC BuildByName(string name, Vector3 position, Vector3 lookAt)
    {
        switch (name)
        {
            case "Rohan": return BuildRohan(position, lookAt, out _);
            case "Meera": return BuildMeera(position, lookAt, out _);
            case "Dad": return BuildDad(position, lookAt, out _);
            case "Raju": return BuildRaju(position, lookAt, out _, out _);
            default: return null;
        }
    }

    // Give a suspect their dialogue and voice clip (voice can be null: then the line is text only)
    public static SuspectNPC SetupSuspect(SuspectNPC npc, AudioClip voice, string line)
    {
        npc.dialogue = line;
        npc.promptText = "Press E to talk to " + npc.suspectName;
        npc.Voice.clip = voice;
        npc.Voice.spatialBlend = 0f; // 2D sound: same volume wherever the player stands
        return npc;
    }

    // First-person player: a CharacterController body with a camera at eye height, standing at "start".
    // facingYaw = which way they look at the start (degrees; 0 = north, +Z)
    public static PlayerController BuildPlayer(Vector3 start, float facingYaw = 0f)
    {
        GameObject player = new GameObject("Player");
        player.transform.position = start;
        player.transform.rotation = Quaternion.Euler(0f, facingYaw, 0f);

        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.3f;
        controller.center = new Vector3(0f, 0.9f, 0f);

        GameObject camObject = new GameObject("Player Camera");
        camObject.tag = "MainCamera"; // lets Camera.main find it
        camObject.transform.SetParent(player.transform, false);
        camObject.transform.localPosition = new Vector3(0f, 1.6f, 0f); // eye height
        Camera cam = camObject.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        camObject.AddComponent<AudioListener>(); // the "ears" of the game

        return player.AddComponent<PlayerController>();
    }
}
