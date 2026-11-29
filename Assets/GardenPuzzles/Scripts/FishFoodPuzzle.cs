using UnityEngine;

// Garden puzzle 8 (medium): the pond is cloudy and fish food is floating everywhere.
// Meera gave the fish the whole box because she wanted them to be "happy and fat".
// Four clues, one of them a trick: Rohan's fishing net is by the pond, but it is dry and dusty.
public class FishFoodPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "FishFood/";

    // Colours used in this puzzle
    static readonly Color CloudyWater = new Color(0.36f, 0.42f, 0.33f);
    static readonly Color[] FlakeColors = { new Color(0.9f, 0.35f, 0.15f), new Color(0.95f, 0.8f, 0.25f), new Color(0.55f, 0.35f, 0.2f) };
    static readonly Color BoxBlue = new Color(0.2f, 0.45f, 0.85f);
    static readonly Color FishOrange = new Color(1f, 0.5f, 0.1f);
    static readonly Color NetBlue = new Color(0.2f, 0.4f, 0.9f);
    static readonly Color Cobweb = new Color(0.93f, 0.93f, 0.93f);

    public override string Title => "Who Gave the Fish Too Much Food?";

    public override string Story =>
        "The pond water has gone cloudy, and fish food is floating everywhere! Too much food is bad for fish.\n\n" +
        "Who fed them too much? Find all 4 clues - and watch out, one of them is a trick!";

    public override string Question => "Who gave the fish too much food?";

    public override string Culprit => "Meera";

    // Two magnifying glasses: one clue points the wrong way
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string SolvedText =>
        "Correct! Meera wanted the fish to be happy and fat, so she gave them the whole box. The flakes in her pocket and her drawing give her away! " +
        "Remember: fish only need one small pinch of food.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan": return "Not Rohan! His fishing net is dry, with a cobweb on it - he hasn't been near the pond for weeks.";
            case "Dad": return "Not Dad! He only gave the fish one pinch yesterday. Who has fish food in their pocket?";
            case "Raju": return "Not Raju! He knows the rule: one pinch a day. Who drew the happy fat fish?";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        MakePondCloudy();

        // What each suspect says (in GardenPuzzles/Resources/FishFood)
        Say(scene.meera, "meera", "Fish? I wasn't anywhere near the pond. I was just drawing on the bench.");
        Say(scene.rohan, "rohan", "I haven't played with my fishing net for ages.");
        Say(scene.dad, "dad", "I fed the fish yesterday. Just one pinch, like Raju told me.");
        Say(scene.raju, "raju", "One small pinch of food a day - that's the rule! Who gave them so much?");

        // The 4 clues (the Hints panel lists them in this order)
        BuildEmptyBoxClue(new Vector3(-3.5f, 0.01f, 0.2f));     // on the grass by the pond's south-east edge
        BuildPocketFlakesClue(scene.meera.transform);
        BuildDrawingClue(GardenBuilder.BenchSeat + new Vector3(0.02f, 0.012f, 0.35f));
        BuildFishingNetClue(new Vector3(-3.3f, 0f, 2.65f));    // the trick
    }

    // Murky water with lots of little food flakes floating on top
    static void MakePondCloudy()
    {
        foreach (Renderer water in GardenBuilder.PondWater)
        {
            water.material.color = CloudyWater;
            water.material.SetFloat("_Glossiness", 0.6f); // a dull, murky shine
        }

        Transform flakes = new GameObject("Floating Fish Food").transform;
        System.Random random = new System.Random(77);
        for (int i = 0; i < 70; i++)
        {
            float angle = (float)random.NextDouble() * Mathf.PI * 2f;
            float distance = Mathf.Sqrt((float)random.NextDouble()); // spread evenly over the oval
            Vector3 spot = GardenBuilder.PondCentre + new Vector3(Mathf.Cos(angle) * 1.15f * distance, 0.03f, Mathf.Sin(angle) * 0.9f * distance);
            Shapes.Part(PrimitiveType.Cube, "Food Flake", spot, new Vector3(0.025f, 0.002f, 0.02f), FlakeColors[i % FlakeColors.Length], new Vector3(0f, i * 23f, 0f), flakes, false, 0.3f);
        }
    }

    // Clue 1: the fish food box lying open on the pond edge - completely empty
    static void BuildEmptyBoxClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Fish Food Box", null, position,
            new Vector3(0.35f, 0.3f, 0.35f), new Vector3(0f, 0.06f, 0f));

        // The box on its side, lid open, with a picture of a fish on the label
        Shapes.Part(PrimitiveType.Cube, "Food Box", new Vector3(0f, 0.03f, 0f), new Vector3(0.1f, 0.06f, 0.15f), BoxBlue, new Vector3(0f, 25f, 0f), clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Open Lid", new Vector3(0.03f, 0.065f, 0.08f), new Vector3(0.1f, 0.005f, 0.05f), BoxBlue * 0.9f, new Vector3(-50f, 25f, 0f), clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Label Fish", new Vector3(0f, 0.061f, 0f), new Vector3(0.05f, 0.003f, 0.03f), FishOrange, new Vector3(0f, 25f, 0f), clue, false, 0.5f);

        ClueBuilder.AddClue(clue.gameObject,
            "The fish food box is lying open on the edge of the pond - and it's completely empty!",
            "Look around the edge of the pond.");
    }

    // Clue 2: little coloured fish food flakes in Meera's hoodie pocket
    static void BuildPocketFlakesClue(Transform meera)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Flakes in Pocket", meera, PeopleBuilder.MeeraPocket,
            new Vector3(0.28f, 0.18f, 0.12f), new Vector3(0f, 0f, 0.04f));
        for (int i = 0; i < 14; i++)
        {
            Vector3 spot = new Vector3(-0.1f + (i % 7) * 0.033f, 0.055f - (i / 7) * 0.08f + (i % 3) * 0.006f, 0.012f);
            Shapes.Part(PrimitiveType.Cube, "Flake", spot, new Vector3(0.014f, 0.012f, 0.004f), FlakeColors[i % FlakeColors.Length], new Vector3(0f, 0f, i * 31f), clue, false, 0.3f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "There are little coloured fish food flakes in Meera's hoodie pocket - and some stuck to her hoodie!",
            "Fish food is made of small, colourful flakes. Has anyone got some on them?");
    }

    // Clue 3: Meera's drawing on the bench: a very fat, smiling fish - "Happy fish! By Meera"
    static void BuildDrawingClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Fish Drawing", null, position,
            new Vector3(0.35f, 0.12f, 0.4f), new Vector3(0f, 0.03f, 0f));
        Transform paper = GardenBuilder.BuildPaper(clue, Vector3.zero, new Vector2(0.21f, 0.28f), 90f, Color.white);

        // A big round orange fish with a tail, a smile and an eye
        Shapes.Part(PrimitiveType.Cylinder, "Fat Fish", new Vector3(0f, 0.005f, 0.02f), new Vector3(0.13f, 0.002f, 0.1f), FishOrange, paper, false);
        Shapes.Part(PrimitiveType.Cube, "Fish Tail", new Vector3(-0.085f, 0.005f, 0.02f), new Vector3(0.05f, 0.002f, 0.05f), FishOrange, new Vector3(0f, 45f, 0f), paper, false);
        Shapes.Part(PrimitiveType.Cylinder, "Fish Eye", new Vector3(0.035f, 0.007f, 0.04f), new Vector3(0.015f, 0.002f, 0.015f), Color.black, paper, false);
        Shapes.Part(PrimitiveType.Cube, "Fish Smile", new Vector3(0.045f, 0.007f, 0.005f), new Vector3(0.03f, 0.002f, 0.005f), Color.black, paper, false);
        Shapes.Part(PrimitiveType.Cube, "Writing", new Vector3(0f, 0.006f, -0.09f), new Vector3(0.15f, 0.002f, 0.01f), new Color(0.6f, 0.25f, 0.85f), paper, false);
        Shapes.Part(PrimitiveType.Cube, "Writing", new Vector3(0.02f, 0.006f, -0.11f), new Vector3(0.09f, 0.002f, 0.01f), new Color(0.6f, 0.25f, 0.85f), paper, false);

        ClueBuilder.AddClue(clue.gameObject,
            "A drawing on the bench shows a very fat, smiling fish. Underneath it says 'Happy fish! By Meera'.",
            "Someone drew a picture. Look at the bench by the pond.");
    }

    // Clue 4 (the trick): Rohan's toy fishing net by the pond - dry, dusty and covered in a cobweb
    static void BuildFishingNetClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Fishing Net", null, position,
            new Vector3(0.5f, 1.1f, 0.5f), new Vector3(0f, 0.5f, 0f));

        // Leaning pole with a ring and a net bag at the top
        Transform net = new GameObject("Fishing Net").transform;
        net.SetParent(clue, false);
        net.localRotation = Quaternion.Euler(0f, 0f, 12f);
        Shapes.Part(PrimitiveType.Cylinder, "Net Pole", new Vector3(0f, 0.45f, 0f), new Vector3(0.025f, 0.45f, 0.025f), NetBlue, net, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Net Ring", new Vector3(0f, 0.98f, 0f), new Vector3(0.25f, 0.008f, 0.25f), NetBlue, new Vector3(90f, 0f, 0f), net, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Net Bag", new Vector3(0f, 0.95f, -0.06f), new Vector3(0.22f, 0.22f, 0.15f), new Color(0.55f, 0.75f, 0.55f), net, false, 0.1f);

        // A cobweb stretched across the ring: thin white threads
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Cobweb Thread", new Vector3(0f, 0.98f, 0.012f), new Vector3(0.24f, 0.003f, 0.002f), Cobweb, new Vector3(0f, 0f, i * 45f), net, false);
        Shapes.Part(PrimitiveType.Cylinder, "Cobweb Ring", new Vector3(0f, 0.98f, 0.012f), new Vector3(0.12f, 0.001f, 0.12f), Cobweb, new Vector3(90f, 0f, 0f), net, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's toy fishing net is by the pond. But it is completely dry, with a cobweb on it - nobody has used it for weeks.",
            "Is there a toy near the pond?");
    }
}
