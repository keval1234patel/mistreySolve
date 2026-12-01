using UnityEngine;

// Carnival puzzle 9 (hard): the ticket box vanished from the ticket booth while Mr. Singh was on his
// tea break (6:10 to 6:30). Dadi found it left open, locked it in the lost-and-found cupboard to keep it
// safe - and forgot! Five clues:
//   1. the booth's sign: "Gone for tea at 6:10 - back at 6:30" (times)
//   2. the lost-and-found book: "6:15 - blue box, found open. Locked in the cupboard to keep it safe. - D."
//   3. the cupboard key with its tag, in Dadi's handbag on the bench (with her knitting)
//   4. the carousel sign: CLOSED 6:00 to 6:30 for oiling - but Dadi says she rode it at a quarter past six (times)
//   5. the trick: Bubbles' white face-paint fingerprints on the booth counter (he bought tickets at 6:00)
// "Ask again": once the key is found, Dadi remembers everything.
public class TicketBoxPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "TicketBox/";

    public override string Title => "The Missing Ticket Box";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "Oh no! The blue ticket box has vanished from the ticket booth! Mr. Singh went for his tea break at 6:10, " +
        "and when he came back at 6:30, the box was gone.\n\n" +
        "Who took the ticket box? Find all 5 clues, and look carefully at the times!";

    public override string Question => "Who took the ticket box?";

    public override string Culprit => CarnivalPeople.Dadi;

    public override string SolvedText =>
        "Correct! Dadi found the ticket box left open while Mr. Singh was on his tea break. To keep it safe, she locked it " +
        "in the lost-and-found cupboard - and then forgot all about it! She couldn't have been on the carousel: it was " +
        "closed for oiling. Mr. Singh was so grateful, he gave her a free ride!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Singh: return "Not Mr. Singh! It's his own ticket box - and he was on his tea break.";
            case CarnivalPeople.Bubbles: return "Not Bubbles! His face-paint fingerprints are from 6 o'clock, when he bought his tickets - before the break.";
            case CarnivalPeople.Rosa: return "Not Auntie Rosa! She was busy at her stall - and she saw who was at the booth.";
            default: return WrongText;
        }
    }

    // The player starts in the middle of the fair
    public override Vector3 PlayerStart => AtTheCrossroads;
    public override float PlayerFacing => 180f;

    // Dadi waits by the bench near the carousel, where her handbag is
    static readonly Vector3 ByTheBench = new Vector3(-3.4f, 0f, 6.3f);

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Dadi, ByTheBench),
        new CastSpot(CarnivalPeople.Singh, AtTicketBooth),
        new CastSpot(CarnivalPeople.Bubbles, AtLostAndFound),
        new CastSpot(CarnivalPeople.Rosa, BesideRosasStall),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        CarnivalBuilder.TicketBox.gameObject.SetActive(false); // gone from the counter

        // What each person says (in CarnivalPuzzles/Resources/TicketBox)
        SuspectNPC dadi = Person(scene, CarnivalPeople.Dadi);
        Say(dadi, "dadi", "Me? At a quarter past six I was riding the lovely carousel. Round and round!");
        Say(Person(scene, CarnivalPeople.Singh), "singh", "I went for my tea at ten past six. When I came back at half past six, the ticket box was gone!");
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "I bought my tickets at six o'clock, before the break. Then I practised my juggling.");
        Say(Person(scene, CarnivalPeople.Rosa), "rosa", "At a quarter past six, I saw a lady in a shawl near the ticket booth. Her bag looked heavy!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildBreakSignClue();
        BuildLostBookClue();
        ClueObject key = BuildHandbagClue();
        BuildCarouselSignClue();
        BuildFacePaintClue();

        // "Ask again": once the key is found, Dadi remembers
        SayAgain(dadi, key, "dadi_again", "Oh my goodness! Now I remember! The box was open, so I locked it in the lost and found cupboard to keep it safe. Then I forgot all about it!");
    }

    // Clue 1: a little sign on the booth's counter: "Gone for tea at 6:10 - back at 6:30"
    static void BuildBreakSignClue()
    {
        Transform booth = CarnivalBuilder.TicketBooth;
        Vector3 spot = CarnivalBuilder.CounterSpot(booth, 0.35f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Tea Break Sign", booth, spot, new Vector3(0.5f, 0.45f, 0.35f), new Vector3(0f, 0.18f, 0.05f));
        Shapes.Part(PrimitiveType.Cube, "Sign Stand", new Vector3(0f, 0.01f, 0f), new Vector3(0.3f, 0.02f, 0.12f), new Color(0.3f, 0.3f, 0.32f), clue, false, 0.5f);
        CarnivalProps.Sign(clue, new Vector3(0f, 0.17f, 0f), Vector3.forward, new Vector2(0.4f, 0.28f), "GONE FOR TEA\nat 6:10\nBack at 6:30\n- Mr. Singh", Color.white, new Color(0.6f, 0.1f, 0.1f), 0.035f);

        ClueBuilder.AddClue(clue.gameObject,
            "A sign on the ticket booth says: \"GONE FOR TEA at 6:10 - Back at 6:30.\" So the box went missing in those 20 minutes.",
            "Look at the ticket booth's counter, where the box used to be.");
    }

    // Clue 2: the lost-and-found book, open on the counter, with a new line at 6:15 signed "D."
    static void BuildLostBookClue()
    {
        Transform tent = CarnivalBuilder.LostAndFound;
        Vector3 spot = CarnivalBuilder.CounterSpot(tent, 0.35f) + new Vector3(0f, 0.002f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Lost And Found Book", tent, spot, new Vector3(0.6f, 0.15f, 0.45f), new Vector3(0f, 0.04f, 0f));
        string[] lines = { "LOST & FOUND", "5:40 red umbrella", "6:15 blue box -", "  found OPEN! Locked", "  in the cupboard", "  to keep it safe. - D.", "6:50 one pink shoe" };
        SchoolProps.OpenBook(clue, Vector3.zero, 180f, new Color(0.2f, 0.35f, 0.7f), lines, 0.014f, SchoolProps.Ink, 0.2f, 0.26f);

        ClueBuilder.AddClue(clue.gameObject,
            "The lost-and-found book says: \"6:15 - blue box, found OPEN! Locked in the cupboard to keep it safe. - D.\" Somebody whose name begins with D put the ticket box away - in the middle of the tea break!",
            "Read the book on the counter of the lost-and-found tent.");
    }

    // Clue 3: a handbag on the bench, with knitting needles, a ball of wool and the cupboard key sticking out of it
    static ClueObject BuildHandbagClue()
    {
        Vector3 seat = new Vector3(-2.8f, 0.47f, 4.55f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Handbag on the Bench", null, seat, new Vector3(0.5f, 0.4f, 0.5f), new Vector3(0f, 0.12f, 0f));
        CarnivalProps.Handbag(clue, Vector3.zero, 90f, new Color(0.45f, 0.28f, 0.18f));
        Shapes.Part(PrimitiveType.Sphere, "Wool Ball", new Vector3(0f, 0.2f, 0.06f), Vector3.one * 0.09f, new Color(0.5f, 0.12f, 0.15f), clue, false, 0.05f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Knitting Needle Steel", new Vector3(side * 0.03f, 0.27f, -0.02f), new Vector3(0.01f, 0.12f, 0.01f), new Color(0.75f, 0.78f, 0.8f), new Vector3(0f, 0f, side * 15f), clue, false, 0.9f);
        CarnivalProps.KeyWithTag(clue, new Vector3(0.12f, 0.005f, 0.1f), 160f, "LOST & FOUND\nCUPBOARD");

        return ClueBuilder.AddClue(clue.gameObject,
            "A brown handbag on the bench, with knitting needles and a ball of dark red wool inside... and a KEY with a tag: \"LOST & FOUND CUPBOARD\"! Who knits?",
            "Somebody left their handbag on the bench near the carousel. Look inside it.");
    }

    // Clue 4: a sign at the carousel: CLOSED 6:00 - 6:30 for oiling
    static void BuildCarouselSignClue()
    {
        Vector3 foot = CarnivalBuilder.ControlBoxSpot + new Vector3(0.3f, 0f, -1.2f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Carousel Closed Sign", null, foot, new Vector3(0.9f, 1.8f, 0.5f), new Vector3(0f, 0.9f, 0f));
        CarnivalProps.SignOnPost(clue, Vector3.zero, Vector3.right, 1.1f, new Vector2(0.8f, 0.5f), "CAROUSEL CLOSED\n6:00 - 6:30\nfor oiling", Color.white, new Color(0.7f, 0.1f, 0.1f), 0.07f);

        ClueBuilder.AddClue(clue.gameObject,
            "A sign at the carousel says it was CLOSED from 6:00 to 6:30 for oiling. Nobody could ride it at a quarter past six!",
            "Look for a sign near the carousel. When was it open?");
    }

    // Clue 5 (the trick): white face-paint fingerprints on the ticket booth's counter
    static void BuildFacePaintClue()
    {
        Transform booth = CarnivalBuilder.TicketBooth;
        Vector3 spot = CarnivalBuilder.CounterSpot(booth, -0.15f) + new Vector3(0f, 0.002f, 0.12f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Face Paint Fingerprints", booth, spot, new Vector3(0.35f, 0.1f, 0.3f), new Vector3(0f, 0.03f, 0f));
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Sphere, "Paint Fingerprint", new Vector3(-0.08f + i * 0.04f, 0.002f, (i % 2) * 0.025f), new Vector3(0.022f, 0.003f, 0.03f), CarnivalPeople.ClownPaint, clue, false, 0.2f);

        ClueBuilder.AddClue(clue.gameObject,
            "White FACE-PAINT fingerprints on the ticket booth counter! Bubbles was here... but the paint is dry and cracked - these prints are old.",
            "Look closely at the ticket booth's counter. Has anyone left marks on it?");
    }
}
