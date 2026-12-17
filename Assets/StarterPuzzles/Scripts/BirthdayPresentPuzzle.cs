using UnityEngine;

// Puzzle 9 (hard): Mom's scissors, wrapping paper and sticky tape are missing. Meera took them -
// to wrap a secret birthday present for Dad! The new thinking skill is "why did they do it?":
// the clues only make sense together once the player finds the calendar and the hidden present.
// A happy ending: not every mystery is about something bad.
public class BirthdayPresentPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "BirthdayPresent/";

    // Colours used in this puzzle
    static readonly Color BoxWood = new Color(0.65f, 0.45f, 0.28f);
    static readonly Color PaperRed = new Color(0.85f, 0.15f, 0.25f);   // the wrapping paper
    static readonly Color PaperGold = new Color(1f, 0.8f, 0.25f);      // its gold stars
    static readonly Color RibbonBlue = new Color(0.2f, 0.45f, 0.95f);
    static readonly Color TapeClear = new Color(0.88f, 0.9f, 0.92f);   // sticky tape looks pale and shiny
    static readonly Color CalendarRed = new Color(0.85f, 0.15f, 0.15f);
    static readonly Color GridGrey = new Color(0.75f, 0.75f, 0.75f);

    public override string Title => "The Secret Birthday Present";

    public override string Story =>
        "Mom's scissors, wrapping paper and tape are gone from her craft box!\n\nWho took them, and why? Find all 5 " +
        "clues.";

    public override string Question => "Who took Mom's scissors and tape?";

    public override string Culprit => "Meera";

    // Three magnifying glasses: the clues only make sense once you work out the reason
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string SolvedText =>
        "Correct! Meera wrapped a secret birthday present for Dad. It's hidden in the sofa. Shhh, don't tell Dad!";

    // A wrong answer explains why that person is not the culprit
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Dad":
                return "Not Dad! It's his birthday tomorrow. He wouldn't wrap his own present!";
            case "Rohan":
                return "Not Rohan! Look at who has tape on their clothes. And who is the present from?";
            default:
                return WrongText;
        }
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        StarterProps.BuildBookInHand(scene.meera.transform, scene.meeraRightPalm);
        KitchenBuilder.BuildCricketBall(scene.rohan.transform, new Vector3(-0.5f, 0.036f, 0.35f));

        // What each suspect says (in StarterPuzzles/Resources/BirthdayPresent)
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I'm rubbish at wrapping! Ask anyone.");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "Scissors? What scissors? I've just been... reading.");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I never use scissors. I can't even wrap a sandwich!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildCraftBoxClue(new Vector3(0.45f, KitchenBuilder.TableHeight, -0.15f)); // on the dining table
        BuildPaperScrapsClue(new Vector3(3f, 0.016f, 3.67f));                     // on the cream middle of the rug by the sofa
        BuildCalendarClue(new Vector3(1.3f, 1.55f, 4.87f));                       // on the north wall
        BuildTapeClue(scene.meera.transform);
        ClueObject present = BuildPresentClue(new Vector3(3.3f, 0.66f, 4.55f));   // between the sofa cushions

        // "Ask again": once the present is found, Meera tells the truth
        scene.meera.AddSecondLine(present, "Shhh! It's Dad's birthday present - don't tell him! I'll give Mom's scissors back, I promise.",
            StarterProps.LoadVoice(VoiceFolder + "meera_again"));
    }

    // Clue 1: Mom's craft box on the table, open and empty
    static void BuildCraftBoxClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Craft Box", null, position,
            new Vector3(0.32f, 0.18f, 0.25f), new Vector3(0f, 0.06f, 0f));

        // An open wooden box: a bottom and four walls, with the lid leaning open behind it
        Shapes.Part(PrimitiveType.Cube, "Box Bottom", new Vector3(0f, 0.005f, 0f), new Vector3(0.26f, 0.01f, 0.18f), BoxWood, clue, false);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Box Wall", new Vector3(side * 0.125f, 0.04f, 0f), new Vector3(0.01f, 0.07f, 0.18f), BoxWood, clue, false);
            Shapes.Part(PrimitiveType.Cube, "Box Wall", new Vector3(0f, 0.04f, side * 0.085f), new Vector3(0.26f, 0.07f, 0.01f), BoxWood, clue, false);
        }
        Shapes.Part(PrimitiveType.Cube, "Box Lid", new Vector3(0f, 0.12f, 0.12f), new Vector3(0.26f, 0.01f, 0.18f), BoxWood * 1.1f, new Vector3(-70f, 0f, 0f), clue, false);
        // Only a reel of thread and a few pins are left
        Shapes.Part(PrimitiveType.Cylinder, "Thread", new Vector3(-0.07f, 0.025f, -0.03f), new Vector3(0.03f, 0.015f, 0.03f), RibbonBlue, clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Mom's craft box is open. The scissors, paper and tape are gone!",
            "Look at Mom's craft box on the table.");
    }

    // Clue 2: little scraps of red-and-gold wrapping paper and a curl of ribbon on the rug
    static void BuildPaperScrapsClue(Vector3 position)
    {
        // On the cream middle of the rug (red scraps on its red border could not be seen), big enough for a phone
        Transform clue = ClueBuilder.MakeClueArea("Clue - Paper Scraps", null, position,
            new Vector3(0.7f, 0.06f, 0.34f), new Vector3(0f, 0.02f, 0f));

        for (int i = 0; i < 8; i++)
        {
            Vector3 scrap = new Vector3(-0.27f + i * 0.077f, 0f, 0.08f - (i % 3) * 0.07f);
            Color c = (i % 2 == 0) ? PaperGold : PaperRed;
            Shapes.Part(PrimitiveType.Cube, "Paper Scrap", scrap, new Vector3(0.07f + (i % 2) * 0.03f, 0.002f, 0.05f), c, new Vector3(0f, i * 37f, 0f), clue, false, 0.6f);
        }
        // A curl of blue ribbon: a ring with a loose end
        Shapes.Part(PrimitiveType.Cylinder, "Ribbon Curl", new Vector3(0.2f, 0.003f, -0.1f), new Vector3(0.09f, 0.002f, 0.09f), RibbonBlue, clue, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Ribbon Curl Middle", new Vector3(0.2f, 0.004f, -0.1f), new Vector3(0.06f, 0.002f, 0.06f), new Color(0.92f, 0.85f, 0.7f), clue, false);
        Shapes.Part(PrimitiveType.Cube, "Ribbon End", new Vector3(0.12f, 0.003f, -0.12f), new Vector3(0.1f, 0.002f, 0.018f), RibbonBlue, new Vector3(0f, 15f, 0f), clue, false, 0.6f);

        ClueBuilder.AddClue(clue.gameObject,
            "Scraps of shiny red-and-gold paper and blue ribbon are on the rug. Someone was wrapping here!",
            "Look for little paper scraps on the floor.");
    }

    // Clue 3: the calendar on the wall, with tomorrow circled in red
    static void BuildCalendarClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Calendar", null, position,
            new Vector3(0.45f, 0.55f, 0.08f), new Vector3(0f, 0f, -0.03f));

        // The page faces into the room (towards -Z), so everything sits a little in front of the wall
        Shapes.Part(PrimitiveType.Cube, "Calendar Page", Vector3.zero, new Vector3(0.36f, 0.46f, 0.01f), Color.white, clue, false);
        Shapes.Part(PrimitiveType.Cube, "Calendar Top", new Vector3(0f, 0.19f, -0.006f), new Vector3(0.36f, 0.08f, 0.002f), CalendarRed, clue, false);

        // A grid of days (5 rows of 5), with one of them circled in red
        const int Columns = 5, Rows = 5;
        for (int row = 0; row < Rows; row++)
            for (int column = 0; column < Columns; column++)
            {
                Vector3 day = new Vector3(-0.13f + column * 0.065f, 0.09f - row * 0.06f, -0.006f);
                Shapes.Part(PrimitiveType.Cube, "Day", day, new Vector3(0.045f, 0.04f, 0.002f), GridGrey, clue, false);
            }
        Vector3 circled = new Vector3(-0.13f + 3 * 0.065f, 0.09f - 2 * 0.06f, -0.008f);
        // A thick red circle round the day, and "Dad's birthday!" written in red under the days
        Shapes.Part(PrimitiveType.Cylinder, "Red Circle", circled, new Vector3(0.08f, 0.001f, 0.068f), CalendarRed, new Vector3(90f, 0f, 0f), clue, false);
        Shapes.Part(PrimitiveType.Cylinder, "Inside Circle", circled + new Vector3(0f, 0f, -0.001f), new Vector3(0.05f, 0.001f, 0.038f), Color.white, new Vector3(90f, 0f, 0f), clue, false);
        Transform writing = SchoolProps.OnSurface(clue, "Calendar Writing", new Vector3(0f, 0f, -0.006f), Vector3.back);
        SchoolProps.Write(writing, "Dad's birthday!", new Vector2(0f, -0.195f), 0.034f, CalendarRed);

        ClueBuilder.AddClue(clue.gameObject,
            "On the calendar, tomorrow is circled in red: 'Dad's birthday!'",
            "Look at the calendar on the wall.");
    }

    // Clue 4: a piece of sticky tape stuck on Meera's hoodie, with a tiny bit of wrapping paper on it
    static void BuildTapeClue(Transform meera)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Tape on Hoodie", meera, new Vector3(0.09f, 1.32f, 0.125f),
            new Vector3(0.14f, 0.12f, 0.08f), new Vector3(0f, 0f, 0.04f));

        Shapes.Part(PrimitiveType.Cube, "Sticky Tape", Vector3.zero, new Vector3(0.1f, 0.035f, 0.004f), TapeClear, new Vector3(0f, 0f, 20f), clue, false, 0.95f);
        Shapes.Part(PrimitiveType.Cube, "Paper Bit", new Vector3(0.012f, 0.004f, 0.003f), new Vector3(0.036f, 0.026f, 0.002f), PaperRed, new Vector3(0f, 0f, 35f), clue, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Gold Star", new Vector3(0.012f, 0.004f, 0.0045f), new Vector3(0.012f, 0.012f, 0.001f), PaperGold, clue, false, 0.8f);

        ClueBuilder.AddClue(clue.gameObject,
            "Sticky tape is stuck to Meera's hoodie, with a bit of shiny red paper on it!",
            "Look at everyone's clothes.");
    }

    // Clue 5: a present wrapped in the same red-and-gold paper, hidden between the sofa cushions
    static ClueObject BuildPresentClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Hidden Present", null, position,
            new Vector3(0.32f, 0.3f, 0.26f), new Vector3(0f, 0.02f, 0f));

        Shapes.Part(PrimitiveType.Cube, "Present", Vector3.zero, new Vector3(0.22f, 0.18f, 0.16f), PaperRed, clue, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Ribbon", Vector3.zero, new Vector3(0.03f, 0.182f, 0.162f), RibbonBlue, clue, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Ribbon", Vector3.zero, new Vector3(0.222f, 0.182f, 0.03f), RibbonBlue, clue, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Bow", new Vector3(0f, 0.1f, 0f), new Vector3(0.08f, 0.04f, 0.05f), RibbonBlue, clue, false, 0.6f);
        // The gift tag, big enough to read: "To Dad, love Meera"
        Shapes.Part(PrimitiveType.Cube, "Gift Tag", new Vector3(0.065f, 0.03f, -0.083f), new Vector3(0.09f, 0.055f, 0.002f), Color.white, clue, false);
        Transform tag = SchoolProps.OnSurface(clue, "Gift Tag Writing", new Vector3(0.065f, 0.03f, -0.084f), Vector3.back);
        SchoolProps.Write(tag, "To Dad,\nlove Meera", Vector2.zero, 0.014f, SchoolProps.Ink);
        for (int i = 0; i < 4; i++) // gold stars on the paper
            Shapes.Part(PrimitiveType.Sphere, "Gold Star", new Vector3(-0.07f + (i % 2) * 0.12f, -0.05f + (i / 2) * 0.09f, -0.081f), new Vector3(0.025f, 0.025f, 0.002f), PaperGold, clue, false, 0.8f);

        return ClueBuilder.AddClue(clue.gameObject,
            "A present is hidden in the sofa. The tag says: 'To Dad, love Meera'!",
            "Look somewhere soft.");
    }
}
