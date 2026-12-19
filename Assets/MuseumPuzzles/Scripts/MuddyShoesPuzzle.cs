using UnityEngine;

// Museum puzzle 3 (easy): muddy footprints all over the shiny museum floor! Mom bought a plant at the garden shop on
// her way to the museum, and walked in with muddy shoes. Three clues: muddy footprints from the front doors to the
// cafe, a new plant in a muddy pot on a cafe table, and mud on Mom's shoes.
public class MuddyShoesPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MuddyShoes/";

    static readonly Color Mud = new Color(0.36f, 0.24f, 0.13f);

    public override string Title => "The Muddy Floor";

    public override string Story =>
        "Muddy footprints all over the shiny museum floor! Mr. Das has to clean them up.\n\nWho made the mess? " +
        "Find all 3 clues.";

    public override string Question => "Who made the muddy footprints?";

    public override string Culprit => MuseumPeople.Mom;

    public override string SolvedText =>
        "Correct! Mom bought a plant at the garden shop and walked in with muddy shoes. She said sorry and helped " +
        "Mr. Das mop the floor!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case MuseumPeople.Das: return "Not Mr. Das! He has to clean it up. His shoes are shiny and clean.";
            case MuseumPeople.Dad: return "Not Dad! His shoes are clean. Who has mud on her shoes?";
            case MuseumPeople.Nina: return "Not Nina! Her white trainers are still white.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        DasAtDesk,
        new CastSpot(MuseumPeople.Mom, AtCafe),
        new CastSpot(MuseumPeople.Dad, AtWestBench),
        new CastSpot(MuseumPeople.Nina, AtDinoHead),
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in MuseumPuzzles/Resources/MuddyShoes)
        Say(Person(scene, MuseumPeople.Das), "das", "Look at my clean floor! Muddy footprints, all the way from the doors. Who did it?");
        Say(Person(scene, MuseumPeople.Mom), "mom", "I'm having a nice cup of tea at the cafe. This museum is lovely!");
        Say(Person(scene, MuseumPeople.Dad), "dad", "I've been sitting on this bench, looking at Rexy. What a big dinosaur!");
        Say(Person(scene, MuseumPeople.Nina), "nina", "Muddy? Not me! I've been showing visitors around Rexy all morning.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildFootprintsClue();
        BuildPlantClue();
        BuildShoesClue(scene);
    }

    // Clue 1: muddy footprints from the front doors to the cafe
    static void BuildFootprintsClue()
    {
        Vector3[] path = { new Vector3(-0.3f, 0f, -9.1f), new Vector3(-2.4f, 0f, -6.9f), new Vector3(-7.3f, 0f, -6.4f) };
        Transform clue = ClueBuilder.MakeClueArea("Clue - Muddy Footprints", null, path[0] + new Vector3(0f, 0f, 0.6f), new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.1f, 0f));
        ClueBuilder.CoverTrail(clue, path, 0.9f);
        for (int leg = 0; leg < path.Length - 1; leg++)
        {
            int steps = Mathf.Max(4, (int)(Vector3.Distance(path[leg], path[leg + 1]) / 0.45f));
            CarnivalProps.FootPrints(clue, clue.InverseTransformPoint(path[leg] + new Vector3(0f, 0.008f, 0f)), clue.InverseTransformPoint(path[leg + 1] + new Vector3(0f, 0.008f, 0f)), steps, 0.3f, 0.11f, Mud);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Muddy footprints! They go from the front doors to the cafe.",
            "Look at the floor by the front doors.");
    }

    // Clue 2: a new plant in a muddy pot on the south cafe table, with a GARDEN SHOP label
    static void BuildPlantClue()
    {
        Transform clue = ClueAt("Clue - Muddy Plant Pot", MuseumBuilder.CafeTableB, new Vector3(0.8f, 0.6f, 0.8f));
        Shapes.Part(PrimitiveType.Cylinder, "Plant Pot", new Vector3(0.05f, 0.09f, 0f), new Vector3(0.2f, 0.09f, 0.2f), new Color(0.8f, 0.45f, 0.3f), clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot Soil", new Vector3(0.05f, 0.18f, 0f), new Vector3(0.18f, 0.01f, 0.18f), Mud, clue, false, 0.1f);
        for (int i = 0; i < 6; i++)
        {
            Quaternion turn = Quaternion.Euler(-35f, i * 60f, 0f);
            Shapes.Part(PrimitiveType.Sphere, "Plant Leaf", new Vector3(0.05f, 0.2f, 0f) + turn * Vector3.up * 0.12f, new Vector3(0.06f, 0.2f, 0.02f), new Color(0.25f, 0.6f, 0.25f), turn.eulerAngles, clue, false, 0.3f);
        }
        SchoolProps.Blobs(clue, new Vector3(0.05f, 0.01f, 0f), new Vector3(0.22f, 0f, 0.22f), 12, 0.04f, Mud, 0.3f, 33);
        Transform tag = SchoolProps.OnSurface(clue, "Pot Tag", new Vector3(0.05f, 0.1f, -0.105f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Tag Paper", new Vector3(0f, 0f, 0.001f), new Vector3(0.17f, 0.07f, 0.003f), Color.white, tag, false, 0.1f);
        SchoolProps.Write(tag, "GARDEN SHOP", Vector2.zero, 0.022f, new Color(0.15f, 0.45f, 0.2f));

        ClueBuilder.AddClue(clue.gameObject,
            "A new plant in a muddy pot, on the cafe table. Somebody just bought it at the garden shop!",
            "Look on the tables in the cafe.");
    }

    // Clue 3: mud on Mom's shoes
    static void BuildShoesClue(PuzzleScene scene)
    {
        Transform clue = MarksOnShoes(scene, MuseumPeople.Mom, "Clue - Muddy Shoes", Mud, 44);

        ClueBuilder.AddClue(clue.gameObject,
            "Mom has mud on her shoes!",
            "Look at everyone's shoes.");
    }
}
