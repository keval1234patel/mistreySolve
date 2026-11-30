using UnityEngine;

// School puzzle 10 (hard, TWO culprits): at 11:00 Mrs. Sharma's red attendance register vanished from her desk.
// Priya took it and Aarav carried it to the Lost & Found box at the gate, to keep Mrs. Sharma busy looking
// for it while the class secretly decorated Class 5B for her birthday. Five clues, spread round the school:
//   1. birthday balloons and a banner hidden in the class cupboard (why it happened)
//   2. the register in the Lost & Found box, with a note in purple ink (Priya's purple pen)
//   3. Gopal's register: Aarav came to the cabin at 11:05 "looking for his football"
//   4. the trick: Rohan's muddy prints by the desk - but he returned his library book at 10:40, before 11:00
//   5. the secret plan in the staff room bin, in purple ink: "P - take the register, A - carry it to the gate"
// "Ask again": once the plan is found, Aarav owns up for both of them. The player must pick BOTH.
public class SecretPlanPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "SecretPlan/";
    const float F = SchoolBuilder.FloorY;

    static readonly Color PurpleInk = new Color(0.45f, 0.15f, 0.65f);
    static readonly Color MudBrown = new Color(0.3f, 0.2f, 0.12f);
    static readonly Color BinGrey = new Color(0.45f, 0.5f, 0.55f);
    static readonly Color[] BalloonColors =
    {
        new Color(0.95f, 0.2f, 0.25f), new Color(1f, 0.8f, 0.15f), new Color(0.25f, 0.55f, 0.95f),
        new Color(0.3f, 0.8f, 0.4f), new Color(0.9f, 0.45f, 0.85f),
    };

    public override string Title => "The Secret Plan";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "At 11:00, Mrs. Sharma's red attendance register vanished from her desk in Class 5B! She has searched the " +
        "whole school for it and even missed her cup of tea.\n\n" +
        "Who took it? Find all 5 clues, check the times - and be careful: maybe more than one person did it!";

    public override string Question => "Who took Mrs. Sharma's register?";

    // Two people did it together, and the answer panel lets the player tick more than one name
    public override string Culprit => SchoolPeople.Priya;
    public override string[] Culprits => new[] { SchoolPeople.Priya, SchoolPeople.Aarav };
    public override bool AskForSeveralCulprits => true;

    public override string SolvedText =>
        "Correct! Priya and Aarav did it together! At 11:00 Priya took the register, and Aarav carried it to Gopal's " +
        "Lost & Found box, so Mrs. Sharma would be busy looking for it while the class decorated Class 5B for her " +
        "birthday. SURPRISE! Happy birthday, Mrs. Sharma!";

    // A wrong answer explains what is missing or who did not do it
    public override string WrongTextForChoice(string[] chosen)
    {
        bool priya = System.Array.IndexOf(chosen, SchoolPeople.Priya) >= 0;
        bool aarav = System.Array.IndexOf(chosen, SchoolPeople.Aarav) >= 0;
        if (System.Array.IndexOf(chosen, SchoolPeople.Rohan) >= 0)
            return "Not Rohan! He returned his library book at 10:40 - before the register vanished at 11:00.";
        if (System.Array.IndexOf(chosen, SchoolPeople.Gopal) >= 0)
            return "Not Gopal! Somebody else put the register in his Lost & Found box while he was busy at the gate.";
        if (priya && !aarav)
            return "You found one of them! But somebody helped Priya. Read the secret plan again: who carried the register to the gate?";
        if (aarav && !priya)
            return "You found one of them! But somebody helped Aarav. Read the secret plan again: who took the register from the desk?";
        return WrongText;
    }

    // Everyone is far from the player's start (the school gate), so the whole school must be explored
    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Priya, new Vector3(-3.9f, F, 9.0f)),   // at the back of Class 5B
        new CastSpot(SchoolPeople.Aarav, new Vector3(-6.7f, 0f, -6.0f)), // on the football pitch
        new CastSpot(SchoolPeople.Rohan, new Vector3(9.6f, F, 1.6f)),    // on the veranda by the staff room
        new CastSpot(SchoolPeople.Gopal, new Vector3(4.3f, F, 1.6f)),    // by the school bell
    };

    // The player starts just inside the main gate, looking up the playground at the school
    public override Vector3 PlayerStart => new Vector3(8.0f, 0f, -12.6f);
    public override float PlayerFacing => 0f;

    // Set up the school for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(12, 30); // after break, before lunch
        SchoolBuilder.AttendanceRegister.gameObject.SetActive(false); // the register has vanished from the desk!
        SchoolProps.Football(null, new Vector3(-6.3f, 0.11f, -5.6f)); // Aarav's football, at his feet

        // Priya's purple pen, clipped to her pinafore (the same purple ink as the notes)
        Shapes.Part(PrimitiveType.Cylinder, "Purple Pen", new Vector3(-0.06f, 1.24f, 0.13f), new Vector3(0.014f, 0.05f, 0.014f), PurpleInk,
            Person(scene, SchoolPeople.Priya).transform, false, 0.6f);

        // What each person says (in SchoolPuzzles/Resources/SecretPlan)
        SuspectNPC aarav = Person(scene, SchoolPeople.Aarav);
        Say(Person(scene, SchoolPeople.Priya), "priya", "As class monitor, I was helping in the library at eleven o'clock. I'm always very busy!");
        Say(aarav, "aarav", "I was looking for my football near the gate. That's all! Why is everyone looking at me?");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "I took my library book back to Mrs. Sharma's desk before break. Then I played outside.");
        Say(Person(scene, SchoolPeople.Gopal), "gopal", "Somebody put a big red book in my Lost and Found box. I didn't see who - I was busy at the gate!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildBirthdayCupboardClue();
        BuildLostAndFoundClue();
        BuildGateRegisterClue();
        BuildLibraryBookClue();
        ClueObject plan = BuildSecretPlanClue();

        // "Ask again": once the plan is found, Aarav owns up - for both of them
        SayAgain(aarav, plan, "aarav_again",
            "Okay, okay... it was me AND Priya! It's Mrs. Sharma's birthday today. Shhh, don't tell her!");
    }

    // Clue 1: balloons and a "HAPPY BIRTHDAY" banner hidden in the class cupboard
    static void BuildBirthdayCupboardClue()
    {
        SchoolBuilder.OpenCupboard(70f);
        Vector3 inside = new Vector3(SchoolBuilder.CupboardSpot.x + 0.02f, F, SchoolBuilder.CupboardSpot.z);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Birthday Cupboard", null, inside, new Vector3(0.55f, 1.3f, 0.8f), new Vector3(0.12f, 0.95f, 0f));

        // Balloons squashed onto the top shelves, each with a curly string hanging down
        for (int i = 0; i < 7; i++)
        {
            Vector3 balloon = new Vector3(0.02f, 1.48f + (i % 2) * 0.13f, -0.3f + i * 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Party Balloon", balloon, new Vector3(0.17f, 0.21f, 0.17f), BalloonColors[i % BalloonColors.Length], clue, false, 0.8f);
            Shapes.Part(PrimitiveType.Cube, "Balloon String", balloon + new Vector3(0.04f, -0.2f, 0f), new Vector3(0.003f, 0.2f, 0.003f), Color.white, new Vector3(0f, 0f, 8f), clue, false);
        }

        // The banner, half unrolled over the middle shelf, so its words can be read from the room
        Shapes.Part(PrimitiveType.Cylinder, "Banner Roll", new Vector3(0.05f, 1.02f, 0.25f), new Vector3(0.09f, 0.18f, 0.09f), new Color(1f, 0.85f, 0.3f), new Vector3(90f, 0f, 0f), clue, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Banner", new Vector3(0.21f, 0.92f, -0.05f), new Vector3(0.006f, 0.17f, 0.78f), new Color(1f, 0.9f, 0.4f), clue, false, 0.2f);
        Transform words = SchoolProps.OnSurface(clue, "Banner Words", new Vector3(0.214f, 0.92f, -0.05f), Vector3.right);
        SchoolProps.Write(words, "HAPPY BIRTHDAY\nMRS. SHARMA!", Vector2.zero, 0.055f, new Color(0.85f, 0.15f, 0.3f));

        ClueBuilder.AddClue(clue.gameObject,
            "Balloons and a banner are hidden in the class cupboard. The banner says \"HAPPY BIRTHDAY MRS. SHARMA!\" Somebody is planning a surprise!",
            "The class cupboard is open a little. What is hidden inside?");
    }

    // Clue 2: the register, safe in the Lost & Found box, with a note in purple ink
    static void BuildLostAndFoundClue()
    {
        Vector3 box = new Vector3(12.25f, 0.02f, -13.35f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Register in Lost and Found", null, box, new Vector3(0.62f, 0.5f, 0.48f), new Vector3(0f, 0.22f, 0f));
        SchoolProps.ClosedBook(clue, new Vector3(0.06f, 0.29f, 0f), 0f, SchoolBuilder.RegisterRed, "ATTENDANCE"); // lying on top of the other lost things
        SchoolProps.Note(clue, new Vector3(0.08f, 0.304f, -0.02f), 8f, new Vector2(0.15f, 0.11f), "Please keep this\nsafe till 1:00!\nThank you :)", 0.016f, PurpleInk);

        ClueBuilder.AddClue(clue.gameObject,
            "Mrs. Sharma's red register is in the Lost & Found box! A note on it, in PURPLE ink, says: \"Please keep this safe till 1:00! Thank you.\"",
            "The register is somewhere safe. Where do lost things go at this school?");
    }

    // Clue 3: Gopal's register on his cabin table - Aarav came to the cabin at 11:05
    static void BuildGateRegisterClue()
    {
        Vector3 spot = SchoolBuilder.CabinTableTop + new Vector3(0.25f, 0f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Gate Register", null, spot, new Vector3(0.48f, 0.12f, 0.36f), new Vector3(0f, 0.03f, 0f));
        string[] lines =
        {
            "WATCHMAN REGISTER",
            "10:30  Milk van came",
            "11:05  Aarav came to the",
            "  cabin. Said he was",
            "  looking for his ball.",
            "  (Ball was not here!)",
            "        - Gopal",
        };
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.002f, 0f), 0f, new Color(0.45f, 0.15f, 0.12f), lines, 0.015f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "Gopal's register says: \"11:05 - Aarav came to the cabin. Said he was looking for his ball. (Ball was not here!)\" That was just after the register vanished.",
            "Gopal writes down everyone who comes to his cabin. Read his register.");
    }

    // Clue 4 (the trick): small muddy shoe prints to Mrs. Sharma's desk, and Rohan's library book there,
    // returned at 10:40 - BEFORE the register vanished at 11:00
    static void BuildLibraryBookClue()
    {
        // The muddy prints, from the classroom floor up onto the teacher's platform
        Transform prints = new GameObject("Muddy Shoe Prints").transform;
        for (int i = 0; i < 5; i++)
        {
            float x = -9.9f - i * 0.28f;
            float y = (x < -10.6f ? SchoolBuilder.DaisTop : F) + 0.004f;
            Vector3 spot = new Vector3(x, y, 6.25f + (i % 2) * 0.13f);
            Shapes.Part(PrimitiveType.Sphere, "Muddy Shoe Print", spot, new Vector3(0.17f, 0.003f, 0.08f), MudBrown, prints, false, 0.2f);
        }

        // The library book on the desk, where the register used to be, with its return slip sticking out
        Vector3 spot2 = SchoolBuilder.TeacherDeskTop + new Vector3(-0.1f, 0f, -0.35f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Library Book", null, spot2, new Vector3(0.32f, 0.12f, 0.36f), new Vector3(0f, 0.04f, 0f));
        SchoolProps.ClosedBook(clue, Vector3.zero, -90f, new Color(0.2f, 0.45f, 0.3f), "LIBRARY");
        SchoolProps.Note(clue, new Vector3(0.12f, 0.004f, 0.02f), -90f, new Vector2(0.1f, 0.07f), "RETURNED\nRohan 10:40", 0.014f, new Color(0.8f, 0.1f, 0.1f));

        ClueBuilder.AddClue(clue.gameObject,
            "Small muddy shoe prints lead to Mrs. Sharma's desk, and Rohan's library book is lying there. Its slip says: \"RETURNED - Rohan 10:40\". The register vanished at 11:00...",
            "Somebody's shoe prints lead to the teacher's desk. When were they there?");
    }

    // Clue 5: the secret plan, screwed up in the staff room bin, written in purple ink
    static ClueObject BuildSecretPlanClue()
    {
        Vector3 bin = new Vector3(12.45f, F, 9.3f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Secret Plan", null, bin, new Vector3(0.45f, 0.5f, 0.45f), new Vector3(0f, 0.22f, 0f));

        // A wastepaper basket full of screwed-up paper, with the plan smoothed out on top
        Shapes.Part(PrimitiveType.Cylinder, "Waste Basket", new Vector3(0f, 0.17f, 0f), new Vector3(0.3f, 0.17f, 0.3f), BinGrey, clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Basket Rubbish", new Vector3(0f, 0.3f, 0f), new Vector3(0.27f, 0.02f, 0.27f), new Color(0.85f, 0.85f, 0.82f), clue, false, 0.1f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Screwed-up Paper", new Vector3(-0.08f + (i % 2) * 0.16f, 0.33f, -0.06f + (i / 2) * 0.12f), Vector3.one * 0.07f, SchoolProps.Paper, clue, false, 0.1f);
        SchoolProps.Note(clue, new Vector3(0f, 0.37f, 0f), 0f, new Vector2(0.2f, 0.24f),
            "SURPRISE PLAN!\n\nP - take the register\n      at 11:00\nA - carry it to\n      the gate\nM - balloons!\n\nShhh!!", 0.016f, PurpleInk);

        return ClueBuilder.AddClue(clue.gameObject,
            "A screwed-up note in the staff room bin, in PURPLE ink: \"SURPRISE PLAN! P - take the register at 11:00. A - carry it to the gate. M - balloons! Shhh!!\"",
            "Somebody threw a note away in the staff room. Look in the bin!");
    }
}
