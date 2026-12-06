using UnityEngine;

// SpacePuzzle is the base of every "Space Station Secrets" puzzle. Like the other places, each puzzle picks its own
// four suspects (from the eight people on the station) and where they stand (see CastPuzzle).
// The voice and drawing helpers come from PlacePuzzle.
// The usual spots where people stand are listed here, each by something in the station hall and out of the way.
public abstract class SpacePuzzle : CastPuzzle
{
    // Unless a puzzle says otherwise, the player starts in the middle of the hall, looking north at the big window
    public override Vector3 PlayerStart => SpaceBuilder.PlayerStartSpot;
    public override float PlayerFacing => 0f;

    // ---------- Good places to stand ----------
    protected static readonly Vector3 AtControlDesk = new Vector3(-9.0f, 0f, 6.0f);
    protected static readonly Vector3 AtWindow = new Vector3(2.4f, 0f, 5.6f);
    protected static readonly Vector3 AtTelescope = new Vector3(7.0f, 0f, 6.2f);
    protected static readonly Vector3 AtMissionTable = new Vector3(1.9f, 0f, -1.2f);
    protected static readonly Vector3 AtGalley = new Vector3(12.0f, 0f, 1.6f);
    protected static readonly Vector3 AtDiningTable = new Vector3(9.0f, 0f, -1.9f);
    protected static readonly Vector3 AtFreezer = new Vector3(11.9f, 0f, 4.6f);
    protected static readonly Vector3 AtGreenhouse = new Vector3(-11.4f, 0f, 1.1f);
    protected static readonly Vector3 AtLab = new Vector3(-10.0f, 0f, -6.6f);
    protected static readonly Vector3 AtAirlock = new Vector3(-1.6f, 0f, -7.2f);
    protected static readonly Vector3 AtHelmets = new Vector3(3.2f, 0f, -7.4f);
    protected static readonly Vector3 AtPods = new Vector3(9.9f, 0f, -6.6f);
    protected static readonly Vector3 AtRobotDock = new Vector3(5.8f, 0f, -4.4f);
    protected static readonly Vector3 InTheMiddle = new Vector3(-2.2f, 0f, -1.5f);

    // Sticky or messy marks on someone's right hand (moon dust, ice cream, juice...): little blobs round their palm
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
