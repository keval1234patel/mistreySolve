using UnityEngine;

// Railway puzzle 14 (medium): Lata mopped the waiting room until it shone - and now there are black, sooty footprints
// all over it! Rohan climbed onto the coal tender to see how a steam engine works, then ran into the waiting room.
// Five clues:
//   1. SMALL sooty footprints across the clean waiting-room floor
//   2. a shiny lump of coal "souvenir" left on a waiting-room bench, next to a black, sooty cricket ball
//   3. a small trainer print right on top of the coal heap in the tender
//   4. Rohan's white trainers are black with coal dust
//   5. the trick: Mr. Fernandes's hands are black with soot (from shovelling coal) - but his boots are far too big
public class SootyFootprintsPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "SootyFootprints/";

    public override string Title => "The Sooty Footprints";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Lata mopped the waiting-room floor until it SHONE. Five minutes later, it's covered in black, sooty footprints!\n\n" +
        "Who made the sooty footprints? Find all 5 clues - and be careful, one clue might trick you!";

    public override string Question => "Who made the sooty footprints?";

    public override string Culprit => RailwayPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan climbed up onto the coal tender to see how a steam engine works - and then ran into the waiting room in " +
        "his coal-black trainers! He helps Lata mop the floor again, and Mr. Fernandes promises to show him the engine properly - " +
        "from the platform, with a grown-up.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Fernandes: return "Not Mr. Fernandes! His hands are black from shovelling coal, but the footprints are SMALL - far too small for his big boots.";
            case RailwayPeople.Lata: return "Not Lata! She's the one who mopped the floor so nicely.";
            case RailwayPeople.Mom: return "Not Mom! Her sandals are clean - and the footprints are made by small trainers.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Rohan, AtTrolley),
        new CastSpot(RailwayPeople.Lata, InWaitingRoom),
        new CastSpot(RailwayPeople.Fernandes, AtEngineCab),
        new CastSpot(RailwayPeople.Mom, AtTimetable),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in RailwayPuzzles/Resources/SootyFootprints)
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "Footprints? Not mine! I've been right here by the trolley. Nowhere near any coal.");
        Say(Person(scene, RailwayPeople.Lata), "lata", "I mopped this floor until it shone! Now look at it - black footprints everywhere!");
        Say(Person(scene, RailwayPeople.Fernandes), "fernandes", "Coal? I shovel coal all day long. Look at my hands - black as night!");
        Say(Person(scene, RailwayPeople.Mom), "mom", "Those footprints are very small. And they go everywhere!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildFootprintsClue();
        BuildCoalSouvenirClue();
        BuildTenderClue();
        BuildTrainersClue(scene);
        BuildSootyHandsClue(scene);
    }

    // Clue 1: small sooty footprints across the waiting-room floor
    static void BuildFootprintsClue()
    {
        Vector3 from = new Vector3(-8.2f, 0.008f, -6.3f), to = new Vector3(-9.6f, 0.008f, -9.8f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Small Sooty Footprints", null, (from + to) / 2f, new Vector3(1.6f, 0.2f, 3.6f), new Vector3(0f, 0.05f, 0f));
        CarnivalProps.FootPrints(clue, from - (from + to) / 2f, to - (from + to) / 2f, 8, 0.19f, 0.075f, RailwayProps.Soot);
        CarnivalProps.FootPrints(null, new Vector3(-7.8f, 0.004f, -3.9f), new Vector3(-8.1f, 0.004f, -5.9f), 4, 0.19f, 0.075f, RailwayProps.Soot);
        ClueBuilder.CoverTrail(clue, new[] { new Vector3(-7.8f, 0f, -3.9f), new Vector3(-8.1f, 0f, -5.9f), from, to }, 0.7f); // every part of the trail can be clicked

        ClueBuilder.AddClue(clue.gameObject,
            "Black, sooty FOOTPRINTS all over Lata's clean floor! They are SMALL - a child's trainers, with zig-zag soles.",
            "Look at the floor of the waiting room.");
    }

    // Clue 2: a lump of coal kept as a "souvenir" on a bench, and a cricket ball black with soot
    static void BuildCoalSouvenirClue()
    {
        Vector3 seat = RailwayBuilder.WaitingBenches[1] + new Vector3(0.3f, RailwayBuilder.BenchSeatY, 0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Coal and Ball", null, seat, new Vector3(0.6f, 0.3f, 0.45f), new Vector3(0f, 0.1f, 0f));
        Shapes.Part(PrimitiveType.Sphere, "Coal Lump", new Vector3(-0.1f, 0.05f, 0f), new Vector3(0.12f, 0.09f, 0.1f), RailwayProps.Coal, new Vector3(20f, 40f, 0f), clue, false, 0.6f);
        PeopleBuilder.BuildCricketBall(clue, new Vector3(0.12f, 0.036f, 0.02f));
        SchoolProps.Blobs(clue, new Vector3(0.12f, 0.04f, 0.02f), new Vector3(0.05f, 0.05f, 0.05f), 10, 0.015f, RailwayProps.Soot, 0.2f, 91);

        ClueBuilder.AddClue(clue.gameObject,
            "On the bench: a shiny LUMP OF COAL, kept like a treasure - and a red CRICKET BALL covered in black soot!",
            "Look at the benches in the waiting room.");
    }

    // Clue 3: a small trainer print pressed into the side of the coal heap on the tender (the side facing the platform)
    static void BuildTenderClue()
    {
        Vector3 spot = new Vector3(2.4f, 2.0f, 2.72f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Print in the Coal", null, spot, new Vector3(1.0f, 0.5f, 0.4f), Vector3.zero);
        Shapes.Part(PrimitiveType.Sphere, "Coal Dent", new Vector3(0f, 0f, -0.02f), new Vector3(0.45f, 0.3f, 0.06f), RailwayProps.Coal * 0.6f, clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Capsule, "Trainer Print", new Vector3(0.15f, 0.02f, -0.06f), new Vector3(0.075f, 0.1f, 0.02f), new Color(0.3f, 0.3f, 0.33f), new Vector3(0f, 0f, 20f), clue, false, 0.1f);

        ClueBuilder.AddClue(clue.gameObject,
            "In the coal heaped on the tender: a dent where someone scrambled up, and a SMALL TRAINER PRINT! Somebody climbed up there.",
            "Look at the coal heaped on top of the tender, behind the steam engine.");
    }

    // Clue 4: Rohan's white trainers are black with coal dust
    static void BuildTrainersClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, RailwayPeople.Rohan, "Clue - Black Trainers", new Vector3(0f, 0.07f, 0.04f), new Vector3(0.45f, 0.2f, 0.4f));
        for (int side = -1; side <= 1; side += 2)
            SchoolProps.Blobs(clue, new Vector3(side * 0.1f, -0.02f, 0.03f), new Vector3(0.1f, 0.06f, 0.16f), 10, 0.035f, RailwayProps.Soot, 0.2f, 92 + side);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's white trainers are BLACK with coal dust - all over the toes and the soles!",
            "Look at everyone's shoes.");
    }

    // Clue 5 (the trick): Mr. Fernandes's hands are black with soot
    static void BuildSootyHandsClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, RailwayPeople.Fernandes, "Clue - Sooty Hands", RailwayProps.Soot, 930);
        ClueBuilder.AddClue(clue.gameObject,
            "Mr. Fernandes's hands are BLACK with soot from shovelling coal into Little Star's firebox. (But how big are his boots?)",
            "Look at everyone's hands.");
    }
}
