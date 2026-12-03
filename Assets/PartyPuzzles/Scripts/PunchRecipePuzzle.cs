using System.Collections.Generic;
using UnityEngine;

// Party puzzle 10: "Dadi's Rainbow Punch" - a medium task puzzle (not a mystery), after the medium mysteries.
// Dadi is busy with the cake, so she asks the player to make her famous rainbow punch: the five ingredients must go
// into the big glass jug IN THE ORDER of her recipe card (the new twist: order matters). The ingredients are around
// the house; the jug fills up with a new coloured layer each time. An ingredient out of order wobbles and stays in
// the player's hand (and costs a star). Nobody did anything wrong here, so nobody blushes: everyone just smiles.
public class PunchRecipePuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PunchRecipe/";

    // The ingredients, in the order of the recipe
    enum Ingredient { Ice, OrangeJuice, Mango, Lemonade, Mint }

    // ---------- The jug and the recipe card, on the party table ----------
    static readonly Vector3 JugSpot = PartyBuilder.PartyTableTop + new Vector3(-0.25f, 0f, 0f);
    static readonly Vector3 RecipeCardSpot = PartyBuilder.PartyTableTop + new Vector3(0.2f, 0.004f, -0.12f);
    const float JugRadius = 0.11f, JugHeight = 0.34f;
    static readonly Color JugGlass = new Color(0.85f, 0.95f, 1f);

    // Each ingredient: its name, where it is, the colour of its layer in the jug, how thick that layer is, and its hint
    struct Step
    {
        public Ingredient ingredient;
        public string name;
        public Vector3 spot;
        public Color layer;
        public float layerHeight;
        public string hint;
    }

    static readonly Step[] Recipe =
    {
        new Step { ingredient = Ingredient.Ice, name = "the ice cubes", spot = PartyBuilder.FreezerSpot + new Vector3(-0.07f, 0.86f, 0f),
            layer = new Color(0.8f, 0.92f, 1f), layerHeight = 0.06f, hint = "Step 1: the ice cubes - they're in the freezer (its door is open, in the dining room)." },
        new Step { ingredient = Ingredient.OrangeJuice, name = "the orange juice", spot = PartyBuilder.SideboardTop + new Vector3(-0.25f, 0.11f, 0f),
            layer = new Color(1f, 0.55f, 0.1f), layerHeight = 0.08f, hint = "Step 2: the orange juice - it's on the sideboard, between the snack bowls." },
        new Step { ingredient = Ingredient.Mango, name = "the mango slices", spot = new Vector3(4f, F + 0.98f, 0.18f),
            layer = new Color(1f, 0.8f, 0.15f), layerHeight = 0.07f, hint = "Step 3: the mango slices - they're on the dining-room window sill." },
        new Step { ingredient = Ingredient.Lemonade, name = "the lemonade", spot = new Vector3(-2.55f, F + 0.55f, -0.6f),
            layer = new Color(1f, 0.97f, 0.65f), layerHeight = 0.07f, hint = "Step 4: the lemonade - it's on the cool box, out on the porch." },
        new Step { ingredient = Ingredient.Mint, name = "the mint leaves", spot = new Vector3(-0.6f, F + 0.99f, 8.82f),
            layer = new Color(0.35f, 0.75f, 0.35f), layerHeight = 0.025f, hint = "Step 5: the mint leaves - they're on the living-room window sill, next to the tall plant." },
    };

    const string RecipeText =
        "DADI'S RAINBOW PUNCH\n1. Ice cubes\n2. Orange juice\n3. Mango slices\n4. Lemonade\n5. Mint on top!";

    public override string Title => "Dadi's Rainbow Punch";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Recipe steps done";

    public override string Story =>
        "Dadi is famous for her rainbow party punch, but she's busy with the birthday cake. \"Can you make it for me? " +
        "Follow my recipe EXACTLY, step by step!\"\n\n" +
        "Her recipe card is on the party table, next to the big glass jug. Read it, then find the five ingredients around " +
        "the house and put them in the jug IN THE RIGHT ORDER. Click an ingredient to pick it up, then click the jug.\n\n" +
        "Watch the jug fill up like a rainbow!";

    public override string Question => "Can you make Dadi's rainbow punch?";

    // Nobody did anything wrong (Mom isn't even in this scene), so nobody blushes at the end: everyone just smiles
    public override string Culprit => PartyPeople.Mom;

    public override string SolvedText =>
        "Well done! Ice, orange juice, mango, lemonade and mint on top: Dadi's rainbow punch is perfect - a stripe of every colour! " +
        "Dadi says it's even better than hers, and everyone raises a glass to Meera.";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Dadi, ByTheCake),
        new CastSpot(PartyPeople.Rohan, DiningByWindow),
        new CastSpot(PartyPeople.Meera, ByTheTv),
        new CastSpot(PartyPeople.Aarav, BySofa),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in PartyPuzzles/Resources/PunchRecipe)
        Say(Person(scene, PartyPeople.Dadi), "dadi", "My secret? Always the ice first, and the mint last! My recipe card is next to the jug.");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "Can I add chocolate? No? Okay...");
        Say(Person(scene, PartyPeople.Meera), "meera", "It's my birthday punch - it has to be perfect!");
        Say(Person(scene, PartyPeople.Aarav), "aarav", "Is it ready yet? I'm SO thirsty!");

        // The freezer stands open (for the ice), with its ice cream put away for later
        PartyBuilder.OpenFreezer(75f);
        PartyBuilder.IceCreams.gameObject.SetActive(false);
        BuildCoolBox();

        PutBackTask task = new GameObject("Punch Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Is it the next step of the recipe? Then click the jug on the party table!";

        // The jug (with its layers, hidden until each ingredient goes in) and the recipe card
        GameObject[] layers;
        PutBackOutline jug = BuildJug(task, out layers);
        BuildRecipeCard();

        // The ingredients, added to the jug's list in the recipe's order
        var nameOf = new Dictionary<PutBackItem, string>();
        for (int i = 0; i < Recipe.Length; i++)
        {
            GameObject layer = layers[i];
            PutBackItem item = AddIngredient(scene.game, task, Recipe[i], jug);
            item.landed = () => layer.SetActive(true); // a new rainbow stripe in the jug
            nameOf[item] = Recipe[i].name;
        }

        // The tip when something goes in too early (or too late)
        task.wrongPlaceTip = (item, place) =>
        {
            PutBackItem next = place.NextInOrder;
            string nextName = next != null ? nameOf[next] : "nothing";
            return "Wait! Dadi's recipe says " + nextName + " must go in next, not " + item.itemName + ". Check the recipe card!";
        };
    }

    // ================= The jug, the recipe card and the cool box =================

    // A big glass jug with a handle; inside it, five coloured layers (hidden until their ingredient goes in)
    static PutBackOutline BuildJug(PutBackTask task, out GameObject[] layers)
    {
        Transform jug = new GameObject("Punch Jug").transform;
        jug.position = JugSpot;
        GameObject glass = Shapes.Part(PrimitiveType.Cylinder, "Jug Glass", new Vector3(0f, JugHeight / 2f, 0f), new Vector3(JugRadius * 2f, JugHeight / 2f, JugRadius * 2f), JugGlass, jug, false, 0.95f);
        Shapes.SeeThrough(glass, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Jug Handle Glass", new Vector3(JugRadius + 0.04f, JugHeight * 0.55f, 0f), new Vector3(0.025f, JugHeight * 0.55f, 0.04f), JugGlass * 0.9f, jug, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Jug Spout Glass", new Vector3(-JugRadius - 0.01f, JugHeight - 0.02f, 0f), new Vector3(0.04f, 0.02f, 0.05f), JugGlass * 0.9f, jug, false, 0.9f);

        // The layers, one on top of the other, from the bottom of the jug
        layers = new GameObject[Recipe.Length];
        float y = 0.01f;
        for (int i = 0; i < Recipe.Length; i++)
        {
            float h = Recipe[i].layerHeight;
            Transform layer = new GameObject("Punch Layer - " + Recipe[i].ingredient).transform;
            layer.SetParent(jug, false);
            layer.localPosition = new Vector3(0f, y + h / 2f, 0f);
            GameObject drink = Shapes.Part(PrimitiveType.Cylinder, "Punch Juice", Vector3.zero, new Vector3(JugRadius * 1.85f, h / 2f, JugRadius * 1.85f), Recipe[i].layer, layer, false, 0.7f);
            Shapes.SeeThrough(drink, 0.85f);
            DecorateLayer(layer, Recipe[i].ingredient, h);
            layer.gameObject.SetActive(false);
            layers[i] = layer.gameObject;
            y += h;
        }

        PutBackOutline place = new GameObject("Place - the punch jug").AddComponent<PutBackOutline>();
        place.transform.position = JugSpot + new Vector3(0f, JugHeight / 2f, 0f);
        place.task = task;
        place.inOrder = true;
        place.placeName = "the punch jug";
        place.paint = new[] { glass.GetComponent<Renderer>() };
        place.holdingPrompt = "Put {0} in the jug";
        place.emptyHandsPrompt = "The punch jug";
        place.emptyHandsText = "This is the punch jug. Read Dadi's recipe card next to it, then bring the ingredients one by one, in order!";
        place.Setup(new Vector3(0.35f, JugHeight + 0.15f, 0.35f), Vector3.zero);
        return place;
    }

    // Little extras that make each layer look like its ingredient: ice cubes, mango bits, bubbles, mint leaves
    static void DecorateLayer(Transform layer, Ingredient ingredient, float height)
    {
        switch (ingredient)
        {
            case Ingredient.Ice:
                for (int i = 0; i < 5; i++)
                    Shapes.Part(PrimitiveType.Cube, "Ice Cube Glass", Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0.05f, 0f, 0f), Vector3.one * 0.035f, Color.white, new Vector3(i * 20f, i * 35f, 0f), layer, false, 0.95f);
                break;
            case Ingredient.Mango:
                for (int i = 0; i < 4; i++)
                    Shapes.Part(PrimitiveType.Cube, "Mango Fruit", Quaternion.Euler(0f, i * 90f + 30f, 0f) * new Vector3(0.06f, 0f, 0f), Vector3.one * 0.028f, new Color(1f, 0.62f, 0.1f), new Vector3(0f, i * 25f, 0f), layer, false, 0.6f);
                break;
            case Ingredient.Lemonade:
                for (int i = 0; i < 8; i++)
                    Shapes.Part(PrimitiveType.Sphere, "Bubble Glass", Quaternion.Euler(0f, i * 45f, 0f) * new Vector3(0.07f, (i % 3 - 1) * height * 0.3f, 0f), Vector3.one * 0.012f, Color.white, layer, false, 0.9f);
                break;
            case Ingredient.Mint:
                for (int i = 0; i < 4; i++)
                    Shapes.Part(PrimitiveType.Sphere, "Mint Leaves", Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0.04f, height / 2f, 0f), new Vector3(0.05f, 0.008f, 0.03f), new Color(0.25f, 0.65f, 0.25f), new Vector3(0f, i * 90f, 0f), layer, false, 0.4f);
                break;
        }
    }

    // Dadi's recipe card lying on the table next to the jug (readable, and it shows the recipe when clicked)
    static void BuildRecipeCard()
    {
        Transform card = SchoolProps.FlatOn(null, "Recipe Card", RecipeCardSpot, 0f); // its top points north: read from the south side
        Shapes.Part(PrimitiveType.Cube, "Recipe Card Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.3f, 0.24f, 0.003f), new Color(1f, 0.96f, 0.85f), card, false, 0.1f);
        SchoolProps.Write(card, RecipeText, Vector2.zero, 0.026f, new Color(0.55f, 0.15f, 0.25f));

        ReadableSign sign = new GameObject("Recipe Card Reader").AddComponent<ReadableSign>();
        sign.transform.position = RecipeCardSpot + new Vector3(0f, 0.03f, 0f);
        sign.Setup("Read Dadi's recipe card", RecipeText.Replace("\n", "   "), new Vector3(0.32f, 0.08f, 0.26f), Vector3.zero);
    }

    // A blue cool box on the porch (the lemonade stands on its lid)
    static void BuildCoolBox()
    {
        Vector3 spot = new Vector3(-2.55f, F, -0.6f);
        Color box = new Color(0.2f, 0.45f, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Cool Box", spot + new Vector3(0f, 0.18f, 0f), new Vector3(0.5f, 0.36f, 0.34f), box, null, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Cool Box Lid", spot + new Vector3(0f, 0.38f, 0f), new Vector3(0.52f, 0.04f, 0.36f), Color.white, null, false, 0.5f);
    }

    // ================= The ingredients =================

    // One ingredient where it is kept; it goes into the jug (and disappears) when it is its turn
    static PutBackItem AddIngredient(GameManager game, PutBackTask task, Step step, PutBackOutline jug)
    {
        GameObject holder = new GameObject("Ingredient - " + step.name);
        holder.transform.position = step.spot;
        Vector3 size = BuildIngredient(step.ingredient, holder.transform);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = step.name;
        item.home = jug;
        item.target = jug.transform; // flies to the top of the jug...
        item.hideOnArrival = true;   // ...and goes in
        item.task = task;
        item.Setup(size + new Vector3(0.06f, 0.06f, 0.06f));
        jug.accepts.Add(item);

        item.step = new TaskStep(step.name, step.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }

    // The look of each ingredient (centred on its holder). Returns its size.
    static Vector3 BuildIngredient(Ingredient ingredient, Transform p)
    {
        switch (ingredient)
        {
            case Ingredient.Ice: // a tray of ice cubes
                Shapes.Part(PrimitiveType.Cube, "Ice Tray Paint", new Vector3(0f, -0.015f, 0f), new Vector3(0.2f, 0.03f, 0.12f), new Color(0.55f, 0.8f, 0.95f), p, false, 0.5f);
                for (int i = 0; i < 6; i++)
                    Shapes.Part(PrimitiveType.Cube, "Ice Cube Glass", new Vector3(-0.065f + (i % 3) * 0.065f, 0.01f, (i / 3) * 0.05f - 0.025f), Vector3.one * 0.035f, Color.white, p, false, 0.95f);
                return new Vector3(0.2f, 0.06f, 0.12f);
            case Ingredient.OrangeJuice: // a carton of orange juice
                Shapes.Part(PrimitiveType.Cube, "Juice Carton Paper", new Vector3(0f, -0.02f, 0f), new Vector3(0.08f, 0.18f, 0.08f), new Color(1f, 0.6f, 0.15f), p, false, 0.3f);
                Shapes.Part(PrimitiveType.Cube, "Juice Carton Paper", new Vector3(0f, 0.085f, 0f), new Vector3(0.056f, 0.056f, 0.08f), new Color(1f, 0.6f, 0.15f), new Vector3(0f, 0f, 45f), p, false, 0.3f);
                Transform face = SchoolProps.OnSurface(p, "Juice Words", new Vector3(0f, -0.02f, -0.041f), Vector3.back);
                SchoolProps.Write(face, "ORANGE", Vector2.zero, 0.018f, Color.white);
                return new Vector3(0.09f, 0.22f, 0.09f);
            case Ingredient.Mango: // a little bowl of mango slices
                Shapes.Part(PrimitiveType.Sphere, "Snack Bowl", new Vector3(0f, -0.015f, 0f), new Vector3(0.16f, 0.06f, 0.16f), Color.white, p, false, 0.7f);
                for (int i = 0; i < 4; i++)
                    Shapes.Part(PrimitiveType.Sphere, "Mango Fruit", new Vector3(-0.035f + (i % 2) * 0.07f, 0.015f, (i / 2) * 0.05f - 0.025f), new Vector3(0.06f, 0.02f, 0.03f), new Color(1f, 0.65f, 0.15f), new Vector3(0f, i * 35f, 0f), p, false, 0.6f);
                return new Vector3(0.17f, 0.07f, 0.17f);
            case Ingredient.Lemonade: // a fizzy lemonade bottle
                GameObject bottle = Shapes.Part(PrimitiveType.Cylinder, "Lemonade Bottle", new Vector3(0f, -0.03f, 0f), new Vector3(0.07f, 0.09f, 0.07f), new Color(0.9f, 1f, 0.75f), p, false, 0.95f);
                Shapes.SeeThrough(bottle, 0.6f);
                Shapes.Part(PrimitiveType.Cylinder, "Lemonade Bottle", new Vector3(0f, 0.09f, 0f), new Vector3(0.03f, 0.04f, 0.03f), new Color(0.9f, 1f, 0.75f), p, false, 0.95f);
                Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", new Vector3(0f, 0.135f, 0f), new Vector3(0.033f, 0.008f, 0.033f), new Color(1f, 0.85f, 0.1f), p, false, 0.6f);
                Shapes.Part(PrimitiveType.Cylinder, "Lemonade Label", new Vector3(0f, -0.03f, 0f), new Vector3(0.072f, 0.025f, 0.072f), new Color(1f, 0.85f, 0.1f), p, false, 0.3f);
                return new Vector3(0.08f, 0.29f, 0.08f);
            default: // a small pot of fresh mint
                Shapes.Part(PrimitiveType.Cylinder, "Plant Pot", new Vector3(0f, -0.04f, 0f), new Vector3(0.09f, 0.035f, 0.09f), new Color(0.76f, 0.42f, 0.26f), p, false, 0.2f);
                for (int i = 0; i < 6; i++)
                    Shapes.Part(PrimitiveType.Sphere, "Mint Leaves", Quaternion.Euler(0f, i * 60f, 0f) * new Vector3(0.025f, 0.01f + (i % 2) * 0.025f, 0f), new Vector3(0.045f, 0.02f, 0.03f), new Color(0.3f, 0.7f, 0.3f), new Vector3(0f, i * 60f, 20f), p, false, 0.4f);
                return new Vector3(0.12f, 0.12f, 0.12f);
        }
    }
}
