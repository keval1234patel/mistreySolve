using UnityEngine;

// Railway puzzle 6 (easy): TOOOOOT! The steam engine's horn went off all by itself - everyone jumped and all the
// pigeons flew up. Dadi wanted a peek inside the engine; Mr. Fernandes helped her up the steps, and she grabbed the horn
// cord, thinking it was a handrail. Three clues: Dadi's glasses case on the cab's window sill, cream wool threads (from
// her shawl) caught on the horn cord, and little round walking-stick marks in the coal dust by the cab steps.
public class WhoTootedPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "WhoTooted/";

    static readonly Color ShawlCream = new Color(0.95f, 0.9f, 0.78f);
    static readonly Color CoalDust = new Color(0.2f, 0.19f, 0.18f);

    public override string Title => "Who Tooted the Horn?";

    public override string Story =>
        "TOOOOOOT! The steam engine's horn went off all by itself - everybody jumped, and every pigeon on the platform flew " +
        "up in fright! Mr. Fernandes says only somebody inside the cab could have pulled the horn cord.\n\n" +
        "Who tooted the horn? Find all 3 clues.";

    public override string Question => "Who tooted the engine's horn?";

    public override string Culprit => RailwayPeople.Dadi;

    public override string SolvedText =>
        "Correct! Dadi wanted a peek inside the engine. Mr. Fernandes helped her up the steps, and she grabbed the horn cord, " +
        "thinking it was a handrail - TOOOOOT! Everybody laughed, and Mr. Fernandes says Dadi has the loudest toot on the railway.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Fernandes: return "Not Mr. Fernandes! He was oiling the wheels at the front of the engine when the horn went off.";
            case RailwayPeople.Rohan: return "Not Rohan! He loves trains, but the cream wool on the horn cord is from a shawl - and Rohan doesn't wear one.";
            case RailwayPeople.Bose: return "Not Mr. Bose! He was in his office - and his white uniform isn't made of cream wool.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Dadi, UnderTheClock),
        new CastSpot(RailwayPeople.Fernandes, AtEngineFront),
        new CastSpot(RailwayPeople.Rohan, AtCarriageDoor),
        new CastSpot(RailwayPeople.Bose, AtOfficeDoor),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in RailwayPuzzles/Resources/WhoTooted)
        Say(Person(scene, RailwayPeople.Dadi), "dadi", "Did you hear that TOOT? I nearly jumped out of my sandals! Such a big engine.");
        Say(Person(scene, RailwayPeople.Fernandes), "fernandes", "I was oiling the front wheels when Little Star tooted. Only someone in the cab could do that!");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "I wish it was me! I've always wanted to toot a real train horn.");
        Say(Person(scene, RailwayPeople.Bose), "bose", "That horn is only for emergencies! All my pigeons flew away.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildGlassesCaseClue();
        BuildWoolClue();
        BuildStickMarksClue();
    }

    // Clue 1: a glasses case with DADI written on it, left on the sill of the cab window
    static void BuildGlassesCaseClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Glasses Case", null, RailwayBuilder.CabSill + new Vector3(-0.3f, 0.02f, 0f), new Vector3(0.4f, 0.25f, 0.35f), new Vector3(0f, 0.06f, 0f));
        CarnivalProps.GlassesCase(clue, Vector3.zero, 10f, new Color(0.55f, 0.2f, 0.4f));
        Transform label = SchoolProps.FlatOn(clue, "Case Label", new Vector3(0f, 0.037f, 0f), 180f);
        SchoolProps.Write(label, "DADI", Vector2.zero, 0.025f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "A purple glasses case on the sill of the engine's cab window, with DADI written on it! Someone was in the cab with their glasses.",
            "Look through the big window of the engine's cab.");
    }

    // Clue 2: soft cream wool threads caught on the horn cord's wooden handle
    static void BuildWoolClue()
    {
        Transform cord = RailwayBuilder.HornCord;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wool on the Horn Cord", cord, new Vector3(0f, -0.75f, 0f), new Vector3(0.3f, 0.4f, 0.3f), Vector3.zero);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Wool Thread", new Vector3(-0.02f + i * 0.015f, -0.08f - i * 0.01f, 0.02f), new Vector3(0.004f, 0.07f, 0.004f), ShawlCream, new Vector3(0f, 0f, -20f + i * 15f), clue, false, 0.1f);

        ClueBuilder.AddClue(clue.gameObject,
            "Soft CREAM WOOL threads are caught on the handle of the horn cord - like threads from a warm woollen shawl!",
            "Look at the horn cord hanging inside the engine's cab.");
    }

    // Clue 3: round walking-stick marks next to small footprints in the coal dust by the cab steps
    static void BuildStickMarksClue()
    {
        Vector3 from = new Vector3(4.2f, 0f, -0.8f), to = new Vector3(4.9f, 0f, 1.7f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Stick Marks", null, (from + to) / 2f, new Vector3(1.4f, 0.2f, 2.8f), new Vector3(0f, 0.05f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Coal Dust", new Vector3(0f, 0.004f, 0f), new Vector3(1.2f, 0.003f, 2.6f), CoalDust * 1.8f, new Vector3(0f, 15f, 0f), clue, false, 0.05f);
        CarnivalProps.FootPrints(clue, from - (from + to) / 2f, to - (from + to) / 2f, 6, 0.22f, 0.09f, CoalDust);
        for (int i = 0; i < 5; i++) // the round marks of a walking stick, beside the footprints
            Shapes.Part(PrimitiveType.Cylinder, "Stick Mark", Vector3.Lerp(from, to, i / 4f) - (from + to) / 2f + new Vector3(0.22f, 0.008f, 0f), new Vector3(0.05f, 0.002f, 0.05f), CoalDust * 0.6f, clue, false, 0.05f);

        ClueBuilder.AddClue(clue.gameObject,
            "Small footprints in the coal dust go up to the engine's cab steps - and next to them, little ROUND marks, like the tip of a WALKING STICK!",
            "Look at the platform floor near the steps of the engine's cab.");
    }
}
