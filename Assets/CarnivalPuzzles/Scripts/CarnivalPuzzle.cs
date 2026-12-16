using UnityEngine;

// CarnivalPuzzle is the base of every "Carnival Capers" puzzle. Like the school and party puzzles,
// each one picks its own four suspects (from the eight people at the carnival) and where they stand
// (see CastPuzzle). The voice and drawing helpers come from PlacePuzzle.
// The usual spots where people stand are listed here: each one is in front of a stall or ride,
// out of the way of the walkway.
public abstract class CarnivalPuzzle : CastPuzzle
{
    // Unless a puzzle says otherwise, the player starts outside the entrance arch, looking up the walkway
    public override Vector3 PlayerStart => CarnivalBuilder.OutsideTheArch;
    public override float PlayerFacing => 0f;

    // ---------- Good places to stand ----------
    protected static readonly Vector3 AtTicketBooth = new Vector3(-2.6f, 0f, -12.0f);
    protected static readonly Vector3 AtLostAndFound = new Vector3(2.6f, 0f, -12.0f);
    protected static readonly Vector3 AtRosasStall = new Vector3(-3.1f, 0f, -5.0f);
    // South of her counter, on the near side of the litter bin (-2.7, -9.8) and the lamp post, so neither hides her
    // from the arch. At (-3.0, -8.7) she stood right behind the bin.
    protected static readonly Vector3 BesideRosasStall = new Vector3(-2.3f, 0f, -10.5f);
    protected static readonly Vector3 AtBalloonCart = new Vector3(-2.7f, 0f, -2.9f);
    protected static readonly Vector3 AtRingToss = new Vector3(3.2f, 0f, -8.2f);
    protected static readonly Vector3 AtStriker = new Vector3(2.6f, 0f, -5.9f);
    protected static readonly Vector3 AtPrizeStand = new Vector3(3.3f, 0f, -0.9f);
    protected static readonly Vector3 AtCarousel = new Vector3(-3.6f, 0f, 9.4f);
    protected static readonly Vector3 AtClownTent = new Vector3(-5.2f, 0f, 14.2f);
    protected static readonly Vector3 AtMirrorMaze = new Vector3(5.4f, 0f, 9.6f);
    protected static readonly Vector3 AtPettingZoo = new Vector3(5.9f, 0f, 14.6f);
    protected static readonly Vector3 AtFerrisWheel = new Vector3(2.8f, 0f, 16.2f);
    protected static readonly Vector3 OnCrossPathWest = new Vector3(-7.5f, 0f, 2.6f);
    protected static readonly Vector3 OnCrossPathEast = new Vector3(7.5f, 0f, 2.6f);

    // ---------- Starting spots ----------
    protected static readonly Vector3 AtTheCrossroads = new Vector3(0f, 0f, 0.6f);   // the middle of the fair

    // Sticky or messy marks on someone's right hand (sugar, butter, grass...): little blobs round their palm
    protected static Transform MarksOnHand(PuzzleScene scene, string name, string clueName, Color color, int seed)
    {
        Vector3 palm = RightPalm(scene, name);
        Transform clue = ClueOnPerson(scene, name, clueName, palm + new Vector3(0f, -0.02f, 0.03f), new Vector3(0.2f, 0.24f, 0.26f));
        for (int i = 0; i < 14; i++)
        {
            System.Random r = new System.Random(seed + i);
            Vector3 spot = new Vector3(((float)r.NextDouble() - 0.5f) * 0.06f, ((float)r.NextDouble() - 0.5f) * 0.12f - 0.01f, ((float)r.NextDouble() - 0.5f) * 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Blob", spot, Vector3.one * (0.022f + (i % 3) * 0.006f), color, clue, false, 0.6f);
        }
        return clue;
    }

    // A paper note lying flat on something, with writing on it (top of the writing pointing along "yaw")
    protected static Transform NoteOn(Transform parent, Vector3 position, float yaw, Vector2 size, string text, float letterHeight, Color ink)
    {
        return SchoolProps.Note(parent, position, yaw, size, text, letterHeight, ink);
    }
}
