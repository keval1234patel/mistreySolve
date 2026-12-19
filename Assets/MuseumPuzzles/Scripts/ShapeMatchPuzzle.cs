using System.Collections.Generic;
using UnityEngine;

// Museum puzzle 17: "Shape Match" - a medium task puzzle (not a mystery): matching shapes.
// Dr. Iyer's new display table, west of Rexy, has four outlines drawn on it: a circle, a square, a triangle and a
// star (no words, only shapes). Her four treasures are lost around the museum: a round gold coin (on the cafe
// counter), a square picture tile (on the Egypt bench), a stone arrowhead shaped like a triangle (by the meteorite)
// and a gold star badge (on the gallery bench). The player finds each one and puts it on the matching outline.
// Nobody did anything wrong, so nobody blushes: everyone just smiles at the end.
public class ShapeMatchPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "ShapeMatch/";

    enum Shape { Circle, Square, Triangle, Star }

    // One treasure: its name, its shape (and the shape's name), where it was lost, and its hint
    struct Treasure
    {
        public string name, shapeName;
        public Shape shape;
        public Vector3 spot;
        public string hint;
    }

    static readonly Treasure[] Treasures =
    {
        new Treasure { name = "the gold coin", shapeName = "round, like a circle", shape = Shape.Circle, spot = MuseumBuilder.CafeCounterTop + new Vector3(0f, 0f, -1.15f),
            hint = "The gold coin is on the cafe counter." },
        new Treasure { name = "the picture tile", shapeName = "a square", shape = Shape.Square, spot = MuseumBuilder.EgyptBench + new Vector3(0f, MuseumBuilder.BenchSeatY, 0.45f),
            hint = "The picture tile is on the bench in the Egypt corner." },
        new Treasure { name = "the stone arrowhead", shapeName = "a triangle", shape = Shape.Triangle, spot = new Vector3(4.4f, 0f, 7.7f),
            hint = "The stone arrowhead is on the floor next to the meteorite." },
        new Treasure { name = "the star badge", shapeName = "a star", shape = Shape.Star, spot = MuseumBuilder.GalleryBench + new Vector3(0f, MuseumBuilder.BenchSeatY, -0.45f),
            hint = "The star badge is on the bench in the art gallery." },
    };

    // The display table, west of Rexy, with the outlines from west to east: star, circle, triangle, square
    static readonly Vector3 TableSpot = new Vector3(-6.4f, 0f, 0.3f);
    const float TableTopY = 0.8f, OutlineGap = 0.55f;
    static readonly Shape[] OutlineOrder = { Shape.Star, Shape.Circle, Shape.Triangle, Shape.Square };
    static readonly Color OutlineInk = new Color(0.25f, 0.2f, 0.35f);
    static readonly Color Gold = MuseumBuilder.Gold;

    public override string Title => "Shape Match";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Shapes matched";

    public override string Story =>
        "Dr. Iyer made a new display table, but her four treasures are lost around the museum!\n\nThe table has 4 " +
        "outlines: a circle, a square, a triangle and a star. Find each treasure and put it on the outline with the " +
        "same shape.";

    public override string Question => "Can you match every shape?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "Perfect! The coin is a circle, the tile is a square, the arrowhead is a triangle and the badge is a star. " +
        "Dr. Iyer's display looks wonderful!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Iyer, TableSpot + new Vector3(0f, 0f, -1.2f)),
        new CastSpot(MuseumPeople.Meera, AtDinoHead),
        new CastSpot(MuseumPeople.Dad, AtCafe),
        NinaAtDesk,
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        Transform table = BuildTable();

        // What each person says (in MuseumPuzzles/Resources/ShapeMatch)
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "Welcome to my new display table! Match each treasure to the outline with the same shape.");
        Say(Person(scene, MuseumPeople.Meera), "meera", "A circle is round, like a coin. A triangle has three corners!");
        Say(Person(scene, MuseumPeople.Dad), "dad", "A square has four sides, all the same. A star has five points!");
        Say(Person(scene, MuseumPeople.Nina), "nina", "I saw something shiny on the cafe counter. And something on the Egypt bench!");

        PutBackTask task = new GameObject("Shape Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "What shape is it? Take it to the outline with the same shape, on Dr. Iyer's table.";

        Dictionary<PutBackItem, Treasure> treasureOf = new Dictionary<PutBackItem, Treasure>();
        foreach (Treasure t in Treasures)
        {
            int slot = System.Array.IndexOf(OutlineOrder, t.shape);
            PutBackOutline outline = BuildOutline(table, task, t.shape, slot);
            treasureOf[AddTreasure(scene.game, task, t, outline, slot)] = t;
        }

        // The tip for the wrong outline
        task.wrongPlaceTip = (item, place) =>
            treasureOf.TryGetValue(item, out Treasure t) ? "That's not the same shape! " + Capital(t.name) + " is " + t.shapeName + "." : "Look at the shape of the outline!";
    }

    static string Capital(string s) => char.ToUpper(s[0]) + s.Substring(1);

    // Where outline number "slot" is (its middle, on the table top)
    static Vector3 OutlineCentre(int slot) => TableSpot + new Vector3((slot - 1.5f) * OutlineGap, TableTopY, 0f);

    // The display table: a white top on four legs, with a SHAPE MATCH sign. Returns the table.
    static Transform BuildTable()
    {
        Transform table = new GameObject("Shape Table").transform;
        table.position = TableSpot;
        Shapes.Part(PrimitiveType.Cube, "Display Table", new Vector3(0f, TableTopY - 0.02f, 0f), new Vector3(2.4f, 0.04f, 0.7f), new Color(0.97f, 0.96f, 0.93f), table, true, 0.4f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(x * 1.1f, (TableTopY - 0.04f) / 2f, z * 0.28f), new Vector3(0.05f, TableTopY - 0.04f, 0.05f), MuseumBuilder.Wood, table, false, 0.3f);
        CarnivalProps.SignOnPost(table, new Vector3(0f, TableTopY, 0.3f), Vector3.back, 0.15f, new Vector2(1.0f, 0.22f), "SHAPE MATCH", new Color(0.45f, 0.22f, 0.55f), Color.white, 0.11f);
        return table;
    }

    // One outline drawn on the table (a circle, a square, a triangle or a star), on a pale plate that glows when the
    // right treasure is held near it
    static PutBackOutline BuildOutline(Transform table, PutBackTask task, Shape shape, int slot)
    {
        Vector3 centre = OutlineCentre(slot);
        GameObject plate = Shapes.Part(PrimitiveType.Cube, "Spot Paint", centre + new Vector3(0f, 0.002f, 0f), new Vector3(0.46f, 0.004f, 0.46f), new Color(0.92f, 0.9f, 0.84f), null, false, 0.3f);
        Transform surface = SchoolProps.FlatOn(null, "Outline", centre + new Vector3(0f, 0.005f, 0f), 0f);
        const float W = 0.014f;
        switch (shape)
        {
            case Shape.Circle:
                SchoolProps.Circle(surface, Vector2.zero, 0.13f, W, OutlineInk, 24);
                break;
            case Shape.Square:
                Vector2[] sq = { new Vector2(-0.13f, -0.13f), new Vector2(0.13f, -0.13f), new Vector2(0.13f, 0.13f), new Vector2(-0.13f, 0.13f) };
                for (int i = 0; i < 4; i++) SchoolProps.Line(surface, sq[i], sq[(i + 1) % 4], W, OutlineInk);
                break;
            case Shape.Triangle:
                Vector2[] tri = { new Vector2(-0.15f, -0.12f), new Vector2(0.15f, -0.12f), new Vector2(0f, 0.15f) };
                for (int i = 0; i < 3; i++) SchoolProps.Line(surface, tri[i], tri[(i + 1) % 3], W, OutlineInk);
                break;
            default:
                Vector2[] star = StarPoints(0.16f, 0.07f);
                for (int i = 0; i < star.Length; i++) SchoolProps.Line(surface, star[i], star[(i + 1) % star.Length], W, OutlineInk);
                break;
        }

        string name = shape.ToString().ToLower();
        PutBackOutline outline = new GameObject("Place - " + name).AddComponent<PutBackOutline>();
        // A flat click box on the outline, so it never stands in front of the outline next to it
        outline.transform.position = centre + new Vector3(0f, 0.04f, 0f);
        outline.task = task;
        outline.placeName = "the " + name + " outline";
        outline.paint = new[] { plate.GetComponent<Renderer>() };
        outline.holdingPrompt = "Put {0} on the " + name;
        outline.emptyHandsPrompt = "The " + name + " outline";
        outline.emptyHandsText = "An outline of a " + name + ". Which treasure has this shape?";
        outline.Setup(new Vector3(0.5f, 0.08f, 0.5f), Vector3.zero);
        return outline;
    }

    // The ten corners of a five-pointed star (outer and inner, taking turns), pointing up
    static Vector2[] StarPoints(float outer, float inner)
    {
        Vector2[] points = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float a = (90f + i * 36f) * Mathf.Deg2Rad;
            float r = i % 2 == 0 ? outer : inner;
            points[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
        }
        return points;
    }

    // One treasure, lost somewhere in the museum; it belongs on its outline
    static PutBackItem AddTreasure(GameManager game, PutBackTask task, Treasure t, PutBackOutline outline, int slot)
    {
        const float Height = 0.06f;
        GameObject holder = new GameObject("Treasure - " + t.name);
        holder.transform.SetPositionAndRotation(t.spot + new Vector3(0f, Height / 2f + 0.005f, 0f), Quaternion.identity);
        Transform h = holder.transform;
        Vector3 bottom = new Vector3(0f, -Height / 2f, 0f);
        switch (t.shape)
        {
            case Shape.Circle: // a thick gold coin with a crown stamped on it
                Shapes.Part(PrimitiveType.Cylinder, "Coin Gold", bottom + new Vector3(0f, 0.015f, 0f), new Vector3(0.24f, 0.015f, 0.24f), Gold, h, false, 0.9f);
                Shapes.Part(PrimitiveType.Cylinder, "Coin Gold", bottom + new Vector3(0f, 0.031f, 0f), new Vector3(0.12f, 0.002f, 0.12f), Gold * 0.85f, h, false, 0.9f);
                break;
            case Shape.Square: // a square tile with a blue bird painted on it
                Shapes.Part(PrimitiveType.Cube, "Picture Tile", bottom + new Vector3(0f, 0.015f, 0f), new Vector3(0.25f, 0.03f, 0.25f), new Color(0.95f, 0.9f, 0.78f), h, false, 0.6f);
                Shapes.Part(PrimitiveType.Sphere, "Tile Bird", bottom + new Vector3(0f, 0.031f, 0f), new Vector3(0.12f, 0.004f, 0.07f), new Color(0.2f, 0.45f, 0.85f), h, false, 0.6f);
                Shapes.Part(PrimitiveType.Sphere, "Tile Bird", bottom + new Vector3(0.06f, 0.032f, 0.02f), new Vector3(0.05f, 0.004f, 0.05f), new Color(0.2f, 0.45f, 0.85f), h, false, 0.6f);
                break;
            case Shape.Triangle: // a grey stone arrowhead: a flat triangle (made of two thin wedges)
                Transform tri = SchoolProps.FlatOn(h, "Arrowhead", bottom + new Vector3(0f, 0.025f, 0f), 0f);
                for (float s = 0f; s < 0.27f; s += 0.03f) // stacked strips, wide at the bottom and narrow at the top
                {
                    float width = 0.3f * (1f - s / 0.27f);
                    Shapes.Part(PrimitiveType.Cube, "Arrowhead Stone", new Vector3(0f, -0.12f + s + 0.015f, 0f), new Vector3(width, 0.03f, 0.025f), new Color(0.45f, 0.43f, 0.42f), tri, false, 0.4f);
                }
                break;
            default: // a gold star badge
                for (int i = 0; i < 5; i++)
                {
                    float a = 90f + i * 72f;
                    Vector3 dir = Quaternion.Euler(0f, -a + 90f, 0f) * Vector3.forward;
                    Shapes.Part(PrimitiveType.Cube, "Badge Gold", bottom + new Vector3(0f, 0.012f, 0f) + dir * 0.07f, new Vector3(0.06f, 0.02f, 0.14f), Gold, new Vector3(0f, -a + 90f, 0f), h, false, 0.9f);
                }
                Shapes.Part(PrimitiveType.Cylinder, "Badge Gold", bottom + new Vector3(0f, 0.012f, 0f), new Vector3(0.12f, 0.012f, 0.12f), Gold, h, false, 0.9f);
                break;
        }
        foreach (Renderer part in holder.GetComponentsInChildren<Renderer>())
            Shapes.Glow(part.gameObject, part.sharedMaterial.color * 0.12f);

        Transform target = new GameObject("Outline Spot").transform;
        target.SetPositionAndRotation(OutlineCentre(slot) + new Vector3(0f, 0.006f + Height / 2f, 0f), Quaternion.identity);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = t.name;
        item.home = outline;
        item.target = target;
        item.task = task;
        item.Setup(new Vector3(0.38f, 0.2f, 0.38f));
        outline.accepts.Add(item);

        item.step = new TaskStep(t.name + " (" + t.shape.ToString().ToLower() + ")", t.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}
