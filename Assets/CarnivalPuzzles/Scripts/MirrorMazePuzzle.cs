using UnityEngine;

// Carnival puzzle 8 (medium, with a trick clue): the arrow signs in the mirror maze point the wrong way.
// Auntie Rosa took a short cut through the maze with her big tray of caramel popcorn, knocked the signs
// off the walls and hung them back up the wrong way round. Four clues: a trail of popcorn along the floor,
// a pink-and-white apron string caught on a sign, caramel on an arrow, and the trick: Dadi's empty
// glasses case (she only got lost in there).
public class MirrorMazePuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "MirrorMaze/";

    public override string Title => "The Mixed-Up Mirror Maze";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Everyone is getting lost in the mirror maze! Somebody turned the arrow signs the wrong way.\n\nWho did it? Go " +
        "inside and find all 4 clues. Careful: one is a trick!";

    public override string Question => "Who mixed up the signs in the mirror maze?";

    public override string Culprit => CarnivalPeople.Rosa;

    public override string SolvedText =>
        "Correct! Auntie Rosa took a short cut through the maze with her popcorn tray. It knocked the signs down, and " +
        "she hung them back up the wrong way. Oops!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Dadi: return "Not Dadi! She only got lost and dropped her glasses case. Her hands aren't sticky.";
            case CarnivalPeople.Rohan: return "Not Rohan! He got lost in the maze too, twice!";
            case CarnivalPeople.Mom: return "Not Mom! She wasn't carrying any popcorn.";
            default: return WrongText;
        }
    }

    // The player starts in the middle of the fair, looking towards the mirror maze
    public override Vector3 PlayerStart => AtTheCrossroads;
    public override float PlayerFacing => 55f;

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Rosa, BesideRosasStall),
        new CastSpot(CarnivalPeople.Dadi, AtMirrorMaze),
        new CastSpot(CarnivalPeople.Rohan, AtFerrisWheel),
        new CastSpot(CarnivalPeople.Mom, OnCrossPathEast),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Every arrow now points the wrong way, and one sign hangs crooked
        foreach (CarnivalBuilder.MazeSign sign in CarnivalBuilder.MazeSigns)
            sign.arrow.localRotation *= Quaternion.Euler(0f, 0f, 180f);
        CarnivalBuilder.MazeSigns[1].sign.localRotation *= Quaternion.Euler(0f, 0f, 14f);

        // What each person says (in CarnivalPuzzles/Resources/MirrorMaze)
        Say(Person(scene, CarnivalPeople.Rosa), "rosa", "I've been walking all round the fair tonight, selling popcorn from my big tray.");
        Say(Person(scene, CarnivalPeople.Dadi), "dadi", "I was lost in there for ages! All those mirrors. I saw a hundred Dadis!");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "I went into the maze and came out of the same door I went in. Twice!");
        Say(Person(scene, CarnivalPeople.Mom), "mom", "The arrows were fine this afternoon. Somebody must have moved them.");

        // The 4 clues (the Hints panel lists them in this order)
        Transform maze = CarnivalBuilder.MazeSigns[0].sign.parent;
        BuildPopcornTrailClue(maze);
        BuildApronStringClue();
        BuildCaramelClue();
        BuildGlassesCaseClue(maze);
    }

    // Clue 1: a trail of popcorn along the maze floor, from the entrance up the first corridor and down the middle one
    static void BuildPopcornTrailClue(Transform maze)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Popcorn Trail", maze, new Vector3(-2f, 0f, 0.6f), new Vector3(1.6f, 0.3f, 2.6f), new Vector3(0f, 0.1f, 0f));
        for (int i = 0; i < 5; i++)
            CarnivalProps.PopcornPile(clue, new Vector3((i % 2) * 0.3f - 0.15f, 0.02f, -1.1f + i * 0.55f), 0.12f, 0.02f, 6, 50 + i);
        for (int i = 0; i < 6; i++) // the trail goes on round the corner and down the middle corridor
            CarnivalProps.PopcornPile(maze, new Vector3(-0.1f + (i % 2) * 0.25f, 0.02f, 2.3f - i * 0.8f), 0.12f, 0.02f, 6, 60 + i);
        ClueBuilder.CoverTrail(clue, new[] { maze.TransformPoint(new Vector3(0f, 0f, 2.3f)), maze.TransformPoint(new Vector3(0f, 0f, 2.3f - 5 * 0.8f)) }, 0.7f); // every part of the trail can be clicked

        ClueBuilder.AddClue(clue.gameObject,
            "A trail of popcorn runs past the arrow signs. Someone carried lots of popcorn through here.",
            "Look at the floor, just inside the maze.");
    }

    // Clue 2: a pink-and-white striped apron string caught on the corner of the crooked sign
    static void BuildApronStringClue()
    {
        Transform sign = CarnivalBuilder.MazeSigns[1].sign;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Apron String", sign, new Vector3(0.25f, -0.3f, 0f), new Vector3(0.5f, 0.8f, 0.4f), new Vector3(0f, 0f, -0.1f));
        for (int i = 0; i < 11; i++) // a ribbon of pink and white stripes hanging down from the sign's corner
            Shapes.Part(PrimitiveType.Cube, "Apron String", new Vector3(0.04f, 0.1f - i * 0.045f, -0.02f), new Vector3(0.05f, 0.046f, 0.008f), i % 2 == 0 ? CarnivalPeople.RosaPink : Color.white, new Vector3(0f, 0f, i * 2f), clue, false, 0.15f);

        ClueBuilder.AddClue(clue.gameObject,
            "A pink and white striped string is caught on this sign. It looks like it came from an apron!",
            "Look at the crooked sign in the middle corridor.");
    }

    // Clue 3: sticky caramel on one of the arrows
    static void BuildCaramelClue()
    {
        Transform sign = CarnivalBuilder.MazeSigns[2].sign;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Caramel on the Arrow", sign, Vector3.zero, new Vector3(0.7f, 0.75f, 0.4f), new Vector3(0f, -0.08f, -0.12f)); // tall enough for the drips
        // Big shiny golden smudges (bright, so they stand out on the brown sign up high), and two sticky drips
        // running down off the bottom edge of the sign
        Color shinyCaramel = new Color(0.95f, 0.62f, 0.18f);
        Vector3[] blobs = { new Vector3(-0.12f, -0.06f, -0.012f), new Vector3(0.05f, -0.1f, -0.012f), new Vector3(0.14f, -0.02f, -0.012f), new Vector3(-0.03f, 0.03f, -0.012f), new Vector3(0.1f, 0.08f, -0.012f) };
        foreach (Vector3 b in blobs)
            Shapes.Glow(Shapes.Part(PrimitiveType.Sphere, "Caramel Smudge", b, new Vector3(0.085f, 0.065f, 0.016f), shinyCaramel, clue, false, 0.9f), shinyCaramel * 0.35f); // a soft glow: the maze is dark
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 0.07f + 0.02f, length = side < 0 ? 0.14f : 0.1f;
            Shapes.Glow(Shapes.Part(PrimitiveType.Capsule, "Caramel Drip", new Vector3(x, -0.2f, -0.014f), new Vector3(0.025f, length, 0.014f), shinyCaramel, clue, false, 0.9f), shinyCaramel * 0.35f);
            Shapes.Glow(Shapes.Part(PrimitiveType.Sphere, "Caramel Drop", new Vector3(x, -0.2f - length, -0.014f), new Vector3(0.04f, 0.045f, 0.02f), shinyCaramel, clue, false, 0.9f), shinyCaramel * 0.35f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "This sign is sticky with caramel, like the caramel popcorn at the fair!",
            "Look at the sign at the end of the middle corridor.");
    }

    // Clue 4 (the trick): Dadi's empty glasses case on the floor of the last corridor
    static void BuildGlassesCaseClue(Transform maze)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Glasses Case", maze, new Vector3(1.9f, 0.02f, -1.6f), new Vector3(0.4f, 0.2f, 0.4f), new Vector3(0f, 0.05f, 0f));
        CarnivalProps.GlassesCase(clue, Vector3.zero, 30f, new Color(0.55f, 0.4f, 0.25f));

        ClueBuilder.AddClue(clue.gameObject,
            "Dadi's glasses case is on the floor. She dropped it when she got lost. But there's no popcorn or caramel on " +
            "it...",
            "Look on the floor near the way out.");
    }
}
