using UnityEngine;

// Railway puzzle 18 (hard): the big station clock is 20 minutes FAST! Everybody rushed onto the platform far too early,
// and Lata ran out of chai. Mom moved it forward, because the family is ALWAYS late - she wanted them all ready for
// the 11:00 train in good time. Five clues:
//   1. Mr. Bose's log book: "9:00 clock checked - right. 10:00 clock 20 minutes FAST!" (times)
//   2. Mr. Bose's own pocket watch says 10:20, but the big clock says 10:40 (times)
//   3. the step ladder from the waiting room, standing under the clock, with a teal thread caught on it (Mom's teal dupatta)
//   4. Mom's list: "Train 11:00. We are ALWAYS late! Everyone on the platform by 10:30!!!" (why she did it)
//   5. the trick: Rohan's toy watch is wrong too - it's an hour behind (he never set it!)
// "Ask again": once the list is found, Mom owns up.
public class ClockRanFastPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "ClockRanFast/";

    static readonly Color DupattaTeal = new Color(0.1f, 0.55f, 0.55f);
    static readonly Color LadderWood = new Color(0.65f, 0.48f, 0.3f);

    public override string Title => "The Clock That Ran Fast";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "The big station clock is 20 minutes FAST! Everybody rushed onto the platform much too early for the 11:00 train, " +
        "and Lata ran out of chai. Mr. Bose checked the clock at 9:00 and it was right - so somebody moved it after that.\n\n" +
        "Who made the clock run fast? Find all 5 clues, and look carefully at the times!";

    public override string Question => "Who moved the station clock forward?";

    public override string Culprit => RailwayPeople.Mom;

    public override string SolvedText =>
        "Correct! The family is ALWAYS late, so Mom climbed the step ladder and moved the big clock forward 20 minutes, to make " +
        "sure everyone was ready for the 11:00 train in good time. It worked a little TOO well! She says sorry to Mr. Bose, and " +
        "he puts the clock right - and gives the family a special prize for being the earliest passengers ever.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Bose: return "Not Mr. Bose! He's the one who found the clock was wrong - and his own pocket watch shows the right time.";
            case RailwayPeople.Rohan: return "Not Rohan! His toy watch is wrong too, but it's an hour BEHIND - he just never set it. And he can't reach the clock.";
            case RailwayPeople.Lata: return "Not Lata! She ran out of chai because everyone came early - the last thing she wanted!";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Mom, InWaitingRoom),
        new CastSpot(RailwayPeople.Bose, AtOfficeDoor),
        new CastSpot(RailwayPeople.Rohan, AtTrolley),
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The big clock shows 10:40 - it is really 10:20
        RailwayBuilder.SetClockTime(10, 40);

        // What each person says (in RailwayPuzzles/Resources/ClockRanFast)
        SuspectNPC mom = Person(scene, RailwayPeople.Mom);
        Say(mom, "mom", "I've been here in the waiting room since 9:30, counting our bags. Isn't it lovely to be early for once?");
        Say(Person(scene, RailwayPeople.Bose), "bose", "At 9:00 my clock was perfect. At 10:00 it was 20 minutes fast! Somebody has been fiddling with it.");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "My watch says 9:20. Is that wrong? I never know how to set it.");
        Say(Person(scene, RailwayPeople.Lata), "lata", "Everyone came running for the train so early, I sold all my chai! At about 9:45 I saw somebody on a ladder under the clock, but the steam was in my eyes.");

        // The 5 clues (the Hints panel lists them in this order)
        BuildLogBookClue();
        BuildPocketWatchClue();
        BuildLadderClue();
        ClueObject list = BuildListClue();
        BuildToyWatchClue(scene);

        // "Ask again": once the list is found, Mom owns up
        SayAgain(mom, list, "mom_again", "Oh dear, you found my list! Yes, I moved the clock forward. Our family is ALWAYS late, and I didn't want us to miss the train!");
    }

    // Clue 1: Mr. Bose's log book on the ticket window's ledge
    static void BuildLogBookClue()
    {
        Vector3 spot = RailwayBuilder.TicketLedgeTop + new Vector3(0.2f, 0.002f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Log Book", null, spot, new Vector3(0.5f, 0.2f, 0.35f), new Vector3(0f, 0.05f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 0f, new Vector2(0.28f, 0.22f), "STATION LOG\n9:00 clock checked - RIGHT\n10:00 clock 20 minutes\nFAST!!\n- Bose", 0.016f, new Color(0.1f, 0.2f, 0.5f));

        ClueBuilder.AddClue(clue.gameObject,
            "Mr. Bose's log book: \"9:00 clock checked - RIGHT. 10:00 clock 20 minutes FAST!!\" So somebody moved the clock between 9:00 and 10:00.",
            "Look at the little shelf under the ticket window.");
    }

    // Clue 2: Mr. Bose's own pocket watch, which shows the real time: 10:20 (the big clock says 10:40)
    static void BuildPocketWatchClue()
    {
        Vector3 spot = RailwayBuilder.WhistleHook + new Vector3(0f, -0.22f, 0.08f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Pocket Watch", null, spot, new Vector3(0.35f, 0.4f, 0.25f), Vector3.zero);
        Shapes.Part(PrimitiveType.Cube, "Watch Chain Brass", new Vector3(0f, 0.12f, 0f), new Vector3(0.006f, 0.18f, 0.006f), new Color(0.95f, 0.75f, 0.3f), clue, false, 0.9f);
        SchoolProps.BuildWallClock(clue, Vector3.zero, Vector3.forward, 0.06f, 10, 20);
        Shapes.Part(PrimitiveType.Cylinder, "Watch Case Brass", new Vector3(0f, 0f, -0.006f), new Vector3(0.14f, 0.01f, 0.14f), new Color(0.95f, 0.75f, 0.3f), new Vector3(90f, 0f, 0f), clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "Mr. Bose's own pocket watch, hanging on its hook, shows 10:20. But the big station clock says 10:40 - it's 20 minutes FAST!",
            "Look at the hooks by the station master's door. Then compare with the big clock.");
    }

    // Clue 3: the waiting room's step ladder, standing right under the big clock, with a teal thread caught on a step
    static void BuildLadderClue()
    {
        Vector3 foot = new Vector3(RailwayBuilder.ClockCentre.x - 0.2f, 0f, RailwayBuilder.ClockCentre.z - 0.7f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Step Ladder", null, foot, new Vector3(0.8f, 2.0f, 0.9f), new Vector3(0f, 1.0f, 0f));
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Ladder Rail Wood", new Vector3(side * 0.25f, 0.9f, -0.15f), new Vector3(0.05f, 1.85f, 0.05f), LadderWood, new Vector3(-10f, 0f, 0f), clue, false, 0.3f);
            Shapes.Part(PrimitiveType.Cube, "Ladder Back Wood", new Vector3(side * 0.25f, 0.85f, 0.25f), new Vector3(0.05f, 1.75f, 0.05f), LadderWood, new Vector3(12f, 0f, 0f), clue, false, 0.3f);
        }
        for (int step = 0; step < 4; step++)
            Shapes.Part(PrimitiveType.Cube, "Ladder Step Wood", new Vector3(0f, 0.35f + step * 0.42f, -0.17f + step * 0.075f), new Vector3(0.55f, 0.04f, 0.14f), LadderWood, clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Teal Thread", new Vector3(0.15f, 1.12f, -0.03f), new Vector3(0.005f, 0.12f, 0.005f), DupattaTeal, new Vector3(0f, 0f, 25f), clue, false, 0.2f);
        Transform label = SchoolProps.OnSurface(clue, "Ladder Label", new Vector3(0f, 0.6f, -0.2f), Vector3.back);
        SchoolProps.Write(label, "WAITING ROOM", Vector2.zero, 0.03f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "The WAITING ROOM's step ladder is standing right under the big clock! A long TEAL thread is caught on one of its steps - like a thread from a teal scarf.",
            "Look under the big hanging station clock.");
    }

    // Clue 4: Mom's list, left on a waiting-room bench
    static ClueObject BuildListClue()
    {
        Vector3 seat = RailwayBuilder.WaitingBenches[2] + new Vector3(0.2f, RailwayBuilder.BenchSeatY + 0.003f, 0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Mom's List", null, seat, new Vector3(0.45f, 0.2f, 0.45f), new Vector3(0f, 0.05f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 0f, new Vector2(0.25f, 0.3f), "TRAIN 11:00!\nWe are ALWAYS late!\nEveryone on the\nplatform by 10:30!!!\nPlan: make the clock\nhelp us :)", 0.017f, DupattaTeal);

        return ClueBuilder.AddClue(clue.gameObject,
            "A list in teal ink: \"TRAIN 11:00! We are ALWAYS late! Everyone on the platform by 10:30!!! Plan: make the clock help us :)\"",
            "Look on the benches in the waiting room.");
    }

    // Clue 5 (the trick): Rohan's toy watch is wrong too - an hour behind
    static void BuildToyWatchClue(PuzzleScene scene)
    {
        Vector3 palm = RightPalm(scene, RailwayPeople.Rohan);
        Transform clue = ClueOnPerson(scene, RailwayPeople.Rohan, "Clue - Toy Watch", palm + new Vector3(0f, 0.09f, 0f), new Vector3(0.2f, 0.2f, 0.2f));
        Shapes.Part(PrimitiveType.Cylinder, "Watch Strap Paint", Vector3.zero, new Vector3(0.075f, 0.02f, 0.075f), new Color(0.2f, 0.6f, 0.9f), clue, false, 0.4f);
        SchoolProps.BuildWallClock(clue, new Vector3(0f, 0f, 0.04f), Vector3.forward, 0.025f, 9, 20);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's toy watch says 9:20 - that's wrong too! But it's an hour BEHIND, not 20 minutes fast. (Has he ever set it?)",
            "Look at everyone's wrists.");
    }
}
