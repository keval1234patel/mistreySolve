using UnityEngine;

// Puzzle 5 (medium): someone spilled the milk in front of the fridge and walked away. Rohan did it.
// The new thinking skill is "what kind of mark is it?":
//   - the wet prints have no shoe shape: they were made by someone walking in socks
//   - Rohan's shoes are by the garden door, and his socks are wet
//   - misleading clue: Meera's cereal bowl is right there, but it is dry - she never got any milk
public class SpilledMilkPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "SpilledMilk/";

    // Colours used in this puzzle
    static readonly Color MilkColor = new Color(0.97f, 0.97f, 0.94f);       // creamy white milk
    static readonly Color WetPrintColor = new Color(0.55f, 0.58f, 0.63f);   // wet marks look darker and shiny on the tiles
    static readonly Color SockWhite = new Color(0.95f, 0.95f, 0.95f);       // Rohan's clean white socks
    static readonly Color WetSock = new Color(0.68f, 0.7f, 0.74f);          // the wet, milky bottom of his socks
    static readonly Color RohanShoeRed = new Color(0.8f, 0.15f, 0.15f);     // the same red as Rohan's shoes in KitchenBuilder
    static readonly Color CerealColor = new Color(0.95f, 0.7f, 0.25f);      // golden cereal pieces
    const float WetShine = 0.95f;  // liquid is very shiny

    // ---------- The sock-print trail ----------
    // From the milk puddle in front of the fridge, around Dad, to where Rohan is standing.
    // The trail bends at the middle point so it does not walk straight through Dad.
    static readonly Vector3[] TrailPoints =
    {
        new Vector3(-3.45f, 0f, -2.0f),  // starts at the edge of the puddle
        new Vector3(-2.8f, 0f, -0.9f),   // goes round Dad
        new Vector3(-2.75f, 0f, 1.95f),  // ends at Rohan's feet
    };
    const float StepLength = 0.4f;   // a child's step
    const float FeetApart = 0.07f;   // how far left / right of the path each foot lands
    const float FloorLift = 0.002f;  // marks sit just above the floor tiles, so they do not flicker

    // Names of the shoe parts CharacterBuilder makes for each foot (we turn Rohan's into socks)
    static readonly string[] ShoePartNames = { "Shoe", "Shoe Toe", "Laces" };
    const string ShoeSoleName = "Shoe Sole";

    public override string Title => "Who Spilled the Milk?";

    public override string Story =>
        "There is a big puddle of milk in front of the fridge, and the milk carton is lying empty on the floor! " +
        "Whoever spilled it didn't clean it up - they just walked away.\n\n" +
        "Find all 4 clues and figure out who spilled it. Look closely at the marks they left behind!";

    public override string Question => "Who spilled the milk?";

    public override string Culprit => "Rohan";

    // Two magnifying glasses: the player has to notice what kind of prints they are, and one clue is misleading
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string SolvedText =>
        "Correct! Rohan spilled the milk. He left his shoes by the garden door and walked to the fridge in his socks. " +
        "The wet sock prints led all the way back to him, and his socks were still wet!";

    // A wrong answer explains why that person is not the culprit
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Meera":
                return "Not Meera! Her cereal bowl is dry - she never got any milk. And the wet prints lead to someone else. Look again!";
            case "Dad":
                return "Not Dad! He is wearing shoes, but those prints were made by someone in socks. Look again!";
            default:
                return WrongText;
        }
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Props: the flower vase on the table, Meera's book in her hand
        KitchenBuilder.BuildFlowerVase();
        StarterProps.BuildBookInHand(scene.meera.transform, scene.meeraRightPalm);

        // Rohan took his shoes off at the door, so he is in his socks
        PutOnSocks(scene.rohan.transform);
        BuildShoesByTheDoor(new Vector3(-3.25f, 0.012f, 4.35f)); // on the door mat

        // What each suspect says, with their recorded voice (in StarterPuzzles/Resources/SpilledMilk)
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I didn't go near the fridge! I've been waiting here to go out and play.");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "I wanted milk for my cereal, but somebody finished it all!");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I only drink black coffee. I never use milk!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildMilkPuddleClue(new Vector3(-3.7f, 0f, -2.4f)); // in front of the fridge
        BuildSockPrintsClue();
        BuildCerealBowlClue(new Vector3(0.35f, KitchenBuilder.TableHeight, -0.2f)); // the misleading one, on the table
        BuildWetSocksClue(scene.rohan.transform);
    }

    // Clue 1: a big milk puddle in front of the fridge, with the empty carton lying on its side
    static void BuildMilkPuddleClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Milk Puddle", null, position,
            new Vector3(0.9f, 0.15f, 0.7f), new Vector3(0f, 0.05f, 0f));

        // The puddle, with a few splashes around its edge
        Shapes.Part(PrimitiveType.Sphere, "Milk Puddle", new Vector3(0f, FloorLift, 0f), new Vector3(0.7f, 0.004f, 0.5f), MilkColor, clue, false, WetShine);
        Vector3[] splashes = { new Vector3(0.4f, FloorLift, 0.15f), new Vector3(-0.35f, FloorLift, -0.2f), new Vector3(0.2f, FloorLift, -0.3f), new Vector3(-0.1f, FloorLift, 0.3f) };
        foreach (Vector3 splash in splashes)
            Shapes.Part(PrimitiveType.Sphere, "Milk Splash", splash, new Vector3(0.08f, 0.004f, 0.06f), MilkColor, clue, false, WetShine);

        // The empty milk carton, lying on its side in the puddle: white box, blue stripe, sloped top
        Vector3 carton = new Vector3(0.15f, 0.045f, -0.2f);
        Vector3 lying = new Vector3(0f, 30f, 90f); // tipped over onto its side
        Shapes.Part(PrimitiveType.Cube, "Milk Carton", carton, new Vector3(0.09f, 0.2f, 0.09f), Color.white, lying, clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Carton Stripe", carton, new Vector3(0.092f, 0.05f, 0.092f), new Color(0.2f, 0.45f, 0.9f), lying, clue, false, 0.3f);
        Vector3 top = carton + Quaternion.Euler(lying) * new Vector3(0f, 0.12f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Carton Top", top, new Vector3(0.09f, 0.04f, 0.06f), Color.white, lying, clue, false, 0.3f);

        ClueBuilder.AddClue(clue.gameObject,
            "A big puddle of milk is in front of the fridge, and the milk carton is lying empty on the floor. Someone spilled it and walked away!",
            "Something white is on the floor near the fridge. What happened there?");
    }

    // Clue 2: a trail of small, wet sock prints from the puddle to Rohan (no shoe shape, no heel)
    static void BuildSockPrintsClue()
    {
        Transform trail = new GameObject("Clue - Wet Sock Prints").transform;

        // Walk along each part of the trail, dropping a print every step (left foot, right foot, ...)
        int printNumber = 0;
        int totalPrints = CountPrints();
        for (int part = 0; part < TrailPoints.Length - 1; part++)
        {
            Vector3 from = TrailPoints[part];
            Vector3 to = TrailPoints[part + 1];
            Vector3 direction = (to - from).normalized;
            Vector3 toTheRight = new Vector3(direction.z, 0f, -direction.x); // 90 degrees to the right of the path
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            int steps = Mathf.FloorToInt(Vector3.Distance(from, to) / StepLength);

            for (int i = 0; i < steps; i++)
            {
                float side = (printNumber % 2 == 0) ? -1f : 1f;
                Vector3 position = from + direction * (i * StepLength) + toTheRight * (side * FeetApart);

                // The socks dry a little as they walk, so the last prints are smaller
                float dryingUp = (printNumber >= totalPrints - 3) ? 0.85f : 1f;
                BuildSockPrint(trail, position, yaw, dryingUp);
                printNumber++;
            }
        }

        ClueBuilder.AddClue(trail.gameObject,
            "Small wet prints lead away from the milk. They are soft and round, with no heel and no shoe pattern - someone was walking in their socks!",
            "Look at the wet marks on the floor. Do they look like shoes?");
    }

    // How many prints the whole trail will have (used to make the last few smaller)
    static int CountPrints()
    {
        int total = 0;
        for (int part = 0; part < TrailPoints.Length - 1; part++)
            total += Mathf.FloorToInt(Vector3.Distance(TrailPoints[part], TrailPoints[part + 1]) / StepLength);
        return total;
    }

    // One sock print: a soft oval with a rounded toe, and a clickable box around it
    static void BuildSockPrint(Transform trail, Vector3 position, float yaw, float scale)
    {
        Transform print = new GameObject("Sock Print").transform;
        print.SetParent(trail, false);
        print.localPosition = position + Vector3.up * FloorLift;
        print.localRotation = Quaternion.Euler(0f, yaw, 0f);
        print.localScale = Vector3.one * scale;

        // A child's foot in a sock: about 19 cm long, one smooth shape (shoes would show a separate heel)
        Shapes.Part(PrimitiveType.Sphere, "Sock Print", Vector3.zero, new Vector3(0.075f, 0.004f, 0.19f), WetPrintColor, print, false, WetShine);
        Shapes.Part(PrimitiveType.Sphere, "Sock Toe", new Vector3(0f, 0f, 0.075f), new Vector3(0.07f, 0.004f, 0.06f), WetPrintColor, print, false, WetShine);

        // Clickable area, a bit bigger than the print so it is easy to aim at
        BoxCollider area = print.gameObject.AddComponent<BoxCollider>();
        area.size = new Vector3(0.16f, 0.03f, 0.28f);
        area.center = new Vector3(0f, 0.015f, 0f);
    }

    // Clue 3 (misleading): Meera's cereal bowl on the table. She wanted milk, but her cereal is dry.
    static void BuildCerealBowlClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Dry Cereal", null, position,
            new Vector3(0.3f, 0.14f, 0.3f), new Vector3(0f, 0.06f, 0f));

        // A white bowl full of dry cereal pieces, with a spoon beside it
        Shapes.Part(PrimitiveType.Cylinder, "Bowl", new Vector3(0f, 0.035f, 0f), new Vector3(0.16f, 0.035f, 0.16f), Color.white, clue, false, 0.7f);
        for (int i = 0; i < 9; i++)
        {
            float angle = i * 40f;
            float distance = 0.02f + (i % 3) * 0.02f;
            Vector3 piece = Quaternion.Euler(0f, angle, 0f) * new Vector3(distance, 0f, 0f) + Vector3.up * 0.072f;
            Shapes.Part(PrimitiveType.Sphere, "Cereal", piece, new Vector3(0.025f, 0.012f, 0.025f), CerealColor, clue, false, 0.2f);
        }
        Shapes.Part(PrimitiveType.Cube, "Spoon", new Vector3(0.12f, 0.004f, 0.02f), new Vector3(0.015f, 0.006f, 0.13f), new Color(0.78f, 0.8f, 0.83f), new Vector3(0f, 20f, 0f), clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's cereal bowl is on the table, but the cereal is completely dry - there is no milk in it at all. She never got any milk!",
            "Someone wanted milk for their breakfast. Did they get any?");
    }

    // Clue 4: Rohan's white socks are wet and milky underneath
    static void BuildWetSocksClue(Transform rohan)
    {
        // Around both feet, poking out in front of his body so a click on his feet finds it
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wet Socks", rohan, new Vector3(0f, 0.06f, 0.04f),
            new Vector3(0.42f, 0.18f, 0.4f), new Vector3(0f, 0.02f, 0.04f));

        // Wet patches on the front of each sock and a small milk puddle under his toes
        Vector3 floor = new Vector3(0f, -0.06f, -0.04f); // the floor under his feet, in the clue's space
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 0.1f; // each foot is 10 cm from the middle
            Shapes.Part(PrimitiveType.Sphere, "Wet Sock Toe", floor + new Vector3(x, 0.04f, 0.13f), new Vector3(0.1f, 0.045f, 0.08f), WetSock, clue, false, 0.8f);
            Shapes.Part(PrimitiveType.Sphere, "Milk Drip", floor + new Vector3(side * 0.12f, FloorLift, 0.2f), new Vector3(0.07f, 0.004f, 0.05f), MilkColor, clue, false, WetShine);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan is not wearing shoes - only white socks, and they are wet and milky at the front! His shoes are on the mat by the door.",
            "Check everyone's feet. Is anyone not wearing shoes?");
    }

    // Turn Rohan's shoes into white socks: recolour the shoe parts, and make the soles look like the
    // wet bottom of a sock. (CharacterBuilder always makes shoes; this puzzle needs him in socks.)
    static void PutOnSocks(Transform rohan)
    {
        foreach (Renderer part in rohan.GetComponentsInChildren<Renderer>())
        {
            string partName = part.gameObject.name;
            if (System.Array.IndexOf(ShoePartNames, partName) >= 0) part.material.color = SockWhite;
            else if (partName == ShoeSoleName) part.material.color = WetSock;
        }
    }

    // Rohan's red cricket shoes, side by side on the door mat
    static void BuildShoesByTheDoor(Vector3 position)
    {
        Transform shoes = new GameObject("Rohan's Shoes").transform;
        shoes.position = position;
        shoes.rotation = Quaternion.Euler(0f, 160f, 0f); // toes pointing into the room, a little crooked

        // A kid's shoe is a smaller copy of the shoes CharacterBuilder makes (Rohan is 0.82 of adult size)
        shoes.localScale = Vector3.one * 0.82f;
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 0.09f;
            Shapes.Part(PrimitiveType.Cube, "Shoe Sole", new Vector3(x, 0.0125f, 0.03f), new Vector3(0.12f, 0.025f, 0.26f), Color.white, shoes, false, 0.3f);
            Shapes.Part(PrimitiveType.Cube, "Shoe", new Vector3(x, 0.055f, 0f), new Vector3(0.11f, 0.06f, 0.19f), RohanShoeRed, shoes, false, 0.4f);
            Shapes.Part(PrimitiveType.Sphere, "Shoe Toe", new Vector3(x, 0.05f, 0.1f), new Vector3(0.11f, 0.07f, 0.11f), RohanShoeRed, shoes, false, 0.4f);
            Shapes.Part(PrimitiveType.Cube, "Laces", new Vector3(x, 0.087f, 0.06f), new Vector3(0.05f, 0.006f, 0.07f), Color.white, shoes, false);
        }
    }
}
