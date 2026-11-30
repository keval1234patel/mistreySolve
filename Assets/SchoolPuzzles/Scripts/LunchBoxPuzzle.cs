using UnityEngine;

// School puzzle 2 (easy): Rohan's blue lunch box vanished from the bench under the big tree.
// Gopal the watchman found it at 10:30 and kept it safe in his cabin. Three clues: the lunch box
// on his table, the Lost & Found box, and his register that says what he did.
public class LunchBoxPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "LunchBox/";
    const float F = SchoolBuilder.FloorY;

    static readonly Color LunchBoxBlue = new Color(0.15f, 0.4f, 0.85f);
    static readonly Color RegisterCover = new Color(0.45f, 0.15f, 0.12f);

    public override string Title => "The Missing Lunch Box";

    public override string Story =>
        "It's lunch time, and Rohan's blue lunch box has vanished! Mom packed his favourite laddoos in it. " +
        "He left it on the bench under the big tree at break time... and now it's gone.\n\n" +
        "Who took it? Find all 3 clues.";

    public override string Question => "Who took Rohan's lunch box?";

    public override string Culprit => SchoolPeople.Gopal;

    public override string SolvedText =>
        "Correct! Gopal found the lunch box on the bench at 10:30 and kept it safe in his cabin, ready for the Lost & Found. " +
        "Rohan's laddoos are saved!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Aarav: return "Not Aarav! He is hungry, but the lunch box is in Gopal's cabin - and Gopal wrote down why.";
            case SchoolPeople.Meera: return "Not Meera! She only saw where Rohan left it.";
            case SchoolPeople.Priya: return "Not Priya! She was in the classroom for the whole break.";
            default: return WrongText;
        }
    }

    // Three children on the playground, and Gopal near his cabin by the gate
    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Aarav, new Vector3(1.0f, 0f, -4.0f)),
        new CastSpot(SchoolPeople.Meera, new Vector3(3.3f, 0f, -3.4f)),
        new CastSpot(SchoolPeople.Priya, new Vector3(-1.0f, 0f, -3.1f)),
        new CastSpot(SchoolPeople.Gopal, new Vector3(9.3f, 0f, -11.0f)),
    };

    // The player starts on the veranda, looking out over the playground
    public override Vector3 PlayerStart => new Vector3(0.5f, F, 1.4f);
    public override float PlayerFacing => 180f;

    // Set up the school for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(1, 10); // lunch time
        // What each person says (in SchoolPuzzles/Resources/LunchBox)
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "I didn't take it! But... if there are laddoos inside, I could help look for them.");
        Say(Person(scene, SchoolPeople.Meera), "meera", "Rohan left it on the bench under the big tree at break time. I saw it there.");
        Say(Person(scene, SchoolPeople.Priya), "priya", "I was in the classroom all break, putting up the new art chart.");
        Say(Person(scene, SchoolPeople.Gopal), "gopal", "I walk round the whole playground every morning. Nothing gets lost on my watch!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildLunchBoxClue();
        BuildLostAndFoundClue();
        BuildRegisterClue();
    }

    // Clue 1: Rohan's lunch box, closed and safe, on the table in Gopal's cabin
    static void BuildLunchBoxClue()
    {
        Vector3 spot = SchoolBuilder.CabinTableTop + new Vector3(-0.32f, 0f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Lunch Box", null, spot, new Vector3(0.32f, 0.2f, 0.3f), new Vector3(0f, 0.06f, 0f));
        SchoolProps.LunchBox(clue, Vector3.zero, 10f, LunchBoxBlue, "ROHAN");

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's blue lunch box is on the table in the watchman's cabin. It's still closed - the laddoos are safe inside!",
            "Where would someone keep a lost lunch box safe?");
    }

    // Clue 2: the Lost & Found box in the corner of the cabin
    static void BuildLostAndFoundClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Lost and Found", null, new Vector3(12.25f, 0.02f, -13.35f),
            new Vector3(0.62f, 0.5f, 0.48f), new Vector3(0f, 0.22f, 0f));

        ClueBuilder.AddClue(clue.gameObject,
            "A big box in Gopal's cabin says LOST & FOUND. When children forget things at school, Gopal keeps them safe in here.",
            "Gopal's cabin has a special box. What is it for?");
    }

    // Clue 3: Gopal's register, open on his table, saying where the lunch box came from
    static void BuildRegisterClue()
    {
        Vector3 spot = SchoolBuilder.CabinTableTop + new Vector3(0.25f, 0f, 0.0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Register", null, spot, new Vector3(0.48f, 0.12f, 0.36f), new Vector3(0f, 0.03f, 0f));
        string[] lines =
        {
            "WATCHMAN REGISTER",
            "9:00   Milk van came",
            "10:30  Blue lunch box",
            "  found on bench",
            "  near the big tree.",
            "  Kept safe in cabin.",
            "        - Gopal",
        };
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.002f, 0f), 0f, RegisterCover, lines, 0.016f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "Gopal's register says: \"10:30 - Blue lunch box found on bench near the big tree. Kept safe in cabin.\"",
            "Gopal writes everything down. Read his register!");
    }
}
