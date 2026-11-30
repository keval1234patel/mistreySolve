using UnityEngine;

// School puzzle 10 (hard): during break (11:00 to 11:20) Meera's science-fair volcano erupted all over the lab.
// Priya said she was in the library for the whole break, but she left at 11:05, slipped into the lab before
// Gopal locked it at 11:15, and poured in vinegar to see it fizz. Five clues: the vinegar bottle with paint
// fingerprints, Gopal's "locked at 11:15" sign, Priya's library book stamped 11:05, the chalk football score
// that proves Rohan and Aarav played all break, and pink foam on Priya's monitor badge.
// "Ask again": once the foam on her badge is found, Priya owns up.
public class VolcanoPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "Volcano/";
    const float F = SchoolBuilder.FloorY;

    static readonly Color VinegarBottle = new Color(0.85f, 0.9f, 0.8f);
    static readonly Color PaintBlue = new Color(0.2f, 0.45f, 0.95f);
    static readonly Color PaintYellow = new Color(1f, 0.85f, 0.15f);
    static readonly Color RedMarker = new Color(0.8f, 0.1f, 0.1f);

    public override string Title => "The Volcano Erupted Too Soon";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "Tomorrow is the Science Fair. But during break, Meera's volcano model erupted all over the science lab - " +
        "pink foam is everywhere! Someone poured vinegar into it.\n\n" +
        "Break was from 11:00 to 11:20. Find all 5 clues, and check everyone's times!";

    public override string Question => "Who made the volcano erupt?";

    public override string Culprit => SchoolPeople.Priya;

    public override string SolvedText =>
        "Correct! Priya left the library at 11:05, slipped into the lab before Gopal locked it at 11:15, and poured vinegar " +
        "into the volcano just to see it fizz. The pink foam on her badge and the paint on the bottle give her away!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Meera: return "Not Meera! It was her own volcano - she wanted it to win tomorrow.";
            case SchoolPeople.Rohan: return "Not Rohan! He played football with Aarav for the whole break - the chalk score on the playground wall shows it.";
            case SchoolPeople.Aarav: return "Not Aarav! He played football with Rohan for the whole break - the chalk score on the playground wall shows it.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Priya, new Vector3(0.4f, F, 1.5f)),
        new CastSpot(SchoolPeople.Meera, new Vector3(-0.6f, F, 6.9f)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(-6.5f, 0f, -4.0f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(-4.6f, 0f, -5.0f)),
    };

    // The player starts on the veranda in front of the lab door
    public override Vector3 PlayerStart => new Vector3(2.9f, F, 1.2f);
    public override float PlayerFacing => 0f;

    // Set up the school for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(11, 40); // just after break
        BuildEruption();

        // Paint on Priya's fingers from art class (not a clue on its own: it matches the bottle)
        Vector3 palm = RightPalm(scene, SchoolPeople.Priya);
        Blobs(Person(scene, SchoolPeople.Priya).transform, palm, new Vector3(0.05f, 0.04f, 0.08f), 5, 0.02f, PaintBlue, 0.6f, 101);
        Blobs(Person(scene, SchoolPeople.Priya).transform, palm + new Vector3(0f, 0f, 0.03f), new Vector3(0.04f, 0.03f, 0.05f), 3, 0.018f, PaintYellow, 0.6f, 102);

        // What each person says (in SchoolPuzzles/Resources/Volcano)
        SuspectNPC priya = Person(scene, SchoolPeople.Priya);
        Say(priya, "priya", "I was in the library for the whole break, from 11:00 to 11:20, reading about famous painters.");
        Say(Person(scene, SchoolPeople.Meera), "meera", "I left my volcano on the table at 11:00 and went to eat my snack. When I came back, it had already erupted!");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "I played football for the whole break. Ask Aarav!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "Rohan and I played football from 11:00 till the bell. We never stopped once!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildVinegarClue();
        BuildLabSignClue();
        BuildLibraryBookClue();
        BuildScoreClue();
        ClueObject badge = BuildFoamyBadgeClue(scene);

        // "Ask again": once the foam on her badge is found, Priya owns up
        SayAgain(priya, badge, "priya_again",
            "Okay... it was me. I just wanted to see it fizz! I'm so sorry, Meera. I'll help you make a new one.");
    }

    // Meera's volcano, erupted: pink foam over the model, dripping off the table and onto the floor
    static void BuildEruption()
    {
        SchoolBuilder.Volcano.gameObject.SetActive(false);
        SchoolProps.Volcano(null, SchoolBuilder.VolcanoSpot, true);

        Transform mess = new GameObject("Foam Mess").transform;
        Vector3 edge = new Vector3(SchoolBuilder.VolcanoSpot.x, SchoolBuilder.ScienceTableTop.y, SchoolBuilder.ScienceTableTop.z - 0.34f);
        for (int i = 0; i < 5; i++) // drips running over the front edge of the table
            Shapes.Part(PrimitiveType.Capsule, "Foam Drip", edge + new Vector3(-0.2f + i * 0.1f, -0.06f - (i % 2) * 0.04f, -0.02f), new Vector3(0.04f, 0.06f + (i % 3) * 0.02f, 0.03f), SchoolProps.FoamPink, mess, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Foam Puddle", new Vector3(edge.x, F + 0.006f, edge.z - 0.25f), new Vector3(0.7f, 0.003f, 0.45f), SchoolProps.FoamPink * 0.95f, mess, false, 0.6f);
        Blobs(mess, new Vector3(edge.x, F + 0.02f, edge.z - 0.25f), new Vector3(0.6f, 0.02f, 0.4f), 10, 0.05f, SchoolProps.FoamPink, 0.6f, 103);
    }

    // Clue 1: the vinegar bottle on the science table, with blue and yellow paint fingerprints on it
    static void BuildVinegarClue()
    {
        Vector3 spot = SchoolBuilder.ScienceTableTop + new Vector3(0.05f, 0f, -0.12f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Vinegar Bottle", null, spot, new Vector3(0.2f, 0.34f, 0.2f), new Vector3(0f, 0.14f, 0f));
        GameObject bottle = Shapes.Part(PrimitiveType.Cylinder, "Vinegar Bottle", new Vector3(0f, 0.1f, 0f), new Vector3(0.07f, 0.1f, 0.07f), VinegarBottle, clue, false, 0.95f);
        Shapes.SeeThrough(bottle, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Neck", new Vector3(0f, 0.22f, 0f), new Vector3(0.03f, 0.025f, 0.03f), VinegarBottle, clue, false, 0.95f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", new Vector3(0.05f, 0.005f, 0.04f), new Vector3(0.035f, 0.006f, 0.035f), new Color(0.85f, 0.15f, 0.15f), clue, false, 0.6f); // its cap, off, lying beside it
        Shapes.Part(PrimitiveType.Cylinder, "Label", new Vector3(0f, 0.1f, 0f), new Vector3(0.072f, 0.035f, 0.072f), Color.white, clue, false);
        Transform words = SchoolProps.OnSurface(clue, "Label Words", new Vector3(0f, 0.1f, -0.037f), Vector3.back);
        SchoolProps.Write(words, "VINEGAR", Vector2.zero, 0.014f, RedMarker);

        // Painty fingerprints round the bottle, where someone held it
        for (int i = 0; i < 4; i++)
        {
            float angle = (i * 70f - 40f) * Mathf.Deg2Rad;
            Vector3 print = new Vector3(Mathf.Sin(angle) * 0.037f, 0.06f + i * 0.03f, -Mathf.Cos(angle) * 0.037f);
            Shapes.Part(PrimitiveType.Sphere, "Paint Fingerprint", print, new Vector3(0.014f, 0.02f, 0.014f), i % 2 == 0 ? PaintBlue : PaintYellow, clue, false, 0.6f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "An open bottle of vinegar is standing next to the volcano. It has blue and yellow PAINT fingerprints on it - someone who had been painting held it!",
            "What made the volcano fizz? Look on the science table.");
    }

    // Clue 2: Gopal's sign by the lab door: the lab was locked at 11:15
    static void BuildLabSignClue()
    {
        Vector3 wallPoint = new Vector3(3.72f, F + 1.25f, SchoolBuilder.RoomFrontZ - 0.1f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Lab Sign", null, wallPoint + new Vector3(0f, 0f, -0.05f), new Vector3(0.42f, 0.34f, 0.1f), Vector3.zero);
        Transform sign = SchoolProps.OnSurface(clue, "Sign", new Vector3(0f, 0f, 0.05f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Sign Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.36f, 0.26f, 0.002f), Color.white, sign, false, 0.05f);
        for (int side = -1; side <= 1; side += 2) // two strips of tape holding it up
            Shapes.Part(PrimitiveType.Cube, "Tape", new Vector3(side * 0.14f, 0.12f, -0.0025f), new Vector3(0.08f, 0.025f, 0.001f), new Color(0.95f, 0.92f, 0.75f), sign, false);
        SchoolProps.Write(sign, "LAB LOCKED\nat 11:15\n- Gopal", Vector2.zero, 0.05f, RedMarker);

        ClueBuilder.AddClue(clue.gameObject,
            "A sign by the lab door, in Gopal's writing, says: \"LAB LOCKED at 11:15.\" So the volcano must have erupted before 11:15!",
            "Is there a sign near the lab door? Check the time on it.");
    }

    // Clue 3: Priya's new library book on the veranda bench, stamped "11:05"
    static void BuildLibraryBookClue()
    {
        Vector3 seat = SchoolBuilder.VerandaBenchSeat + new Vector3(0.2f, 0.017f, -0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Library Book", null, seat, new Vector3(0.48f, 0.1f, 0.34f), new Vector3(0f, 0.03f, 0f));
        string[] lines =
        {
            "SCHOOL LIBRARY",
            "Book: Famous Painters",
            "Issued to: Priya, 5B",
            "Date: 14 July",
            "Time: 11:05",
            "    [ ISSUED ]",
        };
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.002f, 0f), 0f, new Color(0.2f, 0.45f, 0.3f), lines, 0.015f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "Priya's new library book has a stamp inside: \"Issued to Priya - 11:05\". So Priya left the library at 11:05, not at 11:20!",
            "Priya says she was in the library all break. Does her library book agree?");
    }

    // Clue 4: the chalk football score on the playground wall: Rohan and Aarav played the whole break
    static void BuildScoreClue()
    {
        Vector3 wallPoint = new Vector3(SchoolBuilder.MinX + 0.13f, 1.25f, -4.2f); // between two wall pillars
        Transform clue = ClueBuilder.MakeClueArea("Clue - Chalk Score", null, wallPoint + new Vector3(0.05f, 0f, 0f), new Vector3(0.12f, 0.7f, 1.3f), Vector3.zero);
        Transform wall = SchoolProps.OnSurface(clue, "Chalk Writing", new Vector3(-0.05f, 0f, 0f), Vector3.right);
        SchoolProps.Write(wall, "BREAK MATCH\n11:00 - 11:20\nROHAN 3  AARAV 4\n(we never stopped!)", Vector2.zero, 0.1f, SchoolProps.ChalkWhite);

        ClueBuilder.AddClue(clue.gameObject,
            "Chalk on the playground wall says: \"BREAK MATCH 11:00 - 11:20. ROHAN 3, AARAV 4.\" Rohan and Aarav were playing football for the whole break!",
            "Rohan and Aarav say they played football. Did anyone keep the score?");
    }

    // Clue 5: a blob of pink foam stuck on Priya's monitor badge
    static ClueObject BuildFoamyBadgeClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, SchoolPeople.Priya, "Clue - Foamy Badge", SchoolPeople.PriyaBadge + new Vector3(0f, 0f, 0.05f), new Vector3(0.16f, 0.16f, 0.12f));
        Blobs(clue, new Vector3(0.01f, -0.01f, -0.04f), new Vector3(0.06f, 0.05f, 0.02f), 6, 0.025f, SchoolProps.FoamPink, 0.6f, 104);

        return ClueBuilder.AddClue(clue.gameObject,
            "There's a blob of pink foam stuck on Priya's monitor badge - the same pink foam as the volcano!",
            "Look closely at everyone. Is anyone wearing a bit of the eruption?");
    }
}
