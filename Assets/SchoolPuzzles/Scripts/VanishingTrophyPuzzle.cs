using UnityEngine;

// School puzzle 7 (medium): the cricket trophy is gone from the trophy cabinet in the principal's office.
// Mr. Kapoor took it out himself to polish it for Sports Day, then locked it in his desk and forgot.
// Three clues point at him (a clean square in the dust, polish and a gold-smeared cloth on his desk,
// his TO DO note) and one is a trick: Aarav's nose print on the glass (he only looked - the cabinet is locked).
public class VanishingTrophyPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "VanishingTrophy/";
    const float F = SchoolBuilder.FloorY;

    static readonly Color Dust = new Color(0.72f, 0.7f, 0.66f);
    static readonly Color Smudge = new Color(0.9f, 0.92f, 0.95f);
    static readonly Color ClothYellow = new Color(0.98f, 0.85f, 0.35f);

    // Things on the principal's desk sit on its glass top
    static readonly Vector3 DeskSurface = SchoolBuilder.OfficeDeskTop + new Vector3(0f, 0.004f, 0f);

    public override string Title => "The Vanishing Trophy";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "The shiny cricket trophy has vanished from the trophy cabinet in Mr. Kapoor's office! Sports Day is on Friday, " +
        "and the winners are supposed to lift it.\n\n" +
        "Who took it? Find all 4 clues - but be careful, one clue is a trick!";

    public override string Question => "Who took the cricket trophy?";

    public override string Culprit => SchoolPeople.Kapoor;

    public override string SolvedText =>
        "Correct! Mr. Kapoor unlocked the cabinet with his own key, took the trophy out and polished it for Sports Day - " +
        "then he locked it in his desk drawer and forgot all about it. It was on his TO DO list!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Aarav: return "Not Aarav! He only pressed his nose against the glass. The cabinet is locked, and he has no key.";
            case SchoolPeople.Gopal: return "Not Gopal! He was sweeping the veranda, and he saw everyone come out with empty hands.";
            case SchoolPeople.Sharma: return "Not Mrs. Sharma! She only brought the attendance register. Who has the cabinet key?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Kapoor, new Vector3(7.85f, F, 9.4f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(5.3f, F, 6.3f)),
        new CastSpot(SchoolPeople.Gopal, new Vector3(5.2f, F, 1.9f)),
        new CastSpot(SchoolPeople.Sharma, new Vector3(7.8f, F, 5.0f)),
    };

    // The player starts just inside the office door, looking in
    public override Vector3 PlayerStart => new Vector3(6.2f, F, 4.3f);
    public override float PlayerFacing => 0f;

    // Set up the office for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(12, 0); // just before lunch
        SchoolBuilder.CricketTrophy.gameObject.SetActive(false);

        // What each person says (in SchoolPuzzles/Resources/VanishingTrophy)
        Say(Person(scene, SchoolPeople.Kapoor), "kapoor", "Someone has taken our cricket trophy! I have been busy in meetings all morning.");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "I only looked at it! It's SO shiny. One day I'm going to win it.");
        Say(Person(scene, SchoolPeople.Gopal), "gopal", "I was sweeping the veranda. I saw Aarav and Mrs. Sharma go in, and they both came out with empty hands.");
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "I only came in to give Mr. Kapoor the attendance register.");

        // The 4 clues (the Hints panel lists them in this order)
        BuildDustClue();
        BuildPolishClue();
        BuildToDoNoteClue();
        BuildNosePrintClue();
    }

    // Clue 1: dust all over the middle shelf - except a clean square where the trophy stood
    static void BuildDustClue()
    {
        Vector3 hole = SchoolBuilder.TrophyShelfMiddle;
        const float ShelfBackX = 4.12f, ShelfFrontX = 4.53f, ShelfSouthZ = 8.33f, ShelfNorthZ = 10.07f;
        const float Gap = 0.08f; // half the size of the clean square (the trophy's base)
        float y = hole.y + 0.0015f;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Clean Square", null, new Vector3(4.42f, hole.y, hole.z), new Vector3(0.6f, 0.22f, 0.45f), new Vector3(0f, 0.08f, 0f));

        // Four dusty strips round the clean square
        DustPatch(new Vector3((ShelfBackX + hole.x - Gap) / 2f, y, (ShelfSouthZ + ShelfNorthZ) / 2f), new Vector3(hole.x - Gap - ShelfBackX, ShelfNorthZ - ShelfSouthZ));
        DustPatch(new Vector3((hole.x + Gap + ShelfFrontX) / 2f, y, (ShelfSouthZ + ShelfNorthZ) / 2f), new Vector3(ShelfFrontX - hole.x - Gap, ShelfNorthZ - ShelfSouthZ));
        DustPatch(new Vector3(hole.x, y, (ShelfSouthZ + hole.z - Gap) / 2f), new Vector3(Gap * 2f, hole.z - Gap - ShelfSouthZ));
        DustPatch(new Vector3(hole.x, y, (hole.z + Gap + ShelfNorthZ) / 2f), new Vector3(Gap * 2f, ShelfNorthZ - hole.z - Gap));

        ClueBuilder.AddClue(clue.gameObject,
            "The middle shelf of the trophy cabinet is dusty - except for one clean square, exactly where the cricket trophy stood. Someone lifted it out carefully.",
            "Look closely at the shelves of the trophy cabinet.");
    }

    // One flat patch of grey dust (size.x = along X, size.y = along Z)
    static void DustPatch(Vector3 centre, Vector2 size)
    {
        Shapes.Part(PrimitiveType.Cube, "Dust", centre, new Vector3(size.x, 0.002f, size.y), Dust, null, false, 0.02f);
    }

    // Clue 2: a tin of gold polish and a yellow cloth smeared with gold on Mr. Kapoor's desk
    static void BuildPolishClue()
    {
        Vector3 spot = DeskSurface + new Vector3(-0.3f, 0f, -0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Polish and Cloth", null, spot, new Vector3(0.45f, 0.15f, 0.35f), new Vector3(0f, 0.05f, 0f));

        // The round polish tin with its name on the lid
        Vector3 tin = new Vector3(-0.1f, 0f, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Polish Tin", tin + new Vector3(0f, 0.025f, 0f), new Vector3(0.1f, 0.025f, 0.1f), new Color(0.15f, 0.3f, 0.6f), clue, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Tin Lid", tin + new Vector3(0f, 0.052f, 0f), new Vector3(0.102f, 0.004f, 0.102f), SchoolProps.Gold, clue, false, 0.85f);
        Transform words = SchoolProps.FlatOn(clue, "Tin Words", tin + new Vector3(0f, 0.055f, 0f), 0f);
        SchoolProps.Write(words, "GOLD\nSHINE", Vector2.zero, 0.017f, new Color(0.15f, 0.3f, 0.6f));

        // The crumpled cloth, with gold smudges where it rubbed the trophy
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Sphere, "Cloth", new Vector3(0.06f + (i % 3) * 0.03f, 0.012f, -0.04f + (i / 3) * 0.05f), new Vector3(0.09f, 0.025f, 0.08f), ClothYellow, new Vector3(0f, i * 40f, 0f), clue, false, 0.05f);
        Blobs(clue, new Vector3(0.09f, 0.025f, -0.02f), new Vector3(0.09f, 0.008f, 0.08f), 6, 0.018f, SchoolProps.Gold, 0.9f, 71);

        ClueBuilder.AddClue(clue.gameObject,
            "A tin of GOLD SHINE polish and a yellow cloth covered in gold smudges are on Mr. Kapoor's desk. Someone has been polishing something gold!",
            "What is lying on the principal's desk?");
    }

    // Clue 3: Mr. Kapoor's TO DO note on his desk
    static void BuildToDoNoteClue()
    {
        Vector3 spot = DeskSurface + new Vector3(0.3f, 0f, -0.08f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - TO DO Note", null, spot, new Vector3(0.3f, 0.08f, 0.34f), new Vector3(0f, 0.02f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 0f, new Vector2(0.21f, 0.27f),
            "TO DO - TODAY\n\n1. Sign letters\n2. Polish the cricket\n    trophy for Sports Day\n3. Lunch at 1:00\n\n- R. Kapoor", 0.017f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "A note in Mr. Kapoor's handwriting says: \"TO DO - TODAY: Polish the cricket trophy for Sports Day.\"",
            "Grown-ups write lists so they don't forget things. Look for one!");
    }

    // Clue 4 (the trick): a child's nose print and hand prints on the cabinet glass - but the cabinet is locked
    static void BuildNosePrintClue()
    {
        float glassX = SchoolBuilder.TrophyCabinetFrontX + 0.006f;
        Vector3 nose = new Vector3(glassX, F + 1.36f, 9.65f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Nose Print", null, nose + new Vector3(0.05f, -0.08f, 0f), new Vector3(0.1f, 0.42f, 0.5f), Vector3.zero);

        // Smudges on the glass: a round nose print, and two small hands (a palm and four fingers each)
        SmudgeOnGlass(nose, new Vector2(0.03f, 0.025f));
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 palm = new Vector3(glassX, F + 1.2f, 9.65f + side * 0.15f);
            SmudgeOnGlass(palm, new Vector2(0.055f, 0.06f));
            for (int f = 0; f < 4; f++)
                SmudgeOnGlass(palm + new Vector3(0f, 0.065f, (f - 1.5f) * 0.018f * -side + side * 0.005f), new Vector2(0.012f, 0.035f));
        }

        ClueBuilder.AddClue(clue.gameObject,
            "There's a small nose print and two small hand prints on the cabinet glass, at a child's height. But the glass doors are locked - and the only key is on Mr. Kapoor's big bunch of keys.",
            "Someone pressed their face against the glass. Who? And could they open the cabinet?");
    }

    // One misty smudge on the glass (size.x = across, size.y = up)
    static void SmudgeOnGlass(Vector3 centre, Vector2 size)
    {
        GameObject smudge = Shapes.Part(PrimitiveType.Sphere, "Glass Smudge", centre, new Vector3(0.003f, size.y, size.x), Smudge, null, false, 0.3f);
        Shapes.SeeThrough(smudge, 0.55f);
    }
}
