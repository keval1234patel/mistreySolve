using UnityEngine;

// Museum puzzle 6 (easy): someone tied a big pink bow round the neck of the black cat statue from Ancient Egypt!
// Meera thought the cat looked lonely. Three clues: the pink bow on the statue, Meera's sketchbook on the Egypt bench
// (a drawing of the cat WITH a bow, before she tied it on), and the rest of the pink ribbon in Meera's hand.
public class CatBowPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "CatBow/";

    static readonly Color Pink = new Color(1f, 0.45f, 0.7f);

    public override string Title => "The Cat Statue's Bow";

    public override string Story =>
        "Someone tied a big pink bow on the cat statue from Ancient Egypt! Dr. Iyer says the statue is 3,000 years " +
        "old.\n\nWho did it? Find all 3 clues.";

    public override string Question => "Who put the bow on the cat statue?";

    public override string Culprit => MuseumPeople.Meera;

    public override string SolvedText =>
        "Correct! Meera thought the cat looked lonely, so she gave it a pretty bow. Dr. Iyer took it off gently, and " +
        "Meera drew the cat instead!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case MuseumPeople.Iyer: return "Not Dr. Iyer! She would never put anything on a statue.";
            case MuseumPeople.Rohan: return "Not Rohan! Who drew a cat with a bow? Who has pink ribbon?";
            case MuseumPeople.Dadi: return "Not Dadi! She was resting at the cafe.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Iyer, AtMummy),
        new CastSpot(MuseumPeople.Meera, AtWestBench),
        new CastSpot(MuseumPeople.Rohan, AtDinoTail),
        new CastSpot(MuseumPeople.Dadi, AtCafe),
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in MuseumPuzzles/Resources/CatBow)
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "Our cat statue is 3,000 years old, and someone put a pink bow on it! Who did this?");
        Say(Person(scene, MuseumPeople.Meera), "meera", "Cats are my favourite animal. I'm drawing all the animals in the museum today!");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "A bow? On a cat statue? That's silly. I've been looking at Rexy's tail.");
        Say(Person(scene, MuseumPeople.Dadi), "dadi", "I've been having a cup of tea at the cafe, beta. My knees needed a rest!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildBowClue();
        BuildSketchbookClue();
        BuildRibbonClue(scene);
    }

    // A pink bow: two loops, a knot and two tails. Built in "parent" at "spot", facing along "forward".
    static void Bow(Transform parent, Vector3 spot, float size)
    {
        Transform bow = new GameObject("Ribbon Bow").transform;
        bow.SetParent(parent, false);
        bow.localPosition = spot;
        bow.localScale = Vector3.one * size;
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Ribbon", new Vector3(side * 0.06f, 0.015f, 0f), new Vector3(0.1f, 0.07f, 0.03f), Pink, new Vector3(0f, 0f, side * -15f), bow, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Ribbon", new Vector3(side * 0.03f, -0.06f, 0f), new Vector3(0.025f, 0.09f, 0.01f), Pink, new Vector3(0f, 0f, side * 20f), bow, false, 0.5f);
        }
        Shapes.Part(PrimitiveType.Sphere, "Ribbon Knot", Vector3.zero, new Vector3(0.04f, 0.04f, 0.035f), Pink * 0.85f, bow, false, 0.5f);
    }

    // Clue 1: the pink bow round the cat statue's neck (and a ribbon round its collar)
    static void BuildBowClue()
    {
        Transform clue = ClueAt("Clue - Pink Bow", MuseumBuilder.CatStatueTop, new Vector3(0.7f, 0.8f, 0.7f));
        Transform cat = MuseumBuilder.CatStatue;
        Transform onCat = new GameObject("On Cat").transform;
        onCat.SetParent(clue, false);
        onCat.position = cat.position;
        onCat.rotation = cat.rotation;
        Shapes.Part(PrimitiveType.Cylinder, "Ribbon", new Vector3(0f, 0.43f, 0.025f), new Vector3(0.135f, 0.015f, 0.135f), Pink, onCat, false, 0.5f);
        Bow(onCat, new Vector3(0f, 0.43f, 0.1f), 1.3f);

        ClueBuilder.AddClue(clue.gameObject,
            "A big pink ribbon bow on the cat statue!",
            "Look at the cat statue in the Egypt corner.");
    }

    // Clue 2: Meera's sketchbook on the Egypt bench, open at a drawing of the cat statue with a pink bow
    static void BuildSketchbookClue()
    {
        Transform clue = ClueAt("Clue - Sketchbook", OnBench(MuseumBuilder.EgyptBench, new Vector3(0f, 0f, -0.3f)), new Vector3(0.6f, 0.3f, 0.6f));
        Transform book = SchoolProps.FlatOn(clue, "Sketchbook", new Vector3(0f, 0.02f, 0f), -90f);
        Shapes.Part(PrimitiveType.Cube, "Sketchbook Cover", new Vector3(0f, 0f, -0.004f), new Vector3(0.42f, 0.3f, 0.008f), new Color(0.3f, 0.55f, 0.85f), book, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Page", new Vector3(0f, 0f, -0.01f), new Vector3(0.4f, 0.28f, 0.004f), Color.white, book, false, 0.05f);
        Transform page = new GameObject("Page Surface").transform;
        page.SetParent(book, false);
        page.localPosition = new Vector3(0f, 0f, -0.012f);
        SchoolProps.Write(page, "MY ANIMAL DRAWINGS", new Vector2(0f, 0.115f), 0.02f, SchoolProps.Ink);
        // The cat: a body, a head, two pointy ears, a tail, and a big pink bow
        Color pencil = new Color(0.1f, 0.1f, 0.12f);
        SchoolProps.Circle(page, new Vector2(0f, -0.055f), 0.045f, 0.004f, pencil, 16, 0.06f);
        SchoolProps.Circle(page, new Vector2(0f, 0.04f), 0.035f, 0.004f, pencil);
        SchoolProps.Line(page, new Vector2(-0.03f, 0.06f), new Vector2(-0.025f, 0.095f), 0.004f, pencil);
        SchoolProps.Line(page, new Vector2(-0.025f, 0.095f), new Vector2(-0.008f, 0.07f), 0.004f, pencil);
        SchoolProps.Line(page, new Vector2(0.03f, 0.06f), new Vector2(0.025f, 0.095f), 0.004f, pencil);
        SchoolProps.Line(page, new Vector2(0.025f, 0.095f), new Vector2(0.008f, 0.07f), 0.004f, pencil);
        SchoolProps.Line(page, new Vector2(0.045f, -0.08f), new Vector2(0.09f, -0.03f), 0.004f, pencil);
        MuseumProps.Spot(page, "Drawing Bow", new Vector2(-0.022f, 0.0f), 0.03f, 0.004f, Pink);
        MuseumProps.Spot(page, "Drawing Bow", new Vector2(0.022f, 0.0f), 0.03f, 0.004f, Pink);
        MuseumProps.Spot(page, "Drawing Bow", Vector2.zero, 0.015f, 0.005f, Pink * 0.8f);
        SchoolProps.Write(page, "So pretty!", new Vector2(0.11f, 0.03f), 0.018f, Pink * 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Pencil", new Vector3(0.12f, 0.03f, -0.12f), new Vector3(0.012f, 0.08f, 0.012f), Pink, new Vector3(90f, 30f, 0f), clue, false, 0.4f);

        ClueBuilder.AddClue(clue.gameObject,
            "A sketchbook: MY ANIMAL DRAWINGS. It shows the cat statue with a pink bow!",
            "Look on the bench in the Egypt corner.");
    }

    // Clue 3: the rest of the pink ribbon, in Meera's hand
    static void BuildRibbonClue(PuzzleScene scene)
    {
        Transform clue = InHand(scene, MuseumPeople.Meera, "Clue - Pink Ribbon");
        Shapes.Part(PrimitiveType.Cylinder, "Ribbon", new Vector3(0f, 0.03f, -0.03f), new Vector3(0.09f, 0.025f, 0.09f), Pink, new Vector3(0f, 0f, 90f), clue, false, 0.5f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Ribbon", new Vector3(0.01f * i, -0.04f - i * 0.04f, -0.03f), new Vector3(0.03f, 0.05f, 0.006f), Pink, new Vector3(0f, 0f, i * 15f), clue, false, 0.5f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera has pink ribbon in her hand. The same pink as the bow!",
            "Look at what everyone is holding.");
    }
}
