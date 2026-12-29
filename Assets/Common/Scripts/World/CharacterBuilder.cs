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
    public FaceShape face = new FaceShape(); // the shape of the face and the hair cut (see Faces.cs)
    public bool hairHidden;             // true = a turban or big hat covers the hair (no hair strands are added)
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

    // Skin is only a little shiny (real skin is soft, not plastic), clothes are matte
    const float SkinShine = 0.18f;

    // Real skin lets a little light through, so it never looks grey in the shade. A soft warm glow of the skin's
    // own colour fakes that (0 = none).
    const float SkinWarmth = 0.07f;
    const float SkinColourTolerance = 0.02f;

    // Cartoon proportions: bigger, rounder eyes and a smaller nose than a real face (like animated films)
    const float CartoonEyes = 1.25f;
    const float CartoonNose = 0.85f;

    // Colours of the cartoon mouths and the sweat drop
    static readonly Color MouthLine = new Color(0.5f, 0.2f, 0.2f);
    static readonly Color Tongue = new Color(0.95f, 0.5f, 0.55f);
    static readonly Color SweatBlue = new Color(0.6f, 0.85f, 1f);

    // How see-through the rosy cheeks are, so they blend softly into the face
    const float BlushAlpha = 0.35f;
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
        WarmTheSkin(t, style.skin);

        // The talking / blinking / breathing / head-turning script
        SuspectNPC npc = root.AddComponent<SuspectNPC>();
        npc.suspectName = style.name;
        npc.skinColor = style.skin;
        npc.labelHeight = (1.85f + 0.12f * style.headSize) * style.size;
        npc.head = head;
        npc.eyes = eyes;
        npc.mouth = mouth;
        npc.chest = chest;

        // Arms that sway and gesture while talking. It sets itself up on the first frame, after the puzzle
        // has put its clues and held things on the person, so an arm with a clue or a held thing stays still.
        root.AddComponent<ArmGestures>();
        return npc;
    }

    // Give every skin-coloured part (face, neck, hands, bare arms and legs) a soft warm glow of its own colour
    static void WarmTheSkin(Transform person, Color skin)
    {
        foreach (MeshRenderer part in person.GetComponentsInChildren<MeshRenderer>())
        {
            Color c = part.sharedMaterial.color;
            if (Mathf.Abs(c.r - skin.r) < SkinColourTolerance && Mathf.Abs(c.g - skin.g) < SkinColourTolerance && Mathf.Abs(c.b - skin.b) < SkinColourTolerance)
                Shapes.Glow(part.gameObject, skin * SkinWarmth);
        }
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
    // The person's FaceShape makes the face wider or longer, the eyes bigger, the nose smaller and so on.
    static Transform BuildHead(Transform t, PersonStyle s, out Transform eyes, out Transform mouth)
    {
        FaceShape f = s.face ?? new FaceShape();
        FaceExpression expression = t.gameObject.AddComponent<FaceExpression>(); // shows how they feel (see MoodDirector)
        Transform head = new GameObject("Head").transform;
        head.SetParent(t, false);
        head.localPosition = new Vector3(0f, NeckHeight, 0f);
        head.localScale = Vector3.one * s.headSize;

        // Face shape: round head, chin/jaw (lower for a longer face), soft pink cheeks
        float w = f.width, l = f.length;
        Shapes.Part(PrimitiveType.Sphere, "Face", new Vector3(0f, 0.12f, 0f), new Vector3(0.24f * w, 0.28f * l, 0.25f), s.skin, head, false, SkinShine);
        Shapes.Part(PrimitiveType.Sphere, "Chin", new Vector3(0f, 0.035f - (l - 1f) * 0.12f, 0.025f), new Vector3(0.17f * w, 0.12f * l, 0.18f), s.skin, head, false, SkinShine);
        // A soft rosy blush on each cheek: a thin, see-through patch lying on the skin, so it blends in
        // (it sits almost flat on the face, so it never shows up as a bump)
        Color cheek = Color.Lerp(s.skin, BlushColor, Mathf.Clamp01(Mathf.Max(f.blush, 0.25f) * 1.6f));
        System.Collections.Generic.List<Material> blushes = new System.Collections.Generic.List<Material>();
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject blush = Shapes.Part(PrimitiveType.Sphere, "Cheek", new Vector3(side * 0.068f * w, 0.09f, 0.089f), new Vector3(0.055f, 0.035f, 0.022f) * w, cheek, head, false, SkinShine);
            Shapes.SeeThrough(blush, f.blush < 0.01f ? 0f : BlushAlpha); // no blush shows until they're embarrassed
            blushes.Add(Shapes.OwnMaterial(blush.GetComponent<Renderer>()));
        }
        expression.blush = blushes.ToArray();

        // Ears with a darker inner part (bigger ears stick out a little more)
        for (int side = -1; side <= 1; side += 2)
        {
            float earX = side * (0.12f * w + (f.earSize - 1f) * 0.02f);
            Shapes.Part(PrimitiveType.Sphere, "Ear", new Vector3(earX, 0.12f, 0f), new Vector3(0.04f, 0.07f, 0.035f) * f.earSize, s.skin, head, false, SkinShine);
            Shapes.Part(PrimitiveType.Sphere, "Inner Ear", new Vector3(earX + side * 0.017f * f.earSize, 0.12f, 0.003f), new Vector3(0.01f, 0.045f, 0.02f) * f.earSize, s.skin * 0.85f, head, false);
        }

        BuildHair(head, s, f);
        eyes = BuildEyes(head, s, f, expression);
        BuildEyebrows(head, s, f, expression);

        // A cartoon drop of sweat on the forehead (only shown when they are worried or scared)
        GameObject sweat = Shapes.Part(PrimitiveType.Sphere, "Sweat Water Drop", new Vector3(0.09f * w, 0.21f, 0.085f), new Vector3(0.022f, 0.032f, 0.014f), SweatBlue, new Vector3(0f, 0f, -15f), head, false, 0.95f);
        Shapes.Glow(sweat, SweatBlue * 0.25f);
        sweat.SetActive(false);
        expression.sweatDrop = sweat;

        // Nose: bridge and rounded tip (small, like a cartoon nose)
        float n = f.noseSize * CartoonNose;
        Shapes.Part(PrimitiveType.Sphere, "Nose Bridge", new Vector3(0f, 0.125f, 0.118f), new Vector3(0.022f * n, 0.05f, 0.03f * n), s.skin, head, false, SkinShine);
        Shapes.Part(PrimitiveType.Sphere, "Nose Tip", new Vector3(0f, 0.097f, 0.124f + 0.004f * n), new Vector3(0.032f, 0.028f, 0.03f) * n, s.skin * 0.97f, head, false, SkinShine);
        // The soft wings at each side of the nose, and two little nostrils underneath
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Nose Wing", new Vector3(side * 0.016f * n, 0.092f, 0.118f + 0.004f * n), new Vector3(0.02f, 0.017f, 0.02f) * n, s.skin * 0.96f, head, false, SkinShine);
            Shapes.Part(PrimitiveType.Sphere, "Nose Hole", new Vector3(side * 0.008f * n, 0.085f - 0.004f * (n - 1f), 0.122f + 0.004f * n), new Vector3(0.008f, 0.004f, 0.006f) * n, s.skin * 0.45f, head, false);
        }

        mouth = BuildMouth(head, f, expression);
        if (f.glasses) BuildGlasses(head, f);
        return head;
    }

    // Thick, gently curved cartoon eyebrows. Each one is an "Eyebrow" group (SuspectNPC lifts it while talking)
    // with a "Brow Shape" inside (FaceExpression tilts it for each mood), made of three soft pieces in an arch.
    static void BuildEyebrows(Transform head, PersonStyle s, FaceShape f, FaceExpression expression)
    {
        Transform[] shapes = new Transform[2];
        float[] sides = { -1f, 1f };
        for (int i = 0; i < 2; i++)
        {
            float side = sides[i];
            Transform brow = new GameObject("Eyebrow").transform;
            brow.SetParent(head, false);
            brow.localPosition = new Vector3(side * 0.053f * f.eyeGap, 0.187f, 0.117f);
            Transform shape = new GameObject("Brow Shape").transform;
            shape.SetParent(brow, false);
            float thick = 0.012f * f.browThickness;
            for (int piece = -1; piece <= 1; piece++)
            {
                float x = piece * 0.019f;
                float arch = piece == 0 ? 0.004f : 0f; // the middle is a little higher: a soft arch
                Shapes.Part(PrimitiveType.Capsule, "Eyebrow Arc", new Vector3(x, arch, piece == 0 ? 0.002f : 0f), new Vector3(thick, 0.014f, thick * 0.8f), s.hair * 0.8f, new Vector3(0f, 0f, 90f - piece * 14f), shape, false, 0.3f);
            }
            shapes[i] = shape;
        }
        expression.browShapes = shapes;
        expression.browSides = sides;
        expression.browAngle = f.browAngle;
    }

    // The mouth: a group holding one cartoon mouth for every feeling (FaceExpression shows one at a time).
    // Scaling the group up and down opens the mouth while they talk (SuspectNPC).
    static Transform BuildMouth(Transform head, FaceShape f, FaceExpression expression)
    {
        Transform mouth = new GameObject("Mouth").transform;
        mouth.SetParent(head, false);
        mouth.localPosition = new Vector3(0f, 0.06f, 0.112f);
        GameObject[] shapes = new GameObject[6];

        // A big open smile: dark inside, a row of top teeth, a pink tongue and the corners turned up
        Transform big = MouthShapeGroup(mouth, "Mouth Big Smile");
        Shapes.Part(PrimitiveType.Sphere, "Mouth Inside", new Vector3(0f, -0.004f, 0f), new Vector3(0.05f, 0.026f, 0.01f), MouthInside, big, false);
        Shapes.Part(PrimitiveType.Cube, "Teeth", new Vector3(0f, 0.004f, 0.004f), new Vector3(0.042f, 0.008f, 0.004f), EyeWhite, big, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Mouth Tongue", new Vector3(0f, -0.011f, 0.003f), new Vector3(0.024f, 0.01f, 0.006f), Tongue, big, false, 0.5f);
        MouthArc(big, "Lip Line", 0.056f, 0.005f, 0.003f, LipColor, 0.008f);
        shapes[(int)FaceExpression.MouthShape.BigSmile] = big.gameObject;

        // A small, closed friendly smile
        Transform smile = MouthShapeGroup(mouth, "Mouth Smile");
        MouthArc(smile, "Lip Line", 0.044f, 0.007f, 0.0045f, MouthLine, 0f);
        Shapes.Part(PrimitiveType.Sphere, "Lower Lip", new Vector3(0f, -0.006f, -0.002f), new Vector3(0.022f, 0.007f, 0.008f), LipColor, smile, false, 0.45f);
        shapes[(int)FaceExpression.MouthShape.Smile] = smile.gameObject;

        // A cheeky smile: lopsided, one corner higher than the other
        Transform cheeky = MouthShapeGroup(mouth, "Mouth Cheeky");
        cheeky.localRotation = Quaternion.Euler(0f, 0f, 9f);
        cheeky.localPosition = new Vector3(0.004f, 0f, 0f);
        MouthArc(cheeky, "Lip Line", 0.04f, 0.006f, 0.0045f, MouthLine, 0f);
        shapes[(int)FaceExpression.MouthShape.CheekySmile] = cheeky.gameObject;

        // A frown: the corners turned down
        Transform frown = MouthShapeGroup(mouth, "Mouth Frown");
        MouthArc(frown, "Lip Line", 0.04f, -0.007f, 0.0045f, MouthLine, 0f);
        shapes[(int)FaceExpression.MouthShape.Frown] = frown.gameObject;

        // A wobbly, worried mouth: a little zig-zag
        Transform wobbly = MouthShapeGroup(mouth, "Mouth Wobbly");
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Lip Line", new Vector3(-0.015f + i * 0.01f, 0f, 0.003f), new Vector3(0.012f, 0.004f, 0.004f), MouthLine, new Vector3(0f, 0f, i % 2 == 0 ? 30f : -30f), wobbly, false);
        shapes[(int)FaceExpression.MouthShape.Wobbly] = wobbly.gameObject;

        // An "O" of surprise or fright
        Transform oh = MouthShapeGroup(mouth, "Mouth Oh");
        Shapes.Part(PrimitiveType.Sphere, "Lip Ring", new Vector3(0f, -0.003f, 0f), new Vector3(0.026f, 0.03f, 0.01f), LipColor, oh, false, 0.45f);
        Shapes.Part(PrimitiveType.Sphere, "Mouth Inside", new Vector3(0f, -0.003f, 0.003f), new Vector3(0.018f, 0.022f, 0.008f), MouthInside, oh, false);
        shapes[(int)FaceExpression.MouthShape.Oh] = oh.gameObject;

        foreach (GameObject shape in shapes) shape.SetActive(false);
        shapes[(int)FaceExpression.MouthShape.BigSmile].SetActive(true);
        expression.mouths = shapes;
        return mouth;
    }

    // An empty group for one mouth shape
    static Transform MouthShapeGroup(Transform mouth, string name)
    {
        Transform group = new GameObject(name).transform;
        group.SetParent(mouth, false);
        return group;
    }

    // A curved line of lip: a smile when "curve" is positive (the ends higher), a frown when it is negative.
    // lift raises the whole line (used for the top lip over an open mouth).
    static void MouthArc(Transform parent, string name, float width, float curve, float thickness, Color color, float lift)
    {
        const int Pieces = 5;
        float half = width / 2f;
        for (int i = 0; i < Pieces; i++)
        {
            float x0 = -half + i * width / Pieces, x1 = x0 + width / Pieces;
            float y0 = curve * (x0 / half) * (x0 / half) + lift, y1 = curve * (x1 / half) * (x1 / half) + lift;
            float angle = Mathf.Atan2(y1 - y0, x1 - x0) * Mathf.Rad2Deg;
            float length = Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) * 1.15f;
            Shapes.Part(PrimitiveType.Cube, name, new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, 0.004f), new Vector3(length, thickness, 0.005f), color, new Vector3(0f, 0f, angle), parent, false, 0.4f);
        }
    }

    // Round glasses: a ring of short pieces around each eye, a bridge over the nose and arms to the ears
    static void BuildGlasses(Transform head, FaceShape f)
    {
        const int RimPieces = 14;          // more pieces = a smoother circle
        const float RimRadius = 0.037f;
        const float FrontZ = 0.139f;       // just in front of the eyes
        float eyeX = 0.053f * f.eyeGap;
        float eyeY = 0.14f;
        float pieceLength = 2f * Mathf.PI * RimRadius / RimPieces * 1.15f; // a little overlap, so there are no gaps

        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < RimPieces; i++)
            {
                float angle = i * 360f / RimPieces;
                float a = angle * Mathf.Deg2Rad;
                Vector3 spot = new Vector3(side * eyeX + Mathf.Cos(a) * RimRadius, eyeY + Mathf.Sin(a) * RimRadius, FrontZ);
                Shapes.Part(PrimitiveType.Cube, "Glasses Rim", spot, new Vector3(0.006f, pieceLength, 0.005f), f.glassesColor, new Vector3(0f, 0f, angle), head, false, 0.7f);
            }
            float earX = side * 0.122f * f.width;
            Shapes.Part(PrimitiveType.Cube, "Glasses Arm", new Vector3((side * (eyeX + RimRadius) + earX) / 2f, eyeY + 0.005f, 0.07f), new Vector3(0.005f, 0.006f, 0.15f), f.glassesColor, head, false, 0.7f);
        }
        Shapes.Part(PrimitiveType.Cube, "Glasses Bridge", new Vector3(0f, eyeY + 0.008f, FrontZ + 0.002f), new Vector3(2f * (eyeX - RimRadius) + 0.006f, 0.006f, 0.005f), f.glassesColor, head, false, 0.7f);
    }

    // Hair: a cap on top, the back of the head, the front of the hair cut, and optional long hair
    static void BuildHair(Transform head, PersonStyle s, FaceShape f)
    {
        float w = f.width;
        Shapes.Part(PrimitiveType.Sphere, "Hair Top", new Vector3(0f, 0.215f, -0.01f), new Vector3(0.255f * w, 0.17f, 0.265f), s.hair, head, false, 0.35f);
        Shapes.Part(PrimitiveType.Sphere, "Hair Back", new Vector3(0f, 0.13f, -0.06f), new Vector3(0.245f * w, 0.21f, 0.15f), s.hair, head, false, 0.35f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Sideburn", new Vector3(side * 0.112f * w, 0.16f, 0.02f), new Vector3(0.03f, 0.08f, 0.06f), s.hair, head, false, 0.35f);
        BuildHairFront(head, s, f);
        if (!s.hairHidden) AddHairClumps(head, s, f);

        if (s.longHair)
        {
            Shapes.Part(PrimitiveType.Sphere, "Long Hair", new Vector3(0f, 0.03f, -0.07f), new Vector3(0.25f * w, 0.3f, 0.12f), s.hair, head, false, 0.35f);
            for (int side = -1; side <= 1; side += 2)
                Shapes.Part(PrimitiveType.Sphere, "Side Hair", new Vector3(side * 0.115f * w, 0.08f, -0.02f), new Vector3(0.04f, 0.2f, 0.08f), s.hair, head, false, 0.35f);
            Shapes.Part(PrimitiveType.Sphere, "Hair Tie", new Vector3(0f, 0.13f, -0.135f), Vector3.one * 0.035f, new Color(0.95f, 0.3f, 0.5f), head, false, 0.5f);
            Shapes.Part(PrimitiveType.Sphere, "Ponytail", new Vector3(0f, 0.04f, -0.16f), new Vector3(0.08f, 0.2f, 0.08f), s.hair, new Vector3(15f, 0f, 0f), head, false, 0.35f);
            // A few wide, flat locks lying down the long hair (each a little different), and a soft tip on the ponytail
            System.Random r = HairRandom(s);
            for (int i = 0; i < 3; i++)
            {
                float x = -0.065f + i * 0.065f + Rand(r, -0.012f, 0.012f);
                Vector3 spot = new Vector3(x, 0.0f + Rand(r, -0.02f, 0.03f), -0.122f + Mathf.Abs(x) * 0.15f);
                Quaternion lie = Quaternion.LookRotation(Quaternion.Euler(0f, 0f, Rand(r, -12f, 12f)) * Vector3.down, Vector3.back);
                GameObject lockPart = Shapes.Part(PrimitiveType.Sphere, "Hair Lock", spot, new Vector3(Rand(r, 0.085f, 0.11f), 0.03f, Rand(r, 0.2f, 0.25f)), HairShade(s.hair, i), head, false, 0.4f);
                lockPart.transform.localRotation = lie;
            }
            Shapes.Part(PrimitiveType.Sphere, "Ponytail Tip", new Vector3(0f, -0.09f, -0.2f), new Vector3(0.06f, 0.09f, 0.06f), s.hair, new Vector3(25f, 0f, 0f), head, false, 0.4f);
        }
    }

    // A slightly lighter or darker shade of the hair, so the strands don't all look the same (real hair has many shades)
    static Color HairShade(Color hair, int i)
    {
        float[] shades = { 1f, 0.93f, 1.07f, 0.96f, 1.04f }; // gentle differences, so it doesn't look striped
        Color c = hair * shades[i % shades.Length] + new Color(0.012f, 0.01f, 0.008f) * (i % 2);
        c.a = 1f;
        return c;
    }

    // Random numbers for one person's hair: always the same for the same person (so their hair never changes),
    // but different from everyone else's
    static System.Random HairRandom(PersonStyle s)
    {
        int seed = 17;
        foreach (char c in s.name) seed = seed * 31 + c;
        return new System.Random(seed);
    }

    static float Rand(System.Random r, float min, float max) => min + (float)r.NextDouble() * (max - min);

    // Soft locks of hair lying over the top, sides and back of the head. Each lock is a wide, flat oval half-sunk
    // into the hair, pointing the way hair falls (down from the crown), with its own size, a little sideways sweep
    // and a slightly different shade - placed at random (but always the same for the same person), so the hair
    // looks natural instead of striped. Nothing is added over the forehead (the fringe is there) or the face.
    static void AddHairClumps(Transform head, PersonStyle s, FaceShape f)
    {
        const int Locks = 16;
        Vector3 centre = new Vector3(0f, 0.215f, -0.01f);                 // the middle of the "Hair Top" shape
        Vector3 radius = new Vector3(0.1275f * f.width, 0.085f, 0.1325f); // and its size
        System.Random r = HairRandom(s);
        float sweep = f.hairCut == HairCut.SidePart ? 18f : 0f;          // a side parting sweeps all the hair one way
        bool spiky = f.hairCut == HairCut.Spiky;

        for (int i = 0; i < Locks; i++)
        {
            float down = Rand(r, 12f, 92f) * Mathf.Deg2Rad;                 // from the crown down to just above the ears
            float around = Rand(r, 0f, Mathf.PI * 2f);                      // 0 = the front of the head
            if (Mathf.Cos(around) > 0.3f && down > 0.55f) continue;        // leave the forehead and face clear
            if (down > 1.35f && Mathf.Abs(Mathf.Sin(around)) > 0.85f) continue; // and the ears

            Vector3 onSurface = new Vector3(Mathf.Sin(around) * Mathf.Sin(down), Mathf.Cos(down), Mathf.Cos(around) * Mathf.Sin(down));
            Vector3 normal = Vector3.Scale(onSurface, new Vector3(1f / radius.x, 1f / radius.y, 1f / radius.z)).normalized;
            Vector3 spot = centre + Vector3.Scale(onSurface, radius) * 0.985f; // mostly sunk in: only a soft bump shows
            Vector3 hangs = Vector3.Scale(new Vector3(Mathf.Sin(around) * Mathf.Cos(down), -Mathf.Sin(down), Mathf.Cos(around) * Mathf.Cos(down)), radius).normalized;
            hangs = Quaternion.AngleAxis(Rand(r, -22f, 22f) + sweep, normal) * hangs; // each lock swept a little sideways

            float size = Rand(r, 0.8f, 1.2f);
            Vector3 scale = spiky ? new Vector3(0.07f, 0.045f, 0.09f) * size : new Vector3(0.09f, 0.03f, 0.14f) * size; // wide, thin and long
            bool shiny = down < 0.7f && i % 3 == 0;                         // the light catches the top of the hair
            Color shade = shiny ? HairShade(s.hair, 2) * 1.05f + new Color(0.012f, 0.012f, 0.012f) : HairShade(s.hair, i);
            shade.a = 1f;
            GameObject lockPart = Shapes.Part(PrimitiveType.Sphere, "Hair Lock", spot, scale, shade, head, false, shiny ? 0.5f : 0.35f);
            lockPart.transform.localRotation = Quaternion.LookRotation(hangs, normal); // long side along the fall of the hair, flat on the head
        }

        // Three or four soft locks over the fringe, of different sizes, falling over the forehead
        if (spiky) return;
        float side = f.hairCut == HairCut.SidePart ? 1f : 0f;
        float[] lockX = { -0.07f, -0.022f, 0.025f, 0.068f };
        for (int i = 0; i < lockX.Length; i++)
        {
            float x = lockX[i] + Rand(r, -0.008f, 0.008f);
            float parting = f.hairCut == HairCut.MiddleParting ? Mathf.Sign(x) : 0f;
            Vector3 spot = new Vector3(x, 0.232f - Mathf.Abs(x) * 0.2f, 0.098f - x * x * 3f);
            Vector3 falls = Quaternion.Euler(0f, 0f, -x * 180f - side * 25f - parting * 20f + Rand(r, -8f, 8f)) * new Vector3(0f, -0.85f, 0.5f);
            Vector3 outward = new Vector3(x * 2f, 0.4f, 0.9f).normalized;
            GameObject lockPart = Shapes.Part(PrimitiveType.Sphere, "Fringe Lock", spot, new Vector3(Rand(r, 0.055f, 0.07f), 0.026f, Rand(r, 0.07f, 0.09f)), HairShade(s.hair, i), head, false, 0.4f);
            lockPart.transform.localRotation = Quaternion.LookRotation(falls, outward);
        }
    }

    // The front of the hair, over the forehead: this is what makes each hair cut look different
    static void BuildHairFront(Transform head, PersonStyle s, FaceShape f)
    {
        switch (f.hairCut)
        {
            case HairCut.SidePart:
                // Swept over from a parting on the left, so the right side of the forehead shows
                Shapes.Part(PrimitiveType.Sphere, "Fringe", new Vector3(-0.025f, 0.236f, 0.07f), new Vector3(0.2f, 0.055f, 0.09f), s.hair, new Vector3(-14f, 0f, -10f), head, false, 0.35f);
                Shapes.Part(PrimitiveType.Sphere, "Hair Swoop", new Vector3(0.035f, 0.26f, 0.065f), new Vector3(0.13f, 0.05f, 0.08f), s.hair, new Vector3(-20f, 0f, 14f), head, false, 0.35f);
                Shapes.Part(PrimitiveType.Cube, "Hair Parting", new Vector3(-0.045f, 0.292f, 0.015f), new Vector3(0.006f, 0.004f, 0.09f), s.hair * 0.6f, head, false);
                break;

            case HairCut.MiddleParting:
                // Two halves falling away from a parting in the middle
                for (int side = -1; side <= 1; side += 2)
                    Shapes.Part(PrimitiveType.Sphere, "Fringe", new Vector3(side * 0.055f, 0.225f, 0.07f), new Vector3(0.12f, 0.05f, 0.09f), s.hair, new Vector3(-12f, 0f, side * 22f), head, false, 0.35f);
                Shapes.Part(PrimitiveType.Cube, "Hair Parting", new Vector3(0f, 0.293f, 0.02f), new Vector3(0.007f, 0.004f, 0.1f), s.skin * 0.95f, head, false);
                break;

            case HairCut.Spiky:
                // Short spikes standing up along the front of the hair line
                for (int i = 0; i < 5; i++)
                {
                    float x = -0.08f + i * 0.04f;
                    Shapes.Part(PrimitiveType.Capsule, "Hair Spike", new Vector3(x, 0.265f, 0.085f - Mathf.Abs(x) * 0.25f), new Vector3(0.035f, 0.035f, 0.035f), s.hair, new Vector3(-35f, 0f, -x * 250f), head, false, 0.35f);
                }
                break;

            default:
                // A straight fringe across the forehead
                Shapes.Part(PrimitiveType.Sphere, "Fringe", new Vector3(0f, 0.228f, 0.075f), new Vector3(0.2f, 0.06f, 0.09f), s.hair, new Vector3(-12f, 0f, 0f), head, false, 0.35f);
                break;
        }
    }

    // Eyes with white, coloured iris, pupil and a tiny shine, grouped so they blink together.
    // Eyelids sit above them (not in the group, so they stay put while the eyes squash).
    static Transform BuildEyes(Transform head, PersonStyle s, FaceShape f, FaceExpression expression)
    {
        float e = f.eyeSize * CartoonEyes;
        System.Collections.Generic.List<Transform> upper = new System.Collections.Generic.List<Transform>();
        System.Collections.Generic.List<Transform> lower = new System.Collections.Generic.List<Transform>();
        System.Collections.Generic.List<Transform> pupils = new System.Collections.Generic.List<Transform>();
        Transform eyes = new GameObject("Eyes").transform;
        eyes.SetParent(head, false);
        eyes.localPosition = new Vector3(0f, 0.14f, 0f);

        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 0.053f * f.eyeGap;
            Shapes.Part(PrimitiveType.Sphere, "Eye White", new Vector3(x, 0f, 0.11f), new Vector3(0.05f * e, 0.035f * e, 0.03f), EyeWhite, eyes, false, 0.7f);
            // The iris: a darker ring round the edge and a lighter middle, like a real eye
            Shapes.Part(PrimitiveType.Sphere, "Iris Ring", new Vector3(x, 0f, 0.1215f), new Vector3(0.029f * e, 0.029f * e, 0.01f), s.eyes * 0.55f, eyes, false, 0.8f);
            Shapes.Part(PrimitiveType.Sphere, "Iris", new Vector3(x, 0f, 0.1225f), new Vector3(0.025f * e, 0.025f * e, 0.01f), s.eyes, eyes, false, 0.8f);
            Shapes.Part(PrimitiveType.Sphere, "Iris Light", new Vector3(x, -0.003f * e, 0.1245f), new Vector3(0.016f * e, 0.012f * e, 0.006f), Color.Lerp(s.eyes, Color.white, 0.25f), eyes, false, 0.8f);
            pupils.Add(Shapes.Part(PrimitiveType.Sphere, "Pupil", new Vector3(x, 0f, 0.127f), new Vector3(0.013f * e, 0.013f * e, 0.006f), PupilColor, eyes, false, 0.9f).transform);
            // Two sparkles of light: a big one up at the top and a tiny one at the bottom (it makes eyes look alive)
            GameObject sparkle = Shapes.Part(PrimitiveType.Sphere, "Eye Shine", new Vector3(x + 0.006f * e, 0.007f * e, 0.1305f), Vector3.one * 0.0065f * e, Color.white, eyes, false, 1f);
            Shapes.Glow(sparkle, Color.white * 0.5f);
            Shapes.Part(PrimitiveType.Sphere, "Eye Shine", new Vector3(x - 0.005f * e, -0.006f * e, 0.1305f), Vector3.one * 0.003f * e, Color.white, eyes, false, 1f);
            // A thin dark line of lashes along the top of the eye (thicker for people with eyelashes)
            float lashLine = f.eyelashes ? 0.0055f : 0.0035f;
            for (int part = -1; part <= 1; part++)
                Shapes.Part(PrimitiveType.Cube, "Eye Lash Line", new Vector3(x + part * 0.015f * e, (0.0165f - Mathf.Abs(part) * 0.004f) * e, 0.1215f - Mathf.Abs(part) * 0.002f), new Vector3(0.018f * e, lashLine, 0.003f), s.hair * 0.4f, new Vector3(0f, 0f, part * -16f), eyes, false);

            // Lashes: three tiny dark strokes at the outer corner (they blink with the eye)
            if (f.eyelashes)
                for (int i = 0; i < 3; i++)
                    Shapes.Part(PrimitiveType.Cube, "Eye Lash", new Vector3(x + side * (0.012f + i * 0.007f) * e, 0.017f * e - i * 0.002f, 0.122f), new Vector3(0.003f, 0.011f, 0.002f), s.hair * 0.5f, new Vector3(0f, 0f, side * -(25f + i * 15f)), eyes, false);

            upper.Add(Shapes.Part(PrimitiveType.Sphere, "Eyelid", new Vector3(x, 0.14f + 0.017f * e, 0.108f), new Vector3(0.056f * e, 0.018f, 0.032f), s.skin * 0.95f, head, false, SkinShine).transform);
            // A soft lower lid under the eye, and gentle shading in the hollow between the eye and the eyebrow
            lower.Add(Shapes.Part(PrimitiveType.Sphere, "Lower Eyelid", new Vector3(x, 0.14f - 0.019f * e, 0.106f), new Vector3(0.05f * e, 0.012f, 0.028f), s.skin * 0.96f, head, false, SkinShine).transform);
            Shapes.Part(PrimitiveType.Sphere, "Eye Socket Face", new Vector3(x, 0.168f, 0.1f), new Vector3(0.062f * e, 0.022f, 0.03f), s.skin * 0.9f, head, false, SkinShine);
        }
        expression.upperLids = upper.ToArray();
        expression.lowerLids = lower.ToArray();
        expression.pupils = pupils.ToArray();
        return eyes;
    }
}
