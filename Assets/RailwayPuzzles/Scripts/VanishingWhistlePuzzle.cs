using UnityEngine;

// Railway puzzle 1 (easy): the Sunnyvale Express is ready to go, but Mr. Bose's whistle has vanished from its hook -
// and without it he can't send the train off! Rohan borrowed it to play station master. Three clues: the empty hook
// with a red thread caught on it, a paper station-master cap with an R on it on a bench, and the red whistle cord
// dangling from Rohan's hand.
public class VanishingWhistlePuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "VanishingWhistle/";

    static readonly Color PaperGrey = new Color(0.9f, 0.9f, 0.86f);

    public override string Title => "The Vanishing Whistle";

    public override string Story =>
        "The Sunnyvale Express is ready to leave - but Mr. Bose's whistle has VANISHED! He hung it on its hook while he drank " +
        "his chai, and now it's gone. Without a whistle, he can't tell the driver it's safe to go.\n\n" +
        "Who took the whistle? Find all 3 clues.";

    public override string Question => "Who took Mr. Bose's whistle?";

    public override string Culprit => RailwayPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan borrowed Mr. Bose's whistle to play station master, wearing a paper cap he folded from a newspaper. " +
        "He gives it straight back - and Mr. Bose lets him blow it to send the Sunnyvale Express on its way. PHEEEP!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Bose: return "Not Mr. Bose! It's his own whistle - he needs it to send the train off.";
            case RailwayPeople.Meera: return "Not Meera! She's been reading comics at the bookstall - and the paper cap has an R on it.";
            case RailwayPeople.Lata: return "Not Lata! She's been busy pouring chai at her stall all morning.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Bose, AtOfficeDoor),
        new CastSpot(RailwayPeople.Rohan, AtCarriageS2),
        new CastSpot(RailwayPeople.Meera, AtBookstall),
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Mr. Bose has no whistle round his neck today
        SuspectNPC bose = Person(scene, RailwayPeople.Bose);
        Transform whistle = bose.transform.Find(RailwayPeople.WhistleName);
        if (whistle != null) whistle.gameObject.SetActive(false);

        // What each person says (in RailwayPuzzles/Resources/VanishingWhistle)
        Say(bose, "bose", "My whistle! I hung it on its hook while I drank my chai, and now it's gone. The train can't leave without it!");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "Whistle? What whistle? I've just been playing trains. All by myself.");
        Say(Person(scene, RailwayPeople.Meera), "meera", "I've been reading comics at the bookstall. Rohan was playing station master again, though.");
        Say(Person(scene, RailwayPeople.Lata), "lata", "Mr. Bose always hangs his whistle on that hook when he has his chai. Every single day!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildEmptyHookClue();
        BuildPaperCapClue();
        BuildCordClue(scene);
    }

    // Clue 1: the whistle hook by the office door is empty - but a little red thread is caught on it
    static void BuildEmptyHookClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Hook", null, RailwayBuilder.WhistleHook + new Vector3(0f, 0f, 0.05f), new Vector3(0.45f, 0.45f, 0.3f), Vector3.zero);
        Shapes.Part(PrimitiveType.Cube, "Red Thread", new Vector3(0f, -0.07f, 0.02f), new Vector3(0.004f, 0.08f, 0.004f), RailwayPeople.WhistleCordRed, new Vector3(0f, 0f, 20f), clue, false);
        Transform label = SchoolProps.OnSurface(clue, "Hook Label", new Vector3(0f, 0.12f, -0.04f), Vector3.forward);
        SchoolProps.Write(label, "WHISTLE", Vector2.zero, 0.035f, Color.black);

        ClueBuilder.AddClue(clue.gameObject,
            "The brass hook marked WHISTLE is empty! A tiny RED thread is caught on it - from the whistle's red cord.",
            "Look at the brass hook next to the station master's door.");
    }

    // Clue 2: a paper station-master cap, folded from a newspaper, with a big R drawn on it, on the bench
    static void BuildPaperCapClue()
    {
        Vector3 seat = RailwayBuilder.PlatformBenches[0] + new Vector3(0.2f, RailwayBuilder.BenchSeatY, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Paper Cap", null, seat, new Vector3(0.5f, 0.35f, 0.45f), new Vector3(0f, 0.12f, 0f));
        for (int side = -1; side <= 1; side += 2) // two triangles of folded newspaper, leaning together
            Shapes.Part(PrimitiveType.Cube, "Paper Cap Paper", new Vector3(0f, 0.09f, side * 0.04f), new Vector3(0.3f, 0.18f, 0.004f), PaperGrey, new Vector3(side * 18f, 0f, 0f), clue, false, 0.1f);
        Transform letter = SchoolProps.OnSurface(clue, "Cap Letter", new Vector3(0f, 0.1f, -0.075f), Vector3.back);
        SchoolProps.Write(letter, "R", Vector2.zero, 0.09f, new Color(0.85f, 0.1f, 0.1f));

        ClueBuilder.AddClue(clue.gameObject,
            "A paper STATION MASTER'S CAP, folded from a newspaper, with a big red R drawn on it! Someone has been playing station master.",
            "Look on the bench near the far end of the train.");
    }

    // Clue 3: the whistle's red cord, dangling from Rohan's hand
    static void BuildCordClue(PuzzleScene scene)
    {
        Vector3 palm = RightPalm(scene, RailwayPeople.Rohan);
        Transform clue = ClueOnPerson(scene, RailwayPeople.Rohan, "Clue - Red Cord", palm + new Vector3(0f, -0.08f, 0.02f), new Vector3(0.22f, 0.3f, 0.22f));
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(0.01f * i, -0.04f - i * 0.05f, 0f), new Vector3(0.006f, 0.06f, 0.006f), RailwayPeople.WhistleCordRed, new Vector3(0f, 0f, i * 15f - 10f), clue, false);
        Shapes.Part(PrimitiveType.Capsule, "Whistle Metal", new Vector3(0.015f, -0.18f, 0f), new Vector3(0.025f, 0.03f, 0.025f), new Color(0.78f, 0.8f, 0.83f), new Vector3(0f, 0f, 90f), clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "A RED CORD is dangling from Rohan's hand... with a shiny steel WHISTLE on the end of it!",
            "Look at everyone's hands.");
    }
}
