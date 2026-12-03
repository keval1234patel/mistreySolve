using UnityEngine;

// Kitchen puzzle 3: "Put It Back!" - the first puzzle that is not a mystery (a "task" puzzle, see Puzzle.IsTask).
// Rohan's cricket ball bounced off the wall and knocked down Dad's kitchen tool board. Six tools flew all over
// the kitchen. The board has each tool's outline painted on it: the player finds the tools, picks each one up
// and hangs it on the outline with the same shape. The tricky pair: the big and the small wooden spoon.
// There is no culprit to name; Rohan (who made the mess) is the "Culprit" only so that he blushes at the end.
public class PutItBackPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "PutItBack/";

    // ---------- The tool board on the west wall, next to the fridge ----------
    static readonly Vector3 BoardCentre = new Vector3(-4.86f, 1.55f, -3.7f);
    static readonly Quaternion BoardFacing = Quaternion.Euler(0f, 90f, 0f);   // its front faces into the kitchen (+X)
    static readonly Vector2 BoardSize = new Vector2(1.6f, 1.3f);
    const float BoardThickness = 0.04f;
    const float PaintDepth = BoardThickness / 2f + 0.002f;     // the outlines are painted on the board's front
    const float HangDepth = BoardThickness / 2f + 0.05f;       // the tools hang a little in front of it
    static readonly Color BoardWood = new Color(0.86f, 0.72f, 0.52f);
    static readonly Color FrameWood = new Color(0.5f, 0.32f, 0.18f);

    // Where each tool's outline is on the board (across, up), in the board's own space
    static readonly Vector2[] SlotSpots =
    {
        new Vector2(-0.52f, 0.32f), new Vector2(0f, 0.32f), new Vector2(0.52f, 0.32f),     // top row
        new Vector2(-0.52f, -0.32f), new Vector2(0f, -0.32f), new Vector2(0.52f, -0.32f),  // bottom row
    };

    // Where each tool landed in the kitchen, how it lies there (turned round, degrees), and the hint
    struct Scattered
    {
        public KitchenTool tool;
        public Vector3 position;
        public float turn;
        public string hint;
    }

    static readonly Scattered[] Tools =
    {
        new Scattered { tool = KitchenTool.FryingPan, position = new Vector3(0.35f, 0.025f, 0.6f), turn = 30f, hint = "The frying pan slid under the dining table (look from the side with no chair)." },
        new Scattered { tool = KitchenTool.RollingPin, position = new Vector3(1.15f, 0.54f, 0f), turn = 10f, hint = "The rolling pin landed on a chair by the table." },
        new Scattered { tool = KitchenTool.Ladle, position = new Vector3(-4.55f, 0.95f, 2.2f), turn = 0f, hint = "The ladle fell into the kitchen sink." },
        new Scattered { tool = KitchenTool.Whisk, position = new Vector3(-3.8f, 0.055f, -2.0f), turn = 70f, hint = "The whisk rolled next to the fridge." },
        new Scattered { tool = KitchenTool.BigSpoon, position = new Vector3(2.9f, 0.6f, 4.3f), turn = 80f, hint = "The big wooden spoon flew onto the sofa!" },
        new Scattered { tool = KitchenTool.SmallSpoon, position = new Vector3(4.0f, 0.015f, -3.95f), turn = -30f, hint = "The small wooden spoon is hiding near the plant in the corner." },
    };

    public override string Title => "Put It Back!";

    public override bool IsTask => true;

    public override string TaskCounterText => "Tools put back";

    public override string Story =>
        "CRASH! Rohan's cricket ball bounced off the wall and knocked down Dad's kitchen tool board. " +
        "The frying pan, the rolling pin, the ladle, the whisk and two wooden spoons flew all over the kitchen!\n\n" +
        "Every tool has its own shape painted on the board (next to the fridge). Find all 6 tools and hang each one " +
        "on the outline with the same shape. Click a tool to pick it up, then click its outline on the board.\n\n" +
        "Careful: the two spoons look alike - look closely at their size!";

    public override string Question => "Can you put every tool back?";

    // Not a mystery: Rohan made the mess, so he is the one who blushes when everything is tidy again
    public override string Culprit => "Rohan";

    public override string SolvedText =>
        "Well done! Every tool is back in its own place on Dad's tool board. Dad can start cooking dinner - " +
        "and Rohan promises to play cricket OUTSIDE from now on!";

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Rohan's cricket ball, still by his feet
        KitchenBuilder.BuildCricketBall(scene.rohan.transform, new Vector3(-0.5f, 0.036f, 0.35f));

        // What each person says (the .wav files are in StarterPuzzles/Resources/PutItBack)
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "Oh no, my tool board! Every tool has its own shape painted on the board. Can you put them all back for me?");
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "Sorry, Dad! It was a really good shot, though...");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "I saw the whisk roll over to the fridge! And something long landed on a chair.");

        // The task: the tool board with its painted outlines, and the tools lying around the kitchen
        PutBackTask task = new GameObject("Put It Back Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        Transform board = BuildToolBoard();
        for (int i = 0; i < Tools.Length; i++)
            AddTool(scene.game, task, board, Tools[i], SlotSpots[i]);
    }

    // The wooden tool board on the wall, with a frame and a painted title
    static Transform BuildToolBoard()
    {
        Transform board = new GameObject("Tool Board").transform;
        board.SetPositionAndRotation(BoardCentre, BoardFacing);
        Shapes.Part(PrimitiveType.Cube, "Tool Board Wood", Vector3.zero, new Vector3(BoardSize.x, BoardSize.y, BoardThickness), BoardWood, board, false, 0.2f);

        // A darker wooden frame round the edge
        float frame = 0.05f;
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Board Frame Wood", new Vector3(0f, side * (BoardSize.y - frame) / 2f, 0.005f), new Vector3(BoardSize.x, frame, BoardThickness + 0.01f), FrameWood, board, false, 0.3f);
            Shapes.Part(PrimitiveType.Cube, "Board Frame Wood", new Vector3(side * (BoardSize.x - frame) / 2f, 0f, 0.005f), new Vector3(frame, BoardSize.y, BoardThickness + 0.01f), FrameWood, board, false, 0.3f);
        }

        // The title painted across the top, readable from the kitchen
        Transform title = SchoolProps.OnSurface(board, "Board Title", new Vector3(0f, BoardSize.y / 2f + 0.12f, 0f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Board Sign Wood", new Vector3(0f, 0f, 0.002f), new Vector3(0.9f, 0.16f, 0.02f), FrameWood, title, false, 0.3f);
        SchoolProps.Write(title, "DAD'S KITCHEN TOOLS", Vector2.zero, 0.07f, new Color(1f, 0.92f, 0.7f));
        return board;
    }

    // One tool: its painted outline and peg on the board, and the real tool lying where it landed
    static void AddTool(GameManager game, PutBackTask task, Transform board, Scattered scattered, Vector2 slot)
    {
        KitchenTool tool = scattered.tool;
        Vector3 size = KitchenTools.SizeOf(tool);

        // The outline on the board (clickable), the peg it hangs on, and the point where the tool will hang
        Transform outlineSpot = new GameObject("Outline - " + KitchenTools.NameOf(tool)).transform;
        outlineSpot.SetParent(board, false);
        outlineSpot.localPosition = new Vector3(slot.x, slot.y, 0f);
        Transform paintHolder = new GameObject("Painted Outline").transform;
        paintHolder.SetParent(outlineSpot, false);
        paintHolder.localPosition = new Vector3(0f, 0f, PaintDepth);
        Renderer[] paint = KitchenTools.Build(tool, paintHolder, true);
        Shapes.Part(PrimitiveType.Cylinder, "Board Peg Wood", new Vector3(0f, size.y / 2f + 0.03f, 0.04f), new Vector3(0.025f, 0.03f, 0.025f), FrameWood, new Vector3(90f, 0f, 0f), outlineSpot, false, 0.3f);
        Transform hangPoint = new GameObject("Hang Point").transform;
        hangPoint.SetParent(outlineSpot, false);
        hangPoint.localPosition = new Vector3(0f, 0f, HangDepth);

        PutBackOutline outline = outlineSpot.gameObject.AddComponent<PutBackOutline>();
        outline.hangPoint = hangPoint;
        outline.paint = paint;
        outline.task = task;
        outline.emptyHandsPrompt = "Which tool has this shape?";
        outline.emptyHandsText = "This outline is " + KitchenTools.ShapeOf(tool) + ". Find the tool with this shape, then click here to hang it up!";
        outline.Setup(new Vector3(size.x + 0.08f, size.y + 0.08f, 0.1f), new Vector3(0f, 0f, 0.05f));

        // The real tool, lying flat where it landed (its thin side down)
        GameObject toolObject = new GameObject("Kitchen Tool - " + KitchenTools.NameOf(tool));
        toolObject.transform.SetPositionAndRotation(scattered.position, Quaternion.Euler(0f, scattered.turn, 0f) * Quaternion.Euler(-90f, 0f, 0f));
        KitchenTools.Build(tool, toolObject.transform, false);
        PutBackItem item = toolObject.AddComponent<PutBackItem>();
        item.itemName = KitchenTools.NameOf(tool);
        item.shapeHint = KitchenTools.ShapeOf(tool);
        item.length = KitchenTools.LengthOf(tool);
        item.home = outline;
        item.target = hangPoint;
        item.task = task;
        item.Setup(size + new Vector3(0.06f, 0.06f, 0.08f));
        outline.accepts.Add(item);

        // Putting this tool back is one step of the task
        item.step = new TaskStep(KitchenTools.NameOf(tool), scattered.hint);
        game.RegisterTaskStep(item.step);
    }
}
