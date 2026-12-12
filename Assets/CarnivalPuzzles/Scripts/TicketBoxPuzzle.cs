using UnityEngine;

// Carnival puzzle 9 (hard): the ticket box vanished from the ticket booth while Mr. Singh was on his
// tea break (6:10 to 6:30). Dadi found it left open, locked it in the lost-and-found cupboard to keep it
// safe - and forgot! Five clues:
//   1. the booth's sign: "Gone for tea at 6:10 - back at 6:30" (times)
//   2. the lost-and-found book: "6:15 - blue box, found open. Locked in the cupboard to keep it safe. - D."
//   3. the cupboard key with its tag, in Dadi's handbag on the bench (with her knitting)
//   4. the carousel sign: CLOSED 6:00 to 6:30 for oiling - but Dadi says she rode it at 6:15 (times)
//   5. the trick: Bubbles' white face-paint fingerprints on the booth counter (he bought tickets at 6:00)
// "Ask again": once the key is found, Dadi remembers everything.
public class TicketBoxPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "TicketBox/";

    public override string Title => "The Missing Ticket Box";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "The blue ticket box has vanished! Mr. Singh went for tea at 6:10. When he came back at 6:30, it was " +
        "gone.\n\nWho took it? Find all 5 clues and check the times!";

    public override string Question => "Who took the ticket box?";

    public override string Culprit => CarnivalPeople.Dadi;

    public override string SolvedText =>
        "Correct! Dadi found the box open at 6:15, so she locked it in the Lost & Found cupboard to keep it safe. Then " +
        "she forgot! She wasn't on the carousel, because it was closed.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Singh: return "Not Mr. Singh! It's his box, and he was on his tea break.";
            case CarnivalPeople.Bubbles: return "Not Bubbles! His prints are from 6:00, before the tea break.";
            case CarnivalPeople.Rosa: return "Not Auntie Rosa! She was busy at her stall.";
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
        Say(dadi, "dadi", "Me? At 6:15 I was riding the lovely carousel. Round and round!");
        Say(Person(scene, CarnivalPeople.Singh), "singh", "I went for my tea at 6:10. When I came back at 6:30, the ticket box was gone!");
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "I bought my tickets at 6:00, before the break. Then I practised my juggling.");
        Say(Person(scene, CarnivalPeople.Rosa), "rosa", "At 6:15, I saw a lady in a shawl near the ticket booth. Her bag looked heavy!");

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
            "A sign says \"GONE FOR TEA at 6:10 - Back at 6:30.\" The box vanished in those 20 minutes.",
            "Look at the ticket booth's counter.");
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
            "The Lost & Found book says: \"6:15 - blue box, found OPEN! Locked in the cupboard to keep it safe. - D.\" " +
            "Whose name starts with D?",
            "Read the book at the Lost & Found tent.");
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
            "A handbag on the bench has knitting and a key marked \"LOST & FOUND CUPBOARD\"! Who knits?",
            "Look inside the handbag on the bench near the carousel.");
    }

    // Clue 4: a sign at the carousel: CLOSED 6:00 - 6:30 for oiling
    static void BuildCarouselSignClue()
    {
        Vector3 foot = CarnivalBuilder.ControlBoxSpot + new Vector3(0.3f, 0f, -1.2f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Carousel Closed Sign", null, foot, new Vector3(0.9f, 1.8f, 0.5f), new Vector3(0f, 0.9f, 0f));
        CarnivalProps.SignOnPost(clue, Vector3.zero, Vector3.right, 1.1f, new Vector2(0.8f, 0.5f), "CAROUSEL CLOSED\n6:00 - 6:30\nfor oiling", Color.white, new Color(0.7f, 0.1f, 0.1f), 0.07f);

        ClueBuilder.AddClue(clue.gameObject,
            "A sign says the carousel was closed from 6:00 to 6:30. Nobody could ride it at 6:15!",
            "Look for a sign at the carousel.");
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
            "White face-paint prints on the counter! But the paint is dry and cracked. These prints are old.",
            "Has anyone left marks on the ticket booth?");
    }
}
