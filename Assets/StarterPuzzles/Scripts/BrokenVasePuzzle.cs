using UnityEngine;

// Puzzle 2: Mom's blue flower vase fell off the table and broke. Rohan did it
// by playing cricket inside. The smashed vase is on the floor for everyone to see.
// The 2 clues: his wet cricket ball next to the vase, and his wet T-shirt with a flower petal on it.
public class BrokenVasePuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "BrokenVase/";

    // Colours used in this puzzle
    static readonly Color VaseBlue = new Color(0.3f, 0.45f, 0.85f);
    static readonly Color CeramicWhite = new Color(0.95f, 0.95f, 0.92f);
    static readonly Color WaterColor = new Color(0.65f, 0.8f, 0.95f);
    static readonly Color StemGreen = new Color(0.2f, 0.55f, 0.25f);
    static readonly Color PetalPink = new Color(1f, 0.4f, 0.6f);
    static readonly Color WetShirtColor = new Color(0.5f, 0.58f, 0.7f); // wet white cloth looks grey-blue and darker
    const float WetShine = 0.95f; // water is very shiny

    public override string Title => "The Broken Vase";

    public override string Story =>
        "Mom's favourite blue flower vase was on the dining table. Now it lies smashed on the floor!\n\n" +
        "Look around the kitchen, find 2 clues, and figure out who broke it.";

    public override string Question => "Who broke the vase?";

    // Still easy: only 2 clues, but one of them is on the floor instead of on the culprit
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Easy;

    public override string Culprit => "Rohan";

    public override string SolvedText =>
        "Correct! Rohan broke the vase. His wet cricket ball was next to the broken vase, and his T-shirt was wet with a flower petal stuck on it. He was playing cricket inside!";

    // Why the others didn't do it (shown after a wrong answer, so the player learns to look at the clues)
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Meera":
                return "Not Meera! She was on the sofa with her book, and she heard something BOUNCING. What bounces? Whose ball is by the vase?";
            case "Dad":
                return "Not Dad! He was making coffee with his back turned. Look at the ball next to the vase, and at who is wet!";
            default:
                return WrongText;
        }
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Meera holds her book in her raised hand (she says she was reading)
        StarterProps.BuildBookInHand(scene.meera.transform, scene.meeraRightPalm);

        // What each suspect says, with their recorded voice
        // (the .wav files are in StarterPuzzles/Resources/BrokenVase)
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I wasn't playing cricket inside! I was in the garden the whole time.");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "I was on the sofa reading my book. I heard a big crash and then something bouncing!");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I was making coffee. When I turned around, the vase was already on the floor.");

        // The broken vase on the floor (not a clue: it is what the story is about)
        BuildBrokenVase(new Vector3(-0.95f, 0f, 0.8f));

        // The 2 clues
        BuildWetBallClue(new Vector3(-1.25f, 0.036f, 1.05f)); // right next to the broken vase
        BuildWetShirtClue(scene.rohan.transform);
    }

    // The smashed vase: a broken base, blue and white pieces, spilled water and flowers
    static void BuildBrokenVase(Vector3 position)
    {
        Transform vase = new GameObject("Broken Vase").transform;
        vase.position = position;

        // Puddle of water under everything
        Shapes.Part(PrimitiveType.Sphere, "Water Puddle", new Vector3(0f, 0.002f, 0f), new Vector3(0.55f, 0.004f, 0.4f), WaterColor, vase, false, WetShine);

        // The bottom of the vase, lying on its side
        Shapes.Part(PrimitiveType.Cylinder, "Broken Vase Base", new Vector3(0.05f, 0.045f, -0.03f), new Vector3(0.09f, 0.035f, 0.09f), VaseBlue, new Vector3(80f, 30f, 0f), vase, false, 0.8f);

        // Pieces of the vase scattered around (positions and sizes worked out from the numbers)
        const int Pieces = 9;
        for (int i = 0; i < Pieces; i++)
        {
            float angle = i * 40f;
            float distance = 0.1f + (i % 3) * 0.07f;
            Vector3 pos = Quaternion.Euler(0f, angle, 0f) * new Vector3(distance, 0f, 0f) + Vector3.up * 0.006f;
            Vector3 size = new Vector3(0.03f + (i % 2) * 0.02f, 0.006f, 0.025f + (i % 3) * 0.01f);
            Color c = (i % 3 == 0) ? CeramicWhite : VaseBlue; // some pieces show the white inside
            Shapes.Part(PrimitiveType.Cube, "Vase Piece", pos, size, c, new Vector3(0f, angle * 1.7f, (i % 2) * 15f), vase, false, 0.8f);
        }

        // The three flowers that were in the vase, lying on the floor
        Color[] flowers = { PetalPink, Color.yellow, new Color(1f, 0.5f, 0.2f) };
        for (int i = 0; i < flowers.Length; i++)
        {
            float yaw = 60f + i * 50f;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Vector3 start = new Vector3(-0.15f + i * 0.08f, 0.01f, 0.1f - i * 0.05f);
            Shapes.Part(PrimitiveType.Cylinder, "Stem", start, new Vector3(0.008f, 0.08f, 0.008f), StemGreen, new Vector3(90f, yaw, 0f), vase, false);
            Shapes.Part(PrimitiveType.Sphere, "Flower", start + turn * new Vector3(0f, 0.02f, 0.09f), Vector3.one * 0.06f, flowers[i], vase, false);
        }

    }

    // Clue 1: Rohan's cricket ball, still wet, lying right next to the broken vase
    static void BuildWetBallClue(Vector3 position)
    {
        Transform ball = KitchenBuilder.BuildCricketBall(null, position);
        ball.name = "Clue - Wet Cricket Ball";

        // Bigger clickable area than the small ball, so it is easy to aim at
        BoxCollider area = ball.gameObject.AddComponent<BoxCollider>();
        area.size = Vector3.one * 0.2f;

        // A few water drops on and around the ball
        for (int i = 0; i < 4; i++)
        {
            Vector3 drop = Quaternion.Euler(0f, i * 90f + 20f, 0f) * new Vector3(0.07f + i * 0.015f, -0.034f, 0f);
            Shapes.Part(PrimitiveType.Sphere, "Water Drop", drop, new Vector3(0.03f, 0.003f, 0.025f), WaterColor, ball, false, WetShine);
        }
        Shapes.Part(PrimitiveType.Sphere, "Wet Shine", new Vector3(0.012f, 0.025f, 0.012f), new Vector3(0.02f, 0.012f, 0.02f), WaterColor, ball, false, WetShine);

        ClueBuilder.AddClue(ball.gameObject, "A cricket ball is lying next to the broken vase. It is still wet!",
            "Look on the floor near the broken vase. Can you see a ball?");
    }

    // Clue 2: Rohan's T-shirt is soaking wet on the front, with water drips and a pink petal stuck to it
    static void BuildWetShirtClue(Transform rohan)
    {
        // On his chest and tummy, measured in his own (unscaled) body space.
        // The clickable area covers the whole wet part, so it is easy to click.
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wet T-shirt", rohan, new Vector3(0f, 1.27f, 0.12f),
            new Vector3(0.26f, 0.3f, 0.08f), new Vector3(0f, -0.03f, 0.04f));

        // One big dark wet patch with smaller wet blobs around its edge (water splashes are not round)
        WetPart(clue, "Wet Patch", new Vector3(0f, 0f, 0.004f), new Vector3(0.2f, 0.19f, 0.014f), 0f);
        WetPart(clue, "Wet Patch Edge", new Vector3(-0.07f, 0.05f, 0.004f), new Vector3(0.09f, 0.08f, 0.012f), 20f);
        WetPart(clue, "Wet Patch Edge", new Vector3(0.075f, -0.04f, 0.004f), new Vector3(0.08f, 0.1f, 0.012f), -15f);

        // Water running down the shirt in three drips
        WetPart(clue, "Drip", new Vector3(-0.04f, -0.12f, 0.005f), new Vector3(0.025f, 0.08f, 0.01f), 0f);
        WetPart(clue, "Drip", new Vector3(0.02f, -0.13f, 0.005f), new Vector3(0.022f, 0.1f, 0.01f), 5f);
        WetPart(clue, "Drip", new Vector3(0.07f, -0.11f, 0.005f), new Vector3(0.02f, 0.06f, 0.01f), -5f);

        // Shiny water drops still sitting on the cloth
        Vector3[] drops = { new Vector3(-0.03f, 0.03f, 0.012f), new Vector3(0.05f, 0.06f, 0.012f), new Vector3(0.01f, -0.06f, 0.012f), new Vector3(-0.08f, -0.02f, 0.011f) };
        foreach (Vector3 drop in drops)
            Shapes.Part(PrimitiveType.Sphere, "Water Drop", drop, new Vector3(0.016f, 0.02f, 0.01f), WaterColor, clue, false, WetShine);

        // Pink flower petals from the vase, stuck to the wet cloth
        Shapes.Part(PrimitiveType.Sphere, "Petal", new Vector3(0.03f, 0.02f, 0.013f), new Vector3(0.045f, 0.03f, 0.006f), PetalPink, new Vector3(0f, 0f, 30f), clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Small Petal", new Vector3(-0.04f, -0.05f, 0.013f), new Vector3(0.025f, 0.018f, 0.005f), PetalPink, new Vector3(0f, 0f, -20f), clue, false, 0.5f);

        ClueBuilder.AddClue(clue.gameObject, "Rohan's T-shirt is all wet, and a pink flower petal is stuck on it. The water came from the vase!",
            "Look at the clothes of each person. Whose shirt is wet?");
    }

    // One piece of wet cloth: darker than the white shirt and a little shiny (tilt = turn in degrees)
    static void WetPart(Transform parent, string name, Vector3 position, Vector3 size, float tilt)
    {
        Shapes.Part(PrimitiveType.Sphere, name, position, size, WetShirtColor, new Vector3(0f, 0f, tilt), parent, false, 0.8f);
    }
}
