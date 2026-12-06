using UnityEngine;

// Railway puzzle 20 (hard, TWO culprits): Lata made 20 samosas for the passengers' breakfast - and while she fetched the
// milk, 16 of them vanished! Mr. Fernandes invited Dad up into the engine cab to see Little Star, and the two of them
// shared a feast of samosas and chai. Six clues:
//   1. Lata's notebook: "9:30 made 20 samosas / 9:45 went for milk / 10:00 only 4 LEFT!" (times)
//   2. black, sooty fingerprints on the white cloth of the samosa basket (Mr. Fernandes)
//   3. a trail of samosa crumbs from the chai stall along the platform to the engine's cab
//   4. in the cab window: two empty chai glasses and a plate of samosa crumbs (two people ate there)
//   5. Dad's newspaper, open at the cricket page, on the driver's seat in the cab
//   6. the trick: Rohan's fingers are red - but it's ketchup, from his sandwich
// "Ask again": once the plate in the cab is found, Mr. Fernandes owns up for both of them.
// The player must pick BOTH Mr. Fernandes and Dad.
public class MissingSamosasPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "MissingSamosas/";

    static readonly Color Crumb = new Color(0.85f, 0.62f, 0.28f);
    static readonly Color Ketchup = new Color(0.85f, 0.1f, 0.08f);
    const int SamosasLeft = 4;

    public override string Title => "The Great Samosa Mystery";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "Lata made 20 hot samosas for the passengers' breakfast. She went to fetch some milk at 9:45 - and when she came back at " +
        "10:00, only 4 were left! Sixteen samosas, gone in fifteen minutes.\n\n" +
        "Who ate the samosas? Find all 6 clues, check the times - and be careful: maybe more than one person did it!";

    public override string Question => "Who ate Lata's samosas?";

    // Two people did it together, and the answer panel lets the player tick more than one name
    public override string Culprit => RailwayPeople.Fernandes;
    public override string[] Culprits => new[] { RailwayPeople.Fernandes, RailwayPeople.Dad };
    public override bool AskForSeveralCulprits => true;

    public override string SolvedText =>
        "Correct! Mr. Fernandes invited Dad up into the cab to see how Little Star works - and they took the samosas with them for a " +
        "little snack. Then a bigger snack. Then sixteen samosas! They pay Lata for every one, and help her make a fresh batch for " +
        "the passengers. Dad says it was the best breakfast of his life.";

    // A wrong answer explains what is missing or who did not do it
    public override string WrongTextForChoice(string[] chosen)
    {
        bool fernandes = System.Array.IndexOf(chosen, RailwayPeople.Fernandes) >= 0;
        bool dad = System.Array.IndexOf(chosen, RailwayPeople.Dad) >= 0;
        if (System.Array.IndexOf(chosen, RailwayPeople.Lata) >= 0)
            return "Not Lata! They were her own samosas - she made them for the passengers.";
        if (System.Array.IndexOf(chosen, RailwayPeople.Rohan) >= 0)
            return "Not Rohan! His fingers are red, but that's KETCHUP from his sandwich - samosa crumbs are golden.";
        if (fernandes && !dad)
            return "You found one of them! But there are TWO chai glasses in the cab - and whose newspaper is on the driver's seat?";
        if (dad && !fernandes)
            return "You found one of them! But there are TWO chai glasses in the cab - and whose sooty fingerprints are on the basket?";
        return WrongText;
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Fernandes, AtEngineFront),
        new CastSpot(RailwayPeople.Dad, InWaitingRoom),
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
        new CastSpot(RailwayPeople.Rohan, AtTrolley),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Lata's basket has only 4 samosas left (the usual basket is swapped for this one)
        RailwayBuilder.SamosaBasket.gameObject.SetActive(false);
        Transform basket = RailwayProps.SamosaBasket(null, RailwayBuilder.ChaiCounterTop, SamosasLeft);

        // What each person says (in RailwayPuzzles/Resources/MissingSamosas)
        SuspectNPC fernandes = Person(scene, RailwayPeople.Fernandes);
        Say(fernandes, "fernandes", "Samosas? I was oiling Little Star's front wheels from 9:30 till 10:00. Hard work, very hard work!");
        Say(Person(scene, RailwayPeople.Dad), "dad", "I was reading the newspaper in the waiting room, from 9:30 till 10:15. Very quiet. Very boring.");
        Say(Person(scene, RailwayPeople.Lata), "lata", "Twenty samosas at 9:30! I went for milk at 9:45, and at 10:00 there were only four left!");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "I had a ketchup sandwich for breakfast. With LOTS of ketchup!");

        // The 6 clues (the Hints panel lists them in this order)
        BuildNotebookClue();
        BuildFingerprintsClue(basket);
        BuildCrumbTrailClue();
        ClueObject cabPlate = BuildCabPlateClue();
        BuildNewspaperClue();
        BuildKetchupClue(scene);

        // "Ask again": once the plate in the cab is found, Mr. Fernandes owns up - for both of them
        SayAgain(fernandes, cabPlate, "fernandes_again", "Oh dear, you've caught us! I showed your Dad round Little Star, and we had a samosa. Then another. And another...");
    }

    // Clue 1: Lata's notebook on her counter
    static void BuildNotebookClue()
    {
        Vector3 spot = RailwayBuilder.ChaiCounterTop + new Vector3(0.65f, 0.002f, 0.12f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Lata's Notebook", null, spot, new Vector3(0.4f, 0.2f, 0.4f), new Vector3(0f, 0.05f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 0f, new Vector2(0.24f, 0.24f), "9:30 made 20 samosas\n9:45 went for milk\n10:00 only 4 LEFT!!\n16 GONE!", 0.018f, new Color(0.7f, 0.1f, 0.1f));

        ClueBuilder.AddClue(clue.gameObject,
            "Lata's notebook: \"9:30 made 20 samosas. 9:45 went for milk. 10:00 only 4 LEFT!! 16 GONE!\" They vanished between 9:45 and 10:00.",
            "Look on Lata's chai counter, next to the samosas.");
    }

    // Clue 2: black, sooty fingerprints on the white cloth in the samosa basket
    static void BuildFingerprintsClue(Transform basket)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sooty Fingerprints", basket, Vector3.zero, new Vector3(0.45f, 0.25f, 0.45f), new Vector3(0f, 0.1f, 0f));
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Sphere, "Sooty Fingerprint", Quaternion.Euler(0f, i * 25f - 40f, 0f) * new Vector3(0f, 0.098f, 0.1f), new Vector3(0.025f, 0.003f, 0.035f), RailwayProps.Soot, new Vector3(0f, i * 25f, 0f), clue, false, 0.1f);

        ClueBuilder.AddClue(clue.gameObject,
            "BLACK, SOOTY FINGERPRINTS all over the white cloth in the samosa basket! Whoever took the samosas had hands black with soot.",
            "Look closely at Lata's samosa basket.");
    }

    // Clue 3: a trail of golden samosa crumbs from the chai stall to the steam engine's cab
    static void BuildCrumbTrailClue()
    {
        Vector3 from = new Vector3(7.8f, 0.006f, -3.9f), to = new Vector3(5.4f, 0.006f, 1.5f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Crumb Trail", null, (from + to) / 2f, new Vector3(2.2f, 0.2f, 5.2f), new Vector3(0f, 0.05f, 0f));
        ClueBuilder.CoverTrail(clue, new[] { from, to }, 0.8f); // every part of the trail can be clicked
        for (int i = 0; i < 22; i++)
        {
            Vector3 crumb = Vector3.Lerp(from, to, i / 21f) + new Vector3(Mathf.Sin(i * 2.3f) * 0.15f, 0f, 0f) - (from + to) / 2f;
            Shapes.Part(PrimitiveType.Sphere, "Samosa Crumb", crumb, new Vector3(0.03f, 0.012f, 0.025f), Crumb, clue, false, 0.3f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "A trail of golden SAMOSA CRUMBS goes from Lata's stall, across the platform... right up to the steps of the steam engine's cab!",
            "Look at the platform floor between the chai stall and the steam engine.");
    }

    // Clue 4: two empty chai glasses and a plate covered in samosa crumbs, on the sill of the cab window
    static ClueObject BuildCabPlateClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Plate in the Cab", null, RailwayBuilder.CabSill + new Vector3(0.1f, 0.02f, 0f), new Vector3(0.9f, 0.3f, 0.35f), new Vector3(0f, 0.08f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Plate Steel", new Vector3(0.05f, 0.005f, 0f), new Vector3(0.24f, 0.008f, 0.24f), new Color(0.8f, 0.82f, 0.85f), clue, false, 0.9f);
        SchoolProps.Blobs(clue, new Vector3(0.05f, 0.015f, 0f), new Vector3(0.16f, 0.005f, 0.16f), 14, 0.02f, Crumb, 0.3f, 201);
        RailwayProps.ChaiGlass(clue, new Vector3(-0.25f, 0.002f, 0f), false);
        RailwayProps.ChaiGlass(clue, new Vector3(0.32f, 0.002f, 0.02f), false);

        return ClueBuilder.AddClue(clue.gameObject,
            "In the engine's cab window: a plate covered in SAMOSA CRUMBS - and TWO empty chai glasses. TWO people had a feast in here!",
            "Look through the big window of the steam engine's cab.");
    }

    // Clue 5: Dad's newspaper, open at the cricket page, on the driver's seat inside the cab
    static void BuildNewspaperClue()
    {
        Vector3 seat = RailwayBuilder.DriverSeat;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Newspaper in the Cab", null, seat, new Vector3(0.5f, 0.3f, 0.5f), new Vector3(0f, 0.05f, 0f));
        RailwayProps.Newspaper(clue, Vector3.zero, 180f, "CRICKET: INDIA WIN!");

        ClueBuilder.AddClue(clue.gameObject,
            "On the driver's seat inside the cab: a newspaper, open at the CRICKET page! Who reads the cricket news every single morning...?",
            "Look further inside the engine's cab, on the driver's seat.");
    }

    // Clue 6 (the trick): Rohan's fingers are red with ketchup
    static void BuildKetchupClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, RailwayPeople.Rohan, "Clue - Red Fingers", Ketchup, 777);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's fingers are sticky and RED! Is that from the samosas...? (Samosa crumbs are golden, though.)",
            "Look at everyone's hands.");
    }
}
