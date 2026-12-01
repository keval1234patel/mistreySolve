using UnityEngine;

// Carnival puzzle 7 (medium, with a trick clue): the bell on the "test your strength" tower keeps ringing
// by itself. Meera built a science experiment: water drips into a bucket, the bucket gets heavy and pulls
// a rope tied to the pad - DING! Four clues: the rope tied to the pad, the dripping bucket, Meera's science
// notebook with a drawing of it, and the trick: Dad's score card ("Try again!" - he couldn't ring it at all).
public class StrongmanBellPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "StrongmanBell/";

    static readonly Color Rope = new Color(0.8f, 0.68f, 0.45f);
    static readonly Color WaterBlue = new Color(0.45f, 0.7f, 1f);

    // Where the pulley and the bucket are, beside the tower (in the tower's own space: -X is the front)
    static readonly Vector3 Pad = new Vector3(-0.62f, 0.21f, -0.15f);
    static readonly Vector3 Pulley = new Vector3(-0.62f, 1.62f, 0.78f);
    static readonly Vector3 BucketBase = new Vector3(-0.62f, 0.62f, 1.02f);

    public override string Title => "The Bell That Rang by Itself";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "DING! ... DING! ... DING! The bell on the \"test your strength\" tower keeps ringing all by itself - " +
        "but nobody is swinging the hammer!\n\n" +
        "Who is ringing the bell? Find all 4 clues - and watch out for a trick!";

    public override string Question => "Who made the bell ring by itself?";

    public override string Culprit => CarnivalPeople.Meera;

    public override string SolvedText =>
        "Correct! Meera built a science experiment: water drips into a bucket, the bucket gets heavy and pulls the rope, " +
        "the pad goes down - and DING! Mr. Singh was so impressed that he gave her a prize for the Best Science at the Fair!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Dad: return "Not Dad! His score card says he couldn't ring the bell even WITH the hammer.";
            case CarnivalPeople.Singh: return "Not Mr. Singh! He's just as puzzled as everyone else.";
            case CarnivalPeople.Bubbles: return "Not Bubbles! It wasn't a ghost - and it wasn't a clown, either. Read the notebook.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Meera, AtPrizeStand),
        new CastSpot(CarnivalPeople.Dad, AtStriker),
        new CastSpot(CarnivalPeople.Singh, AtRingToss),
        new CastSpot(CarnivalPeople.Bubbles, AtBalloonCart),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The puck has just shot up and is touching the bell
        CarnivalBuilder.StrikerPuck.localPosition = new Vector3(-0.08f, 5.5f, -0.15f);

        // What each person says (in CarnivalPuzzles/Resources/StrongmanBell)
        Say(Person(scene, CarnivalPeople.Meera), "meera", "A bell that rings by itself? How strange! Maybe it's science. I mean, magic!");
        Say(Person(scene, CarnivalPeople.Dad), "dad", "I tried to ring it with the hammer. It said try again. I'm saving my strength.");
        Say(Person(scene, CarnivalPeople.Singh), "singh", "Ding, ding, ding! Nobody is even holding the hammer! My bell has gone crazy!");
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "Maybe a ghost is ringing it! Woooo! Ha ha, just joking!");

        // The 4 clues (the Hints panel lists them in this order)
        Transform tower = CarnivalBuilder.StrikerPuck.parent;
        BuildRopeClue(tower);
        BuildBucketClue(tower);
        BuildNotebookClue(tower);
        BuildScoreCardClue(scene);
    }

    // Clue 1: a rope tied round the pad, going up over a little pulley on a pole beside the tower
    static void BuildRopeClue(Transform tower)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Rope on the Pad", tower, Pad, new Vector3(0.5f, 0.35f, 0.5f), new Vector3(0f, 0.05f, 0.05f));
        Vector3 pulley = Pulley - Pad;
        Shapes.Part(PrimitiveType.Cube, "Rope Knot", new Vector3(0f, 0f, 0f), new Vector3(0.38f, 0.03f, 0.38f), Rope, clue, false, 0.1f); // wound round the pad
        Tube(clue, new Vector3(0f, 0.01f, 0.15f), pulley, 0.012f, Rope, 0.1f);

        // The pole with the pulley wheel at the top (part of the contraption, outside the clue area)
        Shapes.Part(PrimitiveType.Cylinder, "Pulley Pole", Pulley + new Vector3(-0.12f, -0.81f, 0f), new Vector3(0.05f, 0.85f, 0.05f), new Color(0.55f, 0.4f, 0.25f), tower, true, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Pulley Wheel", Pulley, new Vector3(0.12f, 0.02f, 0.12f), new Color(0.6f, 0.62f, 0.66f), new Vector3(0f, 0f, 90f), tower, false, 0.8f);

        ClueBuilder.AddClue(clue.gameObject,
            "A ROPE is tied round the striker pad! It goes up over a little pulley on a pole beside the tower... and down to something hanging there.",
            "Look closely at the pad you're meant to hit with the hammer.");
    }

    // Clue 2: the bucket hanging on the rope, with a bottle dripping water into it, and wet drips on the ground
    static void BuildBucketClue(Transform tower)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Dripping Bucket", tower, BucketBase, new Vector3(0.5f, 1.1f, 0.5f), new Vector3(0f, 0.4f, 0f));
        CarnivalProps.Bucket(clue, Vector3.zero, true);
        Tube(clue, Pulley - BucketBase, new Vector3(0f, 0.36f, 0f), 0.012f, Rope, 0.1f);

        // A plastic bottle hanging upside down over the bucket, with a hole, dripping
        Shapes.Part(PrimitiveType.Cylinder, "Drip Bottle", new Vector3(0.12f, 0.85f, 0f), new Vector3(0.09f, 0.13f, 0.09f), new Color(0.75f, 0.9f, 1f), clue, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", new Vector3(0.12f, 0.7f, 0f), new Vector3(0.04f, 0.02f, 0.04f), new Color(0.2f, 0.5f, 0.9f), clue, false, 0.6f);
        for (int i = 0; i < 3; i++)
        {
            GameObject drop = Shapes.Part(PrimitiveType.Sphere, "Water Drop", new Vector3(0.12f, 0.62f - i * 0.12f, 0f), new Vector3(0.018f, 0.025f, 0.018f), WaterBlue, clue, false, 0.95f);
            Shapes.SeeThrough(drop, 0.75f);
        }
        Shapes.Part(PrimitiveType.Cube, "Bottle Arm", new Vector3(0.0f, 1.0f, 0f), new Vector3(0.3f, 0.02f, 0.02f), new Color(0.55f, 0.4f, 0.25f), clue, false, 0.2f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Wet Mark", new Vector3(-0.15f + i * 0.1f, -0.61f, -0.2f + (i % 2) * 0.15f), new Vector3(0.12f, 0.004f, 0.09f), new Color(0.15f, 0.2f, 0.25f), clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "A BUCKET hangs on the end of the rope. A bottle with a hole drips water into it - drip, drip, drip. When the bucket gets heavy, it pulls the rope... and the pad goes down. DING!",
            "Follow the rope from the pad. What is hanging on the other end?");
    }

    // Clue 3: Meera's science notebook lying on the tower's base, with a drawing of the experiment
    static void BuildNotebookClue(Transform tower)
    {
        Vector3 spot = new Vector3(-0.3f, 0.405f, 0.28f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Science Notebook", tower, spot, new Vector3(0.4f, 0.15f, 0.35f), new Vector3(0f, 0.04f, 0f));
        string[] page = { "MEERA'S SCIENCE", "Water drips...", "bucket = HEAVY", "rope pulls pad", "= DING!! :)" };
        SchoolProps.OpenBook(clue, Vector3.zero, 90f, new Color(0.2f, 0.45f, 0.9f), page, 0.016f, SchoolProps.Ink, 0.15f, 0.2f);

        ClueBuilder.AddClue(clue.gameObject,
            "An open notebook on the base of the tower says \"MEERA'S SCIENCE\": \"Water drips... bucket = HEAVY... rope pulls pad = DING!!\"",
            "Is anything lying on the base of the tower?");
    }

    // Clue 4 (the trick): Dad's strength score card on the ground by his feet: "WEAK - Try again!"
    static void BuildScoreCardClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, CarnivalPeople.Dad, "Clue - Score Card", new Vector3(0.3f, 0.06f, 0.4f), new Vector3(0.35f, 0.15f, 0.35f));
        SchoolProps.Note(clue, new Vector3(0f, -0.055f, 0f), 180f, new Vector2(0.16f, 0.12f), "STRENGTH SCORE\nDAD: WEAK\nTry again!", 0.016f, new Color(0.7f, 0.1f, 0.1f));

        ClueBuilder.AddClue(clue.gameObject,
            "Dad's score card from the tower is by his feet: \"STRENGTH SCORE - DAD: WEAK. Try again!\" Hmm... he couldn't ring the bell even with the hammer!",
            "Is anything lying on the ground near the tower?");
    }
}
