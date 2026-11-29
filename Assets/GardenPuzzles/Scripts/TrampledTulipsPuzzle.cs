using UnityEngine;

// Garden puzzle 1 (easy): Mom's tulips are squashed flat. Rohan hit his cricket ball into the
// flower bed and ran in to get it. Three clues, all pointing at him: a small shoe print,
// the cricket ball in the bed, and his muddy shoes.
public class TrampledTulipsPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "TrampledTulips/";

    // Where the squashed patch of tulips is (in the tulip bed by the east fence)
    static readonly Vector3 SquashedPatch = new Vector3(7.05f, GardenBuilder.BedSoilTop, 1.6f);
    const float SquashedRadius = 0.7f;

    // Colours used in this puzzle
    static readonly Color Mud = new Color(0.3f, 0.2f, 0.12f);
    static readonly Color PrintDark = new Color(0.08f, 0.05f, 0.03f);      // very dark, so the prints stand out on the soil
    static readonly Color PrintRim = new Color(0.42f, 0.3f, 0.19f);        // lighter soil pushed up round the edge of a print
    static readonly Color TrampledSoil = new Color(0.33f, 0.23f, 0.14f);   // churned-up, lighter soil
    static readonly Color[] PetalColors =
    {
        new Color(0.9f, 0.1f, 0.15f), new Color(1f, 0.85f, 0.15f), new Color(0.95f, 0.45f, 0.65f), new Color(1f, 0.5f, 0.1f),
    };
    static readonly Color StemGreen = new Color(0.2f, 0.45f, 0.18f);

    public override string Title => "Who Trampled the Tulips?";

    public override string Story =>
        "Mom planted beautiful tulips along the fence. But this morning, a big patch of them is squashed flat!\n\n" +
        "Find all 3 clues to find out who did it.";

    public override string Question => "Who squashed the tulips?";

    public override string Culprit => "Rohan";

    public override string SolvedText =>
        "Correct! Rohan hit his cricket ball into the flower bed and ran in to get it. His small shoe print and his muddy shoes give him away!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Meera": return "Not Meera! The shoe print is small, but Meera's shoes are clean.";
            case "Dad": return "Not Dad! His shoes are much bigger than the shoe print.";
            case "Raju": return "Not Raju! He would never step on his own flowers - and his shoes are much bigger than the print.";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        GardenBuilder.FlattenTulipsNear(SquashedPatch, SquashedRadius);
        BuildTrampledMess();

        // What each suspect says (in GardenPuzzles/Resources/TrampledTulips)
        Say(scene.rohan, "rohan", "I was just practising my batting on the lawn. I didn't go near the flowers!");
        Say(scene.meera, "meera", "I was on the swing. I heard someone shout 'Six!' and then a rustle in the flowers.");
        Say(scene.dad, "dad", "I was reading on the patio all morning.");
        Say(scene.raju, "raju", "Those tulips were perfect yesterday! I only came in to water the vegetables.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildShoePrintsClue();
        BuildCricketBallClue(SquashedPatch + new Vector3(0.35f, 0f, 0.4f));
        BuildMuddyShoesClue(scene.rohan.transform);
    }

    // The damage around the squashed tulips: churned-up soil, torn-off petals and broken stems (not a clue on its own)
    static void BuildTrampledMess()
    {
        Transform mess = new GameObject("Trampled Mess").transform;
        float soilTop = GardenBuilder.BedSoilTop;

        // A patch of lighter, churned-up soil where feet scuffed the bed
        Shapes.Part(PrimitiveType.Cylinder, "Trampled Soil", new Vector3(SquashedPatch.x - 0.1f, soilTop + 0.002f, SquashedPatch.z),
            new Vector3(1.1f, 0.002f, 0.9f), TrampledSoil, mess, false, 0.05f);

        // Torn-off petals and broken bits of stem scattered over the soil and onto the lawn
        System.Random random = new System.Random(101); // same pattern every time
        for (int i = 0; i < 26; i++)
        {
            Vector3 spot = SquashedPatch + new Vector3(((float)random.NextDouble() - 0.6f) * 1.4f, 0.006f, ((float)random.NextDouble() - 0.5f) * 1.1f);
            if (spot.x < GardenBuilder.TulipBedMinX) spot.y = 0.012f; // petals that landed on the lawn
            float yaw = (float)random.NextDouble() * 360f;
            if (i % 3 == 0)
                Shapes.Part(PrimitiveType.Cylinder, "Broken Stem", spot, new Vector3(0.012f, 0.06f, 0.012f), StemGreen, new Vector3(90f, yaw, 0f), mess, false);
            else
                Shapes.Part(PrimitiveType.Sphere, "Torn Petal", spot, new Vector3(0.04f, 0.006f, 0.06f), PetalColors[i % PetalColors.Length], new Vector3(0f, yaw, 0f), mess, false, 0.35f);
        }
    }

    // Clue 1: small, child-sized shoe prints: one muddy print on the lawn, then two pressed deep into
    // the soil, walking straight into the squashed tulips (he ran in to get his ball)
    static void BuildShoePrintsClue()
    {
        Vector3 middle = new Vector3(6.7f, 0f, SquashedPatch.z - 0.1f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Shoe Prints", null, middle,
            new Vector3(1.1f, 0.25f, 0.65f), new Vector3(0f, 0.08f, 0f));

        // Pointing east (+X), into the bed. Positions are measured from the middle of the clue area.
        const float FacingEast = 90f;
        BuildShoePrint(clue, new Vector3(-0.42f, 0.012f, -0.08f), FacingEast, true);                              // on the grass: muddy
        BuildShoePrint(clue, new Vector3(0.02f, GardenBuilder.BedSoilTop + 0.004f, 0.08f), FacingEast, false);     // in the bed
        BuildShoePrint(clue, new Vector3(0.38f, GardenBuilder.BedSoilTop + 0.004f, -0.06f), FacingEast + 10f, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Small shoe prints go from the lawn right into the squashed tulips. They are a child's size!",
            "Look closely at the squashed tulips. Did someone step there?");
    }

    // One small shoe print: a very dark sole shape with a lighter rim of pushed-up soil and clear tread lines.
    // onGrass = true for the print on the lawn, made of mud carried on the shoe.
    static void BuildShoePrint(Transform parent, Vector3 position, float yaw, bool onGrass)
    {
        Transform print = new GameObject("Shoe Print").transform;
        print.SetParent(parent, false);
        print.localPosition = position;
        print.localRotation = Quaternion.Euler(0f, yaw, 0f);

        Color sole = onGrass ? Mud * 0.8f : PrintDark;
        if (!onGrass)
            Shapes.Part(PrimitiveType.Sphere, "Print Rim", new Vector3(0f, -0.001f, 0f), new Vector3(0.15f, 0.006f, 0.29f), PrintRim, print, false, 0.05f);
        Shapes.Part(PrimitiveType.Sphere, "Print Toe", new Vector3(0f, 0.001f, 0.045f), new Vector3(0.11f, 0.006f, 0.16f), sole, print, false, 0.35f);
        Shapes.Part(PrimitiveType.Sphere, "Print Heel", new Vector3(0f, 0.001f, -0.08f), new Vector3(0.09f, 0.006f, 0.09f), sole, print, false, 0.35f);
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Cube, "Tread Line", new Vector3(0f, 0.004f, 0.1f - i * 0.038f), new Vector3(0.08f, 0.003f, 0.01f), PrintRim, print, false);
    }

    // Clue 2: a red cricket ball lying in the middle of the flower bed
    static void BuildCricketBallClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cricket Ball", null, position,
            new Vector3(0.35f, 0.3f, 0.35f), new Vector3(0f, 0.08f, 0f));
        PeopleBuilder.BuildCricketBall(clue, new Vector3(0f, 0.036f, 0f));

        ClueBuilder.AddClue(clue.gameObject,
            "A red cricket ball is lying in the middle of the flower bed. Someone hit it a long way!",
            "Something flew into the flower bed. What is it?");
    }

    // Clue 3: Rohan's red shoes are covered in fresh, wet soil from the flower bed
    static void BuildMuddyShoesClue(Transform rohan)
    {
        // The clickable box covers both feet and pokes out in front of his body
        Transform clue = ClueBuilder.MakeClueArea("Clue - Muddy Shoes", rohan, new Vector3(0f, 0.08f, 0.05f),
            new Vector3(0.4f, 0.22f, 0.4f), new Vector3(0f, 0f, 0.06f));

        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 shoe = new Vector3(side * 0.1f, -0.02f, 0.02f); // relative to the clue's position
            Blobs(clue, shoe + new Vector3(0f, 0f, 0.06f), new Vector3(0.1f, 0.05f, 0.2f), 7, 0.05f, Mud, 0.4f, 11 + side);
            Blobs(clue, shoe + new Vector3(0f, 0.12f, 0f), new Vector3(0.1f, 0.12f, 0.08f), 4, 0.035f, Mud, 0.3f, 21 + side); // splashes up the leg
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's shoes are covered in fresh, wet soil - the same dark soil as the flower bed.",
            "Check everyone's shoes. Who has been walking in soil?");
    }
}
