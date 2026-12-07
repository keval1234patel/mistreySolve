using UnityEngine;

// Party puzzle 7 (medium): the freezer door was left open and all the ice cream melted!
// Mom was rushing to cool the drinks: she took the ice packs out to the cool box and forgot to shut the door.
// Three clues point at her (the cool box full of the freezer's ice packs, her own note, her wet sleeves) and
// one is a trick: Aarav's chocolate ice-cream moustache (he had one ice cream earlier - with permission).
public class MeltedIceCreamPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "MeltedIceCream/";

    static readonly Color[] Flavours = { new Color(0.98f, 0.9f, 0.75f), new Color(0.97f, 0.65f, 0.75f), new Color(0.5f, 0.32f, 0.2f) };
    static readonly Color IcePackBlue = new Color(0.4f, 0.75f, 1f);
    static readonly Color WaterDrops = new Color(0.65f, 0.8f, 0.95f);
    static readonly Color Chocolate = new Color(0.32f, 0.18f, 0.08f);

    public override string Title => "The Melted Ice Cream";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Oh no! Somebody left the freezer door open, and all the birthday ice cream has melted into big puddles!\n\n" +
        "Who left it open? Find all 4 clues - but be careful, one clue is a trick!";

    public override string Question => "Who left the freezer open?";

    public override string Culprit => PartyPeople.Mom;

    public override string SolvedText =>
        "Correct! Mom was rushing to keep the drinks cold. She grabbed the ice packs from the freezer for the cool box - " +
        "and forgot to shut the door! Her wet sleeves and her own note give her away. Busy, busy Mom!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Aarav: return "Not Aarav! He had ONE ice cream earlier - with permission. He didn't take the ice packs.";
            case PartyPeople.Dad: return "Not Dad! He was saving the ice cream for after the cake.";
            case PartyPeople.Dadi: return "Not Dadi! She was in the dining room, telling stories.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Mom, OnThePorch),
        new CastSpot(PartyPeople.Aarav, ByTheTv),
        new CastSpot(PartyPeople.Dad, BehindTheChairs),
        new CastSpot(PartyPeople.Dadi, DiningByArch),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BuildMeltedFreezer();

        // What each person says (in PartyPuzzles/Resources/MeltedIceCream)
        Say(Person(scene, PartyPeople.Mom), "mom", "I've been so busy! Drinks, plates, balloons... I haven't stopped all day!");
        Say(Person(scene, PartyPeople.Aarav), "aarav", "I only had ONE ice cream. Meera's mom said I could!");
        Say(Person(scene, PartyPeople.Dad), "dad", "The ice cream was for after the cake. Now it's ice cream soup!");
        Say(Person(scene, PartyPeople.Dadi), "dadi", "In my day, we kept ice cream in a box of ice. It never melted!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildCoolBoxClue();
        BuildNoteClue();
        BuildWetSleevesClue(scene);
        BuildMoustacheClue(scene);
    }

    // The freezer standing open: the tubs inside have melted and dripped into puddles on the shelves and the floor
    static void BuildMeltedFreezer()
    {
        PartyBuilder.OpenFreezer(80f);
        PartyBuilder.IceCreams.gameObject.SetActive(false);
        Vector3 spot = PartyBuilder.FreezerSpot;
        Transform melted = new GameObject("Melted Ice Cream").transform;
        for (int shelf = 0; shelf < 3; shelf++)
        {
            float y = F + 0.35f + shelf * 0.45f;
            for (int t = 0; t < 2; t++)
            {
                Color flavour = Flavours[(shelf + t) % 3];
                Vector3 tub = new Vector3(spot.x - 0.08f, y + 0.05f, spot.z - 0.13f + t * 0.26f);
                Shapes.Part(PrimitiveType.Cylinder, "Ice Cream Tub", tub, new Vector3(0.18f, 0.045f, 0.18f), Color.white, melted, false, 0.5f);
                Shapes.Part(PrimitiveType.Cylinder, "Melted Ice Cream", tub + Vector3.up * 0.04f, new Vector3(0.17f, 0.004f, 0.17f), flavour, melted, false, 0.9f);
                Shapes.Part(PrimitiveType.Capsule, "Ice Cream Drip", tub + new Vector3(-0.1f, -0.04f, 0f), new Vector3(0.02f, 0.05f, 0.02f), flavour, melted, false, 0.9f);
            }
        }
        // Puddles of melted ice cream on the floor in front of the freezer
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Ice Cream Puddle", new Vector3(spot.x - 0.55f - i * 0.18f, F + 0.004f, spot.z - 0.2f + i * 0.2f), new Vector3(0.5f - i * 0.1f, 0.002f, 0.4f - i * 0.08f), Flavours[i], melted, false, 0.9f);
    }

    // Clue 1: the cool box on the porch, full of drinks and the blue ice packs from the freezer
    static void BuildCoolBoxClue()
    {
        Vector3 spot = new Vector3(-2.55f, F, -0.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cool Box", null, spot, new Vector3(0.6f, 0.55f, 0.45f), new Vector3(0f, 0.2f, 0f));
        Color box = new Color(0.2f, 0.45f, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Cool Box", new Vector3(0f, 0.16f, 0f), new Vector3(0.5f, 0.32f, 0.34f), box, clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Cool Box Lid", new Vector3(0f, 0.38f, 0.2f), new Vector3(0.52f, 0.04f, 0.34f), Color.white, new Vector3(-70f, 0f, 0f), clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Cool Box Inside", new Vector3(0f, 0.315f, 0f), new Vector3(0.46f, 0.01f, 0.3f), new Color(0.85f, 0.92f, 0.98f), clue, false, 0.3f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Drink Can", new Vector3(-0.15f + i * 0.1f, 0.34f, -0.06f), new Vector3(0.065f, 0.03f, 0.065f), PartyProps.PartyColors[i], clue, false, 0.8f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Ice Pack", new Vector3(-0.1f + i * 0.2f, 0.335f, 0.08f), new Vector3(0.15f, 0.03f, 0.1f), IcePackBlue, new Vector3(0f, i * 15f, 0f), clue, false, 0.7f);

        ClueBuilder.AddClue(clue.gameObject,
            "A cool box full of drinks is on the porch. It's packed with the blue ice packs from the freezer!",
            "Something from the freezer has gone somewhere else. Look outside the front door.");
    }

    // Clue 2: Mom's note stuck on the freezer door
    static void BuildNoteClue()
    {
        Transform door = PartyBuilder.FreezerDoor;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Note on Freezer", door, new Vector3(-0.08f, 1.15f, 0.33f), new Vector3(0.12f, 0.3f, 0.3f), Vector3.zero);
        Transform note = SchoolProps.OnSurface(clue, "Note", new Vector3(0.025f, 0f, 0f), Vector3.left);
        Shapes.Part(PrimitiveType.Cube, "Note Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.18f, 0.18f, 0.002f), new Color(1f, 0.95f, 0.5f), note, false);
        SchoolProps.Write(note, "Cool the\ndrinks!!\nIce packs\nin freezer\n- Mom", Vector2.zero, 0.025f, new Color(0.1f, 0.3f, 0.6f));

        ClueBuilder.AddClue(clue.gameObject,
            "A yellow note on the freezer door says: \"Cool the drinks!! Ice packs in freezer. - Mom\"",
            "Is there a note on the freezer?");
    }

    // Clue 3: Mom's sleeves are wet, with drops of water from the cold ice packs
    static void BuildWetSleevesClue(PuzzleScene scene)
    {
        Vector3 palm = RightPalm(scene, PartyPeople.Mom);
        Transform clue = ClueOnPerson(scene, PartyPeople.Mom, "Clue - Wet Sleeves", new Vector3(0f, palm.y + 0.1f, palm.z), new Vector3(0.62f, 0.32f, 0.2f));
        Color soaked = new Color(0.05f, 0.27f, 0.29f);     // the cloth soaked right through (very dark and shiny)
        Color damp = new Color(0.09f, 0.38f, 0.4f);        // a little less wet, further up the sleeve
        float floor = -(palm.y + 0.1f);                    // the floor, measured from the cuffs
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 cuff = new Vector3(side * Mathf.Abs(palm.x), 0f, 0.02f);

            // A big, dark, shiny wet patch soaking up the sleeve from the cuff, fading to a damp band above it
            Shapes.Part(PrimitiveType.Cylinder, "Wet Patch", cuff, new Vector3(0.102f, 0.07f, 0.102f), soaked, clue, false, 1f);
            Shapes.Part(PrimitiveType.Cylinder, "Wet Patch Damp", cuff + new Vector3(0f, 0.1f, 0f), new Vector3(0.099f, 0.035f, 0.099f), damp, clue, false, 0.95f);

            // Lots of water drops on the sleeve, glinting in the light
            SchoolProps.Blobs(clue, cuff + new Vector3(0f, 0f, 0.035f), new Vector3(0.06f, 0.12f, 0.02f), 10, 0.013f, WaterDrops, 1f, 90 + side);

            // Drips hanging from the bottom of the cuff, and drops falling on the way down
            for (int d = 0; d < 3; d++)
            {
                Vector3 drip = cuff + new Vector3((d - 1) * 0.025f, -0.085f - (d % 2) * 0.015f, 0.02f);
                GameObject hanging = Shapes.Part(PrimitiveType.Capsule, "Water Drip", drip, new Vector3(0.012f, 0.022f, 0.012f), WaterDrops, clue, false, 1f);
                Shapes.Glow(hanging, WaterDrops * 0.25f);
            }
            GameObject falling = Shapes.Part(PrimitiveType.Sphere, "Water Drop Falling", cuff + new Vector3(0f, -0.25f, 0.02f), Vector3.one * 0.014f, WaterDrops, clue, false, 1f);
            Shapes.Glow(falling, WaterDrops * 0.25f);

            // A little puddle of drips on the floor under each hand
            Shapes.Part(PrimitiveType.Cylinder, "Water Puddle", new Vector3(cuff.x, floor + 0.003f, cuff.z + 0.03f), new Vector3(0.16f, 0.002f, 0.12f), WaterDrops, clue, false, 1f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "The cuffs of Mom's sleeves are wet and dripping - as if she has been carrying something very cold!",
            "Look at everyone's sleeves. Whose are wet?");
    }

    // Clue 4 (the trick): Aarav has a chocolate ice-cream moustache
    static void BuildMoustacheClue(PuzzleScene scene)
    {
        SuspectNPC aarav = Person(scene, PartyPeople.Aarav);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Ice Cream Moustache", aarav.head, new Vector3(0f, 0.07f, 0.13f), new Vector3(0.16f, 0.09f, 0.1f), Vector3.zero);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Ice Cream Smear", new Vector3(side * 0.025f, 0.012f, -0.01f), new Vector3(0.05f, 0.018f, 0.015f), Chocolate, new Vector3(0f, 0f, side * -10f), clue, false, 0.8f);

        ClueBuilder.AddClue(clue.gameObject,
            "Aarav has a big chocolate ice-cream moustache! He has definitely eaten some ice cream today... (But eating ONE ice cream isn't the same as taking the ice packs!)",
            "Has anybody been eating ice cream? Look at their faces.");
    }
}
