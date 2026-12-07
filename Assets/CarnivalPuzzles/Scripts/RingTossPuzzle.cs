using UnityEngine;

// Carnival puzzle 6 (medium, with a trick clue): at the ring toss EVERY ring lands, and the prizes have nearly
// run out. Kind Mr. Singh swapped the narrow-necked bottles for wide ones so more children could win.
// Four clues: a crate marked WIDE NECK BOTTLES (with the old narrow bottles inside), his open toolbox,
// a note on the counter signed "S.", and the trick: Rohan's big pile of prizes (he's just a good bowler).
public class RingTossPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "RingToss/";

    public override string Title => "The Too-Easy Ring Toss";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "At the ring toss, EVERY ring is landing on a bottle! Everybody is winning, and the prizes have almost run out. " +
        "Somebody has changed the game.\n\n" +
        "Who made the ring toss so easy? Find all 4 clues - and watch out for a trick!";

    public override string Question => "Who made the ring toss so easy?";

    public override string Culprit => CarnivalPeople.Singh;

    public override string SolvedText =>
        "Correct! Kind Mr. Singh saw that nobody was winning, so he swapped the narrow bottles for wide ones from his crate. " +
        "\"Every child should win something tonight!\" he said. And Rohan's prizes? He won them fair and square - " +
        "he really is a good bowler!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Rohan: return "Not Rohan! He won lots of prizes because he's a great bowler - but he didn't change the bottles. Who has a toolbox?";
            case CarnivalPeople.Rosa: return "Not Auntie Rosa! She was busy at her own stall - and she's sad that nobody is buying candy floss.";
            case CarnivalPeople.Dad: return "Not Dad! He was just very surprised to win something for once.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Singh, AtRingToss),
        new CastSpot(CarnivalPeople.Rohan, AtStriker),
        new CastSpot(CarnivalPeople.Rosa, BesideRosasStall),
        new CastSpot(CarnivalPeople.Dad, AtLostAndFound),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BuildEasyGame();

        // What each person says (in CarnivalPuzzles/Resources/RingToss)
        Say(Person(scene, CarnivalPeople.Singh), "singh", "Ring toss too easy? Hmm. Maybe the children are just very, very good this year!");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "I won five prizes! I'm a cricket bowler. I never miss!");
        Say(Person(scene, CarnivalPeople.Rosa), "rosa", "Everyone is walking past with prizes, and nobody is buying my candy floss!");
        Say(Person(scene, CarnivalPeople.Dad), "dad", "I won a prize on my very first throw! I've never won anything before!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildCrateClue();
        BuildToolboxClue();
        BuildNoteClue();
        BuildPrizePileClue(scene);
    }

    // The game now: wide-necked bottles with rings round lots of their necks, and almost no prizes left
    static void BuildEasyGame()
    {
        Transform stall = CarnivalBuilder.RingToss;
        CarnivalBuilder.RingTossBottles.gameObject.SetActive(false);
        CarnivalBuilder.RingTossPrizes.gameObject.SetActive(false);
        CarnivalProps.TeddyBear(stall, new Vector3(0.9f, 1.62f, -1.1f), 0.9f, CarnivalProps.FairColors[2], 0f); // the last little teddy
        Color[] glass = { new Color(0.2f, 0.6f, 0.35f), new Color(0.3f, 0.5f, 0.85f), new Color(0.6f, 0.35f, 0.15f) };
        for (int step = 0; step < 3; step++)
        {
            float z = -1.3f + 1.05f - step * 0.32f;
            float y = 0.55f + step * 0.25f;
            for (int i = 0; i < 7; i++)
            {
                Vector3 spot = new Vector3(-1.05f + i * 0.35f, y, z);
                CarnivalProps.TossBottle(stall, spot, glass[(i + step) % 3], true);
                if ((i + step) % 2 == 0) // a ring round the neck: another winner!
                    CarnivalProps.TossRing(stall, spot + new Vector3(0f, 0.25f, 0f), 0.09f, CarnivalProps.FairColors[(i + step) % 6], new Vector3(8f, i * 20f, 0f));
            }
        }
    }

    // Clue 1: a crate beside the stall marked WIDE NECK BOTTLES, now full of the old narrow bottles
    static void BuildCrateClue()
    {
        Vector3 spot = new Vector3(4.5f, 0f, -11.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Bottle Crate", null, spot, new Vector3(0.9f, 0.7f, 0.7f), new Vector3(0f, 0.3f, 0f));
        CarnivalProps.Crate(clue, Vector3.zero, -90f, new Vector3(0.7f, 0.35f, 0.5f), "WIDE NECK\nBOTTLES");
        for (int i = 0; i < 6; i++) // the narrow bottles that were taken off the game, sticking out of the top
            CarnivalProps.TossBottle(clue, new Vector3(-0.12f + (i % 2) * 0.2f, 0.12f, -0.22f + (i / 2) * 0.22f), new Color(0.2f, 0.6f, 0.35f), false);

        ClueBuilder.AddClue(clue.gameObject,
            "Beside the ring toss is a crate marked \"WIDE NECK BOTTLES\" - but now it's full of the old NARROW bottles. Somebody swapped them for easy ones!",
            "Look round the side of the ring toss stall. What's in the crate?");
    }

    // Clue 2: an open red toolbox with M. SINGH painted on it, next to the crate
    static void BuildToolboxClue()
    {
        Vector3 spot = new Vector3(3.6f, 0f, -11.7f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Toolbox", null, spot, new Vector3(0.6f, 0.4f, 0.45f), new Vector3(0f, 0.15f, 0f));
        CarnivalProps.Toolbox(clue, Vector3.zero, -90f, "M. SINGH", true);

        ClueBuilder.AddClue(clue.gameObject,
            "An open red toolbox is next to the crate, with a spanner and a screwdriver inside. Painted on its side: \"M. SINGH\".",
            "Is anything else lying next to the crate?");
    }

    // Clue 3: a note on the counter: "Let MORE children win today! - S."
    static void BuildNoteClue()
    {
        Transform stall = CarnivalBuilder.RingToss;
        Vector3 spot = CarnivalBuilder.CounterSpot(stall, 1.05f) + new Vector3(0f, 0.002f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Counter Note", stall, spot, new Vector3(0.35f, 0.12f, 0.35f), new Vector3(0f, 0.03f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 180f, new Vector2(0.22f, 0.16f), "Let MORE children\nwin today!\n\n- S.", 0.022f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "A note on the counter says: \"Let MORE children win today! - S.\" Whose name begins with S?",
            "Is there a note on the ring toss counter?");
    }

    // Clue 4 (the trick): a big pile of prizes at Rohan's feet
    static void BuildPrizePileClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, CarnivalPeople.Rohan, "Clue - Pile of Prizes", new Vector3(0.45f, 0.2f, 0.25f), new Vector3(0.6f, 0.45f, 0.55f));
        for (int i = 0; i < 5; i++)
        {
            Vector3 spot = new Vector3(-0.15f + (i % 3) * 0.15f, -0.2f + (i / 3) * 0.2f, -0.05f + (i % 2) * 0.1f);
            if (i == 2) Shapes.Part(PrimitiveType.Sphere, "Ball", spot + Vector3.up * 0.1f, Vector3.one * 0.2f, CarnivalProps.FairColors[i], clue, false, 0.6f);
            else CarnivalProps.TeddyBear(clue, spot, 0.9f, CarnivalProps.FairColors[(i + 3) % 6], 0f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has a big pile of FIVE prizes at his feet! Did he cheat? He says he's a cricket bowler who never misses... (A good bowler CAN win lots of prizes. Who was near the bottles with tools?)",
            "Look at everyone's prizes. Who has won the most?");
    }
}
