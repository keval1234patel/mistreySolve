using System.Collections.Generic;
using UnityEngine;

// Museum puzzle 2: "Back to the Right Room" - an easy task puzzle (not a mystery): matching treasures to rooms.
// Four treasures are on Nina's trolley in front of Rexy: a gold crown, a little cat statue, a small painting and a
// fossil shell. Each room has an empty stand with a sign (JEWELS, EGYPT, ART, DINOSAURS). The player carries each
// treasure to the stand in its room.
// Nobody did anything wrong, so nobody blushes: everyone just smiles at the end.
public class BackToRoomsPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "BackToRooms/";

    // One treasure: its name, the room it belongs in (in capitals, for the stand's sign), where its stand is,
    // the stand's colour, and the hint
    struct Treasure
    {
        public string name, room;
        public Vector3 stand;
        public Color colour;
        public string hint, tip;
    }

    static readonly Treasure[] Treasures =
    {
        new Treasure { name = "the gold crown", room = "JEWELS", stand = new Vector3(10.0f, 0f, 6.4f), colour = new Color(0.45f, 0.22f, 0.55f),
            hint = "Crowns go in the CROWNS AND JEWELS room. Its stand is near the glass cases.", tip = "This is a crown! Take it to the stand that says JEWELS." },
        new Treasure { name = "the little cat statue", room = "EGYPT", stand = new Vector3(-8.4f, 0f, 8.6f), colour = new Color(0.85f, 0.65f, 0.25f),
            hint = "The cat statue is from Ancient Egypt. Its stand is in the Egypt corner, near the pyramid.", tip = "This cat statue is from Ancient Egypt! Take it to the stand that says EGYPT." },
        new Treasure { name = "the small painting", room = "ART", stand = new Vector3(9.4f, 0f, -6.4f), colour = new Color(0.15f, 0.45f, 0.6f),
            hint = "Paintings go in the art gallery. Its stand is near the big paintings.", tip = "This is a painting! Take it to the stand that says ART." },
        new Treasure { name = "the fossil shell", room = "DINOSAURS", stand = new Vector3(-4.3f, 0f, -0.6f), colour = new Color(0.2f, 0.55f, 0.3f),
            hint = "Fossils are very old, like the dinosaurs. Its stand is in front of Rexy.", tip = "This fossil is millions of years old, like Rexy! Take it to the stand that says DINOSAURS." },
    };

    const float StandTopY = 0.8f;
    static readonly Vector3 TrolleySpot = new Vector3(0f, 0f, -4.5f);

    public override string Title => "Back to the Right Room";

    public override bool IsTask => true;

    public override string TaskCounterText => "Treasures in place";

    public override string Story =>
        "Four treasures are on Nina's trolley, in front of Rexy. But they belong in different rooms!\n\nPick up each " +
        "treasure and put it on the empty stand in the right room. Read the signs on the stands!";

    public override string Question => "Can you put every treasure back?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "Well done! Every treasure is back in the right room. Nina says you're a super museum helper!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Nina, new Vector3(1.5f, 0f, -4.8f)),
        new CastSpot(MuseumPeople.Iyer, new Vector3(8.4f, 0f, 5.6f)),
        new CastSpot(MuseumPeople.Rohan, AtEgypt),
        new CastSpot(MuseumPeople.Dadi, AtCafe),
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BuildTrolley();

        // What each person says (in MuseumPuzzles/Resources/BackToRooms)
        Say(Person(scene, MuseumPeople.Nina), "nina", "Can you help me? These treasures are on my trolley, but they belong in different rooms. Read the signs!");
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "Every treasure has its own home in the museum. The signs on the stands will help you.");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "The cat statue goes in Egypt, I think. Cats were very special there!");
        Say(Person(scene, MuseumPeople.Dadi), "dadi", "Take your time, beta. One treasure at a time.");

        PutBackTask task = new GameObject("Treasure Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Which room does this treasure belong in? Find the stand with that sign.";

        Dictionary<PutBackItem, Treasure> treasureOf = new Dictionary<PutBackItem, Treasure>();
        for (int i = 0; i < Treasures.Length; i++)
        {
            PutBackOutline stand = BuildStand(task, Treasures[i]);
            treasureOf[AddTreasure(scene.game, task, Treasures[i], stand, i)] = Treasures[i];
        }

        // The tip for the wrong stand
        task.wrongPlaceTip = (item, place) =>
            treasureOf.TryGetValue(item, out Treasure t) ? t.tip : "Read the sign on the stand!";
    }

    // Nina's trolley: a metal cart with two shelves and four wheels, and a handle
    static void BuildTrolley()
    {
        Transform trolley = new GameObject("Museum Trolley").transform;
        trolley.localPosition = TrolleySpot;
        Color metal = new Color(0.7f, 0.72f, 0.76f);
        Shapes.Part(PrimitiveType.Cube, "Trolley Steel", new Vector3(0f, 0.8f, 0f), new Vector3(1.6f, 0.04f, 0.6f), metal, trolley, true, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Trolley Steel", new Vector3(0f, 0.3f, 0f), new Vector3(1.6f, 0.04f, 0.6f), metal, trolley, false, 0.7f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
            {
                Shapes.Part(PrimitiveType.Cylinder, "Trolley Steel Leg", new Vector3(x * 0.77f, 0.42f, z * 0.27f), new Vector3(0.03f, 0.38f, 0.03f), metal, trolley, false, 0.7f);
                Shapes.Part(PrimitiveType.Cylinder, "Trolley Wheel", new Vector3(x * 0.77f, 0.04f, z * 0.27f), new Vector3(0.08f, 0.015f, 0.08f), MuseumBuilder.Black, new Vector3(0f, 0f, 90f), trolley, false, 0.4f);
            }
        Shapes.Part(PrimitiveType.Cylinder, "Trolley Steel Handle", new Vector3(0.85f, 1.0f, 0f), new Vector3(0.03f, 0.3f, 0.03f), metal, new Vector3(90f, 0f, 0f), trolley, false, 0.7f);
    }

    // One empty stand: a white block with the room's name on a coloured sign. Its top glows when the right
    // treasure is held near it.
    static PutBackOutline BuildStand(PutBackTask task, Treasure t)
    {
        Shapes.Part(PrimitiveType.Cube, "Display Stand", t.stand + new Vector3(0f, StandTopY / 2f, 0f), new Vector3(0.55f, StandTopY, 0.55f), Color.white * 0.95f, null, true, 0.3f);
        GameObject paint = Shapes.Part(PrimitiveType.Cube, "Spot Paint", t.stand + new Vector3(0f, StandTopY + 0.003f, 0f), new Vector3(0.5f, 0.006f, 0.5f), t.colour * 1.2f, null, false, 0.3f);
        // The sign on all four sides, so it can be read from anywhere
        Vector3[] sides = { Vector3.back, Vector3.forward, Vector3.left, Vector3.right };
        foreach (Vector3 outward in sides)
        {
            Transform sign = SchoolProps.OnSurface(null, "Stand Sign", t.stand + new Vector3(0f, StandTopY - 0.2f, 0f) + outward * 0.278f, outward);
            Shapes.Part(PrimitiveType.Cube, "Label Plate", new Vector3(0f, 0f, 0.001f), new Vector3(0.5f, 0.16f, 0.004f), t.colour, sign, false, 0.3f);
            SchoolProps.Write(sign, t.room, Vector2.zero, t.room.Length > 6 ? 0.055f : 0.08f, Color.white);
        }

        PutBackOutline spot = new GameObject("Place - " + t.room).AddComponent<PutBackOutline>();
        spot.transform.position = t.stand + new Vector3(0f, StandTopY + 0.3f, 0f);
        spot.task = task;
        spot.placeName = "the " + t.room + " stand";
        spot.paint = new[] { paint.GetComponent<Renderer>() };
        spot.holdingPrompt = "Put {0} on the " + t.room + " stand";
        spot.emptyHandsPrompt = t.room + " stand";
        spot.emptyHandsText = "This stand is for a treasure that belongs here: " + t.room + ".";
        spot.Setup(new Vector3(0.7f, 0.6f, 0.7f), Vector3.zero);
        return spot;
    }

    // One treasure on the trolley; it belongs on its room's stand
    static PutBackItem AddTreasure(GameManager game, PutBackTask task, Treasure t, PutBackOutline stand, int index)
    {
        const float Height = 0.3f;
        GameObject holder = new GameObject("Treasure - " + t.name);
        holder.transform.SetPositionAndRotation(TrolleySpot + new Vector3(-0.6f + index * 0.4f, 0.82f + Height / 2f, 0f), Quaternion.Euler(0f, 180f, 0f));
        Vector3 foot = new Vector3(0f, -Height / 2f, 0f);
        switch (index)
        {
            case 0: MuseumProps.Crown(holder.transform, foot, 0.9f); break;
            case 1: MuseumProps.CatStatue(holder.transform, foot, 0f, 0.45f); break;
            case 2: MuseumProps.SmallPainting(holder.transform, foot, 0f); break;
            default: MuseumProps.FossilShell(holder.transform, foot, 0f); break;
        }

        Transform target = new GameObject("Stand Top").transform;
        target.SetPositionAndRotation(t.stand + new Vector3(0f, StandTopY + 0.005f + Height / 2f, 0f), Quaternion.Euler(0f, 180f, 0f));

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = t.name;
        item.home = stand;
        item.target = target;
        item.task = task;
        item.Setup(new Vector3(0.38f, Height + 0.05f, 0.38f));
        stand.accepts.Add(item);

        item.step = new TaskStep(t.name + " (" + t.room + ")", t.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}
