using UnityEngine;

// Beach puzzle 1 (easy): Meera's sandcastle for the contest has been knocked flat.
// Dad walked straight through it with his nose in his newspaper (and his coffee in his hand)! Three clues:
// coffee drips all over the ruined castle, a page of his BEACH TIMES newspaper beside it, and big grown-up
// shoe prints walking out of the castle towards the picnic umbrella.
public class SandcastlePuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "Sandcastle/";

    static readonly Color CoffeeBrown = new Color(0.35f, 0.2f, 0.1f);
    static readonly Color PrintInSand = new Color(0.7f, 0.58f, 0.4f);

    public override string Title => "Who Knocked Down the Sandcastle?";

    public override string Story =>
        "Meera spent all morning building the best sandcastle on the beach for the contest - four towers, a moat and a flag! " +
        "But now it has been knocked flat. Only one tower is still standing.\n\n" +
        "Who knocked down the sandcastle? Find all 3 clues.";

    public override string Question => "Who knocked down Meera's sandcastle?";

    public override string Culprit => BeachPeople.Dad;

    public override string SolvedText =>
        "Correct! Dad was reading his newspaper as he walked back from the ice-cream van - with his coffee in his other hand - " +
        "and he walked right through Meera's sandcastle without even noticing! He said sorry and helped her build an even bigger one.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case BeachPeople.Meera: return "Not Meera! It was her own sandcastle - she spent all morning building it.";
            case BeachPeople.Kiran: return "Not Kiran! She was up on her lifeguard tower, watching the swimmers.";
            case BeachPeople.Rohan: return "Not Rohan! His trainers are small - those shoe prints are a grown-up's. And he was playing cricket.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Dad, AtPicnic),
        new CastSpot(BeachPeople.Meera, AtSandcastles),
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
        new CastSpot(BeachPeople.Rohan, AtCricketPitch),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BeachBuilder.MeerasCastle.gameObject.SetActive(false); // knocked flat...

        // What each person says (in BeachPuzzles/Resources/Sandcastle)
        Say(Person(scene, BeachPeople.Dad), "dad", "I've been reading my newspaper under the umbrella. Very quietly. Nothing happened.");
        Say(Person(scene, BeachPeople.Meera), "meera", "My sandcastle! It had four towers and a moat. Now it's just a pile of sand!");
        Say(Person(scene, BeachPeople.Kiran), "kiran", "I was watching the swimmers. Then I heard a big squish behind me!");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "Not me! I've been playing cricket at the other end of the beach all afternoon.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildCoffeeClue();
        BuildNewspaperClue();
        BuildShoePrintsClue();
    }

    // Clue 1: the ruined castle, with brown coffee drips all over it
    static void BuildCoffeeClue()
    {
        Vector3 spot = BeachBuilder.CastleSpot;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Coffee on the Castle", null, spot, new Vector3(1.9f, 0.6f, 1.9f), new Vector3(0f, 0.2f, 0f));
        BeachProps.SandcastleRuin(clue, Vector3.zero, 1.6f, 11);
        Vector3[] drips = { new Vector3(0.2f, 0.2f, -0.1f), new Vector3(-0.1f, 0.18f, 0.2f), new Vector3(0.35f, 0.12f, 0.15f), new Vector3(0f, 0.22f, -0.3f), new Vector3(-0.3f, 0.12f, -0.2f) };
        foreach (Vector3 d in drips)
            Shapes.Part(PrimitiveType.Sphere, "Coffee Drip", d, new Vector3(0.07f, 0.012f, 0.05f), CoffeeBrown, clue, false, 0.7f);

        ClueBuilder.AddClue(clue.gameObject,
            "The sandcastle has been squashed flat - and there are brown COFFEE drips splashed all over the sand! Who walks around with a cup of coffee?",
            "Look closely at what's left of Meera's sandcastle.");
    }

    // Clue 2: a page of the BEACH TIMES newspaper lying next to the ruin
    static void BuildNewspaperClue()
    {
        Vector3 spot = BeachBuilder.CastleSpot + new Vector3(-1.4f, 0.012f, -1.0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Newspaper Page", null, spot, new Vector3(0.6f, 0.15f, 0.6f), new Vector3(0f, 0.04f, 0f));
        Transform paper = SchoolProps.Note(clue, Vector3.zero, 200f, new Vector2(0.32f, 0.42f), "", 0.02f, SchoolProps.Ink);
        SchoolProps.Write(paper, "BEACH TIMES", new Vector2(0f, 0.16f), 0.036f, Color.black);
        SchoolProps.Write(paper, "Cricket Scores\nInside!", new Vector2(-0.05f, 0.08f), 0.02f, Color.black);
        for (int i = 0; i < 5; i++)
            SchoolProps.Line(paper, new Vector2(-0.13f, 0.02f - i * 0.04f), new Vector2(0.13f, 0.02f - i * 0.04f), 0.008f, new Color(0.5f, 0.5f, 0.5f), 0.001f);
        SchoolProps.Circle(paper, new Vector2(0.07f, -0.12f), 0.04f, 0.006f, CoffeeBrown, 14); // a coffee-cup ring on it

        ClueBuilder.AddClue(clue.gameObject,
            "A page of the BEACH TIMES newspaper - open at the cricket scores - is lying in the sand next to the ruin. It has a coffee-cup ring on it!",
            "Is there anything lying on the sand next to the ruined castle?");
    }

    // Clue 3: big grown-up shoe prints walking out of the castle towards the picnic umbrella
    static void BuildShoePrintsClue()
    {
        Vector3 from = new Vector3(-4.3f, 0f, 4.2f), to = new Vector3(-2.6f, 0f, 3.0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Big Shoe Prints", null, (from + to) / 2f, new Vector3(2.2f, 0.2f, 1.8f), new Vector3(0f, 0.05f, 0f));
        CarnivalProps.FootPrints(clue, from - (from + to) / 2f, to - (from + to) / 2f, 4, 0.3f, 0.11f, PrintInSand);

        ClueBuilder.AddClue(clue.gameObject,
            "BIG shoe prints walk straight out of the castle - a grown-up's shoes, not bare feet or little trainers. They head towards the picnic umbrella...",
            "Look at the sand round the castle. Can you see any footprints leaving it?");
    }
}
