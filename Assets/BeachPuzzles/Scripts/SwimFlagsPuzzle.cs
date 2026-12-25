using UnityEngine;

// Beach puzzle 7 (medium, with a trick clue): the red-and-yellow swim flags - which show where it is safe to swim -
// have been moved from the water's edge to the family's picnic umbrella!
// Mom moved them so Dadi could find the family on the busy beach. Four clues: the empty holes by the water,
// a note "Dadi - look for the red & yellow flags! Love, M." (Mom or Meera?), big white sun-cream handprints on the
// flag poles (a grown-up has been putting sun cream on everyone), and the trick: Meera's pink spade next to a flag.
public class SwimFlagsPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "SwimFlags/";

    static readonly Color HoleSand = new Color(0.55f, 0.45f, 0.32f);
    static readonly Color SunCream = new Color(0.98f, 0.97f, 0.92f);

    public override string Title => "Who Moved the Swim Flags?";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "The red-and-yellow flags show where it's safe to swim. Kiran put them by the water, but now they're by the " +
        "picnic umbrella!\n\nWho moved them? Find all 4 clues. Careful: one is a trick!";

    public override string Question => "Who moved the swim flags?";

    public override string Culprit => BeachPeople.Mom;

    public override string SolvedText =>
        "Correct! Mom moved the flags so Dadi could find the family. She didn't know they show where it's safe to " +
        "swim! Kiran put them back.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case BeachPeople.Meera: return "Not Meera! She was digging a moat. The handprints are a grown-up's.";
            case BeachPeople.Kiran: return "Not Kiran! She put the flags by the water.";
            case BeachPeople.Joe: return "Not Uncle Joe! His hands smell of ice cream, not sun cream.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Mom, AtBeachHuts),
        new CastSpot(BeachPeople.Meera, AtPicnic),
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The flags have been moved to either side of the picnic umbrella
        BeachBuilder.SwimFlags[0].position = BeachBuilder.PicnicSpot + new Vector3(-1.9f, 0f, 0.5f);
        BeachBuilder.SwimFlags[1].position = BeachBuilder.PicnicSpot + new Vector3(2.0f, 0f, -0.3f);

        // What each person says (in BeachPuzzles/Resources/SwimFlags)
        Say(Person(scene, BeachPeople.Mom), "mom", "Sun cream, everyone! I've put sun cream on everybody this afternoon. Even on Dad's nose!");
        Say(Person(scene, BeachPeople.Meera), "meera", "I was digging a moat by the umbrella. Those flags were already there!");
        Say(Person(scene, BeachPeople.Kiran), "kiran", "Those flags show where it's safe to swim! Without them, people might swim near the rocks!");
        Say(Person(scene, BeachPeople.Joe), "joe", "I saw somebody carrying two flags past my van. A grown-up, I think. They were in a hurry.");

        // The 4 clues (the Hints panel lists them in this order)
        BuildHolesClue();
        BuildNoteClue();
        BuildHandprintsClue();
        BuildSpadeClue();
    }

    // Clue 1: two empty holes in the wet sand by the water, where the flags used to stand
    static void BuildHolesClue()
    {
        Vector3 centre = new Vector3(0f, 0f, 9.4f); // where the flags stand (BeachPlaces), just past the wave foam
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Flag Holes", null, centre, new Vector3(8.2f, 0.25f, 1f), new Vector3(0f, 0.08f, 0f));
        // Each hole is easy to spot: a low ring of pale, dug-up dry sand on the darker wet sand, a deep dark hole
        // in its middle, and a few lumps of dug sand beside it (the old flat little holes blended into the wet sand)
        Color dugSand = BeachProps.SandColor * 1.05f;
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 3.6f;
            Shapes.Part(PrimitiveType.Cylinder, "Flag Hole Rim Sand", new Vector3(x, 0.03f, 0f), new Vector3(0.6f, 0.03f, 0.6f), dugSand, clue, false, 0.1f);
            Shapes.Part(PrimitiveType.Cylinder, "Flag Hole", new Vector3(x, 0.061f, 0f), new Vector3(0.24f, 0.002f, 0.24f), HoleSand * 0.3f, clue, false, 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Dug Sand Lump", new Vector3(x + 0.42f, 0.02f, 0.12f), new Vector3(0.18f, 0.07f, 0.15f), dugSand, clue, false, 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Dug Sand Lump", new Vector3(x - 0.38f, 0.02f, -0.18f), new Vector3(0.14f, 0.06f, 0.12f), dugSand, clue, false, 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Dug Sand Lump", new Vector3(x + 0.1f, 0.02f, -0.4f), new Vector3(0.12f, 0.05f, 0.1f), dugSand, clue, false, 0.1f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Two empty holes by the water, on each side of the lifeguard tower. The flags were here!",
            "Look at the sand by the water, near the lifeguard tower.");
    }

    // Clue 2: a note tucked by the cool box: "Dadi - look for the RED & YELLOW flags! That's where we are. Love, M."
    static void BuildNoteClue()
    {
        Vector3 spot = BeachBuilder.CoolBox.position + new Vector3(-0.5f, 0.012f, -0.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Note for Dadi", null, spot, new Vector3(0.4f, 0.15f, 0.4f), new Vector3(0f, 0.04f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 180f, new Vector2(0.22f, 0.2f), "Dadi - look for the\nRED & YELLOW flags!\nThat's where we are.\n\nLove, M.", 0.017f, SchoolProps.Ink);
        BeachProps.Shell(clue, new Vector3(0.08f, 0.006f, -0.07f), new Color(0.95f, 0.85f, 0.8f), 0f);

        ClueBuilder.AddClue(clue.gameObject,
            "A note says: \"Dadi - look for the RED & YELLOW flags! That's where we are. Love, M.\" Who signs with M?",
            "Is there any paper near the cool box?");
    }

    // Clue 3: big white sun-cream handprints on the pole of one of the flags
    static void BuildHandprintsClue()
    {
        Transform flag = BeachBuilder.SwimFlags[0];
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sun Cream Handprints", flag, new Vector3(0f, 1.1f, 0f), new Vector3(0.35f, 0.7f, 0.35f), Vector3.zero);
        for (int i = 0; i < 2; i++)
            for (int finger = 0; finger < 4; finger++) // a whole hand: four finger marks round the pole, a little apart
                Shapes.Part(PrimitiveType.Sphere, "Sun Cream Smear", new Vector3(Mathf.Sin(finger * 0.6f) * 0.03f, -0.15f + i * 0.32f + finger * 0.035f, -Mathf.Cos(finger * 0.6f) * 0.03f), new Vector3(0.03f, 0.03f, 0.02f), SunCream, clue, false, 0.6f);

        ClueBuilder.AddClue(clue.gameObject,
            "Big white sun-cream handprints are on the flag pole. A grown-up's hands!",
            "Look at the flag poles by the umbrella.");
    }

    // Clue 4 (the trick): Meera's pink spade stuck in the sand right next to the other flag
    static void BuildSpadeClue()
    {
        Transform flag = BeachBuilder.SwimFlags[1];
        Transform clue = ClueBuilder.MakeClueArea("Clue - Pink Spade", null, flag.position + new Vector3(0.35f, 0f, 0.1f), new Vector3(0.4f, 0.5f, 0.4f), new Vector3(0f, 0.2f, 0f));
        Transform spade = BeachProps.Spade(clue, new Vector3(0f, 0.2f, 0f), 0f, new Color(1f, 0.45f, 0.7f), "MEERA", false);
        spade.localRotation = Quaternion.Euler(-80f, 20f, 0f); // stuck upright in the sand
        Shapes.Part(PrimitiveType.Sphere, "Castle Sand Heap", new Vector3(0.1f, 0.02f, 0.1f), new Vector3(0.3f, 0.08f, 0.25f), BeachProps.SandColor * 0.95f, clue, false, 0.05f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's pink spade is next to a flag. (She was digging a moat here...)",
            "Has anyone left anything by the flags?");
    }
}
