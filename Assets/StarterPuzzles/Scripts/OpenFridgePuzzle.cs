using UnityEngine;

// Puzzle 7 (hard): someone left the fridge open and the ice cream melted. Rohan did it.
// The new thinking skill is "check the times": the ice cream needs 30 minutes to melt and the
// clock says 3:30, so the fridge was opened at about 3:00. Dad came home at 3:15 and Meera at 3:20 -
// and Rohan's bus ticket proves he was home by 3:00, even though he says he only just got home.
public class OpenFridgePuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "OpenFridge/";

    // The time on the kitchen clock
    const int ClockHours = 3;
    const int ClockMinutes = 30;

    // Colours used in this puzzle
    static readonly Color FridgeSteel = new Color(0.78f, 0.8f, 0.83f);         // same as the fridge body
    static readonly Color FridgeInside = new Color(0.9f, 0.93f, 0.95f);        // bright white inside
    static readonly Color ShelfGrey = new Color(0.7f, 0.73f, 0.76f);
    static readonly Color StrawberryIceCream = new Color(0.98f, 0.65f, 0.75f);
    static readonly Color ChocolateIceCream = new Color(0.45f, 0.27f, 0.15f);
    static readonly Color TubBlue = new Color(0.25f, 0.5f, 0.9f);
    static readonly Color BagNavy = new Color(0.15f, 0.2f, 0.45f);
    static readonly Color TicketPaper = new Color(0.98f, 0.95f, 0.75f);
    const float MeltedShine = 0.9f; // melted ice cream is shiny

    // ---------- The fridge (built by KitchenBuilder: 0.8 m wide, 2 m tall, front face at x = -4.05) ----------
    const float FridgeFrontX = -4.05f;
    const float FridgeHingeZ = -2.9f;      // the door swings open from this side
    const float FridgeDoorWidth = 0.8f;
    const float FridgeDoorOpenAngle = 100f; // how far the door is swung open (degrees)
    // The parts of the fridge that are on its door, so they swing open with it
    static readonly string[] DoorPartNames = { "Door Gap", "Top Handle", "Bottom Handle", "Magnet", "Drawing" };

    public override string Title => "The Open Fridge";

    public override string Story =>
        "Someone left the fridge open, and the ice cream melted!\n\nFind all 4 clues. Work out when it happened, then " +
        "you'll know who did it!";

    public override string Question => "Who left the fridge open?";

    public override string Culprit => "Rohan";

    // Three magnifying glasses: the player has to compare several times with what people say
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string SolvedText =>
        "Correct! The ice cream takes 30 minutes to melt, and it's 3:30 now. So the fridge was opened at 3:00. Only " +
        "Rohan was home then!";

    // A wrong answer explains why that person is not the culprit
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Dad":
                return "Not Dad! The fridge was opened at about 3:00. Dad came home at 3:15.";
            case "Meera":
                return "Not Meera! She came home at 3:20. Who was home at 3:00?";
            default:
                return WrongText;
        }
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        KitchenBuilder.BuildFlowerVase();
        KitchenBuilder.SetClockTime(ClockHours, ClockMinutes);

        // What each suspect says (in StarterPuzzles/Resources/OpenFridge). Rohan's first line is a lie.
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I only got home 5 minutes ago! It wasn't me.");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "I was at my friend's house until 3:20.");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I came home from work at 3:15. The fridge was already open!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildOpenFridgeClue(new Vector3(-3.6f, 0f, -2.4f)); // the puddle in front of the fridge
        BuildClockClue();
        ClueObject ticket = BuildBusTicketClue(new Vector3(-1.15f, 0.5f, 0.05f)); // in Rohan's bag on a dining chair
        BuildIceCreamBowlClue(new Vector3(-4.55f, 0.91f, 2.15f));                // misleading, in the sink

        // "Ask again": once the bus ticket is found, Rohan owns up
        scene.rohan.AddSecondLine(ticket, "Okay, okay... I came home on the 2:45 bus. I only wanted ONE ice cream, honest!",
            StarterProps.LoadVoice(VoiceFolder + "rohan_again"));
    }

    // Clue 1: the fridge door swung wide open and a puddle of melted ice cream with its tub on the floor
    static void BuildOpenFridgeClue(Vector3 puddlePosition)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Open Fridge", null, puddlePosition,
            new Vector3(0.9f, 0.15f, 0.7f), new Vector3(0f, 0.05f, 0f));

        OpenFridgeDoor(clue);

        // The melted ice cream: a pink puddle with a chocolate swirl, and the tub lying on its side
        Shapes.Part(PrimitiveType.Sphere, "Melted Ice Cream", new Vector3(0f, 0.002f, 0f), new Vector3(0.7f, 0.004f, 0.5f), StrawberryIceCream, clue, false, MeltedShine);
        Shapes.Part(PrimitiveType.Sphere, "Chocolate Swirl", new Vector3(-0.1f, 0.003f, 0.05f), new Vector3(0.3f, 0.004f, 0.18f), ChocolateIceCream, new Vector3(0f, 30f, 0f), clue, false, MeltedShine);
        Shapes.Part(PrimitiveType.Cylinder, "Ice Cream Tub", new Vector3(0.18f, 0.06f, -0.15f), new Vector3(0.14f, 0.07f, 0.14f), TubBlue, new Vector3(0f, 40f, 90f), clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Tub Lid", new Vector3(0.35f, 0.006f, 0.15f), new Vector3(0.15f, 0.006f, 0.15f), Color.white, clue, false, 0.5f);

        ClueBuilder.AddClue(clue.gameObject,
            "The fridge is wide open and the ice cream has melted. That takes about 30 minutes.",
            "How long does ice cream take to melt?");
    }

    // Swing the fridge door open: a new door slab plus the handles, magnets and drawing that were on
    // the front of the fridge all turn together around the hinge. The open front shows the inside.
    static void OpenFridgeDoor(Transform clue)
    {
        Transform fridge = KitchenBuilder.FridgeRoot;
        Vector3 hinge = new Vector3(FridgeFrontX, 0f, FridgeHingeZ);

        // A turning point at the hinge; everything on the door is attached to it
        Transform door = new GameObject("Fridge Door (open)").transform;
        door.SetParent(clue, true);
        door.position = hinge;

        // The door itself, closed position first. It sits just behind the handles and magnets, so once
        // it swings open they are on its outside face.
        Shapes.Part(PrimitiveType.Cube, "Fridge Door", new Vector3(-0.02f, 1f, FridgeDoorWidth / 2f), new Vector3(0.04f, 1.96f, FridgeDoorWidth), FridgeSteel, door, true, 0.6f);

        // Move the fridge's door decorations onto the door (keeping where they are in the room)
        foreach (Transform part in fridge.GetComponentsInChildren<Transform>())
        {
            if (System.Array.IndexOf(DoorPartNames, part.name) >= 0) part.SetParent(door, true);
        }

        // Swing it open: turning around the up axis moves the far edge of the door out into the room
        door.rotation = Quaternion.Euler(0f, FridgeDoorOpenAngle, 0f);

        // The inside of the fridge, now showing: bright walls, shelves and a few things on them
        Vector3 inside = new Vector3(FridgeFrontX + 0.005f, 1f, -2.5f);
        Shapes.Part(PrimitiveType.Cube, "Fridge Inside", inside, new Vector3(0.01f, 1.9f, 0.74f), FridgeInside, fridge, false, 0.6f);
        GameObject light = Shapes.Part(PrimitiveType.Cube, "Fridge Light", inside + new Vector3(0.006f, 0.85f, 0f), new Vector3(0.005f, 0.04f, 0.2f), Color.white, fridge, false);
        Shapes.Glow(light, new Color(0.9f, 0.9f, 0.8f));
        for (int i = 0; i < 3; i++)
        {
            float shelfY = 0.55f + i * 0.45f;
            Shapes.Part(PrimitiveType.Cube, "Shelf", new Vector3(FridgeFrontX + 0.03f, shelfY, -2.5f), new Vector3(0.05f, 0.015f, 0.74f), ShelfGrey, fridge, false, 0.6f);
        }
        Shapes.Part(PrimitiveType.Cube, "Juice", new Vector3(FridgeFrontX + 0.04f, 1.13f, -2.7f), new Vector3(0.06f, 0.16f, 0.07f), new Color(1f, 0.6f, 0.1f), fridge, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Apples", new Vector3(FridgeFrontX + 0.05f, 0.62f, -2.35f), new Vector3(0.08f, 0.07f, 0.08f), Color.red, fridge, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Empty Space", new Vector3(FridgeFrontX + 0.011f, 1.55f, -2.45f), new Vector3(0.002f, 0.12f, 0.18f), new Color(0.75f, 0.85f, 0.95f), fridge, false); // frosty gap where the ice cream was
    }

    // Clue 2: the kitchen clock (on the north wall) says 3:30
    static void BuildClockClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Kitchen Clock", null, new Vector3(0f, 2.2f, 4.85f),
            new Vector3(0.55f, 0.55f, 0.08f), Vector3.zero);

        ClueBuilder.AddClue(clue.gameObject,
            "The kitchen clock says 3:30.",
            "What time is it now? Look at the walls.");
    }

    // Clue 3: Rohan's school bag on a dining chair, with today's bus ticket sticking out of it
    static ClueObject BuildBusTicketClue(Vector3 seat)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - School Bag", null, seat,
            new Vector3(0.3f, 0.4f, 0.4f), new Vector3(0f, 0.15f, 0f));

        // The bag, its front pocket and strap, and the ticket poking out of the top
        Shapes.Part(PrimitiveType.Cube, "School Bag", new Vector3(0f, 0.14f, 0f), new Vector3(0.16f, 0.26f, 0.3f), BagNavy, clue, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Bag Pocket", new Vector3(0.085f, 0.09f, 0f), new Vector3(0.02f, 0.11f, 0.2f), BagNavy * 0.8f, clue, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Bag Strap", new Vector3(-0.05f, 0.29f, 0f), new Vector3(0.02f, 0.04f, 0.2f), Color.black, clue, false);
        // The bus ticket, big and standing up out of the bag, with "BUS 2:45" printed on both sides
        Transform ticket = new GameObject("Bus Ticket").transform;
        ticket.SetParent(clue, false);
        ticket.localPosition = new Vector3(0.02f, 0.32f, 0.05f);
        ticket.localRotation = Quaternion.Euler(0f, 0f, -12f);
        Shapes.Part(PrimitiveType.Cube, "Bus Ticket Paper", Vector3.zero, new Vector3(0.003f, 0.09f, 0.12f), TicketPaper, ticket, false);
        for (int side = -1; side <= 1; side += 2)
        {
            Transform face = SchoolProps.OnSurface(ticket, "Bus Ticket Writing", new Vector3(side * 0.0016f, 0f, 0f), side * Vector3.right);
            SchoolProps.Write(face, "BUS", new Vector2(0f, 0.022f), 0.024f, new Color(0.15f, 0.25f, 0.6f));
            SchoolProps.Write(face, "2:45", new Vector2(0f, -0.014f), 0.036f, new Color(0.8f, 0.1f, 0.1f));
        }

        return ClueBuilder.AddClue(clue.gameObject,
            "Rohan's bus ticket says 2:45. That bus gets home at 3:00!",
            "Look for something with a time on it.");
    }

    // Clue 4 (misleading): Meera's ice cream bowl in the sink - but it is clean and dry, from yesterday
    static void BuildIceCreamBowlClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Ice Cream Bowl", null, position,
            new Vector3(0.25f, 0.12f, 0.25f), new Vector3(0f, 0.04f, 0f));

        Shapes.Part(PrimitiveType.Cylinder, "Bowl", new Vector3(0f, 0.03f, 0f), new Vector3(0.14f, 0.03f, 0.14f), Color.white, clue, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Bowl Rim", new Vector3(0f, 0.061f, 0f), new Vector3(0.142f, 0.004f, 0.142f), new Color(0.95f, 0.45f, 0.6f), clue, false, 0.8f); // Meera's pink bowl
        Shapes.Part(PrimitiveType.Cube, "Spoon", new Vector3(0.03f, 0.065f, 0f), new Vector3(0.015f, 0.006f, 0.12f), new Color(0.78f, 0.8f, 0.83f), new Vector3(0f, 25f, 0f), clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's ice cream bowl is in the sink. It's clean and dry, from yesterday.",
            "Was the ice cream bowl used today?");
    }
}
