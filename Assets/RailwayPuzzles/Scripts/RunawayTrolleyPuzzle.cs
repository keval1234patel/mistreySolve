using UnityEngine;

// Railway puzzle 16 (medium): the luggage trolley rolled all the way down the platform and CRASHED into the bookstall -
// comics everywhere! Mr. Bose moved it to sweep underneath and forgot to put the brake back on. Five clues:
//   1. the trolley's brake lever is up: BRAKE OFF
//   2. a clean, swept patch where the trolley used to stand, with a broom lying there
//   3. long wheel marks in the dust, from that patch down the platform
//   4. Mr. Bose's list of jobs on a bench: "9:00 sweep under the luggage trolley"
//   5. the trick: Rohan's cricket ball is lying on the trolley (it rolled there after the crash)
public class RunawayTrolleyPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "RunawayTrolley/";

    static readonly Vector3 CrashSpot = new Vector3(12.6f, 0f, -4.15f);   // where the trolley ended up, against the bookstall
    static readonly Color Dust = new Color(0.6f, 0.58f, 0.54f);

    public override string Title => "The Runaway Trolley";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "CRASH! The luggage trolley rolled all by itself, all the way down the platform - and smashed into the bookstall! " +
        "There are comics everywhere. Luckily, nobody was hurt.\n\n" +
        "Who let the trolley run away? Find all 5 clues - and be careful, one clue might trick you!";

    public override string Question => "Who let the trolley run away?";

    public override string Culprit => RailwayPeople.Bose;

    public override string SolvedText =>
        "Correct! Mr. Bose moved the luggage trolley at 9:00 to sweep underneath it - and forgot to put the brake back on! When " +
        "the train puffed, the trolley rolled all the way down the platform and into the bookstall. He picks up every comic, and paints " +
        "a big sign on the trolley: BRAKE ON!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Rohan: return "Not Rohan! His cricket ball rolled onto the trolley AFTER the crash - but the broom and the list of jobs belong to somebody else.";
            case RailwayPeople.Meera: return "Not Meera! She was reading comics at the bookstall when the trolley crashed into it.";
            case RailwayPeople.Dad: return "Not Dad! He was reading his newspaper under the clock - and the jobs list isn't in his writing.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Bose, AtOfficeDoor),
        new CastSpot(RailwayPeople.Rohan, AtCarriageS2),
        new CastSpot(RailwayPeople.Meera, new Vector3(14.6f, 0f, -2.4f)),
        new CastSpot(RailwayPeople.Dad, UnderTheClock),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The trolley has rolled away and crashed into the bookstall, scattering the comics
        RailwayBuilder.LuggageTrolley.SetPositionAndRotation(CrashSpot, Quaternion.Euler(0f, 14f, 0f));
        Color[] covers = { new Color(0.85f, 0.2f, 0.2f), new Color(0.2f, 0.5f, 0.85f), new Color(0.95f, 0.8f, 0.2f), new Color(0.3f, 0.7f, 0.35f) };
        for (int i = 0; i < 9; i++)
            Shapes.Part(PrimitiveType.Cube, "Comic Paper", new Vector3(11.4f + i * 0.33f, 0.006f, -3.5f + Mathf.Sin(i * 2.1f) * 0.35f), new Vector3(0.22f, 0.006f, 0.3f), covers[i % covers.Length], new Vector3(0f, i * 47f, 0f), null, false, 0.3f);

        // What each person says (in RailwayPuzzles/Resources/RunawayTrolley)
        Say(Person(scene, RailwayPeople.Bose), "bose", "A runaway trolley on MY platform? Shocking! I've been busy in my office all morning, doing important paperwork.");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "My cricket ball! It rolled away, and now it's on the trolley. I didn't push it, honest!");
        Say(Person(scene, RailwayPeople.Meera), "meera", "I was reading comics when it came rolling down the platform. CRASH! Comics everywhere!");
        Say(Person(scene, RailwayPeople.Dad), "dad", "I heard it rumble right past me. It must have rolled all the way from the far end!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildBrakeClue();
        BuildSweptPatchClue();
        BuildWheelMarksClue();
        BuildJobsListClue();
        BuildBallClue();
    }

    // Clue 1: the trolley's red brake lever is pointing up: BRAKE OFF
    static void BuildBrakeClue()
    {
        Transform trolley = RailwayBuilder.LuggageTrolley;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Brake Off", trolley, new Vector3(-0.85f, 0.3f, 0.35f), new Vector3(0.4f, 0.6f, 0.35f), Vector3.zero);
        Shapes.Part(PrimitiveType.Cube, "Brake Lever Paint", new Vector3(0f, 0.15f, 0f), new Vector3(0.04f, 0.35f, 0.04f), new Color(0.85f, 0.15f, 0.15f), new Vector3(0f, 0f, 10f), clue, false, 0.5f);
        Transform words = SchoolProps.OnSurface(clue, "Brake Words", new Vector3(0f, -0.08f, -0.09f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Brake Plate", new Vector3(0f, 0f, -0.001f), new Vector3(0.22f, 0.12f, 0.003f), Color.white, words, false, 0.3f);
        SchoolProps.Write(words, "UP = OFF\nDOWN = ON", Vector2.zero, 0.025f, Color.black).transform.localPosition += new Vector3(0f, 0f, -0.002f);

        ClueBuilder.AddClue(clue.gameObject,
            "The trolley's red BRAKE lever is pointing UP. The little sign says \"UP = OFF\". Somebody forgot to put the brake on!",
            "Look at the luggage trolley, by the handle end.");
    }

    // Clue 2: a clean, swept patch in the dusty floor where the trolley used to stand, and a broom lying there
    static void BuildSweptPatchClue()
    {
        Vector3 spot = RailwayBuilder.TrolleySpot;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Swept Patch", null, spot, new Vector3(2.6f, 0.3f, 1.6f), new Vector3(0f, 0.08f, 0f));
        for (int side = -1; side <= 1; side += 2) // dust left round the edges of the clean patch
        {
            Shapes.Part(PrimitiveType.Cube, "Dust", new Vector3(0f, 0.004f, side * 0.6f), new Vector3(2.2f, 0.003f, 0.25f), Dust, clue, false, 0.05f);
            Shapes.Part(PrimitiveType.Cube, "Dust", new Vector3(side * 1.05f, 0.004f, 0f), new Vector3(0.2f, 0.003f, 1.4f), Dust, clue, false, 0.05f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Broom Handle Wood", new Vector3(0.2f, 0.03f, 0.3f), new Vector3(0.03f, 0.6f, 0.03f), new Color(0.6f, 0.45f, 0.28f), new Vector3(0f, 0f, 90f), clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Broom Bristles", new Vector3(-0.5f, 0.04f, 0.3f), new Vector3(0.12f, 0.08f, 0.3f), new Color(0.8f, 0.7f, 0.45f), clue, false, 0.1f);

        ClueBuilder.AddClue(clue.gameObject,
            "Where the trolley usually stands, there's a neat SWEPT patch with dust all round it, and a BROOM lying on the floor. Somebody was sweeping under the trolley!",
            "Look at the place at the west end where the luggage trolley usually stands.");
    }

    // Clue 3: long wheel marks in the dust, rolling away from the swept patch down the platform
    static void BuildWheelMarksClue()
    {
        Vector3 from = RailwayBuilder.TrolleySpot + new Vector3(1.0f, 0f, 0f), to = new Vector3(-9f, 0f, -2.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wheel Marks", null, (from + to) / 2f, new Vector3(6.4f, 0.2f, 1.4f), new Vector3(0f, 0.05f, 0f));
        for (int side = -1; side <= 1; side += 2)
            CarnivalProps.Piece(clue, "Wheel Mark", from - (from + to) / 2f + new Vector3(0f, 0.004f, side * 0.42f), to - (from + to) / 2f + new Vector3(0f, 0.004f, side * 0.42f), 0.04f, Dust * 0.7f, 0.05f);

        ClueBuilder.AddClue(clue.gameObject,
            "Two long WHEEL MARKS in the dust, side by side, rolling away from the swept patch... all the way down the platform.",
            "Look at the floor going east from where the trolley usually stands.");
    }

    // Clue 4: Mr. Bose's list of jobs, on the bench at the west end
    static void BuildJobsListClue()
    {
        Vector3 seat = RailwayBuilder.PlatformBenches[0] + new Vector3(-0.3f, RailwayBuilder.BenchSeatY + 0.003f, 0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Jobs List", null, seat, new Vector3(0.45f, 0.2f, 0.45f), new Vector3(0f, 0.05f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 0f, new Vector2(0.24f, 0.3f), "STATION MASTER'S JOBS\n8:30 open ticket office\n9:00 sweep under the\nluggage trolley\n9:30 polish the clock", 0.016f, new Color(0.1f, 0.2f, 0.5f));

        ClueBuilder.AddClue(clue.gameObject,
            "A list of jobs, signed \"Station Master\": \"8:30 open ticket office. 9:00 sweep under the luggage trolley. 9:30 polish the clock.\"",
            "Look on the bench at the west end of the platform.");
    }

    // Clue 5 (the trick): Rohan's cricket ball, lying on the crashed trolley
    static void BuildBallClue()
    {
        Transform trolley = RailwayBuilder.LuggageTrolley;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Ball on the Trolley", trolley, new Vector3(0.4f, RailwayBuilder.TrolleyDeckY + 0.036f, -0.1f), new Vector3(0.3f, 0.3f, 0.3f), Vector3.zero);
        PeopleBuilder.BuildCricketBall(clue, Vector3.zero);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's red CRICKET BALL is lying on the crashed trolley! Was Rohan playing with the trolley...? (Or did his ball just roll there AFTER the crash?)",
            "Look on top of the luggage trolley.");
    }
}
