using UnityEngine;

// Everything that describes how one person looks. Filling one of these in is
// all you need to create a new character.
public class PersonStyle
{
    public string name;                 // shown on the label and accuse buttons
    public float size = 1f;             // 1 = adult (about 1.8 m tall), 0.8 = a kid
    public float headSize = 1f;         // kids have bigger heads compared to their bodies
    public Color skin;                  // face and hands
    public Color hair;                  // hair, eyebrows (and moustache)
    public Color eyes = new Color(0.35f, 0.2f, 0.1f); // iris colour (brown by default)
    public Color shirt;                 // top
    public bool longSleeves;            // true = sleeves down to the wrist, false = T-shirt
    public Color pants;
    public Color shoes;
    public Color soles = Color.white;   // bottom of the shoes
    public bool longHair;               // adds long hair and a ponytail
    public bool leftArmForward;         // bends the left arm to hold something
    public bool rightArmForward;        // bends the right arm to hold something
}

// CharacterBuilder builds a human figure from smooth shapes (SmoothMesh: tapered arms and legs, a body
// with a waist and shoulders) and primitive shapes (joints, hands, the head):
// shoes, legs with knees, hips, waist, chest, shoulders, arms with elbows, hands with fingers,
// neck, and a head with hair, eyes (white, iris, pupil, shine), eyelids, eyebrows, nose,
// cheeks, ears, chin and lips. Measurements are for an adult (size = 1) and the whole
// figure is scaled down for kids.
public static class CharacterBuilder
{
    // Colours shared by everyone
    static readonly Color EyeWhite = new Color(0.97f, 0.97f, 0.95f);
    static readonly Color PupilColor = new Color(0.05f, 0.03f, 0.02f);
    static readonly Color LipColor = new Color(0.72f, 0.38f, 0.36f);
    static readonly Color MouthInside = new Color(0.35f, 0.1f, 0.1f);
    static readonly Color BlushColor = new Color(0.9f, 0.5f, 0.45f);

    // Skin is a little shiny, clothes are matte
    const float SkinShine = 0.3f;
    const float ClothShine = 0.08f;

    // Height of the neck joint the head turns around
    const float NeckHeight = 1.56f;

    // Arm measurements
    const float ShoulderX = 0.24f;   // how far the arms are from the middle of the body
    const float ElbowY = 1.13f;      // height of the elbow
    const float WristDrop = 0.28f;   // forearm length (elbow to wrist)

    // Where the middle of the palm is, measured from the wrist along the hand
    const float PalmOffset = 0.045f;

    // Build one person and return their SuspectNPC script.
    // leftPalm / rightPalm = centre of each palm (in the person's local space), for held objects.
    public static SuspectNPC Build(PersonStyle style, Vector3 position, Vector3 lookAt,
        out Vector3 leftPalm, out Vector3 rightPalm)
    {
        GameObject root = new GameObject(style.name);
        root.transform.position = position;
        root.transform.localScale = Vector3.one * style.size; // kids are a smaller copy of an adult

        // Turn to face a point (usually where the player starts)
        Vector3 toTarget = lookAt - position;
        toTarget.y = 0f;
        root.transform.rotation = Quaternion.LookRotation(toTarget);

        // One collider for the whole body (body parts have none), used for "Press E to talk"
        BoxCollider body = root.AddComponent<BoxCollider>();
        body.center = new Vector3(0f, 0.88f, 0f);
        body.size = new Vector3(0.36f, 1.76f, 0.26f);

        Transform t = root.transform;
        BuildLeg(t, style, -1f);
        BuildLeg(t, style, 1f);
        Transform chest = BuildBody(t, style);
        leftPalm = BuildArm(t, style, -1f, style.leftArmForward);
        rightPalm = BuildArm(t, style, 1f, style.rightArmForward);
        Transform head = BuildHead(t, style, out Transform eyes, out Transform mouth);

        // The talking / blinking / breathing / head-turning script
        SuspectNPC npc = root.AddComponent<SuspectNPC>();
        npc.suspectName = style.name;
        npc.skinColor = style.skin;
        npc.labelHeight = (1.85f + 0.12f * style.headSize) * style.size;
        npc.head = head;
        npc.eyes = eyes;
        npc.mouth = mouth;
        npc.chest = chest;
        return npc;
    }

    // ================= Legs =================

    // One leg: shoe (sole, upper, rounded toe, laces), shin, knee, thigh. side = -1 left, +1 right
    static void BuildLeg(Transform t, PersonStyle s, float side)
    {
        float x = side * 0.1f;

        // Shoe
        Shapes.Part(PrimitiveType.Cube, "Shoe Sole", new Vector3(x, 0.0125f, 0.03f), new Vector3(0.12f, 0.025f, 0.26f), s.soles, t, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Shoe", new Vector3(x, 0.055f, 0.0f), new Vector3(0.11f, 0.06f, 0.19f), s.shoes, t, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Shoe Toe", new Vector3(x, 0.05f, 0.1f), new Vector3(0.11f, 0.07f, 0.11f), s.shoes, t, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Laces", new Vector3(x, 0.087f, 0.06f), new Vector3(0.05f, 0.006f, 0.07f), s.soles, t, false);

        // Leg: a smooth thigh and shin that get narrower towards the knee and the ankle (like a real leg),
        // a round knee between them, and a slightly darker hem at the ankle
        Shapes.Part(PrimitiveType.Cylinder, "Pants Hem", new Vector3(x, 0.1f, 0f), new Vector3(0.12f, 0.015f, 0.12f), s.pants * 0.85f, t, false, ClothShine);
        SmoothMesh.Limb("Shin", t, new Vector3(x, 0.5f, 0.005f), new Vector3(x, 0.1f, 0f), 0.058f, 0.045f, s.pants, ClothShine);
        Shapes.Part(PrimitiveType.Sphere, "Knee", new Vector3(x, 0.5f, 0.005f), Vector3.one * 0.12f, s.pants, t, false, ClothShine);
        SmoothMesh.Limb("Thigh", t, new Vector3(x, 0.93f, 0f), new Vector3(x, 0.5f, 0.005f), 0.08f, 0.06f, s.pants, ClothShine);
    }

    // ================= Body =================

    // Hips, waist, chest, shoulders and neck. Returns the chest (it moves when breathing).
    static Transform BuildBody(Transform t, PersonStyle s)
    {
        // Hips (in the trouser colour): rounded, widest in the middle
        Mesh hips = SmoothMesh.Loft(new[]
        {
            new SmoothMesh.Ring(0.8f, 0.15f, 0.1f),
            new SmoothMesh.Ring(0.88f, 0.175f, 0.118f),
            new SmoothMesh.Ring(0.96f, 0.172f, 0.114f),
            new SmoothMesh.Ring(1.02f, 0.16f, 0.105f),
        });
        Shapes.MeshPart("Hips", hips, Vector3.zero, s.pants, t, ClothShine);

        // The body (in the shirt colour): a narrower waist, a fuller chest, then the shoulders sloping in to the neck
        Mesh body = SmoothMesh.Loft(new[]
        {
            new SmoothMesh.Ring(0.99f, 0.158f, 0.104f),
            new SmoothMesh.Ring(1.07f, 0.152f, 0.1f),
            new SmoothMesh.Ring(1.2f, 0.172f, 0.112f),
            new SmoothMesh.Ring(1.3f, 0.188f, 0.12f),
            new SmoothMesh.Ring(1.4f, 0.19f, 0.115f),
            new SmoothMesh.Ring(1.47f, 0.16f, 0.095f),
            new SmoothMesh.Ring(1.53f, 0.075f, 0.055f),
        });
        GameObject chest = Shapes.MeshPart("Chest", body, Vector3.zero, s.shirt, t, ClothShine);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Shoulder", new Vector3(side * 0.19f, 1.44f, 0f), Vector3.one * 0.14f, s.shirt, t, false, ClothShine);
        Shapes.Part(PrimitiveType.Cylinder, "Neck", new Vector3(0f, 1.55f, 0f), new Vector3(0.085f, 0.06f, 0.085f), s.skin, t, false, SkinShine);
        return chest.transform;
    }

    // ================= Arms and hands =================

    // One arm. side = -1 for left, +1 for right. Returns the centre of the palm.
    static Vector3 BuildArm(Transform t, PersonStyle s, float side, bool forward)
    {
        float x = side * ShoulderX;
        Color forearm = s.longSleeves ? s.shirt : s.skin;

        // Upper arm from the shoulder to the elbow, narrower towards the elbow
        Vector3 shoulder = new Vector3(x, 1.43f, 0f), elbow = new Vector3(x, ElbowY, 0f);
        if (s.longSleeves)
        {
            SmoothMesh.Limb("Upper Arm", t, shoulder, elbow, 0.056f, 0.046f, s.shirt, ClothShine);
        }
        else
        {
            // T-shirt: the sleeve ends above the elbow, the rest of the arm is skin
            Vector3 sleeveEnd = new Vector3(x, 1.2f, 0f);
            SmoothMesh.Limb("Upper Arm", t, shoulder, sleeveEnd, 0.058f, 0.052f, s.shirt, ClothShine);
            Shapes.Part(PrimitiveType.Cylinder, "Sleeve Hem", sleeveEnd, new Vector3(0.108f, 0.012f, 0.108f), s.shirt * 0.95f, t, false, ClothShine);
            SmoothMesh.Limb("Bare Upper Arm", t, sleeveEnd + Vector3.up * 0.01f, elbow, 0.045f, 0.042f, s.skin, SkinShine);
        }
        Shapes.Part(PrimitiveType.Sphere, "Elbow", new Vector3(x, ElbowY, 0f), Vector3.one * 0.092f, forearm, t, false);

        Vector3 wrist;
        Quaternion handRotation;
        if (forward)
        {
            // Forearm points forward from the elbow (like holding a cup)
            wrist = new Vector3(x, ElbowY, WristDrop);
            SmoothMesh.Limb("Forearm", t, new Vector3(x, ElbowY, 0f), wrist, 0.043f, 0.033f, forearm, s.longSleeves ? ClothShine : SkinShine);
            handRotation = Quaternion.Euler(-90f, 0f, 0f); // fingers point forward, thumb on top
        }
        else
        {
            // Forearm hangs straight down
            wrist = new Vector3(x, ElbowY - WristDrop, 0.01f);
            SmoothMesh.Limb("Forearm", t, new Vector3(x, ElbowY, 0f), wrist, 0.043f, 0.033f, forearm, s.longSleeves ? ClothShine : SkinShine);
            handRotation = Quaternion.identity; // fingers point down, thumb to the front
        }

        // Long sleeves end with a slightly darker cuff at the wrist
        if (s.longSleeves)
        {
            GameObject cuff = Shapes.Part(PrimitiveType.Cylinder, "Cuff", wrist, new Vector3(0.092f, 0.014f, 0.092f), s.shirt * 0.85f, t, false, ClothShine);
            cuff.transform.localRotation = handRotation;
        }

        BuildHand(t, s, side, wrist, handRotation);
        return wrist + handRotation * (Vector3.down * PalmOffset);
    }

    // A hand with a palm, four fingers and a thumb. Built pointing down; handRotation turns it.
    static void BuildHand(Transform t, PersonStyle s, float side, Vector3 wrist, Quaternion handRotation)
    {
        Transform hand = new GameObject("Hand").transform;
        hand.SetParent(t, false);
        hand.localPosition = wrist;
        hand.localRotation = handRotation;

        // Palm (flat oval)
        Shapes.Part(PrimitiveType.Sphere, "Palm", new Vector3(0f, -PalmOffset, 0f), new Vector3(0.04f, 0.09f, 0.08f), s.skin, hand, false, SkinShine);

        // Four fingers side by side: index (front) to little finger (back), middle one longest
        float[] fingerLengths = { 0.026f, 0.03f, 0.028f, 0.022f };
        for (int i = 0; i < fingerLengths.Length; i++)
        {
            float z = 0.027f - i * 0.018f;
            float len = fingerLengths[i];
            Shapes.Part(PrimitiveType.Capsule, "Finger", new Vector3(0f, -0.08f - len, z), new Vector3(0.018f, len, 0.018f), s.skin, hand, false, SkinShine);
        }

        // Thumb on the front edge, angled away from the palm
        Shapes.Part(PrimitiveType.Capsule, "Thumb", new Vector3(-side * 0.008f, -0.05f, 0.045f), new Vector3(0.02f, 0.024f, 0.02f), s.skin, new Vector3(-25f, 0f, 0f), hand, false, SkinShine);
    }

    // ================= Head =================

    // The head. Everything is attached to a "Head" pivot at the neck so it can turn as one piece.
    // Returns the pivot; also hands back the eyes (for blinking) and mouth (for talking).
    static Transform BuildHead(Transform t, PersonStyle s, out Transform eyes, out Transform mouth)
    {
        Transform head = new GameObject("Head").transform;
        head.SetParent(t, false);
        head.localPosition = new Vector3(0f, NeckHeight, 0f);
        head.localScale = Vector3.one * s.headSize;

        // Face shape: round head, chin/jaw, soft pink cheeks
        Shapes.Part(PrimitiveType.Sphere, "Face", new Vector3(0f, 0.12f, 0f), new Vector3(0.24f, 0.28f, 0.25f), s.skin, head, false, SkinShine);
        Shapes.Part(PrimitiveType.Sphere, "Chin", new Vector3(0f, 0.035f, 0.025f), new Vector3(0.17f, 0.12f, 0.18f), s.skin, head, false, SkinShine);
        Color cheek = Color.Lerp(s.skin, BlushColor, 0.35f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Cheek", new Vector3(side * 0.07f, 0.09f, 0.09f), new Vector3(0.06f, 0.045f, 0.03f), cheek, head, false, SkinShine);

        // Ears with a darker inner part
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Ear", new Vector3(side * 0.12f, 0.12f, 0f), new Vector3(0.04f, 0.07f, 0.035f), s.skin, head, false, SkinShine);
            Shapes.Part(PrimitiveType.Sphere, "Inner Ear", new Vector3(side * 0.137f, 0.12f, 0.003f), new Vector3(0.01f, 0.045f, 0.02f), s.skin * 0.85f, head, false);
        }

        BuildHair(head, s);
        eyes = BuildEyes(head, s);

        // Eyebrows (slightly angled)
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Eyebrow", new Vector3(side * 0.05f, 0.18f, 0.117f), new Vector3(0.05f, 0.01f, 0.01f), s.hair, new Vector3(0f, 0f, side * -8f), head, false);

        // Nose: bridge and rounded tip
        Shapes.Part(PrimitiveType.Sphere, "Nose Bridge", new Vector3(0f, 0.125f, 0.118f), new Vector3(0.022f, 0.05f, 0.03f), s.skin, head, false, SkinShine);
        Shapes.Part(PrimitiveType.Sphere, "Nose Tip", new Vector3(0f, 0.097f, 0.128f), new Vector3(0.032f, 0.028f, 0.03f), s.skin * 0.97f, head, false, SkinShine);

        // Mouth: dark inside with upper and lower lips; scaling the group opens the mouth
        mouth = new GameObject("Mouth").transform;
        mouth.SetParent(head, false);
        mouth.localPosition = new Vector3(0f, 0.06f, 0.112f);
        Shapes.Part(PrimitiveType.Cube, "Mouth Inside", Vector3.zero, new Vector3(0.045f, 0.008f, 0.008f), MouthInside, mouth, false);
        Shapes.Part(PrimitiveType.Sphere, "Upper Lip", new Vector3(0f, 0.005f, 0.002f), new Vector3(0.058f, 0.011f, 0.014f), LipColor, mouth, false, 0.45f);
        Shapes.Part(PrimitiveType.Sphere, "Lower Lip", new Vector3(0f, -0.006f, 0.001f), new Vector3(0.052f, 0.013f, 0.014f), LipColor, mouth, false, 0.45f);

        return head;
    }

    // Hair: a cap on top, the back of the head, a fringe over the forehead, and optional long hair
    static void BuildHair(Transform head, PersonStyle s)
    {
        Shapes.Part(PrimitiveType.Sphere, "Hair Top", new Vector3(0f, 0.215f, -0.01f), new Vector3(0.255f, 0.17f, 0.265f), s.hair, head, false, 0.35f);
        Shapes.Part(PrimitiveType.Sphere, "Hair Back", new Vector3(0f, 0.13f, -0.06f), new Vector3(0.245f, 0.21f, 0.15f), s.hair, head, false, 0.35f);
        Shapes.Part(PrimitiveType.Sphere, "Fringe", new Vector3(0f, 0.228f, 0.075f), new Vector3(0.2f, 0.06f, 0.09f), s.hair, new Vector3(-12f, 0f, 0f), head, false, 0.35f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Sideburn", new Vector3(side * 0.112f, 0.16f, 0.02f), new Vector3(0.03f, 0.08f, 0.06f), s.hair, head, false, 0.35f);

        if (s.longHair)
        {
            Shapes.Part(PrimitiveType.Sphere, "Long Hair", new Vector3(0f, 0.03f, -0.07f), new Vector3(0.25f, 0.3f, 0.12f), s.hair, head, false, 0.35f);
            for (int side = -1; side <= 1; side += 2)
                Shapes.Part(PrimitiveType.Sphere, "Side Hair", new Vector3(side * 0.115f, 0.08f, -0.02f), new Vector3(0.04f, 0.2f, 0.08f), s.hair, head, false, 0.35f);
            Shapes.Part(PrimitiveType.Sphere, "Hair Tie", new Vector3(0f, 0.13f, -0.135f), Vector3.one * 0.035f, new Color(0.95f, 0.3f, 0.5f), head, false, 0.5f);
            Shapes.Part(PrimitiveType.Sphere, "Ponytail", new Vector3(0f, 0.04f, -0.16f), new Vector3(0.08f, 0.2f, 0.08f), s.hair, new Vector3(15f, 0f, 0f), head, false, 0.35f);
        }
    }

    // Eyes with white, coloured iris, pupil and a tiny shine, grouped so they blink together.
    // Eyelids sit above them (not in the group, so they stay put while the eyes squash).
    static Transform BuildEyes(Transform head, PersonStyle s)
    {
        Transform eyes = new GameObject("Eyes").transform;
        eyes.SetParent(head, false);
        eyes.localPosition = new Vector3(0f, 0.14f, 0f);

        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 0.05f;
            Shapes.Part(PrimitiveType.Sphere, "Eye White", new Vector3(x, 0f, 0.11f), new Vector3(0.05f, 0.035f, 0.03f), EyeWhite, eyes, false, 0.7f);
            Shapes.Part(PrimitiveType.Sphere, "Iris", new Vector3(x, 0f, 0.122f), new Vector3(0.027f, 0.027f, 0.01f), s.eyes, eyes, false, 0.8f);
            Shapes.Part(PrimitiveType.Sphere, "Pupil", new Vector3(x, 0f, 0.127f), new Vector3(0.013f, 0.013f, 0.006f), PupilColor, eyes, false, 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Eye Shine", new Vector3(x + 0.006f, 0.006f, 0.13f), Vector3.one * 0.005f, Color.white, eyes, false, 1f);

            Shapes.Part(PrimitiveType.Sphere, "Eyelid", new Vector3(x, 0.157f, 0.108f), new Vector3(0.056f, 0.018f, 0.032f), s.skin * 0.95f, head, false, SkinShine);
        }
        return eyes;
    }
}
