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
        "Lata mopped the waiting room floor until it shone. Five minutes later, it's covered in black, sooty " +
        "footprints!\n\nWho made them? Find all 5 clues. Careful: one is a trick!";

    public override string Question => "Who made the sooty footprints?";

    public override string Culprit => RailwayPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan climbed onto the coal truck to see the engine, then ran into the waiting room in his " +
        "coal-black trainers! He helped Lata mop again.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Fernandes: return "Not Mr. Fernandes! His hands are sooty, but the footprints are far too small for his boots.";
            case RailwayPeople.Lata: return "Not Lata! She mopped the floor.";
            case RailwayPeople.Mom: return "Not Mom! Her sandals are clean, and the prints are from small trainers.";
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
            "Black, sooty footprints! They're small, from a child's trainers.",
            "Look at the waiting room floor.");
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
            "On the bench: a lump of coal and a red cricket ball covered in soot!",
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
            "There's a small trainer print in the coal on the coal truck! Somebody climbed up there.",
            "Look at the coal on the truck behind the steam engine.");
    }

    // Clue 4: Rohan's trainers are black with coal dust
    static void BuildTrainersClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, RailwayPeople.Rohan, "Clue - Black Trainers", new Vector3(0f, 0.07f, 0.04f), new Vector3(0.45f, 0.2f, 0.4f));
        // A thin coat of coal dust over each shoe (a shell just bigger than the shoe, so it shows from every side).
        // Very dark and matte, so the trainers really look black; the laces are coated too (they stick up above
        // the shoe, and were left white), and the white soles are grubby dark grey
        Color coal = RailwayProps.Soot * 0.45f, grubbySole = RailwayProps.Soot * 2.2f;
        foreach (Renderer part in Person(scene, RailwayPeople.Rohan).GetComponentsInChildren<Renderer>())
        {
            switch (part.name)
            {
                case "Shoe":
                    Shapes.Part(PrimitiveType.Cube, "Coal Dust", Vector3.zero, new Vector3(1.08f, 1.15f, 1.05f), coal, part.transform, false, 0.02f);
                    break;
                case "Shoe Toe":
                    Shapes.Part(PrimitiveType.Sphere, "Coal Dust", Vector3.zero, new Vector3(1.08f, 1.1f, 1.05f), coal, part.transform, false, 0.02f);
                    break;
                case "Laces":
                    Shapes.Part(PrimitiveType.Cube, "Coal Dust", Vector3.zero, new Vector3(1.15f, 1.6f, 1.1f), coal, part.transform, false, 0.02f);
                    break;
                case "Shoe Sole":
                    Shapes.Part(PrimitiveType.Cube, "Coal Dust", Vector3.zero, new Vector3(1.03f, 1.05f, 1.02f), grubbySole, part.transform, false, 0.02f);
                    break;
            }
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's trainers are black with coal dust!",
            "Look at everyone's shoes.");
    }

    // Clue 5 (the trick): Mr. Fernandes's hands are black with soot
    static void BuildSootyHandsClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, RailwayPeople.Fernandes, "Clue - Sooty Hands", RailwayProps.Soot, 930);
        ClueBuilder.AddClue(clue.gameObject,
            "Mr. Fernandes's hands are black with soot from the coal. (But how big are his boots?)",
            "Look at everyone's hands.");
    }
}
