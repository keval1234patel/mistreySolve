using UnityEngine;

// Space puzzle 20 (hard, TWO culprits): every packet of astronaut ice cream has vanished from the freezer overnight!
// Commander Asha and Dadi couldn't sleep, so they had a midnight feast at the big window, watching the Earth and telling
// stories. Six clues:
//   1. Chef Marco's freezer log: "9:00 pm 9 ice creams / 11:00 pm still 9 / 7:00 am ALL GONE!" (times)
//   2. the night log on the control screen: "11:30 pm - Commander + 1 guest at the window" (times)
//   3. by the observation bench: empty ice-cream packets and TWO spoons
//   4. Dadi's cream shawl, left on the bench
//   5. Commander Asha's gold star badge, dropped under the bench
//   6. the trick: Rohan has chocolate on his hand - but it's from his chocolate pudding at breakfast
// "Ask again": once the packets and spoons are found, Commander Asha owns up for both of them.
// The player must pick BOTH Commander Asha and Dadi.
public class IceCreamMysteryPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "IceCreamMystery/";

    static readonly Color IcePink = new Color(0.95f, 0.55f, 0.75f);
    static readonly Color ShawlCream = new Color(0.95f, 0.9f, 0.78f);
    static readonly Color Chocolate = new Color(0.35f, 0.2f, 0.1f);

    public override string Title => "The Great Ice Cream Mystery";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "Chef Marco opened the freezer this morning... and every packet of astronaut ice cream was GONE! At 11:00 last night all nine " +
        "were still there.\n\n" +
        "Who ate the astronaut ice cream? Find all 6 clues, check the times - and be careful: maybe more than one person did it!";

    public override string Question => "Who ate the astronaut ice cream?";

    // Two people did it together, and the answer panel lets the player tick more than one name
    public override string Culprit => SpacePeople.Asha;
    public override string[] Culprits => new[] { SpacePeople.Asha, SpacePeople.Dadi };
    public override bool AskForSeveralCulprits => true;

    public override string SolvedText =>
        "Correct! Commander Asha and Dadi couldn't sleep, so they had a midnight feast by the big window - astronaut ice cream, " +
        "watching the Earth and telling stories until very late. They say sorry to Chef Marco, and Commander Asha orders a whole " +
        "new box of ice cream - with an extra packet for every child on the station!";

    // A wrong answer explains what is missing or who did not do it
    public override string WrongTextForChoice(string[] chosen)
    {
        bool asha = System.Array.IndexOf(chosen, SpacePeople.Asha) >= 0;
        bool dadi = System.Array.IndexOf(chosen, SpacePeople.Dadi) >= 0;
        if (System.Array.IndexOf(chosen, SpacePeople.Marco) >= 0)
            return "Not Chef Marco! It's his freezer - he's the one who found the ice cream gone.";
        if (System.Array.IndexOf(chosen, SpacePeople.Rohan) >= 0)
            return "Not Rohan! The chocolate on his hand is from his chocolate pudding at breakfast - and he was asleep at 11:30 pm.";
        if (asha && !dadi)
            return "You found one of them! But there are TWO spoons by the bench - and whose shawl was left behind?";
        if (dadi && !asha)
            return "You found one of them! But there are TWO spoons by the bench - and whose gold badge is under it?";
        return WrongText;
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Asha, AtControlDesk),
        new CastSpot(SpacePeople.Dadi, AtPods),
        new CastSpot(SpacePeople.Marco, AtFreezer),
        new CastSpot(SpacePeople.Rohan, AtMissionTable),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SpaceBuilder.IceCreams.gameObject.SetActive(false); // the freezer is empty
        SpaceBuilder.SetClock(7, 20);

        // What each person says (in SpacePuzzles/Resources/IceCreamMystery)
        SuspectNPC asha = Person(scene, SpacePeople.Asha);
        Say(asha, "asha", "I went to bed at 10:00, as always. A commander needs her sleep!");
        Say(Person(scene, SpacePeople.Dadi), "dadi", "I slept like a baby, beta. Space beds are very comfy. Yawn!");
        Say(Person(scene, SpacePeople.Marco), "marco", "All nine ice creams were there at 11:00 last night. Now - nothing! Not even one!");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "I had chocolate pudding for breakfast. Not ice cream! I wish it was ice cream.");

        // The 6 clues (the Hints panel lists them in this order)
        BuildFreezerLogClue();
        BuildNightLogClue();
        ClueObject packets = BuildPacketsClue();
        BuildShawlClue();
        BuildBadgeClue();
        BuildChocolateClue(scene);

        // "Ask again": once the packets are found, Commander Asha owns up - for both of them
        SayAgain(asha, packets, "asha_again", "Oh dear. You've found us out! Dadi and I couldn't sleep, so we watched the Earth and ate ice cream. It was a lovely midnight feast!");
    }

    // Clue 1: Chef Marco's freezer log, stuck on the freezer
    static void BuildFreezerLogClue()
    {
        Vector3 spot = SpaceBuilder.FreezerSpot + new Vector3(-0.47f, 1.0f, 0.3f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Freezer Log", null, spot, new Vector3(0.2f, 0.4f, 0.35f), Vector3.zero);
        Transform paper = SchoolProps.OnSurface(clue, "Log Paper", Vector3.zero, Vector3.left);
        Shapes.Part(PrimitiveType.Cube, "Note Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.24f, 0.3f, 0.003f), Color.white, paper, false, 0.1f);
        SchoolProps.Write(paper, "ICE CREAM\n9:00 pm  9\n11:00 pm  9\n7:00 am  0 !!!\n- Marco", Vector2.zero, 0.025f, new Color(0.7f, 0.1f, 0.1f)).transform.localPosition += new Vector3(0f, 0f, -0.003f);

        ClueBuilder.AddClue(clue.gameObject,
            "Chef Marco's freezer log: \"ICE CREAM - 9:00 pm: 9. 11:00 pm: 9. 7:00 am: 0!!!\" So it vanished between 11:00 pm and 7:00 am.",
            "Look at the paper stuck on the freezer door.");
    }

    // Clue 2: the station's night log on the control screen
    static void BuildNightLogClue()
    {
        SpaceBuilder.ControlScreen.text = "NIGHT LOG\n11:30 pm: Commander\n+ 1 guest at window";
        SpaceBuilder.ControlScreen.characterSize *= 0.6f;
        Vector3 screen = SpaceBuilder.ControlDeskTop + new Vector3(0f, 0.5f, 0.5f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Night Log", null, screen, new Vector3(1.3f, 0.8f, 0.3f), Vector3.zero);

        ClueBuilder.AddClue(clue.gameObject,
            "The station's NIGHT LOG on the control screen: \"11:30 pm: Commander + 1 guest at window\". Somebody wasn't asleep at all!",
            "Read the big screen on the control desk.");
    }

    // Clue 3: empty ice-cream packets and two spoons, by the observation bench
    static ClueObject BuildPacketsClue()
    {
        Vector3 spot = SpaceBuilder.ObservationBench + new Vector3(0f, 0f, 0.55f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Packets", null, spot, new Vector3(1.4f, 0.3f, 0.6f), new Vector3(0f, 0.1f, 0f));
        for (int i = 0; i < 9; i++)
            SpaceProps.EmptyPouch(clue, new Vector3(-0.55f + i * 0.14f, 0.002f + (i % 2) * 0.006f, Mathf.Sin(i * 1.7f) * 0.12f), i * 40f, IcePink);
        for (int s = 0; s < 2; s++)
            Shapes.Part(PrimitiveType.Cube, "Spoon Steel", new Vector3(-0.15f + s * 0.35f, 0.02f, 0.18f), new Vector3(0.12f, 0.008f, 0.025f), new Color(0.78f, 0.8f, 0.83f), new Vector3(0f, s * 50f + 10f, 0f), clue, false, 0.9f);

        return ClueBuilder.AddClue(clue.gameObject,
            "By the bench at the big window: NINE empty ice-cream packets... and TWO spoons! Two people had a midnight feast here, watching the Earth.",
            "Look on the floor in front of the bench by the big window.");
    }

    // Clue 4: Dadi's cream shawl, left on the bench
    static void BuildShawlClue()
    {
        Vector3 seat = SpaceBuilder.ObservationBench + new Vector3(-0.45f, SpaceBuilder.BenchSeatY, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Shawl", null, seat, new Vector3(0.5f, 0.25f, 0.45f), new Vector3(0f, 0.06f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Shawl Cloth", new Vector3(0f, 0.025f, 0f), new Vector3(0.32f, 0.05f, 0.26f), ShawlCream, new Vector3(0f, 15f, 0f), clue, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Shawl Border", new Vector3(0f, 0.051f, 0.1f), new Vector3(0.32f, 0.003f, 0.03f), new Color(0.75f, 0.15f, 0.15f), new Vector3(0f, 15f, 0f), clue, false, 0.05f);

        ClueBuilder.AddClue(clue.gameObject,
            "A soft CREAM SHAWL with a red border, left on the bench by the window. Who wears a shawl like that...?",
            "Look on the bench by the big window.");
    }

    // Clue 5: Commander Asha's gold star badge, dropped under the bench
    static void BuildBadgeClue()
    {
        Vector3 spot = SpaceBuilder.ObservationBench + new Vector3(0.45f, 0.006f, -0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Gold Badge", null, spot, new Vector3(0.35f, 0.2f, 0.35f), new Vector3(0f, 0.05f, 0f));
        GameObject badge = Shapes.Part(PrimitiveType.Cylinder, "Badge Gold", Vector3.zero, new Vector3(0.07f, 0.004f, 0.07f), new Color(0.95f, 0.78f, 0.3f), clue, false, 0.95f);
        Shapes.Glow(badge, new Color(0.3f, 0.24f, 0.05f));
        Transform label = SchoolProps.FlatOn(clue, "Badge Words", new Vector3(0f, 0.005f, 0f), 0f);
        SchoolProps.Write(label, "COMMANDER", Vector2.zero, 0.009f, Color.black);

        ClueBuilder.AddClue(clue.gameObject,
            "Under the bench: a shiny GOLD BADGE that says COMMANDER! It must have fallen off somebody's jumpsuit.",
            "Look on the floor under the bench by the big window.");
    }

    // Clue 6 (the trick): chocolate on Rohan's hand
    static void BuildChocolateClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, SpacePeople.Rohan, "Clue - Chocolate Hand", Chocolate, 720);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's fingers are covered in CHOCOLATE! Was it chocolate ice cream...? (The packets by the window were strawberry pink.)",
            "Look at everyone's hands.");
    }
}
