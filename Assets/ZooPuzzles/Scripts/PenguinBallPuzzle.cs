using UnityEngine;

// Zoo puzzle 8 (easy): the penguins' favourite blue ball is missing from their toy box! Meera borrowed it to draw the
// penguins playing. Three clues: the toy box by the pool (its label says 1 blue ball and 2 rings - the rings are
// there, the ball is not), a trail of water drips from the box to the tiger photo board, and behind the photo board,
// the wet blue ball next to a sketchbook "MY PENGUIN DRAWINGS by Meera".
public class PenguinBallPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "PenguinBall/";

    static readonly Color BallBlue = new Color(0.2f, 0.45f, 0.95f);
    static readonly Color Drip = new Color(0.36f, 0.6f, 0.9f);

    public override string Title => "The Penguins' Missing Ball";

    public override string Story =>
        "The penguins' favourite blue ball is gone from their toy box!\n\nWho took it? Find all 3 clues.";

    public override string Question => "Who took the penguins' ball?";

    public override string Culprit => ZooPeople.Meera;

    public override string SolvedText =>
        "Correct! Meera borrowed the ball to draw the penguins playing. She gave it back, and the penguins flapped " +
        "their flippers!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case ZooPeople.Rohan: return "Not Rohan! He was at the snack kiosk, far away.";
            case ZooPeople.Tara: return "Not Keeper Tara! She looks after the penguins' toys.";
            case ZooPeople.Dadi: return "Not Dadi! She was by the duck pond. Look at the sketchbook.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Meera, AtFountainEast),
        new CastSpot(ZooPeople.Rohan, AtKiosk),
        new CastSpot(ZooPeople.Tara, AtPenguins),
        new CastSpot(ZooPeople.Dadi, AtDuckPond),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in ZooPuzzles/Resources/PenguinBall)
        Say(Person(scene, ZooPeople.Meera), "meera", "Penguins are my favourite animal! I've been drawing pictures of them all day.");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "I've been at the snack kiosk. I had popcorn AND ice cream!");
        Say(Person(scene, ZooPeople.Tara), "tara", "The penguins love their blue ball. They'll be so sad without it!");
        Say(Person(scene, ZooPeople.Dadi), "dadi", "A ball? I haven't seen any ball, beta. Only ducks!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildToyBoxClue();
        BuildDripsClue();
        BuildBallClue();
    }

    // Clue 1: the penguins' toy box by the pool: two rings inside, but no ball
    static void BuildToyBoxClue()
    {
        Transform clue = ClueAt("Clue - Toy Box", new Vector3(6.3f, 0f, -4.6f), new Vector3(0.9f, 0.7f, 0.9f));
        Color wood = new Color(0.3f, 0.55f, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Box Bottom", new Vector3(0f, 0.03f, 0f), new Vector3(0.6f, 0.06f, 0.5f), wood, clue, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Box Side", new Vector3(side * 0.29f, 0.2f, 0f), new Vector3(0.03f, 0.4f, 0.5f), wood, clue, false, 0.3f);
            Shapes.Part(PrimitiveType.Cube, "Box Side", new Vector3(0f, 0.2f, side * 0.24f), new Vector3(0.6f, 0.4f, 0.03f), wood, clue, false, 0.3f);
        }
        CarnivalProps.TossRing(clue, new Vector3(-0.1f, 0.08f, 0.05f), 0.1f, new Color(1f, 0.5f, 0.1f), Vector3.zero);
        CarnivalProps.TossRing(clue, new Vector3(0.12f, 0.1f, -0.06f), 0.1f, new Color(0.95f, 0.25f, 0.5f), new Vector3(15f, 0f, 0f));
        Transform label = SchoolProps.OnSurface(clue, "Box Label", new Vector3(-0.31f, 0.22f, 0f), Vector3.left);
        Shapes.Part(PrimitiveType.Cube, "Label Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.42f, 0.26f, 0.003f), Color.white, label, false, 0.1f);
        SchoolProps.Write(label, "PENGUIN TOYS\n1 blue ball\n2 rings", Vector2.zero, 0.045f, SchoolProps.Ink).transform.localPosition += new Vector3(0f, 0f, -0.004f);

        ClueBuilder.AddClue(clue.gameObject,
            "The penguins' toy box says: 1 blue ball, 2 rings. The rings are here, but the ball is gone!",
            "Look at the blue box next to the penguin pool.");
    }

    // Clue 2: a trail of water drips from the toy box to the tiger photo board (the ball was wet)
    static void BuildDripsClue()
    {
        Vector3[] path = { new Vector3(6.6f, 0f, -3.9f), new Vector3(7.8f, 0f, 1.0f), new Vector3(12.4f, 0f, 3.9f), new Vector3(14.5f, 0f, 4.3f) };
        Transform clue = ClueBuilder.MakeClueArea("Clue - Water Drips", null, path[1], new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.1f, 0f));
        ClueBuilder.CoverTrail(clue, path, 0.8f);
        for (int leg = 0; leg < path.Length - 1; leg++)
        {
            float length = Vector3.Distance(path[leg], path[leg + 1]);
            int drops = Mathf.Max(3, (int)(length / 0.35f));
            for (int i = 0; i < drops; i++)
            {
                Vector3 p = Vector3.Lerp(path[leg], path[leg + 1], (i + 0.5f) / drops) + new Vector3(Mathf.Sin(i * 2.3f) * 0.08f, 0.013f, Mathf.Cos(i * 1.7f) * 0.08f);
                Shapes.Part(PrimitiveType.Cylinder, "Water Drip", p, new Vector3(0.14f + (i % 3) * 0.03f, 0.002f, 0.12f), Drip, null, false, 0.95f);
            }
        }

        ClueBuilder.AddClue(clue.gameObject,
            "A trail of water drips goes from the toy box to the tiger photo board. The ball was wet!",
            "Look at the ground between the penguin pool and the tiger photo board.");
    }

    // Clue 3: behind the photo board: the wet blue ball, and Meera's sketchbook
    static void BuildBallClue()
    {
        Transform clue = ClueAt("Clue - Ball and Sketchbook", new Vector3(14.65f, 0f, 5.3f), new Vector3(0.9f, 0.5f, 1.1f));
        GameObject ball = Shapes.Part(PrimitiveType.Sphere, "Penguin Ball", new Vector3(0f, 0.14f, -0.25f), Vector3.one * 0.28f, BallBlue, clue, false, 0.8f);
        Shapes.Glow(ball, BallBlue * 0.2f);
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.005f, 0.25f), 90f, new Color(0.9f, 0.4f, 0.6f), new[] { "MY PENGUIN", "DRAWINGS", "by Meera" }, 0.022f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "Behind the photo board: the blue ball, and a sketchbook that says MY PENGUIN DRAWINGS by Meera!",
            "Look behind the tiger photo board.");
    }
}
