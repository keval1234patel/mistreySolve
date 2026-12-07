using UnityEngine;

// Space puzzle 12 (medium): Bolt the robot has left his charging dock and won't stop playing FOOTBALL in the middle of
// the hall! Rohan taught him how, by changing his settings. Five clues:
//   1. Bolt's face screen says "FOOTBALL MODE!"
//   2. a football next to Bolt, with ROHAN written on it
//   3. Bolt's dock: the settings panel is open ("MODE CHANGED: 9:45"), and a cricket ball is lying on the pad
//   4. in Pod 1 (Rohan's pod): a note "HOW TO TEACH BOLT FOOTBALL"
//   5. the trick: Dr. Osei's toolbox is lying open by the dock (he was mending the telescope, not Bolt)
public class RobotFootballPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "RobotFootball/";

    static readonly Vector3 BoltSpot = new Vector3(-3.2f, 0.15f, 1.7f);   // where Bolt is playing football

    public override string Title => "Bolt Plays Football";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Bolt the robot is supposed to be resting on his charging dock - but he's in the middle of the hall, kicking a football round " +
        "and round, and he won't stop! Somebody has changed his settings.\n\n" +
        "Who taught Bolt to play football? Find all 5 clues - and be careful, one clue might trick you!";

    public override string Question => "Who changed Bolt's settings?";

    public override string Culprit => SpacePeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan wanted someone to play football with, so he changed Bolt's settings to FOOTBALL MODE! Dr. Osei puts Bolt " +
        "back to normal - and then, because Bolt is SO good at football, they all have a match before lunch. Bolt wins 5 - 2!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SpacePeople.Osei: return "Not Dr. Osei! His toolbox is open because he was mending the telescope - and the football has someone else's name on it.";
            case SpacePeople.Meera: return "Not Meera! She's been in the space garden - and she'd rather teach Bolt science than football.";
            case SpacePeople.Marco: return "Not Chef Marco! He's been cooking all morning. Bolt only helps him carry the plates.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Rohan, AtWindow),
        new CastSpot(SpacePeople.Osei, AtLab),
        new CastSpot(SpacePeople.Meera, AtGreenhouse),
        new CastSpot(SpacePeople.Marco, AtGalley),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Bolt is out in the hall, in football mode
        SpaceBuilder.Robot.SetPositionAndRotation(BoltSpot, Quaternion.Euler(0f, 160f, 0f));
        SpaceBuilder.RobotFace.text = "FOOTBALL\nMODE!";
        SpaceBuilder.RobotFace.characterSize *= 0.6f;

        // What each person says (in SpacePuzzles/Resources/RobotFootball)
        Say(Person(scene, SpacePeople.Rohan), "rohan", "Bolt is playing football? Wow! I mean... how strange. Very strange.");
        Say(Person(scene, SpacePeople.Osei), "osei", "Bolt should be charging! Someone has changed his settings. I was busy mending the telescope.");
        Say(Person(scene, SpacePeople.Meera), "meera", "I've been watering the tomatoes. Bolt kicked a ball right past me!");
        Say(Person(scene, SpacePeople.Marco), "marco", "Bolt is supposed to help me carry plates, not play football!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildScreenClue();
        BuildFootballClue();
        BuildDockClue();
        BuildNoteClue();
        BuildToolboxClue();
    }

    // Clue 1: Bolt's face screen says FOOTBALL MODE!
    static void BuildScreenClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Bolt's Screen", SpaceBuilder.Robot, new Vector3(0f, 0.55f, 0f), new Vector3(0.6f, 0.8f, 0.6f), Vector3.zero);
        ClueBuilder.AddClue(clue.gameObject,
            "Bolt's face screen says \"FOOTBALL MODE!\" - that's not one of his normal settings. Somebody changed it!",
            "Look at Bolt the robot's face screen.");
    }

    // Clue 2: a football next to Bolt, with ROHAN written on it
    static void BuildFootballClue()
    {
        Vector3 spot = BoltSpot + new Vector3(0.6f, -0.04f, 0.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Football", null, spot, new Vector3(0.35f, 0.35f, 0.35f), Vector3.zero);
        GameObject ball = FindGameProps.Football(spot, "Football");
        ball.transform.SetParent(clue, true);
        Transform words = SchoolProps.OnSurface(clue, "Ball Name", new Vector3(0f, 0.02f, -0.112f), Vector3.back);
        SchoolProps.Write(words, "ROHAN", Vector2.zero, 0.035f, new Color(0.1f, 0.2f, 0.7f));

        ClueBuilder.AddClue(clue.gameObject,
            "The football Bolt is kicking has a name written on it in blue pen: ROHAN!",
            "Look at the football next to Bolt.");
    }

    // Clue 3: Bolt's dock: the settings panel is open, and a cricket ball is lying on the pad
    static void BuildDockClue()
    {
        Vector3 pad = new Vector3(SpaceBuilder.RobotHome.x, 0f, SpaceBuilder.RobotHome.z);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Dock Panel", null, pad, new Vector3(1.0f, 0.6f, 1.0f), new Vector3(0f, 0.25f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Settings Panel", new Vector3(0.45f, 0.25f, 0f), new Vector3(0.06f, 0.4f, 0.35f), new Color(0.78f, 0.8f, 0.83f), clue, false, 0.85f);
        Transform screen = SchoolProps.OnSurface(clue, "Panel Words", new Vector3(0.415f, 0.3f, 0f), Vector3.left);
        Shapes.Part(PrimitiveType.Cube, "Panel Screen", new Vector3(0f, 0f, -0.001f), new Vector3(0.3f, 0.18f, 0.004f), new Color(0.05f, 0.1f, 0.15f), screen, false, 0.9f);
        SchoolProps.Write(screen, "MODE CHANGED\n9:45", Vector2.zero, 0.035f, SpaceProps.ScreenBlue).transform.localPosition += new Vector3(0f, 0f, -0.003f);
        PeopleBuilder.BuildCricketBall(clue, new Vector3(-0.1f, 0.1f, 0.1f));

        ClueBuilder.AddClue(clue.gameObject,
            "Bolt's settings panel is open: \"MODE CHANGED 9:45\". And on his charging pad lies a red CRICKET BALL!",
            "Look at Bolt's charging dock.");
    }

    // Clue 4: in Pod 1 (Rohan's pod), a note: HOW TO TEACH BOLT FOOTBALL
    static void BuildNoteClue()
    {
        Transform name = SchoolProps.OnSurface(null, "Pod Name", new Vector3(SpaceBuilder.PodX[0], 1.95f, -7.59f), Vector3.forward);
        SchoolProps.Write(name, "ROHAN", Vector2.zero, 0.1f, new Color(0.2f, 0.4f, 0.85f));
        Vector3 bed = SpaceBuilder.PodMattress(0);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Football Note", null, bed + new Vector3(0.3f, 0f, 0.4f), new Vector3(0.6f, 0.3f, 0.5f), new Vector3(0f, 0.08f, 0f));
        SchoolProps.Note(clue, new Vector3(0f, 0.004f, 0f), 0f, new Vector2(0.24f, 0.28f), "HOW TO TEACH\nBOLT FOOTBALL\n1. open the panel\n2. press green 3x\n3. say KICK!", 0.018f, new Color(0.1f, 0.2f, 0.7f));

        ClueBuilder.AddClue(clue.gameObject,
            "In POD 1 - Rohan's pod: a note: \"HOW TO TEACH BOLT FOOTBALL. 1. open the panel. 2. press green 3 times. 3. say KICK!\"",
            "Look inside the sleeping pods.");
    }

    // Clue 5 (the trick): Dr. Osei's toolbox, lying open by the dock
    static void BuildToolboxClue()
    {
        Vector3 spot = new Vector3(SpaceBuilder.RobotHome.x - 1.0f, 0f, SpaceBuilder.RobotHome.z - 0.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Open Toolbox", null, spot, new Vector3(0.6f, 0.4f, 0.45f), new Vector3(0f, 0.15f, 0f));
        CarnivalProps.Toolbox(clue, Vector3.zero, 20f, "DR. OSEI", true);

        ClueBuilder.AddClue(clue.gameObject,
            "Dr. Osei's TOOLBOX is lying open near Bolt's dock, with a screwdriver missing! Was he fiddling with Bolt...? (He mends lots of things on the station - like the telescope.)",
            "Look on the floor near Bolt's charging dock.");
    }
}
