using UnityEngine;

// Museum puzzle 1 (easy): someone left brown, sticky chocolate fingerprints all over the glass case of the Queen's
// crown! Rohan ate a chocolate bar, then pressed his fingers on the glass to look at the crown. Three clues: the
// fingerprints on the glass, a CHOCO BAR wrapper on the floor next to the jewel room's bin, and chocolate on
// Rohan's fingers.
public class ChocolatePrintsPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "ChocolatePrints/";

    static readonly Color Chocolate = new Color(0.35f, 0.2f, 0.1f);

    public override string Title => "Chocolate Fingerprints";

    public override string Story =>
        "Someone left chocolate fingerprints on the glass case of the Queen's crown! Dr. Iyer is not happy.\n\n" +
        "Who touched the glass? Find all 3 clues.";

    public override string Question => "Who touched the crown case?";

    public override string Culprit => MuseumPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan ate a chocolate bar, then pressed his fingers on the glass to see the crown. He said sorry " +
        "and helped Mr. Das clean the glass!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case MuseumPeople.Iyer: return "Not Dr. Iyer! She looks after the crown and keeps the glass clean.";
            case MuseumPeople.Meera: return "Not Meera! Her hands are clean. Who has chocolate on his fingers?";
            case MuseumPeople.Das: return "Not Mr. Das! He was at his desk by the doors all morning.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Iyer, AtJewels),
        new CastSpot(MuseumPeople.Rohan, AtKnight),
        new CastSpot(MuseumPeople.Meera, AtEgypt),
        DasAtDesk,
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in MuseumPuzzles/Resources/ChocolatePrints)
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "Look at my crown case! Brown, sticky fingerprints all over the glass. Who did this?");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "I was looking at the knight. He's so shiny! I didn't touch any glass.");
        Say(Person(scene, MuseumPeople.Meera), "meera", "I love the cat statue. Its eyes are green, like a real cat!");
        Say(Person(scene, MuseumPeople.Das), "das", "I've been at my desk by the doors all morning. I keep an eye on everything!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildFingerprintsClue();
        BuildWrapperClue();
        BuildChocolateFingersClue(scene);
    }

    // Clue 1: brown chocolate fingerprints on the front of the crown's glass case
    static void BuildFingerprintsClue()
    {
        Vector3 front = MuseumBuilder.CrownCase + new Vector3(0f, MuseumBuilder.CaseTopY + 0.3f, -MuseumBuilder.CaseHalf - 0.005f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Chocolate Fingerprints", null, front, new Vector3(0.95f, 0.7f, 0.3f), Vector3.zero);
        Transform glass = SchoolProps.OnSurface(clue, "Fingerprints", Vector3.zero, Vector3.back);
        Vector2[] prints = { new Vector2(-0.22f, 0.08f), new Vector2(-0.1f, 0.15f), new Vector2(0.03f, 0.17f), new Vector2(0.16f, 0.13f), new Vector2(0.12f, -0.12f), new Vector2(-0.15f, -0.1f) };
        for (int i = 0; i < prints.Length; i++)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Fingerprint Smudge", new Vector3(prints[i].x, prints[i].y, -0.001f), new Vector3(0.055f, 0.001f, 0.075f), Chocolate, (Quaternion.Euler(0f, 0f, i * 9f - 20f) * Quaternion.Euler(90f, 0f, 0f)).eulerAngles, glass, false, 0.5f);
            for (int ring = 1; ring <= 2; ring++)
                SchoolProps.Circle(glass, prints[i], ring * 0.011f, 0.003f, Chocolate * 0.6f, 12, ring * 0.015f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Brown, sticky fingerprints on the glass! They smell like chocolate.",
            "Look at the glass case with the Queen's crown.");
    }

    // Clue 2: a chocolate bar wrapper on the floor next to the bin in the jewel room
    static void BuildWrapperClue()
    {
        Transform clue = ClueAt("Clue - Chocolate Wrapper", MuseumBuilder.JewelBin + new Vector3(0.5f, 0f, -0.1f), new Vector3(0.5f, 0.3f, 0.5f));
        Transform wrapper = SchoolProps.FlatOn(clue, "Wrapper", new Vector3(0f, 0.008f, 0f), 20f);
        Shapes.Part(PrimitiveType.Cube, "Wrapper Paper", new Vector3(0f, 0f, -0.003f), new Vector3(0.26f, 0.12f, 0.006f), new Color(0.85f, 0.15f, 0.2f), wrapper, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Wrapper Gold", new Vector3(-0.1f, 0f, -0.007f), new Vector3(0.06f, 0.12f, 0.004f), MuseumBuilder.Gold, wrapper, false, 0.9f);
        SchoolProps.Write(wrapper, "CHOCO BAR", new Vector2(0.03f, 0f), 0.035f, Color.white).transform.localPosition += new Vector3(0f, 0f, -0.008f);
        SchoolProps.Blobs(clue, new Vector3(-0.1f, 0.012f, 0.08f), new Vector3(0.06f, 0f, 0.05f), 5, 0.025f, Chocolate, 0.4f, 11);

        ClueBuilder.AddClue(clue.gameObject,
            "A chocolate bar wrapper, on the floor next to the bin!",
            "Look by the bin in the jewel room.");
    }

    // Clue 3: chocolate on Rohan's fingers
    static void BuildChocolateFingersClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, MuseumPeople.Rohan, "Clue - Chocolate Fingers", Chocolate, 21);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has brown chocolate on his fingers!",
            "Look at everyone's hands.");
    }
}
