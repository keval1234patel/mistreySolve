using UnityEngine;

// BeachPuzzle is the base of every "Beach Holiday Mysteries" puzzle. Like the other places, each puzzle picks
// its own four suspects (from the eight people on the beach) and where they stand (see CastPuzzle).
// The voice and drawing helpers come from PlacePuzzle.
// The usual spots where people stand are listed here, each by something on the beach and out of the way.
public abstract class BeachPuzzle : CastPuzzle
{
    // Unless a puzzle says otherwise, the player starts on the promenade, looking out over the beach to the sea
    public override Vector3 PlayerStart => BeachBuilder.OnThePromenade;
    public override float PlayerFacing => 0f;

    // ---------- Good places to stand ----------
    protected static readonly Vector3 OnPromenade = new Vector3(-2.5f, 0f, -6.4f);
    protected static readonly Vector3 AtIceCreamVan = new Vector3(5.6f, 0f, -5.3f);
    protected static readonly Vector3 AtBeachHuts = new Vector3(-10.0f, 0f, -0.2f);
    protected static readonly Vector3 AtSandcastles = new Vector3(-1.5f, 0f, 4.4f);
    protected static readonly Vector3 AtJudgesTable = new Vector3(-2.8f, 0f, 0.6f);
    protected static readonly Vector3 AtPicnic = new Vector3(2.4f, 0f, 2.6f);
    protected static readonly Vector3 AtLifeguardTower = new Vector3(1.8f, 0f, 6.0f);
    protected static readonly Vector3 AtWaterEdge = new Vector3(-1.2f, 0f, 10.0f);
    protected static readonly Vector3 AtTheRocks = new Vector3(-12.6f, 0f, 4.8f);
    protected static readonly Vector3 AtCricketPitch = new Vector3(13.6f, 0f, 2.2f);
    protected static readonly Vector3 AtPierStart = new Vector3(7.9f, 0f, 6.4f);
    protected static readonly Vector3 OnThePier = new Vector3(BeachBuilder.PierX, BeachBuilder.PierDeckY, 13.6f);
    protected static readonly Vector3 AtTheBoat = new Vector3(13.2f, 0f, 7.0f);

    // ---------- Starting spots ----------
    protected static readonly Vector3 InTheMiddleOfTheBeach = new Vector3(0f, 0f, 1.5f);

    // Sticky or messy marks on someone's right hand (paint, sand, glitter...): little blobs round their palm
    protected static Transform MarksOnHand(PuzzleScene scene, string name, string clueName, Color color, int seed, bool sparkly = false)
    {
        Vector3 palm = RightPalm(scene, name);
        Transform clue = ClueOnPerson(scene, name, clueName, palm + new Vector3(0f, -0.02f, 0.03f), new Vector3(0.2f, 0.24f, 0.26f));
        for (int i = 0; i < 14; i++)
        {
            System.Random r = new System.Random(seed + i);
            Vector3 spot = new Vector3(((float)r.NextDouble() - 0.5f) * 0.06f, ((float)r.NextDouble() - 0.5f) * 0.12f - 0.01f, ((float)r.NextDouble() - 0.5f) * 0.1f);
            GameObject blob = Shapes.Part(PrimitiveType.Sphere, "Blob", spot, Vector3.one * (0.02f + (i % 3) * 0.006f), color, clue, false, sparkly ? 0.95f : 0.4f);
            if (sparkly) Shapes.Glow(blob, color * 0.4f);
        }
        return clue;
    }
}
