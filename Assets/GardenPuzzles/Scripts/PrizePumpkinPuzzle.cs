using UnityEngine;

// Garden puzzle 10 (hard): Dad's giant prize pumpkin has vanished on the morning of the Vegetable Show.
// Raju moved it - with a happy reason: the newspaper said frost was coming, so he wheeled it into
// the shed and wrapped it in a warm blanket. Five clues: a wheel track, pumpkin bits in Raju's
// wheelbarrow, the "FROST TONIGHT!" newspaper, the pumpkin safe in the shed, and a trick
// (Rohan's scary pumpkin drawing - but he already has his own carved pumpkin).
// "Ask again": once the pumpkin is found in the shed, Raju explains.
public class PrizePumpkinPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "PrizePumpkin/";

    // How far the shed door is open (degrees)
    const float DoorOpenAngle = 100f; // wide open, so the pumpkin can be seen from in front of the shed

    // The wheel track goes from the pumpkin patch, along the lawn, to the path in front of the shed
    static readonly Vector3 TrackStart = new Vector3(5.15f, 0f, 7.0f);
    static readonly Vector3 TrackBend = new Vector3(0.8f, 0f, 6.9f);

    // Colours used in this puzzle
    static readonly Color TrackDark = new Color(0.2f, 0.32f, 0.12f);   // squashed grass
    static readonly Color TrackMud = new Color(0.3f, 0.2f, 0.12f);
    static readonly Color BlanketRed = new Color(0.75f, 0.15f, 0.15f);
    static readonly Color BlanketCream = new Color(0.95f, 0.9f, 0.8f);
    static readonly Color Newsprint = new Color(0.9f, 0.89f, 0.85f);
    static readonly Color PrintBlack = new Color(0.12f, 0.12f, 0.12f);

    public override string Title => "The Missing Prize Pumpkin";

    public override string Story =>
        "Today is the Village Vegetable Show, and Dad's giant pumpkin was going to win first prize! But this morning, it is gone from the pumpkin patch.\n\n" +
        "Find all 5 clues - and try to work out WHY someone took it.";

    public override string Question => "Who moved the pumpkin?";

    public override string Culprit => "Raju";

    // Three magnifying glasses: a trick clue, and you must work out the reason
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string SolvedText =>
        "Correct! Raju read that frost was coming tonight, so he wheeled the pumpkin into the shed and wrapped it in a warm blanket. " +
        "He wasn't stealing it - he saved Dad's prize pumpkin!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan": return "Not Rohan! He already carved his own little pumpkin. Whose wheelbarrow has pumpkin bits in it?";
            case "Meera": return "Not Meera! A giant pumpkin is far too heavy for her to carry. What made the squeaky noise she heard?";
            case "Dad": return "Not Dad! It's his pumpkin, and he is very worried about it. Who reads the weather news to look after the plants?";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The pumpkin is gone from the patch: only a squashed, empty spot is left
        GardenBuilder.PrizePumpkin.gameObject.SetActive(false);
        Shapes.Part(PrimitiveType.Cylinder, "Empty Pumpkin Spot", GardenBuilder.PrizePumpkinSpot + Vector3.up * 0.003f, new Vector3(0.75f, 0.003f, 0.75f), GardenBuilder.WetSoil, null, false, 0.2f);
        GardenBuilder.OpenShedDoor(DoorOpenAngle);

        // What each suspect says (in GardenPuzzles/Resources/PrizePumpkin)
        Say(scene.raju, "raju", "Pumpkin? I've been busy all morning, keeping the plants warm.");
        Say(scene.rohan, "rohan", "Don't look at me! I already have my own pumpkin. I carved a scary face on it!");
        Say(scene.meera, "meera", "I heard squeaky wheels very early this morning. Squeak, squeak, squeak!");
        Say(scene.dad, "dad", "My prize pumpkin! I've been growing it all summer!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildWheelTrackClue();
        BuildWheelbarrowClue(new Vector3(-3.5f, 0f, 6.1f));
        BuildNewspaperClue(GardenBuilder.PatioTableTop + new Vector3(-0.05f, 0f, 0.05f));
        ClueObject pumpkinInShed = BuildPumpkinInShedClue();
        BuildCarvedPumpkinClue(); // the trick

        // "Ask again": once the pumpkin is found in the shed, Raju explains
        SayAgain(scene.raju, pumpkinInShed, "raju_again",
            "Yes, it was me! The newspaper said frost tonight, so I wrapped it up warm. I wanted it to be perfect for the show!");
    }

    // Clue 1: a thin wheel track pressed into the grass, from the pumpkin patch towards the shed
    static void BuildWheelTrackClue()
    {
        // The whole track: squashed grass with a muddy line in the middle, and a bit of mud on the paving
        Transform track = new GameObject("Wheel Track").transform;
        const int Pieces = 12;
        for (int i = 0; i < Pieces; i++)
        {
            float t1 = i / (float)Pieces, t2 = (i + 1) / (float)Pieces;
            Vector3 a = Vector3.Lerp(TrackStart, TrackBend, t1) + new Vector3(0f, 0.008f, Mathf.Sin(t1 * 9f) * 0.05f);
            Vector3 b = Vector3.Lerp(TrackStart, TrackBend, t2) + new Vector3(0f, 0.008f, Mathf.Sin(t2 * 9f) * 0.05f);
            Strip(track, a, b, 0.11f, 0.003f, TrackDark);
            Strip(track, a + Vector3.up * 0.002f, b + Vector3.up * 0.002f, 0.04f, 0.003f, TrackMud);
        }
        Vector3 pavingEnd = new Vector3(-3.0f, 0.027f, 6.3f);
        for (int i = 0; i < 6; i++)
        {
            Vector3 a = Vector3.Lerp(TrackBend + Vector3.up * 0.027f, pavingEnd, i / 6f);
            Vector3 b = Vector3.Lerp(TrackBend + Vector3.up * 0.027f, pavingEnd, (i + 0.5f) / 6f); // gaps: the mud wears off
            Strip(track, a, b, 0.04f, 0.003f, TrackMud);
        }

        Vector3 middle = Vector3.Lerp(TrackStart, TrackBend, 0.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wheel Track", null, middle,
            new Vector3(2.2f, 0.25f, 0.6f), new Vector3(0f, 0.08f, 0f));
        ClueBuilder.CoverTrail(clue, new[] { TrackStart, TrackBend, pavingEnd }, 0.5f); // every part of the trail can be clicked

        ClueBuilder.AddClue(clue.gameObject,
            "A long, thin wheel track is pressed into the grass. It starts at the pumpkin patch and goes towards the shed.",
            "Something heavy was rolled away. Look at the grass next to the pumpkin patch.");
    }

    // Clue 2: Raju's wheelbarrow by the shed, with orange pumpkin bits stuck inside
    static void BuildWheelbarrowClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Pumpkin Bits in the Wheelbarrow", null, position,
            new Vector3(1.0f, 0.9f, 1.8f), new Vector3(0f, 0.45f, -0.15f));
        clue.rotation = Quaternion.Euler(0f, -90f, 0f);

        Transform tray = GardenBuilder.BuildWheelbarrow(position, -90f); // the wheel points at the shed
        tray.parent.SetParent(clue, true);
        Blobs(tray, new Vector3(0f, 0.01f, 0f), new Vector3(0.4f, 0.01f, 0.55f), 10, 0.04f, GardenBuilder.PumpkinOrange, 0.4f, 70);
        Shapes.Part(PrimitiveType.Sphere, "Pumpkin Leaf", new Vector3(0.1f, 0.01f, -0.15f), new Vector3(0.22f, 0.02f, 0.18f), new Color(0.15f, 0.4f, 0.15f), tray, false, 0.2f);

        ClueBuilder.AddClue(clue.gameObject,
            "Raju's wheelbarrow is parked by the shed. Little orange bits of pumpkin are stuck to the inside!",
            "What could carry a giant pumpkin? Look near the shed.");
    }

    // Clue 3: today's newspaper on the patio table with the headline "FROST TONIGHT!"
    static void BuildNewspaperClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Newspaper", null, position,
            new Vector3(0.45f, 0.12f, 0.4f), new Vector3(0f, 0.03f, 0f));
        Transform paper = GardenBuilder.BuildPaper(clue, Vector3.zero, new Vector2(0.3f, 0.36f), -15f, Newsprint);

        // A big black headline, a weather picture (a blue snowflake shape) and columns of small print
        Shapes.Part(PrimitiveType.Cube, "Headline", new Vector3(0f, 0.005f, 0.13f), new Vector3(0.24f, 0.002f, 0.045f), PrintBlack, paper, false);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Snowflake", new Vector3(-0.07f, 0.005f, 0.03f), new Vector3(0.08f, 0.002f, 0.012f), new Color(0.3f, 0.55f, 0.95f), new Vector3(0f, i * 60f, 0f), paper, false);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Cube, "Small Print", new Vector3(0.07f, 0.005f, 0.06f - i * 0.03f), new Vector3(0.12f, 0.002f, 0.008f), PrintBlack * 2f, paper, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Today's newspaper is on the patio table. The big headline says 'FROST TONIGHT! Cover your plants!' Frost can spoil pumpkins.",
            "Read the news. Check the patio table.");
    }

    // Clue 4: the giant pumpkin safe in the shed, wrapped in a cosy checked blanket
    static ClueObject BuildPumpkinInShedClue()
    {
        Vector3 spot = new Vector3(GardenBuilder.ShedCentre.x, 0.12f, GardenBuilder.ShedCentre.z - 0.1f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Pumpkin in the Shed", null, spot,
            new Vector3(1.0f, 0.9f, 1.0f), new Vector3(0f, 0.4f, 0f));

        GardenBuilder.BuildPumpkin(clue, Vector3.zero, 0.85f);

        // The blanket draped over the top, with red stripes, hanging down at the sides
        Shapes.Part(PrimitiveType.Sphere, "Blanket", new Vector3(0f, 0.42f, 0f), new Vector3(0.9f, 0.5f, 0.9f), BlanketCream, clue, false, 0.05f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Sphere, "Blanket Stripe", new Vector3(0f, 0.42f, -0.24f + i * 0.24f), new Vector3(0.91f, 0.51f, 0.08f), BlanketRed, clue, false, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Blanket Edge", new Vector3(0f, 0.2f, 0f), new Vector3(0.92f, 0.03f, 0.92f), BlanketCream * 0.95f, clue, false, 0.05f);

        return ClueBuilder.AddClue(clue.gameObject,
            "The giant pumpkin is in the shed - safe and sound, and wrapped up in a warm, cosy blanket!",
            "Follow the wheel track. Where does it end?");
    }

    // Clue 5 (the trick): Rohan's scary pumpkin drawing on the bench - next to his own little carved pumpkin
    static void BuildCarvedPumpkinClue()
    {
        Vector3 seat = GardenBuilder.BenchSeat + new Vector3(0f, 0.01f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Scary Pumpkin Drawing", null, seat,
            new Vector3(0.5f, 0.45f, 1.1f), new Vector3(0f, 0.15f, 0f));

        // The crayon drawing: an orange pumpkin with a black scary face
        Transform drawing = GardenBuilder.BuildPaper(clue, new Vector3(0.02f, 0f, 0.32f), new Vector2(0.21f, 0.28f), 90f, Color.white);
        Shapes.Part(PrimitiveType.Cylinder, "Drawn Pumpkin", new Vector3(0f, 0.005f, 0f), new Vector3(0.16f, 0.002f, 0.14f), GardenBuilder.PumpkinOrange, drawing, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Drawn Eye", new Vector3(side * 0.035f, 0.007f, 0.025f), new Vector3(0.025f, 0.002f, 0.025f), PrintBlack, new Vector3(0f, 45f, 0f), drawing, false);
        Shapes.Part(PrimitiveType.Cube, "Drawn Mouth", new Vector3(0f, 0.007f, -0.03f), new Vector3(0.08f, 0.002f, 0.015f), PrintBlack, drawing, false);

        // His own small pumpkin, already carved with a face (facing east, out of the bench)
        Transform small = GardenBuilder.BuildPumpkin(clue, new Vector3(0f, 0f, -0.3f), 0.3f);
        Color hole = new Color(0.15f, 0.08f, 0.02f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Carved Eye", new Vector3(0.13f, 0.14f, side * 0.04f), new Vector3(0.02f, 0.035f, 0.035f), hole, new Vector3(45f, 0f, 0f), small, false);
        Shapes.Part(PrimitiveType.Cube, "Carved Mouth", new Vector3(0.13f, 0.08f, 0f), new Vector3(0.02f, 0.025f, 0.1f), hole, small, false);

        ClueBuilder.AddClue(clue.gameObject,
            "On the bench is Rohan's crayon drawing of a scary pumpkin face. But next to it is his own little pumpkin - already carved! He didn't need Dad's.",
            "Someone loves scary pumpkin faces. Look at the bench by the pond.");
    }
}
