using UnityEngine;

// Kitchen puzzle 10: "Rohan's Riddle Trail" - a treasure hunt a little harder than the easy one (a task puzzle).
// Rohan made a riddle trail for his sister. The riddles describe kitchen things without naming them ("I have hands
// but I can't clap" = the clock), and say where the next note is ("on the floor right below me"). The notes don't
// glow, but the riddles are friendly and the hints give the answers plainly. Nobody blushes at the end.
public class RiddleTrailPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "RiddleTrail/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the chair at the table", spot = new Vector3(0f, 0.5f, -0.85f), yaw = 0f,
            riddle = "Riddle 1: I have hands but I can't clap, and a face but I can't smile. Look on the floor right below me!",
            hint = "The first riddle is on the seat of the chair at the dining table (the one nearest you)." },
        new TrailProps.Clue { place = "below the clock", spot = new Vector3(0f, 0f, 4.55f), yaw = 0f,
            riddle = "Riddle 2: I'm full of stories, but I can't say a word. I stand by the window - look on my very top!",
            hint = "Riddle 1 means the CLOCK on the wall by the garden door. The note is on the floor under it." },
        new TrailProps.Clue { place = "the top of the bookshelf", spot = new Vector3(4.65f, 1.83f, 1.8f), yaw = 90f,
            riddle = "Riddle 3: I'm cold inside and covered in magnets. Look on the floor at my feet!",
            hint = "Riddle 2 means the BOOKSHELF by the window. The note is on its top." },
        new TrailProps.Clue { place = "the fridge", spot = new Vector3(-3.85f, 0f, -2.6f), yaw = 90f,
            riddle = "Riddle 4: I get hot but I'm not the sun, and pots sit on my four round circles!",
            hint = "Riddle 3 means the FRIDGE. The note is on the floor in front of it." },
        new TrailProps.Clue { place = "the stove", spot = new Vector3(-4.62f, 0.915f, 0.72f), yaw = 90f,
            riddle = "Last riddle: the treasure is where tired feet rest - the softest seat in the house. But look UNDERNEATH it!",
            hint = "Riddle 4 means the STOVE. The note is next to the red pot." },
    };

    // The treasure: under the front of the sofa (half sticking out, so it can be seen)
    static readonly Vector3 TreasureSpot = new Vector3(3.3f, 0f, 4.05f);
    const string TreasureHint = "The last riddle means the SOFA. The treasure chest is underneath it, at the front.";

    public override string Title => "Rohan's Riddle Trail";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Riddles solved";

    public override string Story =>
        "Rohan has made a riddle trail through the kitchen, with a treasure at the end!\n\n" +
        "Each riddle describes something in the kitchen without saying its name - think about what it DOES. Then go there " +
        "to find the next riddle, rolled up like a little scroll. The first riddle is on the chair at the dining table.\n\n" +
        "Stuck? Read the riddle again (press N for your notebook), or open the Hints.";

    public override string Question => "Can you solve Rohan's riddles?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "You solved every riddle! Under the sofa is Rohan's treasure: his shiny cricket medal and a big bag of sweets to share. " +
        "Rohan says nobody has ever solved his riddles so fast!";

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (the .wav files are in StarterPuzzles/Resources/RiddleTrail)
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I made a riddle trail for you! The first riddle is on the chair at the table. No peeking!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "Rohan's riddles are tricky. Think about what each thing DOES!");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "If you get stuck, your notebook keeps every riddle you've found.");

        TrailProps.BuildHunt(scene.game, "Riddle Trail", false, Clues, "Riddle", TreasureSpot, 0f, "Rohan's treasure", TreasureHint, AddMedal);
    }

    // Inside the chest: Rohan's gold cricket medal on a ribbon, and a bag of sweets
    static void AddMedal(Transform chest)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Medal Gold", new Vector3(-0.08f, 0.25f, 0.02f), new Vector3(0.07f, 0.005f, 0.07f), new Color(1f, 0.8f, 0.25f), chest, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Medal Ribbon", new Vector3(-0.08f, 0.247f, 0.08f), new Vector3(0.03f, 0.004f, 0.1f), new Color(0.2f, 0.4f, 0.85f), chest, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Sweets Bag Paper", new Vector3(0.1f, 0.27f, 0.02f), new Vector3(0.12f, 0.07f, 0.1f), new Color(0.9f, 0.4f, 0.75f), chest, false, 0.6f);
    }
}
