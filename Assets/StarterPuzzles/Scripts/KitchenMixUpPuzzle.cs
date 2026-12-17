using UnityEngine;

// Puzzle 10 (hard): someone swapped the sugar and the salt, and Dad's coffee tastes awful.
// Rohan AND Meera did it together. The new thinking skill is "more than one person": the answer
// panel lets the player pick several suspects, and only picking both kids is right.
// Each kid, when asked again, admits their part and blames the other one.
public class KitchenMixUpPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "KitchenMixUp/";

    // Colours used in this puzzle
    static readonly Color JarWhite = new Color(0.96f, 0.96f, 0.94f);
    static readonly Color JarLidBlue = new Color(0.2f, 0.4f, 0.8f);
    static readonly Color SaltWhite = new Color(1f, 1f, 1f);
    static readonly Color SugarSparkle = new Color(0.97f, 0.97f, 1f);
    static readonly Color ShakerGlass = new Color(0.85f, 0.93f, 0.97f);
    static readonly Color NoteYellow = new Color(1f, 0.93f, 0.35f);
    static readonly Color GlitterPurple = new Color(0.6f, 0.25f, 0.85f);
    static readonly Color FunnelOrange = new Color(1f, 0.55f, 0.15f);
    const float CounterTop = 0.91f;

    public override string Title => "The Great Kitchen Mix-Up";

    public override string Story =>
        "Dad put sugar in his coffee... and it tasted salty! Someone swapped the sugar and salt.\n\nFind all 5 clues. " +
        "More than one person may have done it!";

    public override string Question => "Who played the prank?";

    // Two culprits: the answer is only right if the player picks both
    public override string Culprit => "Rohan";
    public override string[] Culprits => new[] { "Rohan", "Meera" };
    public override bool AskForSeveralCulprits => true;

    // Three magnifying glasses: the player has to believe the clues when they point at two people
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string SolvedText =>
        "Correct! It was a team prank. Rohan swapped the salt and sugar, and Meera wrote the prank note. Sorry, Dad!";

    // A wrong answer explains what is missing, depending on who was picked
    public override string WrongTextForChoice(string[] chosen)
    {
        bool rohan = System.Array.IndexOf(chosen, "Rohan") >= 0;
        bool meera = System.Array.IndexOf(chosen, "Meera") >= 0;
        bool dad = System.Array.IndexOf(chosen, "Dad") >= 0;

        if (dad) return "Not Dad! His coffee got ruined.";
        if (rohan && !meera) return "Rohan poured the salt... but who wrote the note? He had a helper!";
        if (meera && !rohan) return "Meera wrote the note... but who had the funnel? She had a helper!";
        return WrongText;
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        KitchenBuilder.BuildFlowerVase();

        // What each suspect says (in StarterPuzzles/Resources/KitchenMixUp)
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "A prank? Me? I've been far too busy practising cricket.");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "I don't know anything about a prank. Hee hee!");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "Bleurgh! Who put salt in the sugar jar? My coffee is ruined!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildSugarJarClue(new Vector3(-4.5f, CounterTop, 0.02f));     // next to the coffee machine
        BuildSaltShakerClue(new Vector3(-4.5f, CounterTop, 0.32f));
        ClueObject funnel = BuildFunnelClue(scene.rohan.transform, scene.rohanRightPalm);
        BuildPrankNoteClue(new Vector3(-4.045f, 1.2f, -2.7f));         // stuck on the fridge door
        ClueObject pen = BuildGlitterPenClue(scene.meera.transform, scene.meeraRightPalm);

        // "Ask again": each kid admits their part - and gives the other one away
        scene.rohan.AddSecondLine(funnel, "Okay, I poured the salt... but it was Meera's idea!",
            StarterProps.LoadVoice(VoiceFolder + "rohan_again"));
        scene.meera.AddSecondLine(pen, "Fine, I wrote the note! But Rohan did all the pouring!",
            StarterProps.LoadVoice(VoiceFolder + "meera_again"));
    }

    // Clue 1: the sugar jar is full of fine salt, with salt grains spilled around it
    static void BuildSugarJarClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sugar Jar", null, position,
            new Vector3(0.24f, 0.22f, 0.22f), new Vector3(0f, 0.08f, 0f));

        Shapes.Part(PrimitiveType.Cylinder, "Sugar Jar", new Vector3(0f, 0.07f, 0f), new Vector3(0.11f, 0.07f, 0.11f), JarWhite, clue, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Fine Salt Inside", new Vector3(0f, 0.141f, 0f), new Vector3(0.1f, 0.002f, 0.1f), SaltWhite, clue, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Jar Lid", new Vector3(0.09f, 0.005f, 0.05f), new Vector3(0.115f, 0.008f, 0.115f), JarLidBlue, clue, false, 0.6f);
        for (int i = 0; i < 8; i++) // tiny salt grains
            Shapes.Part(PrimitiveType.Cube, "Salt Grain", new Vector3(-0.08f + i * 0.015f, 0.002f, -0.07f + (i % 3) * 0.01f), Vector3.one * 0.004f, SaltWhite, clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "The sugar jar is full of tiny grains. It's salt! Yuck!",
            "Check the sugar jar Dad used.");
    }

    // Clue 2: the salt shaker is full of big, sparkly sugar crystals
    static void BuildSaltShakerClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Salt Shaker", null, position,
            new Vector3(0.22f, 0.24f, 0.22f), new Vector3(0f, 0.09f, 0f));
        // A bigger glass shaker, with the sparkly sugar crystals showing inside its bottom half
        Shapes.Part(PrimitiveType.Cylinder, "Salt Shaker", new Vector3(0f, 0.065f, 0f), new Vector3(0.06f, 0.065f, 0.06f), ShakerGlass, clue, false, 0.9f);
        GameObject inside = Shapes.Part(PrimitiveType.Cylinder, "Sugar Inside", new Vector3(0f, 0.04f, 0f), new Vector3(0.0615f, 0.038f, 0.0615f), SugarSparkle, clue, false, 0.95f);
        Shapes.Glow(inside, new Color(0.12f, 0.12f, 0.14f));
        for (int i = 0; i < 10; i++) // big crystals pressed against the glass
        {
            Quaternion around = Quaternion.Euler(0f, i * 36f, 0f);
            Shapes.Part(PrimitiveType.Cube, "Sugar Crystal", around * new Vector3(0f, 0.012f + (i % 3) * 0.022f, 0.031f), Vector3.one * 0.011f, Color.white, new Vector3(i * 30f, i * 36f + 45f, 0f), clue, false, 0.95f);
        }
        Shapes.Part(PrimitiveType.Sphere, "Shaker Top", new Vector3(0f, 0.135f, 0f), new Vector3(0.06f, 0.032f, 0.06f), new Color(0.78f, 0.8f, 0.83f), clue, false, 0.9f);
        for (int i = 0; i < 8; i++) // big sugar crystals spilled round it
            Shapes.Part(PrimitiveType.Cube, "Sugar Crystal", new Vector3(0.05f + (i % 3) * 0.02f, 0.006f, -0.05f + i * 0.015f), Vector3.one * 0.013f, SugarSparkle, new Vector3(i * 30f, i * 45f, 0f), clue, false, 0.95f);

        ClueBuilder.AddClue(clue.gameObject,
            "The salt shaker has big sparkly crystals. That's sugar!",
            "Where did the sugar go?");
    }

    // Clue 3: a little funnel with white powder on it, sticking out of Rohan's pocket
    static ClueObject BuildFunnelClue(Transform rohan, Vector3 rightPalm)
    {
        // His front trouser pocket, on the same side as his free right hand (above it, on his hip)
        float side = Mathf.Sign(rightPalm.x);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Funnel in Pocket", rohan, new Vector3(side * 0.1f, 0.95f, 0.09f),
            new Vector3(0.14f, 0.16f, 0.12f), new Vector3(0f, 0f, 0.04f));

        Shapes.Part(PrimitiveType.Cylinder, "Funnel Top", new Vector3(0f, 0.05f, 0f), new Vector3(0.07f, 0.01f, 0.07f), FunnelOrange, new Vector3(-15f, 0f, 0f), clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Funnel Spout", new Vector3(0f, 0.015f, 0f), new Vector3(0.015f, 0.03f, 0.015f), FunnelOrange, new Vector3(-15f, 0f, 0f), clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "White Powder", new Vector3(0f, 0.058f, -0.002f), new Vector3(0.05f, 0.002f, 0.05f), SaltWhite, new Vector3(-15f, 0f, 0f), clue, false, 0.1f);

        return ClueBuilder.AddClue(clue.gameObject,
            "A little funnel is in Rohan's pocket, covered in white powder.",
            "What would you use to pour salt into a jar?");
    }

    // Clue 4: a sticky note on the fridge door: "PRANK DAY! HA HA!" in purple glitter pen
    static void BuildPrankNoteClue(Vector3 position)
    {
        // The note faces into the room (towards +X); the clickable box pokes out in front of the fridge
        Transform clue = ClueBuilder.MakeClueArea("Clue - Prank Note", null, position,
            new Vector3(0.08f, 0.16f, 0.16f), new Vector3(0.04f, 0f, 0f));

        Shapes.Part(PrimitiveType.Cube, "Sticky Note", Vector3.zero, new Vector3(0.004f, 0.12f, 0.12f), NoteYellow, clue, false);
        // "PRANK DAY! HA HA!" in purple glitter pen
        Transform writing = SchoolProps.OnSurface(clue, "Note Writing", new Vector3(0.0022f, 0f, 0f), Vector3.right);
        SchoolProps.Write(writing, "PRANK\nDAY!\nHA HA!", Vector2.zero, 0.024f, GlitterPurple);

        ClueBuilder.AddClue(clue.gameObject,
            "A note on the fridge says 'PRANK DAY! HA HA!' in purple glitter pen.",
            "Look on the fridge.");
    }

    // Clue 5: Meera is holding a purple glitter pen - the same purple as the note
    static ClueObject BuildGlitterPenClue(Transform meera, Vector3 rightPalm)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Glitter Pen", meera, rightPalm,
            new Vector3(0.12f, 0.2f, 0.14f), new Vector3(0f, 0.03f, 0f));

        // The pen stands up in her raised hand, with a sparkly cap
        Shapes.Part(PrimitiveType.Cylinder, "Glitter Pen", new Vector3(-0.03f, 0.04f, 0.02f), new Vector3(0.014f, 0.07f, 0.014f), GlitterPurple, clue, false, 0.95f);
        Shapes.Part(PrimitiveType.Sphere, "Pen Cap", new Vector3(-0.03f, 0.115f, 0.02f), Vector3.one * 0.018f, Color.white, clue, false, 0.95f);

        return ClueBuilder.AddClue(clue.gameObject,
            "Meera has a purple glitter pen. Same purple as the prank note!",
            "Who has something to write with?");
    }
}
