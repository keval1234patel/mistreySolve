using UnityEngine;

// Beach puzzle 5 (easy): somebody painted a giant ice cream on the door of the family's beach hut (number 3).
// Uncle Joe painted it as an advert for his van! Three clues: the painting itself, with an arrow pointing to
// his van, a trail of pink and brown paint drips leading to the promenade, and paint on his apron (with the brush).
public class BeachHutPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BeachHut/";

    static readonly Color PaintPink = new Color(1f, 0.5f, 0.7f);
    static readonly Color PaintBrown = new Color(0.55f, 0.35f, 0.18f);
    const int FamilyHut = 3;

    public override string Title => "Who Painted the Beach Hut?";

    public override string Story =>
        "Somebody painted a giant ice cream on the door of the family's blue beach hut, number 3!\n\nWho did it? Find " +
        "all 3 clues.";

    public override string Question => "Who painted the beach hut?";

    public override string Culprit => BeachPeople.Joe;

    public override string SolvedText =>
        "Correct! Uncle Joe painted it as an advert, with an arrow to his van! He promised to paint the door blue " +
        "again.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case BeachPeople.Mom: return "Not Mom! It's her family's hut. She was surprised too.";
            case BeachPeople.Pinto: return "Not Captain Pinto! There's no pink paint on him.";
            case BeachPeople.Meera: return "Not Meera! Her hands are clean, and the arrow points to someone's van.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
        new CastSpot(BeachPeople.Mom, AtBeachHuts),
        new CastSpot(BeachPeople.Pinto, AtTheBoat),
        new CastSpot(BeachPeople.Meera, AtSandcastles),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in BeachPuzzles/Resources/BeachHut)
        Say(Person(scene, BeachPeople.Joe), "joe", "Painting? Me? I'm an ice-cream man, not a painter! Who wants a strawberry cone?");
        Say(Person(scene, BeachPeople.Mom), "mom", "Our lovely blue beach hut! Somebody has painted a giant ice cream on the door!");
        Say(Person(scene, BeachPeople.Pinto), "pinto", "In my day, I painted a whale on my boat. A real whale! It swam away. True story.");
        Say(Person(scene, BeachPeople.Meera), "meera", "I think it looks rather nice, actually.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildPaintingClue();
        BuildDripsClue();
        BuildApronClue(scene);
    }

    // Clue 1: the painting on the door: a big pink scoop on a brown cone, "ICE CREAM - THIS WAY!" and an arrow
    static void BuildPaintingClue()
    {
        Transform door = BeachBuilder.HutDoor(FamilyHut);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Ice Cream Painting", door, Vector3.zero, new Vector3(1.0f, 1.9f, 0.4f), new Vector3(0f, 0f, -0.15f));
        Shapes.Part(PrimitiveType.Sphere, "Painted Scoop", new Vector3(0f, 0.28f, -0.005f), new Vector3(0.44f, 0.36f, 0.006f), PaintPink, clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Painted Cone", new Vector3(0f, -0.02f, -0.004f), new Vector3(0.3f, 0.3f, 0.006f), PaintBrown, new Vector3(0f, 0f, 45f), clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Painted Cherry", new Vector3(0f, 0.48f, -0.008f), new Vector3(0.08f, 0.08f, 0.006f), new Color(0.9f, 0.1f, 0.15f), clue, false, 0.4f);
        SchoolProps.Write(clue, "ICE CREAM\nTHIS WAY!", new Vector2(0f, -0.42f), 0.07f, new Color(0.85f, 0.2f, 0.45f)).transform.localPosition += new Vector3(0f, 0f, -0.006f);
        // The arrow points to the viewer's left - east, along the beach to the ice-cream van
        SchoolProps.Line(clue, new Vector2(0.3f, -0.68f), new Vector2(-0.3f, -0.68f), 0.04f, PaintPink, 0.008f);
        SchoolProps.Line(clue, new Vector2(-0.32f, -0.68f), new Vector2(-0.2f, -0.6f), 0.04f, PaintPink, 0.008f);
        SchoolProps.Line(clue, new Vector2(-0.32f, -0.68f), new Vector2(-0.2f, -0.76f), 0.04f, PaintPink, 0.008f);

        ClueBuilder.AddClue(clue.gameObject,
            "A giant pink ice cream is painted on hut 3, with \"ICE CREAM - THIS WAY!\" and an arrow...",
            "Look at the door of the blue beach hut, number 3.");
    }

    // Clue 2: drips of pink and brown paint leading away from the hut, towards the promenade (and the van)
    static void BuildDripsClue()
    {
        Vector3 start = BeachBuilder.HutFront(FamilyHut) + new Vector3(0.8f, 0f, 0.2f);
        Vector3 end = BeachBuilder.VanHatch;
        end.y = 0f;
        end.z += 0.9f;
        const int Drips = 14;
        for (int i = 0; i < Drips; i++)
        {
            Vector3 spot = Vector3.Lerp(start, end, i / (float)(Drips - 1)) + new Vector3(0f, 0.005f, (i % 2) * 0.15f);
            Shapes.Part(PrimitiveType.Sphere, "Paint Drip", spot, new Vector3(0.09f, 0.008f, 0.07f), i % 2 == 0 ? PaintPink : PaintBrown, null, false, 0.6f);
        }
        Vector3 first = Vector3.Lerp(start, end, 0.1f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Paint Drips", null, first, new Vector3(3.2f, 0.2f, 1.6f), new Vector3(0f, 0.05f, 0f));
        ClueBuilder.CoverTrail(clue, new[] { start, end }, 0.8f); // every part of the trail can be clicked

        ClueBuilder.AddClue(clue.gameObject,
            "Drips of pink and brown paint lead away from the hut, towards the promenade.",
            "Look at the sand in front of the beach huts.");
    }

    // Clue 3: pink and brown paint smudged on Uncle Joe's apron, and a paintbrush in his apron pocket
    static void BuildApronClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, BeachPeople.Joe, "Clue - Paint on the Apron", new Vector3(-0.08f, 0.85f, 0.2f), new Vector3(0.3f, 0.35f, 0.12f));
        Blobs(clue, new Vector3(0f, 0f, -0.012f), new Vector3(0.18f, 0.22f, 0.004f), 5, 0.035f, PaintPink, 0.6f, 12);
        Blobs(clue, new Vector3(0.04f, -0.05f, -0.012f), new Vector3(0.1f, 0.1f, 0.004f), 3, 0.03f, PaintBrown, 0.6f, 13);
        Shapes.Part(PrimitiveType.Cylinder, "Brush Handle", new Vector3(-0.08f, 0.1f, -0.01f), new Vector3(0.015f, 0.07f, 0.015f), new Color(0.75f, 0.55f, 0.3f), new Vector3(0f, 0f, 15f), clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Brush Bristles", new Vector3(-0.1f, 0.17f, -0.01f), new Vector3(0.03f, 0.04f, 0.012f), PaintPink, new Vector3(0f, 0f, 15f), clue, false, 0.3f);

        ClueBuilder.AddClue(clue.gameObject,
            "Uncle Joe's apron has pink and brown paint on it, and a pink paintbrush in the pocket!",
            "Has anybody been painting?");
    }
}
