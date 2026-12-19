using UnityEngine;

// MuseumPuzzle is the base of every "Museum Mysteries" puzzle. Like the other places, each puzzle picks its own
// four people (from the eight at the museum) and where they stand (see CastPuzzle).
// The voice and drawing helpers come from PlacePuzzle.
// The usual spots where people stand are listed here, each by something in the museum and out of the way.
public abstract class MuseumPuzzle : CastPuzzle
{
    // Unless a puzzle says otherwise, the player starts just inside the front doors, looking north at Rexy
    public override Vector3 PlayerStart => MuseumBuilder.PlayerStartSpot;
    public override float PlayerFacing => 0f;

    // ---------- Good places to stand ----------
    protected static readonly Vector3 AtDoor = new Vector3(1.6f, 0f, -8.4f);
    protected static readonly Vector3 BehindInfoDesk = new Vector3(-4.5f, 0f, -9.0f);    // Nina's place
    protected static readonly Vector3 AtInfoDesk = new Vector3(-3.0f, 0f, -7.0f);
    protected static readonly Vector3 BehindGuardDesk = new Vector3(4.5f, 0f, -9.0f);    // Mr. Das's place
    protected static readonly Vector3 AtGuardDesk = new Vector3(3.0f, 0f, -7.0f);
    protected static readonly Vector3 AtWestBench = new Vector3(-3.4f, 0f, -1.9f);
    protected static readonly Vector3 AtEastBench = new Vector3(2.6f, 0f, -1.9f);
    protected static readonly Vector3 AtDino = new Vector3(-2.4f, 0f, -0.6f);
    protected static readonly Vector3 AtDinoHead = new Vector3(4.4f, 0f, 2.6f);
    protected static readonly Vector3 AtDinoTail = new Vector3(-4.4f, 0f, 2.0f);
    protected static readonly Vector3 AtEgypt = new Vector3(-8.8f, 0f, 3.2f);
    protected static readonly Vector3 AtMummy = new Vector3(-11.8f, 0f, 5.2f);
    protected static readonly Vector3 AtCafe = new Vector3(-7.0f, 0f, -5.6f);
    protected static readonly Vector3 AtCafeCounter = new Vector3(-10.5f, 0f, -5.5f);
    protected static readonly Vector3 AtKnight = new Vector3(-2.4f, 0f, 7.6f);
    protected static readonly Vector3 AtMeteorite = new Vector3(2.0f, 0f, 7.6f);
    protected static readonly Vector3 AtJewels = new Vector3(9.6f, 0f, 6.4f);
    protected static readonly Vector3 AtGallery = new Vector3(12.3f, 0f, -2.4f);
    protected static readonly Vector3 AtSculpture = new Vector3(7.4f, 0f, -3.6f);
    protected static readonly Vector3 InTheMiddle = new Vector3(-5.8f, 0f, 0.4f);

    // Mr. Das stands behind his desk, and Nina behind hers, looking out at the hall
    protected static CastSpot DasAtDesk => new CastSpot(MuseumPeople.Das, BehindGuardDesk, new Vector3(4.5f, 0f, 0f));
    protected static CastSpot NinaAtDesk => new CastSpot(MuseumPeople.Nina, BehindInfoDesk, new Vector3(-4.5f, 0f, 0f));

    // The top of a bench's seat (a bench at "bench", plus a step along it)
    protected static Vector3 OnBench(Vector3 bench, Vector3 along) => bench + new Vector3(0f, MuseumBuilder.BenchSeatY, 0f) + along;

    // Marks on someone's right hand (chocolate, paint, glitter...): little blobs round their palm
    protected static Transform MarksOnHand(PuzzleScene scene, string name, string clueName, Color color, int seed)
    {
        Vector3 palm = RightPalm(scene, name);
        Transform clue = ClueOnPerson(scene, name, clueName, palm + new Vector3(0f, -0.02f, 0.03f), new Vector3(0.2f, 0.24f, 0.26f));
        for (int i = 0; i < 14; i++)
        {
            System.Random r = new System.Random(seed + i);
            Vector3 spot = new Vector3(((float)r.NextDouble() - 0.5f) * 0.06f, ((float)r.NextDouble() - 0.5f) * 0.12f - 0.01f, ((float)r.NextDouble() - 0.5f) * 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Blob", spot, Vector3.one * (0.022f + (i % 3) * 0.006f), color, clue, false, 0.4f);
        }
        return clue;
    }

    // Something held in someone's right hand, as a clue: returns the clue area (put the thing inside it)
    protected static Transform InHand(PuzzleScene scene, string name, string clueName)
    {
        Vector3 palm = RightPalm(scene, name);
        return ClueOnPerson(scene, name, clueName, palm + new Vector3(0f, -0.02f, 0.05f), new Vector3(0.22f, 0.26f, 0.28f));
    }

    // Marks on someone's shoes (mud, paint...): blobs on both feet. Returns the clue area.
    protected static Transform MarksOnShoes(PuzzleScene scene, string name, string clueName, Color color, int seed)
    {
        Transform clue = ClueOnPerson(scene, name, clueName, new Vector3(0f, 0.08f, 0.04f), new Vector3(0.5f, 0.3f, 0.45f));
        for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < 8; i++)
            {
                System.Random r = new System.Random(seed + i + side * 50);
                Vector3 spot = new Vector3(side * 0.1f + ((float)r.NextDouble() - 0.5f) * 0.1f, -0.05f + (float)r.NextDouble() * 0.07f, 0.02f + (float)r.NextDouble() * 0.12f);
                Shapes.Part(PrimitiveType.Sphere, "Blob", spot, new Vector3(0.05f, 0.035f, 0.05f) * (0.8f + (i % 3) * 0.2f), color, clue, false, 0.3f);
            }
        return clue;
    }

    // A clue lying flat on the floor (or on a table) at "spot": returns the clue area
    protected static Transform ClueAt(string clueName, Vector3 spot, Vector3 size)
    {
        return ClueBuilder.MakeClueArea(clueName, null, spot, size, new Vector3(0f, size.y / 2f - 0.02f, 0f));
    }

    // A paper note lying flat inside a clue area, with writing on it
    protected static void PaperNote(Transform clue, Vector3 localSpot, float yaw, Vector2 size, string text, float letterHeight)
    {
        SchoolProps.Note(clue, localSpot, yaw, size, text, letterHeight, SchoolProps.Ink);
    }
}
