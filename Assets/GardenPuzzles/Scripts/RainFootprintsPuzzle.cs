using UnityEngine;

// Garden puzzle 9 (hard): after the rain stopped at 4:00, big muddy boot prints appeared across
// Dad's new lawn. They look like a gardener's boots, but Rohan made them: he put on the big
// spare boots by the back door to fetch his kite from a bush. Five clues: the zig-zag pattern,
// Raju's dry boots (a trick), the very short steps, the muddy spare boots, and the kite where the prints end.
// "Ask again": once the kite is found, Rohan owns up.
public class RainFootprintsPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "RainFootprints/";

    // The boot prints go from near the patio to the bush by the north fence
    static readonly Vector3 TrailStart = new Vector3(-1.2f, 0f, -3.5f); // starts at the patio edge, beside Dad (not under him)
    static readonly Vector3 TrailEnd = new Vector3(-2.6f, 0f, 8.6f);
    const float StepLength = 0.32f;    // very short steps, like a child in boots that are too big
    const float StepSideways = 0.12f;  // left and right feet

    // The clickable box over one single boot print (every print shows the trail's two clues in turn)
    static readonly Vector3 PrintClickSize = new Vector3(0.3f, 0.2f, 0.4f);
    static readonly Vector3 PrintClickOffset = new Vector3(0f, 0.08f, 0f);

    // Colours used in this puzzle
    static readonly Color Mud = new Color(0.25f, 0.17f, 0.1f);
    static readonly Color BootBlack = new Color(0.1f, 0.1f, 0.1f);
    static readonly Color BootGreen = new Color(0.15f, 0.4f, 0.22f);
    static readonly Color KiteRed = new Color(0.9f, 0.15f, 0.15f);
    static readonly Color KiteYellow = new Color(1f, 0.85f, 0.15f);

    public override string Title => "Footprints After the Rain";

    public override string Story =>
        "It rained all afternoon, and the rain stopped at 4:00. Now big muddy boot prints go right across Dad's new lawn!\n\n" +
        "They look like a gardener's boots... but are they? Find all 5 clues. Some of them only make sense when you think about the times.";

    public override string Question => "Who made the boot prints?";

    public override string Culprit => "Rohan";

    // Three magnifying glasses: times, a trick clue, and prints that are not what they seem
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string SolvedText =>
        "Correct! The steps were short like a child's, the spare boots by the back door are muddy, and Rohan's kite is where the prints end. " +
        "He put on the big boots to get his kite!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Raju": return "Not Raju! His boots are dry, and he went home at 3:00 - before the rain. The prints were made after the rain stopped at 4:00.";
            case "Dad": return "Not Dad! A grown-up takes long steps, but these steps are very short. Whose kite is in the bush?";
            case "Meera": return "Not Meera! She was inside doing her homework. Whose kite is at the end of the prints?";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BuildRainPuddles();
        BuildBootPrints();

        // What each suspect says (in GardenPuzzles/Resources/RainFootprints)
        Say(scene.rohan, "rohan", "Boot prints? They're way too big for me! It must be Raju.");
        Say(scene.meera, "meera", "I was inside doing my homework while it was raining.");
        Say(scene.dad, "dad", "Raju went home at 3:00, before the rain started. I waved goodbye to him.");
        Say(scene.raju, "raju", "I went home at 3:00, before the rain. I only came back just now to collect my gloves.");

        // The 5 clues (the Hints panel lists them in this order)
        ClueObject zigZag = BuildZigZagClue();
        BuildRajusBootsClue(new Vector3(-4.12f, 0f, 7.75f));       // under the east side of the shed roof
        ClueObject shortSteps = BuildShortStepsClue();
        BuildTrailClickAreas(zigZag, shortSteps);                  // clicking any print shows clue 1, then clue 3, then 1 again...
        BuildSpareBootsClue(GardenBuilder.BackDoorStep + new Vector3(0.95f, 0.02f, 0.05f));
        ClueObject kite = BuildKiteClue();

        // "Ask again": once the kite is found, Rohan owns up
        SayAgain(scene.rohan, kite, "rohan_again",
            "Okay, it was me! My kite got stuck, and my shoes were drying, so I wore the big boots. They were SO big!");
    }

    // Puddles left by the rain, on the patio and the lawn
    static void BuildRainPuddles()
    {
        Transform puddles = new GameObject("Rain Puddles").transform;
        GardenBuilder.BuildPuddle(puddles, new Vector3(1.4f, 0.03f, -4.4f), new Vector2(0.9f, 0.6f));
        GardenBuilder.BuildPuddle(puddles, new Vector3(-2.8f, 0.03f, -5.2f), new Vector2(0.7f, 0.5f));
        GardenBuilder.BuildPuddle(puddles, new Vector3(3.2f, 0f, 1.2f), new Vector2(1.1f, 0.7f));
        GardenBuilder.BuildPuddle(puddles, new Vector3(-5.2f, 0f, 4.2f), new Vector2(1.3f, 0.8f));
        GardenBuilder.BuildPuddle(puddles, new Vector3(5.2f, 0f, -1.0f), new Vector2(0.9f, 0.6f));
    }

    // How many steps the trail has (the last step number)
    static int LastStep => Mathf.FloorToInt(Vector3.Distance(TrailStart, TrailEnd) / StepLength);

    // Where step number "index" lands, and which way the foot points
    static Vector3 StepPosition(int index, out Quaternion facing)
    {
        Vector3 along = (TrailEnd - TrailStart).normalized;
        Vector3 sideways = Vector3.Cross(Vector3.up, along);
        float side = index % 2 == 0 ? -1f : 1f;
        facing = Quaternion.LookRotation(along);
        return TrailStart + along * (index * StepLength) + sideways * (side * StepSideways);
    }

    // The whole line of big muddy boot prints, from the patio to the bush
    static void BuildBootPrints()
    {
        Transform trail = new GameObject("Boot Prints").transform;
        for (int i = 0; i <= LastStep; i++)
        {
            Vector3 spot = StepPosition(i, out Quaternion facing);
            BuildBootPrint(trail, spot, facing);
        }
    }

    // One big boot print: a muddy sole shape with a zig-zag tread pattern
    static void BuildBootPrint(Transform parent, Vector3 position, Quaternion facing)
    {
        Transform print = new GameObject("Boot Print").transform;
        print.SetParent(parent, false);
        print.localPosition = position + Vector3.up * 0.028f; // just above the grass and the paving
        print.localRotation = facing;

        Shapes.Part(PrimitiveType.Sphere, "Print Front", new Vector3(0f, 0f, 0.06f), new Vector3(0.12f, 0.004f, 0.18f), Mud, print, false, 0.35f);
        Shapes.Part(PrimitiveType.Sphere, "Print Heel", new Vector3(0f, 0f, -0.1f), new Vector3(0.1f, 0.004f, 0.1f), Mud, print, false, 0.35f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Zig-zag", new Vector3(0f, 0.002f, 0.12f - i * 0.05f), new Vector3(0.09f, 0.002f, 0.012f), Mud * 0.6f, new Vector3(0f, i % 2 == 0 ? 30f : -30f, 0f), print, false);
    }

    // The clickable boxes over the boot prints: one small box on every print, all inside one
    // "shared clue spot". The first click on any print shows the zig-zag clue, the next click
    // the short-steps clue, then the zig-zag clue again, and so on.
    static void BuildTrailClickAreas(ClueObject zigZag, ClueObject shortSteps)
    {
        Transform spot = new GameObject("Boot Prints - Click Areas").transform;
        for (int i = 0; i <= LastStep; i++)
        {
            Vector3 printSpot = StepPosition(i, out Quaternion facing);
            Transform box = ClueBuilder.MakeClueArea("Print Click Area", spot, printSpot, PrintClickSize, PrintClickOffset);
            box.localRotation = facing;
        }

        SharedClueSpot shared = spot.gameObject.AddComponent<SharedClueSpot>();
        shared.SetClues(zigZag, shortSteps); // the zig-zag clue also tells the player to look again
    }

    // A clue that lives on the boot-print trail. It has no clickable box of its own:
    // the player clicks the prints (see BuildTrailClickAreas), which show it in turn.
    static ClueObject TrailClue(string name, string text, string hint)
    {
        GameObject holder = new GameObject(name);
        return ClueBuilder.AddClue(holder, text, hint);
    }

    // Clue 1: the boot prints have a big zig-zag pattern, like a gardener's rubber boots
    static ClueObject BuildZigZagClue()
    {
        return TrailClue("Clue - Zig-zag Boot Prints",
            "Big muddy boot prints cross the lawn. They have a zig-zag pattern, just like a gardener's rubber boots.",
            "Look at the boot prints on the lawn. What pattern do they have?");
    }

    // Clue 2 (the trick): Raju's green rubber boots under the shed roof - dry and clean
    static void BuildRajusBootsClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Raju's Boots", null, position,
            new Vector3(0.4f, 0.55f, 0.5f), new Vector3(0f, 0.22f, 0f));
        clue.rotation = Quaternion.Euler(0f, 90f, 0f);
        BuildPairOfBoots(clue, BootGreen, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Raju's green rubber boots are standing under the shed roof. They are dry and clean - nobody has worn them in the rain.",
            "Where does the gardener keep his boots? Are they muddy?");
    }

    // Clue 3: the steps are very short and close together, like a child walking in boots that are too big
    static ClueObject BuildShortStepsClue()
    {
        return TrailClue("Clue - Short Steps",
            "Look at the gaps between the boot prints: the steps are very short and close together - like a child walking in boots that are much too big!",
            "Grown-ups take long steps. How long are these steps?");
    }

    // Clue 4: the big spare garden boots by the back door are covered in fresh mud
    static void BuildSpareBootsClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Spare Boots", null, position,
            new Vector3(0.45f, 0.55f, 0.5f), new Vector3(0f, 0.22f, 0f));
        BuildPairOfBoots(clue, BootBlack, true);

        ClueBuilder.AddClue(clue.gameObject,
            "The big spare garden boots by the back door are covered in fresh, wet mud. Someone wore them after the rain!",
            "Are there any other boots? Look near the house.");
    }

    // Two tall rubber boots side by side, toes pointing forward (+Z). muddy = splashed with mud.
    static void BuildPairOfBoots(Transform parent, Color color, bool muddy)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 x = new Vector3(side * 0.08f, 0f, 0f);
            Shapes.Part(PrimitiveType.Cylinder, "Boot Leg", x + new Vector3(0f, 0.22f, -0.03f), new Vector3(0.11f, 0.15f, 0.12f), color, parent, false, 0.6f);
            Shapes.Part(PrimitiveType.Cube, "Boot Foot", x + new Vector3(0f, 0.045f, 0.03f), new Vector3(0.11f, 0.09f, 0.26f), color, parent, false, 0.6f);
            Shapes.Part(PrimitiveType.Sphere, "Boot Toe", x + new Vector3(0f, 0.05f, 0.15f), new Vector3(0.11f, 0.1f, 0.1f), color, parent, false, 0.6f);
            Shapes.Part(PrimitiveType.Cube, "Boot Sole", x + new Vector3(0f, 0.01f, 0.04f), new Vector3(0.12f, 0.02f, 0.3f), color * 0.6f, parent, false, 0.3f);
            if (muddy)
                Blobs(parent, x + new Vector3(0f, 0.12f, 0.05f), new Vector3(0.12f, 0.22f, 0.28f), 9, 0.05f, Mud, 0.4f, 60 + side);
        }
    }

    // Clue 5: Rohan's red and yellow kite stuck in the bush, right where the prints end
    static ClueObject BuildKiteClue()
    {
        Vector3 bush = GardenBuilder.KiteBush;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Kite in the Bush", null, bush + new Vector3(0f, 0.95f, -0.25f),
            new Vector3(0.9f, 0.8f, 0.4f), Vector3.zero);
        clue.rotation = Quaternion.Euler(0f, 0f, 20f); // tilted, caught in the branches

        // A diamond kite in four coloured quarters (squashed cubes turned 45 degrees), with a cross stick
        for (int q = 0; q < 4; q++)
        {
            float angle = q * 90f;
            Vector3 offset = Quaternion.Euler(0f, 0f, angle) * new Vector3(0.1f, 0.1f, 0f);
            Shapes.Part(PrimitiveType.Cube, "Kite Piece", offset, new Vector3(0.2f, 0.2f, 0.01f), q % 2 == 0 ? KiteRed : KiteYellow, new Vector3(0f, 0f, 45f + angle), clue, false, 0.4f);
        }
        Shapes.Part(PrimitiveType.Cube, "Kite Stick", Vector3.zero, new Vector3(0.012f, 0.55f, 0.012f), new Color(0.5f, 0.35f, 0.2f), clue, false);
        Shapes.Part(PrimitiveType.Cube, "Kite Stick", Vector3.zero, new Vector3(0.4f, 0.012f, 0.012f), new Color(0.5f, 0.35f, 0.2f), clue, false);

        // The tail hangs down with little bows
        for (int i = 0; i < 5; i++)
        {
            Vector3 tail = new Vector3(Mathf.Sin(i * 0.9f) * 0.04f, -0.3f - i * 0.1f, -0.02f);
            Shapes.Part(PrimitiveType.Cube, "Kite Tail", tail, new Vector3(0.006f, 0.1f, 0.006f), Color.white, clue, false);
            Shapes.Part(PrimitiveType.Cube, "Tail Bow", tail + new Vector3(0f, -0.05f, 0f), new Vector3(0.06f, 0.025f, 0.01f), i % 2 == 0 ? KiteRed : KiteYellow, clue, false);
        }

        return ClueBuilder.AddClue(clue.gameObject,
            "Rohan's red and yellow kite is stuck in the bush - right where the boot prints end!",
            "Follow the boot prints all the way to the end. What is there?");
    }
}
