using UnityEngine;

// The ways a hair cut can look at the front of the head
public enum HairCut
{
    Fringe,         // straight fringe across the forehead (the normal look)
    SidePart,       // hair swept over to one side
    MiddleParting,  // a parting in the middle, the hair falling to both sides
    Spiky,          // short spikes sticking up at the front
}

// The shape of one person's face. The numbers are "times normal": 1 = the usual face,
// 1.1 = 10% bigger or wider. Changing these is what makes two people look like different people.
public class FaceShape
{
    public float width = 1f;        // 1.1 = a rounder, wider face
    public float length = 1f;       // 1.1 = a longer face with a lower chin
    public float eyeSize = 1f;      // bigger eyes look younger and friendlier
    public float eyeGap = 1f;       // how far apart the eyes (and eyebrows) are
    public float noseSize = 1f;
    public float earSize = 1f;      // 1.2 = ears that stick out a bit
    public float browAngle = 8f;    // tilt of the eyebrows in degrees: bigger = kinder, smaller = straighter
    public float browThickness = 1f;
    public float blush = 0.35f;     // how pink the cheeks are (0 = not at all)
    public bool grin;               // a big smile that shows the teeth
    public bool eyelashes;          // little lashes at the outer corner of each eye
    public HairCut hairCut = HairCut.Fringe;
    public bool glasses;            // round glasses
    public Color glassesColor = Color.black;
}

// The faces of the four children. Every place (kitchen, garden, school, party) uses these,
// so each child always has the same face, whatever clothes they wear.
public static class Faces
{
    // Rohan: a slimmer, longer face, hair swept to the side, calm straight eyebrows
    public static FaceShape Rohan => new FaceShape
    {
        width = 0.94f, length = 1.07f, eyeSize = 0.95f, noseSize = 1.08f, browAngle = 3f,
        browThickness = 1.2f, blush = 0.2f, hairCut = HairCut.SidePart,
    };

    // Aarav: a round, cheeky face with a big grin, spiky hair, thick eyebrows and ears that stick out
    public static FaceShape Aarav => new FaceShape
    {
        width = 1.1f, length = 0.94f, eyeSize = 1.05f, eyeGap = 1.06f, noseSize = 1.12f, earSize = 1.22f,
        browAngle = -4f, browThickness = 1.7f, blush = 0.3f, grin = true, hairCut = HairCut.Spiky,
    };

    // Meera: an oval face, big bright eyes with lashes, a small nose, rosy cheeks and a straight fringe
    public static FaceShape Meera => new FaceShape
    {
        width = 0.96f, length = 1.02f, eyeSize = 1.15f, noseSize = 0.82f, browAngle = 10f,
        browThickness = 0.8f, blush = 0.5f, eyelashes = true, hairCut = HairCut.Fringe,
    };

    // Priya: a round face, a middle parting and her round berry-red glasses
    public static FaceShape Priya => new FaceShape
    {
        width = 1.05f, length = 0.97f, eyeSize = 1f, eyeGap = 0.96f, noseSize = 0.9f, browAngle = 14f,
        browThickness = 0.9f, blush = 0.4f, eyelashes = true, hairCut = HairCut.MiddleParting,
        glasses = true, glassesColor = new Color(0.72f, 0.12f, 0.3f),
    };
}
