using UnityEngine;

// Party puzzle 1 (easy): the balloons by the living-room window have been popped.
// Aarav was playing with his new toy dart blaster. Three clues: foam darts stuck round the window,
// bits of popped balloon round Aarav's feet, and the dart blaster in his gift bag.
public class PoppedBalloonsPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PoppedBalloons/";

    static readonly Color DartOrange = new Color(1f, 0.5f, 0.1f);
    static readonly Color DartBlue = new Color(0.15f, 0.4f, 0.9f);

    public override string Title => "Who Popped the Balloons?";

    public override string Story =>
        "It's Meera's birthday party! But POP! POP! POP! Half of the balloons by the living-room window have burst!\n\n" +
        "Who popped them? Find all 3 clues.";

    public override string Question => "Who popped the balloons?";

    public override string Culprit => PartyPeople.Aarav;

    public override string SolvedText =>
        "Correct! Aarav was trying out the toy dart blaster he brought as a present - and he hit the balloons, one after another! " +
        "Pop, pop, pop!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Rohan: return "Not Rohan! He was in the dining room, and there are no balloon bits near him.";
            case PartyPeople.Meera: return "Not Meera! They were her own birthday balloons - she was sad when they popped.";
            case PartyPeople.Priya: return "Not Priya! She was helping to put the plates out in the dining room.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Aarav, BehindTheChairs),
        new CastSpot(PartyPeople.Rohan, DiningByArch),
        new CastSpot(PartyPeople.Meera, ByTheTv),
        new CastSpot(PartyPeople.Priya, ByThePresents),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in PartyPuzzles/Resources/PoppedBalloons)
        Say(Person(scene, PartyPeople.Aarav), "aarav", "Balloons? I was just sitting on the sofa, being very, very good.");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "I heard pop, pop, pop! And then somebody laughing.");
        Say(Person(scene, PartyPeople.Meera), "meera", "My lovely balloons! I wanted to take them all to school tomorrow.");
        Say(Person(scene, PartyPeople.Priya), "priya", "I was helping Mom put the plates on the table.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildDartsClue();
        BuildBalloonBitsClue(scene);
        BuildBlasterClue();
    }

    // Clue 1: the popped balloons by the window, with foam darts stuck to the wall and the window frame round them
    static void BuildDartsClue()
    {
        PartyBuilder.WindowBalloons.gameObject.SetActive(false);
        Vector3 anchor = new Vector3(-1.0f, F, 0.55f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Foam Darts", null, anchor, new Vector3(2.4f, 2.1f, 0.5f), new Vector3(0f, 1.05f, 0f));

        // What is left of the bunch: three balloons still floating, and the shreds of the popped ones on the floor
        PartyProps.BalloonBunch(clue, Vector3.zero, 3, 1.5f, 9);
        for (int i = 0; i < 3; i++)
            PartyProps.PoppedBalloon(clue, new Vector3(-0.3f + i * 0.3f, 0.002f, 0.1f + (i % 2) * 0.12f), PartyProps.PartyColors[(i + 3) % PartyProps.PartyColors.Length], 40 + i);

        // Foam darts stuck by their suction cups to the wall round the window
        Vector3[] darts = { new Vector3(-1.05f, 1.45f, 0f), new Vector3(1.05f, 1.75f, 0f), new Vector3(-1.2f, 1.1f, 0f), new Vector3(0.95f, 2.4f, 0f) };
        foreach (Vector3 spot in darts) FoamDart(clue, spot + new Vector3(0f, 0f, -0.44f), new Vector3(0f, 180f, 0f)); // suction cup on the wall
        FoamDart(clue, new Vector3(0.2f, 0.02f, 0.3f), new Vector3(90f, 30f, 0f)); // and one on the floor

        ClueBuilder.AddClue(clue.gameObject,
            "Orange foam darts are stuck to the wall all round the popped balloons, and there's one on the floor too. Someone was shooting darts!",
            "Look at the balloons by the window. What is stuck to the wall round them?");
    }

    // One toy foam dart: an orange foam stick with a blue suction cup. rotation = which way it points.
    static void FoamDart(Transform parent, Vector3 position, Vector3 rotation)
    {
        Transform dart = new GameObject("Foam Dart").transform;
        dart.SetParent(parent, false);
        dart.localPosition = position;
        dart.localRotation = Quaternion.Euler(rotation);
        Shapes.Part(PrimitiveType.Cylinder, "Dart Foam", new Vector3(0f, 0f, -0.05f), new Vector3(0.025f, 0.045f, 0.025f), DartOrange, new Vector3(90f, 0f, 0f), dart, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Dart Tip", new Vector3(0f, 0f, 0.0f), new Vector3(0.035f, 0.006f, 0.035f), DartBlue, new Vector3(90f, 0f, 0f), dart, false, 0.5f);
    }

    // Clue 2: shreds of popped balloon all round Aarav's feet (and one stuck to his shoe)
    static void BuildBalloonBitsClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, PartyPeople.Aarav, "Clue - Balloon Bits", new Vector3(0f, 0.06f, 0.15f), new Vector3(0.6f, 0.15f, 0.45f));
        for (int i = 0; i < 3; i++)
            PartyProps.PoppedBalloon(clue, new Vector3(-0.15f + i * 0.15f, -0.055f, (i % 2) * 0.1f), PartyProps.PartyColors[(i + 3) % PartyProps.PartyColors.Length], 50 + i);
        Shapes.Part(PrimitiveType.Cube, "Balloon Shred", new Vector3(0.1f, 0.0f, -0.05f), new Vector3(0.05f, 0.006f, 0.04f), PartyProps.PartyColors[4], new Vector3(20f, 30f, 0f), clue, false, 0.7f);

        ClueBuilder.AddClue(clue.gameObject,
            "There are bits of popped balloon all round Aarav's feet - and one is stuck to his shoe!",
            "Look at the floor round everyone's feet.");
    }

    // Clue 3: Aarav's gift bag on the armchair, with a toy dart blaster sticking out of it
    static void BuildBlasterClue()
    {
        Vector3 seat = PartyBuilder.ArmchairSeat + new Vector3(0f, 0.1f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Dart Blaster", null, seat, new Vector3(0.45f, 0.5f, 0.45f), new Vector3(0f, 0.2f, 0f));
        GiftBag(clue, Vector3.zero, 50f, new Color(0.3f, 0.75f, 0.45f), "AARAV");

        // The blaster: an orange body with a blue handle and barrel, poking out of the top of the bag
        Transform blaster = new GameObject("Dart Blaster").transform;
        blaster.SetParent(clue, false);
        blaster.localPosition = new Vector3(0f, 0.34f, 0f);
        blaster.localRotation = Quaternion.Euler(-25f, 50f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Blaster Body", Vector3.zero, new Vector3(0.06f, 0.08f, 0.22f), DartOrange, blaster, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Blaster Barrel", new Vector3(0f, 0.01f, 0.15f), new Vector3(0.04f, 0.06f, 0.04f), DartBlue, new Vector3(90f, 0f, 0f), blaster, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Blaster Handle", new Vector3(0f, -0.07f, -0.06f), new Vector3(0.045f, 0.1f, 0.05f), DartBlue, new Vector3(-15f, 0f, 0f), blaster, false, 0.5f);
        FoamDart(clue, new Vector3(0.05f, 0.33f, 0.04f), new Vector3(-60f, 20f, 0f));

        ClueBuilder.AddClue(clue.gameObject,
            "Aarav's gift bag is on the armchair. Inside is a toy dart blaster - with orange foam darts, just like the ones on the wall!",
            "Check the gift bags. Has anyone brought a toy that shoots?");
    }
}
