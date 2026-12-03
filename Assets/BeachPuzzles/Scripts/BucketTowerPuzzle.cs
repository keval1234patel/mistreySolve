using System.Collections.Generic;
using UnityEngine;

// Beach puzzle 4: "Meera's Bucket Tower!" - an easy task puzzle (not a mystery): putting things in order of size.
// Meera built a tower of five sand buckets for the sandcastle contest - the biggest at the bottom, then smaller and
// smaller - but a big wave knocked it over and rolled the buckets all along the beach. The player stacks them again
// on the tower's board, biggest first: each bucket must be the biggest one still missing.
// The wave did it, so nobody blushes (Uncle Joe isn't in this scene): everyone just smiles at the end.
public class BucketTowerPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BucketTower/";

    // ---------- The tower's board (on the sand, near the sandcastle contest) ----------
    static readonly Vector3 BoardSpot = new Vector3(-1.0f, 0f, 3.0f);
    const float BoardTop = 0.04f;

    // The five buckets, from the biggest (the bottom of the tower) to the smallest (the top), where the wave rolled
    // each one, and its hint
    struct Bucket
    {
        public string name;
        public Color colour;
        public float width, height;
        public Vector3 spot;
        public string hint;
    }

    static readonly Bucket[] Buckets =
    {
        new Bucket { name = "the big red bucket", colour = new Color(0.95f, 0.25f, 0.25f), width = 0.34f, height = 0.26f, spot = new Vector3(2.0f, 0f, 10.6f), hint = "The biggest bucket (red) is by the water's edge, near the lifeguard tower." },
        new Bucket { name = "the blue bucket", colour = new Color(0.25f, 0.55f, 0.95f), width = 0.29f, height = 0.22f, spot = new Vector3(8.6f, 0f, 7.6f), hint = "The blue bucket floated over to the start of the pier." },
        new Bucket { name = "the yellow bucket", colour = new Color(1f, 0.82f, 0.2f), width = 0.24f, height = 0.18f, spot = new Vector3(-13.8f, 0f, 8.0f), hint = "The yellow bucket rolled to the rock pools." },
        new Bucket { name = "the green bucket", colour = new Color(0.3f, 0.8f, 0.4f), width = 0.19f, height = 0.14f, spot = new Vector3(13.2f, 0f, 9.8f), hint = "The green bucket is by Captain Pinto's rowing boat." },
        new Bucket { name = "the tiny purple bucket", colour = new Color(0.65f, 0.4f, 0.9f), width = 0.14f, height = 0.1f, spot = new Vector3(3.0f, 0f, 2.2f), hint = "The tiny purple bucket is near the family's picnic." },
    };

    public override string Title => "Meera's Bucket Tower!";

    public override bool IsTask => true;

    public override string TaskCounterText => "Buckets stacked";

    public override string Story =>
        "Meera built a tower of five sand buckets for the sandcastle contest - the biggest at the bottom, then smaller and " +
        "smaller up to the tiny one on top. But a big wave came and knocked it over! The buckets rolled all along the beach.\n\n" +
        "Find all 5 buckets and build the tower again on its board, near the sandcastle contest. Start with the BIGGEST bucket: " +
        "each bucket must be the biggest one still missing. Click a bucket to pick it up, then click the tower's board.";

    public override string Question => "Can you build Meera's bucket tower again?";

    // Not a mystery: the wave did it (and Uncle Joe isn't here), so nobody blushes: everyone just smiles
    public override string Culprit => BeachPeople.Joe;

    public override string SolvedText =>
        "Well done! Biggest at the bottom, smallest on top: Meera's bucket tower is standing tall again! The judges love it - " +
        "and this time Meera builds it a little further from the waves.";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Meera, AtSandcastles),
        new CastSpot(BeachPeople.Rohan, InTheMiddleOfTheBeach),
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
        new CastSpot(BeachPeople.Dadi, AtPicnic),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in BeachPuzzles/Resources/BucketTower)
        Say(Person(scene, BeachPeople.Meera), "meera", "My bucket tower for the contest! The biggest bucket goes at the bottom, then smaller and smaller.");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "A big wave came and WHOOSH - the buckets rolled everywhere!");
        Say(Person(scene, BeachPeople.Kiran), "kiran", "I saw a bucket float over to the pier!");
        Say(Person(scene, BeachPeople.Dadi), "dadi", "Start with the biggest one, beta. Then the next biggest.");

        PutBackTask task = new GameObject("Bucket Tower Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Is it the biggest bucket that's still missing? Then click the tower's board!";

        PutBackOutline tower = BuildTowerBoard(task);

        // The buckets, in the tower's order (biggest first); each one's spot is on top of the ones below it
        float stackTop = BoardTop;
        foreach (Bucket bucket in Buckets)
        {
            AddBucket(scene.game, task, bucket, tower, stackTop);
            stackTop += bucket.height;
        }

        // The tip when a bucket comes too early
        task.wrongPlaceTip = (item, place) =>
        {
            PutBackItem next = place.NextInOrder;
            return "Not yet! " + Capitalised(item.itemName) + " is smaller than " + (next != null ? next.itemName : "another bucket") +
                ", which is still missing. The tower needs the BIGGEST bucket that's left!";
        };
    }

    // The round wooden board where the tower stands, with a little sign
    static PutBackOutline BuildTowerBoard(PutBackTask task)
    {
        Transform board = new GameObject("Bucket Tower Board").transform;
        board.position = BoardSpot;
        GameObject wood = Shapes.Part(PrimitiveType.Cylinder, "Tower Board Wood", new Vector3(0f, BoardTop / 2f, 0f), new Vector3(0.5f, BoardTop / 2f, 0.5f), new Color(0.72f, 0.52f, 0.32f), board, false, 0.3f);

        // A little sign on a stick beside it, facing the promenade
        Vector3 stick = new Vector3(0.42f, 0f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Sign Stick Wood", stick + new Vector3(0f, 0.3f, 0f), new Vector3(0.025f, 0.3f, 0.025f), new Color(0.6f, 0.42f, 0.26f), board, false, 0.2f);
        Transform sign = SchoolProps.OnSurface(board, "Tower Sign", stick + new Vector3(0f, 0.68f, 0f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Tower Sign Paint", new Vector3(0f, 0f, 0.005f), new Vector3(0.42f, 0.2f, 0.01f), Color.white, sign, false, 0.2f);
        SchoolProps.Write(sign, "MEERA'S TOWER\nbiggest at the\nbottom!", Vector2.zero, 0.035f, new Color(0.85f, 0.3f, 0.2f));

        PutBackOutline place = new GameObject("Place - the bucket tower").AddComponent<PutBackOutline>();
        place.transform.position = BoardSpot + new Vector3(0f, 0.4f, 0f);
        place.task = task;
        place.inOrder = true;
        place.placeName = "Meera's tower";
        place.paint = new[] { wood.GetComponent<Renderer>() };
        place.holdingPrompt = "Put {0} on the tower";
        place.emptyHandsPrompt = "Meera's bucket tower";
        place.emptyHandsText = "This is where Meera's bucket tower stands. Find the buckets - and start with the BIGGEST one!";
        place.Setup(new Vector3(0.6f, 0.9f, 0.6f), Vector3.zero);
        return place;
    }

    // One sand bucket lying on its side where the wave rolled it; it goes on top of the tower (at "stackTop")
    static void AddBucket(GameManager game, PutBackTask task, Bucket bucket, PutBackOutline tower, float stackTop)
    {
        GameObject holder = new GameObject("Bucket - " + bucket.name);
        holder.transform.SetPositionAndRotation(bucket.spot + new Vector3(0f, bucket.width / 2f, 0f), Quaternion.Euler(0f, bucket.width * 400f, 90f));
        BuildBucket(holder.transform, bucket);

        // Its spot in the tower: standing up, on top of the bigger buckets
        Transform spot = new GameObject("Tower Spot").transform;
        spot.position = BoardSpot + new Vector3(0f, stackTop + bucket.height / 2f, 0f);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = bucket.name;
        item.home = tower;
        item.target = spot;
        item.task = task;
        item.Setup(new Vector3(bucket.width + 0.05f, bucket.height + 0.05f, bucket.width + 0.05f));
        tower.accepts.Add(item);

        item.step = new TaskStep(bucket.name, bucket.hint);
        game.RegisterTaskStep(item.step);
    }

    // A sand bucket (standing up, centred on its holder): a coloured body, a lighter rim and a band, and sand inside
    static void BuildBucket(Transform p, Bucket bucket)
    {
        float w = bucket.width, h = bucket.height;
        Shapes.Part(PrimitiveType.Cylinder, "Toy Bucket", Vector3.zero, new Vector3(w * 0.88f, h / 2f, w * 0.88f), bucket.colour, p, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Toy Bucket", new Vector3(0f, h / 2f - 0.01f, 0f), new Vector3(w, 0.012f, w), bucket.colour * 1.1f, p, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Toy Bucket", new Vector3(0f, -h * 0.15f, 0f), new Vector3(w * 0.9f, 0.01f, w * 0.9f), Color.white, p, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Bucket Sand", new Vector3(0f, h / 2f - 0.02f, 0f), new Vector3(w * 0.8f, 0.005f, w * 0.8f), BeachProps.SandColor, p, false, 0.05f);
    }

    // "the blue bucket" -> "The blue bucket"
    static string Capitalised(string text) => string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0]) + text.Substring(1);
}
