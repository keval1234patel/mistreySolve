using UnityEngine;

// Museum puzzle 20 (hard, TWO culprits): this morning Dr. Iyer found an empty pizza box behind Rexy - and food is not
// allowed in the museum! Mr. Das and Nina worked late last night, got very hungry, and had a secret pizza party
// behind the dinosaur. Six clues:
//   1. the empty pizza box behind Rexy, with two juice cups
//   2. the pizza receipt: delivered at 7:00 in the evening (the museum closes at 5:00 - see the sign by the doors)
//   3. Mr. Das's logbook: "5:00 museum closed. Mr. Das and Nina working late."
//   4. Mr. Das's big black torch, next to the pizza box
//   5. Nina's guide clipboard, with a red pizza sauce smudge, behind Rexy too
//   6. the trick: Rohan has red sauce on his fingers - but it's ketchup from his hot dog at lunch
// "Ask again": once the logbook is found, Mr. Das owns up for both of them.
// The player must pick BOTH Mr. Das and Nina.
public class NightPizzaPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "NightPizza/";

    static readonly Color Sauce = new Color(0.85f, 0.12f, 0.08f);
    static readonly Color Cardboard = new Color(0.78f, 0.62f, 0.42f);

    public override string Title => "The Secret Pizza Party";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "This morning, Dr. Iyer found an empty pizza box behind Rexy! Food is not allowed in the museum.\n\nWho had " +
        "a pizza party? Find all 6 clues and check the times. More than one person may have done it!";

    public override string Question => "Who had a pizza party behind Rexy?";

    // Two people did it together, and the answer panel lets the player tick more than one name
    public override string Culprit => MuseumPeople.Das;
    public override string[] Culprits => new[] { MuseumPeople.Das, MuseumPeople.Nina };
    public override bool AskForSeveralCulprits => true;

    public override string SolvedText =>
        "Correct! Mr. Das and Nina worked late and had a pizza party behind Rexy. They said sorry, and now they eat " +
        "in the cafe like everybody else!";

    // A wrong answer explains what is missing or who did not do it
    public override string WrongTextForChoice(string[] chosen)
    {
        bool das = System.Array.IndexOf(chosen, MuseumPeople.Das) >= 0;
        bool nina = System.Array.IndexOf(chosen, MuseumPeople.Nina) >= 0;
        if (System.Array.IndexOf(chosen, MuseumPeople.Rohan) >= 0)
            return "Not Rohan! His red sauce is ketchup from his hot dog at lunch.";
        if (System.Array.IndexOf(chosen, MuseumPeople.Iyer) >= 0)
            return "Not Dr. Iyer! She went home at 5:00, and she found the box this morning.";
        if (das && !nina)
            return "You found one! But there are two cups. Whose clipboard is behind Rexy?";
        if (nina && !das)
            return "You found one! But there are two cups. Whose torch is behind Rexy?";
        return WrongText;
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Iyer, AtDinoHead),
        DasAtDesk,
        NinaAtDesk,
        new CastSpot(MuseumPeople.Rohan, AtCafe),
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in MuseumPuzzles/Resources/NightPizza)
        SuspectNPC das = Person(scene, MuseumPeople.Das);
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "An empty pizza box behind Rexy! No food in the museum, that's the rule. I went home at 5:00 yesterday.");
        Say(das, "das", "Last night? I locked the doors at 5:00, then I... checked the paintings. Yes. Very busy.");
        Say(Person(scene, MuseumPeople.Nina), "nina", "Pizza? I love pizza, but I didn't have any last night. Nope!");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "I had a hot dog with lots of ketchup for lunch. Yum!");

        // The 6 clues (the Hints panel lists them in this order)
        BuildPizzaBoxClue();
        BuildReceiptClue();
        ClueObject logbook = BuildLogbookClue();
        BuildTorchClue();
        BuildClipboardClue();
        BuildKetchupClue(scene);

        // "Ask again": once the logbook is found, Mr. Das owns up for both of them
        SayAgain(das, logbook, "das_again", "You found my logbook. Oh dear. Yes, Nina and I worked late, and we were SO hungry. Sorry!");
    }

    // Clue 1: the empty pizza box behind Rexy, with two juice cups
    static void BuildPizzaBoxClue()
    {
        Transform clue = ClueAt("Clue - Pizza Box", MuseumBuilder.BehindRexy, new Vector3(1.0f, 0.4f, 0.8f));
        Shapes.Part(PrimitiveType.Cube, "Pizza Box", new Vector3(0f, 0.02f, 0f), new Vector3(0.45f, 0.04f, 0.45f), Cardboard, clue, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Pizza Box Lid", new Vector3(0f, 0.2f, 0.24f), new Vector3(0.45f, 0.4f, 0.015f), Cardboard, new Vector3(-12f, 0f, 0f), clue, false, 0.1f);
        Transform lid = SchoolProps.OnSurface(clue, "Box Lid Print", new Vector3(0f, 0.22f, 0.22f), Vector3.back);
        SchoolProps.Write(lid, "PIZZA\nPALACE", Vector2.zero, 0.06f, Sauce);
        for (int i = 0; i < 3; i++) // crusts left over
            Shapes.Part(PrimitiveType.Capsule, "Pizza Crust", new Vector3(-0.12f + i * 0.1f, 0.055f, -0.08f + i * 0.06f), new Vector3(0.03f, 0.06f, 0.03f), new Color(0.85f, 0.6f, 0.3f), new Vector3(90f, i * 40f, 0f), clue, false, 0.2f);
        SchoolProps.Blobs(clue, new Vector3(0f, 0.045f, 0f), new Vector3(0.15f, 0f, 0.15f), 6, 0.025f, Sauce, 0.6f, 91);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 cup = new Vector3(side * 0.38f, 0f, -0.12f);
            Shapes.Part(PrimitiveType.Cylinder, "Paper Cup", cup + new Vector3(0f, 0.07f, 0f), new Vector3(0.08f, 0.07f, 0.08f), Color.white, clue, false, 0.3f);
            Shapes.Part(PrimitiveType.Cylinder, "Cup Straw", cup + new Vector3(0.01f, 0.16f, 0f), new Vector3(0.012f, 0.05f, 0.012f), side < 0 ? MuseumBuilder.MuseumRed : MuseumPeople.GuideTeal, clue, false, 0.4f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "An empty pizza box behind Rexy, and two juice cups! Only the crusts are left.",
            "Look on the floor behind Rexy's platform.");
    }

    // Clue 2: the pizza receipt, with the time it came
    static void BuildReceiptClue()
    {
        Transform clue = ClueAt("Clue - Pizza Receipt", MuseumBuilder.BehindRexy + new Vector3(0.9f, 0f, 0.05f), new Vector3(0.45f, 0.25f, 0.45f));
        PaperNote(clue, new Vector3(0f, 0.002f, 0f), 180f, new Vector2(0.2f, 0.27f), "PIZZA PALACE\n1 big pizza\n2 juices\nDelivered at\n7:00 in the\nevening", 0.021f);

        ClueBuilder.AddClue(clue.gameObject,
            "The pizza receipt says: delivered at 7:00 in the evening. But the museum closes at 5:00!",
            "Look on the floor next to the pizza box.");
    }

    // Clue 3: Mr. Das's logbook on his desk
    static ClueObject BuildLogbookClue()
    {
        Transform clue = ClueAt("Clue - Logbook", MuseumBuilder.GuardDeskTop + new Vector3(-0.1f, 0f, 0.12f), new Vector3(0.7f, 0.4f, 0.5f));
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.004f, 0f), 180f, MuseumPeople.GuardNavy, new[] { "YESTERDAY", "", "5:00 museum", "closed.", "Mr. Das and", "Nina working", "late." }, 0.019f, SchoolProps.Ink, 0.16f, 0.24f);

        return ClueBuilder.AddClue(clue.gameObject,
            "Mr. Das's logbook says: 5:00 museum closed. Mr. Das and Nina working late.",
            "Look on the guard's desk by the doors.");
    }

    // Clue 4: Mr. Das's big black torch, next to the pizza box
    static void BuildTorchClue()
    {
        Transform clue = ClueAt("Clue - Torch", MuseumBuilder.BehindRexy + new Vector3(-1.0f, 0f, 0.1f), new Vector3(0.5f, 0.3f, 0.5f));
        MuseumProps.Torch(clue, Vector3.zero, 70f);

        ClueBuilder.AddClue(clue.gameObject,
            "A big black torch, near the pizza box. The guard uses it to check the museum at night!",
            "Look behind Rexy again, near the pizza box.");
    }

    // Clue 5: Nina's guide clipboard, with a red sauce smudge
    static void BuildClipboardClue()
    {
        Transform clue = ClueAt("Clue - Sauce Clipboard", MuseumBuilder.BehindRexy + new Vector3(-3.4f, 0f, 0.1f), new Vector3(0.5f, 0.3f, 0.5f));
        Transform board = SchoolProps.FlatOn(clue, "Clipboard", new Vector3(0f, 0.008f, 0f), 180f);
        Shapes.Part(PrimitiveType.Cube, "Clipboard Board", new Vector3(0f, 0f, -0.002f), new Vector3(0.22f, 0.3f, 0.008f), new Color(0.55f, 0.38f, 0.2f), board, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Paper", new Vector3(0f, -0.01f, -0.007f), new Vector3(0.19f, 0.25f, 0.002f), Color.white, board, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Clip Metal", new Vector3(0f, 0.13f, -0.01f), new Vector3(0.07f, 0.025f, 0.008f), new Color(0.75f, 0.77f, 0.8f), board, false, 0.8f);
        Transform paper = new GameObject("Paper Surface").transform;
        paper.SetParent(board, false);
        paper.localPosition = new Vector3(0f, 0f, -0.009f);
        SchoolProps.Write(paper, "NINA\nGUIDE NOTES\nRexy: 60 teeth!", new Vector2(0f, 0.04f), 0.02f, SchoolProps.Ink);
        MuseumProps.Spot(paper, "Sauce Smudge", new Vector2(0.04f, -0.07f), 0.07f, 0.001f, Sauce);
        MuseumProps.Spot(paper, "Sauce Smudge", new Vector2(-0.02f, -0.09f), 0.04f, 0.001f, Sauce);

        ClueBuilder.AddClue(clue.gameObject,
            "Nina's clipboard, behind Rexy. It has red pizza sauce on it!",
            "Look on the floor behind Rexy's tail.");
    }

    // Clue 6 (the trick): ketchup on Rohan's fingers
    static void BuildKetchupClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, MuseumPeople.Rohan, "Clue - Ketchup Fingers", Sauce, 81);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has red sauce on his fingers. But it's ketchup from his hot dog at lunch!",
            "Look at everyone's hands.");
    }
}
