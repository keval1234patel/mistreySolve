using System.Collections.Generic;
using UnityEngine;

// School puzzle 10: "Lunch Box Mix-Up!" - a medium task puzzle (not a mystery), after the medium mysteries.
// Gopal brought the four lunch boxes in from the school bus in the rain, and all their name stickers came off.
// The boxes look exactly the same, so the player must work out whose is whose from what is INSIDE and from what
// the children say (the notebook remembers it): Meera asked for mango, Rohan has a chicken sandwich, Priya is
// vegetarian (no meat) and Aarav can't eat peanuts. The last two are the tricky ones: the peanut butter sandwich has
// no meat, so it could be Priya's - and it can't be Aarav's; so the veggie wrap must be Aarav's.
// This puzzle mixes the task with mystery-style thinking. Nobody here made the mess (the rain did), so nobody blushes.
public class LunchBoxMixUpPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "LunchMixUp/";
    const float F = SchoolBuilder.FloorY;

    // The player starts just inside Class 5B, at the back
    public override Vector3 PlayerStart => SchoolBuilder.ClassroomStart;
    public override float PlayerFacing => SchoolBuilder.ClassroomStartFacing;

    // ---------- Where things are ----------
    static readonly Vector3 LunchTableSpot = new Vector3(-10.1f, F, 4.2f);   // a small table at the front, by the teacher's platform
    const float TableHeight = 0.7f;
    static readonly Vector2 TableSize = new Vector2(0.5f, 1.12f);            // across (X) and along (Z)
    static readonly Color TableWood = new Color(0.6f, 0.42f, 0.26f);
    static readonly Color NameCardColour = new Color(0.2f, 0.32f, 0.6f);
    static readonly Vector2 NameCardSize = new Vector2(0.28f, 0.1f);

    // Each child, their desk (row, column) and the lunch that is theirs
    struct Child
    {
        public string name;
        public int row, column;
        public Lunch lunch;
        public Vector3 standing;
    }

    static readonly Child[] Children =
    {
        new Child { name = SchoolPeople.Rohan, row = 3, column = 0, lunch = Lunch.Chicken, standing = new Vector3(-5.0f, F, SchoolBuilder.SouthAisleStandZ) },
        new Child { name = SchoolPeople.Aarav, row = 1, column = 0, lunch = Lunch.Veggie, standing = new Vector3(-7.8f, F, SchoolBuilder.SouthAisleStandZ) },
        new Child { name = SchoolPeople.Meera, row = 3, column = 2, lunch = Lunch.Mango, standing = new Vector3(-5.0f, F, 8.65f) },
        new Child { name = SchoolPeople.Priya, row = 1, column = 2, lunch = Lunch.PeanutButter, standing = new Vector3(-7.8f, F, 8.65f) },
    };

    // The lunch boxes on the table, from south to north, and each one's hint
    static readonly Lunch[] TableOrder = { Lunch.Veggie, Lunch.Chicken, Lunch.Mango, Lunch.PeanutButter };

    static string HintFor(Lunch lunch)
    {
        switch (lunch)
        {
            case Lunch.Mango: return "The lunch box with mango: who asked for their favourite fruit, mango, today?";
            case Lunch.Chicken: return "The chicken sandwich: who needs lots of energy for cricket?";
            case Lunch.PeanutButter: return "The peanut butter sandwich has no meat - and someone can't eat peanuts, so it isn't theirs!";
            default: return "The veggie wrap has no meat AND no nuts: whose lunch must that be?";
        }
    }

    public override string Title => "Lunch Box Mix-Up!";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Lunch boxes delivered";

    public override string Story =>
        "It's lunch time! Gopal brought the four lunch boxes in from the school bus, but it was raining and all the name stickers " +
        "came off. Now the boxes look exactly the same!\n\n" +
        "Put each lunch box on the right child's desk (every desk has a name card). Pick up a box to look inside, and talk to " +
        "Rohan, Meera, Aarav and Priya to find out what they eat. Your notebook (N) remembers what everyone said.\n\n" +
        "Think carefully: one child can't eat peanuts, and one doesn't eat meat!";

    public override string Question => "Whose lunch box is whose?";

    // Not a mystery: the rain washed the stickers off, and Gopal isn't here - so nobody blushes, everyone just smiles
    public override string Culprit => SchoolPeople.Gopal;

    public override string SolvedText =>
        "Well done! Every lunch box is on the right desk: mango for Meera, chicken for Rohan, peanut butter for Priya - and the " +
        "veggie wrap for Aarav, with no peanuts for him! Gopal promises to bring an umbrella for the lunch boxes next time.";

    public override CastSpot[] Cast
    {
        get
        {
            var cast = new CastSpot[Children.Length];
            for (int i = 0; i < Children.Length; i++) cast[i] = new CastSpot(Children[i].name, Children[i].standing);
            return cast;
        }
    }

    // Set up the school for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each child says: these are the clues (in SchoolPuzzles/Resources/LunchMixUp)
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "I'm allergic to peanuts, so Mom never packs them!");
        Say(Person(scene, SchoolPeople.Priya), "priya", "I don't eat meat. I'm vegetarian!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "I asked for my favourite fruit today: mango!");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "I need lots of energy for cricket. Mom packs me a big sandwich... with chicken!");

        PutBackTask task = new GameObject("Lunch Box Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);

        // The desks (with name cards) and the lunch table
        var deskOf = new Dictionary<string, PutBackOutline>();
        var childAtDesk = new Dictionary<PutBackOutline, string>();
        foreach (Child child in Children)
        {
            PutBackOutline desk = BuildDesk(task, child);
            deskOf[child.name] = desk;
            childAtDesk[desk] = child.name;
        }
        BuildLunchTable();

        // The lunch boxes
        var lunchOf = new Dictionary<PutBackItem, Lunch>();
        for (int i = 0; i < TableOrder.Length; i++)
        {
            Lunch lunch = TableOrder[i];
            Child owner = System.Array.Find(Children, c => c.lunch == lunch);
            PutBackItem box = AddLunchBox(scene.game, task, lunch, i, deskOf[owner.name], owner);
            lunchOf[box] = lunch;
        }

        task.wrongPlaceTip = (box, desk) => WrongDeskTip(lunchOf[box], childAtDesk[desk]);
    }

    // One child's desk: a name card on it, and the clickable spot where their lunch box goes
    static PutBackOutline BuildDesk(PutBackTask task, Child child)
    {
        Vector3 top = SchoolBuilder.DeskTop(child.row, child.column);

        // A name card standing on the desk, facing the back of the classroom (where the player starts)
        Vector3 card = top + new Vector3(0.12f, 0.065f, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Name Card Stand Paper", card + new Vector3(0.02f, -0.035f, 0f), new Vector3(0.04f, 0.06f, 0.2f), Color.white, null, false, 0.2f);
        PlaceLabel.Make(null, "Name Card - " + child.name, card, Vector3.right, child.name.ToUpper(), NameCardColour, NameCardSize, 0.055f, out Renderer plate);

        PutBackOutline place = new GameObject("Place - " + child.name + "'s desk").AddComponent<PutBackOutline>();
        place.transform.position = top + new Vector3(0f, 0.1f, 0f);
        place.task = task;
        place.placeName = child.name + "'s desk";
        place.paint = new[] { plate };
        place.holdingPrompt = "Put {0} on " + child.name + "'s desk";
        place.emptyHandsPrompt = child.name + "'s desk";
        place.emptyHandsText = "This is " + child.name + "'s desk. Talk to " + child.name + " to find out what they eat, then bring their lunch box here!";
        place.Setup(new Vector3(0.6f, 0.4f, SchoolBuilder.DeskWidth + 0.05f), Vector3.zero);
        return place;
    }

    // The small table at the front where Gopal left the lunch boxes
    static void BuildLunchTable()
    {
        Transform table = new GameObject("Lunch Table").transform;
        table.position = LunchTableSpot;
        Shapes.Part(PrimitiveType.Cube, "Table Top", new Vector3(0f, TableHeight - 0.02f, 0f), new Vector3(TableSize.x, 0.04f, TableSize.y), TableWood, table, true, 0.35f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(x * (TableSize.x / 2f - 0.04f), (TableHeight - 0.04f) / 2f, z * (TableSize.y / 2f - 0.04f)), new Vector3(0.04f, TableHeight - 0.04f, 0.04f), TableWood * 0.85f, table, false, 0.3f);
    }

    // One lunch box on the lunch table (place i, from south to north), set up to be carried to its owner's desk
    static PutBackItem AddLunchBox(GameManager game, PutBackTask task, Lunch lunch, int i, PutBackOutline desk, Child owner)
    {
        // The box's front faces east (towards the classroom); its lid stands up at the back
        Quaternion facingRoom = Quaternion.Euler(0f, -90f, 0f);
        float along = -TableSize.y / 2f + 0.15f + i * 0.27f;
        GameObject holder = new GameObject("Lunch Box - " + lunch);
        holder.transform.SetPositionAndRotation(LunchTableSpot + new Vector3(0f, TableHeight + LunchBoxes.Size.y / 2f, along), facingRoom);
        LunchBoxes.Build(lunch, holder.transform);

        // Its spot on the owner's desk (the other end from the name card)
        Transform spot = new GameObject("Desk Spot").transform;
        spot.SetPositionAndRotation(SchoolBuilder.DeskTop(owner.row, owner.column) + new Vector3(0f, LunchBoxes.Size.y / 2f, -0.18f), facingRoom);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = LunchBoxes.NameOf(lunch);
        item.holdTip = "Inside: " + LunchBoxes.Inside(lunch) + ". Whose lunch is it? Click their desk!";
        item.home = desk;
        item.target = spot;
        item.task = task;
        item.Setup(LunchBoxes.Size + new Vector3(0.05f, 0.04f, 0.05f));
        desk.accepts.Add(item);

        item.step = new TaskStep(LunchBoxes.NameOf(lunch).Substring(4) + " (to " + owner.name + ")", HintFor(lunch));
        game.RegisterTaskStep(item.step);
        return item;
    }

    // Why that lunch box isn't that child's
    static string WrongDeskTip(Lunch lunch, string child)
    {
        if (lunch == Lunch.PeanutButter && child == SchoolPeople.Aarav) return "Uh-oh! That's a peanut butter sandwich - and Aarav can't eat peanuts!";
        if (lunch == Lunch.Chicken && child == SchoolPeople.Priya) return "Priya doesn't eat meat - and that's a chicken sandwich!";
        if (lunch == Lunch.Mango) return "Hmm, who asked for mango today? Ask everyone again!";
        return "Hmm, that doesn't sound like " + child + "'s lunch. What did " + child + " tell you? (Your notebook - press N - remembers what everyone said.)";
    }
}
