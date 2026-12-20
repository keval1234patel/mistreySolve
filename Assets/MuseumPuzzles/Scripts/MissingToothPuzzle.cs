using UnityEngine;

// Museum puzzle 8 (easy): Rexy's tooth is missing from its little glass case! Nina borrowed it to show a school class,
// but forgot to ask first. Three clues: the empty tooth case, the tooth on the information desk next to a SCHOOL TOUR
// sign, and Nina's clipboard ("SCHOOL TOUR: 1. Show Rexy's tooth!").
public class MissingToothPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MissingTooth/";

    public override string Title => "Rexy's Missing Tooth";

    public override string Story =>
        "Rexy's tooth is missing from its little glass case! Mr. Das is very worried.\n\nWho took the tooth? " +
        "Find all 3 clues.";

    public override string Question => "Who took Rexy's tooth?";

    public override string Culprit => MuseumPeople.Nina;

    public override string SolvedText =>
        "Correct! Nina borrowed the tooth to show a school class, but she forgot to ask first. She put it back, and " +
        "now she always asks!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case MuseumPeople.Das: return "Not Mr. Das! He is the one looking for the tooth.";
            case MuseumPeople.Dad: return "Not Dad! He was looking at the muffins in the cafe.";
            case MuseumPeople.Rohan: return "Not Rohan! Where is the tooth now? Whose desk is it on?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Das, AtEastBench),
        new CastSpot(MuseumPeople.Nina, AtInfoDesk), // beside her desk, not behind it: the desk would hide her clipboard
        new CastSpot(MuseumPeople.Dad, AtCafeCounter),
        new CastSpot(MuseumPeople.Rohan, AtKnight),
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in MuseumPuzzles/Resources/MissingTooth)
        Say(Person(scene, MuseumPeople.Das), "das", "Rexy's tooth is gone! The glass case is empty. Who took it?");
        Say(Person(scene, MuseumPeople.Nina), "nina", "Good morning! A school class is coming at 11:00. I'm getting everything ready!");
        Say(Person(scene, MuseumPeople.Dad), "dad", "A dinosaur tooth? I've only been looking at the muffins. Mmm, muffins.");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "Maybe Rexy wants his tooth back! Ha ha!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildEmptyCaseClue();
        BuildToothOnDeskClue();
        BuildClipboardClue(scene);
    }

    // Clue 1: the empty tooth case (only the red cushion is left)
    static void BuildEmptyCaseClue()
    {
        foreach (Transform part in MuseumBuilder.DinoTooth.transform)
            if (part.name.StartsWith("Bone")) part.gameObject.SetActive(false);
        Transform clue = ClueAt("Clue - Empty Tooth Case", MuseumBuilder.ToothCaseTop, new Vector3(0.55f, 0.45f, 0.55f));

        ClueBuilder.AddClue(clue.gameObject,
            "The tooth case is empty! Only the little red cushion is left.",
            "Look at the little glass case in front of Rexy.");
    }

    // Clue 2: the tooth on the information desk, on a cloth, next to a SCHOOL TOUR sign
    static void BuildToothOnDeskClue()
    {
        Transform clue = ClueAt("Clue - Tooth on the Desk", MuseumBuilder.InfoDeskTop + new Vector3(-0.2f, 0f, 0.05f), new Vector3(0.8f, 0.45f, 0.6f));
        Shapes.Part(PrimitiveType.Cube, "Cloth", new Vector3(0f, 0.004f, 0f), new Vector3(0.28f, 0.008f, 0.24f), new Color(0.15f, 0.55f, 0.55f), clue, false, 0.1f);
        GameObject tooth = Shapes.Part(PrimitiveType.Capsule, "Bone Tooth", new Vector3(0f, 0.04f, 0f), new Vector3(0.07f, 0.1f, 0.07f), new Color(0.95f, 0.9f, 0.78f), new Vector3(0f, 0f, 80f), clue, false, 0.5f);
        Shapes.Glow(tooth, new Color(0.15f, 0.14f, 0.1f));
        CarnivalProps.SignOnPost(clue, new Vector3(0.24f, 0.01f, 0.05f), Vector3.forward, 0.08f, new Vector2(0.24f, 0.16f), "SCHOOL TOUR\nat 11:00", Color.white, MuseumPeople.GuideTeal * 0.8f, 0.03f);

        ClueBuilder.AddClue(clue.gameObject,
            "Rexy's tooth! It's on the information desk, next to a SCHOOL TOUR sign.",
            "Look on the information desk by the doors.");
    }

    // Clue 3: Nina's clipboard, with her list for the school tour
    static void BuildClipboardClue(PuzzleScene scene)
    {
        Transform clue = InHand(scene, MuseumPeople.Nina, "Clue - Clipboard");
        Transform board = SchoolProps.OnSurface(clue, "Clipboard", new Vector3(0f, 0.05f, 0.03f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Clipboard Board", new Vector3(0f, 0f, 0.004f), new Vector3(0.2f, 0.27f, 0.008f), new Color(0.55f, 0.38f, 0.2f), board, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Paper", new Vector3(0f, -0.01f, -0.001f), new Vector3(0.17f, 0.22f, 0.002f), Color.white, board, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Clip Metal", new Vector3(0f, 0.12f, -0.004f), new Vector3(0.07f, 0.025f, 0.008f), new Color(0.75f, 0.77f, 0.8f), board, false, 0.8f);
        SchoolProps.Write(board, "SCHOOL TOUR\n1. Show Rexy's\ntooth!\n2. Egypt\n3. Cafe", new Vector2(0f, -0.01f), 0.019f, SchoolProps.Ink).transform.localPosition += new Vector3(0f, 0f, -0.003f);

        ClueBuilder.AddClue(clue.gameObject,
            "Nina's clipboard says: SCHOOL TOUR. 1. Show Rexy's tooth!",
            "Look at what everyone is holding.");
    }
}
