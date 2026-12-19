using UnityEngine;

// Museum puzzle 14 (medium): the knight in shining armour is holding a cheese and tomato sandwich! Dad needed both
// hands to take a photo of the meteorite, so he put his sandwich in the knight's glove, and forgot it. Four clues:
//   1. the cheese and tomato sandwich in the knight's glove
//   2. an empty lunch box on a bench, labelled CHEESE AND TOMATO, with a coffee mug next to it (Dad loves coffee)
//   3. bread crumbs on the floor, from the knight to the meteorite (where Dad is)
//   4. the trick: Rohan has a sandwich too - but his is jam
// "Ask again": once the lunch box is found, Dad owns up.
public class KnightSandwichPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "KnightSandwich/";

    static readonly Color Bread = new Color(0.95f, 0.85f, 0.6f);
    static readonly Color Crust = new Color(0.75f, 0.5f, 0.25f);

    public override string Title => "The Knight's Sandwich";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "The knight in shining armour is holding a sandwich! Mr. Das found it, and he is not happy.\n\nWho gave the " +
        "knight a sandwich? Find all 4 clues. One clue may trick you!";

    public override string Question => "Who put the sandwich in the knight's hand?";

    public override string Culprit => MuseumPeople.Dad;

    public override string SolvedText =>
        "Correct! Dad needed both hands to take a photo, so he put his sandwich in the knight's hand and forgot it. " +
        "Now he eats his lunch in the cafe!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case MuseumPeople.Rohan: return "Not Rohan! His sandwich is jam. The knight's sandwich is cheese and tomato.";
            case MuseumPeople.Das: return "Not Mr. Das! He found the sandwich.";
            case MuseumPeople.Meera: return "Not Meera! Whose lunch box has a coffee mug next to it?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Das, AtKnight),
        new CastSpot(MuseumPeople.Dad, AtMeteorite + new Vector3(0.6f, 0f, 0f)),
        new CastSpot(MuseumPeople.Rohan, AtWestBench),
        new CastSpot(MuseumPeople.Meera, AtEgypt),
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in MuseumPuzzles/Resources/KnightSandwich)
        SuspectNPC dad = Person(scene, MuseumPeople.Dad);
        Say(Person(scene, MuseumPeople.Das), "das", "A sandwich in the knight's hand! Knights don't eat lunch. Who did this?");
        Say(dad, "dad", "I've been taking photos of the meteorite. It's a rock from space, you know!");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "I'm eating my jam sandwich. Yum! Do you want a bite?");
        Say(Person(scene, MuseumPeople.Meera), "meera", "The knight looks hungry now. Ha ha!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildKnightClue();
        ClueObject lunchBox = BuildLunchBoxClue();
        BuildCrumbsClue();
        BuildJamClue(scene);

        // "Ask again": once the lunch box is found, Dad owns up
        SayAgain(dad, lunchBox, "dad_again", "Ah, you found my lunch box! Yes, that was my sandwich. I needed both hands for my camera. Sorry!");
    }

    // A sandwich: two slices of bread with a filling between them (stacked layers), at "spot"
    static void Sandwich(Transform parent, Vector3 spot, Vector3 rotation, Color[] fillings)
    {
        Transform sandwich = new GameObject("Sandwich").transform;
        sandwich.SetParent(parent, false);
        sandwich.localPosition = spot;
        sandwich.localRotation = Quaternion.Euler(rotation);
        float y = 0f;
        Shapes.Part(PrimitiveType.Cube, "Bread", new Vector3(0f, y, 0f), new Vector3(0.14f, 0.025f, 0.14f), Bread, sandwich, false, 0.1f);
        foreach (Color filling in fillings)
        {
            y += 0.02f;
            Shapes.Part(PrimitiveType.Cube, "Sandwich Filling", new Vector3(0.005f, y, 0f), new Vector3(0.15f, 0.015f, 0.15f), filling, sandwich, false, 0.4f);
        }
        Shapes.Part(PrimitiveType.Cube, "Bread", new Vector3(0f, y + 0.025f, 0f), new Vector3(0.14f, 0.025f, 0.14f), Bread, sandwich, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Bread Crust", new Vector3(0f, y / 2f + 0.012f, 0.07f), new Vector3(0.14f, y + 0.05f, 0.01f), Crust, sandwich, false, 0.1f);
    }

    // Clue 1: a cheese and tomato sandwich in the knight's glove
    static void BuildKnightClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Knight's Sandwich", null, MuseumBuilder.KnightHand + new Vector3(0f, 0.05f, -0.1f), new Vector3(0.7f, 0.6f, 0.6f), Vector3.zero);
        Sandwich(clue, new Vector3(0f, 0.0f, 0.05f), new Vector3(70f, 0f, 0f), new[] { new Color(1f, 0.85f, 0.2f), new Color(0.9f, 0.15f, 0.15f) });

        ClueBuilder.AddClue(clue.gameObject,
            "A cheese and tomato sandwich, in the knight's hand!",
            "Look at the knight in shining armour.");
    }

    // Clue 2: an empty lunch box on the east bench, with a coffee mug next to it
    static ClueObject BuildLunchBoxClue()
    {
        Transform clue = ClueAt("Clue - Lunch Box", OnBench(MuseumBuilder.EastBench, new Vector3(0.3f, 0f, 0f)), new Vector3(0.75f, 0.35f, 0.5f));
        Color box = new Color(0.3f, 0.6f, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Lunch Box", new Vector3(-0.08f, 0.04f, 0f), new Vector3(0.24f, 0.07f, 0.17f), box, clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Lunch Box Inside", new Vector3(-0.08f, 0.072f, 0f), new Vector3(0.21f, 0.004f, 0.14f), Color.white * 0.9f, clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Lunch Box Lid", new Vector3(-0.08f, 0.1f, -0.1f), new Vector3(0.24f, 0.012f, 0.17f), box, new Vector3(70f, 0f, 0f), clue, false, 0.4f);
        Transform label = SchoolProps.OnSurface(clue, "Lunch Label", new Vector3(-0.08f, 0.04f, 0.086f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Label Paper", new Vector3(0f, 0f, 0.001f), new Vector3(0.22f, 0.05f, 0.003f), Color.white, label, false, 0.1f);
        SchoolProps.Write(label, "CHEESE AND TOMATO", Vector2.zero, 0.016f, SchoolProps.Ink);
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Mug", new Vector3(0.18f, 0.05f, 0f), new Vector3(0.08f, 0.05f, 0.08f), new Color(0.85f, 0.3f, 0.2f), clue, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Coffee", new Vector3(0.18f, 0.096f, 0f), new Vector3(0.07f, 0.004f, 0.07f), new Color(0.35f, 0.2f, 0.1f), clue, false, 0.8f);

        return ClueBuilder.AddClue(clue.gameObject,
            "An empty lunch box on the bench. The label says CHEESE AND TOMATO. A coffee mug is next to it!",
            "Look on the benches in front of Rexy.");
    }

    // Clue 3: bread crumbs on the floor, from the knight to the meteorite
    static void BuildCrumbsClue()
    {
        Vector3[] path = { MuseumBuilder.KnightSpot + new Vector3(0.6f, 0f, -0.6f), new Vector3(0f, 0f, 7.2f), new Vector3(2.2f, 0f, 7.0f) };
        Transform clue = ClueBuilder.MakeClueArea("Clue - Bread Crumbs", null, path[1], new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.1f, 0f));
        ClueBuilder.CoverTrail(clue, path, 0.8f);
        for (int leg = 0; leg < path.Length - 1; leg++)
        {
            int heaps = Mathf.Max(3, (int)(Vector3.Distance(path[leg], path[leg + 1]) / 0.4f));
            for (int i = 0; i < heaps; i++)
            {
                Vector3 p = Vector3.Lerp(path[leg], path[leg + 1], (i + 0.5f) / heaps);
                SchoolProps.Blobs(clue, clue.InverseTransformPoint(p + Vector3.up * 0.012f), new Vector3(0.12f, 0f, 0.12f), 3, 0.035f, i % 3 == 0 ? Crust : Bread, 0.1f, 300 + leg * 40 + i);
            }
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Bread crumbs on the floor! They go from the knight to the meteorite.",
            "Look at the floor near the knight.");
    }

    // Clue 4 (the trick): Rohan's jam sandwich
    static void BuildJamClue(PuzzleScene scene)
    {
        Transform clue = InHand(scene, MuseumPeople.Rohan, "Clue - Jam Sandwich");
        Sandwich(clue, new Vector3(0f, 0.04f, -0.02f), new Vector3(70f, 0f, 0f), new[] { new Color(0.75f, 0.1f, 0.3f) });

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has a sandwich too. But his is jam, not cheese and tomato!",
            "Look at what everyone is holding.");
    }
}
