using UnityEngine;

// Kitchen puzzle 4: "Dad's Snack Hunt" - an easy treasure hunt (a task puzzle, not a mystery).
// Dad hid a snack treasure in the kitchen with a trail of clue notes. Every clue names a place in simple words
// ("where Dad makes his coffee"), and the note being looked for glows softly. The kitchen is small, so it's a short,
// friendly hunt - a good first treasure hunt. Nobody did anything wrong, so nobody blushes at the end.
public class SnackHuntPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "SnackHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the dining table", spot = new Vector3(0.3f, KitchenBuilder.TableHeight + 0.006f, 0.1f), yaw = 20f,
            riddle = "Clue 1: Go to the machine where Dad makes his COFFEE every morning!",
            hint = "The first clue is on the dining table, in the middle of the kitchen." },
        new TrailProps.Clue { place = "the coffee machine", spot = new Vector3(-4.62f, 1.31f, -0.4f), yaw = 0f,
            riddle = "Clue 2: Now look on the soft SOFA where Meera reads her books!",
            hint = "Clue 2 is on top of the coffee machine, on the kitchen counter." },
        new TrailProps.Clue { place = "the sofa", spot = new Vector3(2.9f, 0.58f, 4.3f), yaw = 90f,
            riddle = "Clue 3: Next, find the BOWL full of apples and oranges!",
            hint = "Clue 3 is on the sofa seat, in the living corner." },
        new TrailProps.Clue { place = "the fruit bowl", spot = new Vector3(-4.33f, 0.91f, 2.75f), yaw = 90f,
            riddle = "Last clue: the treasure is by the DOOR that goes out to the garden!",
            hint = "Clue 4 is on the counter, right in front of the fruit bowl." },
    };

    // The treasure: on the door mat by the garden door (facing into the kitchen)
    static readonly Vector3 TreasureSpot = new Vector3(-3.0f, 0.012f, 4.2f);
    const string TreasureHint = "The treasure is on the door mat, by the door to the garden.";

    public override string Title => "Dad's Snack Hunt";

    public override bool IsTask => true;

    public override string TaskCounterText => "Treasure hunt";

    public override string Story =>
        "Dad has hidden a snack treasure somewhere in the kitchen - and made a treasure hunt to find it!\n\n" +
        "His first clue is on the dining table. Each clue is a little rolled-up note that tells you where to find the next one. " +
        "The note you're looking for glows softly.\n\n" +
        "Follow all the clues to find the treasure!";

    public override string Question => "Can you find Dad's snack treasure?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "You found it! Dad's snack treasure: crunchy crisps, juice boxes and shiny gold chocolate coins - enough for everyone! " +
        "Rohan and Meera say you're the best treasure hunter in the family.";

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (the .wav files are in StarterPuzzles/Resources/SnackHunt)
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I hid a snack treasure in the kitchen! The first clue is on the dining table.");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "The note you're looking for glows a little. Look carefully!");
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I hope the treasure is chocolate!");

        TrailProps.BuildHunt(scene.game, "Snack Hunt", true, Clues, "Clue", TreasureSpot, 0f, "Dad's snacks", TreasureHint, AddSnacks);
    }

    // Inside the chest: a bag of crisps and two juice boxes, on top of the gold coins
    static void AddSnacks(Transform chest)
    {
        Shapes.Part(PrimitiveType.Cube, "Crisps Packet Paper", new Vector3(-0.1f, 0.27f, 0.02f), new Vector3(0.12f, 0.05f, 0.16f), new Color(0.95f, 0.3f, 0.2f), new Vector3(0f, 15f, 0f), chest, false, 0.6f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Juice Box Paper", new Vector3(0.08f + i * 0.07f, 0.28f, 0.03f), new Vector3(0.05f, 0.08f, 0.035f), i == 0 ? new Color(1f, 0.6f, 0.15f) : new Color(0.4f, 0.75f, 0.3f), chest, false, 0.4f);
    }
}
