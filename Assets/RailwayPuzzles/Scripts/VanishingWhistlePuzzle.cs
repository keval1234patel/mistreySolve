using UnityEngine;

// Railway puzzle 1 (easy): the Sunnyvale Express is ready to go, but Mr. Bose's whistle has vanished from its hook -
// and without it he can't send the train off! Rohan borrowed it to play station master. Three clues: the empty hook
// with a red thread caught on it, a paper station-master cap with an R on it on a bench, and the red whistle cord
// dangling from Rohan's hand.
public class VanishingWhistlePuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "VanishingWhistle/";

    static readonly Color CapNavy = new Color(0.14f, 0.2f, 0.45f); // the paper cap's card

    public override string Title => "The Vanishing Whistle";

    public override string Story =>
        "The train is ready to leave, but Mr. Bose's whistle has vanished! He can't send the train off without " +
        "it.\n\nWho took it? Find all 3 clues.";

    public override string Question => "Who took Mr. Bose's whistle?";

    public override string Culprit => RailwayPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan borrowed the whistle to play station master, in a paper cap. He gave it back, and Mr. Bose let " +
        "him blow it to send the train off. PHEEEP!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Bose: return "Not Mr. Bose! It's his own whistle.";
            case RailwayPeople.Meera: return "Not Meera! She was at the bookstall, and the cap has an R on it.";
            case RailwayPeople.Lata: return "Not Lata! She was busy at her chai stall.";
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
            "The WHISTLE hook is empty! A tiny red thread from the whistle's cord is caught on it.",
            "Look at the hook next to the station master's door.");
    }

    // Clue 2: a home-made station-master's cap, cut and glued from coloured card, with a big red R on its badge,
    // on the bench. A copy of Mr. Bose's real cap (black with a gold band): a navy crown (so it shows up on the dark
    // bench) with a wide flat top, a gold band, a black peak
    // and a round white badge on the front. The front faces the platform and the way the player comes (north-east).
    static void BuildPaperCapClue()
    {
        Vector3 seat = RailwayBuilder.PlatformBenches[0] + new Vector3(0.2f, RailwayBuilder.BenchSeatY, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Paper Cap", null, seat, new Vector3(0.5f, 0.35f, 0.45f), new Vector3(0f, 0.12f, 0f));

        Transform cap = new GameObject("Paper Cap").transform;
        cap.SetParent(clue, false);
        cap.localRotation = Quaternion.Euler(0f, 45f, 0f); // its front (+Z) looks north-east

        // ("Paper" in every name keeps the plain card colours, with no surface pattern)
        Shapes.Part(PrimitiveType.Cylinder, "Paper Cap Crown Paper", new Vector3(0f, 0.07f, 0f), new Vector3(0.24f, 0.05f, 0.24f), CapNavy, cap, false, 0.15f);
        Shapes.Part(PrimitiveType.Cylinder, "Paper Cap Top Paper", new Vector3(0f, 0.125f, 0f), new Vector3(0.28f, 0.012f, 0.28f), CapNavy * 1.15f, cap, false, 0.15f);
        Shapes.Part(PrimitiveType.Cylinder, "Paper Cap Band Paper", new Vector3(0f, 0.035f, 0f), new Vector3(0.247f, 0.022f, 0.247f), new Color(0.95f, 0.75f, 0.2f), cap, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Paper Cap Peak Paper", new Vector3(0f, 0.026f, 0.12f), new Vector3(0.2f, 0.006f, 0.15f), new Color(0.08f, 0.08f, 0.1f), new Vector3(12f, 0f, 0f), cap, false, 0.5f);

        // The round white badge on the front, with the big red R
        Shapes.Part(PrimitiveType.Cylinder, "Paper Cap Badge Paper", new Vector3(0f, 0.075f, 0.121f), new Vector3(0.1f, 0.002f, 0.1f), Color.white, new Vector3(90f, 0f, 0f), cap, false, 0.2f);
        Transform letter = SchoolProps.OnSurface(cap, "Cap Letter", new Vector3(0f, 0.075f, 0.124f), Vector3.forward);
        SchoolProps.Write(letter, "R", Vector2.zero, 0.09f, new Color(0.85f, 0.1f, 0.1f));

        ClueBuilder.AddClue(clue.gameObject,
            "A paper station master's cap with a big red R on it! Someone was playing station master.",
            "Look on the bench near the far end of the train.");
    }

    // Clue 3: the whistle's red cord, dangling from Rohan's hand
    static void BuildCordClue(PuzzleScene scene)
    {
        Vector3 palm = RightPalm(scene, RailwayPeople.Rohan);
        Transform clue = ClueOnPerson(scene, RailwayPeople.Rohan, "Clue - Red Cord", palm + new Vector3(0f, -0.08f, 0.02f), new Vector3(0.22f, 0.3f, 0.22f));
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(0.01f * i, -0.04f - i * 0.05f, 0f), new Vector3(0.013f, 0.065f, 0.013f), RailwayPeople.WhistleCordRed, new Vector3(0f, 0f, i * 15f - 10f), clue, false);
        GameObject whistle = Shapes.Part(PrimitiveType.Capsule, "Whistle Metal", new Vector3(0.015f, -0.19f, 0f), new Vector3(0.042f, 0.05f, 0.042f), new Color(0.85f, 0.87f, 0.9f), new Vector3(0f, 0f, 90f), clue, false, 0.9f);
        Shapes.Glow(whistle, new Color(0.15f, 0.15f, 0.15f)); // shiny metal, so it catches the eye

        ClueBuilder.AddClue(clue.gameObject,
            "A red cord is hanging from Rohan's hand, with a whistle on the end!",
            "Look at everyone's hands.");
    }
}
