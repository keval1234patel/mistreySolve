using UnityEngine;

// Zoo puzzle 18 (hard): someone left the elephants' hose running, and now there's a giant puddle on the path!
// Leo gave the elephants their bath at 8:00, then hurried off to get ready for his 10:00 tour and forgot the tap.
// Five clues:
//   1. the tap by the elephant fence, still on, with water pouring into a huge puddle
//   2. the keeper's notice board: "8:00 Elephant bath: Leo / 9:00 Feed penguins: Tara / 10:00 Zoo tour: Leo"
//   3. by the tap: a scrubbing brush, a bucket and a note "Bath done at 8:30! Off to get ready for my tour. - L"
//   4. the trick: Dad's shoes are wet - but he splashed them at the fountain
//   5. the sign by the gate: "ZOO TOUR at 10:00 with LEO" (someone was in a hurry)
// "Ask again": once the note is found, Leo owns up.
public class BigPuddlePuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "BigPuddle/";

    static readonly Color Water = new Color(0.45f, 0.68f, 0.88f);
    static readonly Vector3 TapSpot = new Vector3(-6.0f, 0f, 11.85f);
    static readonly Vector3 PuddleCentre = new Vector3(-5.0f, 0f, 10.2f);

    public override string Title => "The Big Puddle";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "Someone left the elephants' hose running! Now there's a giant puddle on the path, and the ducks think it's a " +
        "new pond.\n\nWho left the water on? Find all 5 clues and check the times.";

    public override string Question => "Who left the water running?";

    public override string Culprit => ZooPeople.Leo;

    public override string SolvedText =>
        "Correct! Leo gave the elephants their bath at 8:00, then rushed off to get ready for his tour and forgot " +
        "to turn off the tap. Now he always checks it!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case ZooPeople.Tara: return "Not Keeper Tara! She fed the penguins at 9:00. Who gave the elephant bath?";
            case ZooPeople.Dad: return "Not Dad! His shoes got wet at the fountain.";
            case ZooPeople.Meera: return "Not Meera! She only noticed the clean elephants.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Leo, AtMapBoard),
        new CastSpot(ZooPeople.Tara, AtPenguins),
        new CastSpot(ZooPeople.Dad, AtFountain),
        new CastSpot(ZooPeople.Meera, AtElephants),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        ZooBuilder.KeeperBoardText.text = "JOBS TODAY\n8:00 Elephant bath: Leo\n9:00 Feed penguins: Tara\n10:00 Zoo tour: Leo";
        ZooBuilder.HutClock.Set(10, 20);
        ZooBuilder.ShopClock.Set(10, 20);

        // What each person says (in ZooPuzzles/Resources/BigPuddle)
        SuspectNPC leo = Person(scene, ZooPeople.Leo);
        Say(leo, "leo", "My tour starts at 10:00! I've been so busy getting ready. Is something wrong?");
        Say(Person(scene, ZooPeople.Tara), "tara", "I fed the penguins at 9:00. When I came back, the path was a river!");
        Say(Person(scene, ZooPeople.Dad), "dad", "My shoes are soaked! I walked too close to the fountain. Splash!");
        Say(Person(scene, ZooPeople.Meera), "meera", "The elephants look very clean today. Someone gave them a bath!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildTapClue();
        BuildBoardClue();
        ClueObject note = BuildNoteClue();
        BuildWetShoesClue(scene);
        BuildTourSignClue();

        // "Ask again": once the note is found, Leo owns up
        SayAgain(leo, note, "leo_again", "Oh no, my note! You're right. I was in such a hurry for my tour, I forgot to turn off the tap. Sorry!");
    }

    // Clue 1: the tap on its post by the elephant fence, still running, the hose, and the huge puddle
    static void BuildTapClue()
    {
        Transform clue = ClueAt("Clue - Running Tap", TapSpot + new Vector3(0f, 0f, -0.35f), new Vector3(1.4f, 1.3f, 0.9f));
        Vector3 tap = TapSpot - clue.position;
        Shapes.Part(PrimitiveType.Cube, "Tap Post", tap + new Vector3(0f, 0.45f, 0f), new Vector3(0.12f, 0.9f, 0.12f), ZooProps.Wood, clue, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap Brass", tap + new Vector3(0f, 0.75f, -0.1f), new Vector3(0.05f, 0.06f, 0.05f), new Color(0.85f, 0.7f, 0.3f), new Vector3(90f, 0f, 0f), clue, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Tap Handle", tap + new Vector3(0f, 0.81f, -0.1f), new Vector3(0.09f, 0.01f, 0.02f), new Color(0.85f, 0.2f, 0.2f), clue, false, 0.6f);
        GameObject pour = Shapes.Part(PrimitiveType.Cylinder, "Pouring Water", tap + new Vector3(0f, 0.38f, -0.16f), new Vector3(0.04f, 0.36f, 0.04f), Water, clue, false, 0.95f);
        Shapes.SeeThrough(pour, 0.6f);
        ZooBuilder.Motion.AddBob(pour.transform, 0.02f, 8f);
        // The green hose, from the tap over the fence into the elephant yard
        Color hose = new Color(0.2f, 0.6f, 0.25f);
        CarnivalProps.Piece(clue, "Hose", tap + new Vector3(0f, 0.6f, 0.05f), tap + new Vector3(-0.4f, 1.3f, 0.35f), 0.04f, hose);
        CarnivalProps.Piece(clue, "Hose", tap + new Vector3(-0.4f, 1.3f, 0.35f), tap + new Vector3(-1.2f, 0.02f, 1.4f), 0.04f, hose);

        // The giant puddle on the path (just for looks: clicking the tap finds the clue)
        GameObject puddle = Shapes.Part(PrimitiveType.Cylinder, "Giant Puddle", PuddleCentre + new Vector3(0f, 0.012f, 0f), new Vector3(3.6f, 0.002f, 2.4f), Water, null, false, 0.95f);
        Shapes.Glow(puddle, new Color(0.04f, 0.08f, 0.12f));
        Shapes.Part(PrimitiveType.Cylinder, "Puddle Stream", new Vector3(-5.6f, 0.013f, 11.2f), new Vector3(0.5f, 0.002f, 1.5f), Water, new Vector3(0f, 30f, 0f), null, false, 0.95f);
        ZooProps.Duck(null, PuddleCentre + new Vector3(0.6f, 0.01f, -0.3f), 200f, true); // a duck enjoying its new pond

        ClueBuilder.AddClue(clue.gameObject,
            "The tap by the elephant yard is still on! Water is pouring out into a giant puddle.",
            "Look at the tap and the green hose by the elephant fence.");
    }

    // Clue 2: the keeper's notice board, with the jobs for today
    static void BuildBoardClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Jobs Board", null, new Vector3(-7.9f, 1.35f, 4.65f), new Vector3(1.4f, 1.0f, 0.3f), Vector3.zero);
        ClueBuilder.AddClue(clue.gameObject,
            "The keeper's board says: 8:00 Elephant bath: Leo. 9:00 Feed the penguins: Tara. 10:00 Zoo tour: Leo.",
            "Read the notice board on the keeper's hut.");
    }

    // Clue 3: a scrubbing brush, a bucket and a note, left by the tap
    static ClueObject BuildNoteClue()
    {
        Transform clue = ClueAt("Clue - Bath Note", new Vector3(-7.2f, 0f, 11.65f), new Vector3(1.0f, 0.5f, 0.7f));
        ZooProps.Bucket(clue, new Vector3(-0.3f, 0f, 0f), new Color(0.3f, 0.55f, 0.9f), "Bath Bucket");
        Shapes.Part(PrimitiveType.Cube, "Brush Back", new Vector3(0.1f, 0.04f, 0.1f), new Vector3(0.3f, 0.05f, 0.12f), ZooProps.Wood, new Vector3(0f, 20f, 0f), clue, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Brush Bristles", new Vector3(0.1f, 0.01f, 0.1f), new Vector3(0.28f, 0.03f, 0.1f), new Color(0.95f, 0.8f, 0.3f), new Vector3(0f, 20f, 0f), clue, false, 0.1f);
        PaperNote(clue, new Vector3(0.25f, 0.002f, -0.15f), 180f, new Vector2(0.3f, 0.2f), "Bath done at 8:30!\nOff to get ready\nfor my tour. - L", 0.025f);

        return ClueBuilder.AddClue(clue.gameObject,
            "A bucket, a scrubbing brush, and a note: \"Bath done at 8:30! Off to get ready for my tour. - L\"",
            "Look on the ground near the tap, by the elephant fence.");
    }

    // Clue 4 (the trick): Dad's shoes are wet
    static void BuildWetShoesClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, ZooPeople.Dad, "Clue - Wet Shoes", new Vector3(0f, 0.08f, 0.05f), new Vector3(0.5f, 0.25f, 0.45f));
        Blobs(clue, new Vector3(0f, 0.0f, 0.03f), new Vector3(0.32f, 0.08f, 0.25f), 14, 0.03f, Water, 0.95f, 181);
        Shapes.Part(PrimitiveType.Cylinder, "Little Puddle", new Vector3(0f, -0.075f, 0.05f), new Vector3(0.6f, 0.002f, 0.5f), Water, clue, false, 0.95f);

        ClueBuilder.AddClue(clue.gameObject,
            "Dad's shoes are wet! (But he says he walked too close to the fountain.)",
            "Look at everyone's shoes.");
    }

    // Clue 5: the tour sign by the gate
    static void BuildTourSignClue()
    {
        Vector3 foot = new Vector3(3.0f, 0f, -13.9f);
        CarnivalProps.SignOnPost(null, foot, Vector3.left, 1.0f, new Vector2(1.0f, 0.6f), "ZOO TOUR\nat 10:00\nwith LEO", ZooPeople.GuideGreen, Color.white, 0.12f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Tour Sign", null, foot + new Vector3(0f, 1.0f, 0f), new Vector3(0.4f, 1.0f, 1.2f), Vector3.zero);
        ClueBuilder.AddClue(clue.gameObject,
            "A sign by the gate: ZOO TOUR at 10:00 with LEO. The bath was at 8:00. Someone was in a hurry!",
            "Look at the green sign near the zoo gate.");
    }
}
