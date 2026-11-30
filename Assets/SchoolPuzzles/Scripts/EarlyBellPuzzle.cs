using UnityEngine;

// School puzzle 9 (hard): the lunch bell rang at 12:40, twenty minutes early. Gopal rang it - by the veranda
// clock, as always - but Aarav had climbed on a chair at 11:00 and moved that clock 20 minutes forward,
// so his big football match would start early. Five clues: the two clocks that don't agree, the chair under
// the clock with football-boot marks, Gopal's bell register, Mrs. Sharma's spoiled test, and Aarav's note.
// "Ask again": once the chair is found, Gopal remembers seeing Aarav on it.
public class EarlyBellPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "EarlyBell/";
    const float F = SchoolBuilder.FloorY;

    // The real time now, and the time the veranda clock shows (20 minutes fast)
    const int NowHours = 1, NowMinutes = 5;
    const int VerandaClockMinutes = 25;

    static readonly Color BootDust = new Color(0.55f, 0.45f, 0.33f);
    static readonly Color RegisterCover = new Color(0.45f, 0.15f, 0.12f);
    static readonly Color RedPen = new Color(0.85f, 0.1f, 0.1f);

    // Where the chair stands, right under the veranda clock
    static readonly Vector3 ChairSpot = new Vector3(SchoolBuilder.VerandaClockCentre.x, F, 2.45f);

    public override string Title => "The Bell Rang Early";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "Ding! Ding! Ding! Today the lunch bell rang at 12:40 - twenty minutes early! Everyone ran out to eat, " +
        "and Mrs. Sharma's maths test was spoiled.\n\n" +
        "Gopal always rings the bell. But did he really get it wrong? Find all 5 clues, and think about the times!";

    public override string Question => "Who made the bell ring early?";

    public override string Culprit => SchoolPeople.Aarav;

    public override string SolvedText =>
        "Correct! At 11:00 Aarav climbed on a chair and moved the veranda clock 20 minutes forward, so lunch - and his big " +
        "football match - would start early. Gopal rang the bell by that clock, just like every day!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Gopal: return "Not Gopal! He rang the bell when the veranda clock said 1:00 - but somebody had moved that clock 20 minutes forward. Who climbed on the chair?";
            case SchoolPeople.Rohan: return "Not Rohan! The note about the big match is in Aarav's writing - and ask Gopal again about the chair.";
            case SchoolPeople.Sharma: return "Not Mrs. Sharma! The early bell spoiled her own maths test.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Gopal, new Vector3(4.2f, F, 1.6f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(-1.5f, 0f, -4.5f)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(0.8f, 0f, -3.8f)),
        new CastSpot(SchoolPeople.Sharma, new Vector3(-5.6f, F, 1.6f)),
    };

    // The player starts on the veranda, looking east at the bell and the veranda clock
    public override Vector3 PlayerStart => new Vector3(1.5f, F, 1.5f);
    public override float PlayerFacing => 90f;

    // Set up the school for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(NowHours, NowMinutes);
        SchoolBuilder.VerandaClock.Set(NowHours, VerandaClockMinutes); // 20 minutes fast!
        SchoolProps.Football(null, new Vector3(-1.1f, 0.11f, -4.1f)); // the match ball, at Aarav's feet

        // What each person says (in SchoolPuzzles/Resources/EarlyBell)
        SuspectNPC gopal = Person(scene, SchoolPeople.Gopal);
        Say(gopal, "gopal", "I rang the lunch bell at one o'clock sharp, like every day. I always look at the veranda clock!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "I was in class all morning! Then at lunch we had a big football match, of course.");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "The match was brilliant! But I didn't touch any clock. I'm too short to reach it anyway.");
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "The bell rang at 12:40 by my watch. My maths test still had twenty minutes to go!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildClocksClue();
        ClueObject chair = BuildChairClue();
        BuildRegisterClue();
        BuildTestPapersClue();
        BuildMatchNoteClue();

        // "Ask again": once the chair is found, Gopal remembers who was standing on it
        SayAgain(gopal, chair, "gopal_again",
            "Wait... now I remember! At 11:00 I saw Aarav standing on a chair by the clock. He said he was cleaning it!");
    }

    // Clue 1: the veranda clock says 1:25, but the clock in Class 5B says 1:05
    static void BuildClocksClue()
    {
        Vector3 clock = SchoolBuilder.VerandaClockCentre;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Two Clocks", null, clock + new Vector3(0f, 0f, -0.08f), new Vector3(0.55f, 0.55f, 0.14f), Vector3.zero);

        ClueBuilder.AddClue(clue.gameObject,
            "The veranda clock says 1:25 - but the clock in Class 5B says 1:05! The veranda clock is 20 minutes fast. Someone has moved its hands.",
            "Compare the veranda clock with the clock in Class 5B.");
    }

    // Clue 2: a chair right under the clock, with dusty football-boot stud marks on its seat
    static ClueObject BuildChairClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Chair Under the Clock", null, ChairSpot, new Vector3(0.55f, 1.0f, 0.55f), new Vector3(0f, 0.5f, 0f));
        SchoolProps.Chair(clue, Vector3.zero, 180f, new Color(0.55f, 0.36f, 0.2f));

        // Two boot prints on the seat: a dusty outline with rows of round stud marks
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 boot = new Vector3(side * 0.09f, 0.472f, 0.02f);
            Shapes.Part(PrimitiveType.Sphere, "Dusty Boot Print", boot, new Vector3(0.08f, 0.002f, 0.24f), BootDust, clue, false, 0.05f);
            for (int s = 0; s < 6; s++)
                Shapes.Part(PrimitiveType.Cylinder, "Stud Mark", boot + new Vector3((s % 2 - 0.5f) * 0.035f, 0.002f, -0.08f + (s / 2) * 0.07f), new Vector3(0.018f, 0.001f, 0.018f), BootDust * 0.6f, clue, false);
        }

        return ClueBuilder.AddClue(clue.gameObject,
            "A chair is standing right under the veranda clock. On its seat are dusty boot marks with little round dots - the studs of football boots!",
            "The veranda clock hangs up high. How could someone reach it?");
    }

    // Clue 3: Gopal's bell register on a little table by the bell
    static void BuildRegisterClue()
    {
        Vector3 table = new Vector3(3.75f, F, 2.55f);
        Color wood = new Color(0.5f, 0.32f, 0.18f);
        Shapes.Part(PrimitiveType.Cube, "Register Table", table + new Vector3(0f, 0.36f, 0f), new Vector3(0.5f, 0.72f, 0.38f), wood, null, true, 0.3f);
        Vector3 top = table + new Vector3(0f, 0.72f, 0f);

        Transform clue = ClueBuilder.MakeClueArea("Clue - Bell Register", null, top, new Vector3(0.48f, 0.1f, 0.36f), new Vector3(0f, 0.03f, 0f));
        string[] lines =
        {
            "BELL REGISTER - 14 July",
            "Assembly bell   9:00",
            "Break bell     11:00",
            "Break over     11:20",
            "Lunch bell      1:00",
            "(by the veranda clock)",
            "          - Gopal",
        };
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.002f, 0f), 0f, RegisterCover, lines, 0.015f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "Gopal's bell register says: \"Lunch bell 1:00 - by the veranda clock.\" Gopal always rings the bell by the veranda clock!",
            "Gopal writes down every bell he rings. Read his register by the bell.");
    }

    // Clue 4: Mrs. Sharma's maths test papers on her desk in Class 5B
    static void BuildTestPapersClue()
    {
        Vector3 spot = SchoolBuilder.TeacherDeskTop + new Vector3(0.18f, 0f, -0.18f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Test Papers", null, spot, new Vector3(0.26f, 0.08f, 0.3f), new Vector3(0f, 0.02f, 0f));
        for (int i = 0; i < 4; i++) // a pile of test papers, the top one with her note
            Shapes.Part(PrimitiveType.Cube, "Test Paper", new Vector3(0.004f * i, 0.001f + i * 0.0015f, -0.003f * i), new Vector3(0.21f, 0.0015f, 0.28f), SchoolProps.Paper, new Vector3(0f, i * 3f, 0f), clue, false, 0.05f);
        SchoolProps.Note(clue, new Vector3(0f, 0.008f, 0f), -90f, new Vector2(0.21f, 0.27f),
            "MATHS TEST - 5B\n\nStarted: 12:15\nStopped by the bell\nat 12:40 (my watch!)\n\n20 minutes too early!\n- Mrs. Sharma", 0.016f, RedPen);

        ClueBuilder.AddClue(clue.gameObject,
            "Mrs. Sharma's maths test papers say: \"Started 12:15. Stopped by the bell at 12:40 (my watch!) - 20 minutes too early!\"",
            "Check the papers on the teacher's desk in Class 5B.");
    }

    // Clue 5: Aarav's note about the big match, on the veranda bench next to his bag
    static void BuildMatchNoteClue()
    {
        Vector3 seat = SchoolBuilder.VerandaBenchSeat + new Vector3(0.25f, 0.017f, -0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Match Note", null, seat, new Vector3(0.3f, 0.1f, 0.3f), new Vector3(0f, 0.02f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 0f, new Vector2(0.2f, 0.16f), "BIG MATCH at lunch!\n5B vs 5A\nBe there EARLY!!\n- Aarav", 0.02f, SchoolProps.Ink);
        SchoolProps.SchoolBag(null, SchoolBuilder.VerandaBenchSeat + new Vector3(-0.35f, 0.017f, 0f), 180f, new Color(0.2f, 0.5f, 0.3f));

        ClueBuilder.AddClue(clue.gameObject,
            "A note in Aarav's handwriting is lying on the bench: \"BIG MATCH at lunch! 5B vs 5A. Be there EARLY!!\"",
            "Look on the veranda benches. Has someone left a note?");
    }
}
