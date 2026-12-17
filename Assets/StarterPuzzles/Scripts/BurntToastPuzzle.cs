using UnityEngine;

// Puzzle 6 (hard): the toast burnt and set off the smoke alarm. Dad did it.
// The new thinking skill is "put events in order": Meera heard the toaster click down, then the
// newspaper rustling, then the smoke alarm - so whoever was reading the newspaper made the toast.
// Two misleading clues this time: Meera's crumbs and Rohan's sandwich.
public class BurntToastPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "BurntToast/";

    // Colours used in this puzzle
    static readonly Color ToasterSilver = new Color(0.78f, 0.8f, 0.84f);
    static readonly Color BurntToast = new Color(0.12f, 0.07f, 0.03f);      // burnt almost black
    static readonly Color SmokeGrey = new Color(0.55f, 0.55f, 0.57f);
    static readonly Color NewspaperGrey = new Color(0.9f, 0.9f, 0.86f);
    static readonly Color PrintGrey = new Color(0.45f, 0.45f, 0.45f);        // lines of newspaper text
    static readonly Color CoffeeBrown = new Color(0.35f, 0.2f, 0.1f);
    static readonly Color CoffeeStain = new Color(0.27f, 0.13f, 0.05f);     // a dark ring, easy to see on paper and on the white mug
    static readonly Color BreadWhite = new Color(0.97f, 0.93f, 0.82f);
    static readonly Color JamRed = new Color(0.75f, 0.08f, 0.15f);
    static readonly Color CerealBarCrumb = new Color(0.8f, 0.62f, 0.35f);
    static readonly Color WrapperPurple = new Color(0.55f, 0.25f, 0.75f);
    const float CounterTop = 0.91f; // height of the kitchen counter's top

    public override string Title => "The Burnt Toast";

    public override string Story =>
        "BEEP! BEEP! The smoke alarm went off. Someone forgot the toast, and it's burnt black!\n\nWho forgot it? Find " +
        "all 5 clues.";

    public override string Question => "Who burnt the toast?";

    public override string Culprit => "Dad";

    // Three magnifying glasses: put events in order, a lie, and two misleading clues
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string SolvedText =>
        "Correct! Dad put the toast in, then read his newspaper and forgot about it. Meera heard it all: toaster, " +
        "newspaper, then the alarm.";

    // A wrong answer explains why that person is not the culprit
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Meera":
                return "Not Meera! Her crumbs are from a cereal bar, not toast.";
            case "Rohan":
                return "Not Rohan! His bread was never toasted, and he was outside. Who was reading by the toaster?";
            default:
                return WrongText;
        }
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        KitchenBuilder.BuildFlowerVase();
        StarterProps.BuildBookInHand(scene.meera.transform, scene.meeraRightPalm);

        // What each suspect says (in StarterPuzzles/Resources/BurntToast). Dad's first line is a lie.
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I was outside playing cricket. I smelled the smoke through the window!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "First I heard the toaster click down. Then newspaper pages rustling. And then the smoke alarm went off!");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I wasn't making toast! I was reading in the living room the whole time.");

        // The 5 clues (the Hints panel lists them in this order)
        BuildToasterClue(new Vector3(-4.55f, CounterTop, 0.35f));
        ClueObject newspaper = BuildNewspaperClue(new Vector3(-4.55f, CounterTop, -0.05f));
        BuildMugClue(scene.dad.transform, scene.dadMug);
        BuildCerealBarClue(new Vector3(0.4f, KitchenBuilder.TableHeight, 0.2f));   // misleading
        BuildSandwichClue(new Vector3(-4.5f, CounterTop, 1.6f));                  // misleading

        // "Ask again": once the newspaper is found, Dad admits he was reading in the kitchen
        scene.dad.AddSecondLine(newspaper, "Well... maybe I read the cricket scores in the kitchen for a minute. Or ten.",
            StarterProps.LoadVoice(VoiceFolder + "dad_again"));
    }

    // Clue 1: the toaster, still warm, dial on the highest setting, with two burnt slices and smoke
    static void BuildToasterClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Burnt Toast", null, position,
            new Vector3(0.35f, 0.4f, 0.4f), new Vector3(0f, 0.15f, 0f));

        // Toaster body with two slots on top, a lever and a dial on the side facing the room
        Shapes.Part(PrimitiveType.Cube, "Toaster", new Vector3(0f, 0.09f, 0f), new Vector3(0.15f, 0.18f, 0.26f), ToasterSilver, clue, false, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Toaster Lever", new Vector3(0.08f, 0.12f, -0.08f), new Vector3(0.02f, 0.015f, 0.03f), Color.black, clue, false);
        Shapes.Part(PrimitiveType.Cylinder, "Toaster Dial", new Vector3(0.08f, 0.06f, 0.06f), new Vector3(0.035f, 0.006f, 0.035f), Color.black, new Vector3(0f, 0f, 90f), clue, false);
        Shapes.Part(PrimitiveType.Cube, "Dial Marker", new Vector3(0.084f, 0.07f, 0.07f), new Vector3(0.003f, 0.015f, 0.004f), Color.red, new Vector3(-45f, 0f, 0f), clue, false); // turned to the top setting

        // Two burnt slices sticking out of the slots
        for (int slot = -1; slot <= 1; slot += 2)
            Shapes.Part(PrimitiveType.Cube, "Burnt Toast", new Vector3(slot * 0.03f, 0.2f, 0f), new Vector3(0.012f, 0.08f, 0.11f), BurntToast, clue, false, 0.1f);

        // Smoke puffs rising from the toaster
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Smoke", new Vector3(0.01f * i, 0.28f + i * 0.08f, 0.02f * (i % 2)), Vector3.one * (0.07f + i * 0.025f), SmokeGrey, clue, false, 0f);

        ClueBuilder.AddClue(clue.gameObject,
            "The toaster is still warm. The dial is turned all the way up!",
            "Start where the smoke came from.");
    }

    // Clue 2: a newspaper open on the counter right next to the toaster, with a brown coffee ring on it
    static ClueObject BuildNewspaperClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Newspaper", null, position,
            new Vector3(0.45f, 0.08f, 0.26f), new Vector3(0f, 0.03f, 0f));

        // The open paper with rows of grey "text" lines
        Shapes.Part(PrimitiveType.Cube, "Newspaper", new Vector3(0f, 0.003f, 0f), new Vector3(0.36f, 0.006f, 0.24f), NewspaperGrey, new Vector3(0f, 8f, 0f), clue, false);
        for (int row = 0; row < 6; row++)
            Shapes.Part(PrimitiveType.Cube, "Print", new Vector3(-0.03f, 0.0065f, -0.08f + row * 0.03f), new Vector3(0.24f, 0.001f, 0.008f), PrintGrey, new Vector3(0f, 8f, 0f), clue, false);
        Shapes.Part(PrimitiveType.Cube, "Headline", new Vector3(-0.03f, 0.0068f, 0.1f), new Vector3(0.26f, 0.001f, 0.02f), Color.black, new Vector3(0f, 8f, 0f), clue, false);

        // A brown coffee ring: a brown circle with a paper-coloured circle on top, so only the edge shows
        Vector3 ring = new Vector3(0.1f, 0f, 0.05f);
        // A thick dark ring, as wide as the bottom of Dad's mug (8 cm), with two drips next to it
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Ring", ring + Vector3.up * 0.007f, new Vector3(0.1f, 0.0008f, 0.1f), CoffeeStain, clue, false);
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Ring Inside", ring + Vector3.up * 0.0082f, new Vector3(0.066f, 0.0008f, 0.066f), NewspaperGrey, clue, false);
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Drip", ring + new Vector3(-0.07f, 0.007f, -0.035f), new Vector3(0.022f, 0.0008f, 0.018f), CoffeeStain, clue, false);
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Drip", ring + new Vector3(-0.045f, 0.007f, -0.06f), new Vector3(0.012f, 0.0008f, 0.012f), CoffeeStain, clue, false);

        return ClueBuilder.AddClue(clue.gameObject,
            "A newspaper is open next to the toaster. It has a brown coffee ring on it.",
            "Look right next to the toaster.");
    }

    // Clue 3: Dad's coffee mug, with a brown coffee drip round its bottom that makes rings like that
    static void BuildMugClue(Transform dad, Vector3 mug)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Dad's Mug", dad, mug,
            new Vector3(0.16f, 0.16f, 0.16f), Vector3.zero);

        // A coffee drip running down the side to the bottom of the mug
        // The white mug is 8 cm wide and 10 cm tall, centred on this clue. A dark brown stain band round its
        // bottom (the part that makes the ring), wide coffee drips running down its sides, and coffee inside.
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Stain", new Vector3(0f, -0.042f, 0f), new Vector3(0.084f, 0.009f, 0.084f), CoffeeStain, clue, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Inside", new Vector3(0f, 0.046f, 0f), new Vector3(0.07f, 0.004f, 0.07f), CoffeeStain, clue, false, 0.9f);
        for (int i = 0; i < 3; i++) // drips on the front and both sides, so one always faces the player
        {
            Quaternion around = Quaternion.Euler(0f, i * 90f - 90f, 0f);
            Shapes.Part(PrimitiveType.Cube, "Coffee Drip", around * new Vector3(0f, -0.005f, 0.0405f), new Vector3(0.016f, 0.07f, 0.003f), CoffeeStain, around.eulerAngles, clue, false, 0.8f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Dad's coffee mug leaves a brown ring. It's the same size as the ring on the newspaper!",
            "Who has something that makes a ring like that?");
    }

    // Clue 4 (misleading): Meera's plate on the table, with crumbs - from a cereal bar, not toast
    static void BuildCerealBarClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Meera's Plate", null, position,
            new Vector3(0.3f, 0.08f, 0.3f), new Vector3(0f, 0.03f, 0f));

        Shapes.Part(PrimitiveType.Cylinder, "Plate", new Vector3(0f, 0.005f, 0f), new Vector3(0.2f, 0.005f, 0.2f), Color.white, clue, false, 0.7f);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Cube, "Crumb", new Vector3(-0.05f + i * 0.02f, 0.013f, 0.03f - (i % 3) * 0.025f), Vector3.one * 0.012f, CerealBarCrumb, new Vector3(i * 25f, i * 40f, 0f), clue, false);
        Shapes.Part(PrimitiveType.Cube, "Cereal Bar Wrapper", new Vector3(0.12f, 0.004f, -0.06f), new Vector3(0.11f, 0.004f, 0.04f), WrapperPurple, new Vector3(0f, 30f, 0f), clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's plate has crumbs on it. But the purple wrapper shows they're from a cereal bar, not toast.",
            "Are the crumbs on the plate toast crumbs?");
    }

    // Clue 5 (misleading): Rohan's jam sandwich by the sink - the bread is soft and white, never toasted
    static void BuildSandwichClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Jam Sandwich", null, position,
            new Vector3(0.3f, 0.1f, 0.3f), new Vector3(0f, 0.03f, 0f));

        Shapes.Part(PrimitiveType.Cylinder, "Plate", new Vector3(0f, 0.005f, 0f), new Vector3(0.2f, 0.005f, 0.2f), Color.white, clue, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Bread", new Vector3(0f, 0.017f, 0f), new Vector3(0.1f, 0.012f, 0.1f), BreadWhite, new Vector3(0f, 15f, 0f), clue, false);
        Shapes.Part(PrimitiveType.Cube, "Jam", new Vector3(0f, 0.025f, 0f), new Vector3(0.095f, 0.004f, 0.095f), JamRed, new Vector3(0f, 15f, 0f), clue, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Bread", new Vector3(0f, 0.033f, 0f), new Vector3(0.1f, 0.012f, 0.1f), BreadWhite, new Vector3(0f, 15f, 0f), clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's jam sandwich is by the sink. The bread is soft and white. It was never toasted.",
            "Was the sandwich bread toasted?");
    }
}
