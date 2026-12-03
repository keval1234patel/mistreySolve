using System.Collections.Generic;
using UnityEngine;

// Garden puzzle 4: "Planting Day!" - an easy task puzzle (not a mystery), a break among the easy mysteries.
// Raju got six flower seedlings ready to plant. Dad offered to carry the tray, tripped over the hose, and the pots
// rolled all over the garden. In the new flower bed, every planting hole has a marker stick with a picture and the
// name of its flower: the player matches each seedling to its marker (by colour and picture), and it grows a little
// when it is planted. The gentle tricky pair: the sunflower and the daisy both have yellow on them.
// Dad made the mess, so he is the "Culprit" only so that he blushes at the end.
public class PlantingPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "Planting/";

    // ---------- The new flower bed, on the lawn east of the path (between the patio and the swing) ----------
    static readonly Vector3 BedCentre = new Vector3(4.4f, 0f, -1.2f);
    static readonly Vector2 BedSize = new Vector2(3.6f, 0.9f);       // across (X) and front to back (Z)
    const float BedHeight = 0.12f;                                   // the wooden edging
    const float SoilTop = 0.1f;
    const float HoleGap = 0.6f;
    const float HoleFromFront = 0.3f;                                // the holes are near the front of the bed...
    const float MarkerFromBack = 0.17f;                              // ...and the marker sticks near the back
    const float MarkerHeight = 0.52f;
    static readonly Vector2 MarkerSignSize = new Vector2(0.22f, 0.2f);
    const float SinkIntoSoil = 0.08f;                                // how deep a pot goes into its hole

    // ---------- Colours ----------
    static readonly Color Edging = new Color(0.45f, 0.3f, 0.18f);
    static readonly Color FreshSoil = new Color(0.28f, 0.18f, 0.1f);
    static readonly Color HoleSoil = new Color(0.15f, 0.1f, 0.06f);
    static readonly Color MarkerWood = new Color(0.92f, 0.82f, 0.6f);
    static readonly Color MarkerInk = new Color(0.35f, 0.2f, 0.1f);

    // Each seedling: where it rolled to (standing on the ground there) and its hint. The holes are in this order too.
    struct RolledPot
    {
        public Seedling flower;
        public Vector3 spot;
        public string hint;
    }

    static readonly RolledPot[] Pots =
    {
        new RolledPot { flower = Seedling.Sunflower, spot = new Vector3(1.3f, 0.03f, -4.3f), hint = "The sunflower pot rolled onto the patio." },
        new RolledPot { flower = Seedling.Tulip, spot = new Vector3(1.0f, 0f, 3.9f), hint = "The tulip pot is on the lawn near the bird bath." },
        new RolledPot { flower = Seedling.Bluebell, spot = new Vector3(-2.0f, 0f, 0.55f), hint = "The bluebell pot rolled to the bench." },
        new RolledPot { flower = Seedling.Lavender, spot = new Vector3(0f, 0.025f, 0.9f), hint = "The lavender pot is on the stepping-stone path." },
        new RolledPot { flower = Seedling.Marigold, spot = new Vector3(-3.0f, 0f, 2.7f), hint = "The marigold pot rolled near the pond." },
        new RolledPot { flower = Seedling.Daisy, spot = new Vector3(3.4f, 0f, 2.3f), hint = "The daisy pot is on the lawn near the swing." },
    };

    public override string Title => "Planting Day!";

    public override bool IsTask => true;

    public override string TaskCounterText => "Flowers planted";

    public override string Story =>
        "Raju got six flower seedlings ready to plant in the new flower bed. Dad offered to carry the tray... then tripped " +
        "over the garden hose! The little pots rolled all over the garden.\n\n" +
        "Help Raju plant every flower in its own spot. Each planting hole in the new flower bed (on the lawn, near the patio) " +
        "has a marker stick with a picture of its flower. Click a pot to pick it up, then click the marker with the same flower.\n\n" +
        "Look closely: two of the flowers have yellow on them!";

    public override string Question => "Can you plant every flower?";

    // Not a mystery: Dad dropped the tray, so he is the one who blushes when all the flowers are planted
    public override string Culprit => "Dad";

    public override string SolvedText =>
        "Well done, little gardener! All six flowers are planted in their own spots, and the new flower bed looks beautiful. " +
        "Rohan has the watering can ready - and Dad promises to look where he's walking!";

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in GardenPuzzles/Resources/Planting)
        Say(scene.dad, "dad", "I only wanted to help! Who put that hose there?");
        Say(scene.raju, "raju", "Every marker shows which flower lives there. Match the colours!");
        Say(scene.meera, "meera", "The sunflower is the tallest one. Daisies are tiny!");
        Say(scene.rohan, "rohan", "I'll water them when they're planted!");

        PutBackTask task = new GameObject("Planting Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Now find the marker with the same flower, and click it to plant it!";

        BuildFlowerBed();
        var flowerOfItem = new Dictionary<PutBackItem, Seedling>();
        var flowerOfHole = new Dictionary<PutBackOutline, Seedling>();
        for (int i = 0; i < Pots.Length; i++)
        {
            Seedling flower = Pots[i].flower;
            PutBackOutline hole = BuildPlantingHole(task, flower, i);
            PutBackItem pot = AddSeedling(scene.game, task, Pots[i], hole);
            flowerOfItem[pot] = flower;
            flowerOfHole[hole] = flower;
        }

        // The tip when a seedling goes to the wrong marker
        task.wrongPlaceTip = (item, hole) =>
            "Hmm, that marker says " + Seedlings.MarkerWord(flowerOfHole[hole]) + ". Your seedling is " + item.itemName +
            " - " + Seedlings.LookOf(flowerOfItem[item]) + ". Find its marker!";
    }

    // The new flower bed: fresh soil inside a low wooden edge
    static void BuildFlowerBed()
    {
        Transform bed = new GameObject("New Flower Bed").transform;
        bed.position = BedCentre;
        Shapes.Part(PrimitiveType.Cube, "Bed Soil", new Vector3(0f, SoilTop / 2f, 0f), new Vector3(BedSize.x, SoilTop, BedSize.y), FreshSoil, bed, false, 0.05f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Bed Side", new Vector3(0f, BedHeight / 2f, side * BedSize.y / 2f), new Vector3(BedSize.x + 0.06f, BedHeight, 0.05f), Edging, bed, false, 0.2f);
            Shapes.Part(PrimitiveType.Cube, "Bed Side", new Vector3(side * BedSize.x / 2f, BedHeight / 2f, 0f), new Vector3(0.05f, BedHeight, BedSize.y), Edging, bed, false, 0.2f);
        }
    }

    // Where hole number i is (on top of the soil)
    static Vector3 HoleSpot(int i)
    {
        float x = BedCentre.x - (Pots.Length - 1) * HoleGap / 2f + i * HoleGap;
        return new Vector3(x, SoilTop, BedCentre.z - BedSize.y / 2f + HoleFromFront);
    }

    // One planting hole, with its marker stick behind it (the stick shows the flower's picture and name)
    static PutBackOutline BuildPlantingHole(PutBackTask task, Seedling flower, int i)
    {
        Vector3 hole = HoleSpot(i);
        Shapes.Part(PrimitiveType.Cylinder, "Planting Hole Soil", hole + new Vector3(0f, 0.002f, 0f), new Vector3(0.17f, 0.002f, 0.17f), HoleSoil, null, false, 0.05f);

        // The marker stick (a little sign on a post, facing the patio)
        Vector3 stick = new Vector3(hole.x, 0f, BedCentre.z + BedSize.y / 2f - MarkerFromBack);
        Shapes.Part(PrimitiveType.Cube, "Marker Post Wood", stick + new Vector3(0f, MarkerHeight / 2f, 0.01f), new Vector3(0.025f, MarkerHeight, 0.015f), MarkerWood * 0.85f, null, false, 0.2f);
        Transform sign = SchoolProps.OnSurface(null, "Marker - " + Seedlings.MarkerWord(flower), stick + new Vector3(0f, MarkerHeight, 0f), Vector3.back);
        GameObject board = Shapes.Part(PrimitiveType.Cube, "Marker Sign Paint", new Vector3(0f, 0f, 0.006f), new Vector3(MarkerSignSize.x, MarkerSignSize.y, 0.012f), MarkerWood, sign, false, 0.2f);
        Seedlings.DrawMarkerPicture(flower, sign, new Vector3(0f, 0.03f, -0.003f));
        SchoolProps.Write(sign, Seedlings.MarkerWord(flower), new Vector2(0f, -0.068f), 0.03f, MarkerInk);

        // The clickable spot: the hole and its marker
        PutBackOutline place = new GameObject("Place - " + Seedlings.MarkerWord(flower)).AddComponent<PutBackOutline>();
        place.transform.position = new Vector3(hole.x, 0.3f, (hole.z + stick.z) / 2f);
        place.task = task;
        place.placeName = "the " + Seedlings.MarkerWord(flower) + " spot";
        place.paint = new[] { board.GetComponent<Renderer>() };
        place.holdingPrompt = "Plant {0} here";
        place.emptyHandsPrompt = "Which flower goes here?";
        place.emptyHandsText = "This marker shows " + Seedlings.LookOf(flower) + ". Find that seedling, then click here to plant it!";
        place.Setup(new Vector3(0.5f, 0.6f, stick.z - hole.z + 0.4f), Vector3.zero);
        return place;
    }

    // One seedling pot where it rolled to, facing the player's start; planting it hides the pot and the flower grows
    static PutBackItem AddSeedling(GameManager game, PutBackTask task, RolledPot rolled, PutBackOutline hole)
    {
        Seedling flower = rolled.flower;
        float height = Seedlings.HeightOf(flower);
        Vector3 standing = rolled.spot + new Vector3(0f, height / 2f, 0f);
        Vector3 awayFromStart = standing - GardenBuilder.PlayerStart;
        awayFromStart.y = 0f;
        GameObject holder = new GameObject("Seedling - " + Seedlings.NameOf(flower));
        holder.transform.SetPositionAndRotation(standing, Quaternion.LookRotation(awayFromStart)); // its flower (front = -Z) faces the start

        Seedlings.Build(flower, holder.transform, out GameObject pot, out Transform plant);
        SeedlingGrowth growth = holder.AddComponent<SeedlingGrowth>();
        growth.pot = pot;
        growth.plant = plant;

        // Where it ends up: in its hole, sunk a little into the soil, its flower facing the patio
        Transform target = new GameObject("Planted Spot").transform;
        target.position = HoleSpot(System.Array.FindIndex(Pots, p => p.flower == flower)) + new Vector3(0f, height / 2f - SinkIntoSoil, 0f);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = Seedlings.NameOf(flower);
        item.home = hole;
        item.target = target;
        item.task = task;
        item.landed = growth.Plant;
        item.Setup(Seedlings.SizeOf(flower) + new Vector3(0.06f, 0.04f, 0.06f));
        hole.accepts.Add(item);

        item.step = new TaskStep(item.itemName, rolled.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}
