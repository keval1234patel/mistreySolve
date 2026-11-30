using UnityEngine;

// Party puzzle 10 (hard, TWO culprits): before the cake was cut, one slice was already missing!
// Rohan and Aarav took it together while Mom went to fetch the matches (5:35 to 5:45). Five clues:
//   1. the party photos: the cake is whole at 5:30, a slice is missing at 5:45 (times)
//   2. a secret signal written on a napkin: "When Mom goes out - 2 thumbs up = GO! R + A"
//   3. pink icing on Rohan's fingers
//   4. pink icing on Aarav's fingers
//   5. the trick: Dadi's handbag full of toffee wrappers (she loves sweets - but never cake before the candles!)
// "Ask again": once the napkin is found, Rohan owns up. The player must pick BOTH Rohan and Aarav.
public class CakeMysteryPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "CakeMystery/";

    public override string Title => "The Great Cake Mystery";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "It's time to light the candles and sing \"Happy Birthday\"... but one slice of Meera's cake is already missing!\n\n" +
        "Mom went to fetch the matches at 5:35 and came back at 5:45. Who ate the slice? Find all 5 clues, check the " +
        "times - and be careful: maybe more than one person did it!";

    public override string Question => "Who ate the slice of cake?";

    // Two people did it together, and the answer panel lets the player tick more than one name
    public override string Culprit => PartyPeople.Rohan;
    public override string[] Culprits => new[] { PartyPeople.Rohan, PartyPeople.Aarav };
    public override bool AskForSeveralCulprits => true;

    public override string SolvedText =>
        "Correct! Rohan and Aarav planned it together! When Mom went out at 5:35, they gave each other two thumbs up " +
        "and shared one slice - with sticky pink fingers to prove it. Luckily, there's plenty of cake left for everyone!";

    // A wrong answer explains what is missing or who did not do it
    public override string WrongTextForChoice(string[] chosen)
    {
        bool rohan = System.Array.IndexOf(chosen, PartyPeople.Rohan) >= 0;
        bool aarav = System.Array.IndexOf(chosen, PartyPeople.Aarav) >= 0;
        if (System.Array.IndexOf(chosen, PartyPeople.Dadi) >= 0)
            return "Not Dadi! She only eats toffees - and there is no pink icing on her fingers.";
        if (System.Array.IndexOf(chosen, PartyPeople.Mom) >= 0)
            return "Not Mom! She was out fetching the matches when the slice vanished.";
        if (rohan && !aarav)
            return "You found one of them! But Rohan had a partner. Read the secret napkin again: R + A.";
        if (aarav && !rohan)
            return "You found one of them! But Aarav had a partner. Read the secret napkin again: R + A.";
        return WrongText;
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Rohan, DiningByArch),
        new CastSpot(PartyPeople.Aarav, ByTheMagicCorner),
        new CastSpot(PartyPeople.Dadi, BySofa),
        new CastSpot(PartyPeople.Mom, ByTheTv),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The cake with one slice missing (the cut faces the room)
        PartyBuilder.Cake.gameObject.SetActive(false);
        PartyProps.BirthdayCake(null, PartyBuilder.CakeTableTop, true);

        // What each person says (in PartyPuzzles/Resources/CakeMystery)
        SuspectNPC rohan = Person(scene, PartyPeople.Rohan);
        Say(rohan, "rohan", "Cake before the candles? That's against the rules!");
        Say(Person(scene, PartyPeople.Aarav), "aarav", "I was helping Mr. Mystico with his magic tricks the whole time.");
        Say(Person(scene, PartyPeople.Dadi), "dadi", "Sweets? Me? Well... maybe one or two toffees. But never cake before the candles!");
        Say(Person(scene, PartyPeople.Mom), "mom", "I went out to fetch the matches at 5:35. When I came back at 5:45, a slice was gone!");

        // The 5 clues (the Hints panel lists them in this order)
        PhotoBoardClue();
        ClueObject napkin = BuildNapkinClue();
        BuildIcingClue(scene, PartyPeople.Rohan, 100);
        BuildIcingClue(scene, PartyPeople.Aarav, 110);
        BuildToffeeClue();

        // "Ask again": once the napkin is found, Rohan owns up - for both of them
        SayAgain(rohan, napkin, "rohan_again", "Okay... we had ONE tiny slice. But Aarav did the thumbs-up first!");
    }

    // Clue 1: the party photos: the cake is whole at 5:30, a slice is missing at 5:45
    static void PhotoBoardClue()
    {
        Transform clue = PhotoBoard("Clue - Party Photos", new[] { ("5:00", "party"), ("5:30", "cake"), ("5:45", "cake cut"), ("5:50", "party") });
        ClueBuilder.AddClue(clue.gameObject,
            "The party photos have times on them. At 5:30 the cake is whole - but at 5:45 a slice is missing! It happened while Mom was out.",
            "There are photos on the wall by the archway. Look at the cake in them.");
    }

    // Clue 2: a paper napkin on the coffee table with a secret plan scribbled on it
    static ClueObject BuildNapkinClue()
    {
        Vector3 spot = PartyBuilder.CoffeeTableTop + new Vector3(0.05f, 0.002f, -0.02f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Secret Napkin", null, spot, new Vector3(0.3f, 0.1f, 0.3f), new Vector3(0f, 0.02f, 0f));
        Transform napkin = SchoolProps.Note(clue, Vector3.zero, 90f, new Vector2(0.2f, 0.2f), "", 0.012f, SchoolProps.Ink);
        Color pencil = new Color(0.25f, 0.25f, 0.3f);
        SchoolProps.Write(napkin, "SECRET SIGNAL:\nWhen Mom goes out,\n2 thumbs up = GO!\n\n- R + A", Vector2.zero, 0.014f, pencil);
        Shapes.Part(PrimitiveType.Sphere, "Icing Smudge", new Vector3(0.07f, -0.07f, -0.002f), new Vector3(0.03f, 0.02f, 0.002f), PartyProps.IcingPink, napkin, false, 0.8f);

        return ClueBuilder.AddClue(clue.gameObject,
            "A napkin on the coffee table, with a pink icing smudge, says: \"SECRET SIGNAL: When Mom goes out, 2 thumbs up = GO! - R + A\"",
            "Somebody wrote a secret plan. Look on the coffee table.");
    }

    // Clues 3 and 4: sticky pink icing on someone's fingers
    static void BuildIcingClue(PuzzleScene scene, string name, int seed)
    {
        Transform clue = MarksOnHand(scene, name, "Clue - Icing on " + name, PartyProps.IcingPink, seed, false);
        ClueBuilder.AddClue(clue.gameObject,
            name + "'s fingers are covered in sticky PINK ICING - the same pink as Meera's birthday cake!",
            "Look at everyone's hands. Whose fingers are sticky and pink?");
    }

    // Clue 5 (the trick): Dadi's handbag on the armchair, full of toffee wrappers
    static void BuildToffeeClue()
    {
        Vector3 seat = PartyBuilder.ArmchairSeat + new Vector3(0f, 0.105f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Toffee Wrappers", null, seat, new Vector3(0.45f, 0.3f, 0.45f), new Vector3(0f, 0.1f, 0f));
        Color bag = new Color(0.5f, 0.12f, 0.15f);
        Shapes.Part(PrimitiveType.Cube, "Handbag", new Vector3(0f, 0.09f, 0f), new Vector3(0.26f, 0.18f, 0.1f), bag, new Vector3(0f, 50f, 0f), clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Handbag Handle", new Vector3(0f, 0.22f, 0f), new Vector3(0.14f, 0.015f, 0.015f), bag * 0.8f, new Vector3(0f, 50f, 0f), clue, false);
        Shapes.Part(PrimitiveType.Cube, "Handbag Clasp", new Vector3(0f, 0.17f, 0f), new Vector3(0.04f, 0.02f, 0.11f), new Color(0.85f, 0.7f, 0.3f), new Vector3(0f, 50f, 0f), clue, false, 0.9f);
        for (int i = 0; i < 8; i++) // shiny, twisted toffee wrappers spilling out
        {
            Vector3 spot = new Vector3(-0.15f + (i % 4) * 0.1f, 0.01f + (i / 4) * 0.15f, 0.1f - (i % 3) * 0.06f);
            Shapes.Part(PrimitiveType.Capsule, "Toffee Wrapper", spot, new Vector3(0.025f, 0.03f, 0.025f), PartyProps.PartyColors[i % PartyProps.PartyColors.Length], new Vector3(0f, i * 40f, 90f), clue, false, 0.95f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Dadi's handbag is on the armchair, with lots of shiny toffee wrappers spilling out of it! Dadi does love sweets...",
            "Somebody has a secret sweet tooth. Whose bag is on the armchair?");
    }
}
