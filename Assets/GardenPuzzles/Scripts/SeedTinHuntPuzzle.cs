using UnityEngine;

// Garden puzzle 7: "Raju's Secret Seed Tin" - an easy treasure hunt (a task puzzle, not a mystery).
// Raju hid his tin of special seeds for the children to find, with a trail of four clue notes. Each note has a
// simple clue that names a place in the garden ("where birds take a bath"), and the note being looked for glows
// softly, so it is easy to spot. The last clue leads to the treasure chest in the shed.
// Nobody did anything wrong, so nobody blushes at the end: everyone smiles.
public class SeedTinHuntPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "SeedTinHunt/";

    // Each clue note: where it is, which way it lies, what it says (leading to the next stop) and its hint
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
        new Clue { place = "the patio table", spot = GardenBuilder.PatioTableTop + new Vector3(-0.15f, 0.002f, 0.1f), yaw = 20f,
            riddle = "Hello, explorer! Your first clue: go to the place where the BIRDS take a bath!",
            hint = "Clue 1 is on the patio table, near the house." },
        new Clue { place = "the bird bath", spot = new Vector3(1.97f, 0.88f, 4.4f), yaw = 90f,
            riddle = "Well done! Now find the place where you can SWING up high!",
            hint = "Clue 2 is on the bird bath, in the middle of the lawn." },
        new Clue { place = "the swing", spot = GardenBuilder.SwingCentre + new Vector3(0f, 0.47f, 0f), yaw = 0f,
            riddle = "Wheee! Next, look where the FISH swim and the frogs say hello.",
            hint = "Clue 3 is on the seat of the swing." },
        new Clue { place = "the pond", spot = new Vector3(-3.0f, 0.03f, 0.4f), yaw = 30f,
            riddle = "Splash! Last clue: the treasure is hidden where Raju keeps his TOOLS!",
            hint = "Clue 4 is on the grass at the edge of the pond, near the bench." },
    };

    // The treasure: in Raju's shed, just inside the open door
    static readonly Vector3 TreasureSpot = new Vector3(-5.6f, 0.12f, 7.15f);
    const string TreasureHint = "The treasure is in Raju's shed - its door is open!";

    public override string Title => "Raju's Secret Seed Tin";

    public override bool IsTask => true;

    public override string TaskCounterText => "Treasure hunt";

    public override string Story =>
        "Raju has hidden his tin of special seeds somewhere in the garden - and made a treasure hunt for you to find it!\n\n" +
        "His first clue is on the patio table. Each clue is a little rolled-up note that tells you where to find the next one. " +
        "The note you're looking for glows softly, so look carefully when you get to the right place.\n\n" +
        "Follow all the clues to find the treasure!";

    public override string Question => "Can you find Raju's treasure?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "You found it! Raju's secret seed tin, full of sunflower, pumpkin and strawberry seeds - and some shiny gold coins! " +
        "Raju says you can plant the first seeds yourself.";

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in GardenPuzzles/Resources/SeedTinHunt)
        Say(scene.raju, "raju", "I hid my secret seed tin for you to find! My first clue is on the patio table.");
        Say(scene.meera, "meera", "Treasure hunts are the best! The clue notes are rolled up like little scrolls.");
        Say(scene.rohan, "rohan", "I bet the treasure is somewhere muddy!");
        Say(scene.dad, "dad", "Read each clue carefully - it tells you where to go next.");

        GardenBuilder.OpenShedDoor(100f); // the treasure is in the shed

        TreasureTrail trail = new GameObject("Seed Tin Hunt").AddComponent<TreasureTrail>();
        trail.glowingNotes = true; // easy: the note being looked for glows

        for (int i = 0; i < Clues.Length; i++)
        {
            TaskStep step = new TaskStep("Clue " + (i + 1) + " (" + Clues[i].place + "): \"" + Clues[i].riddle + "\"", Clues[i].hint);
            scene.game.RegisterTaskStep(step);
            trail.AddStop(TrailProps.ClueNote(Clues[i].place, Clues[i].spot, Clues[i].yaw, Clues[i].riddle, step));
        }

        TaskStep treasureStep = new TaskStep("The treasure: Raju's seed tin", TreasureHint);
        scene.game.RegisterTaskStep(treasureStep);
        trail.AddStop(TrailProps.TreasureChest(TreasureSpot, 0f, treasureStep, AddSeedTin)); // its front faces the shed door (south)
    }

    // Inside the chest: Raju's green seed tin and a few seed packets
    static void AddSeedTin(Transform chest)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Seed Tin", new Vector3(0.08f, 0.24f, 0.03f), new Vector3(0.12f, 0.05f, 0.12f), new Color(0.2f, 0.55f, 0.3f), chest, false, 0.7f);
        Color[] packets = { new Color(1f, 0.85f, 0.2f), new Color(1f, 0.55f, 0.15f), new Color(0.9f, 0.2f, 0.3f) };
        for (int i = 0; i < packets.Length; i++)
            Shapes.Part(PrimitiveType.Cube, "Seed Packet Paper", new Vector3(-0.12f + i * 0.06f, 0.25f, 0.05f), new Vector3(0.05f, 0.07f, 0.008f), packets[i], new Vector3(-20f, i * 10f, 0f), chest, false, 0.3f);
    }
}
