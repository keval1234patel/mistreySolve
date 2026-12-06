using UnityEngine;

// Carnival puzzle 5 (easy): the GIANT teddy, the top prize at the prize stand, has disappeared.
// Bubbles the Clown borrowed it to be the star of his show. Three clues: enormous clown-shoe prints
// leading away from the prize stand, the teddy itself on a stool by the big top with white face paint
// on its ear, and the show poster with new words: "starring BIG TED!"
public class GiantTeddyPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "GiantTeddy/";

    static readonly Color TeddyBrown = new Color(0.6f, 0.4f, 0.22f);

    public override string Title => "Who Took the Giant Teddy?";

    public override string Story =>
        "The GIANT teddy - the top prize at the prize stand - has disappeared from its shelf! " +
        "Mr. Singh is scratching his head under his turban.\n\n" +
        "Who took the giant teddy? Find all 3 clues.";

    public override string Question => "Who took the giant teddy?";

    public override string Culprit => CarnivalPeople.Bubbles;

    public override string SolvedText =>
        "Correct! Bubbles \"borrowed\" the giant teddy to be the star of his funny show - he even painted a clown nose on it! " +
        "He promised Mr. Singh he'd bring Big Ted back right after the show.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Singh: return "Not Mr. Singh! He looks after the prizes - he wants someone to win the teddy.";
            case CarnivalPeople.Meera: return "Not Meera! She wanted to win it fairly at the ring toss.";
            case CarnivalPeople.Mom: return "Not Mom! Her shoes are much too small for those giant prints.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Bubbles, AtClownTent),
        new CastSpot(CarnivalPeople.Singh, AtPrizeStand),
        new CastSpot(CarnivalPeople.Meera, AtCarousel),
        new CastSpot(CarnivalPeople.Mom, OnCrossPathEast),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        CarnivalBuilder.GiantTeddy.gameObject.SetActive(false); // gone from the top shelf

        // What each person says (in CarnivalPuzzles/Resources/GiantTeddy)
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "Teddy? What teddy? I'm just getting ready for my funny show. Honk honk!");
        Say(Person(scene, CarnivalPeople.Singh), "singh", "The giant teddy was right there on the top shelf! Who would take the top prize?");
        Say(Person(scene, CarnivalPeople.Meera), "meera", "I was going to win that teddy at the ring toss. I've been practising all week!");
        Say(Person(scene, CarnivalPeople.Mom), "mom", "I saw something big and brown going past. It was moving very fast!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildShoePrintsClue();
        BuildTeddyClue();
        BuildPosterClue();
    }

    // Clue 1: enormous, floppy shoe prints leading away from the prize stand (and more by the big top)
    static void BuildShoePrintsClue()
    {
        Vector3 from = new Vector3(3.9f, 0f, -1.6f), to = new Vector3(1.4f, 0f, 1.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Giant Shoe Prints", null, (from + to) / 2f, new Vector3(3.2f, 0.2f, 3.8f), new Vector3(0f, 0.05f, 0f));
        CarnivalProps.FootPrints(clue, from - (from + to) / 2f, to - (from + to) / 2f, 6, 0.5f, 0.2f, CarnivalProps.DustPrint);
        CarnivalProps.FootPrints(null, new Vector3(-3.6f, 0f, 13.4f), new Vector3(-5.9f, 0f, 16.9f), 6, 0.5f, 0.2f, CarnivalProps.DustPrint);
        ClueBuilder.CoverTrail(clue, new[] { new Vector3(-3.6f, 0f, 13.4f), new Vector3(-5.9f, 0f, 16.9f) }, 1.0f); // every part of the trail can be clicked

        ClueBuilder.AddClue(clue.gameObject,
            "ENORMOUS, floppy shoe prints lead away from the prize stand, towards the north of the fair. Nobody has feet THAT big... except a clown!",
            "Look at the ground in front of the prize stand. Has somebody walked away from it?");
    }

    // Clue 2: the giant teddy itself, sitting on the stool by the big top, with white face paint on its ear and a red nose
    static void BuildTeddyClue()
    {
        Vector3 seat = CarnivalBuilder.TentStool + new Vector3(0f, 0.58f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Big Ted", null, seat, new Vector3(0.8f, 1.1f, 0.8f), new Vector3(0f, 0.5f, 0f));
        const float Size = 3.2f;
        Transform teddy = CarnivalProps.TeddyBear(clue, Vector3.zero, Size, TeddyBrown, 90f); // facing the walkway (east)
        // White face paint on its ear and cheek, and a round red clown nose painted on
        Shapes.Part(PrimitiveType.Sphere, "Face Paint", new Vector3(0.05f, 0.31f, 0.01f), new Vector3(0.05f, 0.05f, 0.03f), CarnivalPeople.ClownPaint, teddy, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Face Paint", new Vector3(0.045f, 0.26f, 0.05f), new Vector3(0.03f, 0.025f, 0.02f), CarnivalPeople.ClownPaint, teddy, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Clown Nose", new Vector3(0f, 0.245f, 0.09f), Vector3.one * 0.032f, new Color(0.95f, 0.05f, 0.08f), teddy, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "The giant teddy is sitting on a stool outside the big top! It has white FACE PAINT smudged on its ear - and somebody has painted a red clown nose on it!",
            "Look around the big top tent. Is anyone sitting outside it?");
    }

    // Clue 3: the show poster, with new words added: "Starring BIG TED!"
    static void BuildPosterClue()
    {
        CarnivalBuilder.TentPosterWords.gameObject.SetActive(false);
        Transform poster = CarnivalBuilder.TentPoster;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Show Poster", poster, Vector3.zero, new Vector3(1.2f, 1.3f, 0.3f), new Vector3(0f, 0f, -0.1f));
        SchoolProps.Write(clue, "Tonight at 7!", new Vector2(0f, -0.13f), 0.08f, new Color(0.2f, 0.2f, 0.5f));
        SchoolProps.Write(clue, "starring...\nBIG TED!", new Vector2(0f, -0.35f), 0.1f, new Color(0.6f, 0.35f, 0.15f));

        ClueBuilder.AddClue(clue.gameObject,
            "Bubbles' show poster has new words on it, freshly written: \"Tonight at 7 - starring... BIG TED!\"",
            "Read the poster for the funny show outside the big top.");
    }
}
