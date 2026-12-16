using UnityEngine;

// RailwayPuzzle is the base of every "Mystery at the Railway Station" puzzle. Like the other places, each puzzle picks
// its own four suspects (from the eight people at the station) and where they stand (see CastPuzzle).
// The voice and drawing helpers come from PlacePuzzle.
// The usual spots where people stand are listed here, each by something on the platform and out of the way.
public abstract class RailwayPuzzle : CastPuzzle
{
    // Unless a puzzle says otherwise, the player starts on the platform, looking north-east at the train and the engine
    public override Vector3 PlayerStart => RailwayBuilder.OnThePlatform;
    public override float PlayerFacing => 30f;

    // ---------- Good places to stand ----------
    protected static readonly Vector3 AtTicketOffice = new Vector3(-3.5f, 0f, -4.7f);
    protected static readonly Vector3 InWaitingRoom = new Vector3(-10f, 0f, -8.2f);
    protected static readonly Vector3 AtTimetable = new Vector3(0.5f, 0f, -4.7f);
    protected static readonly Vector3 AtOfficeDoor = new Vector3(4.0f, 0f, -4.9f);
    protected static readonly Vector3 BehindChaiCounter = RailwayBuilder.BehindChaiCounter;   // Lata's usual place
    protected static readonly Vector3 AtChaiStall = new Vector3(8.0f, 0f, -3.7f);
    protected static readonly Vector3 AtBookstall = new Vector3(13.5f, 0f, -4.0f);
    protected static readonly Vector3 AtEngineCab = new Vector3(5.2f, 0f, 1.0f);
    protected static readonly Vector3 AtEngineFront = new Vector3(11.5f, 0f, 1.0f);
    protected static readonly Vector3 AtCarriageDoor = new Vector3(-2.2f, 0f, 1.0f);
    // Beside the litter bin at (-12.6, 0.45), not behind it: the player walks up the platform from the east, so
    // standing on the bin's line hid the person's legs and hand behind it (and the bin was clicked instead).
    // Also clear of the canopy pillar at (-12, 0.9).
    protected static readonly Vector3 AtCarriageS2 = new Vector3(-13.2f, 0f, -0.4f);
    protected static readonly Vector3 AtTrolley = new Vector3(-15.2f, 0f, -3.3f);
    protected static readonly Vector3 AtWaterTap = new Vector3(17.2f, 0f, -4.4f);
    protected static readonly Vector3 AtEastEnd = new Vector3(19.5f, 0f, -1.5f);
    protected static readonly Vector3 AtWestEnd = new Vector3(-19.5f, 0f, -1.2f);
    protected static readonly Vector3 UnderTheClock = new Vector3(-1.2f, 0f, -1.0f);

    // Sticky or messy marks on someone's right hand (soot, chai, crumbs...): little blobs round their palm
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
}
