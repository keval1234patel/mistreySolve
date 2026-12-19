using System.Collections.Generic;
using UnityEngine;

// Zoo puzzle 17: "Tallest to Shortest" - a medium task puzzle (not a mystery): comparing sizes and putting in order.
// Mr. Gupta's four toy animals (a giraffe, an elephant, a lion and a penguin) fell off his display and ended up all
// over the zoo. His display stand, at the end of the main path in front of the giraffes, has 4 numbered spots, and its
// sign says: 1 = TALLEST, 4 = SHORTEST. The player compares the toys (or the real animals) and lines them up:
// giraffe (1), elephant (2), lion (3), penguin (4).
// Nobody did anything wrong, so nobody blushes: everyone just smiles at the end.
public class ToyLineUpPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ToyLineUp/";

    // One toy: its name, how tall it is (metres), where it ended up, and its hint and tip
    struct Toy
    {
        public string name;
        public float height;
        public Vector3 spot;
        public string hint, tip;
    }

    static readonly Toy[] Toys =
    {
        new Toy { name = "the toy giraffe", height = 0.56f, spot = new Vector3(9.8f, 0f, 2.4f),
            hint = "The toy giraffe is on the path in front of the duck pond.", tip = "The giraffe is the TALLEST, so it goes on spot 1!" },
        new Toy { name = "the toy elephant", height = 0.4f, spot = ZooBuilder.FountainBenchEast + new Vector3(0f, ZooBuilder.BenchSeatY, 0.3f),
            hint = "The toy elephant is on the bench on the east side of the fountain.", tip = "The elephant is shorter than the giraffe, but taller than the lion. Spot 2!" },
        new Toy { name = "the toy lion", height = 0.29f, spot = ZooBuilder.KeeperTableTop + new Vector3(0.35f, 0f, 0f),
            hint = "The toy lion is on the feeding table by the keeper's hut.", tip = "The lion is shorter than the elephant, but taller than the penguin. Spot 3!" },
        new Toy { name = "the toy penguin", height = 0.19f, spot = new Vector3(8.2f, 0f, -1.1f),
            hint = "The toy penguin is on the grass by the PENGUIN POOL sign.", tip = "The penguin is the SHORTEST, so it goes on spot 4!" },
    };

    // The display stand at the end of the main path, in front of the giraffe fence
    const float StandZ = 11.8f, StandTopY = 0.6f, SpotGap = 0.8f, FirstSpotX = -1.65f;
    static Vector3 SpotCentre(int index) => new Vector3(FirstSpotX + index * SpotGap, StandTopY, StandZ);

    public override string Title => "Tallest to Shortest";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Toys in place";

    public override string Story =>
        "Mr. Gupta's toy animals fell off his display, and now they're all over the zoo!\n\nHis display stand is in " +
        "front of the giraffes. It has 4 spots. Put the TALLEST toy on spot 1, and the SHORTEST toy on spot 4. Look " +
        "at the real animals if you need help!";

    public override string Question => "Can you line up the toys?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "Well done! Giraffe, elephant, lion, penguin: tallest to shortest. Mr. Gupta's display looks perfect!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Gupta, new Vector3(-3.4f, 0f, 10.6f)),
        new CastSpot(ZooPeople.Rohan, AtLions),
        new CastSpot(ZooPeople.Meera, AtElephants),
        new CastSpot(ZooPeople.Dadi, AtFountain),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BuildStand();

        // What each person says (in ZooPuzzles/Resources/ToyLineUp)
        Say(Person(scene, ZooPeople.Gupta), "gupta", "My toy animals! Put the TALLEST on spot 1 and the SHORTEST on spot 4, please.");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "The giraffe is the tallest. Easy peasy!");
        Say(Person(scene, ZooPeople.Meera), "meera", "Look at the real animals. Which is taller, an elephant or a lion?");
        Say(Person(scene, ZooPeople.Dadi), "dadi", "The little penguin is the shortest, I think. So sweet!");

        PutBackTask task = new GameObject("Toy Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Is this toy tall or short? Spot 1 is for the TALLEST, spot 4 for the SHORTEST.";

        Dictionary<PutBackItem, Toy> toyOf = new Dictionary<PutBackItem, Toy>();
        for (int i = 0; i < Toys.Length; i++)
        {
            PutBackOutline spot = BuildSpot(task, i);
            toyOf[AddToy(scene.game, task, Toys[i], spot, i)] = Toys[i];
        }

        // The tip for the wrong spot
        task.wrongPlaceTip = (item, place) =>
            toyOf.TryGetValue(item, out Toy t) ? t.tip : "Spot 1 is for the TALLEST toy, spot 4 for the SHORTEST.";
    }

    // The display stand: a long wooden stand with 4 numbered spots, and a sign above it
    static void BuildStand()
    {
        Transform stand = new GameObject("Toy Display Stand").transform;
        float middleX = FirstSpotX + SpotGap * 1.5f;
        Color wood = new Color(0.65f, 0.45f, 0.28f);
        Shapes.Part(PrimitiveType.Cube, "Display Stand", new Vector3(middleX, StandTopY / 2f, StandZ), new Vector3(SpotGap * 4f, StandTopY, 0.5f), wood, stand, true, 0.2f);
        Transform front = SchoolProps.OnSurface(stand, "Stand Numbers", new Vector3(middleX, StandTopY * 0.55f, StandZ - 0.251f), Vector3.back);
        for (int i = 0; i < 4; i++)
            SchoolProps.Write(front, (i + 1).ToString(), new Vector2((i - 1.5f) * SpotGap, 0f), 0.2f, Color.white);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Sign Post", new Vector3(middleX + side * 1.5f, 0.85f, StandZ + 0.2f), new Vector3(0.05f, 0.85f, 0.05f), wood, stand, false, 0.2f);
        Transform sign = CarnivalProps.Sign(stand, new Vector3(middleX, 1.5f, StandZ + 0.17f), Vector3.back, new Vector2(3.1f, 0.4f), "", ZooBuilder.SunYellow, Color.black, 0.1f);
        SchoolProps.Write(sign, "1 = TALLEST      4 = SHORTEST", Vector2.zero, 0.13f, new Color(0.7f, 0.15f, 0.1f));
    }

    // One numbered spot on the stand: a painted square that glows when the right toy is held near it
    static PutBackOutline BuildSpot(PutBackTask task, int index)
    {
        Vector3 centre = SpotCentre(index);
        string number = (index + 1).ToString();
        GameObject paint = Shapes.Part(PrimitiveType.Cube, "Spot Paint", centre + new Vector3(0f, 0.003f, 0f), new Vector3(0.55f, 0.004f, 0.4f), new Color(0.95f, 0.9f, 0.75f), null, false, 0.3f);
        Transform label = SchoolProps.FlatOn(null, "Spot Number", centre + new Vector3(0f, 0.006f, -0.12f), 0f);
        SchoolProps.Write(label, number, Vector2.zero, 0.1f, new Color(0.5f, 0.3f, 0.15f));
        PutBackOutline spot = new GameObject("Place - spot " + number).AddComponent<PutBackOutline>();
        spot.transform.position = centre + new Vector3(0f, 0.3f, 0f);
        spot.task = task;
        spot.placeName = "spot " + number;
        spot.paint = new[] { paint.GetComponent<Renderer>() };
        spot.holdingPrompt = "Put {0} on spot " + number;
        spot.emptyHandsPrompt = "Spot " + number;
        spot.emptyHandsText = index == 0 ? "Spot 1 is for the TALLEST toy." : index == 3 ? "Spot 4 is for the SHORTEST toy." : "Spot " + number + ": the toys go from tallest (1) to shortest (4).";
        spot.Setup(new Vector3(0.7f, 0.6f, 0.5f), Vector3.zero);
        return spot;
    }

    // One toy animal, somewhere in the zoo; it belongs on its numbered spot
    static PutBackItem AddToy(GameManager game, PutBackTask task, Toy toy, PutBackOutline spot, int index)
    {
        GameObject holder = new GameObject("Toy - " + toy.name);
        holder.transform.SetPositionAndRotation(toy.spot + new Vector3(0f, toy.height / 2f, 0f), Quaternion.Euler(0f, 160f + index * 20f, 0f));
        Vector3 foot = new Vector3(0f, -toy.height / 2f, 0f);
        switch (index)
        {
            case 0: ZooProps.Giraffe(holder.transform, foot, 0f, 0.13f, out _); break;
            case 1: ZooProps.Elephant(holder.transform, foot, 0f, 0.15f, out _); break;
            case 2: ZooProps.Lion(holder.transform, foot, 0f, 0.22f, true, false, out _); break;
            default: ZooProps.Penguin(holder.transform, foot, 0f, 0.25f); break;
        }

        Transform target = new GameObject("Stand Spot").transform;
        target.SetPositionAndRotation(SpotCentre(index) + new Vector3(0f, toy.height / 2f, 0f), Quaternion.Euler(0f, 180f, 0f));

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = toy.name;
        item.home = spot;
        item.target = target;
        item.task = task;
        item.Setup(new Vector3(0.4f, toy.height + 0.1f, 0.45f));
        spot.accepts.Add(item);

        item.step = new TaskStep(toy.name + " (spot " + (index + 1) + ")", toy.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}
