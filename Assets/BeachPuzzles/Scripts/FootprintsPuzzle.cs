using UnityEngine;

// Beach puzzle 8 (medium, with a trick clue): a line of bare footprints walks across the sand straight into the sea -
// and never comes back! Rohan thinks it was a mermaid. It was Kiran the lifeguard on her morning training swim:
// she ran into the sea, swam to the pier and climbed out up the ladder. Four clues: the big running footprints into
// the sea, wet footprints and drips on the pier from the ladder, her wet towel and goggles on the lifeguard tower,
// and the trick: Captain Pinto's boot prints go to the water too (but they come back again).
public class FootprintsPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "Footprints/";

    static readonly Color FootInSand = new Color(0.5f, 0.4f, 0.28f);   // darker than the wet sand, so the prints stand out
    static readonly Color WetBoards = new Color(0.33f, 0.25f, 0.18f);

    public override string Title => "The Footprints Into the Sea";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Early this morning, a line of bare footprints walked across the sand... straight into the sea - and never came back! " +
        "Rohan is sure it was a mermaid.\n\n" +
        "Who made the footprints? Find all 4 clues - and watch out for a trick!";

    public override string Question => "Who made the footprints into the sea?";

    public override string Culprit => BeachPeople.Kiran;

    public override string SolvedText =>
        "Correct! Every morning Kiran does her lifeguard training: she runs into the sea, swims all the way to the pier, and climbs " +
        "out up the ladder - so her footprints never came back up the beach! No mermaid... this time.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case BeachPeople.Pinto: return "Not Captain Pinto! His boot prints go to the water AND come back again - and those footprints are bare feet.";
            case BeachPeople.Rohan: return "Not Rohan! He thinks it was a mermaid - and those are a grown-up's big bare feet, running.";
            case BeachPeople.Dad: return "Not Dad! He was asleep under the umbrella, and he never swims before his coffee.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
        new CastSpot(BeachPeople.Pinto, AtTheBoat),
        new CastSpot(BeachPeople.Rohan, AtWaterEdge),
        new CastSpot(BeachPeople.Dad, AtPicnic),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in BeachPuzzles/Resources/Footprints)
        Say(Person(scene, BeachPeople.Kiran), "kiran", "This morning? I was busy with my training. Lifeguards have to be very fit, you know!");
        Say(Person(scene, BeachPeople.Pinto), "pinto", "Footprints into the sea? A mermaid, I tell you! I saw one in nineteen seventy-five. She waved at me!");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "It's a mermaid! Or a sea monster! The footprints go in and never come out!");
        Say(Person(scene, BeachPeople.Dad), "dad", "I was asleep under the umbrella. I didn't see any mermaids. Or monsters.");

        // The 4 clues (the Hints panel lists them in this order)
        BuildFootprintsClue();
        BuildWetPierClue();
        BuildTowelClue();
        BuildBootPrintsClue();
    }

    // Clue 1: big bare footprints, far apart (running), from the tower straight into the sea
    static void BuildFootprintsClue()
    {
        Vector3 from = new Vector3(0.8f, 0f, 8.6f), to = new Vector3(2.4f, 0f, 11.9f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Footprints Into the Sea", null, (from + to) / 2f, new Vector3(2.4f, 0.2f, 3.8f), new Vector3(0f, 0.05f, 0f));
        BeachProps.BareFootPrints(clue, from - (from + to) / 2f, to - (from + to) / 2f, 6, 1.25f, FootInSand);

        ClueBuilder.AddClue(clue.gameObject,
            "Big BARE footprints, far apart - someone was RUNNING - go from the lifeguard tower straight into the sea. They never come back out!",
            "Look at the wet sand near the lifeguard tower.");
    }

    // Clue 2: wet footprints and drips on the pier boards, coming up from the ladder
    static void BuildWetPierClue()
    {
        Vector3 top = BeachBuilder.PierLadderTop;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wet Pier", null, top + new Vector3(-0.7f, 0f, -1.2f), new Vector3(1.6f, 0.3f, 3.2f), new Vector3(0f, 0.1f, 0f));
        BeachProps.BareFootPrints(clue, new Vector3(0.4f, 0.002f, 1.1f), new Vector3(-0.2f, 0.002f, -1.4f), 6, 1.25f, WetBoards);
        for (int i = 0; i < 8; i++)
            Shapes.Part(PrimitiveType.Sphere, "Water Drip Mark", new Vector3(0.5f - (i % 3) * 0.3f, 0.003f, 1.2f - i * 0.35f), new Vector3(0.06f, 0.003f, 0.05f), WetBoards, clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "WET bare footprints and drips of seawater on the pier boards - coming UP the ladder from the sea and walking back towards the beach!",
            "Go up the pier. Look at the boards near the ladder.");
    }

    // Clue 3: a wet LIFEGUARD towel and swimming goggles hanging on the lifeguard tower's ladder
    static void BuildTowelClue()
    {
        Vector3 spot = BeachBuilder.TowerSpot + new Vector3(0.3f, 0f, -1.1f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wet Towel and Goggles", null, spot, new Vector3(0.8f, 1.4f, 0.5f), new Vector3(0f, 0.7f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Folded Towel", new Vector3(0f, 1.0f, -0.05f), new Vector3(0.45f, 0.6f, 0.04f), BeachPeople.LifeguardRed * 0.75f, clue, false, 0.4f);
        Transform words = SchoolProps.OnSurface(clue, "Towel Words", new Vector3(0f, 1.0f, -0.072f), Vector3.back);
        SchoolProps.Write(words, "LIFEGUARD", Vector2.zero, 0.05f, Color.white);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Water Drip Mark", new Vector3(-0.1f + i * 0.07f, 0.004f, -0.08f), new Vector3(0.06f, 0.004f, 0.05f), new Color(0.6f, 0.5f, 0.36f), clue, false, 0.9f);
        // Swimming goggles hanging by their strap
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject lens = Shapes.Part(PrimitiveType.Sphere, "Goggles Lens", new Vector3(side * 0.04f, 0.55f, -0.08f), new Vector3(0.055f, 0.04f, 0.02f), new Color(0.2f, 0.6f, 0.9f), clue, false, 0.95f);
            Shapes.SeeThrough(lens, 0.7f);
        }
        Shapes.Part(PrimitiveType.Cube, "Goggles Strap", new Vector3(0f, 0.7f, -0.06f), new Vector3(0.012f, 0.3f, 0.006f), Color.black, clue, false, 0.4f);

        ClueBuilder.AddClue(clue.gameObject,
            "A dripping-wet red towel with LIFEGUARD on it, and a pair of swimming GOGGLES, are hanging on the lifeguard tower's ladder. Somebody has been for a swim!",
            "Look at the ladder of the lifeguard tower.");
    }

    // Clue 4 (the trick): Captain Pinto's rubber-boot prints go down to the water... and come back again
    static void BuildBootPrintsClue()
    {
        Vector3 boat = BeachBuilder.BoatSpot;
        Vector3 down = boat + new Vector3(-1.4f, 0f, 1.2f), water = boat + new Vector3(-1.9f, 0f, 3.0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Boot Prints", null, (down + water) / 2f, new Vector3(1.6f, 0.2f, 2.4f), new Vector3(0f, 0.05f, 0f));
        Vector3 mid = (down + water) / 2f;
        CarnivalProps.FootPrints(clue, down - mid + new Vector3(-0.25f, 0f, 0f), water - mid + new Vector3(-0.25f, 0f, 0f), 5, 0.32f, 0.13f, FootInSand);
        CarnivalProps.FootPrints(clue, water - mid + new Vector3(0.25f, 0f, 0f), down - mid + new Vector3(0.25f, 0f, 0f), 5, 0.32f, 0.13f, FootInSand);

        ClueBuilder.AddClue(clue.gameObject,
            "Big RUBBER-BOOT prints go from Captain Pinto's boat down to the water... and then come straight back again. Whoever made these didn't go into the sea!",
            "Look at the sand between Captain Pinto's boat and the water.");
    }
}
