using UnityEngine;

// Kitchen puzzle 5: "Meera's Kitchen Hiding Spots" - the medium treasure hunt (a task puzzle, not a mystery).
// Meera hid her notes with "hiding words": UNDER the table, NEXT TO the plant, ON TOP of the fridge, INSIDE the fruit
// bowl. Every note names the place, so it's never confusing, but the little word says exactly where to look - and the
// notes don't glow. Nobody did anything wrong, so nobody blushes at the end.
public class KitchenHidingHuntPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "KitchenHidingHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the rug", spot = new Vector3(3.3f, 0.014f, 3.0f), yaw = 0f,
            riddle = "Note 1: Look UNDER the dining table!",
            hint = "The first note is on the rug in the living corner, in front of the sofa." },
        new TrailProps.Clue { place = "under the dining table", spot = new Vector3(0.2f, 0f, 0.25f), yaw = 30f,
            riddle = "Note 2: Now look NEXT TO the big plant in the corner!",
            hint = "Look on the floor under the table." },
        new TrailProps.Clue { place = "next to the plant", spot = new Vector3(4.0f, 0f, -4.0f), yaw = 45f,
            riddle = "Note 3: Next, look ON TOP of the fridge!",
            hint = "Look on the floor next to the big plant's pot." },
        // At the very front edge: the fridge is taller than the player, so further back its own edge hides the note
        // from close by, and it could be seen from across the room but never clicked
        new TrailProps.Clue { place = "on top of the fridge", spot = new Vector3(-4.06f, 2.0f, -2.5f), yaw = 90f,
            riddle = "Note 4: Look INSIDE the fruit bowl!",
            hint = "Step back and look up at the top of the fridge!" },
        new TrailProps.Clue { place = "inside the fruit bowl", spot = new Vector3(-4.55f, 1.0f, 2.75f), yaw = 90f,
            riddle = "Last note: the treasure is NEXT TO the party balloons in the corner!",
            hint = "Look among the apples and oranges on the counter." },
    };

    // The treasure: by the balloons in the south-west corner (facing into the kitchen)
    static readonly Vector3 TreasureSpot = new Vector3(-3.7f, 0f, -3.7f);
    const string TreasureHint = "The treasure is next to the balloons, in the corner behind where you started.";

    public override string Title => "Meera's Kitchen Hiding Spots";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Hiding spots found";

    public override string Story =>
        "Meera hid a treasure in the kitchen! Her notes use hiding words: under, next to, on top and inside.\n\nRead " +
        "each note carefully. Her first note is on the rug by the sofa.";

    public override string Question => "Can you find Meera's treasure?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "You found every hiding spot! Meera's treasure was gold coins and sparkly hair clips.";

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (the .wav files are in StarterPuzzles/Resources/KitchenHidingHunt)
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "I hid my notes with hiding words: UNDER, NEXT TO, ON TOP, INSIDE! The first one is on the rug.");
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "On top of the fridge? Meera must have used a chair!");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "Read every word - the little words tell you exactly where to look.");

        TrailProps.BuildHunt(scene.game, "Kitchen Hiding Hunt", false, Clues, "Note", TreasureSpot, 180f, "Meera's treasure", TreasureHint, AddHairClips);
    }

    // Inside the chest: Meera's sparkly hair clips
    static void AddHairClips(Transform chest)
    {
        Color[] colours = { new Color(1f, 0.4f, 0.7f), new Color(0.6f, 0.4f, 0.95f), new Color(0.3f, 0.75f, 1f) };
        for (int i = 0; i < colours.Length; i++)
        {
            GameObject clip = Shapes.Part(PrimitiveType.Cube, "Hair Clip Paint", new Vector3(-0.1f + i * 0.1f, 0.25f, 0.03f), new Vector3(0.07f, 0.012f, 0.025f), colours[i], new Vector3(0f, i * 25f, 0f), chest, false, 0.9f);
            Shapes.Glow(clip, colours[i] * 0.3f);
        }
    }
}
