using UnityEngine;

// Party puzzle 5 (easy): Mr. Verma's puppy from next door ran into the party!
// Priya arrived late, after everyone else (after 5:30), and forgot to shut the gate.
// Three clues: the front gate left open, muddy paw prints on Priya's present, and her "Sorry I'm late!" card.
public class PuppyPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "Puppy/";

    static readonly Color Mud = new Color(0.35f, 0.24f, 0.15f);

    public override string Title => "Who Let the Puppy In?";

    public override string Story =>
        "Woof! Mr. Verma's puppy from next door has run into the party and is chasing balloons round the living room!\n\n" +
        "Somebody left the front gate open. Who was it? Find all 3 clues.";

    public override string Question => "Who left the gate open?";

    public override string Culprit => PartyPeople.Priya;

    public override string SolvedText =>
        "Correct! Priya came late, at 5:45 - after Mom had shut the gate at 5:30. She forgot to close it behind her, " +
        "and the puppy followed her in, jumping up at her present!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Aarav: return "Not Aarav! He came at 5:00, and Mom shut the gate after everyone had arrived.";
            case PartyPeople.Rohan: return "Not Rohan! He lives here - he was inside playing all the time.";
            case PartyPeople.Mom: return "Not Mom! She shut the gate at 5:30 when all the guests had arrived. Who came later?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Priya, ByTheCake),
        new CastSpot(PartyPeople.Aarav, ByTheTv),
        new CastSpot(PartyPeople.Rohan, BehindTheChairs),
        new CastSpot(PartyPeople.Mom, DiningByWindow),
    };

    // The player starts in the front garden, looking at the house (the open gate is behind them)
    public override Vector3 PlayerStart => PartyBuilder.GardenStart;
    public override float PlayerFacing => 0f;

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        PartyBuilder.OpenGate(75f);

        // The puppy, playing among the musical chairs, and its muddy paw prints from the front door
        PartyProps.Puppy(null, new Vector3(-1.4f, F, 3.0f), -120f);
        Transform prints = new GameObject("Puppy Paw Prints").transform;
        PartyProps.PawPrints(prints, new Vector3(PartyBuilder.FrontDoorX, F, 0.4f), new Vector3(-1.7f, F, 2.8f), 9, Mud);
        PartyProps.PawPrints(prints, new Vector3(PartyBuilder.FrontDoorX + 0.1f, F, -2.0f), new Vector3(PartyBuilder.FrontDoorX, F, -0.2f), 5, Mud);
        PartyProps.PawPrints(prints, new Vector3(PartyBuilder.GateX + 0.2f, 0.02f, PartyBuilder.GardenFrontZ + 0.4f), new Vector3(PartyBuilder.GateX + 0.1f, 0.02f, -2.9f), 12, Mud); // along the garden path
        MakePawPrintsClickable(prints);

        // What each person says (in PartyPuzzles/Resources/Puppy)
        Say(Person(scene, PartyPeople.Priya), "priya", "I came in through the front gate, like everyone else. I'm sure I closed it... I think.");
        Say(Person(scene, PartyPeople.Aarav), "aarav", "A puppy! Can we keep it? Please, please, please?");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "It's Mr. Verma's puppy from next door. It loves cake!");
        Say(Person(scene, PartyPeople.Mom), "mom", "Everyone was here by 5:30, so I shut the gate. I'm sure of it!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildOpenGateClue();
        BuildMuddyPresentClue();
        BuildLateCardClue();
    }

    // The puppy's paw prints are not a clue (they show where the puppy went, not who let it in), but a child will
    // still click them - so every print along all three trails says something friendly when clicked.
    static void MakePawPrintsClickable(Transform prints)
    {
        Vector3 door = new Vector3(PartyBuilder.FrontDoorX, F, 0.4f);
        ReadableSign sign = prints.gameObject.AddComponent<ReadableSign>();
        sign.Setup("Look at the paw prints",
            "Muddy PAW PRINTS! The puppy ran in from the garden, through the front gate and the front door, all the way to the party. " +
            "They show where the puppy went - but who let it in?",
            new Vector3(0.6f, 0.2f, 0.6f), door + new Vector3(0f, 0.1f, 0f));
        ClueBuilder.CoverTrail(prints, new[] { door, new Vector3(-1.7f, F, 2.8f) }, 0.6f);                                             // inside the house
        ClueBuilder.CoverTrail(prints, new[] { new Vector3(PartyBuilder.FrontDoorX + 0.1f, F, -2.0f), new Vector3(PartyBuilder.FrontDoorX, F, -0.2f) }, 0.6f); // up to the door
        ClueBuilder.CoverTrail(prints, new[] { new Vector3(PartyBuilder.GateX + 0.2f, 0.02f, PartyBuilder.GardenFrontZ + 0.4f), new Vector3(PartyBuilder.GateX + 0.1f, 0.02f, -2.9f) }, 0.6f); // along the garden path
    }

    // Clue 1: the front gate, standing wide open
    static void BuildOpenGateClue()
    {
        Vector3 gate = new Vector3(PartyBuilder.GateX, 0f, PartyBuilder.GardenFrontZ + 0.5f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Open Gate", null, gate, new Vector3(1.8f, 1.3f, 1.4f), new Vector3(0f, 0.6f, 0f));

        ClueBuilder.AddClue(clue.gameObject,
            "The front gate is wide open - and there are small muddy paw prints going from the gate to the house!",
            "How did the puppy get in? Look at the front gate.");
    }

    // Clue 2: Priya's present on the porch bench, covered in muddy paw prints, with her name tag
    static void BuildMuddyPresentClue()
    {
        Vector3 seat = PartyBuilder.PorchBenchSeat + new Vector3(0f, 0.005f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Muddy Present", null, seat, new Vector3(0.5f, 0.4f, 0.45f), new Vector3(0f, 0.15f, 0f));
        Transform present = PartyProps.Present(clue, Vector3.zero, new Vector3(0.26f, 0.2f, 0.26f), new Color(0.6f, 0.4f, 0.85f), Color.white, 10f);
        PartyProps.PawPrints(present, new Vector3(-0.08f, 0.2f, -0.08f), new Vector3(0.08f, 0.2f, 0.08f), 3, Mud);
        PartyProps.GiftTag(clue, new Vector3(0.18f, 0.003f, -0.08f), 0f, "To Meera\nFrom Priya");

        ClueBuilder.AddClue(clue.gameObject,
            "A present on the porch bench is covered in muddy paw prints, as if a puppy jumped up at it. The tag says \"From Priya\".",
            "Which present did the puppy jump on? Look outside, on the porch.");
    }

    // Clue 3: Priya's card on the presents table: "Sorry I'm late!" with the time she came
    static void BuildLateCardClue()
    {
        Vector3 spot = PartyBuilder.PresentsTableTop + new Vector3(-0.27f, 0.002f, 0.5f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Late Card", null, spot, new Vector3(0.25f, 0.12f, 0.3f), new Vector3(0f, 0.04f, 0f));
        SchoolProps.Note(clue, Vector3.zero, -90f, new Vector2(0.16f, 0.12f), "Happy Birthday\nMeera!\nSorry I'm late -\nthe bus was slow!\nLove, Priya  5:45", 0.012f, new Color(0.45f, 0.2f, 0.7f));

        ClueBuilder.AddClue(clue.gameObject,
            "A card on the presents table says: \"Happy Birthday Meera! Sorry I'm late - the bus was slow! Love, Priya, 5:45\".",
            "Did anybody come late, after the gate was shut? Look at the cards with the presents.");
    }
}
