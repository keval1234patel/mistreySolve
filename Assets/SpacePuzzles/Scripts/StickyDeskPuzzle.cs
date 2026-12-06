using UnityEngine;

// Space puzzle 16 (medium): the control desk's buttons are all STICKY with purple juice - and Bolt keeps beeping because
// the buttons are stuck down! Mom sat at the desk to write the family's holiday plan, with a plum juice pouch, and
// knocked it over. Five clues:
//   1. sticky purple juice all over the buttons
//   2. an empty purple juice pouch on the commander's chair
//   3. Mom's holiday plan in teal ink on the desk, with a purple drip on it
//   4. a long teal thread (from Mom's teal dupatta) caught on the chair's back
//   5. the trick: Rohan's hands are sticky too - but with golden HONEY, from breakfast
public class StickyDeskPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "StickyDesk/";

    static readonly Color PlumJuice = new Color(0.5f, 0.15f, 0.5f);
    static readonly Color DupattaTeal = new Color(0.1f, 0.55f, 0.55f);
    static readonly Color Honey = new Color(0.95f, 0.7f, 0.15f);

    public override string Title => "The Sticky Control Desk";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "BEEP! BEEP! BEEP! The control desk's buttons are all STICKY with purple juice - they're stuck down, and Bolt won't stop " +
        "beeping! Commander Asha has to clean every button before the station can work properly again.\n\n" +
        "Who spilled juice on the control desk? Find all 5 clues - and be careful, one clue might trick you!";

    public override string Question => "Who spilled juice on the control desk?";

    public override string Culprit => SpacePeople.Mom;

    public override string SolvedText =>
        "Correct! Mom sat at the control desk to write the family's holiday plan - with a plum juice pouch - and knocked it over " +
        "when the hologram made her jump! She helps Commander Asha clean every single button, and Bolt finally stops beeping.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SpacePeople.Rohan: return "Not Rohan! His hands are sticky, but with golden HONEY from breakfast - the desk is sticky with PURPLE juice.";
            case SpacePeople.Asha: return "Not Commander Asha! It's her own desk - she'd never put a drink near the buttons.";
            case SpacePeople.Dad: return "Not Dad! He only drinks coffee - and the plan on the desk is written in teal ink, not his pen.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Mom, AtPods),
        new CastSpot(SpacePeople.Rohan, AtWindow),
        new CastSpot(SpacePeople.Asha, AtTelescope),
        new CastSpot(SpacePeople.Dad, AtDiningTable),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Bolt is beeping, and the control screen says so
        SpaceBuilder.RobotFace.text = "BEEP!\nBEEP!";
        SpaceBuilder.RobotFace.characterSize *= 0.7f;
        SpaceBuilder.ControlScreen.text = "BUTTONS STUCK!";
        SpaceBuilder.ControlScreen.color = new Color(1f, 0.4f, 0.3f);

        // What each person says (in SpacePuzzles/Resources/StickyDesk)
        Say(Person(scene, SpacePeople.Mom), "mom", "I've been unpacking in the sleeping pods all morning. Space holidays need a LOT of planning!");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "My hands are sticky? Oh, that's just breakfast. Honey on toast!");
        Say(Person(scene, SpacePeople.Asha), "asha", "Every button on my control desk is sticky! No drinks near the controls - that's the rule!");
        Say(Person(scene, SpacePeople.Dad), "dad", "Purple juice? I only drink coffee. Black coffee, even in space.");

        // The 5 clues (the Hints panel lists them in this order)
        BuildStickyButtonsClue();
        BuildPouchClue();
        BuildPlanClue();
        BuildThreadClue();
        BuildHoneyClue(scene);
    }

    // Clue 1: sticky purple juice all over the buttons
    static void BuildStickyButtonsClue()
    {
        Vector3 spot = SpaceBuilder.ControlDeskTop + new Vector3(-0.2f, 0.05f, -0.15f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sticky Buttons", null, spot, new Vector3(1.6f, 0.25f, 0.5f), Vector3.zero);
        SchoolProps.Blobs(clue, new Vector3(0f, 0.02f, 0f), new Vector3(1.3f, 0.005f, 0.3f), 18, 0.06f, PlumJuice, 0.9f, 601);

        ClueBuilder.AddClue(clue.gameObject,
            "Sticky PURPLE JUICE all over the control desk's buttons! It smells of plums. Somebody spilled a whole drink here.",
            "Look at the buttons on the control desk.");
    }

    // Clue 2: an empty purple juice pouch on the commander's chair
    static void BuildPouchClue()
    {
        Vector3 seat = SpaceBuilder.CaptainChair + new Vector3(0.1f, 0.545f, 0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Pouch", null, seat, new Vector3(0.45f, 0.25f, 0.45f), new Vector3(0f, 0.06f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Juice Pouch Foil", new Vector3(0f, 0.01f, 0f), new Vector3(0.09f, 0.012f, 0.14f), PlumJuice, new Vector3(0f, 30f, 0f), clue, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Straw", new Vector3(0.03f, 0.02f, -0.07f), new Vector3(0.012f, 0.04f, 0.012f), Color.white, new Vector3(90f, 30f, 0f), clue, false, 0.4f);
        Transform label = SchoolProps.FlatOn(clue, "Pouch Label", new Vector3(0f, 0.017f, 0f), 30f);
        SchoolProps.Write(label, "PLUM", Vector2.zero, 0.025f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "On the commander's chair: an EMPTY PLUM JUICE POUCH, squashed flat. Somebody was sitting right here with a drink!",
            "Look on the commander's chair, in front of the control desk.");
    }

    // Clue 3: Mom's holiday plan in teal ink, with a purple drip on it
    static void BuildPlanClue()
    {
        Vector3 spot = SpaceBuilder.ControlDeskTop + new Vector3(1.5f, 0.042f, -0.3f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Holiday Plan", null, spot, new Vector3(0.45f, 0.2f, 0.4f), new Vector3(0f, 0.05f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 0f, new Vector2(0.26f, 0.3f), "OUR SPACE HOLIDAY\n1. unpack the pods\n2. photo by window\n3. space walk 11:00\n4. call home", 0.017f, DupattaTeal);
        Shapes.Part(PrimitiveType.Cylinder, "Juice Drip", new Vector3(0.06f, 0.004f, -0.05f), new Vector3(0.05f, 0.002f, 0.045f), PlumJuice, clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "A holiday plan in TEAL ink: \"OUR SPACE HOLIDAY: 1. unpack the pods 2. photo by window...\" There's a purple juice drip right on it!",
            "Look on the control desk, near the big red lever.");
    }

    // Clue 4: a long teal thread caught on the back of the commander's chair
    static void BuildThreadClue()
    {
        Vector3 spot = SpaceBuilder.CaptainChair + new Vector3(0.2f, 1.1f, -0.29f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Teal Thread", null, spot, new Vector3(0.35f, 0.35f, 0.2f), Vector3.zero);
        Shapes.Part(PrimitiveType.Cube, "Teal Thread", new Vector3(0f, -0.05f, -0.01f), new Vector3(0.005f, 0.16f, 0.005f), DupattaTeal, new Vector3(0f, 0f, 20f), clue, false, 0.2f);

        ClueBuilder.AddClue(clue.gameObject,
            "A long TEAL thread is caught on the back of the commander's chair - like a thread from a teal scarf or dupatta.",
            "Look at the back of the commander's chair.");
    }

    // Clue 5 (the trick): Rohan's hands are sticky too - with golden honey
    static void BuildHoneyClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, SpacePeople.Rohan, "Clue - Sticky Hands", Honey, 620);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's hands are STICKY! But the sticky stuff is golden and smells of HONEY... not purple plums.",
            "Look at everyone's hands.");
    }
}
