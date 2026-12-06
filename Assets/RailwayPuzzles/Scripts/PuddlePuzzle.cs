using UnityEngine;

// Railway puzzle 8 (easy): a huge puddle is spreading across the platform from the drinking-water tap - somebody left it
// running, and Lata nearly slipped! Mr. Fernandes filled a bucket for his engine and forgot to turn it off. Three clues:
// a black, sooty handprint on the tap, wet sooty bootprints from the puddle towards the engine, and a bucket of water
// marked "LITTLE STAR No. 7" by the engine.
public class PuddlePuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "Puddle/";

    static readonly Color PuddleBlue = new Color(0.45f, 0.55f, 0.65f);
    static readonly Color WetSoot = new Color(0.1f, 0.1f, 0.11f);

    public override string Title => "The Puddle on Platform 1";

    public override string Story =>
        "SPLASH! Somebody left the drinking-water tap running, and a huge puddle is spreading across Platform 1. " +
        "Lata nearly slipped over with a whole tray of chai!\n\n" +
        "Who left the tap running? Find all 3 clues.";

    public override string Question => "Who left the tap running?";

    public override string Culprit => RailwayPeople.Fernandes;

    public override string SolvedText =>
        "Correct! Mr. Fernandes filled a bucket with water for Little Star - steam engines are very thirsty - and hurried back " +
        "to his engine, forgetting to turn off the tap. He mops up the puddle himself, and promises to check every tap twice!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Mom: return "Not Mom! She filled her water bottle this morning - but the handprint on the tap is black with soot.";
            case RailwayPeople.Lata: return "Not Lata! She nearly slipped in the puddle - and her hands are clean from washing glasses.";
            case RailwayPeople.Bose: return "Not Mr. Bose! His white uniform is spotless - not a speck of soot anywhere!";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Fernandes, AtEngineCab),
        new CastSpot(RailwayPeople.Mom, AtBookstall),
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
        new CastSpot(RailwayPeople.Bose, UnderTheClock),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BuildPuddle();

        // What each person says (in RailwayPuzzles/Resources/Puddle)
        Say(Person(scene, RailwayPeople.Fernandes), "fernandes", "A puddle? I've been right here by my engine. Little Star needs lots of looking after!");
        Say(Person(scene, RailwayPeople.Mom), "mom", "I filled my water bottle at that tap this morning. I'm sure I turned it off!");
        Say(Person(scene, RailwayPeople.Lata), "lata", "I nearly slipped with a whole tray of chai! Who left that tap running?");
        Say(Person(scene, RailwayPeople.Bose), "bose", "Water all over my platform! Somebody could slip and hurt themselves.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildHandprintClue();
        BuildBootprintsClue();
        BuildBucketClue();
    }

    // The big shiny puddle spreading out from the tap, and a trickle still running
    static void BuildPuddle()
    {
        Transform puddle = new GameObject("Big Puddle").transform;
        Vector3 c = new Vector3(RailwayBuilder.WaterTap.x, 0.006f, -4.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Puddle", c, new Vector3(2.4f, 0.002f, 2.6f), PuddleBlue, puddle, false, 0.95f);
        Shapes.Part(PrimitiveType.Cylinder, "Puddle", c + new Vector3(-0.9f, 0.001f, 0.6f), new Vector3(1.4f, 0.002f, 1.2f), PuddleBlue, puddle, false, 0.95f);
        Shapes.Part(PrimitiveType.Cube, "Running Water", RailwayBuilder.WaterTap + new Vector3(0f, -0.12f, 0.04f), new Vector3(0.02f, 0.14f, 0.02f), new Color(0.7f, 0.85f, 0.95f), puddle, false, 0.95f);
    }

    // Clue 1: a black, sooty handprint on the tap's handle and the wall beside it
    static void BuildHandprintClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sooty Handprint", null, RailwayBuilder.WaterTap + new Vector3(0f, 0.02f, 0.02f), new Vector3(0.4f, 0.35f, 0.25f), Vector3.zero);
        Transform wall = SchoolProps.OnSurface(clue, "Handprint", new Vector3(0.12f, 0.08f, -0.012f), Vector3.forward);
        Shapes.Part(PrimitiveType.Sphere, "Soot Palm", new Vector3(0f, 0f, -0.002f), new Vector3(0.07f, 0.08f, 0.004f), WetSoot, wall, false, 0.2f);
        for (int f = 0; f < 4; f++)
            Shapes.Part(PrimitiveType.Capsule, "Soot Finger", new Vector3(-0.03f + f * 0.02f, 0.06f + (f == 1 || f == 2 ? 0.01f : 0f), -0.002f), new Vector3(0.015f, 0.025f, 0.004f), WetSoot, wall, false, 0.2f);

        ClueBuilder.AddClue(clue.gameObject,
            "A BLACK, SOOTY HANDPRINT on the wall right next to the tap - and soot on the tap's handle too. Whoever turned it on had very dirty hands!",
            "Look closely at the drinking-water tap.");
    }

    // Clue 2: wet, sooty bootprints from the puddle back towards the engine
    static void BuildBootprintsClue()
    {
        Vector3 from = new Vector3(15.6f, 0f, -3.8f), to = new Vector3(12.8f, 0f, -0.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wet Bootprints", null, (from + to) / 2f, new Vector3(3.2f, 0.2f, 3.6f), new Vector3(0f, 0.05f, 0f));
        CarnivalProps.FootPrints(clue, from - (from + to) / 2f, to - (from + to) / 2f, 7, 0.3f, 0.12f, WetSoot);
        CarnivalProps.FootPrints(null, to + new Vector3(-0.4f, 0f, 0.2f), new Vector3(10.6f, 0f, 1.0f), 3, 0.3f, 0.12f, WetSoot);
        ClueBuilder.CoverTrail(clue, new[] { from, to, new Vector3(10.6f, 0f, 1.0f) }, 0.8f); // every part of the trail can be clicked

        ClueBuilder.AddClue(clue.gameObject,
            "Big wet BOOTPRINTS, black with soot, walk out of the puddle... and off along the platform towards the steam engine.",
            "Look at the floor between the puddle and the engine.");
    }

    // Clue 3: a bucket full of water by the engine, marked LITTLE STAR No. 7
    static void BuildBucketClue()
    {
        Vector3 spot = new Vector3(8.4f, 0f, 1.35f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Water Bucket", null, spot, new Vector3(0.5f, 0.5f, 0.5f), new Vector3(0f, 0.2f, 0f));
        CarnivalProps.Bucket(clue, Vector3.zero, true);
        Transform label = SchoolProps.OnSurface(clue, "Bucket Label", new Vector3(0f, 0.15f, -0.14f), Vector3.back);
        SchoolProps.Write(label, "LITTLE STAR\nNo. 7", Vector2.zero, 0.035f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "A bucket FULL of fresh water next to the steam engine, with \"LITTLE STAR No. 7\" painted on it. Steam engines need lots of water...",
            "Look on the platform next to the steam engine.");
    }
}
