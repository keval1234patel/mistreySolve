using UnityEngine;

// PartyPuzzle is the base of every "Mystery at the Birthday Party" puzzle. Like the school puzzles,
// each one picks its own four suspects (from the eight people at the party) and where they stand
// (see CastPuzzle). The voice and drawing helpers come from PlacePuzzle.
// The usual spots where people stand are listed here, so nobody blocks the way through the rooms.
public abstract class PartyPuzzle : CastPuzzle
{
    protected const float F = PartyBuilder.FloorY;

    // Unless a puzzle says otherwise, the player starts just inside the front door, looking into the living room
    public override Vector3 PlayerStart => PartyBuilder.InsideFrontDoor;
    public override float PlayerFacing => 0f;

    // ---------- Good places to stand (out of everyone's way) ----------
    protected static readonly Vector3 ByTheMagicCorner = new Vector3(-5.2f, F, 7.1f);
    protected static readonly Vector3 BehindTheChairs = new Vector3(-4.3f, F, 6.4f);   // living room, north of the musical chairs
    protected static readonly Vector3 ByTheTv = new Vector3(-1.0f, F, 6.2f);            // living room, near the archway
    protected static readonly Vector3 BySofa = new Vector3(-4.3f, F, 2.6f);             // living room, between the sofa and the door
    protected static readonly Vector3 DiningByArch = new Vector3(2.3f, F, 6.6f);        // dining room, just through the archway
    protected static readonly Vector3 ByTheCake = new Vector3(5.4f, F, 7.3f);           // dining room, in front of the cake table
    protected static readonly Vector3 DiningByWindow = new Vector3(2.3f, F, 2.4f);      // dining room, near the front window
    protected static readonly Vector3 ByThePresents = new Vector3(5.5f, F, 2.3f);       // dining room, in front of the presents
    protected static readonly Vector3 OnThePorch = new Vector3(-2.9f, F, -1.2f);

    // A paper gift bag with handles and a name tag, standing on something
    protected static Transform GiftBag(Transform parent, Vector3 position, float yaw, Color color, string name)
    {
        Transform bag = new GameObject("Gift Bag").transform;
        bag.SetParent(parent, false);
        bag.localPosition = position;
        bag.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Gift Bag Paper", new Vector3(0f, 0.15f, 0f), new Vector3(0.26f, 0.3f, 0.12f), color, bag, false, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Bag Handle", new Vector3(side * 0.05f, 0.33f, 0f), new Vector3(0.01f, 0.07f, 0.01f), Color.white, bag, false);
        Shapes.Part(PrimitiveType.Cube, "Bag Handle", new Vector3(0f, 0.365f, 0f), new Vector3(0.11f, 0.01f, 0.01f), Color.white, bag, false);
        if (name != "")
        {
            Transform tag = SchoolProps.OnSurface(bag, "Bag Name", new Vector3(0f, 0.15f, -0.061f), Vector3.back);
            Shapes.Part(PrimitiveType.Cube, "Name Tag", new Vector3(0f, 0f, -0.001f), new Vector3(0.14f, 0.05f, 0.002f), Color.white, tag, false);
            SchoolProps.Write(tag, name, Vector2.zero, 0.03f, new Color(0.2f, 0.2f, 0.45f));
        }
        return bag;
    }

    // A cork board of party photos on the wall by the archway, each photo with the time it was taken.
    // photos = pairs of (time, what is in the photo: "cake", "cake cut", "presents", "presents gap" or "party").
    // Returns the clickable clue area round the board.
    protected static Transform PhotoBoard(string clueName, (string time, string drawing)[] photos)
    {
        Vector3 centre = PartyBuilder.PhotoBoardCentre;
        Transform clue = ClueBuilder.MakeClueArea(clueName, null, centre + new Vector3(-0.06f, 0f, 0f), new Vector3(0.12f, 0.75f, 1.25f), Vector3.zero);
        Transform board = SchoolProps.OnSurface(clue, "Photo Board", new Vector3(0.06f, 0f, 0f), Vector3.left);
        Shapes.Part(PrimitiveType.Cube, "Board Frame", new Vector3(0f, 0f, -0.006f), new Vector3(1.15f, 0.68f, 0.012f), new Color(0.45f, 0.3f, 0.18f), board, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cork", new Vector3(0f, 0f, -0.013f), new Vector3(1.07f, 0.6f, 0.002f), new Color(0.72f, 0.55f, 0.36f), board, false, 0.05f);
        Transform surface = new GameObject("Board Surface").transform;
        surface.SetParent(board, false);
        surface.localPosition = new Vector3(0f, 0f, -0.014f);
        SchoolProps.Write(surface, "PARTY PHOTOS", new Vector2(0f, 0.25f), 0.045f, Color.white).transform.localPosition += new Vector3(0f, 0f, -0.002f);
        for (int i = 0; i < photos.Length; i++)
        {
            float x = (i - (photos.Length - 1) / 2f) * 0.25f;
            PartyProps.Photo(surface, new Vector2(x, -0.04f), photos[i].time, photos[i].drawing);
        }
        return clue;
    }

    // Sparkly or sticky marks on someone's hand (glitter, icing...): little blobs round their palm and fingers
    protected static Transform MarksOnHand(PuzzleScene scene, string name, string clueName, Color color, int seed, bool glowing)
    {
        Vector3 palm = RightPalm(scene, name);
        Transform clue = ClueOnPerson(scene, name, clueName, palm + new Vector3(0f, -0.02f, 0.03f), new Vector3(0.18f, 0.22f, 0.24f));
        for (int i = 0; i < 14; i++)
        {
            System.Random r = new System.Random(seed + i);
            Vector3 spot = new Vector3(((float)r.NextDouble() - 0.5f) * 0.06f, ((float)r.NextDouble() - 0.5f) * 0.12f - 0.01f, ((float)r.NextDouble() - 0.5f) * 0.1f);
            GameObject mark = Shapes.Part(PrimitiveType.Sphere, "Blob", spot, Vector3.one * (0.022f + (i % 3) * 0.006f), color, clue, false, 0.8f);
            if (glowing) Shapes.Glow(mark, color * 0.35f);
        }
        return clue;
    }
}
