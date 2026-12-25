using UnityEngine;

// Beach puzzle 10 (hard, TWO culprits): Kiran found a GIANT hole in the middle of the beach - someone could trip in it!
// Captain Pinto told a story about buried pirate gold, so Dad and Rohan dug for it (Dad says he was napping, Rohan says
// he was swimming). Six clues:
//   1. Kiran's lifeguard log: "1:00 beach smooth / 1:20 picnic umbrella - nobody there! / 1:45 GIANT HOLE!" (times)
//   2. two spades by the hole: a big grown-up spade and a small blue one with an R on it
//   3. a "PIRATE GOLD - dig here!" map drawn on a paper napkin
//   4. Dad's coffee mug is full of sand (he used it as a scoop!)
//   5. Rohan's cricket bat is caked with sand (he used it as a spade!)
//   6. the trick: Captain Pinto told the story, but his boots are clean - he was fishing on the pier
// "Ask again": once the map is found, Dad owns up for both of them. The player must pick BOTH Dad and Rohan.
public class GiantHolePuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "GiantHole/";

    static readonly Color DeepSand = new Color(0.45f, 0.36f, 0.24f);
    static readonly Vector3 HoleSpot = new Vector3(-0.6f, 0f, 2.6f);

    public override string Title => "Who Dug the Giant Hole?";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "Kiran found a giant hole in the beach! At 1:00 the beach was smooth. At 1:45 the hole was there.\n\nWho dug " +
        "it? Find all 6 clues and check the times. More than one person may have done it!";

    public override string Question => "Who dug the giant hole?";

    // Two people did it together, and the answer panel lets the player tick more than one name
    public override string Culprit => BeachPeople.Dad;
    public override string[] Culprits => new[] { BeachPeople.Dad, BeachPeople.Rohan };
    public override bool AskForSeveralCulprits => true;

    public override string SolvedText =>
        "Correct! Captain Pinto told a story about pirate gold, so Dad and Rohan dug for it. They found one old " +
        "flip-flop! Then they filled the hole in.";

    // A wrong answer explains what is missing or who did not do it
    public override string WrongTextForChoice(string[] chosen)
    {
        bool dad = System.Array.IndexOf(chosen, BeachPeople.Dad) >= 0;
        bool rohan = System.Array.IndexOf(chosen, BeachPeople.Rohan) >= 0;
        if (System.Array.IndexOf(chosen, BeachPeople.Kiran) >= 0)
            return "Not Kiran! She found the hole and wants to fill it in.";
        if (System.Array.IndexOf(chosen, BeachPeople.Pinto) >= 0)
            return "Not Captain Pinto! He told the story, but his boots are clean. He was fishing.";
        if (dad && !rohan)
            return "You found one! But there are two spades: a big one and a small one with an R.";
        if (rohan && !dad)
            return "You found one! But there are two spades: a small one and a big grown-up one.";
        return WrongText;
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Dad, AtPicnic),
        new CastSpot(BeachPeople.Rohan, AtCricketPitch),
        new CastSpot(BeachPeople.Pinto, OnThePier),
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BuildHole();

        // What each person says (in BeachPuzzles/Resources/GiantHole)
        SuspectNPC dad = Person(scene, BeachPeople.Dad);
        Say(dad, "dad", "I was having a nap under the umbrella from 1:00 till 2:00. Very relaxing.");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "I was swimming in the sea from 1:00. Look how wet I... oh. I'm dry.");
        Say(Person(scene, BeachPeople.Pinto), "pinto", "Pirate gold? Yes, I might have told a little story about pirate gold. But I was fishing here on the pier!");
        Say(Person(scene, BeachPeople.Kiran), "kiran", "A hole that big is dangerous! Somebody could fall in and twist an ankle. I'm filling it in!");

        // The 6 clues (the Hints panel lists them in this order)
        BuildLogbookClue();
        BuildSpadesClue();
        ClueObject map = BuildMapClue();
        BuildMugClue(scene);
        BuildBatClue(scene);
        BuildBootsClue(scene);

        // "Ask again": once the map is found, Dad owns up - for both of them
        SayAgain(dad, map, "dad_again", "All right, all right! Captain Pinto told us about pirate gold, so Rohan and I had a little dig. Just a little one!");
    }

    // The hole: a dark, deep circle with heaps of dug-up sand all round it
    static void BuildHole()
    {
        Transform hole = new GameObject("Giant Hole").transform;
        hole.localPosition = HoleSpot;
        Shapes.Part(PrimitiveType.Cylinder, "Hole Wet Sand", new Vector3(0f, 0.004f, 0f), new Vector3(1.6f, 0.003f, 1.6f), DeepSand, hole, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Hole Deep Sand", new Vector3(0f, 0.006f, 0f), new Vector3(1.1f, 0.003f, 1.1f), DeepSand * 0.55f, hole, false, 0.3f);
        for (int i = 0; i < 10; i++)
        {
            float angle = i * 36f * Mathf.Deg2Rad;
            Shapes.Part(PrimitiveType.Sphere, "Castle Sand Heap", new Vector3(Mathf.Cos(angle) * 1.15f, 0.02f, Mathf.Sin(angle) * 1.15f), new Vector3(0.6f, 0.28f + (i % 3) * 0.06f, 0.5f), BeachProps.SandColor * 0.95f, new Vector3(0f, -i * 36f, 0f), hole, false, 0.05f);
        }
        BeachProps.SwimFlag(hole, new Vector3(1.5f, 0f, -0.9f)); // Kiran's warning flag, stuck in beside it
    }

    // Clue 1: Kiran's lifeguard log, open on a box beside the tower
    static void BuildLogbookClue()
    {
        Vector3 spot = BeachBuilder.TowerSpot + new Vector3(-1.0f, 0f, -1.3f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Lifeguard Log", null, spot, new Vector3(0.7f, 0.7f, 0.6f), new Vector3(0f, 0.3f, 0f));
        CarnivalProps.Crate(clue, Vector3.zero, 0f, new Vector3(0.55f, 0.45f, 0.45f), "");
        string[] lines = { "LIFEGUARD LOG", "1:00 beach smooth", "1:20 picnic umbrella:", "   NOBODY there!", "1:45 GIANT HOLE!!", "   Filling it in. - K." };
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.452f, 0f), 0f, BeachPeople.LifeguardRed, lines, 0.015f, SchoolProps.Ink, 0.2f, 0.26f);

        ClueBuilder.AddClue(clue.gameObject,
            "Kiran's log: \"1:00 beach smooth. 1:20 picnic umbrella: NOBODY there! 1:45 GIANT HOLE!!\" The person " +
            "\"napping\" under the umbrella wasn't there!",
            "Look for Kiran's logbook near the lifeguard tower.");
    }

    // Clue 2: two spades by the hole - a big grown-up spade and a small blue one with an R on its handle
    static void BuildSpadesClue()
    {
        Vector3 spot = HoleSpot + new Vector3(1.6f, 0.02f, 0.5f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Two Spades", null, spot, new Vector3(1.1f, 0.25f, 1.1f), new Vector3(0f, 0.06f, 0f));
        BeachProps.Spade(clue, new Vector3(-0.1f, 0f, 0f), 60f, Color.grey, "", true);
        BeachProps.Spade(clue, new Vector3(0.25f, 0f, -0.3f), -20f, new Color(0.2f, 0.5f, 0.95f), "R", false);

        ClueBuilder.AddClue(clue.gameObject,
            "Two spades are by the hole: a big grown-up one, and a small blue one with an R. Two people were digging!",
            "Look round the edge of the hole.");
    }

    // Clue 3: a pirate treasure map drawn on a paper napkin: "PIRATE GOLD - dig here! X"
    static ClueObject BuildMapClue()
    {
        Vector3 spot = HoleSpot + new Vector3(-1.7f, 0.012f, -0.3f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Napkin Map", null, spot, new Vector3(0.45f, 0.15f, 0.45f), new Vector3(0f, 0.04f, 0f));
        Transform napkin = SchoolProps.Note(clue, Vector3.zero, 180f, new Vector2(0.24f, 0.24f), "", 0.02f, SchoolProps.Ink);
        SchoolProps.Write(napkin, "PIRATE GOLD!\n(Capt. Pinto says)\nDig in the middle\nof the beach!", new Vector2(0f, 0.04f), 0.018f, new Color(0.55f, 0.3f, 0.1f));
        SchoolProps.Line(napkin, new Vector2(-0.03f, -0.09f), new Vector2(0.03f, -0.05f), 0.008f, new Color(0.85f, 0.1f, 0.1f), 0.001f);
        SchoolProps.Line(napkin, new Vector2(-0.03f, -0.05f), new Vector2(0.03f, -0.09f), 0.008f, new Color(0.85f, 0.1f, 0.1f), 0.001f);
        Shapes.Part(PrimitiveType.Sphere, "Coffee Drip", new Vector3(0.08f, -0.07f, -0.002f), new Vector3(0.04f, 0.03f, 0.002f), new Color(0.35f, 0.2f, 0.1f), napkin, false, 0.7f);

        return ClueBuilder.AddClue(clue.gameObject,
            "A napkin map says \"PIRATE GOLD! (Capt. Pinto says) Dig in the middle of the beach!\" There's a coffee stain " +
            "on it...",
            "Is there any paper near the hole?");
    }

    // Clue 4: Dad's coffee mug, full to the top with sand
    static void BuildMugClue(PuzzleScene scene)
    {
        Vector3 mug = RightPalm(scene, BeachPeople.Dad);
        Transform clue = ClueOnPerson(scene, BeachPeople.Dad, "Clue - Sandy Mug", mug, new Vector3(0.18f, 0.2f, 0.18f));
        Shapes.Part(PrimitiveType.Sphere, "Castle Sand Heap", new Vector3(0f, 0.055f, 0f), new Vector3(0.085f, 0.05f, 0.085f), BeachProps.SandColor, clue, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Castle Sand Heap", new Vector3(0.03f, -0.04f, 0.042f), new Vector3(0.03f, 0.04f, 0.01f), BeachProps.SandColor, clue, false, 0.05f);

        // A dirty mug, so the sand shows up on the white mug: darker wet lumps on the heap, sand spilt round the rim,
        // and sandy smears and drips down the outside (not on the handle side, +x)
        Color wetSand = BeachProps.WetSandColor, dirt = DeepSand;
        Shapes.Part(PrimitiveType.Sphere, "Castle Sand Heap", new Vector3(-0.02f, 0.085f, 0.015f), new Vector3(0.035f, 0.025f, 0.035f), wetSand, clue, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Castle Sand Heap", new Vector3(0.02f, 0.075f, -0.02f), new Vector3(0.03f, 0.02f, 0.03f), dirt, clue, false, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Castle Sand Heap", new Vector3(0f, 0.05f, 0f), new Vector3(0.092f, 0.006f, 0.092f), wetSand, clue, false, 0.05f);
        float[] smearAngles = { -150f, -110f, -60f, -15f, 25f, 160f };
        float[] smearHeights = { -0.01f, 0.02f, -0.025f, 0.015f, -0.03f, 0.025f };
        for (int i = 0; i < smearAngles.Length; i++)
        {
            float a = smearAngles[i] * Mathf.Deg2Rad;
            Vector3 onSide = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.041f;
            Color c = i % 2 == 0 ? dirt : wetSand;
            Shapes.Part(PrimitiveType.Sphere, "Castle Sand Heap", onSide + Vector3.up * smearHeights[i], new Vector3(0.028f, 0.022f, 0.006f), c, new Vector3(0f, smearAngles[i], 0f), clue, false, 0.05f);
        }
        float[] dripAngles = { -40f, 5f, 140f }; // sand running down from the rim
        for (int i = 0; i < dripAngles.Length; i++)
        {
            float a = dripAngles[i] * Mathf.Deg2Rad;
            Vector3 onSide = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.041f;
            Shapes.Part(PrimitiveType.Cube, "Castle Sand Heap", onSide + Vector3.up * 0.03f, new Vector3(0.008f, 0.04f, 0.004f), dirt, new Vector3(0f, dripAngles[i], 0f), clue, false, 0.05f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Dad's coffee mug is full of sand, not coffee! It was used as a scoop.",
            "What is everyone holding?");
    }

    // Clue 5: Rohan's cricket bat, caked with damp sand all over its blade
    static void BuildBatClue(PuzzleScene scene)
    {
        Transform bat = Person(scene, BeachPeople.Rohan).transform.Find("Cricket Bat");
        Transform parent = bat != null ? bat : Person(scene, BeachPeople.Rohan).transform;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sandy Bat", parent, new Vector3(0f, 0.3f, 0.02f), new Vector3(0.2f, 0.6f, 0.12f), Vector3.zero);
        Blobs(clue, new Vector3(0f, -0.05f, 0.012f), new Vector3(0.09f, 0.4f, 0.01f), 9, 0.045f, DeepSand * 1.4f, 0.1f, 55);
        Blobs(clue, new Vector3(0f, -0.05f, -0.03f), new Vector3(0.09f, 0.4f, 0.01f), 6, 0.04f, DeepSand * 1.4f, 0.1f, 56);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's cricket bat is covered in damp sand, as if it was used as a spade!",
            "Look at the cricket bat.");
    }

    // Clue 6 (the trick): Captain Pinto's yellow boots are clean and dry - not a grain of sand on them
    static void BuildBootsClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, BeachPeople.Pinto, "Clue - Clean Boots", new Vector3(0f, 0.22f, 0.08f), new Vector3(0.5f, 0.45f, 0.35f));
        ClueBuilder.AddClue(clue.gameObject,
            "Captain Pinto's yellow boots are clean and dry. He was fishing on the pier.",
            "Look at Captain Pinto's boots.");
    }
}
