using UnityEngine;

// Carnival puzzle 10 (hard, TWO culprits): the goats have escaped from the petting zoo!
// Rohan and Meera felt sorry for them and let them out "just for ten minutes" to see the lights:
// Meera opened the gate and Rohan led them out with goat food. Six clues:
//   1. the open gate with Mr. Singh's note: "Locked at 7:00" (times)
//   2. a pink hair tie caught on the gate latch (Meera's ponytail has lost its tie)
//   3. goat food pellets in Rohan's hand
//   4. a note: "R + M - free the goats for 10 minutes! Pinky promise - shh!"
//   5. the Ferris wheel sign: closed for a safety check 7:00 - 7:20 - but Rohan says he was riding it (times)
//   6. the trick: a goat-nibbled candy floss stick by Dad (a goat robbed him - he didn't help them)
// "Ask again": once the note is found, Meera owns up for both of them. The player must pick BOTH.
public class GoatsPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "Goats/";

    static readonly Color GoatFood = new Color(0.55f, 0.38f, 0.2f);
    static readonly Color HairTiePink = new Color(0.95f, 0.3f, 0.5f);

    public override string Title => "Who Let the Goats Out?";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "The goats have escaped from the petting zoo! Pepper is eating candy floss, Ginger is trotting round the carousel, " +
        "and Coco is nibbling the queue for the Ferris wheel!\n\n" +
        "Mr. Singh locked the gate at 7:00 - and by 7:10 the goats were out. Who let them out? Find all 6 clues, " +
        "check the times - and be careful: maybe more than one person did it!";

    public override string Question => "Who let the goats out?";

    // Two people did it together, and the answer panel lets the player tick more than one name
    public override string Culprit => CarnivalPeople.Meera;
    public override string[] Culprits => new[] { CarnivalPeople.Rohan, CarnivalPeople.Meera };
    public override bool AskForSeveralCulprits => true;

    public override string SolvedText =>
        "Correct! Rohan and Meera felt sorry for the goats, so they let them out \"just for ten minutes\" to see the carnival " +
        "lights. Meera opened the gate and Rohan led them out with goat food. Now they're helping Mr. Singh round them up - " +
        "one candy floss at a time!";

    // A wrong answer explains what is missing or who did not do it
    public override string WrongTextForChoice(string[] chosen)
    {
        bool rohan = System.Array.IndexOf(chosen, CarnivalPeople.Rohan) >= 0;
        bool meera = System.Array.IndexOf(chosen, CarnivalPeople.Meera) >= 0;
        if (System.Array.IndexOf(chosen, CarnivalPeople.Singh) >= 0)
            return "Not Mr. Singh! He locked the gate at 7:00 - they're his goats, and he's been chasing them all night.";
        if (System.Array.IndexOf(chosen, CarnivalPeople.Dad) >= 0)
            return "Not Dad! A goat ate his candy floss - he was robbed, he didn't help them escape.";
        if (rohan && !meera)
            return "You found one of them! But Rohan had a partner. Read the pinky-promise note again: R + M.";
        if (meera && !rohan)
            return "You found one of them! But Meera had a partner. Read the pinky-promise note again: R + M.";
        return WrongText;
    }

    // The player starts in the middle of the fair, looking north towards the petting zoo
    public override Vector3 PlayerStart => AtTheCrossroads;
    public override float PlayerFacing => 25f;

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Rohan, AtFerrisWheel),
        new CastSpot(CarnivalPeople.Meera, AtCarousel),
        new CastSpot(CarnivalPeople.Singh, AtPettingZoo),
        new CastSpot(CarnivalPeople.Dad, OnCrossPathEast),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The gate is wide open and the goats are wandering round the fair
        CarnivalBuilder.OpenPenGate(100f);
        MoveGoat(0, new Vector3(-3.2f, 0f, -3.6f), 200f);   // Pepper, by Auntie Rosa's stall and the candy floss
        MoveGoat(1, new Vector3(-5.2f, 0f, 4.4f), 120f);    // Ginger, by the carousel
        MoveGoat(2, new Vector3(3.4f, 0f, 14.6f), 250f);    // Coco, by the Ferris wheel queue
        CarnivalProps.CandyFloss(null, new Vector3(-3.0f, 0.02f, -3.1f), 1f, new Vector3(0f, 0f, 80f)); // the candy floss Pepper found

        // Meera's ponytail has lost its pink hair tie
        Transform tie = Person(scene, CarnivalPeople.Meera).head.Find(CarnivalPeople.HairTieName);
        if (tie != null) tie.gameObject.SetActive(false);

        // What each person says (in CarnivalPuzzles/Resources/Goats)
        SuspectNPC meera = Person(scene, CarnivalPeople.Meera);
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "Goats? I've been on the Ferris wheel since seven o'clock. The view is amazing!");
        Say(meera, "meera", "The poor goats looked so bored in their pen. I mean... I don't know anything about goats.");
        Say(Person(scene, CarnivalPeople.Singh), "singh", "I locked the gate myself at seven o'clock! By ten past seven, Pepper was eating candy floss!");
        Say(Person(scene, CarnivalPeople.Dad), "dad", "A goat ate my candy floss! Right out of my hand! I'm all sticky now.");

        // The 6 clues (the Hints panel lists them in this order)
        BuildGateClue();
        BuildHairTieClue();
        BuildGoatFoodClue(scene);
        ClueObject note = BuildPromiseNoteClue();
        BuildFerrisWheelSignClue();
        BuildNibbledFlossClue(scene);

        // "Ask again": once the note is found, Meera owns up - for both of them
        SayAgain(meera, note, "meera_again", "Okay, it was us! I opened the gate, and Rohan led them out with goat food. Just for ten minutes, to see the lights!");
    }

    // Move one of the goats out of the pen to a new spot
    static void MoveGoat(int index, Vector3 position, float yaw)
    {
        Transform goat = CarnivalBuilder.Goats[index];
        goat.position = position;
        goat.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    // Clue 1: the gate, wide open, with Mr. Singh's note: "Locked at 7:00"
    static void BuildGateClue()
    {
        Transform gate = CarnivalBuilder.PenGate;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Open Gate", gate, new Vector3(0f, 0.6f, 0.6f), new Vector3(0.4f, 1.2f, 1.3f), Vector3.zero);
        Transform note = SchoolProps.OnSurface(clue, "Gate Note", new Vector3(-0.035f, 0.15f, 0f), Vector3.left);
        Shapes.Part(PrimitiveType.Cube, "Paper", new Vector3(0f, 0f, 0.001f), new Vector3(0.3f, 0.2f, 0.002f), SchoolProps.Paper, note, false, 0.05f);
        SchoolProps.Write(note, "LOCKED AT 7:00\n- Mr. Singh", Vector2.zero, 0.035f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "The petting zoo gate is WIDE OPEN. A note on it says: \"LOCKED AT 7:00 - Mr. Singh\". So somebody opened it after seven o'clock.",
            "Go to the petting zoo. Look at the gate.");
    }

    // Clue 2: a pink hair tie caught on the gate's latch
    static void BuildHairTieClue()
    {
        // (on the gate itself, next to its latch, so it swung open with the gate)
        Transform clue = ClueBuilder.MakeClueArea("Clue - Pink Hair Tie", CarnivalBuilder.PenGate, CarnivalBuilder.PenGateLatchOnGate + new Vector3(-0.05f, 0f, -0.08f), new Vector3(0.35f, 0.3f, 0.35f), Vector3.zero);
        Shapes.Part(PrimitiveType.Sphere, "Hair Tie", Vector3.zero, Vector3.one * 0.05f, HairTiePink, clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Hair Tie Band", new Vector3(0f, -0.02f, 0f), new Vector3(0.05f, 0.006f, 0.05f), HairTiePink, new Vector3(70f, 0f, 0f), clue, false, 0.5f);

        ClueBuilder.AddClue(clue.gameObject,
            "A PINK HAIR TIE is caught on the gate's latch - the kind you put round a ponytail. Look at everyone's hair: whose ponytail has lost its tie?",
            "Look closely at the latch of the petting zoo gate.");
    }

    // Clue 3: goat food pellets in Rohan's hand
    static void BuildGoatFoodClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, CarnivalPeople.Rohan, "Clue - Goat Food", GoatFood, 400);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's hand is full of brown GOAT FOOD pellets - the kind you hold out to make goats follow you!",
            "Look at everyone's hands. Is anybody holding something goats like to eat?");
    }

    // Clue 4: a folded note on the hay bale outside the pen: "R + M - free the goats for 10 minutes! Pinky promise - shh!"
    static ClueObject BuildPromiseNoteClue()
    {
        Vector3 spot = new Vector3(6.4f, 0.01f, 15.9f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Pinky Promise Note", null, spot, new Vector3(0.4f, 0.12f, 0.4f), new Vector3(0f, 0.03f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 90f, new Vector2(0.24f, 0.18f), "R + M\nFree the goats\nfor 10 minutes!\nPinky promise\n- shh!", 0.02f, new Color(0.85f, 0.2f, 0.45f));

        return ClueBuilder.AddClue(clue.gameObject,
            "A note on the ground by the gate says: \"R + M - Free the goats for 10 minutes! Pinky promise - shh!\" Two people planned this together!",
            "Search the ground outside the petting zoo gate.");
    }

    // Clue 5: the Ferris wheel sign: closed for a safety check from 7:00 to 7:20
    static void BuildFerrisWheelSignClue()
    {
        Vector3 foot = new Vector3(2.6f, 0f, 17.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Ferris Wheel Closed", null, foot, new Vector3(1f, 2f, 0.5f), new Vector3(0f, 1f, 0f));
        CarnivalProps.SignOnPost(clue, Vector3.zero, Vector3.back, 1.1f, new Vector2(0.9f, 0.5f), "CLOSED for a\nsafety check\n7:00 - 7:20", Color.white, new Color(0.7f, 0.1f, 0.1f), 0.07f);

        ClueBuilder.AddClue(clue.gameObject,
            "A sign at the Ferris wheel says it was CLOSED for a safety check from 7:00 to 7:20. Nobody was riding it at seven o'clock!",
            "Look for a sign by the Ferris wheel. When was it open?");
    }

    // Clue 6 (the trick): a candy floss stick by Dad's feet with big goat bites out of it
    static void BuildNibbledFlossClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, CarnivalPeople.Dad, "Clue - Nibbled Candy Floss", new Vector3(-0.35f, 0.08f, 0.3f), new Vector3(0.35f, 0.2f, 0.4f));
        Transform floss = CarnivalProps.CandyFloss(clue, new Vector3(0f, -0.06f, 0f), 0.8f, new Vector3(0f, 30f, 80f));
        for (int i = 0; i < floss.childCount; i++)
            if (i % 2 == 0 && floss.GetChild(i).name == "Candy Floss Puff") floss.GetChild(i).gameObject.SetActive(false); // big bites gone

        ClueBuilder.AddClue(clue.gameObject,
            "By Dad's feet is a candy floss stick with big GOAT-SIZED bites out of it. A goat ate Dad's candy floss... so Dad has been near a goat - but that doesn't mean he let it out!",
            "Look at the ground round everyone's feet.");
    }
}
