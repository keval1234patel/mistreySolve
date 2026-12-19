using System.Collections.Generic;
using UnityEngine;

// Zoo puzzle 2: "Feeding Time!" - an easy task puzzle (not a mystery): matching food to animals.
// Keeper Tara's four food buckets are on her feeding table: fish, bananas, leaves and hay. Each animal has a little
// food stand by its fence, with a sign saying what it eats (PENGUINS eat FISH, MONKEYS eat BANANAS, GIRAFFES eat
// LEAVES, ELEPHANTS eat HAY). The player carries each bucket to the right stand.
// Nobody did anything wrong, so nobody blushes: everyone just smiles at the end.
public class FeedingTimePuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "FeedingTime/";

    // One bucket: its name, the food in it (in capitals, for the signs), the animal that eats it, its colour,
    // where its stand is (and which way the stand's sign faces), and the hint
    struct Food
    {
        public string name, food, animal;
        public Color colour;
        public Vector3 stand, facing;
        public string hint;
    }

    static readonly Food[] Foods =
    {
        new Food { name = "the bucket of fish", food = "FISH", animal = "PENGUINS", colour = new Color(0.3f, 0.55f, 0.95f),
            stand = new Vector3(7.6f, 0f, -1.4f), facing = Vector3.forward, hint = "Penguins eat fish. Their food stand is by the penguin pool." },
        new Food { name = "the bucket of bananas", food = "BANANAS", animal = "MONKEYS", colour = new Color(1f, 0.82f, 0.2f),
            stand = new Vector3(-7.6f, 0f, -1.4f), facing = Vector3.forward, hint = "Monkeys eat bananas. Their food stand is by Monkey Island." },
        new Food { name = "the bucket of leaves", food = "LEAVES", animal = "GIRAFFES", colour = new Color(0.35f, 0.7f, 0.3f),
            stand = new Vector3(-2.5f, 0f, 11.75f), facing = Vector3.back, hint = "Giraffes eat leaves. Their food stand is by the giraffe fence." },
        new Food { name = "the bucket of hay", food = "HAY", animal = "ELEPHANTS", colour = new Color(0.8f, 0.5f, 0.25f),
            stand = new Vector3(-7.2f, 0f, 11.75f), facing = Vector3.back, hint = "Elephants eat hay. Their food stand is by the elephant fence." },
    };

    const float StandTopY = 0.7f;
    const float BucketHalfHeight = 0.2f;

    public override string Title => "Feeding Time!";

    public override bool IsTask => true;

    public override string TaskCounterText => "Buckets delivered";

    public override string Story =>
        "It's feeding time! Keeper Tara has 4 buckets of food on her table by the hut: fish, bananas, leaves and hay." +
        "\n\nTake each bucket to the right animal. Each animal has a food stand with a sign. Read the sign!";

    public override string Question => "Can you feed all the animals?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "Yum! Every animal has its lunch. The penguins are flapping, and the monkeys are doing happy jumps!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Tara, AtKeeperHut),
        new CastSpot(ZooPeople.Rohan, InTheMiddle),
        new CastSpot(ZooPeople.Meera, new Vector3(1.0f, 0f, 10.6f)),
        new CastSpot(ZooPeople.Dad, AtFountain),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        ZooBuilder.CarrotCrate.SetActive(false); // room on the table for the four buckets

        // What each person says (in ZooPuzzles/Resources/FeedingTime)
        Say(Person(scene, ZooPeople.Tara), "tara", "Feeding time! Take each bucket to the right animal. The sign by each animal tells you what it eats.");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "I know! Monkeys eat bananas. Everybody knows that!");
        Say(Person(scene, ZooPeople.Meera), "meera", "Did you know giraffes eat leaves from the tops of trees?");
        Say(Person(scene, ZooPeople.Dad), "dad", "Penguins love fish. I prefer coffee, myself!");

        PutBackTask task = new GameObject("Feeding Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Read the food stand signs. Take the bucket to the animal that eats it.";

        Dictionary<PutBackItem, Food> foodOf = new Dictionary<PutBackItem, Food>();
        for (int i = 0; i < Foods.Length; i++)
        {
            PutBackOutline stand = BuildStand(task, Foods[i]);
            foodOf[AddBucket(scene.game, task, Foods[i], stand, i)] = Foods[i];
        }

        // The tip for the wrong stand
        task.wrongPlaceTip = (item, place) =>
            foodOf.TryGetValue(item, out Food f)
                ? "This bucket has " + f.food + " in it. Which animal eats " + f.food + "? Read the signs!"
                : "Read the sign on the food stand!";
    }

    // One food stand: a little wooden table with a sign. The sign glows when the right bucket is held near it.
    static PutBackOutline BuildStand(PutBackTask task, Food f)
    {
        Transform stand = new GameObject("Food Stand - " + f.animal).transform;
        Color wood = ZooProps.Wood;
        Vector3 top = f.stand + new Vector3(0f, StandTopY, 0f);
        Shapes.Part(PrimitiveType.Cube, "Stand Top", top + new Vector3(0f, -0.03f, 0f), new Vector3(0.7f, 0.06f, 0.5f), wood, stand, true, 0.2f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Stand Leg", f.stand + new Vector3(x * 0.3f, StandTopY / 2f, z * 0.2f), new Vector3(0.05f, StandTopY, 0.05f), wood * 0.9f, stand, false, 0.2f);

        // The sign, on a post at the back of the stand, facing the path
        Vector3 back = f.stand - f.facing * 0.28f;
        Shapes.Part(PrimitiveType.Cylinder, "Sign Post", back + new Vector3(0f, 0.7f, 0f), new Vector3(0.05f, 0.7f, 0.05f), wood, stand, false, 0.2f);
        PlaceLabel.Make(stand, "Food Sign", back + new Vector3(0f, 1.25f, 0f) + f.facing * 0.03f, f.facing, f.animal + "\neat " + f.food, f.colour * 0.85f, new Vector2(0.9f, 0.42f), 0.08f, out Renderer plate);

        PutBackOutline place = new GameObject("Place - " + f.animal + " food stand").AddComponent<PutBackOutline>();
        place.transform.position = top + new Vector3(0f, 0.25f, 0f);
        place.task = task;
        place.placeName = "the " + f.animal.ToLower() + "' food stand";
        place.paint = new[] { plate };
        place.holdingPrompt = "Give {0} to the " + f.animal;
        place.emptyHandsPrompt = "The " + f.animal + "' food stand";
        place.emptyHandsText = "The sign says: " + f.animal + " eat " + f.food + ". Bring the bucket of " + f.food.ToLower() + "!";
        place.Setup(new Vector3(0.8f, 0.6f, 0.6f), Vector3.zero);
        return place;
    }

    // One food bucket on Keeper Tara's feeding table; it belongs on its animal's stand
    static PutBackItem AddBucket(GameManager game, PutBackTask task, Food f, PutBackOutline stand, int index)
    {
        GameObject holder = new GameObject("Bucket - " + f.food);
        holder.transform.position = ZooBuilder.KeeperTableTop + new Vector3(-0.57f + index * 0.38f, BucketHalfHeight, 0f);
        Transform bucket = ZooProps.Bucket(holder.transform, new Vector3(0f, -BucketHalfHeight, 0f), f.colour, "Food Bucket");
        FillBucket(bucket, f.food);

        Transform target = new GameObject("Stand Spot").transform;
        target.position = f.stand + new Vector3(0f, StandTopY + BucketHalfHeight, 0f);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = f.name;
        item.home = stand;
        item.target = target;
        item.task = task;
        item.Setup(new Vector3(0.36f, 0.45f, 0.36f));
        stand.accepts.Add(item);

        item.step = new TaskStep(f.name + " for the " + f.animal.ToLower(), f.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }

    // The food piled on top of a bucket, so you can see what is in it
    static void FillBucket(Transform bucket, string food)
    {
        switch (food)
        {
            case "FISH":
                // Three fish piled on top, heads and tails poking out over the rim
                ZooProps.Fish(bucket, new Vector3(-0.04f, 0.3f, 0.03f), 25f, 5f);
                ZooProps.Fish(bucket, new Vector3(0.04f, 0.3f, -0.03f), 195f, -5f);
                ZooProps.Fish(bucket, new Vector3(0.0f, 0.335f, 0.0f), 110f, 12f);
                break;
            case "BANANAS":
                ZooProps.Bananas(bucket, new Vector3(0f, 0.29f, 0.03f), 4);
                ZooProps.Bananas(bucket, new Vector3(0f, 0.31f, -0.05f), 3);
                break;
            case "LEAVES":
                for (int i = 0; i < 5; i++)
                    Shapes.Part(PrimitiveType.Sphere, "Leaf", new Vector3(Mathf.Cos(i * 1.3f) * 0.07f, 0.3f + (i % 2) * 0.02f, Mathf.Sin(i * 1.3f) * 0.07f), new Vector3(0.1f, 0.03f, 0.06f), new Color(0.3f, 0.65f, 0.25f), new Vector3(0f, i * 40f, 0f), bucket, false, 0.2f);
                break;
            default: // hay
                for (int i = 0; i < 9; i++)
                    Shapes.Part(PrimitiveType.Capsule, "Hay Straw", new Vector3(Mathf.Cos(i * 0.9f) * 0.06f, 0.31f, Mathf.Sin(i * 0.9f) * 0.06f), new Vector3(0.015f, 0.08f, 0.015f), new Color(0.92f, 0.8f, 0.4f), new Vector3(80f, i * 35f, 0f), bucket, false, 0.1f);
                break;
        }
    }
}
