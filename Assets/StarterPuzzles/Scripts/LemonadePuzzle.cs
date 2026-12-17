using UnityEngine;

// Puzzle 8 (hard): the lemonade jug is empty. Rohan and Meera each say the other one drank it.
// Meera did it. The new thinking skill is "who is lying?": both tell the same kind of story,
// so the player must decide whose story the clues support.
// Misleading clue: Rohan's sticky fingers - but they are sticky from honey, not lemonade.
public class LemonadePuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "Lemonade/";

    // Colours used in this puzzle
    static readonly Color JugGlass = new Color(0.85f, 0.93f, 0.97f);       // pale see-through-looking glass
    static readonly Color Lemonade = new Color(0.98f, 0.92f, 0.45f);       // cloudy yellow lemonade
    static readonly Color LemonYellow = new Color(1f, 0.88f, 0.15f);
    static readonly Color LemonPith = new Color(1f, 0.97f, 0.8f);          // the pale inside of a lemon slice
    static readonly Color Dust = new Color(0.6f, 0.58f, 0.55f);
    static readonly Color Honey = new Color(1f, 0.72f, 0.1f);           // bright golden, so it shows on skin
    static readonly Color LemonFlesh = new Color(1f, 0.93f, 0.5f);       // the juicy yellow inside of a big slice
    static readonly Color ToastBrown = new Color(0.8f, 0.55f, 0.25f);
    const float GlassShine = 0.9f;

    public override string Title => "Two Suspects, One Truth";

    public override string Story =>
        "Mom's lemonade jug is empty! Rohan and Meera were home. Each says the other drank it.\n\nFind all 5 clues. " +
        "Who is telling the truth?";

    public override string Question => "Who drank the lemonade?";

    public override string Culprit => "Meera";

    // Three magnifying glasses: two opposite stories, and a misleading clue on the honest one
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string SolvedText =>
        "Correct! Meera drank it. Her glass by the sofa still had lemonade in it. Rohan's glass was dry, so he told " +
        "the truth!";

    // A wrong answer explains why that person is not the culprit
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan":
                return "Not Rohan! His glass is dry, and his fingers are sticky from honey, not lemonade.";
            case "Dad":
                return "Not Dad! He just got home from the shops.";
            default:
                return WrongText;
        }
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        StarterProps.BuildBookInHand(scene.meera.transform, scene.meeraRightPalm);
        BuildHoneyToast(new Vector3(-4.5f, 0.91f, 1.6f)); // explains Rohan's sticky fingers

        // What each suspect says (in StarterPuzzles/Resources/Lemonade). Both kids blame each other.
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "Meera drank it all, I saw her!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "Rohan drank it all, I saw him!");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "Don't look at me - I just got home from the shops.");

        // The 5 clues (the Hints panel lists them in this order)
        BuildEmptyJugClue(new Vector3(0.2f, KitchenBuilder.TableHeight, 0.15f));
        ClueObject meerasGlass = BuildMeerasGlassClue(new Vector3(2.25f, 0.85f, 4.2f)); // on the sofa arm, where she reads
        BuildLemonSliceClue(new Vector3(2.8f, 0.012f, 3.93f));                         // on the red border of the rug by the sofa
        BuildRohansGlassClue(new Vector3(-4.55f, 0.91f, 2.1f));                         // in the sink
        BuildStickyFingersClue(scene.rohan.transform, scene.rohanRightPalm);            // misleading

        // "Ask again": once her glass is found, Meera owns up
        scene.meera.AddSecondLine(meerasGlass, "Okay... I had one glass. Maybe three. It's really hot today!",
            StarterProps.LoadVoice(VoiceFolder + "meera_again"));
    }

    // Clue 1: Mom's lemonade jug on the dining table - empty except for a few lemon slices
    static void BuildEmptyJugClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Jug", null, position,
            new Vector3(0.25f, 0.32f, 0.25f), new Vector3(0f, 0.14f, 0f));

        Shapes.Part(PrimitiveType.Cylinder, "Jug", new Vector3(0f, 0.12f, 0f), new Vector3(0.14f, 0.12f, 0.14f), JugGlass, clue, false, GlassShine);
        Shapes.Part(PrimitiveType.Cube, "Jug Handle", new Vector3(0.085f, 0.13f, 0f), new Vector3(0.02f, 0.14f, 0.03f), JugGlass, clue, false, GlassShine);
        LemonSlice(clue, new Vector3(-0.02f, 0.245f, 0.01f), Vector3.zero);  // seen through the open top
        LemonSlice(clue, new Vector3(0.025f, 0.248f, -0.02f), new Vector3(0f, 0f, 10f));

        ClueBuilder.AddClue(clue.gameObject,
            "The lemonade jug is empty. Only lemon slices are left.",
            "Start with the empty jug.");
    }

    // Clue 2: a glass with a little lemonade left in it, on the sofa arm right where Meera reads
    static ClueObject BuildMeerasGlassClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Glass on the Sofa", null, position,
            new Vector3(0.2f, 0.22f, 0.2f), new Vector3(0f, 0.08f, 0f));

        Shapes.Part(PrimitiveType.Cylinder, "Glass", new Vector3(0f, 0.06f, 0f), new Vector3(0.07f, 0.06f, 0.07f), JugGlass, clue, false, GlassShine);
        Shapes.Part(PrimitiveType.Cylinder, "Lemonade Left", new Vector3(0f, 0.125f, 0f), new Vector3(0.062f, 0.004f, 0.062f), Lemonade, clue, false, GlassShine); // seen at the top
        LemonSlice(clue, new Vector3(0.035f, 0.115f, 0f), new Vector3(0f, 0f, 70f)); // on the rim

        return ClueBuilder.AddClue(clue.gameObject,
            "A glass with some lemonade in it is on the sofa, where Meera was reading.",
            "Look for a glass.");
    }

    // Clue 3: a lemon slice that fell on the rug next to the sofa
    static void BuildLemonSliceClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Lemon Slice", null, position,
            new Vector3(0.2f, 0.06f, 0.2f), new Vector3(0f, 0.02f, 0f));
        // A big, bright slice on the dark red border, so it stands out (a small pale one vanished on the cream rug)
        Shapes.Part(PrimitiveType.Cylinder, "Lemon Slice", new Vector3(0f, 0.003f, 0f), new Vector3(0.09f, 0.004f, 0.09f), LemonYellow, clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Lemon Inside", new Vector3(0f, 0.005f, 0f), new Vector3(0.074f, 0.003f, 0.074f), LemonFlesh, clue, false, 0.6f);
        for (int i = 0; i < 4; i++) // the white lines between the segments
            Shapes.Part(PrimitiveType.Cube, "Lemon Segment Line", new Vector3(0f, 0.0085f, 0f), new Vector3(0.07f, 0.001f, 0.004f), LemonPith, new Vector3(0f, i * 45f, 0f), clue, false, 0.5f);
        // The sticky lemonade drop next to it
        Shapes.Part(PrimitiveType.Sphere, "Lemonade Drop", new Vector3(0.08f, 0.002f, -0.02f), new Vector3(0.08f, 0.004f, 0.05f), Lemonade, clue, false, GlassShine);

        ClueBuilder.AddClue(clue.gameObject,
            "A lemon slice and a sticky drop are on the rug by the sofa.",
            "Has a lemon slice fallen somewhere?");
    }

    // Clue 4: Rohan's glass in the sink - dry, with dust in it: not used today
    static void BuildRohansGlassClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Rohan's Glass", null, position,
            new Vector3(0.2f, 0.2f, 0.2f), new Vector3(0f, 0.07f, 0f));

        Shapes.Part(PrimitiveType.Cylinder, "Glass", new Vector3(0f, 0.06f, 0f), new Vector3(0.07f, 0.06f, 0.07f), JugGlass, clue, false, GlassShine);
        Shapes.Part(PrimitiveType.Cylinder, "Cricket Club Stripe", new Vector3(0f, 0.08f, 0f), new Vector3(0.072f, 0.008f, 0.072f), new Color(0.8f, 0.15f, 0.15f), clue, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Dust", new Vector3(0f, 0.122f, 0f), new Vector3(0.062f, 0.002f, 0.062f), Dust, clue, false, 0f); // dull dust over the top

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's glass is in the sink. It's dry and dusty. Nobody used it today.",
            "Is there another glass? Was it used today?");
    }

    // Clue 5 (misleading): Rohan's sticky fingers - honey, not lemonade (the honey and his toast are on the counter)
    static void BuildStickyFingersClue(Transform rohan, Vector3 rightPalm)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sticky Fingers", rohan, rightPalm,
            new Vector3(0.12f, 0.2f, 0.14f), new Vector3(0f, -0.04f, 0.03f));

        // Golden honey drips on his fingers
        Vector3[] drips = { new Vector3(0f, -0.04f, 0.02f), new Vector3(0.01f, -0.06f, 0f), new Vector3(-0.01f, -0.05f, -0.015f) };
        foreach (Vector3 drip in drips)
        {
            GameObject drop = Shapes.Part(PrimitiveType.Sphere, "Honey", drip, new Vector3(0.03f, 0.04f, 0.03f), Honey, clue, false, GlassShine);
            Shapes.Glow(drop, new Color(0.25f, 0.15f, 0f)); // a golden shine, so it shows against his skin
        }
        // A long honey drip running down from his fingers
        Shapes.Part(PrimitiveType.Cylinder, "Honey Drip", new Vector3(0.005f, -0.085f, 0.005f), new Vector3(0.012f, 0.03f, 0.012f), Honey, clue, false, GlassShine);
        Shapes.Part(PrimitiveType.Sphere, "Honey Drip End", new Vector3(0.005f, -0.115f, 0.005f), Vector3.one * 0.018f, Honey, clue, false, GlassShine);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's fingers are sticky with honey, not lemonade. The honey jar is next to his toast.",
            "Someone has sticky fingers. Sticky from what?");
    }

    // Rohan's honey toast and the open honey jar on the counter (not a clue: it explains his sticky fingers)
    static void BuildHoneyToast(Vector3 position)
    {
        Transform toast = new GameObject("Honey Toast").transform;
        toast.position = position;
        Shapes.Part(PrimitiveType.Cylinder, "Plate", new Vector3(0f, 0.005f, 0f), new Vector3(0.2f, 0.005f, 0.2f), Color.white, toast, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Toast", new Vector3(0f, 0.016f, 0f), new Vector3(0.1f, 0.012f, 0.1f), ToastBrown, new Vector3(0f, 20f, 0f), toast, false);
        Shapes.Part(PrimitiveType.Cube, "Honey on Toast", new Vector3(0f, 0.023f, 0f), new Vector3(0.08f, 0.003f, 0.08f), Honey, new Vector3(0f, 20f, 0f), toast, false, GlassShine);
        Shapes.Part(PrimitiveType.Cylinder, "Honey Jar", new Vector3(0.02f, 0.06f, 0.18f), new Vector3(0.08f, 0.06f, 0.08f), Honey, toast, false, GlassShine);
        Shapes.Part(PrimitiveType.Cylinder, "Jar Lid", new Vector3(0.1f, 0.005f, 0.2f), new Vector3(0.085f, 0.005f, 0.085f), Color.yellow, toast, false, 0.6f);
    }

    // One lemon slice: a yellow rim with a pale inside
    static void LemonSlice(Transform parent, Vector3 position, Vector3 rotation)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Lemon Slice", position, new Vector3(0.05f, 0.004f, 0.05f), LemonYellow, rotation, parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Lemon Inside", position + Quaternion.Euler(rotation) * new Vector3(0f, 0.002f, 0f), new Vector3(0.042f, 0.003f, 0.042f), LemonPith, rotation, parent, false, 0.5f);
    }
}
