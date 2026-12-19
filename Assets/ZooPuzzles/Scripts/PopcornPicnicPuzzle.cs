using UnityEngine;

// Zoo puzzle 12 (medium): the big bag of popcorn has vanished from the snack kiosk! Mom bought it for a surprise
// family picnic (and left the money on the counter). Four clues:
//   1. a note on the kiosk counter: "BIG POPCORN: 10:00 here, 10:15 GONE!" - and coins left beside it (times)
//   2. a trail of popcorn from the kiosk to the picnic table
//   3. on the picnic table: the popcorn bag, 4 cups and a card "A surprise picnic for my children! - M"
//      (a grown-up whose name starts with M: Mom!)
//   4. the trick: popcorn bits on Rohan's fingers - but he had his popcorn at 9:30, before the bag went missing
// "Ask again": once the picnic table is found, Mom owns up.
public class PopcornPicnicPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ZooPopcorn/";

    static readonly Color Popcorn = new Color(1f, 0.98f, 0.88f);

    public override string Title => "The Popcorn Puzzle";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "The big bag of popcorn has vanished from the snack kiosk!\n\nWho took it? Find all 4 clues. Be careful: one " +
        "clue may trick you!";

    public override string Question => "Who took the big bag of popcorn?";

    public override string Culprit => ZooPeople.Mom;

    public override string SolvedText =>
        "Correct! Mom bought the big popcorn for a surprise family picnic, and left the money on the counter. Picnic " +
        "time, everyone!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case ZooPeople.Rohan: return "Not Rohan! He had his popcorn at 9:30, before the bag went missing.";
            case ZooPeople.Meera: return "Not Meera! The card says: for MY children. Meera is a child!";
            case ZooPeople.Leo: return "Not Leo! The card is signed M. Leo's name starts with L.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Mom, AtFountain),
        new CastSpot(ZooPeople.Rohan, AtKiosk),
        new CastSpot(ZooPeople.Meera, AtPenguins),
        new CastSpot(ZooPeople.Leo, AtMapBoard),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in ZooPuzzles/Resources/ZooPopcorn)
        SuspectNPC mom = Person(scene, ZooPeople.Mom);
        Say(mom, "mom", "Popcorn? I've been very busy all morning. Lots of mom things to do!");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "I had some popcorn at 9:30. It was yummy! But I didn't take the big bag.");
        Say(Person(scene, ZooPeople.Meera), "meera", "I've been watching the penguins go down their slide. Wheee!");
        Say(Person(scene, ZooPeople.Leo), "leo", "I helped at the snack kiosk this morning. The big popcorn bag was there at 10:00!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildCounterClue();
        BuildTrailClue();
        ClueObject picnic = BuildPicnicClue();
        BuildRohanClue(scene);

        // "Ask again": once the picnic table is found, Mom owns up
        SayAgain(mom, picnic, "mom_again", "Oh! You found my surprise! I paid for the popcorn, I promise. Who wants a picnic?");
    }

    // Clue 1: the kiosk's note (with the times) and some coins left on the counter
    static void BuildCounterClue()
    {
        Transform clue = ClueAt("Clue - Kiosk Note", ZooBuilder.KioskCounterTop + new Vector3(0f, 0f, -0.2f), new Vector3(0.55f, 0.3f, 0.8f));
        PaperNote(clue, new Vector3(0f, 0.002f, 0.1f), -90f, new Vector2(0.24f, 0.2f), "BIG POPCORN\n10:00 here\n10:15 GONE!", 0.026f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Coin", new Vector3(0.05f + (i % 2) * 0.05f, 0.004f + i * 0.004f, -0.22f + (i / 2) * 0.05f), new Vector3(0.045f, 0.002f, 0.045f), new Color(0.92f, 0.78f, 0.3f), clue, false, 0.95f);

        ClueBuilder.AddClue(clue.gameObject,
            "A note says the big popcorn bag was here at 10:00, and gone at 10:15. Someone left coins on the counter!",
            "Look at the snack kiosk counter.");
    }

    // Clue 2: a trail of popcorn from the kiosk to the picnic table
    static void BuildTrailClue()
    {
        Vector3[] path = { new Vector3(4.3f, 0f, -9.6f), new Vector3(7.0f, 0f, -8.9f), new Vector3(10.6f, 0f, -10.3f) };
        Transform clue = ClueBuilder.MakeClueArea("Clue - Popcorn Trail", null, path[1], new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.1f, 0f));
        ClueBuilder.CoverTrail(clue, path, 0.8f);
        for (int leg = 0; leg < 2; leg++)
            for (int i = 0; i < 13; i++)
            {
                // Each piece is two lumps, a bit bigger than real popcorn so it's easy to see on the path
                Vector3 p = Vector3.Lerp(path[leg], path[leg + 1], (i + 0.5f) / 13f) + new Vector3(Mathf.Sin(i * 1.9f) * 0.14f, 0.032f, Mathf.Cos(i * 2.7f) * 0.14f);
                Shapes.Part(PrimitiveType.Sphere, "Popcorn", p, Vector3.one * 0.065f, Popcorn, null, false, 0.1f);
                Shapes.Part(PrimitiveType.Sphere, "Popcorn Lump", p + new Vector3(0.025f, 0.012f, -0.015f), Vector3.one * 0.045f, Popcorn, null, false, 0.1f);
            }

        ClueBuilder.AddClue(clue.gameObject,
            "Popcorn on the ground! It goes from the snack kiosk to the picnic table.",
            "Look at the ground between the snack kiosk and the picnic table.");
    }

    // Clue 3: on the picnic table: the popcorn bag, 4 cups and a card
    static ClueObject BuildPicnicClue()
    {
        Transform clue = ClueAt("Clue - Picnic Table", ZooBuilder.PicnicTableTop, new Vector3(1.7f, 0.5f, 0.85f));
        Shapes.Part(PrimitiveType.Cube, "Popcorn Bag", new Vector3(-0.4f, 0.2f, 0f), new Vector3(0.3f, 0.4f, 0.2f), new Color(0.9f, 0.2f, 0.2f), clue, false, 0.4f);
        Transform bagFront = SchoolProps.OnSurface(clue, "Bag Words", new Vector3(-0.4f, 0.22f, -0.101f), Vector3.back);
        SchoolProps.Write(bagFront, "BIG\nPOPCORN", Vector2.zero, 0.05f, Color.white);
        CarnivalProps.PopcornPile(clue, new Vector3(-0.4f, 0.4f, 0f), 0.12f, 0.08f, 14, 9);
        Color[] cups = { new Color(0.3f, 0.6f, 0.95f), new Color(1f, 0.8f, 0.2f), new Color(0.5f, 0.85f, 0.4f), new Color(0.95f, 0.5f, 0.75f) };
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Picnic Cup", new Vector3(0.0f + i * 0.14f, 0.05f, 0.25f), new Vector3(0.08f, 0.05f, 0.08f), cups[i], clue, false, 0.4f);
        PaperNote(clue, new Vector3(0.3f, 0.002f, -0.15f), 0f, new Vector2(0.32f, 0.2f), "A surprise picnic\nfor my children!\n- M", 0.03f);

        return ClueBuilder.AddClue(clue.gameObject,
            "On the picnic table: the big popcorn bag, 4 cups, and a card: \"A surprise picnic for my children! - M\"",
            "Look on the picnic table.");
    }

    // Clue 4 (the trick): popcorn bits on Rohan's fingers
    static void BuildRohanClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, ZooPeople.Rohan, "Clue - Popcorn Fingers", Popcorn, 920);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has popcorn bits on his fingers! (But he says he had his popcorn at 9:30.)",
            "Look at everyone's hands.");
    }
}
