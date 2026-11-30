using UnityEngine;

// PlacePuzzle is the base of every puzzle that happens in a bigger place (the garden, the school...).
// It adds small helpers so each puzzle file stays short: giving suspects their lines and voices, and
// drawing simple shapes like lines on the ground (chalk, tracks) or tubes between two points (a hose).
public abstract class PlacePuzzle : Puzzle
{
    // The puzzle's folder inside its category's Resources folder, e.g. "TrampledTulips/"
    protected abstract string VoiceFolder { get; }

    // Load one of this puzzle's voice clips, e.g. Voice("rohan")
    protected AudioClip Voice(string fileName) => Voices.Load(VoiceFolder + fileName);

    // Give a suspect their line and its recorded voice (the file name is the suspect's name in lowercase)
    protected void Say(SuspectNPC suspect, string fileName, string line)
    {
        PeopleBuilder.SetupSuspect(suspect, Voice(fileName), line);
    }

    // "Ask again": after the player finds this clue, the suspect says a new line (with its own voice file)
    protected void SayAgain(SuspectNPC suspect, ClueObject afterClue, string fileName, string line)
    {
        suspect.AddSecondLine(afterClue, line, Voice(fileName));
    }

    // A thin flat strip lying from a to b, like a chalk line or a wheel track. width = how wide, height = how thick.
    protected static void Strip(Transform parent, Vector3 a, Vector3 b, float width, float height, Color color, float shine = 0.05f)
    {
        Vector3 along = b - a;
        if (along.sqrMagnitude < 0.000001f) return; // nothing to draw
        Shapes.Part(PrimitiveType.Cube, "Strip", (a + b) / 2f, new Vector3(width, height, along.magnitude), color,
            Quaternion.LookRotation(along).eulerAngles, parent, false, shine);
    }

    // A round tube from a to b, like a piece of hose
    protected static void Tube(Transform parent, Vector3 a, Vector3 b, float radius, Color color, float shine = 0.4f)
    {
        Vector3 along = b - a;
        if (along.sqrMagnitude < 0.000001f) return;
        Shapes.Part(PrimitiveType.Cylinder, "Tube", (a + b) / 2f, new Vector3(radius * 2f, along.magnitude / 2f, radius * 2f), color,
            Quaternion.FromToRotation(Vector3.up, along).eulerAngles, parent, false, shine);
        Shapes.Part(PrimitiveType.Sphere, "Tube Joint", b, Vector3.one * radius * 2f, color, parent, false, shine); // smooth bend
    }

    // A ring of short strips lying flat on the ground (a chalk circle, a mark in the soil)
    protected static void GroundCircle(Transform parent, Vector3 centre, float radius, float width, Color color, int segments = 14)
    {
        for (int i = 0; i < segments; i++)
        {
            float a1 = i * Mathf.PI * 2f / segments, a2 = (i + 1) * Mathf.PI * 2f / segments;
            Vector3 p1 = centre + new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * radius;
            Vector3 p2 = centre + new Vector3(Mathf.Cos(a2), 0f, Mathf.Sin(a2)) * radius;
            Strip(parent, p1, p2, width, 0.002f, color);
        }
    }

    // Blobs of something (mud, juice, chalk dust) scattered round a spot. Used for stains on people.
    protected static void Blobs(Transform parent, Vector3 centre, Vector3 spread, int count, float size, Color color, float shine, int seed)
    {
        System.Random random = new System.Random(seed); // same pattern every time
        for (int i = 0; i < count; i++)
        {
            Vector3 offset = new Vector3(
                ((float)random.NextDouble() - 0.5f) * spread.x,
                ((float)random.NextDouble() - 0.5f) * spread.y,
                ((float)random.NextDouble() - 0.5f) * spread.z);
            float s = size * (0.7f + 0.6f * (float)random.NextDouble());
            Shapes.Part(PrimitiveType.Sphere, "Blob", centre + offset, new Vector3(s, s * 0.7f, s), color, parent, false, shine);
        }
    }
}
