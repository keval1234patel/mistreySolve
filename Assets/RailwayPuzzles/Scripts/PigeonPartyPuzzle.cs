using UnityEngine;

// Railway puzzle 10 (easy): a crowd of pigeons has landed on the bookstall, walking all over the comics! Meera (who loves
// animals) fed them the crusts of her sandwich. Three clues: breadcrumbs scattered all over the bookstall, a paper lunch
// bag with MEERA on it in the bin, and crumbs on Meera's hand.
public class PigeonPartyPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "PigeonParty/";

    static readonly Color Crumbs = new Color(0.8f, 0.58f, 0.3f);   // golden-brown, so they stand out on the pale floor
    static readonly Color PaperBag = new Color(0.78f, 0.62f, 0.42f);

    // Where the extra pigeons stand, round the bookstall
    static readonly Vector3[] PigeonSpots =
    {
        new Vector3(12.1f, 0f, -3.6f), new Vector3(12.9f, 0f, -4.1f), new Vector3(13.8f, 0f, -3.5f), new Vector3(14.6f, 0f, -4.2f),
        new Vector3(15.2f, 0f, -3.4f), new Vector3(13.3f, 0f, -2.9f),
    };

    public override string Title => "The Pigeon Party";

    public override string Story =>
        "Coo, coo, COO! A crowd of pigeons has landed at the bookstall - they're walking all over the comics and pecking at " +
        "everything! Somebody must have been feeding them.\n\n" +
        "Who invited the pigeons to a party? Find all 3 clues.";

    public override string Question => "Who fed the pigeons?";

    public override string Culprit => RailwayPeople.Meera;

    public override string SolvedText =>
        "Correct! Meera felt sorry for the hungry pigeons and fed them the crusts of her sandwich - right next to the bookstall! " +
        "She helps tidy up the comics, and Mr. Bose shows her the right place to feed the birds: on the grass, far from the books.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Lata: return "Not Lata! Her samosas are all in their basket - and the crumbs are BREAD crumbs, not samosa crumbs.";
            case RailwayPeople.Rohan: return "Not Rohan! He's been playing with his cricket bat - and the lunch bag in the bin has someone else's name on it.";
            case RailwayPeople.Mom: return "Not Mom! She's been checking the timetable - and her hands are clean.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Meera, new Vector3(9.8f, 0f, -1.4f)),
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
        new CastSpot(RailwayPeople.Rohan, AtCarriageDoor),
        new CastSpot(RailwayPeople.Mom, AtTimetable),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // A crowd of pigeons round the bookstall (and two on the counter itself!)
        Transform flock = new GameObject("Pigeon Crowd").transform;
        for (int i = 0; i < PigeonSpots.Length; i++)
        {
            RailwayProps.Pigeon(flock, PigeonSpots[i], i * 60f + 20f, out Transform head);
            RailwayBuilder.Motion.pigeonHeads.Add(head);
        }
        foreach (Vector3 onCounter in new[] { RailwayBuilder.BookCounterTop + new Vector3(-0.9f, 0.006f, 0.05f), RailwayBuilder.BookCounterTop + new Vector3(0.5f, 0.006f, -0.05f) })
        {
            RailwayProps.Pigeon(flock, onCounter, 200f, out Transform head);
            RailwayBuilder.Motion.pigeonHeads.Add(head);
        }

        // What each person says (in RailwayPuzzles/Resources/PigeonParty)
        Say(Person(scene, RailwayPeople.Meera), "meera", "Look at all the pigeons! Aren't they sweet? They look SO hungry.");
        Say(Person(scene, RailwayPeople.Lata), "lata", "Pigeons love my samosas, but I keep them covered. Every single one is still in my basket!");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "The pigeons are standing on the comics! I wanted to read those!");
        Say(Person(scene, RailwayPeople.Mom), "mom", "Has anyone seen Meera's sandwich? She said she wasn't hungry.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildCrumbsClue();
        BuildLunchBagClue();
        BuildHandClue(scene);
    }

    // Clue 1: breadcrumbs all over the bookstall counter and the floor in front of it
    static void BuildCrumbsClue()
    {
        Vector3 spot = RailwayBuilder.BookCounterTop + new Vector3(0f, 0f, 0.2f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Breadcrumbs", null, spot, new Vector3(3.6f, 0.3f, 0.6f), new Vector3(0f, 0.1f, 0f));
        SchoolProps.Blobs(clue, new Vector3(0f, 0.01f, -0.1f), new Vector3(3f, 0.005f, 0.35f), 40, 0.02f, Crumbs, 0.2f, 71);
        SchoolProps.Blobs(null, new Vector3(13.5f, 0.008f, -3.6f), new Vector3(3f, 0.005f, 1.2f), 45, 0.03f, Crumbs, 0.2f, 72);
        ClueBuilder.CoverTrail(clue, new[] { new Vector3(11.9f, 0f, -3.6f), new Vector3(15.1f, 0f, -3.6f) }, 1.5f); // every part of the trail can be clicked
        Shapes.Part(PrimitiveType.Cube, "Bread Crust", new Vector3(0.6f, 0.012f, -0.1f), new Vector3(0.12f, 0.015f, 0.025f), new Color(0.7f, 0.45f, 0.2f), new Vector3(0f, 30f, 0f), clue, false, 0.2f);

        ClueBuilder.AddClue(clue.gameObject,
            "BREADCRUMBS all over the bookstall - on the counter and all over the floor - and a crust of sandwich bread! Somebody scattered them for the pigeons.",
            "Look at the bookstall counter, where the pigeons are pecking.");
    }

    // Clue 2: a scrunched-up paper lunch bag with MEERA written on it, in the bin by the engine
    static void BuildLunchBagClue()
    {
        Vector3 bin = RailwayBuilder.Bins[1];
        Transform clue = ClueBuilder.MakeClueArea("Clue - Lunch Bag", null, bin + new Vector3(0f, 0.86f, 0f), new Vector3(0.55f, 0.35f, 0.55f), new Vector3(0f, 0.08f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Lunch Bag Paper", new Vector3(0f, 0.08f, 0f), new Vector3(0.14f, 0.16f, 0.09f), PaperBag, new Vector3(8f, 25f, -6f), clue, false, 0.1f);
        Transform words = SchoolProps.OnSurface(clue, "Bag Name", new Vector3(0.02f, 0.09f, -0.05f), Vector3.back);
        words.localRotation *= Quaternion.Euler(0f, 0f, -6f);
        SchoolProps.Write(words, "MEERA", Vector2.zero, 0.03f, new Color(0.85f, 0.2f, 0.5f));
        SchoolProps.Blobs(clue, new Vector3(0f, 0.17f, 0f), new Vector3(0.1f, 0.01f, 0.08f), 6, 0.018f, Crumbs, 0.2f, 73);

        ClueBuilder.AddClue(clue.gameObject,
            "On top of the litter bin: an empty paper LUNCH BAG, full of crumbs, with MEERA written on it in pink!",
            "Look in the litter bins on the platform.");
    }

    // Clue 3: breadcrumbs stuck all over Meera's hand
    static void BuildHandClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, RailwayPeople.Meera, "Clue - Crumbs on her Hand", Crumbs, 900);
        ClueBuilder.AddClue(clue.gameObject,
            "Meera's hand is covered in BREADCRUMBS - just like the crumbs the pigeons are pecking!",
            "Look at everyone's hands.");
    }
}
