using UnityEngine;

// Beach puzzle 4 (easy): Kiran the lifeguard's whistle has gone missing.
// Rohan borrowed it to be the umpire for his beach cricket match! Three clues: the whistle hanging on the
// cricket stumps, his scorecard ("UMPIRE: ROHAN - OUT = PHEEEP!"), and blue whistle cord wound round his bat handle.
public class WhistlePuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "Whistle/";

    static readonly Color CordBlue = new Color(0.15f, 0.3f, 0.85f);

    public override string Title => "The Lifeguard's Missing Whistle";

    public override string Story =>
        "Kiran the lifeguard needs her whistle to call the swimmers back to safety - but it has gone missing from round her neck!\n\n" +
        "Who took the lifeguard's whistle? Find all 3 clues.";

    public override string Question => "Who took Kiran's whistle?";

    public override string Culprit => BeachPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan borrowed Kiran's whistle to be the umpire for his beach cricket match - every time somebody was out: PHEEEP! " +
        "He gave it back and said sorry. Kiran explained that a lifeguard's whistle keeps swimmers safe, so it must never be borrowed.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case BeachPeople.Kiran: return "Not Kiran! It's her own whistle - she needs it to keep the swimmers safe.";
            case BeachPeople.Joe: return "Not Uncle Joe! He has his own bell on the van - he doesn't need a whistle.";
            case BeachPeople.Dadi: return "Not Dadi! She heard the whistle, but she was over by the beach huts.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Rohan, AtCricketPitch),
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
        new CastSpot(BeachPeople.Dadi, AtBeachHuts),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Kiran's whistle is missing from round her neck
        Transform whistle = Person(scene, BeachPeople.Kiran).transform.Find(BeachPeople.WhistleName);
        if (whistle != null) whistle.gameObject.SetActive(false);

        // What each person says (in BeachPuzzles/Resources/Whistle)
        Say(Person(scene, BeachPeople.Rohan), "rohan", "Owzat! I'm the best umpire on the beach. And the best batsman. And the best bowler.");
        Say(Person(scene, BeachPeople.Kiran), "kiran", "My whistle! I need it to call the swimmers back. A lifeguard can't work without her whistle!");
        Say(Person(scene, BeachPeople.Joe), "joe", "I've got a bell on my van, if you need one. Ding-a-ling!");
        Say(Person(scene, BeachPeople.Dadi), "dadi", "I heard somebody blowing a whistle over by the cricket game. Very loud!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildStumpsClue();
        BuildScorecardClue();
        BuildBatClue(scene);
    }

    // Clue 1: the blue whistle hanging by its cord from the cricket stumps
    static void BuildStumpsClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Whistle on the Stumps", null, BeachBuilder.NearStumps, new Vector3(0.6f, 0.9f, 0.4f), new Vector3(0f, 0.45f, 0f));
        for (int side = -1; side <= 1; side += 2) // the cord looped over the middle stump
            Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(side * 0.03f, 0.6f, -0.04f), new Vector3(0.006f, 0.25f, 0.004f), CordBlue, new Vector3(0f, 0f, side * 10f), clue, false);
        Shapes.Part(PrimitiveType.Capsule, "Whistle", new Vector3(0f, 0.47f, -0.05f), new Vector3(0.035f, 0.04f, 0.035f), CordBlue, new Vector3(0f, 0f, 90f), clue, false, 0.7f);

        ClueBuilder.AddClue(clue.gameObject,
            "A blue WHISTLE is hanging by its cord from the cricket stumps - the lifeguard's whistle!",
            "Look at the cricket stumps at the end of the beach.");
    }

    // Clue 2: a scorecard on the sand: "UMPIRE: ROHAN - Out = PHEEEP!"
    static void BuildScorecardClue()
    {
        Vector3 spot = BeachBuilder.NearStumps + new Vector3(-1.0f, 0.012f, 0.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Scorecard", null, spot, new Vector3(0.45f, 0.15f, 0.45f), new Vector3(0f, 0.04f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 90f, new Vector2(0.2f, 0.26f), "BEACH CRICKET\nRohan 32 not out\n\nUMPIRE: ROHAN\n(Out = PHEEEP!)", 0.017f, SchoolProps.Ink);
        BeachProps.Shell(clue, new Vector3(0.06f, 0.006f, -0.1f), Color.white, 30f); // holding it down in the breeze

        ClueBuilder.AddClue(clue.gameObject,
            "A cricket scorecard, held down by a shell: \"BEACH CRICKET - Rohan 32 not out. UMPIRE: ROHAN (Out = PHEEEP!)\"",
            "Is there any paper on the sand by the stumps?");
    }

    // Clue 3: blue whistle cord wound round the handle of Rohan's cricket bat
    static void BuildBatClue(PuzzleScene scene)
    {
        Transform bat = Person(scene, BeachPeople.Rohan).transform.Find("Cricket Bat");
        Transform parent = bat != null ? bat : Person(scene, BeachPeople.Rohan).transform;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cord on the Bat", parent, new Vector3(0f, 0.72f, 0f), new Vector3(0.18f, 0.3f, 0.18f), Vector3.zero);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Whistle Cord", new Vector3(0f, -0.06f + i * 0.03f, 0f), new Vector3(0.042f, 0.004f, 0.042f), CordBlue, new Vector3(i * 6f, 0f, 0f), clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "A piece of BLUE whistle cord is wound round the handle of Rohan's cricket bat!",
            "Look closely at the cricket bat.");
    }
}
