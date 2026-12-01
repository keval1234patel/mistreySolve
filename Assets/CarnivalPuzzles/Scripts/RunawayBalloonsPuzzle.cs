using UnityEngine;

// Carnival puzzle 2 (easy): nearly all of Bubbles' balloons have floated away into the night sky.
// Kind Dadi cut one free for a crying little girl - and cut the main string by mistake! Three clues:
// small sewing scissors with dark red handles on the cart, dark red wool caught on the balloon knot
// (from her knitted shawl), and the little girl's thank-you drawing: "THANK YOU GRANNY!"
public class RunawayBalloonsPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "RunawayBalloons/";

    // The colour of Dadi's knitted shawl (and of her sewing scissors)
    static readonly Color ShawlRed = new Color(0.5f, 0.12f, 0.15f);

    public override string Title => "The Runaway Balloons";

    public override string Story =>
        "WHOOSH! Nearly all of Bubbles' balloons have floated away into the night sky! Somebody untied them " +
        "from his balloon cart - you can see them high above the fair.\n\n" +
        "Who let the balloons go? Find all 3 clues.";

    public override string Question => "Who let the balloons go?";

    public override string Culprit => CarnivalPeople.Dadi;

    public override string SolvedText =>
        "Correct! A little girl was crying because she had no balloon, so kind Dadi snipped one free for her with her " +
        "sewing scissors... but she cut the main string, and the whole bunch floated away! Bubbles just laughed: " +
        "\"At least the sky looks pretty!\"";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Bubbles: return "Not Bubbles! They're his own balloons - he needs them to sell.";
            case CarnivalPeople.Rohan: return "Not Rohan! He was at the prize stand, and he didn't have any scissors.";
            case CarnivalPeople.Mom: return "Not Mom! She was buying popcorn at Auntie Rosa's stall.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Dadi, OnCrossPathWest),
        new CastSpot(CarnivalPeople.Bubbles, AtBalloonCart),
        new CastSpot(CarnivalPeople.Rohan, AtPrizeStand),
        new CastSpot(CarnivalPeople.Mom, AtRosasStall),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The bunch has gone (only two balloons are left on the cart), and the rest float high over the fair
        CarnivalBuilder.CartBalloons.gameObject.SetActive(false);
        Transform cart = CarnivalBuilder.CartBalloons.parent;
        for (int i = 0; i < 2; i++)
        {
            Vector3 top = new Vector3(-0.15f + i * 0.3f, 2.4f + i * 0.2f, -0.15f);
            CarnivalProps.Balloon(cart, top, CarnivalProps.FairColors[i * 3], 0f);
            CarnivalProps.Piece(cart, "Balloon String", new Vector3(0f, 1.6f, -0.15f), top + Vector3.down * 0.17f, 0.005f, Color.white);
        }
        CarnivalBuilder.RunawayBalloons(12);

        // What each person says (in CarnivalPuzzles/Resources/RunawayBalloons)
        Say(Person(scene, CarnivalPeople.Dadi), "dadi", "Such a sweet little girl was crying here. Poor thing. Now she is smiling again.");
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "My balloons! Somebody untied the knot, and up, up, up they went!");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "Look up! They're floating right over the Ferris wheel!");
        Say(Person(scene, CarnivalPeople.Mom), "mom", "I've been at Auntie Rosa's stall, buying popcorn for everyone.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildScissorsClue(cart);
        BuildWoolClue(cart);
        BuildDrawingClue();
    }

    // Clue 1: small sewing scissors on top of the cart, next to a cut end of balloon string
    static void BuildScissorsClue(Transform cart)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sewing Scissors", cart, new Vector3(0.25f, 1.0f, 0.12f), new Vector3(0.35f, 0.15f, 0.3f), new Vector3(0f, 0.05f, 0f));
        CarnivalProps.Scissors(clue, new Vector3(0f, 0.002f, 0f), 35f, ShawlRed);
        Shapes.Part(PrimitiveType.Cube, "Balloon String", new Vector3(-0.08f, 0.003f, -0.04f), new Vector3(0.12f, 0.004f, 0.004f), Color.white, new Vector3(0f, 20f, 0f), clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Small sewing scissors with dark red handles are lying on the balloon cart, next to a snipped balloon string. Somebody cut the string!",
            "Look on top of the balloon cart. What cut the string?");
    }

    // Clue 2: a strand of dark red knitting wool tangled round the knot where the balloons were tied
    static void BuildWoolClue(Transform cart)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wool on the Knot", cart, new Vector3(0f, 1.6f, -0.15f), new Vector3(0.25f, 0.25f, 0.25f), Vector3.zero);
        for (int i = 0; i < 6; i++) // the wool wound round the post and hanging down
        {
            float angle = i * 60f;
            Shapes.Part(PrimitiveType.Cube, "Wool Strand", Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, -0.01f * i, 0.045f), new Vector3(0.05f, 0.008f, 0.008f), ShawlRed, new Vector3(0f, angle, 10f), clue, false, 0.05f);
        }
        Shapes.Part(PrimitiveType.Cube, "Wool Strand", new Vector3(0.03f, -0.1f, 0.05f), new Vector3(0.008f, 0.14f, 0.008f), ShawlRed, new Vector3(0f, 0f, 8f), clue, false, 0.05f);

        ClueBuilder.AddClue(clue.gameObject,
            "A strand of soft, dark red WOOL is caught on the knot where the balloons were tied. It looks like it came from a knitted shawl!",
            "Look closely at the knot on the balloon post. Is anything caught on it?");
    }

    // Clue 3: a little girl's crayon drawing on the path: a smiling granny with glasses giving her a balloon
    static void BuildDrawingClue()
    {
        Vector3 spot = new Vector3(-2.75f, 0.012f, -0.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Thank You Drawing", null, spot, new Vector3(0.45f, 0.1f, 0.4f), new Vector3(0f, 0.03f, 0f));
        Transform page = SchoolProps.Note(clue, Vector3.zero, -90f, new Vector2(0.32f, 0.24f), "", 0.02f, SchoolProps.Ink);
        Color crayon = new Color(0.85f, 0.2f, 0.4f);
        SchoolProps.Write(page, "THANK YOU GRANNY!", new Vector2(0f, 0.09f), 0.024f, crayon);
        // A granny (with glasses and a shawl) and a little girl, joined by a balloon string
        SchoolProps.Circle(page, new Vector2(-0.08f, 0.0f), 0.022f, 0.004f, new Color(0.4f, 0.25f, 0.15f), 10);
        SchoolProps.Line(page, new Vector2(-0.1f, 0.003f), new Vector2(-0.06f, 0.003f), 0.004f, Color.black);
        SchoolProps.Line(page, new Vector2(-0.08f, -0.022f), new Vector2(-0.08f, -0.08f), 0.02f, ShawlRed);
        SchoolProps.Circle(page, new Vector2(0.05f, -0.02f), 0.016f, 0.004f, new Color(0.4f, 0.25f, 0.15f), 10);
        SchoolProps.Line(page, new Vector2(0.05f, -0.036f), new Vector2(0.05f, -0.08f), 0.012f, new Color(0.3f, 0.6f, 1f));
        SchoolProps.Circle(page, new Vector2(0.1f, 0.04f), 0.025f, 0.005f, new Color(0.95f, 0.75f, 0.1f), 12);
        SchoolProps.Line(page, new Vector2(0.06f, -0.03f), new Vector2(0.1f, 0.015f), 0.002f, Color.black);

        ClueBuilder.AddClue(clue.gameObject,
            "A child's crayon drawing is lying on the path. It shows a granny with glasses and a dark red shawl giving a little girl a balloon. It says: \"THANK YOU GRANNY!\"",
            "Is there anything lying on the path near the balloon cart?");
    }
}
