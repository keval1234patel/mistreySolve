using UnityEngine;

// Garden puzzle 13: "Dad's Riddle Hunt" - a treasure hunt that is a little harder (a task puzzle, not a mystery).
// Dad hid a surprise for the children, with a trail of five riddles. The riddles don't say the place's name: the
// player works out what each one describes from what that thing DOES in the garden ("I catch the rain from the
// shed's roof..."). The notes don't glow, but each one lies right next to its landmark. The hints say the answer
// plainly, for anyone who gets stuck. Nobody did anything wrong, so nobody blushes at the end.
public class DadsRiddleHuntPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "RiddleHunt/";

    // Each riddle note: where it is, which way it lies, the riddle it shows (leading to the next stop) and its hint
    struct Clue
    {
        public string place;
        public Vector3 spot;
        public float yaw;
        public string riddle;
        public string hint;
    }

    static readonly Clue[] Clues =
    {
        new Clue { place = "the back doorstep", spot = GardenBuilder.BackDoorStep + new Vector3(0.35f, 0.12f, 0.12f), yaw = 10f,
            riddle = "Riddle 1: I have a mouth but never eat, and I give you water in the summer heat. Find me on the house wall!",
            hint = "The first riddle is on the back doorstep." },
        new Clue { place = "the garden tap", spot = new Vector3(-2.2f, 0.03f, -5.75f), yaw = 70f,
            riddle = "Riddle 2: I'm big and round and orange too - Dad's prize vegetable, growing just for you!",
            hint = "Riddle 1 means the garden TAP on the house wall. The note is on the ground below it." },
        new Clue { place = "the pumpkin patch", spot = new Vector3(5.75f, 0.06f, 7.45f), yaw = 40f,
            riddle = "Riddle 3: I wear a pointy hat, I never move at all - I guard the tulips by the fence so tall!",
            hint = "Riddle 2 means the big PUMPKIN in the corner. The note is next to it." },
        new Clue { place = "the gnome", spot = new Vector3(6.55f, 0.06f, 4.15f), yaw = 0f,
            riddle = "Riddle 4: I catch the rain that falls on the shed, and keep it for the flowers in every bed!",
            hint = "Riddle 3 means Mr. Whiskers the GNOME in the tulip bed. The note is beside him." },
        new Clue { place = "the water butt", spot = new Vector3(-3.95f, 0.93f, 8.95f), yaw = 60f,
            riddle = "Last riddle: the treasure sleeps under the bush where a kite once got stuck - by the back fence. Good luck!",
            hint = "Riddle 4 means the WATER BUTT (the rain barrel) behind the shed. The note is on its lid." },
    };

    // The treasure: under the bush by the back fence (sticking out at the front, so it can be seen)
    static readonly Vector3 TreasureSpot = GardenBuilder.KiteBush + new Vector3(0.1f, 0f, -0.6f);
    const string TreasureHint = "The last riddle means the bush by the back (north) fence, to the left of the vegetable bed. The chest is under it.";

    public override string Title => "Dad's Riddle Hunt";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Riddles solved";

    public override string Story =>
        "Dad has hidden a surprise somewhere in the garden, with a trail of riddles to lead you to it!\n\n" +
        "Each riddle describes a thing in the garden without saying its name - think about what it DOES. Go there to find " +
        "the next riddle, rolled up like a little scroll. The first riddle is on the back doorstep.\n\n" +
        "Stuck? Read the riddle again (press N for your notebook), or open the Hints.";

    public override string Question => "Can you solve Dad's riddles?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "You solved every riddle! Under the bush is Dad's surprise: a treasure chest with gold chocolate coins and a brand-new " +
        "kite for the whole family. Dad says you're the best riddle-solver in the house!";

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in GardenPuzzles/Resources/RiddleHunt)
        Say(scene.dad, "dad", "I hid a surprise somewhere in the garden! The first riddle is on the back doorstep. Good luck, detective!");
        Say(scene.raju, "raju", "Riddles, eh? Think about what each thing DOES in the garden.");
        Say(scene.meera, "meera", "If you get stuck, read the riddle again - every word is a hint!");
        Say(scene.rohan, "rohan", "I've been looking for ages! Can we look together?");

        TreasureTrail trail = new GameObject("Riddle Hunt").AddComponent<TreasureTrail>();
        trail.glowingNotes = false; // a little harder: the notes don't glow

        for (int i = 0; i < Clues.Length; i++)
        {
            TaskStep step = new TaskStep("Riddle " + (i + 1) + " (found at " + Clues[i].place + "): \"" + Clues[i].riddle + "\"", Clues[i].hint);
            scene.game.RegisterTaskStep(step);
            trail.AddStop(TrailProps.ClueNote(Clues[i].place, Clues[i].spot, Clues[i].yaw, Clues[i].riddle, step));
        }

        TaskStep treasureStep = new TaskStep("The treasure: Dad's surprise", TreasureHint);
        scene.game.RegisterTaskStep(treasureStep);
        trail.AddStop(TrailProps.TreasureChest(TreasureSpot, 0f, treasureStep, AddKite)); // its front faces the lawn (south)
    }

    // Inside the chest: a folded new kite (a red-and-yellow diamond) on top of the coins
    static void AddKite(Transform chest)
    {
        Shapes.Part(PrimitiveType.Cube, "Kite Paper", new Vector3(0f, 0.245f, 0.02f), new Vector3(0.2f, 0.006f, 0.2f), new Color(0.9f, 0.2f, 0.2f), new Vector3(0f, 45f, 0f), chest, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Kite Paper", new Vector3(0f, 0.249f, 0.02f), new Vector3(0.1f, 0.004f, 0.1f), new Color(1f, 0.85f, 0.2f), new Vector3(0f, 45f, 0f), chest, false, 0.4f);
    }
}
