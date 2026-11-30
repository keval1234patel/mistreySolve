using UnityEngine;

// School puzzle 1 (easy): a big cat with glasses ("MRS. MEOW") is drawn on the Class 5B blackboard.
// Priya, the class monitor, drew it while practising for the art competition. Three clues point at her:
// chalk dust on her fingers, the same cat in her sketchbook, and coloured chalk in her pencil box.
public class BlackboardPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "Blackboard/";
    const float F = SchoolBuilder.FloorY;

    // Colours of the chalk used for the drawing
    static readonly Color ChalkPink = new Color(1f, 0.55f, 0.75f);
    static readonly Color ChalkYellow = new Color(1f, 0.9f, 0.35f);

    // Priya's desk: front row but one, south column
    static readonly Vector3 PriyasDesk = SchoolBuilder.DeskTop(1, 0);

    public override string Title => "Who Drew on the Blackboard?";

    public override string Story =>
        "When Mrs. Sharma walked into Class 5B this morning, she stopped and stared. Someone has drawn a big cat " +
        "with round glasses on the blackboard - and written \"MRS. MEOW\" under it!\n\n" +
        "Find all 3 clues to find out who did it.";

    public override string Question => "Who drew on the blackboard?";

    public override string Culprit => SchoolPeople.Priya;

    public override string SolvedText =>
        "Correct! Priya came in early to practise for the art competition and drew her cat on the big blackboard. " +
        "The chalk on her fingers and the same cat in her sketchbook give her away!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Rohan: return "Not Rohan! His hands are clean, and he came in after the bell.";
            case SchoolPeople.Meera: return "Not Meera! There is no chalk on her hands.";
            case SchoolPeople.Aarav: return "Not Aarav! He was playing football before school, and his hands have no chalk dust.";
            default: return WrongText;
        }
    }

    // Who is in this puzzle and where they stand (in the aisles between the desks)
    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Priya, new Vector3(-8.6f, F, SchoolBuilder.SouthAisleStandZ)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(-6.0f, F, SchoolBuilder.NorthAisleStandZ)),
        new CastSpot(SchoolPeople.Meera, new Vector3(-7.1f, F, SchoolBuilder.SouthAisleStandZ)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(-3.9f, F, 9.0f)),
    };

    public override Vector3 PlayerStart => SchoolBuilder.ClassroomStart;
    public override float PlayerFacing => SchoolBuilder.ClassroomStartFacing;

    // Set up the classroom for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(8, 50); // early in the morning, before lessons
        DrawOnBlackboard();

        // What each person says (in SchoolPuzzles/Resources/Blackboard)
        Say(Person(scene, SchoolPeople.Priya), "priya", "As class monitor, I'm always the first one in the classroom. But I didn't draw anything!");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "I came in after the bell. The cat was already on the board!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "Priya loves drawing cats. But she's the monitor. She would never do that... would she?");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "I was playing football before school. Ask anyone!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildChalkyHandsClue(scene);
        BuildSketchbookClue();
        BuildPencilBoxClue();
    }

    // The drawing: a big pink cat with yellow glasses, "MRS. MEOW" under it, and a few yellow stars
    static void DrawOnBlackboard()
    {
        Transform board = SchoolBuilder.Blackboard;
        SchoolProps.DrawCatWithGlasses(board, new Vector2(0.2f, 0.08f), 0.75f, ChalkPink, ChalkYellow, 0.025f);
        SchoolProps.Write(board, "MRS. MEOW", new Vector2(0.2f, -0.43f), 0.14f, ChalkPink);
        for (int i = 0; i < 3; i++)
        {
            Vector2 star = new Vector2(-1.1f + i * 0.35f, 0.3f - (i % 2) * 0.2f);
            SchoolProps.Line(board, star + new Vector2(-0.06f, 0f), star + new Vector2(0.06f, 0f), 0.018f, ChalkYellow);
            SchoolProps.Line(board, star + new Vector2(0f, -0.06f), star + new Vector2(0f, 0.06f), 0.018f, ChalkYellow);
        }
    }

    // The bright pink of the chalk dust on Priya's hand (stronger than the drawing, so it is easy to see on skin)
    static readonly Color ChalkDustPink = new Color(1f, 0.38f, 0.68f);

    // Clue 1: Priya's hand is covered in bright pink chalk dust (with a little yellow), her fingertips are
    // bright pink, and there are pink finger smudges on her pinafore where she wiped her hand
    static void BuildChalkyHandsClue(PuzzleScene scene)
    {
        Vector3 palm = RightPalm(scene, SchoolPeople.Priya);
        Transform clue = ClueOnPerson(scene, SchoolPeople.Priya, "Clue - Chalky Fingers", palm + new Vector3(0f, 0f, 0.04f), new Vector3(0.2f, 0.2f, 0.3f));
        Vector3 hand = new Vector3(0f, 0f, -0.04f); // the palm, measured from the middle of the clue area

        // Chalk dust all over the palm and fingers (her hand points forward, fingers stacked one above another)
        Blobs(clue, hand + new Vector3(0f, 0f, 0.03f), new Vector3(0.05f, 0.07f, 0.14f), 20, 0.035f, ChalkDustPink, 0.05f, 31);
        Blobs(clue, hand + new Vector3(0f, 0.01f, 0.02f), new Vector3(0.045f, 0.05f, 0.08f), 6, 0.025f, ChalkYellow, 0.05f, 32);

        // Every fingertip dipped in pink, like she has been drawing with them
        for (int finger = 0; finger < 4; finger++)
            Shapes.Part(PrimitiveType.Sphere, "Pink Fingertip", hand + new Vector3(0f, 0.027f - finger * 0.018f, 0.085f), Vector3.one * 0.03f, ChalkDustPink, clue, false, 0.05f);

        // Pink finger smudges on the front of her pinafore, where she wiped her hand
        Transform priya = Person(scene, SchoolPeople.Priya).transform;
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Sphere, "Chalk Smudge", new Vector3(0.03f + i * 0.035f, 1.1f - i * 0.025f, 0.131f), new Vector3(0.025f, 0.07f, 0.006f), ChalkDustPink, new Vector3(0f, 0f, -15f), priya, false, 0.05f);

        ClueBuilder.AddClue(clue.gameObject,
            "Priya's hand is covered in bright pink chalk dust, and her fingertips are pink too - the same pink as the drawing on the blackboard! There are pink finger smudges on her pinafore as well.",
            "Look at everyone's hands. Who has been using chalk?");
    }

    // Clue 2: Priya's sketchbook, open on her desk, with the very same cat drawn inside
    static void BuildSketchbookClue()
    {
        Vector3 spot = PriyasDesk + new Vector3(0f, 0f, 0.22f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sketchbook", null, spot, new Vector3(0.4f, 0.12f, 0.5f), new Vector3(0f, 0.04f, 0f));

        // The open book lies flat; the top of its pages points west, so it reads the right way up from the bench
        Transform book = SchoolProps.FlatOn(clue, "Sketchbook", new Vector3(0f, 0.002f, 0f), -90f);
        Shapes.Part(PrimitiveType.Cube, "Sketchbook Cover", new Vector3(0f, 0f, -0.003f), new Vector3(0.44f, 0.3f, 0.006f), new Color(0.2f, 0.55f, 0.55f), book, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Sketch Pages", new Vector3(0f, 0f, -0.009f), new Vector3(0.42f, 0.28f, 0.006f), SchoolProps.Paper, book, false, 0.05f);
        Transform pages = new GameObject("Pages").transform;
        pages.SetParent(book, false);
        pages.localPosition = new Vector3(0f, 0f, -0.012f);
        SchoolProps.Line(pages, new Vector2(0f, -0.14f), new Vector2(0f, 0.14f), 0.003f, SchoolProps.PencilGrey, 0.001f); // the fold
        SchoolProps.Write(pages, "PRIYA'S\nSKETCHBOOK\n\nArt Competition\npractice", new Vector2(-0.105f, 0f), 0.022f, SchoolProps.Ink);
        SchoolProps.DrawCatWithGlasses(pages, new Vector2(0.105f, -0.005f), 0.12f, ChalkPink * 0.9f, ChalkYellow * 0.9f, 0.004f);
        SchoolProps.Write(pages, "Mrs. Meow", new Vector2(0.105f, -0.105f), 0.018f, ChalkPink * 0.8f);

        ClueBuilder.AddClue(clue.gameObject,
            "Priya's sketchbook is open on her desk. Inside is the very same cat with big round glasses - and it says \"Mrs. Meow\"!",
            "Some books on the desks have drawings in them. Look for one!");
    }

    // Clue 3: Priya's pencil box, full of pink and yellow chalk (the pink piece is worn down to a stub)
    static void BuildPencilBoxClue()
    {
        Vector3 spot = PriyasDesk + new Vector3(0.02f, 0f, -0.3f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Pencil Box", null, spot, new Vector3(0.25f, 0.12f, 0.3f), new Vector3(0f, 0.04f, 0f));
        Color tin = new Color(0.55f, 0.25f, 0.65f);

        // An open tin box: a tray, with its lid standing open behind it
        Shapes.Part(PrimitiveType.Cube, "Box Bottom", new Vector3(0f, 0.003f, 0f), new Vector3(0.09f, 0.006f, 0.22f), tin, clue, false, 0.6f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Box Side", new Vector3(side * 0.045f, 0.012f, 0f), new Vector3(0.004f, 0.024f, 0.22f), tin, clue, false, 0.6f);
            Shapes.Part(PrimitiveType.Cube, "Box End", new Vector3(0f, 0.012f, side * 0.11f), new Vector3(0.09f, 0.024f, 0.004f), tin, clue, false, 0.6f);
        }
        Shapes.Part(PrimitiveType.Cube, "Box Lid", new Vector3(0.07f, 0.03f, 0f), new Vector3(0.006f, 0.06f, 0.22f), tin * 1.1f, new Vector3(0f, 0f, -15f), clue, false, 0.6f);

        // Chalk pieces inside: two yellow, one pink stub, and a pencil and an eraser
        SchoolProps.Chalk(clue, new Vector3(-0.02f, 0.012f, 0.04f), 0f, ChalkYellow);
        SchoolProps.Chalk(clue, new Vector3(0.015f, 0.012f, 0.05f), 5f, ChalkYellow);
        Shapes.Part(PrimitiveType.Cylinder, "Pink Chalk Stub", new Vector3(0f, 0.012f, -0.04f), new Vector3(0.012f, 0.012f, 0.012f), ChalkPink, new Vector3(90f, 0f, 0f), clue, false);
        Shapes.Part(PrimitiveType.Cylinder, "Pencil", new Vector3(0.02f, 0.01f, -0.05f), new Vector3(0.008f, 0.07f, 0.008f), new Color(1f, 0.8f, 0.2f), new Vector3(90f, 0f, 0f), clue, false);
        Blobs(clue, new Vector3(0f, 0.008f, 0f), new Vector3(0.06f, 0.004f, 0.16f), 6, 0.012f, ChalkPink, 0.05f, 33); // chalk dust in the box
        Transform name = SchoolProps.OnSurface(clue, "Lid Name", new Vector3(0.078f, 0.032f, 0f), Quaternion.Euler(0f, 0f, -15f) * Vector3.right);
        SchoolProps.Write(name, "PRIYA", Vector2.zero, 0.02f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "Priya's pencil box is full of pink and yellow chalk - and the pink piece is worn down to a tiny stub!",
            "Check the pencil boxes. Is anyone keeping chalk?");
    }
}
