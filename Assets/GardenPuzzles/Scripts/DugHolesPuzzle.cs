using UnityEngine;

// Garden puzzle 7 (medium): little holes have been dug in the lawn along the side path.
// Dad lost his car keys on the way to the car and dug about looking for them.
// Four clues, one of them a trick: cat paw prints near the holes, but cat paws are far too small.
public class DugHolesPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "DugHoles/";

    // The holes are in a line on the lawn, just north of the gravel side path
    static readonly float HoleLineZ = GardenBuilder.SidePathZ + 0.9f;
    static readonly float[] HoleX = { 4.0f, 4.7f, 5.4f, 6.1f, 6.8f, 7.45f };

    // Colours used in this puzzle
    static readonly Color HoleDark = new Color(0.12f, 0.08f, 0.05f);
    static readonly Color FreshSoil = new Color(0.3f, 0.2f, 0.12f);
    static readonly Color PawBrown = new Color(0.28f, 0.2f, 0.13f);
    static readonly Color Ink = new Color(0.1f, 0.2f, 0.55f);

    public override string Title => "Who Dug the Holes?";

    public override string Story =>
        "Someone has dug little holes all over the lawn, right next to the side path! Raju is not happy.\n\n" +
        "Find all 4 clues. Careful - one of them is a trick!";

    public override string Question => "Who dug the holes?";

    public override string Culprit => "Dad";

    // Two magnifying glasses: one clue points the wrong way
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string SolvedText =>
        "Correct! Dad lost his car keys on the way to the car, so he dug along the side path looking for them. His spade and his note give him away!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan": return "Not Rohan! The spade has 'DAD' written on it. Who lost their car keys?";
            case "Meera": return "Not Meera! She saw who was walking up and down the path. Who was it?";
            case "Raju": return "Not Raju! A gardener would never dig holes in a lawn. Whose spade is it?";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each suspect says (in GardenPuzzles/Resources/DugHoles)
        Say(scene.dad, "dad", "Holes? Hmm... I've been busy looking for something. Have you seen my car keys?");
        Say(scene.rohan, "rohan", "Maybe it was the neighbour's cat? I saw it in the garden this morning!");
        Say(scene.meera, "meera", "I saw Dad walking up and down the side path, looking at the ground.");
        Say(scene.raju, "raju", "My beautiful lawn! Who has been digging holes in it?");

        // The 4 clues (the Hints panel lists them in this order)
        BuildHolesClue();
        BuildSpadeClue(new Vector3(7.35f, 0.02f, GardenBuilder.SidePathZ - 0.15f)); // near the gate
        BuildNoteClue(GardenBuilder.PatioTableTop + new Vector3(0.1f, 0f, 0.05f));
        BuildPawPrintsClue(); // the trick
    }

    // Clue 1: a straight line of little holes with soil heaped beside them, all the way to the gate
    static void BuildHolesClue()
    {
        float middleX = (HoleX[0] + HoleX[HoleX.Length - 1]) / 2f;
        float lengthX = HoleX[HoleX.Length - 1] - HoleX[0] + 0.6f;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Holes in the Lawn", null, new Vector3(middleX, 0f, HoleLineZ),
            new Vector3(lengthX, 0.3f, 0.7f), new Vector3(0f, 0.1f, 0f));

        for (int i = 0; i < HoleX.Length; i++)
        {
            Vector3 hole = new Vector3(HoleX[i] - middleX, 0.007f, (i % 2) * 0.08f - 0.04f);
            Shapes.Part(PrimitiveType.Cylinder, "Hole", hole, new Vector3(0.2f, 0.002f, 0.2f), HoleDark, clue, false);
            Shapes.Part(PrimitiveType.Cylinder, "Hole Rim", hole + Vector3.down * 0.001f, new Vector3(0.26f, 0.002f, 0.26f), FreshSoil, clue, false);
            Blobs(clue, hole + new Vector3(0.12f, 0.02f, 0.14f), new Vector3(0.12f, 0.02f, 0.08f), 5, 0.07f, FreshSoil, 0.1f, 40 + i);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "The holes are in a straight line along the side path, all the way to the gate - the way to the car.",
            "Look at the pattern of the holes. Where do they lead?");
    }

    // Clue 2: Dad's small spade near the gate, fresh mud on the blade and "DAD" written on the handle
    static void BuildSpadeClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Small Spade", null, position,
            new Vector3(0.45f, 0.2f, 0.45f), new Vector3(0f, 0.05f, 0f));
        clue.rotation = Quaternion.Euler(0f, 35f, 0f);

        // A hand spade (trowel) lying on the gravel
        Shapes.Part(PrimitiveType.Cube, "Trowel Blade", new Vector3(0f, 0.008f, 0.08f), new Vector3(0.08f, 0.008f, 0.14f), new Color(0.65f, 0.67f, 0.7f), clue, false, 0.8f);
        Blobs(clue, new Vector3(0f, 0.015f, 0.1f), new Vector3(0.06f, 0.01f, 0.1f), 5, 0.03f, FreshSoil, 0.2f, 50);
        Shapes.Part(PrimitiveType.Cylinder, "Trowel Neck", new Vector3(0f, 0.015f, -0.01f), new Vector3(0.015f, 0.03f, 0.015f), new Color(0.5f, 0.5f, 0.52f), new Vector3(90f, 0f, 0f), clue, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Trowel Handle", new Vector3(0f, 0.02f, -0.1f), new Vector3(0.035f, 0.065f, 0.035f), new Color(0.62f, 0.42f, 0.25f), new Vector3(90f, 0f, 0f), clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Name Label", new Vector3(0f, 0.039f, -0.1f), new Vector3(0.02f, 0.003f, 0.06f), Color.white, clue, false);
        Shapes.Part(PrimitiveType.Cube, "Name Writing", new Vector3(0f, 0.041f, -0.1f), new Vector3(0.008f, 0.002f, 0.045f), Ink, clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "A small spade is lying near the gate, with fresh mud on it. The label on the handle says 'DAD'.",
            "What could dig small holes? Look near the gate.");
    }

    // Clue 3: a note on the patio table, in Dad's handwriting
    static void BuildNoteClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Note on the Table", null, position,
            new Vector3(0.36f, 0.12f, 0.32f), new Vector3(0f, 0.03f, 0f));
        Transform note = GardenBuilder.BuildPaper(clue, Vector3.zero, new Vector2(0.15f, 0.2f), 20f, new Color(0.98f, 0.98f, 0.9f));
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Writing", new Vector3(0f, 0.005f, 0.06f - i * 0.035f), new Vector3(0.11f - (i % 2) * 0.03f, 0.002f, 0.008f), Ink, note, false);
        Shapes.Part(PrimitiveType.Cylinder, "Pen", new Vector3(0.12f, 0.006f, -0.03f), new Vector3(0.01f, 0.07f, 0.01f), Ink, new Vector3(90f, 60f, 0f), clue, false, 0.6f);

        ClueBuilder.AddClue(clue.gameObject,
            "A note on the patio table, in Dad's handwriting: 'Where are my car keys?? I must have dropped them on the way to the car!'",
            "Someone wrote a note. Check the patio table.");
    }

    // Clue 4 (the trick): tiny cat paw prints wandering past the holes
    static void BuildPawPrintsClue()
    {
        Vector3 centre = new Vector3(5.7f, 0f, HoleLineZ + 0.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cat Paw Prints", null, centre,
            new Vector3(1.6f, 0.2f, 0.45f), new Vector3(0f, 0.06f, 0f));

        // A wandering line of paw prints: a pad and four little toes each
        for (int i = 0; i < 9; i++)
        {
            Vector3 paw = new Vector3(-0.7f + i * 0.18f, 0.007f, (i % 2) * 0.07f - 0.035f + Mathf.Sin(i * 0.8f) * 0.05f);
            Shapes.Part(PrimitiveType.Cylinder, "Paw Pad", paw, new Vector3(0.03f, 0.002f, 0.026f), PawBrown, clue, false);
            for (int t = 0; t < 4; t++)
                Shapes.Part(PrimitiveType.Cylinder, "Paw Toe", paw + new Vector3(0.025f, 0f, -0.022f + t * 0.015f), new Vector3(0.011f, 0.002f, 0.011f), PawBrown, clue, false);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Small cat paw prints are next to the holes. But a cat's paws are far too tiny to dig holes this big!",
            "Did an animal visit the lawn? Look for tracks near the holes.");
    }
}
