using UnityEngine;

// ZooPuzzle is the base of every "Zoo Day Mysteries" puzzle. Like the other places, each puzzle picks its own
// four people (from the eight at the zoo) and where they stand (see CastPuzzle).
// The voice and drawing helpers come from PlacePuzzle.
// The usual spots where people stand are listed here, each by something in the zoo and out of the way.
public abstract class ZooPuzzle : CastPuzzle
{
    // Unless a puzzle says otherwise, the player starts just inside the gate, looking north up the main path
    public override Vector3 PlayerStart => ZooBuilder.PlayerStartSpot;
    public override float PlayerFacing => 0f;

    // ---------- Good places to stand ----------
    protected static readonly Vector3 AtGate = new Vector3(2.2f, 0f, -12.2f);
    protected static readonly Vector3 BehindShopCounter = new Vector3(-5.7f, 0f, -11.5f);   // Mr. Gupta's place
    protected static readonly Vector3 AtGiftShop = new Vector3(-3.4f, 0f, -10.4f);
    protected static readonly Vector3 AtKiosk = new Vector3(3.5f, 0f, -10.9f);
    protected static readonly Vector3 AtStatue = new Vector3(-2.3f, 0f, -5.2f);
    protected static readonly Vector3 AtMapBoard = new Vector3(2.3f, 0f, -5.4f);
    protected static readonly Vector3 AtPicnic = new Vector3(10.0f, 0f, -10.0f);
    protected static readonly Vector3 AtMonkeys = new Vector3(-6.6f, 0f, -2.2f);
    protected static readonly Vector3 AtPenguins = new Vector3(6.6f, 0f, -2.2f);
    protected static readonly Vector3 AtParrots = new Vector3(-14.2f, 0f, 3.2f);
    protected static readonly Vector3 AtKeeperHut = new Vector3(-5.4f, 0f, 3.0f);
    protected static readonly Vector3 AtFountain = new Vector3(-1.9f, 0f, 3.4f);
    protected static readonly Vector3 AtFountainEast = new Vector3(1.9f, 0f, 7.6f);
    protected static readonly Vector3 AtDuckPond = new Vector3(7.0f, 0f, 2.0f);
    protected static readonly Vector3 AtPhotoBoard = new Vector3(12.4f, 0f, 3.9f);
    protected static readonly Vector3 AtElephants = new Vector3(-8.5f, 0f, 10.6f);
    protected static readonly Vector3 AtGiraffes = new Vector3(-1.0f, 0f, 11.0f);
    protected static readonly Vector3 AtLions = new Vector3(11.5f, 0f, 10.6f);
    protected static readonly Vector3 InTheMiddle = new Vector3(-0.9f, 0f, 1.6f);

    // Mr. Gupta stands behind his counter, looking out at the path
    protected static CastSpot GuptaInShop => new CastSpot(ZooPeople.Gupta, BehindShopCounter, new Vector3(0f, 0f, -11.5f));

    // Marks on someone's right hand (crumbs, chalk, ice cream...): little blobs round their palm
    protected static Transform MarksOnHand(PuzzleScene scene, string name, string clueName, Color color, int seed)
    {
        Vector3 palm = RightPalm(scene, name);
        Transform clue = ClueOnPerson(scene, name, clueName, palm + new Vector3(0f, -0.02f, 0.03f), new Vector3(0.2f, 0.24f, 0.26f));
        for (int i = 0; i < 14; i++)
        {
            System.Random r = new System.Random(seed + i);
            Vector3 spot = new Vector3(((float)r.NextDouble() - 0.5f) * 0.06f, ((float)r.NextDouble() - 0.5f) * 0.12f - 0.01f, ((float)r.NextDouble() - 0.5f) * 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Blob", spot, Vector3.one * (0.02f + (i % 3) * 0.006f), color, clue, false, 0.4f);
        }
        return clue;
    }

    // Something held in someone's right hand, as a clue: returns the clue area (put the thing inside it)
    protected static Transform InHand(PuzzleScene scene, string name, string clueName)
    {
        Vector3 palm = RightPalm(scene, name);
        return ClueOnPerson(scene, name, clueName, palm + new Vector3(0f, -0.02f, 0.05f), new Vector3(0.22f, 0.26f, 0.28f));
    }

    // A clue lying flat on the ground (or on a table) at "spot": returns the clue area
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
