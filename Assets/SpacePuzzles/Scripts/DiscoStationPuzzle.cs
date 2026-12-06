using UnityEngine;

// Space puzzle 10 (easy): suddenly the whole station turned into a DISCO - pink and purple lights, and the control
// screen says "PARTY LIGHTS ON!" Dadi pressed the wrong button while looking for the one that makes tea. Three clues:
// the big PARTY LIGHTS button pressed down, Dadi's glasses case left on the control desk, and a note in wobbly writing:
// "Which button makes TEA?"
public class DiscoStationPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "DiscoStation/";

    static readonly Color DiscoPink = new Color(1f, 0.3f, 0.75f);
    static readonly Color DiscoPurple = new Color(0.6f, 0.3f, 1f);

    public override string Title => "Disco on the Space Station!";

    public override string Story =>
        "Uh-oh! All the lights on Star Base Seven have suddenly turned PINK and PURPLE, and the control screen says \"PARTY LIGHTS " +
        "ON!\" The station looks like a disco!\n\n" +
        "Who switched on the party lights? Find all 3 clues.";

    public override string Question => "Who switched on the party lights?";

    public override string Culprit => SpacePeople.Dadi;

    public override string SolvedText =>
        "Correct! Dadi wanted a nice cup of tea, so she went to the control desk to find the button that makes tea... and pressed " +
        "PARTY LIGHTS instead! Everybody laughed, Commander Asha showed her the real tea machine in the galley - and they all " +
        "had a little dance first.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SpacePeople.Asha: return "Not Commander Asha! She was at the telescope - and she knows exactly which button is which.";
            case SpacePeople.Rohan: return "Not Rohan! He'd love a disco, but the glasses case on the desk isn't his - and he can't even make tea.";
            case SpacePeople.Osei: return "Not Dr. Osei! He was busy in the science lab - and his glasses are on his face.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Dadi, InTheMiddle),
        new CastSpot(SpacePeople.Asha, AtTelescope),
        new CastSpot(SpacePeople.Rohan, AtGalley),
        new CastSpot(SpacePeople.Osei, AtLab),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Party lights everywhere: pink and purple glows, and the message on the control screen
        RenderSettings.ambientLight = new Color(0.75f, 0.55f, 0.85f) * 0.6f;
        Transform disco = new GameObject("Party Lights").transform;
        for (int i = 0; i < 4; i++)
            CarnivalProps.Glow(disco, new Vector3(-9f + i * 6f, 3.2f, (i % 2 == 0) ? 3f : -3f), i % 2 == 0 ? DiscoPink : DiscoPurple, 10f, 0.9f);
        SpaceBuilder.ControlScreen.text = "PARTY LIGHTS ON!";
        SpaceBuilder.ControlScreen.color = DiscoPink;

        // What each person says (in SpacePuzzles/Resources/DiscoStation)
        Say(Person(scene, SpacePeople.Dadi), "dadi", "Ooh, such pretty colours! I only wanted a nice cup of tea, you know.");
        Say(Person(scene, SpacePeople.Asha), "asha", "Party lights?! Those are only for birthdays. Somebody has been pressing buttons on my control desk!");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "Disco space station! Can we keep it like this? Please?");
        Say(Person(scene, SpacePeople.Osei), "osei", "I was in my lab, studying a rock. Pink light is very bad for looking at rocks!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildButtonClue();
        BuildGlassesCaseClue();
        BuildNoteClue();
    }

    // Clue 1: the big pink PARTY LIGHTS button, pressed down
    static void BuildButtonClue()
    {
        Vector3 spot = SpaceBuilder.ControlDeskTop + new Vector3(1.4f, 0.04f, -0.35f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Party Button", null, spot, new Vector3(0.4f, 0.25f, 0.35f), new Vector3(0f, 0.05f, 0f));
        GameObject button = Shapes.Part(PrimitiveType.Cylinder, "Party Button", new Vector3(0f, 0.005f, 0f), new Vector3(0.14f, 0.008f, 0.14f), DiscoPink, clue, false, 0.7f);
        Shapes.Glow(button, DiscoPink * 0.7f);
        Transform label = SchoolProps.FlatOn(clue, "Button Label", new Vector3(0f, 0.002f, -0.12f), 0f);
        SchoolProps.Write(label, "PARTY LIGHTS", Vector2.zero, 0.025f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "The big pink button marked PARTY LIGHTS is pressed right down! Somebody pushed it - probably by mistake.",
            "Look at the buttons on the control desk.");
    }

    // Clue 2: a purple glasses case with DADI on it, left on the control desk
    static void BuildGlassesCaseClue()
    {
        Vector3 spot = SpaceBuilder.ControlDeskTop + new Vector3(-1.2f, 0.04f, -0.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Glasses Case", null, spot, new Vector3(0.4f, 0.25f, 0.35f), new Vector3(0f, 0.05f, 0f));
        CarnivalProps.GlassesCase(clue, Vector3.zero, 15f, new Color(0.55f, 0.2f, 0.4f));
        Transform label = SchoolProps.FlatOn(clue, "Case Label", new Vector3(0f, 0.037f, 0f), 0f);
        SchoolProps.Write(label, "DADI", Vector2.zero, 0.025f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "A purple GLASSES CASE on the control desk, with DADI written on it! Somebody took off their glasses to look at the buttons.",
            "Look on the control desk, at the other end from the buttons.");
    }

    // Clue 3: a note in wobbly handwriting: "Which button makes TEA?"
    static void BuildNoteClue()
    {
        Vector3 seat = SpaceBuilder.CaptainChair + new Vector3(0f, 0.545f, 0.02f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Tea Note", null, seat, new Vector3(0.45f, 0.2f, 0.4f), new Vector3(0f, 0.05f, 0f));
        SchoolProps.Note(clue, Vector3.zero, -90f, new Vector2(0.2f, 0.18f), "Which button\nmakes TEA?\nMilk, 2 sugars", 0.02f, new Color(0.3f, 0.2f, 0.5f));

        ClueBuilder.AddClue(clue.gameObject,
            "A note on the commander's chair, in wobbly handwriting: \"Which button makes TEA? Milk, 2 sugars.\" Somebody was looking for a cup of tea!",
            "Look on the commander's chair, in front of the control desk.");
    }
}
