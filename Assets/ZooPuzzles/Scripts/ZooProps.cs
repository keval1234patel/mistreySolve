using System.Collections.Generic;
using UnityEngine;

// ZooProps builds the friendly zoo animals and a few zoo things, all from simple round shapes:
//   Elephant, Giraffe, Lion (lying down or sitting), Monkey, Penguin, Parrot and Duck,
//   plus a fence post, a round tree, a flower bed and a feed bucket.
// size 1 = a real-sized animal; a small size (for example 0.12) makes a toy (the gift shop sells them).
// Every part is only for looks (no colliders): the enclosure fences keep the player out.
// Some parts sit in their own little group (a "pivot"), so ZooMotion can move them: the elephant's trunk,
// the giraffe's neck, the lion's tail and the monkey's arm.
public static class ZooProps
{
    // ---------- Colours ----------
    public static readonly Color ElephantGrey = new Color(0.58f, 0.58f, 0.62f);
    public static readonly Color GiraffeYellow = new Color(0.96f, 0.78f, 0.36f);
    public static readonly Color GiraffeBrown = new Color(0.6f, 0.36f, 0.16f);
    public static readonly Color LionGold = new Color(0.88f, 0.65f, 0.32f);
    public static readonly Color ManeBrown = new Color(0.58f, 0.32f, 0.12f);
    public static readonly Color MonkeyBrown = new Color(0.48f, 0.32f, 0.2f);
    public static readonly Color MonkeyFace = new Color(0.93f, 0.8f, 0.64f);
    public static readonly Color PenguinBlack = new Color(0.08f, 0.09f, 0.12f);
    public static readonly Color BeakOrange = new Color(1f, 0.6f, 0.1f);
    static readonly Color Black = new Color(0.04f, 0.04f, 0.05f);
    static readonly Color Ivory = new Color(0.97f, 0.95f, 0.88f);
    static readonly Color Pink = new Color(0.95f, 0.6f, 0.62f);
    public static readonly Color Wood = new Color(0.55f, 0.37f, 0.2f);
    public static readonly Color LeafGreen = new Color(0.3f, 0.6f, 0.25f);

    // A new empty group for one animal, standing at "position" and turned to "yaw"
    static Transform Group(string name, Transform parent, Vector3 position, float yaw, float size)
    {
        Transform t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = position;
        t.localRotation = Quaternion.Euler(0f, yaw, 0f);
        t.localScale = Vector3.one * size;
        return t;
    }

    // Two round eyes with a white shine, "gap" apart, looking forward (+z)
    static void Eyes(Transform parent, Vector3 centre, float gap, float size)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Eye", centre + new Vector3(side * gap / 2f, 0f, 0f), Vector3.one * size, Black, parent, false, 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Eye Shine", centre + new Vector3(side * gap / 2f + size * 0.15f, size * 0.2f, size * 0.4f), Vector3.one * size * 0.35f, Color.white, parent, false, 0.9f);
        }
    }

    // ================= Elephant =================

    // A big, friendly grey elephant: round body, four thick legs, huge flappy ears, white tusks and a long trunk
    // that curls at the end. The trunk is in its own group ("Elephant Trunk") so ZooMotion can swing it.
    // About 2.7 m tall at size 1; Ellie the baby elephant is size 0.55.
    public static Transform Elephant(Transform parent, Vector3 position, float yaw, float size, out Transform trunk)
    {
        Transform e = Group("Elephant", parent, position, yaw, size);
        Color skin = ElephantGrey;
        Color dark = skin * 0.85f;
        Shapes.Part(PrimitiveType.Sphere, "Elephant Body", new Vector3(0f, 1.65f, 0f), new Vector3(1.55f, 1.45f, 2.3f), skin, e, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            for (int end = -1; end <= 1; end += 2)
            {
                Shapes.Part(PrimitiveType.Cylinder, "Elephant Leg", new Vector3(side * 0.45f, 0.55f, end * 0.68f), new Vector3(0.46f, 0.55f, 0.46f), skin, e, false, 0.1f);
                for (int toe = -1; toe <= 1; toe++)
                    Shapes.Part(PrimitiveType.Sphere, "Toenail", new Vector3(side * 0.45f + toe * 0.12f, 0.06f, end * 0.68f + 0.2f), new Vector3(0.1f, 0.08f, 0.06f), Ivory, e, false, 0.6f);
            }
        Shapes.Part(PrimitiveType.Capsule, "Elephant Tail", new Vector3(0f, 1.5f, -1.15f), new Vector3(0.06f, 0.3f, 0.06f), dark, new Vector3(-20f, 0f, 0f), e, false, 0.1f);

        // The head, the big ears, the eyes and the tusks
        Shapes.Part(PrimitiveType.Sphere, "Elephant Head", new Vector3(0f, 2.05f, 1.25f), new Vector3(1.0f, 1.0f, 0.95f), skin, e, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Elephant Ear", new Vector3(side * 0.62f, 2.05f, 1.05f), new Vector3(0.12f, 1.0f, 0.85f), dark, new Vector3(0f, side * 25f, 0f), e, false, 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Ear Inside", new Vector3(side * 0.6f, 2.05f, 1.1f), new Vector3(0.1f, 0.75f, 0.6f), Pink * 0.9f, new Vector3(0f, side * 25f, 0f), e, false, 0.1f);
            Shapes.Part(PrimitiveType.Capsule, "Tusk", new Vector3(side * 0.22f, 1.68f, 1.62f), new Vector3(0.08f, 0.22f, 0.08f), Ivory, new Vector3(60f, 0f, 0f), e, false, 0.6f);
        }
        Eyes(e, new Vector3(0f, 2.22f, 1.67f), 0.5f, 0.09f);

        // The trunk: four pieces getting thinner, hanging down and curling forward at the end
        trunk = new GameObject("Elephant Trunk").transform;
        trunk.SetParent(e, false);
        trunk.localPosition = new Vector3(0f, 1.9f, 1.65f);
        Vector3 at = Vector3.zero;
        float[] tilt = { 10f, 0f, -15f, -45f };
        for (int i = 0; i < 4; i++)
        {
            float length = 0.32f;
            float radius = 0.26f - i * 0.04f;
            Quaternion turn = Quaternion.Euler(tilt[i], 0f, 0f);
            Vector3 down = turn * Vector3.down;
            Shapes.Part(PrimitiveType.Cylinder, "Trunk Piece", at + down * length / 2f, new Vector3(radius, length / 2f + 0.03f, radius), skin, turn.eulerAngles, trunk, false, 0.1f);
            at += down * length;
        }
        Shapes.Part(PrimitiveType.Cylinder, "Trunk Tip", at, new Vector3(0.12f, 0.02f, 0.12f), dark, new Vector3(-45f, 0f, 0f), trunk, false, 0.1f);
        return e;
    }

    // ================= Giraffe =================

    // A tall giraffe: yellow with brown patches, four long legs, a long neck, little horns and big ears.
    // The neck and head are in their own group ("Giraffe Neck") so ZooMotion can let it sway and nibble.
    // About 4.3 m tall at size 1.
    public static Transform Giraffe(Transform parent, Vector3 position, float yaw, float size, out Transform neck)
    {
        Transform g = Group("Giraffe", parent, position, yaw, size);
        Color coat = GiraffeYellow, patch = GiraffeBrown;
        for (int side = -1; side <= 1; side += 2)
            for (int end = -1; end <= 1; end += 2)
            {
                Shapes.Part(PrimitiveType.Cylinder, "Giraffe Leg", new Vector3(side * 0.22f, 0.85f, end * 0.45f), new Vector3(0.13f, 0.85f, 0.13f), coat, g, false, 0.1f);
                Shapes.Part(PrimitiveType.Cylinder, "Giraffe Hoof", new Vector3(side * 0.22f, 0.05f, end * 0.45f), new Vector3(0.15f, 0.05f, 0.15f), patch * 0.6f, g, false, 0.3f);
            }
        Shapes.Part(PrimitiveType.Sphere, "Giraffe Body", new Vector3(0f, 1.9f, 0f), new Vector3(0.75f, 0.8f, 1.35f), coat, g, false, 0.1f);
        Vector3[] bodyPatches = { new Vector3(0.36f, 2.0f, 0.2f), new Vector3(0.35f, 1.8f, -0.3f), new Vector3(-0.36f, 1.95f, 0.1f), new Vector3(-0.34f, 1.85f, -0.35f), new Vector3(0f, 2.28f, -0.15f), new Vector3(0.2f, 2.22f, 0.35f), new Vector3(-0.22f, 2.2f, -0.45f) };
        foreach (Vector3 p in bodyPatches)
            Shapes.Part(PrimitiveType.Sphere, "Giraffe Patch", p, new Vector3(0.18f, 0.16f, 0.2f), patch, g, false, 0.1f);
        Shapes.Part(PrimitiveType.Capsule, "Giraffe Tail", new Vector3(0f, 1.75f, -0.72f), new Vector3(0.04f, 0.3f, 0.04f), coat, new Vector3(-15f, 0f, 0f), g, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Tail Tuft", new Vector3(0f, 1.45f, -0.8f), new Vector3(0.07f, 0.12f, 0.07f), Black, g, false, 0.1f);

        // The long neck (tilted forward a little) with its brown mane, then the head
        neck = new GameObject("Giraffe Neck").transform;
        neck.SetParent(g, false);
        neck.localPosition = new Vector3(0f, 2.1f, 0.5f);
        neck.localRotation = Quaternion.Euler(20f, 0f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Giraffe Neck Part", new Vector3(0f, 0.85f, 0f), new Vector3(0.24f, 0.9f, 0.24f), coat, neck, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Giraffe Mane", new Vector3(0f, 0.85f, -0.12f), new Vector3(0.05f, 1.6f, 0.06f), patch, neck, false, 0.1f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Giraffe Patch", new Vector3(i % 2 == 0 ? 0.1f : -0.1f, 0.35f + i * 0.38f, 0.04f), new Vector3(0.1f, 0.14f, 0.12f), patch, neck, false, 0.1f);

        Transform head = new GameObject("Giraffe Head").transform;
        head.SetParent(neck, false);
        head.localPosition = new Vector3(0f, 1.8f, 0f);
        head.localRotation = Quaternion.Euler(-20f, 0f, 0f); // level again, after the neck's tilt
        Shapes.Part(PrimitiveType.Capsule, "Giraffe Face", new Vector3(0f, 0f, 0.16f), new Vector3(0.24f, 0.28f, 0.24f), coat, new Vector3(80f, 0f, 0f), head, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Giraffe Muzzle", new Vector3(0f, -0.04f, 0.4f), new Vector3(0.2f, 0.17f, 0.17f), coat * 0.9f, head, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Nostril", new Vector3(side * 0.05f, 0f, 0.48f), Vector3.one * 0.025f, Black, head, false, 0.4f);
            Shapes.Part(PrimitiveType.Cylinder, "Ossicone", new Vector3(side * 0.06f, 0.2f, 0.02f), new Vector3(0.04f, 0.08f, 0.04f), coat, head, false, 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Ossicone Tip", new Vector3(side * 0.06f, 0.29f, 0.02f), Vector3.one * 0.06f, patch * 0.7f, head, false, 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Giraffe Ear", new Vector3(side * 0.16f, 0.12f, 0f), new Vector3(0.12f, 0.05f, 0.06f), coat, new Vector3(0f, 0f, side * -20f), head, false, 0.1f);
        }
        Eyes(head, new Vector3(0f, 0.08f, 0.2f), 0.22f, 0.06f);
        return g;
    }

    // ================= Lion =================

    // A lion: golden fur, a big brown mane (if "mane" is true - a lioness has none), a long tail with a dark tuft.
    // lying = true: lying down with his front paws stretched out (on a rock, having a nap in the sun);
    // lying = false: sitting up, looking proud. The tail is in its own group ("Lion Tail") so ZooMotion can flick it.
    public static Transform Lion(Transform parent, Vector3 position, float yaw, float size, bool mane, bool lying, out Transform tail)
    {
        Transform l = Group(mane ? "Lion" : "Lioness", parent, position, yaw, size);
        Color fur = LionGold, light = Color.Lerp(LionGold, Color.white, 0.45f);
        Vector3 headSpot;
        if (lying)
        {
            Shapes.Part(PrimitiveType.Capsule, "Lion Body", new Vector3(0f, 0.38f, -0.1f), new Vector3(0.62f, 0.7f, 0.55f), fur, new Vector3(90f, 0f, 0f), l, false, 0.1f);
            for (int side = -1; side <= 1; side += 2)
            {
                Shapes.Part(PrimitiveType.Capsule, "Front Leg", new Vector3(side * 0.2f, 0.12f, 0.62f), new Vector3(0.16f, 0.25f, 0.16f), fur, new Vector3(90f, 0f, 0f), l, false, 0.1f);
                Shapes.Part(PrimitiveType.Sphere, "Paw", new Vector3(side * 0.2f, 0.09f, 0.85f), new Vector3(0.18f, 0.12f, 0.18f), light, l, false, 0.1f);
                Shapes.Part(PrimitiveType.Sphere, "Back Leg", new Vector3(side * 0.28f, 0.25f, -0.6f), new Vector3(0.22f, 0.36f, 0.45f), fur, l, false, 0.1f);
            }
            headSpot = new Vector3(0f, 0.68f, 0.55f);
        }
        else
        {
            Shapes.Part(PrimitiveType.Sphere, "Lion Body", new Vector3(0f, 0.55f, -0.15f), new Vector3(0.58f, 0.85f, 0.7f), fur, new Vector3(-20f, 0f, 0f), l, false, 0.1f);
            for (int side = -1; side <= 1; side += 2)
            {
                Shapes.Part(PrimitiveType.Cylinder, "Front Leg", new Vector3(side * 0.16f, 0.3f, 0.2f), new Vector3(0.14f, 0.3f, 0.14f), fur, l, false, 0.1f);
                Shapes.Part(PrimitiveType.Sphere, "Paw", new Vector3(side * 0.16f, 0.05f, 0.27f), new Vector3(0.16f, 0.1f, 0.2f), light, l, false, 0.1f);
                Shapes.Part(PrimitiveType.Sphere, "Back Leg", new Vector3(side * 0.27f, 0.25f, -0.3f), new Vector3(0.22f, 0.4f, 0.5f), fur, l, false, 0.1f);
            }
            headSpot = new Vector3(0f, 1.05f, 0.18f);
        }

        // The head: the mane round it, the face, a pale muzzle, a dark nose, ears and eyes
        if (mane)
        {
            Shapes.Part(PrimitiveType.Sphere, "Lion Mane", headSpot + new Vector3(0f, 0.02f, -0.06f), new Vector3(0.7f, 0.7f, 0.5f), ManeBrown, l, false, 0.05f);
            for (int i = 0; i < 10; i++) // shaggy tufts round the edge
            {
                float a = i * Mathf.PI * 2f / 10f;
                Shapes.Part(PrimitiveType.Sphere, "Mane Tuft", headSpot + new Vector3(Mathf.Cos(a) * 0.33f, Mathf.Sin(a) * 0.33f, -0.08f), Vector3.one * 0.2f, ManeBrown * 0.9f, l, false, 0.05f);
            }
        }
        Shapes.Part(PrimitiveType.Sphere, "Lion Head", headSpot + new Vector3(0f, 0f, 0.1f), new Vector3(0.42f, 0.42f, 0.4f), fur, l, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Lion Muzzle", headSpot + new Vector3(0f, -0.08f, 0.28f), new Vector3(0.22f, 0.16f, 0.14f), light, l, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Lion Nose", headSpot + new Vector3(0f, -0.02f, 0.35f), new Vector3(0.08f, 0.05f, 0.04f), new Color(0.35f, 0.2f, 0.15f), l, false, 0.5f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Lion Ear", headSpot + new Vector3(side * 0.16f, 0.18f, 0.06f), new Vector3(0.1f, 0.1f, 0.05f), fur, l, false, 0.1f);
        Eyes(l, headSpot + new Vector3(0f, 0.07f, 0.28f), 0.16f, 0.05f);

        // The tail, swinging from its root
        tail = new GameObject("Lion Tail").transform;
        tail.SetParent(l, false);
        tail.localPosition = lying ? new Vector3(0.1f, 0.3f, -0.85f) : new Vector3(0.1f, 0.1f, -0.6f);
        tail.localRotation = Quaternion.Euler(0f, 30f, 0f);
        Shapes.Part(PrimitiveType.Capsule, "Tail Part", new Vector3(0f, 0.03f, -0.35f), new Vector3(0.06f, 0.36f, 0.06f), fur, new Vector3(90f, 0f, 0f), tail, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Tail Tuft", new Vector3(0f, 0.03f, -0.72f), new Vector3(0.11f, 0.11f, 0.16f), ManeBrown * 0.7f, tail, false, 0.05f);
        return l;
    }

    // ================= Monkey =================

    // A small, cheeky brown monkey sitting down: a round body, a pale face, big ears, long arms and a curly tail.
    // Its right arm is in its own group ("Monkey Arm") so ZooMotion can make it wave or scratch.
    // About 0.6 m tall at size 1.
    public static Transform Monkey(Transform parent, Vector3 position, float yaw, float size, out Transform arm)
    {
        Transform m = Group("Monkey", parent, position, yaw, size);
        Color fur = MonkeyBrown, face = MonkeyFace;
        Shapes.Part(PrimitiveType.Sphere, "Monkey Body", new Vector3(0f, 0.2f, 0f), new Vector3(0.27f, 0.32f, 0.24f), fur, m, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Monkey Tummy", new Vector3(0f, 0.19f, 0.08f), new Vector3(0.17f, 0.22f, 0.1f), face, m, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Monkey Head", new Vector3(0f, 0.46f, 0.02f), Vector3.one * 0.22f, fur, m, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Monkey Face", new Vector3(0f, 0.45f, 0.1f), new Vector3(0.16f, 0.15f, 0.08f), face, m, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Monkey Mouth", new Vector3(0f, 0.41f, 0.13f), new Vector3(0.1f, 0.06f, 0.05f), face * 0.95f, m, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Monkey Smile", new Vector3(0f, 0.395f, 0.153f), new Vector3(0.05f, 0.01f, 0.01f), Black, m, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Monkey Ear", new Vector3(side * 0.12f, 0.47f, 0.01f), new Vector3(0.07f, 0.08f, 0.04f), face, m, false, 0.05f);
            Shapes.Part(PrimitiveType.Capsule, "Monkey Leg", new Vector3(side * 0.08f, 0.06f, 0.1f), new Vector3(0.07f, 0.09f, 0.07f), fur, new Vector3(80f, 0f, 0f), m, false, 0.05f);
            Shapes.Part(PrimitiveType.Sphere, "Monkey Foot", new Vector3(side * 0.08f, 0.04f, 0.19f), new Vector3(0.06f, 0.04f, 0.07f), face, m, false, 0.05f);
        }
        Eyes(m, new Vector3(0f, 0.48f, 0.13f), 0.06f, 0.03f);
        Shapes.Part(PrimitiveType.Capsule, "Monkey Arm", new Vector3(-0.13f, 0.2f, 0.06f), new Vector3(0.06f, 0.12f, 0.06f), fur, new Vector3(-30f, 0f, 20f), m, false, 0.05f);

        arm = new GameObject("Monkey Arm").transform;
        arm.SetParent(m, false);
        arm.localPosition = new Vector3(0.13f, 0.3f, 0.02f);
        Shapes.Part(PrimitiveType.Capsule, "Monkey Arm Part", new Vector3(0f, -0.1f, 0.03f), new Vector3(0.06f, 0.12f, 0.06f), fur, new Vector3(-20f, 0f, -15f), arm, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Monkey Hand", new Vector3(0.03f, -0.2f, 0.07f), Vector3.one * 0.06f, face, arm, false, 0.05f);

        // A long tail curling up behind
        for (int i = 0; i < 6; i++)
        {
            float a = i * 0.55f;
            Shapes.Part(PrimitiveType.Sphere, "Monkey Tail", new Vector3(0.05f + Mathf.Sin(a) * 0.06f, 0.05f + i * 0.06f, -0.14f - Mathf.Cos(a) * 0.05f), Vector3.one * 0.045f, fur, m, false, 0.05f);
        }
        return m;
    }

    // ================= Penguin =================

    // A little penguin standing up: black back, white tummy, an orange beak and feet, and two flippers.
    // About 0.75 m tall at size 1.
    public static Transform Penguin(Transform parent, Vector3 position, float yaw, float size)
    {
        Transform p = Group("Penguin", parent, position, yaw, size);
        Shapes.Part(PrimitiveType.Sphere, "Penguin Body", new Vector3(0f, 0.32f, 0f), new Vector3(0.34f, 0.55f, 0.3f), PenguinBlack, p, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Penguin Tummy", new Vector3(0f, 0.3f, 0.07f), new Vector3(0.26f, 0.46f, 0.2f), Color.white, p, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Penguin Head", new Vector3(0f, 0.64f, 0.01f), Vector3.one * 0.22f, PenguinBlack, p, false, 0.5f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Penguin Cheek", new Vector3(side * 0.06f, 0.65f, 0.08f), new Vector3(0.07f, 0.08f, 0.04f), Color.white, p, false, 0.3f);
            Shapes.Part(PrimitiveType.Capsule, "Penguin Flipper", new Vector3(side * 0.17f, 0.34f, 0f), new Vector3(0.05f, 0.16f, 0.1f), PenguinBlack, new Vector3(0f, 0f, side * 18f), p, false, 0.5f);
            Shapes.Part(PrimitiveType.Sphere, "Penguin Foot", new Vector3(side * 0.07f, 0.02f, 0.07f), new Vector3(0.09f, 0.03f, 0.13f), BeakOrange, p, false, 0.3f);
        }
        Eyes(p, new Vector3(0f, 0.68f, 0.1f), 0.08f, 0.03f);
        Shapes.Part(PrimitiveType.Capsule, "Penguin Beak", new Vector3(0f, 0.62f, 0.13f), new Vector3(0.04f, 0.05f, 0.04f), BeakOrange, new Vector3(90f, 0f, 0f), p, false, 0.4f);
        return p;
    }

    // ================= Parrot =================

    // A bright parrot sitting on a perch: a round body, a curved yellow beak, a long tail and coloured wings.
    // About 0.45 m long at size 1.
    public static Transform Parrot(Transform parent, Vector3 position, float yaw, float size, Color body, Color wing)
    {
        Transform b = Group("Parrot", parent, position, yaw, size);
        Shapes.Part(PrimitiveType.Sphere, "Parrot Body", new Vector3(0f, 0.12f, 0f), new Vector3(0.14f, 0.22f, 0.14f), body, new Vector3(-15f, 0f, 0f), b, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Parrot Head", new Vector3(0f, 0.27f, 0.03f), Vector3.one * 0.12f, body, b, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Parrot Face", new Vector3(0f, 0.27f, 0.07f), new Vector3(0.08f, 0.07f, 0.05f), Color.white, b, false, 0.3f);
        Shapes.Part(PrimitiveType.Capsule, "Parrot Beak", new Vector3(0f, 0.25f, 0.1f), new Vector3(0.035f, 0.04f, 0.035f), new Color(0.95f, 0.8f, 0.2f), new Vector3(120f, 0f, 0f), b, false, 0.5f);
        Eyes(b, new Vector3(0f, 0.29f, 0.085f), 0.06f, 0.022f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Parrot Wing", new Vector3(side * 0.065f, 0.12f, -0.02f), new Vector3(0.04f, 0.17f, 0.11f), wing, new Vector3(-15f, 0f, 0f), b, false, 0.4f);
            Shapes.Part(PrimitiveType.Sphere, "Parrot Foot", new Vector3(side * 0.03f, 0.0f, 0.02f), new Vector3(0.03f, 0.02f, 0.04f), new Color(0.4f, 0.4f, 0.42f), b, false, 0.3f);
        }
        Shapes.Part(PrimitiveType.Cube, "Parrot Tail", new Vector3(0f, -0.06f, -0.08f), new Vector3(0.06f, 0.2f, 0.015f), wing, new Vector3(-25f, 0f, 0f), b, false, 0.4f);
        return b;
    }

    // ================= Duck =================

    // A little duck floating on the pond (white with a yellow beak, or brown with a green head)
    public static Transform Duck(Transform parent, Vector3 position, float yaw, bool white)
    {
        Transform d = Group("Duck", parent, position, yaw, 1f);
        Color body = white ? Color.white : new Color(0.55f, 0.42f, 0.3f);
        Color head = white ? Color.white : new Color(0.1f, 0.45f, 0.25f);
        Shapes.Part(PrimitiveType.Sphere, "Duck Body", new Vector3(0f, 0.06f, 0f), new Vector3(0.2f, 0.14f, 0.3f), body, d, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Duck Tail", new Vector3(0f, 0.11f, -0.14f), new Vector3(0.08f, 0.08f, 0.08f), body, d, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Duck Head", new Vector3(0f, 0.2f, 0.1f), Vector3.one * 0.12f, head, d, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Duck Beak", new Vector3(0f, 0.19f, 0.17f), new Vector3(0.06f, 0.025f, 0.07f), BeakOrange, d, false, 0.4f);
        Eyes(d, new Vector3(0f, 0.22f, 0.15f), 0.07f, 0.02f);
        return d;
    }

    // ================= Zoo things =================

    // A round, leafy tree. height = how tall (metres). farAway = a simpler one, for outside the fence
    public static Transform Tree(Transform parent, Vector3 position, float height, int seed, bool farAway = false)
    {
        System.Random r = new System.Random(seed);
        Transform t = new GameObject("Tree").transform;
        t.SetParent(parent, false);
        t.localPosition = position;
        float trunkHeight = height * 0.45f;
        Color bark = new Color(0.45f, 0.33f, 0.22f);
        // The solid trunk (you can't walk through it) is hidden inside the natural one
        Shapes.Part(PrimitiveType.Cylinder, "Tree Trunk", new Vector3(0f, trunkHeight / 2f, 0f), new Vector3(0.28f, trunkHeight / 2f, 0.28f), bark, t, true, 0.1f).GetComponent<Renderer>().enabled = false;
        Color leaf = Color.Lerp(new Color(0.2f, 0.45f, 0.17f), new Color(0.36f, 0.56f, 0.2f), (float)r.NextDouble());
        float crown = height * 0.55f, turn = (float)r.NextDouble() * 360f;
        PlacePlants.BuildTrunk(t, Vector3.zero, trunkHeight * 1.45f, 0.75f, bark, turn);
        if (farAway)
        {
            PlacePlants.BuildFarCrown(t, new Vector3(0f, trunkHeight + crown * 0.46f, 0f), new Vector3(1.3f, 1.12f, 1.3f) * crown, leaf, turn);
            return t;
        }
        const int Balls = 11;
        for (int i = 0; i < Balls; i++)
        {
            float up = Mathf.Lerp(0.8f, 0.24f, i / (Balls - 1f));                           // from the top of the crown to the bottom
            float outward = 0.31f * Mathf.Sqrt(1f - Mathf.Pow((up - 0.35f) / 0.5f, 2f));    // widest just below the middle
            Vector3 spot = PlantSculpture.Direction(turn + i * 137.5f) * crown * outward + Vector3.up * (trunkHeight + crown * up);
            Color shade = leaf * (0.85f + (float)r.NextDouble() * 0.3f);
            GardenPlants.BuildLeafyBall("Tree Leaves", GardenPlants.TreeBall, t, spot, new Vector3(1f, 0.85f, 1f) * crown * (0.46f + (float)r.NextDouble() * 0.1f), shade, i * 75f);
        }
        return t;
    }

    // A flat-topped acacia tree (giraffes love its leaves): a thin trunk and a wide, flat green top
    public static void AcaciaTree(Transform parent, Vector3 position, float height)
    {
        Vector3[] tops = new Vector3[3];
        for (int i = 0; i < tops.Length; i++) tops[i] = new Vector3(-0.8f + i * 0.8f, height + 0.15f, (i - 1) * 0.3f);
        PlacePlants.BuildAcacia(parent, position, tops, new Vector3(1.8f, 0.5f, 1.5f), new Color(0.45f, 0.34f, 0.23f), new Color(0.36f, 0.52f, 0.2f));
    }

    // A bed of bright flowers growing in soil, along a line from a to b
    public static void FlowerBed(Transform parent, Vector3 a, Vector3 b, int seed)
    {
        System.Random r = new System.Random(seed);
        Color[] petals = { new Color(1f, 0.35f, 0.4f), new Color(1f, 0.85f, 0.2f), new Color(0.95f, 0.55f, 0.9f), Color.white, new Color(1f, 0.55f, 0.15f) };
        Vector3 along = b - a;
        float length = along.magnitude;
        float yaw = Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg;
        Shapes.Part(PrimitiveType.Cube, "Flower Bed Soil", (a + b) / 2f + new Vector3(0f, 0.06f, 0f), new Vector3(0.7f, 0.12f, length), new Color(0.38f, 0.26f, 0.16f), new Vector3(0f, yaw, 0f), parent, false, 0.05f);
        int count = Mathf.Max(3, (int)(length * 6f));
        Vector3 side = Vector3.Cross(Vector3.up, along.normalized);
        List<Vector3> spots = new List<Vector3>();
        List<Color> colors = new List<Color>();
        for (int i = 0; i < count; i++)
        {
            spots.Add(a + along * ((i + 0.5f) / count) + side * (((float)r.NextDouble() - 0.5f) * 0.45f) + Vector3.up * 0.11f);
            colors.Add(petals[r.Next(petals.Length)]);
        }
        PlacePlants.BuildBedFlowers(parent, spots, colors, 0.19f, 0.066f, seed);
    }

    // A round metal feed bucket with a handle. "fill" = what is in it (bananas, fish...), built by the caller
    // on top of the bucket at local y 0.28. Returns the bucket.
    public static Transform Bucket(Transform parent, Vector3 position, Color colour, string name)
    {
        Transform b = new GameObject(name).transform;
        b.SetParent(parent, false);
        b.localPosition = position;
        Shapes.Part(PrimitiveType.Cylinder, "Bucket", new Vector3(0f, 0.14f, 0f), new Vector3(0.3f, 0.14f, 0.3f), colour, b, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Bucket Rim", new Vector3(0f, 0.28f, 0f), new Vector3(0.32f, 0.01f, 0.32f), colour * 0.8f, b, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Bucket Handle", new Vector3(0f, 0.38f, 0f), new Vector3(0.3f, 0.015f, 0.015f), new Color(0.6f, 0.6f, 0.62f), b, false, 0.8f);
        return b;
    }

    // A bunch of yellow bananas (local to parent)
    public static void Bananas(Transform parent, Vector3 position, int count)
    {
        for (int i = 0; i < count; i++)
            Shapes.Part(PrimitiveType.Capsule, "Banana", position + new Vector3((i - (count - 1) / 2f) * 0.035f, 0.02f, 0f), new Vector3(0.035f, 0.08f, 0.035f), new Color(1f, 0.88f, 0.25f), new Vector3(70f, 0f, (i - (count - 1) / 2f) * 12f), parent, false, 0.4f);
    }

    // A shiny fish lying on its side, like fish in a keeper's bucket (local to parent): a slim body with a
    // dark blue-grey back and a pale belly, a forked tail, a fin on its back, a gill line and an eye.
    // "tilt" leans it a little, so fish piled together don't all lie the same way.
    public static void Fish(Transform parent, Vector3 position, float yaw, float tilt = 0f)
    {
        Transform fish = new GameObject("Fish").transform;
        fish.SetParent(parent, false);
        fish.localPosition = position;
        // In the fish's own space +z is the head, +y its back; turning it 90 degrees lays it on its side
        fish.localRotation = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(tilt, 0f, 90f);

        Color silver = new Color(0.72f, 0.78f, 0.84f);
        Color back = new Color(0.28f, 0.4f, 0.55f);
        Color belly = new Color(0.93f, 0.94f, 0.95f);
        Color fin = new Color(0.45f, 0.55f, 0.66f);

        Shapes.Part(PrimitiveType.Sphere, "Fish Body", Vector3.zero, new Vector3(0.042f, 0.062f, 0.17f), silver, fish, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Fish Back", new Vector3(0f, 0.014f, -0.005f), new Vector3(0.036f, 0.036f, 0.15f), back, fish, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Fish Belly", new Vector3(0f, -0.014f, 0.005f), new Vector3(0.038f, 0.034f, 0.13f), belly, fish, false, 0.9f);
        // The narrow part before the tail, and the forked tail
        Shapes.Part(PrimitiveType.Sphere, "Fish Tail Stem", new Vector3(0f, 0f, -0.085f), new Vector3(0.022f, 0.026f, 0.04f), silver, fish, false, 0.9f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Fish Tail", new Vector3(0f, side * 0.017f, -0.115f), new Vector3(0.006f, 0.045f, 0.028f), fin, new Vector3(side * -40f, 0f, 0f), fish, false, 0.6f);
        // The fin on its back, sloping towards the tail, and a little fin under its tummy
        Shapes.Part(PrimitiveType.Cube, "Fish Back Fin", new Vector3(0f, 0.034f, -0.01f), new Vector3(0.005f, 0.028f, 0.04f), fin, new Vector3(-30f, 0f, 0f), fish, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Fish Belly Fin", new Vector3(0f, -0.03f, -0.035f), new Vector3(0.005f, 0.016f, 0.025f), fin, new Vector3(30f, 0f, 0f), fish, false, 0.6f);
        // Both sides of the head: the gill line and a big round eye
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Fish Gill", new Vector3(side * 0.019f, 0f, 0.042f), new Vector3(0.003f, 0.038f, 0.004f), back, new Vector3(-15f, 0f, 0f), fish, false, 0.5f);
            Shapes.Part(PrimitiveType.Sphere, "Fish Eye", new Vector3(side * 0.018f, 0.008f, 0.063f), new Vector3(0.008f, 0.016f, 0.016f), Color.white, fish, false, 0.8f);
            Shapes.Part(PrimitiveType.Sphere, "Fish Pupil", new Vector3(side * 0.022f, 0.008f, 0.065f), new Vector3(0.004f, 0.009f, 0.009f), Black, fish, false, 0.9f);
        }
        // A small open mouth at the front
        Shapes.Part(PrimitiveType.Sphere, "Fish Mouth", new Vector3(0f, -0.004f, 0.085f), new Vector3(0.012f, 0.008f, 0.006f), new Color(0.35f, 0.3f, 0.32f), fish, false, 0.5f);
    }

    // A banana peel lying on its side after someone ate the banana (local to parent): the stem and the closed
    // neck, with 3 or 4 soft strips flopped open. Each strip is yellow underneath, shows the pale inside on top,
    // bends a little as it goes and ends in a brown tip. The yaw also picks the small differences, so peels
    // lying side by side do not look the same.
    public static void BananaPeel(Transform parent, Vector3 position, float yaw)
    {
        System.Random r = new System.Random((int)(yaw * 7f) + 11);
        float Wobble(float amount) { return ((float)r.NextDouble() * 2f - 1f) * amount; }

        Color yellow = Color.Lerp(new Color(0.97f, 0.82f, 0.26f), new Color(0.86f, 0.68f, 0.24f), (float)r.NextDouble() * 0.6f);
        Color inside = new Color(0.97f, 0.93f, 0.76f);
        Color brown = new Color(0.42f, 0.28f, 0.12f);
        Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
        Vector3 At(Vector3 local) { return position + turn * local; }

        // One flat, rounded piece of peel from a to b (a capsule squashed flat), turned to lie along the line
        void Piece(string name, Vector3 a, Vector3 b, float width, float thickness, Color colour)
        {
            Vector3 along = (b - a);
            Quaternion lie = Quaternion.LookRotation(turn * along.normalized) * Quaternion.Euler(90f, 0f, 0f);
            Shapes.Part(PrimitiveType.Capsule, name, At((a + b) / 2f), new Vector3(width, along.magnitude / 2f + width * 0.3f, thickness),
                        colour, lie.eulerAngles, parent, false, 0.35f);
        }

        // The neck: the closed part of the peel near the stem, lying on its side and a little raised
        Vector3 neckStart = new Vector3(0f, 0.016f, 0.005f), neckEnd = new Vector3(0f, 0.02f, 0.07f);
        Piece("Peel Neck", neckStart, neckEnd, 0.034f, 0.03f, yellow);
        Shapes.Part(PrimitiveType.Sphere, "Peel Spot", At(new Vector3(0.012f, 0.03f, 0.035f)), new Vector3(0.012f, 0.006f, 0.01f), brown, parent, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Peel Spot", At(new Vector3(-0.008f, 0.033f, 0.055f)), new Vector3(0.008f, 0.005f, 0.008f), brown, parent, false, 0.2f);

        // The stem, bent up a little, with its dark end
        Vector3 stemEnd = new Vector3(0f, 0.03f, 0.105f);
        Piece("Peel Stem", neckEnd, stemEnd, 0.012f, 0.012f, new Color(0.5f, 0.42f, 0.2f));
        Shapes.Part(PrimitiveType.Sphere, "Peel Stem End", At(stemEnd), Vector3.one * 0.012f, new Color(0.2f, 0.14f, 0.07f), parent, false, 0.2f);

        // The strips, fanned out away from the stem. Each one has two parts, so it can bend as it flops down.
        int strips = r.Next(3, 5);
        for (int i = 0; i < strips; i++)
        {
            float angle = Mathf.Lerp(-55f, 55f, strips == 1 ? 0.5f : i / (float)(strips - 1)) + Wobble(10f);
            float bend = Wobble(22f);
            float length = 0.055f + (float)r.NextDouble() * 0.02f;
            Vector3 dir1 = Quaternion.Euler(0f, angle, 0f) * Vector3.back;
            Vector3 dir2 = Quaternion.Euler(0f, angle + bend, 0f) * Vector3.back;
            Vector3 start = new Vector3(0f, 0.014f, 0f);
            Vector3 middle = start + dir1 * length + new Vector3(0f, -0.007f, 0f);
            Vector3 end = middle + dir2 * (length * 0.9f) + new Vector3(0f, -0.003f, 0f);

            // Yellow outside underneath, the pale inside showing on top (a little narrower, so the yellow edge shows)
            Piece("Peel Strip", start, middle, 0.03f, 0.006f, yellow);
            Piece("Peel Strip", middle, end, 0.027f, 0.006f, yellow);
            Piece("Peel Inside", start + Vector3.up * 0.0035f, middle + Vector3.up * 0.0035f, 0.022f, 0.004f, inside);
            Piece("Peel Inside", middle + Vector3.up * 0.0035f, end + Vector3.up * 0.0035f, 0.019f, 0.004f, inside);
            Shapes.Part(PrimitiveType.Sphere, "Peel Tip", At(end + dir2 * 0.012f), new Vector3(0.016f, 0.006f, 0.012f), brown, parent, false, 0.2f);
        }
    }
}
