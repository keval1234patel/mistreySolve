using UnityEngine;

// Railway puzzle 3 (easy): Lata poured three glasses of tea - and they vanished from her tray before anyone paid!
// Dad took them to the waiting room for the family (one for him, one for Mom, one for Dadi) and forgot to pay.
// Three clues: three wet rings on Lata's tray where the glasses stood, drips of tea on the platform going west to
// the waiting room, and the three glasses on a waiting-room bench, next to a newspaper open at the cricket page.
public class MissingChaiPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "MissingChai/";

    // The three glasses that went missing (out of the six on Lata's tray)
    const int MissingGlasses = 3;

    public override string Title => "The Case of the Missing Tea";

    public override string Story =>
        "Lata poured three glasses of tea. When she turned round, they were gone! Nobody paid for them.\n\nWho took " +
        "them? Find all 3 clues.";

    public override string Question => "Who took the three glasses of tea?";

    public override string Culprit => RailwayPeople.Dad;

    public override string SolvedText =>
        "Correct! Dad took three glasses of tea to the waiting room for himself, Mom and Dadi. He was so busy reading the " +
        "cricket news that he forgot to pay!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Lata: return "Not Lata! It's her own tea.";
            case RailwayPeople.Dadi: return "Not Dadi! The newspaper is open at the cricket page, and Dadi never reads the cricket.";
            case RailwayPeople.Fernandes: return "Not Mr. Fernandes! The glasses have no sooty fingerprints.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Dad, UnderTheClock),
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
        new CastSpot(RailwayPeople.Dadi, AtTimetable),
        new CastSpot(RailwayPeople.Fernandes, AtEngineCab),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Three glasses are missing from Lata's tray
        HideGlasses();

        // Dad has no coffee mug in his hand in this puzzle: he took a tea for himself, and his
        // "I only drink coffee... mostly" should sound like a fib, not be backed up by a mug
        foreach (Transform part in Person(scene, RailwayPeople.Dad).GetComponentsInChildren<Transform>())
            if (part.name == "Coffee Mug" || part.name == "Coffee" || part.name == "Mug Handle") part.gameObject.SetActive(false);

        // What each person says (in RailwayPuzzles/Resources/MissingChai)
        Say(Person(scene, RailwayPeople.Dad), "dad", "Tea? Me? You know I only drink coffee. Mostly. Usually.");
        Say(Person(scene, RailwayPeople.Lata), "lata", "I poured three glasses, turned round to get the samosas, and whoosh - they were gone!");
        Say(Person(scene, RailwayPeople.Dadi), "dadi", "I would love a glass of Lata's tea. Nobody has brought me one yet!");
        Say(Person(scene, RailwayPeople.Fernandes), "fernandes", "I've been busy oiling Little Star all morning. Look at my hands!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildTrayClue();
        BuildDripsClue();
        BuildGlassesClue();
    }

    // Take the first three tea glasses off Lata's tray
    static void HideGlasses()
    {
        int hidden = 0;
        foreach (Transform glass in RailwayBuilder.ChaiGlasses)
        {
            if (glass.name != "Chai Glass" || hidden >= MissingGlasses) continue;
            glass.gameObject.SetActive(false);
            hidden++;
        }
    }

    // Clue 1: three wet brown rings on Lata's tray, where the glasses stood
    static void BuildTrayClue()
    {
        Vector3 tray = RailwayBuilder.ChaiCounterTop + new Vector3(-1.2f, 0.016f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wet Rings", null, tray, new Vector3(0.6f, 0.25f, 0.45f), new Vector3(0f, 0.08f, 0f));
        for (int i = 0; i < MissingGlasses; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Chai Ring", new Vector3(-0.18f + i * 0.17f, 0.002f, -0.07f), new Vector3(0.055f, 0.002f, 0.055f), RailwayProps.ChaiBrown, clue, false, 0.6f);

        ClueBuilder.AddClue(clue.gameObject,
            "Three wet rings on Lata's tray, where the three glasses of tea were.",
            "Look at the tray on Lata's counter.");
    }

    // Clue 2: drips of tea on the platform, going west from the stall towards the waiting room
    static void BuildDripsClue()
    {
        // Along the platform in front of the building, then in through the open front of the waiting room
        Vector3[] path = { new Vector3(6.2f, 0.004f, -3.8f), new Vector3(-6.8f, 0.004f, -5.0f), new Vector3(-9.6f, 0.007f, -9.4f) };
        int[] drops = { 26, 8 };
        Vector3 middle = new Vector3(0.2f, 0f, -4.5f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Chai Drips", null, middle, new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.05f, 0f));
        ClueBuilder.CoverTrail(clue, path, 0.8f); // every footprint/drip along the trail can be clicked
        for (int leg = 0; leg < drops.Length; leg++)
            for (int i = 0; i < drops[leg]; i++)
            {
                Vector3 drop = Vector3.Lerp(path[leg], path[leg + 1], i / (float)drops[leg]) + new Vector3(Mathf.Sin(i * 1.3f) * 0.08f, 0f, Mathf.Sin(i * 1.7f) * 0.1f);
                Shapes.Part(PrimitiveType.Cylinder, "Chai Drip", drop, new Vector3(0.05f, 0.002f, 0.04f), RailwayProps.ChaiBrown, null, false, 0.6f);
            }

        ClueBuilder.AddClue(clue.gameObject,
            "Drips of tea go from Lata's stall towards the waiting room!",
            "Look at the floor between the tea stall and the ticket office.");
    }

    // Clue 3: the three glasses on a waiting-room bench, beside a newspaper open at the cricket page
    static void BuildGlassesClue()
    {
        Vector3 seat = RailwayBuilder.WaitingBenches[1] + new Vector3(0f, RailwayBuilder.BenchSeatY, 0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Three Glasses", null, seat, new Vector3(1.2f, 0.35f, 0.5f), new Vector3(0f, 0.12f, 0f));
        RailwayProps.ChaiGlass(clue, new Vector3(-0.35f, 0f, 0f), false);
        RailwayProps.ChaiGlass(clue, new Vector3(-0.22f, 0f, 0.04f), false);
        RailwayProps.ChaiGlass(clue, new Vector3(-0.28f, 0f, -0.08f), true);
        RailwayProps.Newspaper(clue, new Vector3(0.25f, 0.004f, 0f), 0f, "CRICKET: INDIA WIN!");

        ClueBuilder.AddClue(clue.gameObject,
            "Lata's three glasses are on a bench in the waiting room, next to a newspaper open at the cricket page!",
            "Look on the benches in the waiting room.");
    }
}
