using System.Collections.Generic;
using UnityEngine;

// Kitchen puzzle 7: "Pack Away the Shopping!" - a task puzzle (not a mystery), a step up from "Put It Back!".
// Dad came home with the shopping, but his phone rang and he left the bags on the kitchen floor.
// The player puts all 8 things away in the right place: the fridge, the freezer, the fruit bowl, the food
// cupboard or the bread bin. There are no outlines to match: the player has to THINK where each thing belongs.
// The tricky ones: eggs (fridge), ice cream (the freezer, not the fridge) and bananas (the fruit bowl, not the fridge).
// The ice cream slowly "sweats" until it is in the freezer (just for fun: there is no time limit).
// Dad left the mess, so he is the "Culprit" only so that he blushes at the end.
public class ShoppingPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "Shopping/";

    // The five places where things are kept
    enum Place { Fridge, Freezer, FruitBowl, Cupboard, BreadBin }

    // ---------- Where the places are (the kitchen counter and the fridge are on the west wall) ----------
    static readonly Vector3 FridgeFront = new Vector3(-3.98f, 0f, -2.5f);            // just in front of the fridge door
    static readonly Vector3 FruitBowlSpot = new Vector3(-4.55f, 1f, 2.75f);
    static readonly Vector3 CupboardDoorSpot = new Vector3(-4.535f, 2.1f, -0.67f);   // the wall cupboard above the coffee machine
    const float CupboardDoorWidth = 0.6f;
    static readonly Vector3 BreadBinSpot = new Vector3(-4.62f, 0.91f, 0.2f);         // on the counter, between the coffee machine and the stove

    // ---------- Colours ----------
    static readonly Color BagPaper = new Color(0.72f, 0.55f, 0.36f);
    static readonly Color BreadBinRed = new Color(0.78f, 0.22f, 0.18f);
    static readonly Color BreadBinCream = new Color(0.95f, 0.9f, 0.78f);

    // Each thing: where it was left, which way it faces, where it belongs and its hint
    struct ShoppingThing
    {
        public Grocery thing;
        public Vector3 position;
        public float turn;
        public Place place;
        public string hint;
    }

    static readonly ShoppingThing[] Things =
    {
        new ShoppingThing { thing = Grocery.Milk, position = new Vector3(-2.88f, 0.25f, -3.22f), turn = 160f, place = Place.Fridge, hint = "Milk must stay cold - but not frozen." },
        new ShoppingThing { thing = Grocery.Cheese, position = new Vector3(-2.28f, 0.29f, -3.55f), turn = 165f, place = Place.Fridge, hint = "Cheese goes where the milk goes." },
        new ShoppingThing { thing = Grocery.Eggs, position = new Vector3(-1.95f, 0.05f, -3.8f), turn = 20f, place = Place.Fridge, hint = "Eggs are kept cold, next to the milk and the cheese." },
        new ShoppingThing { thing = Grocery.IceCream, position = new Vector3(-2.45f, 0.055f, -2.95f), turn = 0f, place = Place.Freezer, hint = "Ice cream must stay FROZEN. Look at the top part of the fridge." },
        new ShoppingThing { thing = Grocery.Apples, position = new Vector3(-2.11f, 0.31f, -3.58f), turn = 0f, place = Place.FruitBowl, hint = "Apples go in the fruit bowl on the counter." },
        new ShoppingThing { thing = Grocery.Bananas, position = new Vector3(-1.85f, 0.04f, -3.3f), turn = 30f, place = Place.FruitBowl, hint = "Bananas go brown in the fridge. Where does fruit live?" },
        new ShoppingThing { thing = Grocery.Cereal, position = new Vector3(-2.72f, 0.3f, -3.18f), turn = 165f, place = Place.Cupboard, hint = "Cereal is dry food: it goes in the cupboard above the coffee machine." },
        new ShoppingThing { thing = Grocery.Bread, position = new Vector3(-3.12f, 0.075f, -2.95f), turn = 40f, place = Place.BreadBin, hint = "Bread has its own box on the counter, next to the coffee machine." },
    };

    public override string Title => "Pack Away the Shopping!";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Things put away";

    public override string Story =>
        "Dad came home with the weekly shopping, but his phone rang and he left the bags on the kitchen floor. " +
        "The ice cream is starting to melt!\n\n" +
        "Put all 8 things away in the right place: the fridge, the freezer, the fruit bowl, the food cupboard or the " +
        "bread bin. Every place has a label. Click a thing to pick it up, then click the place where it belongs.\n\n" +
        "Think carefully: not everything that likes the cold goes in the fridge!";

    public override string Question => "Can you put all the shopping away?";

    // Not a mystery: Dad left the bags on the floor, so he is the one who blushes when it's all put away
    public override string Culprit => "Dad";

    public override string SolvedText =>
        "Well done! Everything is put away: cold food in the fridge, ice cream in the freezer, fruit in the bowl, " +
        "dry food in the cupboard and bread in the bread bin. Dad promises to put his phone away next time!";

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (the .wav files are in StarterPuzzles/Resources/Shopping)
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "Sorry! My phone rang and I left the shopping on the floor. Can you put it all away? Quick, before the ice cream melts!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "Bananas don't go in the fridge. They go all brown! Dad always says that.");
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I'll help! I could eat the ice cream, so it doesn't melt?");

        PutBackTask task = new GameObject("Shopping Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Where does it belong? Click that place to put it away!";

        // The five places
        var places = new Dictionary<Place, PutBackOutline>
        {
            [Place.Fridge] = MakeFridgePart(task, Place.Fridge),
            [Place.Freezer] = MakeFridgePart(task, Place.Freezer),
            [Place.FruitBowl] = MakeFruitBowl(task),
            [Place.Cupboard] = MakeCupboard(task),
            [Place.BreadBin] = MakeBreadBin(task),
        };

        // The shopping bags, and the things in them (and fallen out of them)
        BuildBags();
        var thingOf = new Dictionary<PutBackItem, Grocery>();
        var placeOf = new Dictionary<PutBackOutline, Place>();
        foreach (var pair in places) placeOf[pair.Value] = pair.Key;
        int fruitLanded = 0;
        foreach (ShoppingThing thing in Things)
        {
            PutBackItem item = AddThing(scene.game, task, thing, places[thing.place], ref fruitLanded);
            thingOf[item] = thing.thing;
        }

        // The tip when something goes in the wrong place
        task.wrongPlaceTip = (item, place) => WrongPlaceTip(item, thingOf[item], placeOf[place]);
    }

    // ================= The places =================

    // A place: its clickable area (a box in the kitchen), its glowing label and its messages
    static PutBackOutline MakePlace(PutBackTask task, string name, Vector3 centre, Vector3 boxSize, string placeName, Renderer label, string labelWords)
    {
        PutBackOutline place = new GameObject("Place - " + name).AddComponent<PutBackOutline>();
        place.transform.position = centre;
        place.task = task;
        place.placeName = placeName;
        place.paint = new[] { label };
        place.holdingPrompt = "Put {0} in " + placeName;
        place.emptyHandsPrompt = "What goes in " + placeName + "?";
        place.emptyHandsText = "This is " + placeName + ", for " + labelWords + ". Pick up something that belongs here, then click here!";
        place.Setup(boxSize, Vector3.zero);
        return place;
    }

    // The bottom part of the fridge (cold food) or its top part (the freezer, frozen food), each with a label
    static PutBackOutline MakeFridgePart(PutBackTask task, Place which)
    {
        bool freezer = which == Place.Freezer;
        Vector3 centre = FridgeFront + new Vector3(0f, freezer ? 1.65f : 0.7f, 0f);
        Vector3 labelSpot = new Vector3(-4.035f, freezer ? 1.92f : 1.05f, -2.55f);
        Renderer label = freezer
            ? Label(null, "Freezer Label", labelSpot, Vector3.right, "FROZEN FOOD", new Color(0.15f, 0.25f, 0.6f), Icon.Snowflakes)
            : Label(null, "Fridge Label", labelSpot, Vector3.right, "COLD FOOD", new Color(0.25f, 0.55f, 0.9f), Icon.Snowflake);
        PutBackOutline place = MakePlace(task, freezer ? "Freezer" : "Fridge", centre, new Vector3(0.12f, freezer ? 0.6f : 1.15f, 0.78f),
            freezer ? "the freezer" : "the fridge", label, freezer ? "FROZEN FOOD (it must stay frozen)" : "COLD FOOD (it must stay cold)");
        return place;
    }

    // The fruit bowl on the counter, with a little "FRUIT" card standing behind it
    static PutBackOutline MakeFruitBowl(PutBackTask task)
    {
        Renderer label = Label(null, "Fruit Label", new Vector3(-4.82f, 1.1f, 2.75f), Vector3.right, "FRUIT", new Color(0.3f, 0.62f, 0.3f), Icon.Apple);
        Shapes.Part(PrimitiveType.Cube, "Label Stand Paint", new Vector3(-4.825f, 0.975f, 2.75f), new Vector3(0.012f, 0.13f, 0.012f), new Color(0.3f, 0.3f, 0.3f), null, false, 0.3f);
        return MakePlace(task, "Fruit Bowl", FruitBowlSpot, new Vector3(0.45f, 0.25f, 0.45f), "the fruit bowl", label, "FRUIT");
    }

    // The wall cupboard above the coffee machine: its door swings open for a moment when something goes in
    static PutBackOutline MakeCupboard(PutBackTask task)
    {
        // A hinge on the door's left edge, carrying the existing door and its handle
        Transform hinge = new GameObject("Cupboard Door Hinge").transform;
        hinge.position = CupboardDoorSpot + new Vector3(0f, 0f, -CupboardDoorWidth / 2f);
        MoveOntoHinge(hinge, "Cupboard Door", CupboardDoorSpot);
        MoveOntoHinge(hinge, "Handle", CupboardDoorSpot + new Vector3(0.02f, -0.24f, 0.22f));

        Renderer label = Label(hinge, "Cupboard Label", hinge.InverseTransformPoint(new Vector3(-4.515f, 2.25f, -0.67f)), Vector3.right, "DRY FOOD", new Color(0.72f, 0.45f, 0.2f), Icon.Box);
        PutBackOutline place = MakePlace(task, "Food Cupboard", CupboardDoorSpot + new Vector3(0.06f, 0f, 0f), new Vector3(0.12f, 0.62f, 0.6f), "the food cupboard", label, "DRY FOOD (like cereal and pasta)");
        place.door = hinge;
        place.doorOpenTurn = new Vector3(0f, 70f, 0f);
        place.Setup(new Vector3(0.12f, 0.62f, 0.6f), Vector3.zero); // again, so it remembers the door's closed position
        return place;
    }

    // Find the kitchen's part with this name nearest to "near", and fix it onto the hinge (so it swings with it)
    static void MoveOntoHinge(Transform hinge, string partName, Vector3 near)
    {
        GameObject counter = GameObject.Find("Kitchen Counter");
        if (counter == null) return;
        Transform best = null;
        float bestDistance = 0.1f;
        foreach (Transform part in counter.transform)
        {
            if (part.name != partName) continue;
            float distance = Vector3.Distance(part.position, near);
            if (distance < bestDistance) { bestDistance = distance; best = part; }
        }
        if (best != null) best.SetParent(hinge, true);
    }

    // A red-and-cream bread bin on the counter, with a lid that lifts for a moment when bread goes in
    static PutBackOutline MakeBreadBin(PutBackTask task)
    {
        Transform bin = new GameObject("Bread Bin").transform;
        bin.position = BreadBinSpot;
        Shapes.Part(PrimitiveType.Cube, "Bread Bin Tin", new Vector3(0f, 0.11f, 0f), new Vector3(0.32f, 0.22f, 0.42f), BreadBinCream, bin, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Bread Bin Stripe Tin", new Vector3(0.161f, 0.05f, 0f), new Vector3(0.002f, 0.03f, 0.42f), BreadBinRed, bin, false, 0.5f);

        Transform lid = new GameObject("Bread Bin Lid Hinge").transform;
        lid.SetParent(bin, false);
        lid.localPosition = new Vector3(-0.16f, 0.22f, 0f);   // the lid is hinged at the back
        Shapes.Part(PrimitiveType.Cube, "Bread Bin Lid Tin", new Vector3(0.17f, 0.012f, 0f), new Vector3(0.34f, 0.025f, 0.44f), BreadBinRed, lid, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Bread Bin Knob Tin", new Vector3(0.32f, 0.03f, 0f), new Vector3(0.02f, 0.02f, 0.08f), Color.white, lid, false, 0.6f);

        Renderer label = Label(bin, "Bread Label", new Vector3(0.163f, 0.12f, 0f), Vector3.right, "BREAD", BreadBinRed, Icon.Loaf);
        PutBackOutline place = MakePlace(task, "Bread Bin", BreadBinSpot + new Vector3(0f, 0.13f, 0f), new Vector3(0.38f, 0.3f, 0.46f), "the bread bin", label, "BREAD");
        place.door = lid;
        place.doorOpenTurn = new Vector3(0f, 0f, 60f);
        place.Setup(new Vector3(0.38f, 0.3f, 0.46f), Vector3.zero);
        return place;
    }

    // ---------- Labels: a coloured sign with a little picture and a word ----------
    enum Icon { Snowflake, Snowflakes, Apple, Box, Loaf }

    // Make a label facing "outward", and return its sign (it glows while the player holds something)
    static readonly Vector2 LabelSize = new Vector2(0.34f, 0.12f);
    static Renderer Label(Transform parent, string name, Vector3 spot, Vector3 outward, string words, Color colour, Icon icon)
    {
        Transform sign = PlaceLabel.Make(parent, name, spot, outward, words, colour, LabelSize, words.Length > 6 ? 0.036f : 0.05f, out Renderer plate);
        DrawIcon(sign, icon, PlaceLabel.IconSpot(LabelSize));
        return plate;
    }

    // The little picture on a label
    static void DrawIcon(Transform sign, Icon icon, Vector3 at)
    {
        switch (icon)
        {
            case Icon.Snowflake:
            case Icon.Snowflakes:
                int flakes = icon == Icon.Snowflakes ? 2 : 1;
                for (int f = 0; f < flakes; f++)
                {
                    Vector3 centre = at + new Vector3(flakes == 2 ? (f == 0 ? -0.02f : 0.025f) : 0f, flakes == 2 ? (f == 0 ? 0.02f : -0.02f) : 0f, 0f);
                    float size = flakes == 2 ? 0.045f : 0.07f;
                    for (int arm = 0; arm < 3; arm++)
                        Shapes.Part(PrimitiveType.Cube, "Snowflake Paint", centre, new Vector3(size, 0.008f, 0.003f), Color.white, new Vector3(0f, 0f, arm * 60f), sign, false, 0.3f);
                }
                break;
            case Icon.Apple:
                Shapes.Part(PrimitiveType.Sphere, "Apple Paint", at, new Vector3(0.06f, 0.06f, 0.004f), new Color(0.9f, 0.15f, 0.15f), sign, false, 0.4f);
                Shapes.Part(PrimitiveType.Sphere, "Leaf Paint", at + new Vector3(0.015f, 0.035f, -0.001f), new Vector3(0.025f, 0.014f, 0.004f), new Color(0.5f, 0.85f, 0.3f), new Vector3(0f, 0f, 30f), sign, false, 0.4f);
                break;
            case Icon.Box:
                Shapes.Part(PrimitiveType.Cube, "Box Paint", at, new Vector3(0.05f, 0.07f, 0.004f), new Color(1f, 0.8f, 0.25f), sign, false, 0.4f);
                Shapes.Part(PrimitiveType.Cube, "Box Label Paint", at + new Vector3(0f, 0.01f, -0.001f), new Vector3(0.035f, 0.02f, 0.004f), Color.white, sign, false, 0.4f);
                break;
            case Icon.Loaf:
                Shapes.Part(PrimitiveType.Sphere, "Loaf Paint", at, new Vector3(0.075f, 0.045f, 0.004f), new Color(0.85f, 0.6f, 0.3f), sign, false, 0.4f);
                break;
        }
    }

    // ================= The shopping =================

    // Two paper shopping bags on the floor near the fridge
    static void BuildBags()
    {
        Transform bags = new GameObject("Shopping Bags").transform;
        Vector3[] spots = { new Vector3(-2.8f, 0f, -3.2f), new Vector3(-2.2f, 0f, -3.56f) };
        for (int i = 0; i < spots.Length; i++)
        {
            Transform bag = new GameObject("Shopping Bag").transform;
            bag.SetParent(bags, false);
            bag.position = spots[i];
            bag.rotation = Quaternion.Euler(0f, i * 25f - 10f, 0f);
            // Four paper sides and a bottom (open at the top, so you can see the shopping in it)
            for (int side = -1; side <= 1; side += 2)
            {
                Shapes.Part(PrimitiveType.Cube, "Shopping Bag Paper", new Vector3(side * 0.16f, 0.15f, 0f), new Vector3(0.008f, 0.3f, 0.2f), BagPaper, bag, false, 0.1f);
                Shapes.Part(PrimitiveType.Cube, "Shopping Bag Paper", new Vector3(0f, 0.15f, side * 0.1f), new Vector3(0.32f, 0.3f, 0.008f), BagPaper, bag, false, 0.1f);
            }
            Shapes.Part(PrimitiveType.Cube, "Shopping Bag Paper", new Vector3(0f, 0.004f, 0f), new Vector3(0.32f, 0.008f, 0.2f), BagPaper * 0.9f, bag, false, 0.1f);
        }
    }

    // One thing from the shopping: built where it was left, and set up to be picked up and put away
    static PutBackItem AddThing(GameManager game, PutBackTask task, ShoppingThing thing, PutBackOutline place, ref int fruitLanded)
    {
        GameObject holder = new GameObject("Shopping - " + Groceries.NameOf(thing.thing));
        holder.transform.SetPositionAndRotation(thing.position, Quaternion.Euler(0f, thing.turn, 0f));
        Groceries.Build(thing.thing, holder.transform);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = Groceries.NameOf(thing.thing);
        item.home = place;
        item.task = task;
        item.Setup(Groceries.SizeOf(thing.thing) + new Vector3(0.05f, 0.05f, 0.05f));
        place.accepts.Add(item);

        // Fruit lands in the fruit bowl, where you can see it; everything else goes inside its place and disappears
        if (thing.place == Place.FruitBowl)
        {
            Transform landing = new GameObject("Fruit Landing Spot").transform;
            landing.position = FruitBowlSpot + (fruitLanded++ == 0 ? new Vector3(0.05f, 0.06f, -0.07f) : new Vector3(-0.04f, 0.08f, 0.07f));
            landing.rotation = Quaternion.Euler(0f, fruitLanded * 40f, 0f);
            item.target = landing;
        }
        else
        {
            item.target = place.transform; // flies to the door, then goes inside
            item.hideOnArrival = true;
        }

        // The ice cream slowly melts until it is in the freezer
        if (thing.thing == Grocery.IceCream) holder.AddComponent<MeltingTub>().item = item;

        // Putting this thing away is one step of the task
        item.step = new TaskStep(item.itemName, thing.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }

    // ================= Tips =================

    // Why a thing doesn't belong in that place
    static string WrongPlaceTip(PutBackItem item, Grocery thing, Place place)
    {
        bool staysCold = thing == Grocery.Milk || thing == Grocery.Cheese || thing == Grocery.Eggs;
        bool fruit = thing == Grocery.Apples || thing == Grocery.Bananas;
        string name = item.itemName;

        if (thing == Grocery.IceCream && place == Place.Fridge) return "Brrr! Ice cream would melt in the fridge. It needs somewhere even colder!";
        if (thing == Grocery.IceCream) return "Oh no, the ice cream would melt there! It must stay frozen.";
        if (thing == Grocery.Bananas && place == Place.Fridge) return "Bananas go brown in the fridge! Where does fruit live?";
        if (staysCold && place == Place.Freezer) return "Oh no, " + name + " would freeze solid in there! It only needs to stay cold, not frozen.";
        if (staysCold) return "Oh no, " + name + " would go bad there - it needs to stay cold!";
        if (fruit) return Capitalised(name) + " don't belong there. Fruit lives in the fruit bowl on the counter!";
        if (place == Place.Fridge || place == Place.Freezer) return "Brrr! " + Capitalised(name) + " doesn't need to be kept cold.";
        return "Hmm, " + name + " doesn't belong there. " + item.step.hint;
    }

    // "the ice cream" -> "The ice cream"
    static string Capitalised(string text) => string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0]) + text.Substring(1);
}
