using UnityEngine;

// Puzzle 1: half of Mom's chocolate cake is gone. Meera ate it.
// All three clues are on Meera: cake on her hoodie, crumbs on her mouth, frosting on her fingers.
public class MissingCakePuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "MissingCake/";

    public override string Title => "The Missing Cake";

    public override string Story =>
        "Mom baked a chocolate cake for tonight's party. Now half of it is gone!\n\n" +
        "Look around the kitchen, find 3 clues, and figure out who ate it.";

    public override string Question => "Who ate the cake?";

    // The very first puzzle: every clue is on the culprit
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Easy;

    public override string Culprit => "Meera";

    public override string SolvedText =>
        "Correct! Meera ate the cake. The cake on her hoodie, the crumbs around her mouth and the frosting on her fingers all point to her.";

    // Why the others didn't do it (shown after a wrong answer, so the player learns to look at the clues)
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan":
                return "Not Rohan! His shirt is clean and his hands are clean - he was outside playing cricket. Who has cake on them?";
            case "Dad":
                return "Not Dad! He only made coffee, and he doesn't even like chocolate. Look at everyone's hands, face and clothes again!";
            default:
                return WrongText;
        }
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Props: the half-eaten cake, the flower vase on the table, Rohan's ball at his feet
        CakeBuilder.BuildTableCake(new Vector3(0f, KitchenBuilder.TableHeight + 0.006f, 0f));
        KitchenBuilder.BuildFlowerVase();
        KitchenBuilder.BuildCricketBall(scene.rohan.transform, new Vector3(-0.5f, 0.036f, 0.35f));

        // What each suspect says, with their recorded voice
        // (the .wav files are in StarterPuzzles/Resources/MissingCake)
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I was outside playing cricket. Look, my shirt is still clean!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "It wasn't me! I was reading my book the whole time.");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I only made coffee. I don't even like chocolate.");

        // The 3 clues, all on Meera
        BuildStomachClue(scene.meera.transform);
        BuildMouthClue(scene.meera.head);
        BuildFingerClue(scene.meera.transform, scene.meeraRightPalm);
    }

    // Clue 1: chocolate cake smeared on the front of Meera's hoodie (stomach)
    static void BuildStomachClue(Transform meera)
    {
        // Sits on the front of her body, measured in her own (unscaled) body space
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cake on Hoodie", meera, new Vector3(0.02f, 1.17f, 0.12f),
            new Vector3(0.16f, 0.13f, 0.08f), new Vector3(0f, 0f, 0.04f));

        // A big frosting smear, a smaller one below it, and sponge crumbs stuck in it
        Frosting(clue, "Frosting Smear", new Vector3(0f, 0f, 0.004f), new Vector3(0.11f, 0.07f, 0.02f), 15f);
        Frosting(clue, "Frosting Drip", new Vector3(0.04f, -0.045f, 0.006f), new Vector3(0.04f, 0.05f, 0.015f), 0f);
        StarterProps.AddCrumbs(clue, new[] { new Vector3(-0.03f, 0.015f, 0.014f), new Vector3(0.02f, -0.01f, 0.015f), new Vector3(0.045f, 0.02f, 0.013f), new Vector3(-0.01f, -0.03f, 0.013f) }, 0.016f);

        ClueBuilder.AddClue(clue.gameObject, "There is chocolate cake smeared on the front of Meera's hoodie.",
            "Look at the clothes of each person. Is there cake on someone's tummy?");
    }

    // Clue 2: a little cake around Meera's mouth (attached to her head so it turns with it)
    static void BuildMouthClue(Transform head)
    {
        // The clickable area covers the lower face (mouth, lips, chin and the big spot) and pokes
        // well out in front of it, so a click on the cake is not caught by her body first
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cake on Mouth", head, new Vector3(0.02f, 0.055f, 0.112f),
            new Vector3(0.2f, 0.14f, 0.14f), new Vector3(-0.015f, -0.015f, 0.07f));

        // Frosting at the corner of her lips and a few crumbs on her lip and chin
        Frosting(clue, "Frosting Smudge", new Vector3(0.01f, 0f, 0.003f), new Vector3(0.035f, 0.02f, 0.01f), 0f);

        // One bigger chocolate spot on her chin, below the left side of her mouth: easy to see and click
        Frosting(clue, "Big Frosting Spot", new Vector3(-0.025f, -0.035f, 0f), new Vector3(0.05f, 0.04f, 0.02f), -10f);
        StarterProps.AddCrumbs(clue, new[] { new Vector3(-0.035f, -0.008f, 0.01f), new Vector3(-0.01f, -0.024f, 0.008f), new Vector3(0.015f, -0.032f, 0.004f) }, 0.009f);

        ClueBuilder.AddClue(clue.gameObject, "Meera has little bits of chocolate cake around her mouth.",
            "Look at the face of each person. Is there cake near someone's mouth?");
    }

    // Clue 3: chocolate frosting on the fingers of the hand Meera holds up in front of her
    static void BuildFingerClue(Transform meera, Vector3 rightPalm)
    {
        // Centred on her fingertips, which point toward the player
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cake on Fingers", meera, rightPalm + new Vector3(0f, 0f, 0.065f),
            new Vector3(0.12f, 0.13f, 0.17f), new Vector3(0f, 0f, -0.02f));

        // Frosting on the fingertips, on the thumb and smeared on the palm, plus crumbs
        Frosting(clue, "Frosting on Fingertips", new Vector3(0.003f, 0.018f, 0.028f), new Vector3(0.03f, 0.035f, 0.03f), 0f);
        Frosting(clue, "Frosting on Fingertips", new Vector3(-0.002f, -0.012f, 0.022f), new Vector3(0.028f, 0.03f, 0.025f), 0f);
        Frosting(clue, "Frosting on Thumb", new Vector3(-0.008f, 0.045f, -0.04f), new Vector3(0.022f, 0.02f, 0.022f), 0f);
        Frosting(clue, "Frosting on Palm", new Vector3(-0.02f, 0f, -0.05f), new Vector3(0.01f, 0.04f, 0.05f), 0f);
        StarterProps.AddCrumbs(clue, new[] { new Vector3(0.012f, 0.008f, 0.04f), new Vector3(-0.01f, -0.025f, 0.035f), new Vector3(0.008f, 0.03f, 0.03f) }, 0.011f);

        ClueBuilder.AddClue(clue.gameObject, "Meera's fingers are covered in chocolate cake frosting.",
            "Look at the hands of each person. Whose fingers are dirty?");
    }

    // One shiny blob of chocolate frosting (tilt = rotation in degrees around the forward axis)
    static void Frosting(Transform parent, string name, Vector3 position, Vector3 size, float tilt)
    {
        Shapes.Part(PrimitiveType.Sphere, name, position, size, StarterProps.FrostingColor, new Vector3(0f, 0f, tilt),
            parent, false, StarterProps.FrostingShine);
    }
}
