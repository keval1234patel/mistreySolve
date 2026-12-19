using UnityEngine;

// Zoo puzzle 6 (easy): someone drew a funny chalk moustache on the GIRAFFES sign! Rohan did it (he thought the giraffe
// would look funny). Three clues: the moustache on the sign with chalk dust under it, a chalk drawing of a cricket bat
// and ball on the path nearby (Rohan loves cricket), and white chalk on Rohan's fingers.
public class GiraffeMoustachePuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "GiraffeMoustache/";

    static readonly Color Chalk = new Color(0.97f, 0.97f, 0.95f);

    public override string Title => "The Giraffe with a Moustache";

    public override string Story =>
        "Someone drew a funny moustache on the GIRAFFES sign with white chalk!\n\nWho did it? Find all 3 clues.";

    public override string Question => "Who drew on the giraffe sign?";

    public override string Culprit => ZooPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan thought the giraffe would look funny with a moustache. He said sorry and washed the sign " +
        "with Keeper Tara!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case ZooPeople.Meera: return "Not Meera! She draws with a pencil, not chalk.";
            case ZooPeople.Leo: return "Not Leo! He found the sign like that, and his hands are clean.";
            case ZooPeople.Mom: return "Not Mom! Her hands are clean. Who loves cricket?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Rohan, AtPenguins),
        new CastSpot(ZooPeople.Meera, AtElephants),
        new CastSpot(ZooPeople.Leo, AtGiraffes),
        new CastSpot(ZooPeople.Mom, AtFountain),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in ZooPuzzles/Resources/GiraffeMoustache)
        Say(Person(scene, ZooPeople.Rohan), "rohan", "Chalk? Not me! I've been watching the penguins. They're SO funny!");
        Say(Person(scene, ZooPeople.Meera), "meera", "A giraffe with a moustache? That's silly! I've been drawing the elephants in my notebook, with a pencil.");
        Say(Person(scene, ZooPeople.Leo), "leo", "I found the sign like this! Somebody thinks they're very funny.");
        Say(Person(scene, ZooPeople.Mom), "mom", "Somebody needs to clean that sign, and it isn't going to be me!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildSignClue();
        BuildDrawingClue();
        BuildChalkyHandClue(scene);
    }

    // Clue 1: a big curly chalk moustache on the GIRAFFES sign, and chalk dust on the ground under it
    static void BuildSignClue()
    {
        Vector3 board = ZooBuilder.GiraffeSignSpot + new Vector3(0f, ZooBuilder.SignHeight + 0.2f, 0.03f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Chalk Moustache", null, board + new Vector3(0f, 0f, -0.05f), new Vector3(1.7f, 0.75f, 0.3f), Vector3.zero);
        Transform face = SchoolProps.OnSurface(clue, "Chalk Drawing", new Vector3(0f, 0f, 0.05f), Vector3.back);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Capsule, "Chalk Moustache", new Vector3(side * 0.13f, -0.17f, -0.008f), new Vector3(0.06f, 0.13f, 0.006f), Chalk, new Vector3(0f, 0f, side * 70f), face, false, 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Chalk Curl", new Vector3(side * 0.25f, -0.12f, -0.008f), new Vector3(0.06f, 0.06f, 0.006f), Chalk, face, false, 0.1f);
        }
        SchoolProps.Write(face, "HA HA!", new Vector2(0.55f, 0.16f), 0.06f, Chalk).transform.localPosition += new Vector3(0f, 0f, -0.009f);
        Blobs(clue, new Vector3(0f, -1.19f, 0.0f), new Vector3(0.5f, 0f, 0.15f), 16, 0.03f, Chalk, 0.1f, 61);

        ClueBuilder.AddClue(clue.gameObject,
            "Someone drew a big chalk moustache on the GIRAFFES sign! There's chalk dust under it.",
            "Look at the GIRAFFES sign, at the end of the main path.");
    }

    // Clue 2: a chalk drawing of a cricket bat and a ball on the path
    static void BuildDrawingClue()
    {
        Transform clue = ClueAt("Clue - Chalk Drawing", new Vector3(4.0f, 0.012f, 10.3f), new Vector3(1.5f, 0.25f, 0.9f));
        // Four grey paving stones in the path, so the white chalk shows up clearly (chalk on the pale sand is hard to see)
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Paving Stone", new Vector3(x * 0.37f, -0.003f, z * 0.215f), new Vector3(0.71f, 0.004f, 0.41f),
                            new Color(0.5f, 0.52f, 0.55f) * (x == z ? 1f : 0.93f), clue, false, 0.1f);
        Transform ground = SchoolProps.FlatOn(clue, "Path Drawing", Vector3.zero, 0f);
        // The bat: a long blade and a thin handle (thick chalk lines, easy to see)
        SchoolProps.Line(ground, new Vector2(-0.62f, 0f), new Vector2(-0.25f, 0f), 0.045f, Chalk);
        SchoolProps.Line(ground, new Vector2(-0.25f, -0.1f), new Vector2(0.35f, -0.1f), 0.04f, Chalk);
        SchoolProps.Line(ground, new Vector2(-0.25f, 0.1f), new Vector2(0.35f, 0.1f), 0.04f, Chalk);
        SchoolProps.Line(ground, new Vector2(-0.25f, -0.1f), new Vector2(-0.25f, 0.1f), 0.04f, Chalk);
        SchoolProps.Line(ground, new Vector2(0.35f, -0.1f), new Vector2(0.35f, 0.1f), 0.04f, Chalk);
        // The ball, with its seam
        SchoolProps.Circle(ground, new Vector2(0.55f, 0.2f), 0.1f, 0.04f, Chalk);
        SchoolProps.Line(ground, new Vector2(0.48f, 0.2f), new Vector2(0.62f, 0.2f), 0.02f, Chalk);

        ClueBuilder.AddClue(clue.gameObject,
            "A chalk drawing on the path: a cricket bat and a ball! Who loves cricket?",
            "Look at the path near the GIRAFFES sign.");
    }

    // Clue 3: white chalk on Rohan's fingers
    static void BuildChalkyHandClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, ZooPeople.Rohan, "Clue - Chalky Fingers", Chalk, 620);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has white chalk dust on his fingers!",
            "Look at everyone's hands.");
    }
}
