using UnityEngine;

// Museum puzzle 12 (medium): someone wrapped a long, woolly purple scarf round the mummy case! Dadi thought the mummy
// looked cold, so she gave him the scarf she was knitting. Four clues:
//   1. the purple scarf wrapped round the mummy case
//   2. knitting needles and a ball of purple wool on the Egypt bench
//   3. a long purple wool thread on the floor, from the Egypt bench to the benches in front of Rexy (Dadi's bench)
//   4. the trick: Mom has a scarf too - but hers is red and silky, not purple and woolly
// "Ask again": once the knitting is found, Dadi owns up.
public class MummyScarfPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MummyScarf/";

    static readonly Color Wool = new Color(0.55f, 0.3f, 0.75f);
    static readonly Color SilkRed = new Color(0.9f, 0.15f, 0.2f);

    public override string Title => "The Mummy's Scarf";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Someone wrapped a long, woolly purple scarf around the mummy case! Dr. Iyer is puzzled.\n\nWho did it? " +
        "Find all 4 clues. One clue may trick you!";

    public override string Question => "Who put the scarf on the mummy case?";

    public override string Culprit => MuseumPeople.Dadi;

    public override string SolvedText =>
        "Correct! Dadi thought the mummy looked cold, so she gave him the scarf she was knitting. Dr. Iyer laughed " +
        "and said mummies never get cold!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case MuseumPeople.Mom: return "Not Mom! Her scarf is red and silky, not purple and woolly.";
            case MuseumPeople.Iyer: return "Not Dr. Iyer! She wants to know who did it.";
            case MuseumPeople.Nina: return "Not Nina! Who has knitting needles and purple wool?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Iyer, AtMummy),
        new CastSpot(MuseumPeople.Dadi, AtWestBench),
        new CastSpot(MuseumPeople.Mom, AtKnight),
        NinaAtDesk,
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in MuseumPuzzles/Resources/MummyScarf)
        SuspectNPC dadi = Person(scene, MuseumPeople.Dadi);
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "Look at the mummy case! Somebody wrapped a woolly scarf around it. Who did this?");
        Say(dadi, "dadi", "A scarf? Hmm. I've been sitting here, resting my legs. This museum is very big, dear!");
        Say(Person(scene, MuseumPeople.Mom), "mom", "I have a scarf too, but mine is red and silky. Isn't it pretty?");
        Say(Person(scene, MuseumPeople.Nina), "nina", "The mummy case is thousands of years old. We must never touch it!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildScarfClue();
        ClueObject knitting = BuildKnittingClue();
        BuildThreadClue();
        BuildRedScarfClue(scene);

        // "Ask again": once the knitting is found, Dadi owns up
        SayAgain(dadi, knitting, "dadi_again", "Oh, you found my knitting! Yes, it was me. The poor mummy looked so cold in that old case!");
    }

    // Clue 1: the purple scarf, wrapped twice round the mummy case, with its ends hanging down
    static void BuildScarfClue()
    {
        Transform clue = ClueAt("Clue - Purple Scarf", MuseumBuilder.MummySpot + new Vector3(0.25f, 0f, 0f), new Vector3(1.2f, 2.1f, 1.2f));
        Transform onCase = new GameObject("On Mummy").transform;
        onCase.SetParent(clue, false);
        onCase.position = MuseumBuilder.MummySpot;
        onCase.rotation = Quaternion.Euler(0f, 90f, 0f); // like the case: its front faces east
        for (int band = 0; band < 2; band++)
        {
            float y = 1.32f - band * 0.16f;
            Shapes.Part(PrimitiveType.Cylinder, "Wool Scarf", new Vector3(0f, y, 0.02f), new Vector3(0.82f, 0.06f, 0.56f), Wool, new Vector3(0f, 0f, band * 6f - 3f), onCase, false, 0.1f);
            for (int s = -2; s <= 2; s++) // knitted stripes
                Shapes.Part(PrimitiveType.Cube, "Wool Stripe", new Vector3(s * 0.08f, y, 0.3f), new Vector3(0.02f, 0.12f, 0.01f), Wool * 0.8f, onCase, false, 0.1f);
        }
        for (int end = 0; end < 2; end++) // the two ends, hanging down the front
        {
            Vector3 top = new Vector3(0.12f + end * 0.1f, 1.25f, 0.31f);
            Shapes.Part(PrimitiveType.Cube, "Wool Scarf", top + new Vector3(0f, -0.3f, 0f), new Vector3(0.13f, 0.6f, 0.03f), Wool, new Vector3(0f, 0f, end * 8f - 4f), onCase, false, 0.1f);
            for (int t = 0; t < 4; t++)
                Shapes.Part(PrimitiveType.Cube, "Wool Tassel", top + new Vector3(-0.05f + t * 0.033f, -0.66f, 0f), new Vector3(0.012f, 0.1f, 0.012f), Wool * 0.85f, onCase, false, 0.1f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "A long, woolly purple scarf, wrapped around the mummy case!",
            "Look at the mummy case in the Egypt corner.");
    }

    // Clue 2: knitting needles and a ball of purple wool on the Egypt bench
    static ClueObject BuildKnittingClue()
    {
        Transform clue = ClueAt("Clue - Knitting", OnBench(MuseumBuilder.EgyptBench, new Vector3(0f, 0f, 0.3f)), new Vector3(0.6f, 0.35f, 0.6f));
        Shapes.Part(PrimitiveType.Sphere, "Wool Ball", new Vector3(0.02f, 0.08f, -0.08f), Vector3.one * 0.15f, Wool, clue, false, 0.1f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Wool Thread", new Vector3(0.02f, 0.08f, -0.08f), new Vector3(0.155f, 0.006f, 0.155f), Wool * 0.8f, new Vector3(i * 60f, 0f, 30f), clue, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Knitting Needle", new Vector3(0.02f + side * 0.03f, 0.02f, 0.12f), new Vector3(0.012f, 0.17f, 0.012f), new Color(0.8f, 0.8f, 0.85f), new Vector3(90f, side * 12f, 0f), clue, false, 0.9f);

        return ClueBuilder.AddClue(clue.gameObject,
            "Knitting needles and a ball of purple wool on the bench. The same wool as the scarf!",
            "Look on the bench in the Egypt corner.");
    }

    // Clue 3: a long purple wool thread on the floor, from the Egypt bench to the benches in front of Rexy
    static void BuildThreadClue()
    {
        Vector3[] path = { new Vector3(-7.6f, 0f, 5.6f), new Vector3(-6.6f, 0f, 1.6f), new Vector3(-5.0f, 0f, -1.4f), new Vector3(-4.1f, 0f, -2.4f) };
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wool Thread", null, path[1], new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.1f, 0f));
        ClueBuilder.CoverTrail(clue, path, 0.8f);
        for (int leg = 0; leg < path.Length - 1; leg++)
        {
            int bits = Mathf.Max(3, (int)(Vector3.Distance(path[leg], path[leg + 1]) / 0.3f));
            Vector3 from = path[leg];
            for (int i = 1; i <= bits; i++)
            {
                Vector3 to = Vector3.Lerp(path[leg], path[leg + 1], i / (float)bits) + new Vector3(Mathf.Sin(i * 1.9f + leg) * 0.06f, 0f, 0f);
                CarnivalProps.Piece(clue, "Wool Thread", clue.InverseTransformPoint(from + Vector3.up * 0.012f), clue.InverseTransformPoint(to + Vector3.up * 0.012f), 0.022f, Wool, 0.1f);
                from = to;
            }
        }

        ClueBuilder.AddClue(clue.gameObject,
            "A long purple wool thread on the floor. It goes from the Egypt bench to the benches in front of Rexy.",
            "Look at the floor between the Egypt corner and Rexy.");
    }

    // Clue 4 (the trick): Mom's scarf - red and silky
    static void BuildRedScarfClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, MuseumPeople.Mom, "Clue - Red Silk Scarf", new Vector3(0f, 1.42f, 0.05f), new Vector3(0.4f, 0.35f, 0.35f));
        Shapes.Part(PrimitiveType.Cylinder, "Silk Scarf", new Vector3(0f, 0.04f, -0.05f), new Vector3(0.24f, 0.03f, 0.22f), SilkRed, clue, false, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Silk Scarf", new Vector3(0.06f, -0.08f, 0.06f), new Vector3(0.07f, 0.2f, 0.015f), SilkRed, new Vector3(0f, 0f, 10f), clue, false, 0.85f);

        ClueBuilder.AddClue(clue.gameObject,
            "Mom has a scarf too. But hers is red and silky, not purple and woolly!",
            "Look at what everyone is wearing.");
    }
}
