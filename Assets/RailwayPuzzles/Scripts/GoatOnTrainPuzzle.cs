using UnityEngine;

// Railway puzzle 12 (medium): there's a GOAT standing in the train's open doorway, munching a newspaper! Lata's goat
// Rani follows her to work every day; Lata tied her to the chai stall, but Rani chewed through the rope. Five clues:
//   1. the goat's collar: a brass bell and a tag that says RANI
//   2. a rope tied to the side of Lata's chai stall, its other end chewed through
//   3. little hoof prints going from the chai stall to the train door
//   4. a tin feeding bowl with hay in it and RANI painted on it, next to the stall
//   5. the trick: Dad's newspaper has a big bite out of it (the goat bit it - Dad didn't bring her)
public class GoatOnTrainPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "GoatOnTrain/";

    static readonly Color GoatBrown = new Color(0.62f, 0.42f, 0.25f);
    static readonly Color Rope = new Color(0.8f, 0.7f, 0.5f);
    static readonly Color Hay = new Color(0.9f, 0.8f, 0.4f);
    static readonly Color Hoof = new Color(0.35f, 0.3f, 0.26f);

    public override string Title => "The Goat on the Train";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "BAAA! There's a GOAT on the Sunnyvale Express - standing in the carriage doorway, happily munching a newspaper! " +
        "The train can't leave with a goat on board.\n\n" +
        "Who brought the goat to the station? Find all 5 clues - and be careful, one clue might trick you!";

    public override string Question => "Who brought the goat to the station?";

    public override string Culprit => RailwayPeople.Lata;

    public override string SolvedText =>
        "Correct! The goat is Rani, Lata's goat, who follows her to work every single day. Lata tied her to the chai stall, but Rani " +
        "chewed right through the rope and hopped onto the train! Lata leads her home, and the Sunnyvale Express can leave. Baaa!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case RailwayPeople.Dad: return "Not Dad! The goat took a big bite of his newspaper - but he didn't bring her. The rope and the bowl are tied to somebody else's stall.";
            case RailwayPeople.Bose: return "Not Mr. Bose! He'd never let a goat on his train - not even with a ticket.";
            case RailwayPeople.Meera: return "Not Meera! She loves animals, but she came to the station with the family - and the goat's bowl and rope are at the chai stall.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
        new CastSpot(RailwayPeople.Dad, UnderTheClock),
        new CastSpot(RailwayPeople.Bose, AtOfficeDoor),
        new CastSpot(RailwayPeople.Meera, AtBookstall),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in RailwayPuzzles/Resources/GoatOnTrain)
        Say(Person(scene, RailwayPeople.Lata), "lata", "A goat? On the train? How very strange! I've been here at my stall all morning.");
        Say(Person(scene, RailwayPeople.Dad), "dad", "That goat took a bite of my newspaper! Right out of the cricket scores!");
        Say(Person(scene, RailwayPeople.Bose), "bose", "No goats on the Sunnyvale Express! Not even with a ticket!");
        Say(Person(scene, RailwayPeople.Meera), "meera", "She's so sweet! And she has a little bell on her collar.");

        // The 5 clues (the Hints panel lists them in this order)
        BuildGoatClue();
        BuildRopeClue();
        BuildHoofprintsClue();
        BuildBowlClue();
        BuildNewspaperClue();
    }

    // Clue 1: the goat in the open doorway, with a brass bell and a RANI tag on her collar
    static void BuildGoatClue()
    {
        Vector3 door = RailwayBuilder.CarriageDoorFloor;
        Transform clue = ClueBuilder.MakeClueArea("Clue - The Goat", null, door, new Vector3(1.0f, 1.0f, 0.9f), new Vector3(0f, 0.5f, 0f));
        CarnivalProps.Goat(clue, Vector3.zero, 90f, GoatBrown);
        Shapes.Part(PrimitiveType.Cylinder, "Goat Collar", new Vector3(0.3f, 0.62f, 0f), new Vector3(0.14f, 0.025f, 0.14f), new Color(0.8f, 0.15f, 0.15f), new Vector3(0f, 0f, 60f), clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Goat Bell Brass", new Vector3(0.36f, 0.52f, -0.04f), Vector3.one * 0.04f, new Color(0.95f, 0.75f, 0.3f), clue, false, 0.9f);
        Transform tag = SchoolProps.OnSurface(clue, "Goat Tag", new Vector3(0.33f, 0.54f, -0.075f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Tag Card", new Vector3(0f, 0f, -0.001f), new Vector3(0.07f, 0.035f, 0.003f), Color.white, tag, false, 0.2f);
        SchoolProps.Write(tag, "RANI", Vector2.zero, 0.022f, Color.black).transform.localPosition += new Vector3(0f, 0f, -0.002f);
        RailwayProps.Newspaper(clue, new Vector3(-0.2f, 0.02f, -0.15f), 70f, "");

        ClueBuilder.AddClue(clue.gameObject,
            "A friendly brown goat, munching a newspaper! Her red collar has a little brass BELL and a tag that says \"RANI\". She's somebody's pet!",
            "Look at the goat in the train's open doorway.");
    }

    // Clue 2: a rope tied to the side of Lata's chai stall, its other end chewed through
    static void BuildRopeClue()
    {
        Vector3 post = new Vector3(6.45f, 0f, -4.75f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Chewed Rope", null, post, new Vector3(0.6f, 0.6f, 0.6f), new Vector3(-0.15f, 0.25f, 0.1f));
        for (int i = 0; i < 2; i++) // the knot round the post
            Shapes.Part(PrimitiveType.Cylinder, "Rope Knot", new Vector3(0f, 0.32f + i * 0.04f, 0f), new Vector3(0.12f, 0.012f, 0.12f), Rope, clue, false, 0.1f);
        CarnivalProps.Piece(clue, "Rope", new Vector3(-0.05f, 0.32f, 0f), new Vector3(-0.35f, 0.02f, 0.3f), 0.02f, Rope, 0.1f);
        for (int i = 0; i < 4; i++) // the frayed, chewed end
            Shapes.Part(PrimitiveType.Cube, "Frayed Rope", new Vector3(-0.38f + i * 0.015f, 0.02f, 0.32f + i * 0.01f), new Vector3(0.004f, 0.004f, 0.06f), Rope, new Vector3(0f, -30f + i * 20f, 0f), clue, false, 0.1f);

        ClueBuilder.AddClue(clue.gameObject,
            "A rope is tied to the side of LATA'S CHAI STALL... and the other end has been CHEWED right through! Something was tied up here.",
            "Look at the sides of Lata's chai stall.");
    }

    // Clue 3: little hoof prints from the chai stall all the way to the train door
    static void BuildHoofprintsClue()
    {
        Vector3 from = new Vector3(6.0f, 0.006f, -4.3f), to = new Vector3(-0.9f, 0.006f, 1.6f);
        Vector3 middle = new Vector3(2.5f, 0f, -1.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Hoof Prints", null, middle, new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.05f, 0f));
        ClueBuilder.CoverTrail(clue, new[] { from, to }, 0.7f); // every footprint/drip along the trail can be clicked
        Vector3 along = (to - from).normalized;
        Vector3 across = Vector3.Cross(along, Vector3.up) * 0.1f;
        const int Prints = 18;
        for (int i = 0; i < Prints; i++)
        {
            Vector3 p = Vector3.Lerp(from, to, i / (float)(Prints - 1)) + (i % 2 == 0 ? across : -across);
            for (int half = -1; half <= 1; half += 2) // a goat's hoof print: two little split ovals
                Shapes.Part(PrimitiveType.Cylinder, "Hoof Print", p + Vector3.Cross(along, Vector3.up) * half * 0.018f, new Vector3(0.03f, 0.002f, 0.05f), Hoof, Quaternion.LookRotation(along).eulerAngles, null, false, 0.05f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Little split HOOF PRINTS - a goat's! They start at Lata's chai stall and trot all the way across the platform to the train's open door.",
            "Look at the platform floor between the chai stall and the train.");
    }

    // Clue 4: a tin feeding bowl with hay in it and RANI painted on it, beside the stall
    static void BuildBowlClue()
    {
        Vector3 spot = new Vector3(6.05f, 0f, -5.5f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Feeding Bowl", null, spot, new Vector3(0.5f, 0.35f, 0.5f), new Vector3(0f, 0.12f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Bowl Tin", new Vector3(0f, 0.05f, 0f), new Vector3(0.3f, 0.05f, 0.3f), new Color(0.7f, 0.72f, 0.75f), clue, false, 0.85f);
        SchoolProps.Blobs(clue, new Vector3(0f, 0.1f, 0f), new Vector3(0.22f, 0.02f, 0.22f), 12, 0.04f, Hay, 0.1f, 81);
        Transform words = SchoolProps.OnSurface(clue, "Bowl Name", new Vector3(0f, 0.05f, 0.152f), Vector3.forward);
        SchoolProps.Write(words, "RANI", Vector2.zero, 0.04f, new Color(0.8f, 0.15f, 0.15f));

        ClueBuilder.AddClue(clue.gameObject,
            "A tin FEEDING BOWL full of hay, with \"RANI\" painted on it - tucked right next to Lata's chai stall!",
            "Look on the floor beside Lata's chai stall, against the wall.");
    }

    // Clue 5 (the trick): Dad's newspaper on the bench, with a big ragged bite out of it
    static void BuildNewspaperClue()
    {
        Vector3 seat = RailwayBuilder.PlatformBenches[1] + new Vector3(-0.3f, RailwayBuilder.BenchSeatY, 0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Bitten Newspaper", null, seat, new Vector3(0.5f, 0.25f, 0.5f), new Vector3(0f, 0.08f, 0f));
        RailwayProps.Newspaper(clue, new Vector3(0f, 0.004f, 0f), 0f, "CRICKET SCORES");
        Shapes.Part(PrimitiveType.Cylinder, "Bite Hole Wood", new Vector3(0.13f, 0.008f, 0.17f), new Vector3(0.16f, 0.004f, 0.14f), new Color(0.55f, 0.36f, 0.2f), clue, false, 0.25f); // the bench shows through the bite

        ClueBuilder.AddClue(clue.gameObject,
            "Dad's newspaper, on the bench, has a big ragged BITE taken out of one corner! Who would bite a newspaper...? (Goats LOVE munching paper!)",
            "Look at the newspaper on the bench near the big clock.");
    }
}
