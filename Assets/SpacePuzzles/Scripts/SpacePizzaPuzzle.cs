using UnityEngine;

// Space puzzle 3 (easy): Chef Marco's special space pizza for the welcome party has been eaten! Rohan found it and ate
// it as a snack after playing cricket. Three clues: Chef Marco's tray with an empty place and his label "PIZZA - for the
// welcome party!", the empty torn pizza pouch under the observation bench next to Rohan's cricket ball, and tomato
// sauce on Rohan's hand.
public class SpacePizzaPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "SpacePizza/";

    static readonly Color Sauce = new Color(0.85f, 0.15f, 0.1f);
    static readonly Color PizzaLabel = new Color(0.9f, 0.3f, 0.2f);

    public override string Title => "Who Ate the Space Pizza?";

    public override string Story =>
        "Chef Marco made a special SPACE PIZZA for the family's welcome party - and somebody has eaten it! Only the crumbs are left.\n\n" +
        "Who ate the space pizza? Find all 3 clues.";

    public override string Question => "Who ate the space pizza?";

    public override string Culprit => SpacePeople.Rohan;

    public override string SolvedText =>
        "Correct! After a game of space cricket, Rohan was SO hungry that he ate the whole space pizza by the window. He says sorry " +
        "to Chef Marco - and helps him make a brand new one for the party, with extra cheese!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SpacePeople.Marco: return "Not Chef Marco! He made the pizza for the party - he's sad it's gone.";
            case SpacePeople.Dad: return "Not Dad! He's been drinking his coffee - and there's no tomato sauce on his hands.";
            case SpacePeople.Asha: return "Not Commander Asha! She's been busy at the control desk all morning.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Rohan, AtRobotDock),
        new CastSpot(SpacePeople.Marco, AtGalley),
        new CastSpot(SpacePeople.Dad, InTheMiddle),
        new CastSpot(SpacePeople.Asha, AtControlDesk),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in SpacePuzzles/Resources/SpacePizza)
        Say(Person(scene, SpacePeople.Rohan), "rohan", "Pizza? What pizza? I've been playing space cricket. It makes you very hungry, though.");
        Say(Person(scene, SpacePeople.Marco), "marco", "Mamma mia! My special space pizza for the party - gone! Only the crumbs are left!");
        Say(Person(scene, SpacePeople.Dad), "dad", "I only had my coffee this morning. Space coffee is very good, by the way.");
        Say(Person(scene, SpacePeople.Asha), "asha", "Food is precious on a space station. Somebody should not have eaten that pizza!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildTrayClue();
        BuildPouchClue();
        BuildSauceClue(scene);
    }

    // Clue 1: Chef Marco's tray with an empty place, and his label: "PIZZA - for the welcome party!"
    static void BuildTrayClue()
    {
        SpaceBuilder.FoodTray.gameObject.SetActive(false);
        Vector3 spot = SpaceBuilder.GalleyTop(-0.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Place", null, spot, new Vector3(0.5f, 0.35f, 0.8f), new Vector3(0f, 0.12f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Tray Steel", new Vector3(0f, 0.01f, 0f), new Vector3(0.6f, 0.02f, 0.7f), new Color(0.78f, 0.8f, 0.83f), clue, false, 0.85f);
        SpaceProps.FoodPouch(clue, new Vector3(0f, 0.02f, 0.25f), -90f, new Color(0.95f, 0.7f, 0.15f), "CURRY");
        SpaceProps.FoodPouch(clue, new Vector3(0f, 0.02f, 0.05f), -90f, new Color(0.3f, 0.65f, 0.3f), "SOUP");
        SchoolProps.Note(clue, new Vector3(0f, 0.025f, -0.2f), -90f, new Vector2(0.18f, 0.14f), "PIZZA\nfor the welcome\nparty! - Marco", 0.018f, PizzaLabel);

        ClueBuilder.AddClue(clue.gameObject,
            "On Chef Marco's tray, there's an EMPTY place - and his label: \"PIZZA - for the welcome party! - Marco\". The pizza pouch has gone!",
            "Look at the tray of food pouches on Chef Marco's counter.");
    }

    // Clue 2: the empty, torn pizza pouch under the observation bench, with crumbs - next to a cricket ball
    static void BuildPouchClue()
    {
        Vector3 spot = SpaceBuilder.ObservationBench + new Vector3(0.3f, 0f, 0.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Pizza Pouch", null, spot, new Vector3(0.7f, 0.3f, 0.6f), new Vector3(0f, 0.1f, 0f));
        SpaceProps.EmptyPouch(clue, Vector3.zero, 30f, PizzaLabel);
        SchoolProps.Blobs(clue, new Vector3(0.05f, 0.01f, 0.05f), new Vector3(0.25f, 0.005f, 0.2f), 12, 0.02f, new Color(0.9f, 0.75f, 0.45f), 0.2f, 301);
        PeopleBuilder.BuildCricketBall(clue, new Vector3(-0.22f, 0.036f, 0.1f));

        ClueBuilder.AddClue(clue.gameObject,
            "By the observation bench: the EMPTY PIZZA POUCH, torn open and covered in crumbs - and a red CRICKET BALL lying right next to it!",
            "Look on the floor by the bench in front of the big window.");
    }

    // Clue 3: tomato sauce on Rohan's hand
    static void BuildSauceClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, SpacePeople.Rohan, "Clue - Sauce on his Hand", Sauce, 310);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's fingers are covered in red TOMATO SAUCE - pizza sauce!",
            "Look at everyone's hands.");
    }
}
