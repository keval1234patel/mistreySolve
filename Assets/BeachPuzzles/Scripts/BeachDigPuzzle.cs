using System.Collections.Generic;
using UnityEngine;

// Beach puzzle 12: "The Big Beach Dig" - a medium task puzzle (not a mystery): reading a map grid.
// Kiran is getting the treasure dig ready: five teams will dig in their own square of a roped-off grid on the sand
// (rows A, B, C and columns 1 to 4, like a map), and each team's flag must stand in its square. The wind blew the
// flags off Kiran's table. Kiran's list says where each flag goes ("Red: A2"): the player finds the row letter along
// the side of the grid and the column number along the front, and plants the flag there.
// The wind did it, so nobody blushes (Captain Pinto isn't in this scene): everyone just smiles at the end.
public class BeachDigPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BeachDig/";

    // ---------- The grid: 3 rows (A nearest the promenade) and 4 columns, each square 1 m ----------
    const string RowLetters = "ABC";
    const int Columns = 4;
    const float SquareSize = 1f;
    static readonly Vector3 GridCorner = new Vector3(6.0f, 0f, 1.8f);   // the south-west corner of square A1
    static readonly Color Rope = new Color(0.85f, 0.75f, 0.5f);
    static readonly Color PostWood = new Color(0.6f, 0.42f, 0.26f);
    static readonly Color SquareSand = BeachProps.SandColor * 0.94f;

    // ---------- Kiran's table, with the list ----------
    static readonly Vector3 TableSpot = new Vector3(10.8f, 0f, 3.0f);
    const float TableHeight = 0.72f;

    // Each flag: its colour, its square, where the wind blew it, and the hint
    struct Flag
    {
        public string colourName;
        public Color colour;
        public string square;     // e.g. "A2"
        public Vector3 spot;
        public string hint;
    }

    static readonly Flag[] Flags =
    {
        new Flag { colourName = "red", colour = new Color(0.95f, 0.2f, 0.2f), square = "A2", spot = new Vector3(6.6f, 0.03f, 0.9f), hint = "The red flag landed just in front of the grid. (The list says A2.)" },
        new Flag { colourName = "blue", colour = new Color(0.2f, 0.45f, 0.95f), square = "B4", spot = new Vector3(5.2f, 0.03f, 9.6f), hint = "The blue flag blew down to the water's edge. (The list says B4.)" },
        new Flag { colourName = "yellow", colour = new Color(1f, 0.85f, 0.15f), square = "C1", spot = new Vector3(-7.5f, 0.03f, 0.3f), hint = "The yellow flag is by the beach huts. (The list says C1.)" },
        new Flag { colourName = "green", colour = new Color(0.25f, 0.8f, 0.35f), square = "B2", spot = new Vector3(4.8f, 0.06f, -5.2f), hint = "The green flag blew onto the promenade, near the ice-cream van. (The list says B2.)" },
        new Flag { colourName = "purple", colour = new Color(0.65f, 0.35f, 0.9f), square = "C3", spot = new Vector3(14.2f, 0.03f, 2.0f), hint = "The purple flag is near the cricket stumps. (The list says C3.)" },
    };

    public override string Title => "The Big Beach Dig";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Flags planted";

    public override string Story =>
        "Kiran is getting the Big Beach Dig ready! Five teams will dig for buried treasure, and each team's flag must stand in " +
        "its own square of the digging grid. But a gust of wind blew the flags off Kiran's table and all over the beach!\n\n" +
        "Kiran's list (on her table, next to the grid) says which square each flag goes in, like \"A2\". Find the row letter along " +
        "the side of the grid, then the column number along the front. Click a flag to pick it up, then click its square.\n\n" +
        "Remember: the letter tells you the row, the number tells you the column!";

    public override string Question => "Can you plant every flag in its square?";

    // Not a mystery: the wind did it (and Captain Pinto isn't here), so nobody blushes: everyone just smiles
    public override string Culprit => BeachPeople.Pinto;

    public override string SolvedText =>
        "Well done! Every flag is in its square: red in A2, blue in B4, yellow in C1, green in B2 and purple in C3. The Big Beach " +
        "Dig can begin - and Kiran says you'd make a great map reader for a real treasure hunt!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Kiran, new Vector3(10.9f, 0f, 4.3f)),
        new CastSpot(BeachPeople.Meera, AtPicnic),
        new CastSpot(BeachPeople.Dad, InTheMiddleOfTheBeach),
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in BeachPuzzles/Resources/BeachDig)
        Say(Person(scene, BeachPeople.Kiran), "kiran", "Every flag has its own square on the digging grid. Find the row letter first, then the column number!");
        Say(Person(scene, BeachPeople.Meera), "meera", "It's like a map! Letters go up the side, numbers go along the front.");
        Say(Person(scene, BeachPeople.Dad), "dad", "I'm in the red team! I hope our flag ends up in the right square.");
        Say(Person(scene, BeachPeople.Joe), "joe", "The winning team gets free ice cream - so plant those flags right!");

        PutBackTask task = new GameObject("Beach Dig Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Which square does it go in? Check Kiran's list on her table!";

        // The grid: rope, letter and number posts, and a clickable spot for every square
        BuildGridRopesAndPosts();
        var squares = new Dictionary<string, PutBackOutline>();
        for (int row = 0; row < RowLetters.Length; row++)
            for (int column = 1; column <= Columns; column++)
            {
                string name = RowLetters[row] + column.ToString();
                squares[name] = BuildSquare(task, row, column, name);
            }
        var nameOfSquare = new Dictionary<PutBackOutline, string>();
        foreach (var pair in squares) nameOfSquare[pair.Value] = pair.Key;

        BuildKiransTable();

        // The flags
        var flagOf = new Dictionary<PutBackItem, Flag>();
        foreach (Flag flag in Flags)
        {
            PutBackItem item = AddFlag(scene.game, task, flag, squares[flag.square]);
            flagOf[item] = flag;
        }

        // The tip for the wrong square: read the list, then find the row and the column
        task.wrongPlaceTip = (item, square) =>
        {
            Flag flag = flagOf[item];
            return "This is square " + nameOfSquare[square] + ". Kiran's list says the " + flag.colourName + " flag goes in " + flag.square +
                ": find row " + flag.square[0] + " first, then column " + flag.square[1] + "!";
        };
    }

    // The middle of a square, on the sand
    static Vector3 SquareCentre(int row, int column) =>
        GridCorner + new Vector3((column - 0.5f) * SquareSize, 0f, (row + 0.5f) * SquareSize);

    // The rope round and across the grid, number posts along the front (south) and letter posts along the side (west)
    static void BuildGridRopesAndPosts()
    {
        Transform grid = new GameObject("Dig Grid").transform;
        float width = Columns * SquareSize, depth = RowLetters.Length * SquareSize;
        for (int c = 0; c <= Columns; c++) // the ropes running front to back
            Shapes.Part(PrimitiveType.Cube, "Grid Rope", GridCorner + new Vector3(c * SquareSize, 0.012f, depth / 2f), new Vector3(0.03f, 0.02f, depth), Rope, grid, false, 0.1f);
        for (int r = 0; r <= RowLetters.Length; r++) // the ropes running side to side
            Shapes.Part(PrimitiveType.Cube, "Grid Rope", GridCorner + new Vector3(width / 2f, 0.012f, r * SquareSize), new Vector3(width, 0.02f, 0.03f), Rope, grid, false, 0.1f);

        // A number post in front of each column, and a letter post beside each row (all facing the promenade)
        for (int c = 1; c <= Columns; c++)
            GridPost(grid, GridCorner + new Vector3((c - 0.5f) * SquareSize, 0f, -0.25f), c.ToString(), new Color(0.2f, 0.45f, 0.85f));
        for (int r = 0; r < RowLetters.Length; r++)
            GridPost(grid, GridCorner + new Vector3(-0.3f, 0f, (r + 0.5f) * SquareSize), RowLetters[r].ToString(), new Color(0.85f, 0.3f, 0.2f));
    }

    // A short wooden post with a round sign showing a letter or a number
    static void GridPost(Transform parent, Vector3 foot, string label, Color colour)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Grid Post Wood", foot + new Vector3(0f, 0.25f, 0f), new Vector3(0.05f, 0.25f, 0.05f), PostWood, parent, false, 0.2f);
        Transform sign = SchoolProps.OnSurface(parent, "Grid Sign " + label, foot + new Vector3(0f, 0.6f, -0.03f), Vector3.back);
        Shapes.Part(PrimitiveType.Cylinder, "Grid Sign Paint", new Vector3(0f, 0f, 0.005f), new Vector3(0.26f, 0.005f, 0.26f), colour, new Vector3(90f, 0f, 0f), sign, false, 0.3f);
        SchoolProps.Write(sign, label, Vector2.zero, 0.17f, Color.white);
    }

    // One square of the grid: a faint patch of sand (it glows while the player holds a flag) that takes its flag
    static PutBackOutline BuildSquare(PutBackTask task, int row, int column, string name)
    {
        Vector3 centre = SquareCentre(row, column);
        GameObject patch = Shapes.Part(PrimitiveType.Cube, "Grid Square Paint", centre + new Vector3(0f, 0.006f, 0f), new Vector3(SquareSize - 0.1f, 0.006f, SquareSize - 0.1f), SquareSand, null, false, 0.05f);

        Transform plantSpot = new GameObject("Flag Spot " + name).transform;
        plantSpot.position = centre + new Vector3(0f, 0.35f, 0f);   // the flag's pole stands in the middle of the square

        PutBackOutline place = new GameObject("Place - square " + name).AddComponent<PutBackOutline>();
        place.transform.position = centre + new Vector3(0f, 0.3f, 0f);
        place.task = task;
        place.capacity = 1;
        place.hangPoint = plantSpot;
        place.placeName = "square " + name;
        place.paint = new[] { patch.GetComponent<Renderer>() };
        place.holdingPrompt = "Plant {0} in square " + name;
        place.emptyHandsPrompt = "Square " + name;
        place.emptyHandsText = "This is square " + name + ": row " + name[0] + ", column " + name[1] + ". Which flag goes here? Check Kiran's list!";
        place.Setup(new Vector3(SquareSize - 0.05f, 0.6f, SquareSize - 0.05f), Vector3.zero);
        return place;
    }

    // Kiran's little folding table beside the grid, with her list on it (readable, and it shows the list when clicked)
    static void BuildKiransTable()
    {
        Transform table = new GameObject("Kiran's Table").transform;
        table.position = TableSpot;
        Shapes.Part(PrimitiveType.Cube, "Table Top", new Vector3(0f, TableHeight - 0.02f, 0f), new Vector3(0.7f, 0.04f, 0.5f), Color.white, table, true, 0.4f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cylinder, "Table Leg Metal", new Vector3(x * 0.3f, TableHeight / 2f, z * 0.2f), new Vector3(0.025f, TableHeight / 2f, 0.025f), new Color(0.7f, 0.72f, 0.75f), table, false, 0.7f);

        string list = "BIG BEACH DIG - FLAGS\n";
        foreach (Flag flag in Flags) list += "\n" + char.ToUpper(flag.colourName[0]) + flag.colourName.Substring(1) + ":  " + flag.square;
        Vector3 top = TableSpot + new Vector3(0f, TableHeight + 0.002f, 0f);
        Transform note = SchoolProps.FlatOn(null, "Kiran's List", top, 0f); // read from the south side
        Shapes.Part(PrimitiveType.Cube, "List Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.34f, 0.36f, 0.003f), new Color(1f, 0.98f, 0.9f), note, false, 0.1f);
        SchoolProps.Write(note, list, Vector2.zero, 0.032f, new Color(0.15f, 0.3f, 0.6f));

        ReadableSign sign = new GameObject("Kiran's List Reader").AddComponent<ReadableSign>();
        sign.transform.position = top + new Vector3(0f, 0.03f, 0f);
        sign.Setup("Read Kiran's list", list.Replace("\n\n", "   ").Replace("\n", "   "), new Vector3(0.36f, 0.08f, 0.38f), Vector3.zero);
    }

    // One team flag lying on the sand where the wind blew it; it stands up in its square when planted
    static PutBackItem AddFlag(GameManager game, PutBackTask task, Flag flag, PutBackOutline square)
    {
        GameObject holder = new GameObject("Flag - " + flag.colourName);
        holder.transform.SetPositionAndRotation(flag.spot, Quaternion.Euler(0f, flag.colourName.Length * 40f, 85f)); // lying on its side
        Shapes.Part(PrimitiveType.Cylinder, "Flag Pole Paint", Vector3.zero, new Vector3(0.025f, 0.35f, 0.025f), Color.white, holder.transform, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Flag Cloth Paint", new Vector3(0.16f, 0.24f, 0f), new Vector3(0.3f, 0.2f, 0.01f), flag.colour, holder.transform, false, 0.3f);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = "the " + flag.colourName + " flag";
        item.task = task;
        item.Setup(new Vector3(0.4f, 0.75f, 0.1f));
        square.accepts.Add(item);

        item.step = new TaskStep(item.itemName + " (" + flag.square + ")", flag.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}
