using UnityEngine;

// Garden puzzle 8: "Meera's Hiding Places" - a treasure hunt a little harder than the easy one (a task puzzle).
// Meera hid her notes using "hiding words": UNDER the bench, BEHIND the big tree, ON TOP of the compost bin,
// INSIDE the wheelbarrow, BEHIND the shed. Every clue names the place, so it is never confusing - but the little
// word says exactly where to look, and the notes don't glow, so the player has to look under, behind and inside.
// Nobody did anything wrong, so nobody blushes at the end: everyone smiles.
public class HidingWordsHuntPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "HidingWordsHunt/";

    // The wheelbarrow this hunt puts by the vegetable bed (a note hides inside it)
    static readonly Vector3 WheelbarrowSpot = new Vector3(1.6f, 0f, 6.5f);

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the bird bath", spot = new Vector3(1.97f, 0.88f, 4.4f), yaw = 90f,
            riddle = "Hello! I'm Meera's first note. Look UNDER the bench by the pond!",
            hint = "The first note is on the bird bath, in the middle of the lawn." },
        new TrailProps.Clue { place = "under the bench", spot = new Vector3(GardenBuilder.BenchSeat.x, 0.03f, GardenBuilder.BenchSeat.z + 0.05f), yaw = 0f,
            riddle = "You found me! Now look BEHIND the big tree near the house.",
            hint = "Look on the grass under the bench by the pond." },
        new TrailProps.Clue { place = "behind the big tree", spot = new Vector3(-7.35f, 0.03f, -3.8f), yaw = 90f,
            riddle = "Clever! Next, look ON TOP of the compost bin by the fence.",
            hint = "Walk round to the far side of the big tree." },
        new TrailProps.Clue { place = "on top of the compost bin", spot = new Vector3(-7.25f, 0.61f, 5.4f), yaw = 0f,
            riddle = "Nearly there! Look INSIDE the wheelbarrow by the vegetable bed.",
            hint = "Look on top of the compost bin by the fence." },
        new TrailProps.Clue { place = "inside the wheelbarrow", spot = WheelbarrowSpot + new Vector3(0f, 0.465f, 0f), yaw = 90f,
            riddle = "Last note! The treasure is hidden BEHIND the shed. Go round the back!",
            hint = "Look inside the wheelbarrow by the vegetable bed." },
    };

    // The treasure: behind the shed, between its back wall and the fence. The way round is the shed's west side
    // (the water butt fills the gap on the other side), so the chest faces west, towards the player coming round.
    static readonly Vector3 TreasureSpot = new Vector3(-6.2f, 0f, 9.2f);
    const string TreasureHint = "Walk round the left side of the shed, by the compost bin. The treasure is behind it.";

    public override string Title => "Meera's Hiding Places";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Hiding places found";

    public override string Story =>
        "Meera hid a treasure in the garden! Her notes use hiding words: under, behind, on top and inside.\n\nRead " +
        "each note carefully. Her first note is on the bird bath.";

    public override string Question => "Can you find Meera's treasure?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "You found every hiding place! Meera's treasure was gold coins and painted pebbles.";

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in GardenPuzzles/Resources/HidingWordsHunt)
        Say(scene.meera, "meera", "I hid my notes with hiding words: UNDER, BEHIND, ON TOP, INSIDE! The first one is on the bird bath.");
        Say(scene.raju, "raju", "Behind means the far side. You have to walk round and look!");
        Say(scene.rohan, "rohan", "Under the bench? I never look there!");
        Say(scene.dad, "dad", "Read every word - the little words tell you exactly where to look.");

        GardenBuilder.BuildWheelbarrow(WheelbarrowSpot, 0f);
        TrailProps.BuildHunt(scene.game, "Hiding Places Hunt", false, Clues, "Note", TreasureSpot, 90f, "Meera's treasure", TreasureHint, AddPebbles);
    }

    // Inside the chest: Meera's painted pebbles, on top of the gold coins
    static void AddPebbles(Transform chest)
    {
        Color[] paints = { new Color(0.95f, 0.4f, 0.6f), new Color(0.35f, 0.65f, 0.95f), new Color(1f, 0.85f, 0.25f), new Color(0.45f, 0.8f, 0.4f) };
        for (int i = 0; i < paints.Length; i++)
            Shapes.Part(PrimitiveType.Sphere, "Painted Pebble Paint", new Vector3(-0.12f + i * 0.08f, 0.25f, 0.04f - (i % 2) * 0.06f), new Vector3(0.06f, 0.03f, 0.05f), paints[i], chest, false, 0.6f);
    }
}
