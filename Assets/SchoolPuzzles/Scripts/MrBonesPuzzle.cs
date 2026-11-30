using UnityEngine;

// School puzzle 8 (medium): Mr. Bones, the lab skeleton, is sitting in Mrs. Sharma's chair wearing a cap!
// Rohan wheeled him over at break as a joke. Three clues point at him (his ID card by the empty stand in
// the lab, the note written in green ink, his green pen and inky fingers) and one is a trick:
// the cap is Gopal's (but Gopal was at the gate - Rohan borrowed the cap from its hook).
public class MrBonesPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "MrBones/";
    const float F = SchoolBuilder.FloorY;

    static readonly Color GreenInk = new Color(0.1f, 0.6f, 0.2f);

    public override string Title => "Who Moved Mr. Bones?";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Mrs. Sharma got the fright of her life! Mr. Bones, the skeleton from the science lab, is sitting in HER chair " +
        "in Class 5B - and he is wearing a cap!\n\n" +
        "Who moved him? Find all 4 clues - but be careful, one clue is a trick!";

    public override string Question => "Who moved Mr. Bones?";

    public override string Culprit => SchoolPeople.Rohan;

    public override string SolvedText =>
        "Correct! At break, Rohan wheeled Mr. Bones out of the lab, sat him in Mrs. Sharma's chair, borrowed Gopal's cap " +
        "from its hook and wrote the note with his green pen. He dropped his ID card in the lab!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Meera: return "Not Meera! The note is in green ink, and Meera's fingers are clean.";
            case SchoolPeople.Gopal: return "Not Gopal! He was at the gate all morning. Someone borrowed his cap from the hook by the lab.";
            case SchoolPeople.Sharma: return "Not Mrs. Sharma! She got the fright of her life. Who writes in green ink?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Rohan, new Vector3(-6.0f, F, SchoolBuilder.SouthAisleStandZ)),
        new CastSpot(SchoolPeople.Meera, new Vector3(-8.6f, F, SchoolBuilder.NorthAisleStandZ)),
        new CastSpot(SchoolPeople.Gopal, new Vector3(-3.9f, F, 9.0f)),
        new CastSpot(SchoolPeople.Sharma, new Vector3(-10.0f, F, SchoolBuilder.SouthAisleStandZ)),
    };

    public override Vector3 PlayerStart => SchoolBuilder.ClassroomStart;
    public override float PlayerFacing => SchoolBuilder.ClassroomStartFacing;

    // Set up the school for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(11, 30); // just after break
        SchoolPeople.TakeOffCap(Person(scene, SchoolPeople.Gopal)); // his cap is on Mr. Bones!

        // Mr. Bones leaves the lab: only his empty stand is left there
        SchoolBuilder.Skeleton.gameObject.SetActive(false);
        BuildEmptyStand(SchoolBuilder.SkeletonSpot);

        // What each person says (in SchoolPuzzles/Resources/MrBones)
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "Mr. Bones walked here all by himself! Spooky, isn't it?");
        Say(Person(scene, SchoolPeople.Meera), "meera", "Rohan went into the lab at break. He said he was looking for a ruler.");
        Say(Person(scene, SchoolPeople.Gopal), "gopal", "That's my cap! I hung it on the hook by the lab door. I was at the gate all morning - I didn't even see it go!");
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "I nearly fell over when I saw him sitting in my chair!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildIdCardClue();
        BuildGreenNoteClue();
        BuildGreenInkClue(scene);
        BuildCapClue();
    }

    // The skeleton's stand in the lab, now empty: a metal pole on five wheeled legs
    static void BuildEmptyStand(Vector3 spot)
    {
        Transform stand = new GameObject("Empty Skeleton Stand").transform;
        stand.position = spot;
        Color metal = new Color(0.72f, 0.74f, 0.77f);
        Shapes.Part(PrimitiveType.Cylinder, "Stand Pole", new Vector3(0f, 0.85f, 0f), new Vector3(0.025f, 0.85f, 0.025f), metal, stand, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Stand Hook", new Vector3(0f, 1.68f, 0.05f), new Vector3(0.02f, 0.02f, 0.1f), metal, stand, false, 0.8f);
        for (int leg = 0; leg < 5; leg++)
        {
            Vector3 dir = Quaternion.Euler(0f, leg * 72f, 0f) * Vector3.forward;
            Shapes.Part(PrimitiveType.Cube, "Stand Leg", new Vector3(0f, 0.05f, 0f) + dir * 0.15f, new Vector3(0.03f, 0.02f, 0.3f), metal, Quaternion.LookRotation(dir).eulerAngles, stand, false, 0.8f);
            Shapes.Part(PrimitiveType.Sphere, "Wheel", new Vector3(0f, 0.025f, 0f) + dir * 0.29f, Vector3.one * 0.05f, Color.black, stand, false);
        }
    }

    // Clue 1: Rohan's school ID card, dropped on the lab floor right by the empty stand
    static void BuildIdCardClue()
    {
        Vector3 spot = SchoolBuilder.SkeletonSpot + new Vector3(-0.45f, 0f, -0.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - ID Card", null, spot, new Vector3(0.35f, 0.12f, 0.35f), new Vector3(0f, 0.04f, 0f));
        Transform card = SchoolProps.FlatOn(clue, "ID Card", new Vector3(0f, 0.004f, 0f), 200f);
        Shapes.Part(PrimitiveType.Cube, "Card", new Vector3(0f, 0f, -0.001f), new Vector3(0.06f, 0.09f, 0.002f), Color.white, card, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Card Band", new Vector3(0f, 0.035f, -0.0025f), new Vector3(0.06f, 0.02f, 0.001f), SchoolPeople.UniformNavy, card, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Photo", new Vector3(0f, 0.006f, -0.0025f), new Vector3(0.025f, 0.03f, 0.001f), new Color(0.75f, 0.6f, 0.45f), card, false);
        SchoolProps.Write(card, "ROHAN\nClass 5B", new Vector2(0f, -0.028f), 0.01f, SchoolProps.Ink);
        SchoolProps.Write(card, "SUNRISE", new Vector2(0f, 0.035f), 0.009f, Color.white).transform.localPosition += new Vector3(0f, 0f, -0.001f);

        // Its red lanyard (neck strap) lying in a loop
        for (int i = 0; i < 10; i++)
        {
            float a1 = i * 36f * Mathf.Deg2Rad, a2 = (i + 1) * 36f * Mathf.Deg2Rad;
            Vector2 centre = new Vector2(0f, 0.14f);
            SchoolProps.Line(card, centre + new Vector2(Mathf.Cos(a1) * 0.07f, Mathf.Sin(a1) * 0.09f), centre + new Vector2(Mathf.Cos(a2) * 0.07f, Mathf.Sin(a2) * 0.09f), 0.012f, new Color(0.8f, 0.1f, 0.12f), 0.002f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's school ID card is lying on the lab floor, right next to Mr. Bones' empty stand!",
            "Go to the science lab. Where does Mr. Bones usually stand?");
    }

    // Clue 2: the joke note on Mrs. Sharma's desk, written in green ink
    static void BuildGreenNoteClue()
    {
        Vector3 spot = SchoolBuilder.TeacherDeskTop + new Vector3(0.18f, 0f, -0.18f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Green Note", null, spot, new Vector3(0.22f, 0.08f, 0.26f), new Vector3(0f, 0.02f, 0f));
        SchoolProps.Note(clue, new Vector3(0f, 0.002f, 0f), -90f, new Vector2(0.2f, 0.15f), "MR. BONES SAYS:\nNO HOMEWORK\nTODAY!\nHA HA HA!", 0.022f, GreenInk);

        ClueBuilder.AddClue(clue.gameObject,
            "A note on Mrs. Sharma's desk says \"MR. BONES SAYS: NO HOMEWORK TODAY! HA HA HA!\" It is written in GREEN ink.",
            "Read the note on the teacher's desk. What colour is the ink?");
    }

    // Clue 3: a green pen in Rohan's shirt pocket, and green ink all over his fingers
    static void BuildGreenInkClue(PuzzleScene scene)
    {
        SuspectNPC rohan = Person(scene, SchoolPeople.Rohan);
        Vector3 pocket = new Vector3(0.09f, 1.36f, 0.125f);
        Shapes.Part(PrimitiveType.Cylinder, "Green Pen", pocket + new Vector3(0f, 0.02f, 0f), new Vector3(0.014f, 0.05f, 0.014f), GreenInk, rohan.transform, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Pen Clip", pocket + new Vector3(0f, 0.05f, 0.008f), new Vector3(0.004f, 0.03f, 0.003f), new Color(0.8f, 0.8f, 0.8f), rohan.transform, false, 0.9f);

        Vector3 palm = RightPalm(scene, SchoolPeople.Rohan);
        Transform clue = ClueOnPerson(scene, SchoolPeople.Rohan, "Clue - Green Fingers", palm + new Vector3(0f, -0.03f, 0.03f), new Vector3(0.14f, 0.2f, 0.2f));
        Blobs(clue, new Vector3(0f, -0.02f, 0f), new Vector3(0.05f, 0.08f, 0.07f), 9, 0.018f, GreenInk, 0.6f, 81);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has a green pen in his shirt pocket - and green ink all over his fingers!",
            "Look at everyone's hands and pockets. Who has been using green ink?");
    }

    // Clue 4 (the trick): Mr. Bones sitting in the teacher's chair, wearing Gopal's watchman cap
    static void BuildCapClue()
    {
        Transform bones = SchoolProps.Skeleton(null, SchoolBuilder.TeacherChairSpot + new Vector3(0.02f, 0f, 0f), 90f, true, out Vector3 skullTop);
        Transform cap = SchoolPeople.BuildWatchmanCap(bones);
        cap.localPosition = skullTop + new Vector3(0f, -0.03f, 0f);
        cap.localRotation = Quaternion.Euler(-8f, 0f, 6f); // a bit crooked, which makes him look even funnier
        cap.localScale = Vector3.one * 0.85f;

        Transform clue = ClueBuilder.MakeClueArea("Clue - Gopal's Cap", bones, skullTop + new Vector3(0f, -0.1f, 0.02f), new Vector3(0.32f, 0.34f, 0.32f), Vector3.zero);
        ClueBuilder.AddClue(clue.gameObject,
            "Mr. Bones is wearing Gopal's watchman cap! But Gopal hangs his cap on the hook by the lab door on hot days - anyone could have borrowed it.",
            "Whose cap is Mr. Bones wearing? Could somebody else have taken it?");
    }
}
