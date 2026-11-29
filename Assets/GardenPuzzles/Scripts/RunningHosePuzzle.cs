using UnityEngine;

// Garden puzzle 2 (easy): the garden tap was left running and the lawn is flooded.
// Dad washed the car and forgot to turn the tap off. Three clues: the hose lying in a big
// puddle, a bucket with a car sponge next to the tap, and Dad's soaking wet trousers.
public class RunningHosePuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "RunningHose/";

    // Where the end of the hose lies, on the lawn west of the patio
    static readonly Vector3 HoseEnd = new Vector3(-4.6f, 0.03f, -3.1f);

    // Colours used in this puzzle
    static readonly Color HoseGreen = new Color(0.15f, 0.55f, 0.2f);
    static readonly Color Water = new Color(0.55f, 0.7f, 0.85f);
    static readonly Color SoapFoam = new Color(0.97f, 0.97f, 1f);
    static readonly Color WetTrousers = new Color(0.46f, 0.39f, 0.27f); // Dad's light trousers, dark with water

    public override string Title => "Who Left the Hose Running?";

    public override string Story =>
        "Someone left the garden tap running! The hose has made a huge puddle, and the lawn is flooded.\n\n" +
        "Find all 3 clues to find out who forgot to turn the tap off.";

    public override string Question => "Who left the tap running?";

    public override string Culprit => "Dad";

    public override string SolvedText =>
        "Correct! Dad washed the car with the hose and forgot to turn the tap off. The bucket, the car sponge and his wet trousers give him away!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan": return "Not Rohan! He is dry, and he was playing cricket, not washing a car.";
            case "Meera": return "Not Meera! She is dry, and the clues are all about washing a car.";
            case "Raju": return "Not Raju! He is dry, and a car sponge is not a gardening tool. Who has wet trousers?";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The hose is not rolled up: it has been pulled out across the patio to the lawn
        GardenBuilder.HoseCoil.gameObject.SetActive(false);
        BuildLooseHose();

        // What each suspect says (in GardenPuzzles/Resources/RunningHose)
        Say(scene.dad, "dad", "I've been busy all morning. The car looks lovely and shiny now, doesn't it?");
        Say(scene.rohan, "rohan", "I didn't touch the tap! I was playing cricket.");
        Say(scene.meera, "meera", "I don't even know how to turn the big tap on.");
        Say(scene.raju, "raju", "I always turn the tap off. That's the first rule of gardening!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildHosePuddleClue();
        BuildBucketClue(new Vector3(-2.35f, 0.03f, -5.0f)); // on the patio near the tap, easy to see from the start
        BuildWetTrousersClue(scene.dad.transform);
    }

    // The hose running from the tap, down the wall and across the patio to the lawn
    static void BuildLooseHose()
    {
        Transform hose = new GameObject("Loose Hose").transform;
        Vector3 tap = GardenBuilder.TapPosition;
        const float Radius = 0.025f;
        Vector3[] points =
        {
            tap + new Vector3(0f, -0.1f, 0.03f),
            new Vector3(tap.x + 0.05f, 0.06f, tap.z + 0.1f),
            new Vector3(-3.1f, 0.06f, -5.0f),
            new Vector3(-3.3f, 0.06f, -4.2f),
            new Vector3(-3.9f, 0.04f, -3.7f),
            HoseEnd,
        };
        for (int i = 0; i < points.Length - 1; i++)
            Tube(hose, points[i], points[i + 1], Radius, HoseGreen);
    }

    // Clue 1: the end of the hose lying on the lawn in a huge puddle, still gushing water
    static void BuildHosePuddleClue()
    {
        // Big puddles on the grass, and a smaller one on the patio
        Transform puddles = new GameObject("Puddles").transform;
        GardenBuilder.BuildPuddle(puddles, new Vector3(-4.8f, 0f, -3.0f), new Vector2(2.4f, 1.8f));
        GardenBuilder.BuildPuddle(puddles, new Vector3(-5.6f, 0f, -2.2f), new Vector2(1.3f, 1f));
        GardenBuilder.BuildPuddle(puddles, new Vector3(-3.3f, 0.02f, -4.4f), new Vector2(0.8f, 0.6f));

        Transform clue = ClueBuilder.MakeClueArea("Clue - Hose in a Puddle", null, HoseEnd,
            new Vector3(0.9f, 0.4f, 0.9f), new Vector3(0f, 0.12f, 0f));

        // The brass nozzle at the end, and water splashing out of it
        Shapes.Part(PrimitiveType.Cylinder, "Nozzle", new Vector3(-0.07f, 0f, 0.05f), new Vector3(0.04f, 0.05f, 0.04f), new Color(0.8f, 0.65f, 0.3f), new Vector3(90f, -60f, 0f), clue, false, 0.8f);
        Blobs(clue, new Vector3(-0.2f, 0.02f, 0.15f), new Vector3(0.25f, 0.04f, 0.2f), 8, 0.04f, Water, 0.95f, 5);

        ClueBuilder.AddClue(clue.gameObject,
            "The hose is lying on the grass in a huge puddle, and water is still pouring out. Someone forgot to turn the tap off!",
            "Follow the hose from the tap. Where does it end?");
    }

    // ---------- Bucket and sponge ----------
    const float BucketHeight = 0.34f;
    const float BucketBottomWidth = 0.3f;
    const float BucketTopWidth = 0.4f;     // a real bucket is wider at the top
    const float WaterLevel = 0.29f;        // the soapy water is nearly up to the rim
    static readonly Color BucketBlue = new Color(0.15f, 0.4f, 0.85f);
    static readonly Color SoapyWater = new Color(0.78f, 0.86f, 0.92f);   // pale and cloudy from the soap
    static readonly Color SpongeYellow = new Color(1f, 0.82f, 0.1f);
    static readonly Color SpongeHole = new Color(0.85f, 0.62f, 0.05f);  // the little holes in a sponge
    static readonly Color HandleGrey = new Color(0.6f, 0.6f, 0.62f);

    // Clue 2: a blue bucket full of soapy water with a mound of foam, a big yellow car sponge
    // dripping on its rim, soap bubbles spilled on the patio and a bottle of car soap beside it
    static void BuildBucketClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Bucket and Sponge", null, position,
            new Vector3(0.85f, 0.65f, 0.75f), new Vector3(0.1f, 0.25f, 0f));

        // The bucket: a slightly tapered blue tub (narrow bottom, wide top) with a thick rim and a wire handle
        Shapes.Part(PrimitiveType.Cylinder, "Bucket Bottom", new Vector3(0f, BucketHeight * 0.3f, 0f), new Vector3(BucketBottomWidth, BucketHeight * 0.3f, BucketBottomWidth), BucketBlue, clue, false, 0.55f);
        Shapes.Part(PrimitiveType.Cylinder, "Bucket Top", new Vector3(0f, BucketHeight * 0.75f, 0f), new Vector3(BucketTopWidth * 0.93f, BucketHeight * 0.25f, BucketTopWidth * 0.93f), BucketBlue, clue, false, 0.55f);
        Shapes.Part(PrimitiveType.Cylinder, "Bucket Rim", new Vector3(0f, BucketHeight, 0f), new Vector3(BucketTopWidth, 0.015f, BucketTopWidth), BucketBlue * 0.8f, clue, false, 0.55f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Handle Clip", new Vector3(side * BucketTopWidth / 2f, BucketHeight - 0.03f, 0f), new Vector3(0.03f, 0.02f, 0.03f), BucketBlue * 0.7f, new Vector3(0f, 0f, 90f), clue, false);
        // Wire handle lying down to one side in a curve
        for (int i = 0; i < 6; i++)
        {
            float a1 = i * Mathf.PI / 6f, a2 = (i + 1) * Mathf.PI / 6f;
            Vector3 p1 = new Vector3(-Mathf.Cos(a1) * BucketTopWidth / 2f, BucketHeight - 0.03f + Mathf.Sin(a1) * 0.04f, -Mathf.Sin(a1) * 0.18f);
            Vector3 p2 = new Vector3(-Mathf.Cos(a2) * BucketTopWidth / 2f, BucketHeight - 0.03f + Mathf.Sin(a2) * 0.04f, -Mathf.Sin(a2) * 0.18f);
            Tube(clue, p1, p2, 0.005f, HandleGrey, 0.8f);
        }

        // Cloudy soapy water, with a big mound of white foam bubbles on top (some spilling over the rim)
        Shapes.Part(PrimitiveType.Cylinder, "Soapy Water", new Vector3(0f, WaterLevel, 0f), new Vector3(BucketTopWidth * 0.9f, 0.004f, BucketTopWidth * 0.9f), SoapyWater, clue, false, 0.95f);
        Blobs(clue, new Vector3(-0.03f, WaterLevel + 0.03f, 0f), new Vector3(0.3f, 0.05f, 0.3f), 22, 0.07f, SoapFoam, 0.7f, 9);
        Blobs(clue, new Vector3(-0.04f, WaterLevel + 0.07f, 0.02f), new Vector3(0.16f, 0.04f, 0.16f), 8, 0.06f, SoapFoam, 0.7f, 10);
        Blobs(clue, new Vector3(-0.17f, BucketHeight - 0.02f, 0.06f), new Vector3(0.05f, 0.1f, 0.12f), 5, 0.045f, SoapFoam, 0.7f, 12); // dripping down the side

        // Soapy puddle and bubbles on the patio round the bucket
        Shapes.Part(PrimitiveType.Cylinder, "Soapy Puddle", new Vector3(0.08f, 0.003f, 0.02f), new Vector3(0.75f, 0.002f, 0.6f), SoapyWater, clue, false, 0.95f);
        Blobs(clue, new Vector3(0.12f, 0.015f, 0.05f), new Vector3(0.55f, 0.01f, 0.45f), 12, 0.035f, SoapFoam, 0.7f, 13);

        BuildSponge(clue, new Vector3(BucketTopWidth / 2f - 0.02f, BucketHeight + 0.045f, 0.03f));
        BuildCarSoapBottle(clue, new Vector3(0.33f, 0f, -0.18f));

        ClueBuilder.AddClue(clue.gameObject,
            "A bucket full of soapy water, a big yellow car sponge and a bottle of CAR WASH soap are next to the tap. Someone was washing a car!",
            "What is sitting next to the garden tap?");
    }

    // A big yellow car sponge resting on the bucket rim, with little holes all over it and soap dripping off
    static void BuildSponge(Transform parent, Vector3 position)
    {
        Transform sponge = new GameObject("Car Sponge").transform;
        sponge.SetParent(parent, false);
        sponge.localPosition = position;
        sponge.localRotation = Quaternion.Euler(0f, 20f, -12f); // tipped, half over the edge

        const float Length = 0.2f, Width = 0.12f, Thick = 0.08f;
        Shapes.Part(PrimitiveType.Cube, "Sponge", Vector3.zero, new Vector3(Length, Thick, Width), SpongeYellow, sponge, false, 0.05f);
        // Rounded edges along the long sides, like a real soft sponge
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Capsule, "Sponge Edge", new Vector3(0f, 0f, side * Width / 2f), new Vector3(Thick, Length / 2f, Thick * 0.6f), SpongeYellow, new Vector3(0f, 0f, 90f), sponge, false, 0.05f);

        // Little holes on the top and the front
        System.Random random = new System.Random(21);
        for (int i = 0; i < 18; i++)
        {
            float x = ((float)random.NextDouble() - 0.5f) * (Length - 0.02f);
            float z = ((float)random.NextDouble() - 0.5f) * (Width - 0.02f);
            Shapes.Part(PrimitiveType.Sphere, "Sponge Hole", new Vector3(x, Thick / 2f + 0.001f, z), new Vector3(0.012f, 0.004f, 0.012f), SpongeHole, sponge, false);
        }
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Sphere, "Sponge Hole", new Vector3(-0.08f + i * 0.032f, ((float)random.NextDouble() - 0.5f) * 0.05f, Width / 2f + 0.022f), new Vector3(0.012f, 0.012f, 0.004f), SpongeHole, sponge, false);

        // Soap foam on top of the sponge
        Blobs(sponge, new Vector3(0.02f, Thick / 2f + 0.012f, 0f), new Vector3(0.12f, 0.01f, 0.07f), 6, 0.03f, SoapFoam, 0.7f, 22);
    }

    // A blue bottle of car soap with a white label and a red cap
    static void BuildCarSoapBottle(Transform parent, Vector3 position)
    {
        Color bottle = new Color(0.1f, 0.55f, 0.75f);
        Shapes.Part(PrimitiveType.Cube, "Soap Bottle", position + new Vector3(0f, 0.11f, 0f), new Vector3(0.1f, 0.22f, 0.06f), bottle, new Vector3(0f, -20f, 0f), parent, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Neck", position + new Vector3(0f, 0.24f, 0f), new Vector3(0.035f, 0.025f, 0.035f), bottle, parent, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", position + new Vector3(0f, 0.275f, 0f), new Vector3(0.04f, 0.015f, 0.04f), new Color(0.85f, 0.15f, 0.1f), parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Bottle Label", position + new Vector3(-0.011f, 0.11f, -0.031f), new Vector3(0.08f, 0.1f, 0.003f), Color.white, new Vector3(0f, -20f, 0f), parent, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Label Picture", position + new Vector3(-0.012f, 0.12f, -0.034f), new Vector3(0.05f, 0.025f, 0.002f), new Color(0.85f, 0.15f, 0.1f), new Vector3(0f, -20f, 0f), parent, false, 0.3f); // a little red car
    }

    // Clue 3: Dad's trouser legs are soaking wet, with soap bubbles on them
    static void BuildWetTrousersClue(Transform dad)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wet Trousers", dad, new Vector3(0f, 0.32f, 0f),
            new Vector3(0.38f, 0.6f, 0.34f), new Vector3(0f, 0f, 0.06f));

        // A dark wet layer over each shin and knee, a little shiny like wet cloth
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Capsule, "Wet Shin", new Vector3(side * 0.1f, -0.03f, 0.003f), new Vector3(0.127f, 0.2f, 0.127f), WetTrousers, clue, false, 0.55f);
            Shapes.Part(PrimitiveType.Sphere, "Wet Knee", new Vector3(side * 0.1f, 0.18f, 0.008f), Vector3.one * 0.13f, WetTrousers, clue, false, 0.55f);
            Blobs(clue, new Vector3(side * 0.1f, 0.05f, 0.065f), new Vector3(0.08f, 0.3f, 0.01f), 4, 0.025f, SoapFoam, 0.6f, 31 + side);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Dad's trouser legs are soaking wet, and there are soap bubbles on them!",
            "Who looks wet?");
    }
}
