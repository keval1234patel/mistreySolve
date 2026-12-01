using UnityEngine;

// Beach puzzle 9 (hard): the golden spade trophy for the sandcastle contest vanished from the judges' table
// between 2:00 and 2:30. Captain Pinto says he was out at sea in his boat from 2 o'clock till 3 - but it was LOW TIDE,
// the water was far out, and his boat never left the sand. He took the trophy to polish it! Five clues:
//   1. Kiran's note on the table: "On show from 2:00 ... 2:30 - GONE!" (times)
//   2. the tide board: LOW TIDE at 2:15 - boats can't go out (the tide)
//   3. his boat's rope still tied tight to its stake, with no drag marks down to the water
//   4. a tin of brass polish and a cloth covered in gold sparkles inside his boat
//   5. the trick: Meera's hands sparkle with gold glitter (from decorating her sandcastle)
// "Ask again": once the polish is found, Captain Pinto owns up.
public class GoldenSpadePuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "GoldenSpade/";

    static readonly Color Gold = new Color(1f, 0.8f, 0.25f);

    public override string Title => "The Vanishing Golden Spade";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "The GOLDEN SPADE - the trophy for the best sandcastle - has vanished from the judges' table! It was there at 2:00, " +
        "and gone by 2:30. Captain Pinto says he was out at sea in his boat the whole time.\n\n" +
        "Who took the golden spade? Find all 5 clues, and look carefully at the times - and the tide!";

    public override string Question => "Who took the golden spade?";

    public override string Culprit => BeachPeople.Pinto;

    public override string SolvedText =>
        "Correct! Captain Pinto couldn't have been out at sea: at low tide his boat was stuck on the sand! He \"borrowed\" the golden " +
        "spade to polish it with his brass polish, so it would shine like real pirate treasure for the prize-giving. Meera's sandcastle " +
        "won - and her golden spade was the shiniest ever!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case BeachPeople.Kiran: return "Not Kiran! She's looking after the trophy - she wrote down when it went missing.";
            case BeachPeople.Meera: return "Not Meera! Her gold glitter is from decorating her sandcastle - and the gold sparkles are on a polishing cloth.";
            case BeachPeople.Joe: return "Not Uncle Joe! He was serving a long queue of ice-cream customers all afternoon.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Pinto, AtTheBoat),
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
        new CastSpot(BeachPeople.Meera, AtSandcastles),
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BeachBuilder.Trophy.gameObject.SetActive(false); // only the empty stand is left

        // What each person says (in BeachPuzzles/Resources/GoldenSpade)
        SuspectNPC pinto = Person(scene, BeachPeople.Pinto);
        Say(pinto, "pinto", "Me? I was out at sea in my boat from two o'clock till three. Catching a whale. Nearly.");
        Say(Person(scene, BeachPeople.Kiran), "kiran", "I check the table every half hour. At two it was there, and at half past two it was gone!");
        Say(Person(scene, BeachPeople.Meera), "meera", "I decorated my sandcastle with gold glitter. Isn't it sparkly?");
        Say(Person(scene, BeachPeople.Joe), "joe", "I was much too busy to notice. Everybody wants ice cream on a hot day like this!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildJudgesNoteClue();
        BuildTideClue();
        BuildRopeClue();
        ClueObject polish = BuildPolishClue();
        BuildGlitterClue(scene);

        // "Ask again": once the polish is found, Captain Pinto owns up
        SayAgain(pinto, polish, "pinto_again", "Har har! You found me out! I took it to polish it, so it would shine like real pirate treasure. It's wrapped up safe in my jumper!");
    }

    // Clue 1: Kiran's note on the judges' table, beside the empty trophy stand
    static void BuildJudgesNoteClue()
    {
        Vector3 spot = BeachBuilder.JudgesTableTop + new Vector3(0.45f, 0.002f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Judges' Note", null, spot, new Vector3(0.5f, 0.2f, 0.45f), new Vector3(0f, 0.05f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 180f, new Vector2(0.24f, 0.2f), "GOLDEN SPADE\non show from 2:00\n\n2:30 - GONE!!\n- Kiran", 0.018f, new Color(0.75f, 0.1f, 0.1f));

        ClueBuilder.AddClue(clue.gameObject,
            "A note on the judges' table: \"GOLDEN SPADE on show from 2:00. 2:30 - GONE!! - Kiran.\" The trophy vanished between two o'clock and half past two.",
            "Look at the judges' table, by the empty trophy stand.");
    }

    // Clue 2: today's tide board: LOW TIDE at 2:15 - the sea is far out, and boats stay on the sand
    static void BuildTideClue()
    {
        BeachBuilder.TideTimes.gameObject.SetActive(false);
        Transform board = BeachBuilder.TideBoard;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Tide Board", board, Vector3.zero, new Vector3(1.2f, 0.9f, 0.3f), new Vector3(0f, 0f, -0.1f));
        SchoolProps.Write(clue, "High tide  8:45 am\nLOW TIDE  2:15 pm\n(boats stay on the sand!)\nHigh tide  9:00 pm", new Vector2(0f, -0.08f), 0.058f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "The tide board says: \"LOW TIDE 2:15 pm - boats stay on the sand!\" At low tide the sea is far out, so a rowing boat on the beach can't sail anywhere.",
            "Read the tide board next to the lifeguard tower.");
    }

    // Clue 3: the boat's rope is still tied tight to its stake, and there are no drag marks down to the sea
    static void BuildRopeClue()
    {
        Vector3 stake = BeachBuilder.BoatSpot + new Vector3(0f, 0f, -2.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Boat Rope", null, stake, new Vector3(0.6f, 0.7f, 0.8f), new Vector3(0f, 0.3f, 0.3f));
        for (int i = 0; i < 3; i++) // the knot, tied round and round the stake
            Shapes.Part(PrimitiveType.Cylinder, "Rope Knot", new Vector3(0f, 0.32f + i * 0.04f, 0f), new Vector3(0.1f, 0.012f, 0.1f), new Color(0.85f, 0.75f, 0.5f), new Vector3(i * 8f, 0f, 0f), clue, false, 0.1f);

        ClueBuilder.AddClue(clue.gameObject,
            "Captain Pinto's boat is still tied to its stake - the knot hasn't been untied all day - and the sand round the boat is smooth. There are NO marks of a boat being pulled down to the sea!",
            "Look at the rope that ties Captain Pinto's boat to its stake.");
    }

    // Clue 4: a tin of brass polish and a cloth covered in gold sparkles, on the seat inside the boat
    static ClueObject BuildPolishClue()
    {
        Transform boat = BeachBuilder.PintosBoat;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Polish and Cloth", boat, new Vector3(0f, 0.63f, -0.75f), new Vector3(0.7f, 0.3f, 0.5f), new Vector3(0f, 0.08f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Polish Tin", new Vector3(-0.15f, 0.04f, 0f), new Vector3(0.12f, 0.04f, 0.12f), new Color(0.85f, 0.2f, 0.15f), clue, false, 0.8f);
        Transform label = SchoolProps.FlatOn(clue, "Polish Label", new Vector3(-0.15f, 0.081f, 0f), 180f);
        SchoolProps.Write(label, "BRASS\nPOLISH", Vector2.zero, 0.016f, Color.white);
        Shapes.Part(PrimitiveType.Cube, "Polishing Cloth", new Vector3(0.12f, 0.01f, 0f), new Vector3(0.25f, 0.015f, 0.2f), new Color(0.95f, 0.92f, 0.85f), new Vector3(0f, 20f, 0f), clue, false, 0.1f);
        for (int i = 0; i < 9; i++)
        {
            GameObject fleck = Shapes.Part(PrimitiveType.Sphere, "Gold Sparkle", new Vector3(0.05f + (i % 3) * 0.05f, 0.02f, -0.06f + (i / 3) * 0.05f), Vector3.one * 0.014f, Gold, clue, false, 0.95f);
            Shapes.Glow(fleck, Gold * 0.5f);
        }

        return ClueBuilder.AddClue(clue.gameObject,
            "Inside Captain Pinto's boat: a tin of BRASS POLISH, and a polishing cloth covered in GOLD sparkles - as if someone has been polishing something golden!",
            "Look inside Captain Pinto's boat.");
    }

    // Clue 5 (the trick): gold glitter all over Meera's hand
    static void BuildGlitterClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, BeachPeople.Meera, "Clue - Gold Glitter", Gold, 500, true);
        ClueBuilder.AddClue(clue.gameObject,
            "Meera's hand is covered in sparkly GOLD GLITTER! Did she touch the golden spade? (She did decorate her sandcastle with gold glitter...)",
            "Look at everyone's hands. Is anyone sparkling?");
    }
}
