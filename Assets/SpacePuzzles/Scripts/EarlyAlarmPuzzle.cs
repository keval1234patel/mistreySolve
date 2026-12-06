using UnityEngine;

// Space puzzle 18 (hard): the station's wake-up alarm rang at 5:00 instead of 7:00 - everybody is yawning! Dr. Osei
// changed it late last night, so everyone could see the Sun rise over the Earth at 5:15 (a rare and beautiful sight).
// Five clues:
//   1. the control screen's log: "WAKE-UP CHANGED 7:00 -> 5:00 at 11:40 pm" (times)
//   2. Dr. Osei says he was asleep by 10:00 - but his telescope notebook was written at 11:30 pm: "Sunrise over the
//      Earth at 5:15 tomorrow! EVERYONE must see it!" (times, and why)
//   3. his fluffy orange slippers, marked OSEI, under the control desk
//   4. his tablet on the commander's chair, showing ALARM SETTINGS
//   5. the trick: Rohan's alarm clock in his pod is set to 5:00 too - but 5:00 in the AFTERNOON, for space cricket
// "Ask again": once the notebook is found, Dr. Osei owns up.
public class EarlyAlarmPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "EarlyAlarm/";

    static readonly Color SlipperOrange = new Color(1f, 0.55f, 0.2f);

    public override string Title => "The 5:00 Wake-Up";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "BRRRING! This morning the station's wake-up alarm rang at 5:00 instead of 7:00, and now everybody on Star Base Seven is " +
        "yawning. Somebody changed the alarm late last night.\n\n" +
        "Who changed the wake-up alarm? Find all 5 clues, and look carefully at the times!";

    public override string Question => "Who changed the wake-up alarm?";

    public override string Culprit => SpacePeople.Osei;

    public override string SolvedText =>
        "Correct! Late last night, Dr. Osei saw that the Sun would rise over the Earth at 5:15 - a rare and beautiful sight - and he " +
        "wanted EVERYONE to see it. So he changed the alarm! He says sorry for the early start... but everyone agrees the sunrise " +
        "was the most beautiful thing they've ever seen.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SpacePeople.Rohan: return "Not Rohan! His alarm clock says 5:00 PM - that's for space cricket in the afternoon, not the morning.";
            case SpacePeople.Asha: return "Not Commander Asha! She was fast asleep at 11:40 pm - and the slippers under the desk aren't hers.";
            case SpacePeople.Marco: return "Not Chef Marco! He was snoring in his cabin all night. Everybody heard him!";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Osei, AtLab),
        new CastSpot(SpacePeople.Rohan, AtMissionTable),
        new CastSpot(SpacePeople.Asha, AtWindow),
        new CastSpot(SpacePeople.Marco, AtGalley),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SpaceBuilder.SetClock(5, 40); // it's still very early

        // What each person says (in SpacePuzzles/Resources/EarlyAlarm)
        SuspectNPC osei = Person(scene, SpacePeople.Osei);
        Say(osei, "osei", "Yawn! I went to bed early last night. By 10:00, fast asleep! Did you see the sunrise, though? Wonderful!");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "I set an alarm for 5:00 too. But that's for space cricket!");
        Say(Person(scene, SpacePeople.Asha), "asha", "Only someone at the control desk can change the alarm. I was asleep by 10:30!");
        Say(Person(scene, SpacePeople.Marco), "marco", "5:00! Even my bread wasn't awake at 5:00!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildLogClue();
        ClueObject notebook = BuildNotebookClue();
        BuildSlippersClue();
        BuildTabletClue();
        BuildRohanAlarmClue();

        // "Ask again": once the notebook is found, Dr. Osei owns up
        SayAgain(osei, notebook, "osei_again", "Ah... you found my notebook! Yes, I changed the alarm. The sunrise over the Earth was too beautiful to miss!");
    }

    // Clue 1: the control screen's log
    static void BuildLogClue()
    {
        SpaceBuilder.ControlScreen.text = "WAKE-UP CHANGED\n7:00 -> 5:00\nat 11:40 pm";
        SpaceBuilder.ControlScreen.characterSize *= 0.7f;
        Vector3 screen = SpaceBuilder.ControlDeskTop + new Vector3(0f, 0.5f, 0.5f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Alarm Log", null, screen, new Vector3(1.3f, 0.8f, 0.3f), Vector3.zero);

        ClueBuilder.AddClue(clue.gameObject,
            "The control desk's screen says: \"WAKE-UP CHANGED 7:00 -> 5:00 at 11:40 pm\". Somebody was at this desk late last night!",
            "Read the big screen on the control desk.");
    }

    // Clue 2: Dr. Osei's telescope notebook, written at 11:30 pm
    static ClueObject BuildNotebookClue()
    {
        Vector3 spot = SpaceBuilder.TelescopeSpot + new Vector3(-0.6f, 0f, -0.3f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sky Notebook", null, spot, new Vector3(0.45f, 0.25f, 0.45f), new Vector3(0f, 0.06f, 0f));
        SchoolProps.Note(clue, new Vector3(0f, 0.006f, 0f), 0f, new Vector2(0.24f, 0.28f), "SKY NOTES 11:30 pm\nSunrise over the\nEarth at 5:15\ntomorrow!! EVERYONE\nmust see it! - Dr. O", 0.017f, SpacePeople.ScienceOrange * 0.8f);

        return ClueBuilder.AddClue(clue.gameObject,
            "Dr. Osei's notebook by the telescope: \"SKY NOTES 11:30 pm - Sunrise over the Earth at 5:15 tomorrow!! EVERYONE must see it!\" (But he said he was asleep by 10:00...)",
            "Look on the floor by the telescope.");
    }

    // Clue 3: fluffy orange slippers marked OSEI, under the control desk
    static void BuildSlippersClue()
    {
        Vector3 spot = SpaceBuilder.CaptainChair + new Vector3(0.6f, 0f, 0.55f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Slippers", null, spot, new Vector3(0.5f, 0.3f, 0.45f), new Vector3(0f, 0.08f, 0f));
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Capsule, "Slipper", new Vector3(side * 0.08f, 0.04f, 0f), new Vector3(0.1f, 0.14f, 0.07f), SlipperOrange, new Vector3(90f, side * 10f, 0f), clue, false, 0.1f);
            Shapes.Part(PrimitiveType.Sphere, "Slipper Fluff", new Vector3(side * 0.08f, 0.08f, 0.08f), Vector3.one * 0.06f, Color.white, clue, false, 0.1f);
        }
        Transform label = SchoolProps.FlatOn(clue, "Slipper Name", new Vector3(0.08f, 0.085f, -0.03f), 0f);
        SchoolProps.Write(label, "OSEI", Vector2.zero, 0.02f, Color.black);

        ClueBuilder.AddClue(clue.gameObject,
            "A pair of fluffy ORANGE SLIPPERS by the control desk - with OSEI written on them! Somebody was here in their slippers... at night.",
            "Look on the floor by the commander's chair.");
    }

    // Clue 4: Dr. Osei's tablet on the commander's chair, showing ALARM SETTINGS
    static void BuildTabletClue()
    {
        Vector3 seat = SpaceBuilder.CaptainChair + new Vector3(0f, 0.545f, 0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Tablet", null, seat, new Vector3(0.45f, 0.25f, 0.45f), new Vector3(0f, 0.06f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Tablet", new Vector3(0f, 0.006f, 0f), new Vector3(0.18f, 0.012f, 0.24f), Color.black, clue, false, 0.8f);
        Transform screen = SchoolProps.FlatOn(clue, "Tablet Screen", new Vector3(0f, 0.0125f, 0f), -90f);
        Shapes.Part(PrimitiveType.Cube, "Tablet Glow", new Vector3(0f, 0f, -0.001f), new Vector3(0.21f, 0.16f, 0.002f), new Color(0.1f, 0.25f, 0.4f), screen, false, 0.9f);
        SchoolProps.Write(screen, "ALARM\nSETTINGS\nDr. Osei", Vector2.zero, 0.022f, SpaceProps.ScreenBlue).transform.localPosition += new Vector3(0f, 0f, -0.002f);

        ClueBuilder.AddClue(clue.gameObject,
            "A tablet on the commander's chair. Its screen shows \"ALARM SETTINGS - Dr. Osei\"!",
            "Look on the commander's chair.");
    }

    // Clue 5 (the trick): Rohan's alarm clock in his pod, set to 5:00 - in the afternoon
    static void BuildRohanAlarmClue()
    {
        Transform name = SchoolProps.OnSurface(null, "Pod Name", new Vector3(SpaceBuilder.PodX[0], 1.95f, -7.59f), Vector3.forward);
        SchoolProps.Write(name, "ROHAN", Vector2.zero, 0.1f, new Color(0.2f, 0.4f, 0.85f));
        Vector3 bed = SpaceBuilder.PodMattress(0);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Rohan's Alarm", null, bed + new Vector3(0.4f, 0f, 0.4f), new Vector3(0.5f, 0.35f, 0.45f), new Vector3(0f, 0.1f, 0f));
        FindGameProps.AlarmClock(clue.position, 0f);
        SchoolProps.Note(clue, new Vector3(-0.15f, 0.004f, 0f), 0f, new Vector2(0.14f, 0.1f), "ALARM 5:00 pm\nSPACE CRICKET!", 0.014f, new Color(0.2f, 0.4f, 0.85f));

        ClueBuilder.AddClue(clue.gameObject,
            "In POD 1 - Rohan's pod: an alarm clock with a note: \"ALARM 5:00 pm - SPACE CRICKET!\" A 5:00 alarm... but which 5:00?",
            "Look inside the sleeping pods.");
    }
}
