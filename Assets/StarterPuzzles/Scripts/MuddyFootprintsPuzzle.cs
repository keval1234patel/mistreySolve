using UnityEngine;

// Puzzle 3 (medium): someone walked muddy shoes across Mom's freshly mopped floor. Dad did it.
// What makes it harder than puzzles 1 and 2:
//   - the clues are spread around the room, not all on the culprit
//   - one clue is misleading: Rohan's grass stains make him look guilty, but grass is green, not mud
//   - the player has to think: the footprints are a grown-up's size, so it cannot be one of the kids
//   - Dad tells a lie ("I haven't been outside"), and the clues prove it
public class MuddyFootprintsPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "MuddyFootprints/";

    // Colours used in this puzzle
    static readonly Color WetMud = new Color(0.28f, 0.18f, 0.09f);       // dark brown, wet garden mud
    static readonly Color ShoeMud = new Color(0.55f, 0.37f, 0.18f);      // lighter brown mud, so it shows on Dad's black shoes
    static readonly Color TrowelSteel = new Color(0.72f, 0.74f, 0.78f);  // shiny metal blade
    static readonly Color TrowelHandle = new Color(0.2f, 0.55f, 0.25f);  // green garden-tool handle
    const float MudShine = 0.6f; // wet mud is a little shiny

    // ---------- The footprint trail ----------
    // From just inside the garden door (north wall) to the coffee machine (west counter), where Dad stands
    static readonly Vector3 TrailStart = new Vector3(-3f, 0f, 4f);
    static readonly Vector3 TrailEnd = new Vector3(-3.8f, 0f, -0.2f);
    const float StepLength = 0.55f;    // distance between one footprint and the next (a grown-up's step)
    const float FeetApart = 0.09f;     // how far left / right of the path each foot lands
    const float FloorLift = 0.002f;    // footprints sit just above the floor tiles, so they do not flicker

    public override string Title => "The Muddy Footprints";

    public override string Story =>
        "Mom just cleaned the floor. Now there are muddy footprints everywhere!\n\nFind all 4 clues. Careful: not " +
        "every clue points to the culprit!";

    public override string Question => "Who made the muddy footprints?";

    public override string Culprit => "Dad";

    // Two magnifying glasses: clues are spread out, one is misleading, and someone lies
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string SolvedText =>
        "Correct! Dad was gardening. The footprints were grown-up size, his shoes were muddy, and his trowel was by " +
        "the coffee machine.";

    // A wrong answer explains why that person is not the culprit, so the player learns from it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan":
                return "Not Rohan! His stains are green grass, not brown mud. And his shoes are clean.";
            case "Meera":
                return "Not Meera! Her shoes are clean, and the footprints are too big for her.";
            default:
                return WrongText;
        }
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Props: the flower vase on the table, Rohan's ball at his feet, Meera's book in her hand
        KitchenBuilder.BuildFlowerVase();
        KitchenBuilder.BuildCricketBall(scene.rohan.transform, new Vector3(-0.5f, 0.036f, 0.35f));
        StarterProps.BuildBookInHand(scene.meera.transform, scene.meeraRightPalm);

        // What each suspect says, with their recorded voice
        // (the .wav files are in StarterPuzzles/Resources/MuddyFootprints). Dad's line is a lie!
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I was playing cricket outside, but I wiped my shoes on the mat. Look, they're clean!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "It wasn't me! I've been reading on the sofa all morning.");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I haven't been outside all day. I was right here, making my coffee.");

        // The 4 clues (the Hints panel lists them in this order)
        BuildFootprintsClue();
        BuildGrassStainClue(scene.rohan.transform); // the misleading one
        BuildMuddyShoesClue(scene.dad.transform);
        BuildTrowelClue(new Vector3(-4.5f, 0.91f, -0.02f)); // on the counter, next to the coffee machine
    }

    // Clue 1: a trail of big, grown-up-sized muddy footprints from the garden door to the coffee machine
    static void BuildFootprintsClue()
    {
        Transform trail = new GameObject("Clue - Muddy Footprints").transform;

        // Which way the trail goes, as a direction and as a turn angle (so each print points the right way)
        Vector3 direction = (TrailEnd - TrailStart).normalized;
        Vector3 toTheRight = new Vector3(direction.z, 0f, -direction.x); // 90 degrees to the right of the path
        float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        int steps = Mathf.FloorToInt(Vector3.Distance(TrailStart, TrailEnd) / StepLength) + 1;

        for (int i = 0; i < steps; i++)
        {
            float side = (i % 2 == 0) ? -1f : 1f; // left foot, right foot, left foot...
            Vector3 position = TrailStart + direction * (i * StepLength) + toTheRight * (side * FeetApart);

            // The mud wears off the shoes as they walk, so the last prints are a little smaller
            float wornOff = (i >= steps - 3) ? 0.85f : 1f;
            BuildFootprint(trail, position, yaw, wornOff);
        }

        // Mud dropped on the door mat where the shoes came in
        Shapes.Part(PrimitiveType.Sphere, "Mud on Mat", new Vector3(-3.1f, 0.014f, 4.35f), new Vector3(0.2f, 0.006f, 0.12f), WetMud, trail, false, MudShine);
        Shapes.Part(PrimitiveType.Sphere, "Mud on Mat", new Vector3(-2.85f, 0.014f, 4.5f), new Vector3(0.12f, 0.006f, 0.1f), WetMud, trail, false, MudShine);

        ClueBuilder.AddClue(trail.gameObject,
            "Big muddy footprints go from the garden door to the coffee machine. They're grown-up size!",
            "Look at the floor. Where do the marks go?");
    }

    // One shoe print: a wide front part and a round heel, with a clickable box around it
    static void BuildFootprint(Transform trail, Vector3 position, float yaw, float scale)
    {
        Transform print = new GameObject("Footprint").transform;
        print.SetParent(trail, false);
        print.localPosition = position + Vector3.up * FloorLift;
        print.localRotation = Quaternion.Euler(0f, yaw, 0f);
        print.localScale = Vector3.one * scale;

        // A grown-up's shoe: about 29 cm from toe to heel (a child's is about 20 cm)
        Shapes.Part(PrimitiveType.Sphere, "Print Front", new Vector3(0f, 0f, 0.05f), new Vector3(0.11f, 0.004f, 0.19f), WetMud, print, false, MudShine);
        Shapes.Part(PrimitiveType.Sphere, "Print Heel", new Vector3(0f, 0f, -0.1f), new Vector3(0.09f, 0.004f, 0.09f), WetMud, print, false, MudShine);

        // Clickable area, a bit bigger than the print so it is easy to aim at
        BoxCollider area = print.gameObject.AddComponent<BoxCollider>();
        area.size = new Vector3(0.2f, 0.03f, 0.36f);
        area.center = new Vector3(0f, 0.015f, -0.02f);
    }

    // Clue 2 (misleading): green grass stains on Rohan's knees. He played outside, but this is grass, not mud.
    static void BuildGrassStainClue(Transform rohan)
    {
        // Covers both knees (the stains are added to Rohan by KitchenBuilder), poking out in front of his body
        Transform clue = ClueBuilder.MakeClueArea("Clue - Grass Stains", rohan, new Vector3(0f, 0.5f, 0.065f),
            new Vector3(0.34f, 0.14f, 0.14f), new Vector3(0f, 0f, 0.07f));

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has green grass stains on his knees. But is grass the same as mud? And look at his shoes.",
            "Look at Rohan's knees, but think carefully!");
    }

    // Clue 3: fresh brown mud all over Dad's black shoes, and some fallen off onto the floor
    static void BuildMuddyShoesClue(Transform dad)
    {
        // Around both feet, poking out in front of his body so a click on his shoes finds it
        Transform clue = ClueBuilder.MakeClueArea("Clue - Muddy Shoes", dad, new Vector3(0f, 0.06f, 0.04f),
            new Vector3(0.42f, 0.18f, 0.4f), new Vector3(0f, 0.02f, 0.04f));

        // Measured from the clue's position (just above the floor, in front of his ankles)
        Vector3 floor = new Vector3(0f, -0.06f, -0.04f); // the floor under his feet, in the clue's space
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 0.1f; // each foot is 10 cm from the middle
            // Big lumps of light brown mud over the toe and along the sole, and splashes up the sides
            Shapes.Part(PrimitiveType.Sphere, "Mud on Toe", floor + new Vector3(x, 0.08f, 0.11f), new Vector3(0.12f, 0.055f, 0.1f), ShoeMud, clue, false, MudShine);
            Shapes.Part(PrimitiveType.Sphere, "Mud Lump", floor + new Vector3(x - side * 0.02f, 0.1f, 0.05f), new Vector3(0.06f, 0.04f, 0.06f), ShoeMud, clue, false, MudShine);
            Shapes.Part(PrimitiveType.Cube, "Mud on Sole", floor + new Vector3(x, 0.015f, 0.14f), new Vector3(0.14f, 0.03f, 0.07f), ShoeMud, clue, false, MudShine);
            Shapes.Part(PrimitiveType.Sphere, "Mud Splash", floor + new Vector3(x + side * 0.058f, 0.06f, 0f), new Vector3(0.025f, 0.06f, 0.12f), ShoeMud, clue, false, MudShine);
            // Mud fallen off onto the floor in front of each shoe
            Shapes.Part(PrimitiveType.Sphere, "Mud on Floor", floor + new Vector3(side * 0.13f, 0.004f, 0.22f), new Vector3(0.12f, 0.01f, 0.09f), WetMud, clue, false, MudShine);
            Shapes.Part(PrimitiveType.Sphere, "Mud on Floor", floor + new Vector3(side * 0.05f, 0.004f, 0.27f), new Vector3(0.06f, 0.008f, 0.05f), WetMud, clue, false, MudShine);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Dad's shoes are covered in fresh mud. But he said he hasn't been outside!",
            "Check everyone's shoes.");
    }

    // Clue 4: a garden trowel covered in wet mud, lying on the counter next to the coffee machine
    static void BuildTrowelClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Muddy Trowel", null, position,
            new Vector3(0.4f, 0.12f, 0.24f), new Vector3(0.02f, 0.05f, 0f));

        // The trowel lies flat with its blade toward the wall and its green handle toward the room
        Shapes.Part(PrimitiveType.Sphere, "Trowel Blade", new Vector3(-0.07f, 0.008f, 0f), new Vector3(0.17f, 0.012f, 0.09f), TrowelSteel, clue, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Trowel Neck", new Vector3(0.03f, 0.015f, 0f), new Vector3(0.012f, 0.03f, 0.012f), TrowelSteel, new Vector3(0f, 0f, 90f), clue, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Trowel Handle", new Vector3(0.11f, 0.02f, 0f), new Vector3(0.032f, 0.06f, 0.032f), TrowelHandle, new Vector3(0f, 0f, 90f), clue, false, 0.4f);

        // Wet mud on the blade and a few lumps dropped on the counter
        Shapes.Part(PrimitiveType.Sphere, "Mud on Blade", new Vector3(-0.08f, 0.018f, 0.01f), new Vector3(0.08f, 0.02f, 0.06f), WetMud, clue, false, MudShine);
        Shapes.Part(PrimitiveType.Sphere, "Mud on Blade", new Vector3(-0.03f, 0.016f, -0.02f), new Vector3(0.05f, 0.015f, 0.04f), WetMud, clue, false, MudShine);
        Shapes.Part(PrimitiveType.Sphere, "Mud on Counter", new Vector3(-0.12f, 0.006f, 0.08f), new Vector3(0.05f, 0.012f, 0.04f), WetMud, clue, false, MudShine);
        Shapes.Part(PrimitiveType.Sphere, "Mud on Counter", new Vector3(0.03f, 0.005f, -0.08f), new Vector3(0.04f, 0.01f, 0.035f), WetMud, clue, false, MudShine);

        ClueBuilder.AddClue(clue.gameObject,
            "A muddy garden trowel is next to the coffee machine.",
            "Is there a garden tool in the kitchen?");
    }
}
