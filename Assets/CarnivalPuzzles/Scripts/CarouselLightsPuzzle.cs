using System.Collections.Generic;
using UnityEngine;

// Carnival puzzle 12: "Light Up the Carousel!" - a medium task puzzle (not a mystery): complete the patterns.
// The fireworks shook some bulbs out of the big light board in front of the carousel. The board has two rows of
// coloured bulbs, each following its own repeating pattern (top: red, yellow, blue... ; bottom: red, red, green...),
// with dark gaps where bulbs are missing. Spare bulbs lie around the fair: the player works out which colour belongs in
// each gap from the bulbs around it. Every gap takes any bulb of the right colour. When the board is complete, the
// carousel starts turning again. Nobody did anything wrong (the fireworks did it), so nobody blushes.
public class CarouselLightsPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarouselLights/";

    // ---------- The light board in front of the carousel, facing the walkway ----------
    static readonly Vector3 BoardCentre = new Vector3(-4.75f, 1.9f, 8.5f);
    static readonly Vector2 BoardSize = new Vector2(2.95f, 1.0f);
    const int BulbsPerRow = 12;
    const float BulbGap = 0.22f;
    static readonly float[] RowHeights = { 0.12f, -0.26f };   // top row, bottom row (from the board's middle)
    const float BulbSize = 0.1f;
    static readonly Color BoardColour = new Color(0.25f, 0.06f, 0.12f);
    static readonly Color Gold = new Color(1f, 0.82f, 0.3f);
    static readonly Color SocketGrey = new Color(0.25f, 0.25f, 0.27f);

    // ---------- The colours and the two patterns ----------
    enum BulbColour { Red, Yellow, Blue, Green }
    static readonly Color[] Colours = { new Color(1f, 0.15f, 0.15f), new Color(1f, 0.85f, 0.15f), new Color(0.2f, 0.45f, 1f), new Color(0.2f, 0.9f, 0.3f) };
    static readonly string[] ColourWords = { "red", "yellow", "blue", "green" };
    static readonly BulbColour[][] Patterns =
    {
        new[] { BulbColour.Red, BulbColour.Yellow, BulbColour.Blue },   // top row: red, yellow, blue, red, yellow, blue...
        new[] { BulbColour.Red, BulbColour.Red, BulbColour.Green },     // bottom row: red, red, green, red, red, green...
    };
    static readonly string[] PatternWords = { "red, yellow, blue, red, yellow, blue", "red, red, green, red, red, green" };

    // The gaps (row, position in the row): three in each row
    static readonly Vector2Int[] Gaps = { new Vector2Int(0, 1), new Vector2Int(0, 5), new Vector2Int(0, 9), new Vector2Int(1, 2), new Vector2Int(1, 4), new Vector2Int(1, 10) };

    // The colour a spot on the board should be
    static BulbColour ColourAt(int row, int index) => Patterns[row][index % Patterns[row].Length];

    // The spare bulbs: their colour, where they rolled to, and the hint (one bulb for each gap)
    struct Spare
    {
        public BulbColour colour;
        public string hint;
    }

    static readonly Spare[] Spares =
    {
        new Spare { colour = BulbColour.Yellow, hint = "A yellow bulb landed on the prize stand counter." },
        new Spare { colour = BulbColour.Blue, hint = "A blue bulb is on the ring toss counter." },
        new Spare { colour = BulbColour.Red, hint = "A red bulb rolled onto the stool by Bubbles' tent." },
        new Spare { colour = BulbColour.Green, hint = "A green bulb is on Auntie Rosa's counter." },
        new Spare { colour = BulbColour.Red, hint = "A red bulb is on the ground beside Bubbles' balloon cart." },
        new Spare { colour = BulbColour.Red, hint = "A red bulb landed on the Lost & Found counter." },
    };

    public override string Title => "Light Up the Carousel!";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Bulbs fixed";

    public override string Story =>
        "BANG! The fireworks shook some bulbs right out of the big light board in front of the carousel, and now the carousel " +
        "won't start. Bubbles found spare bulbs all around the fair... but which colour goes in which gap?\n\n" +
        "Each row of lights follows its own pattern. Look at the bulbs on both sides of a gap to work out its colour. " +
        "Click a spare bulb to pick it up, then click the gap where it belongs.\n\n" +
        "Careful: the two rows have DIFFERENT patterns!";

    public override string Question => "Can you light up the carousel?";

    // Nobody did anything wrong (the fireworks did it, and Mom isn't in this scene), so nobody blushes: everyone smiles
    public override string Culprit => CarnivalPeople.Mom;

    public override string SolvedText =>
        "Well done! Both patterns are complete, the board is shining, and the carousel is turning again with all its lights " +
        "chasing round. Rohan is first in the queue - and Bubbles honks his horn for you!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Bubbles, OnCrossPathWest),
        new CastSpot(CarnivalPeople.Rohan, AtTheCrossroads),
        new CastSpot(CarnivalPeople.Dadi, new Vector3(-3.2f, 0f, 12.0f)),
        new CastSpot(CarnivalPeople.Singh, AtFerrisWheel),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in CarnivalPuzzles/Resources/CarouselLights)
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "Red, yellow, blue... red, yellow, blue! Can you see the pattern?");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "Can we ride the carousel when it's fixed?");
        Say(Person(scene, CarnivalPeople.Dadi), "dadi", "Ooh, look carefully at the colours on both sides of each gap, beta.");
        Say(Person(scene, CarnivalPeople.Singh), "singh", "The fireworks shook the bulbs right out of the carousel's light board! The carousel won't start without them.");

        CarnivalBuilder.Motion.carouselRunning = false; // it waits for its lights

        PutBackTask task = new GameObject("Carousel Lights Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Which gap needs this colour? Look at the patterns on the light board by the carousel!";

        // The light board, with its gaps
        Transform board = BuildBoard();
        var gapPlaces = new List<PutBackOutline>();
        var gapRow = new Dictionary<PutBackOutline, int>();
        foreach (Vector2Int gap in Gaps)
        {
            PutBackOutline place = BuildGap(task, board, gap.x, gap.y);
            gapPlaces.Add(place);
            gapRow[place] = gap.x;
        }

        // The spare bulbs; each one fits every gap of its colour
        Vector3[] spots =
        {
            CarnivalBuilder.PrizeStand.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.PrizeStand, 0.5f)),
            CarnivalBuilder.RingToss.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.RingToss, 0.9f)),
            CarnivalBuilder.TentStool + new Vector3(0f, 0.58f, 0f),
            CarnivalBuilder.RosasStall.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.RosasStall, 0.6f)),
            CarnivalBuilder.CartSpot + new Vector3(0.6f, 0f, 0.6f),
            CarnivalBuilder.LostAndFound.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.LostAndFound, 0.5f)),
        };
        int placed = 0;
        for (int i = 0; i < Spares.Length; i++)
        {
            PutBackItem bulb = AddSpareBulb(scene.game, task, Spares[i], spots[i], i);
            for (int g = 0; g < Gaps.Length; g++)
                if (ColourAt(Gaps[g].x, Gaps[g].y) == Spares[i].colour) gapPlaces[g].accepts.Add(bulb);
            System.Action lightUp = bulb.landed; // the bulb's own "light up" (see AddSpareBulb)
            bulb.landed = () =>
            {
                lightUp?.Invoke();
                if (++placed == Spares.Length) CarnivalBuilder.Motion.carouselRunning = true; // the board is complete: off it goes!
            };
        }

        // The tip for the wrong gap: read the pattern again (without giving the answer away)
        task.wrongPlaceTip = (bulb, gap) =>
            "Hmm, a " + bulb.itemName.Substring(4) + " doesn't fit there. That row goes " + PatternWords[gapRow[gap]] +
            "... Look at the bulbs on both sides of the gap: which colour comes next?";
    }

    // ================= The light board =================

    // A dark red board on two gold posts, with a title and two rows of glowing bulbs (except where they are missing)
    static Transform BuildBoard()
    {
        // The posts
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Board Post Paint", new Vector3(BoardCentre.x, BoardCentre.y / 2f, BoardCentre.z + side * (BoardSize.x / 2f - 0.1f)), new Vector3(0.08f, BoardCentre.y / 2f, 0.08f), Gold, null, false, 0.7f);

        // The board, facing the walkway (east)
        Transform board = SchoolProps.OnSurface(null, "Carousel Light Board", BoardCentre, Vector3.right);
        Shapes.Part(PrimitiveType.Cube, "Light Board Paint", new Vector3(0f, 0f, 0.03f), new Vector3(BoardSize.x, BoardSize.y, 0.06f), BoardColour, board, false, 0.4f);
        SchoolProps.Write(board, "CAROUSEL", new Vector2(0f, 0.38f), 0.14f, Gold);

        // The rows of bulbs (the gaps get their sockets in BuildGap)
        for (int row = 0; row < RowHeights.Length; row++)
            for (int i = 0; i < BulbsPerRow; i++)
            {
                if (IsGap(row, i)) continue;
                Color colour = Colours[(int)ColourAt(row, i)];
                GameObject bulb = Shapes.Part(PrimitiveType.Sphere, "Board Bulb Glow", BulbSpot(row, i), Vector3.one * BulbSize, colour, board, false, 0.9f);
                Shapes.Glow(bulb, colour * 0.9f);
            }
        return board;
    }

    static bool IsGap(int row, int index) => System.Array.Exists(Gaps, g => g.x == row && g.y == index);

    // Where a bulb sits on the board (in the board's own space; -Z is towards the viewer)
    static Vector3 BulbSpot(int row, int index) => new Vector3(-(BulbsPerRow - 1) * BulbGap / 2f + index * BulbGap, RowHeights[row], -0.03f);

    // One gap: an empty grey socket (it glows while the player holds a bulb), where a bulb of the right colour fits
    static PutBackOutline BuildGap(PutBackTask task, Transform board, int row, int index)
    {
        Vector3 spot = BulbSpot(row, index);
        GameObject socket = Shapes.Part(PrimitiveType.Cylinder, "Bulb Socket Paint", spot + new Vector3(0f, 0f, 0.01f), new Vector3(0.07f, 0.02f, 0.07f), SocketGrey, new Vector3(90f, 0f, 0f), board, false, 0.6f);

        Transform hang = new GameObject("Bulb Spot").transform;
        hang.SetParent(board, false);
        hang.localPosition = spot;

        PutBackOutline place = new GameObject("Gap - row " + (row + 1) + ", bulb " + (index + 1)).AddComponent<PutBackOutline>();
        place.transform.SetParent(board, false);
        place.transform.localPosition = spot;
        place.task = task;
        place.capacity = 1;
        place.hangPoint = hang;
        place.placeName = "the gap in the " + (row == 0 ? "top" : "bottom") + " row";
        place.paint = new[] { socket.GetComponent<Renderer>() };
        place.holdingPrompt = "Screw {0} in here";
        place.emptyHandsPrompt = "A missing bulb";
        place.emptyHandsText = "A bulb is missing here. This row goes " + PatternWords[row] + "... which colour should it be? Find a spare bulb of that colour!";
        place.Setup(new Vector3(BulbGap - 0.02f, 0.3f, 0.2f), Vector3.zero);
        return place;
    }

    // ================= Spare bulbs =================

    // One spare bulb (a coloured glass ball on a silver screw base) where it rolled to
    static PutBackItem AddSpareBulb(GameManager game, PutBackTask task, Spare spare, Vector3 spot, int number)
    {
        Color colour = Colours[(int)spare.colour];
        GameObject holder = new GameObject("Spare Bulb - " + ColourWords[(int)spare.colour]);
        holder.transform.SetPositionAndRotation(spot + new Vector3(0f, BulbSize / 2f + 0.005f, 0f), Quaternion.Euler(0f, number * 50f, 0f));
        GameObject glass = Shapes.Part(PrimitiveType.Sphere, "Spare Bulb Glow", Vector3.zero, Vector3.one * BulbSize, colour, holder.transform, false, 0.9f);
        Shapes.Glow(glass, colour * 0.5f); // a gentle glow, so it is easy to spot at night
        Shapes.Part(PrimitiveType.Cylinder, "Bulb Base Metal", new Vector3(0f, 0f, 0.06f), new Vector3(0.045f, 0.025f, 0.045f), new Color(0.75f, 0.75f, 0.78f), new Vector3(90f, 0f, 0f), holder.transform, false, 0.8f);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = "the " + ColourWords[(int)spare.colour] + " bulb";
        item.task = task;
        item.landed = () => glass.GetComponent<Renderer>().material.SetColor("_EmissionColor", colour * 0.9f); // screwed in: it lights up fully
        item.Setup(new Vector3(0.14f, 0.14f, 0.2f));

        item.step = new TaskStep(item.itemName + " (" + (number + 1) + ")", spare.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}
