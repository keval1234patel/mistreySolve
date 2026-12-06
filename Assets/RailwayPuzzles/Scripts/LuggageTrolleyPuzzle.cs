using System.Collections.Generic;
using UnityEngine;

// Railway puzzle 2: "All Aboard the Luggage Trolley!" - an easy task puzzle (not a mystery): matching colours.
// The family's four bags got spread all over the platform while everyone bought tickets and chai. Mr. Bose's luggage
// trolley has four painted squares - red, blue, green and yellow - and every bag has a luggage tag of one of those
// colours. The player finds each bag and puts it on the square that matches its tag.
// Nobody did anything wrong, so nobody blushes: everyone just smiles at the end.
public class LuggageTrolleyPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "LuggageTrolley/";

    const float SquareGap = 0.04f;                 // the gap between two painted squares on the deck

    // One bag: what it is, its colour, its tag colour (and the tag's name), its size, where it was left, and its hint
    struct Bag
    {
        public string name;
        public Color colour;
        public string tagName;
        public Color tag;
        public Vector3 size;
        public Vector3 spot;
        public float yaw;
        public string hint;
    }

    static readonly Bag[] Bags =
    {
        new Bag { name = "Dad's big brown suitcase", colour = new Color(0.45f, 0.3f, 0.18f), tagName = "RED", tag = new Color(0.9f, 0.15f, 0.15f),
            size = new Vector3(0.6f, 0.45f, 0.24f), spot = new Vector3(-8.8f, 0f, -9.5f), yaw = 10f, hint = "Dad's big brown suitcase is in the waiting room, by the benches." },
        new Bag { name = "Mom's teal suitcase", colour = new Color(0.1f, 0.55f, 0.55f), tagName = "BLUE", tag = new Color(0.2f, 0.4f, 0.95f),
            size = new Vector3(0.5f, 0.4f, 0.22f), spot = new Vector3(-2.4f, 0f, -5.3f), yaw = -15f, hint = "Mom's teal suitcase is by the ticket office window." },
        new Bag { name = "Dadi's flowery bag", colour = new Color(0.85f, 0.55f, 0.65f), tagName = "GREEN", tag = new Color(0.2f, 0.75f, 0.3f),
            size = new Vector3(0.45f, 0.32f, 0.25f), spot = new Vector3(6.0f, 0f, -3.5f), yaw = 30f, hint = "Dadi's flowery bag is next to Lata's chai stall." },
        new Bag { name = "the children's backpack", colour = new Color(0.6f, 0.3f, 0.75f), tagName = "YELLOW", tag = new Color(1f, 0.85f, 0.15f),
            size = new Vector3(0.36f, 0.42f, 0.2f), spot = new Vector3(14.6f, 0f, -3.8f), yaw = -40f, hint = "The children's backpack is in front of the bookstall." },
    };

    public override string Title => "All Aboard the Luggage Trolley!";

    public override bool IsTask => true;

    public override string TaskCounterText => "Bags packed";

    public override string Story =>
        "The family's bags got spread all over the platform while everyone bought tickets and chai! The train leaves soon.\n\n" +
        "Mr. Bose's luggage trolley has four painted squares: RED, BLUE, GREEN and YELLOW. Every bag has a little luggage tag. " +
        "Find each bag, look at the colour of its tag, and put it on the square of the same colour.\n\n" +
        "Click a bag to pick it up, then click the right square on the trolley.";

    public override string Question => "Can you pack the luggage trolley?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "Well done! Every bag is on its matching square, and the luggage trolley is ready to roll. Mr. Bose wheels it to the " +
        "train - and says you'd make a fine porter!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Bose, AtWestEnd),
        new CastSpot(RailwayPeople.Dad, AtTrolley),
        new CastSpot(RailwayPeople.Mom, AtTimetable),
        new CastSpot(RailwayPeople.Dadi, InWaitingRoom),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in RailwayPuzzles/Resources/LuggageTrolley)
        Say(Person(scene, RailwayPeople.Bose), "bose", "Every bag has a coloured tag. Put each one on the square of the same colour, and my trolley is ready!");
        Say(Person(scene, RailwayPeople.Dad), "dad", "I put my suitcase down somewhere to read the cricket news. Now where was it?");
        Say(Person(scene, RailwayPeople.Mom), "mom", "Four bags, four colours! Look at the little tag on each bag.");
        Say(Person(scene, RailwayPeople.Dadi), "dadi", "My flowery bag has a GREEN tag, beta. I tied it on myself!");

        PutBackTask task = new GameObject("Luggage Trolley Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Look at the colour of the bag's tag - then click the square of the same colour on the trolley!";

        Dictionary<PutBackItem, Bag> bagOf = new Dictionary<PutBackItem, Bag>();
        for (int i = 0; i < Bags.Length; i++)
        {
            PutBackOutline square = BuildSquare(task, Bags[i], i);
            PutBackItem item = AddBag(scene.game, task, Bags[i], square, i);
            bagOf[item] = Bags[i];
        }

        // The tip for the wrong square
        task.wrongPlaceTip = (item, place) =>
            bagOf.TryGetValue(item, out Bag bag)
                ? "Look at its tag: it's " + bag.tagName + "! Put " + item.itemName + " on the " + bag.tagName + " square."
                : "Look at the colour of its tag!";
    }

    // The middle of square number "index" on the trolley's deck (two rows of two)
    static Vector3 SquareCentre(int index)
    {
        float halfX = 0.45f, halfZ = 0.225f;
        float x = (index % 2 == 0 ? -halfX : halfX);
        float z = (index < 2 ? halfZ : -halfZ);
        return RailwayBuilder.TrolleySpot + new Vector3(x, RailwayBuilder.TrolleyDeckY, z);
    }

    // One painted square on the trolley's deck: it glows when the right bag is held near it
    static PutBackOutline BuildSquare(PutBackTask task, Bag bag, int index)
    {
        Vector3 centre = SquareCentre(index);
        GameObject paint = Shapes.Part(PrimitiveType.Cube, "Square Paint", centre + new Vector3(0f, 0.004f, 0f), new Vector3(0.9f - SquareGap, 0.008f, 0.45f - SquareGap), bag.tag, null, false, 0.3f);
        PutBackOutline square = new GameObject("Place - the " + bag.tagName.ToLower() + " square").AddComponent<PutBackOutline>();
        square.transform.position = centre + new Vector3(0f, 0.25f, 0f);
        square.task = task;
        square.placeName = "the " + bag.tagName + " square";
        square.paint = new[] { paint.GetComponent<Renderer>() };
        square.holdingPrompt = "Put {0} on the " + bag.tagName + " square";
        square.emptyHandsPrompt = "The " + bag.tagName + " square";
        square.emptyHandsText = "This is the " + bag.tagName + " square. Find the bag with a " + bag.tagName + " tag!";
        square.Setup(new Vector3(0.86f, 0.5f, 0.42f), Vector3.zero);
        return square;
    }

    // One bag, standing where it was left, with its coloured tag; it belongs on its square
    static PutBackItem AddBag(GameManager game, PutBackTask task, Bag bag, PutBackOutline square, int index)
    {
        GameObject holder = new GameObject("Bag - " + bag.name);
        holder.transform.SetPositionAndRotation(bag.spot + new Vector3(0f, bag.size.y / 2f, 0f), Quaternion.Euler(0f, bag.yaw, 0f));
        RailwayProps.Suitcase(holder.transform, new Vector3(0f, -bag.size.y / 2f, 0f), 0f, bag.colour, bag.size);
        RailwayProps.LuggageTag(holder.transform, new Vector3(bag.size.x / 2f + 0.005f, 0f, 0f), Vector3.right, bag.tag, bag.tagName);
        RailwayProps.LuggageTag(holder.transform, new Vector3(0f, 0.02f, -bag.size.z / 2f - 0.005f), Vector3.back, bag.tag, bag.tagName);

        Transform spot = new GameObject("Trolley Spot").transform;
        spot.position = SquareCentre(index) + new Vector3(0f, bag.size.y / 2f + 0.01f, 0f);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = bag.name;
        item.home = square;
        item.target = spot;
        item.task = task;
        item.Setup(bag.size + new Vector3(0.08f, 0.1f, 0.08f));
        square.accepts.Add(item);

        item.step = new TaskStep(bag.name + " (" + bag.tagName + " tag)", bag.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}
