using UnityEngine;

// The three treasure hunts of "School Day Secrets" (task puzzles, not mysteries), easy to a little harder:
//   SchoolPlaygroundHuntPuzzle - easy: the clues name the place, and the note being looked for glows
//   SchoolHidingHuntPuzzle     - medium: "hiding words" (UNDER, BEHIND, ON, NEXT TO), and the notes don't glow
//   SchoolRiddleHuntPuzzle     - a little harder: friendly riddles about what things DO
// They all happen on the veranda and the playground. Nobody did anything wrong, so nobody blushes at the end.

// ================= Easy =================

// School puzzle 7: "Mrs. Sharma's Playground Hunt"
public class SchoolPlaygroundHuntPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "PlaygroundHunt/";
    const float F = SchoolBuilder.FloorY;

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the veranda bench", spot = SchoolBuilder.VerandaBenchSeat + new Vector3(0.4f, 0.02f, 0f), yaw = 0f,
            riddle = "Clue 1: Go to the tall pole where the school FLAG flies!",
            hint = "The first clue is on the bench on the veranda, right next to where you start." },
        new TrailProps.Clue { place = "the flag pole", spot = new Vector3(2.4f, 0.2f, -2.5f), yaw = 30f,
            riddle = "Clue 2: Now find the SLIDE in the playground!",
            hint = "Clue 2 is on the step round the flag pole, in front of the school." },
        new TrailProps.Clue { place = "the slide", spot = new Vector3(8.5f, 0f, -3.95f), yaw = 90f,
            riddle = "Clue 3: Next, look by the SEE-SAW!",
            hint = "Clue 3 is at the bottom of the slide, where you land." },
        new TrailProps.Clue { place = "the see-saw", spot = new Vector3(5f, 0f, -8.45f), yaw = 0f,
            riddle = "Last clue: the treasure is under the big TREE with a bench, at the side of the playground!",
            hint = "Clue 4 is on the ground next to the see-saw." },
    };

    public override string Title => "Mrs. Sharma's Playground Hunt";
    public override bool IsTask => true;
    public override string TaskCounterText => "Treasure hunt";
    public override string Story =>
        "It's Fun Friday! Mrs. Sharma has hidden a treasure for Class 5B somewhere at school, and made a treasure hunt to find it.\n\n" +
        "The first clue is on the bench on the veranda, right next to you. Each clue is a little rolled-up note that tells you where " +
        "to find the next one. The note you're looking for glows softly.\n\nFollow all the clues to find the treasure!";
    public override string Question => "Can you find Mrs. Sharma's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! Under the big tree is Mrs. Sharma's treasure: gold star stickers and a shiny medal for everyone in Class 5B. " +
        "Mrs. Sharma says you're a star detective!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Sharma, new Vector3(2.8f, F, 1.0f)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(0f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Meera, new Vector3(-3.5f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(4.5f, 0f, -4.6f)),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "Happy Fun Friday! I hid a treasure for the class. The first clue is on the veranda bench.");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "I hope the treasure is a football!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "The note you're looking for glows a little. Look carefully!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "Race you to the slide!");

        TrailProps.BuildHunt(scene.game, "Playground Hunt", true, Clues, "Clue",
            SchoolBuilder.PlaygroundBench + new Vector3(-0.75f, 0f, 0f), 90f, "Mrs. Sharma's treasure",
            "The treasure is in front of the bench under the big tree, on the far side of the playground.", AddStars);
    }

    // Gold star stickers and a medal on a ribbon
    static void AddStars(Transform chest)
    {
        for (int i = 0; i < 4; i++)
        {
            GameObject star = Shapes.Part(PrimitiveType.Cylinder, "Star Sticker Paint", new Vector3(-0.12f + i * 0.08f, 0.25f, 0.04f), new Vector3(0.05f, 0.003f, 0.05f), new Color(1f, 0.85f, 0.2f), chest, false, 0.8f);
            Shapes.Glow(star, new Color(0.4f, 0.32f, 0.05f));
        }
        Shapes.Part(PrimitiveType.Cube, "Medal Ribbon", new Vector3(0.05f, 0.247f, -0.05f), new Vector3(0.03f, 0.004f, 0.1f), new Color(0.85f, 0.15f, 0.2f), chest, false, 0.3f);
    }
}

// ================= Medium =================

// School puzzle 8: "Gopal's Hiding Spots"
public class SchoolHidingHuntPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "SchoolHidingHunt/";
    const float F = SchoolBuilder.FloorY;

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the bench outside Class 5B", spot = new Vector3(-9.4f, F + 0.485f, 2.5f), yaw = 0f,
            riddle = "Note 1: Look ON the round seat under the tree by Class 5B!",
            hint = "The first note is on the bench on the veranda, outside Class 5B (to the left as you start)." },
        new TrailProps.Clue { place = "on the tree seat", spot = new Vector3(-11.7f, 0.24f, -1.6f), yaw = 0f,
            riddle = "Note 2: Now look INSIDE the football goal near the school!",
            hint = "ON the round seat means on the low stone wall round the tree, in the corner of the playground." },
        new TrailProps.Clue { place = "inside the football goal", spot = new Vector3(-1.45f, 0f, -7.25f), yaw = 90f,
            riddle = "Note 3: Next, look BEHIND the slide - by its ladder!",
            hint = "INSIDE the goal means in its net. The goal is at the end of the football pitch nearest the flag pole." },
        new TrailProps.Clue { place = "behind the slide", spot = new Vector3(8.5f, 0f, -7.15f), yaw = 90f,
            riddle = "Note 4: Look NEXT TO the see-saw!",
            hint = "BEHIND the slide means on the ladder side, away from where you slide down." },
        new TrailProps.Clue { place = "next to the see-saw", spot = new Vector3(5f, 0f, -9.6f), yaw = 0f,
            riddle = "Last note: the treasure is hidden NEXT TO the school gate!",
            hint = "NEXT TO the see-saw means on the ground right beside it." },
    };

    public override string Title => "Gopal's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Gopal the watchman knows every corner of the school - and he has hidden a treasure using hiding words: ON, INSIDE, BEHIND " +
        "and NEXT TO!\n\nEvery note tells you a place AND a hiding word, so read carefully. The notes don't glow this time. His first " +
        "note is on the bench outside Class 5B.\n\nFollow all the notes to find the treasure!";
    public override string Question => "Can you find Gopal's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Next to the gate is Gopal's treasure: a chest of gold coins and a shiny whistle, just like his. " +
        "Gopal says you could be a school watchman one day!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Gopal, new Vector3(7.6f, 0f, -12.4f)),
        new CastSpot(SchoolPeople.Priya, new Vector3(-3.5f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(0f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Meera, new Vector3(3.5f, 0f, -4.6f)),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SchoolPeople.Gopal), "gopal", "I hid my notes with hiding words! The first one is on the bench outside Class 5B.");
        Say(Person(scene, SchoolPeople.Priya), "priya", "Read every word carefully. INSIDE is not the same as NEXT TO!");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "Inside the football goal? That's my favourite place!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "Behind the slide means the ladder side, I think!");

        TrailProps.BuildHunt(scene.game, "School Hiding Hunt", false, Clues, "Note",
            new Vector3(6.1f, 0f, -13.3f), 180f, "Gopal's treasure",
            "The school gate is at the far end of the playground. The treasure is right next to it, on the inside.", AddWhistle);
    }

    // A silver whistle on a red cord
    static void AddWhistle(Transform chest)
    {
        Shapes.Part(PrimitiveType.Capsule, "Whistle Metal", new Vector3(0.02f, 0.255f, 0.03f), new Vector3(0.03f, 0.04f, 0.03f), new Color(0.82f, 0.84f, 0.88f), new Vector3(0f, 0f, 90f), chest, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(-0.08f, 0.248f, 0.03f), new Vector3(0.12f, 0.004f, 0.01f), new Color(0.85f, 0.15f, 0.15f), chest, false, 0.3f);
    }
}

// ================= A little harder =================

// School puzzle 13: "Mr. Kapoor's Riddle Trail"
public class SchoolRiddleHuntPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "SchoolRiddleHunt/";
    const float F = SchoolBuilder.FloorY;

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the veranda bench", spot = SchoolBuilder.VerandaBenchSeat + new Vector3(0.4f, 0.02f, 0f), yaw = 0f,
            riddle = "Riddle 1: I ring loud at the start and the end of every lesson, but I have no voice. Look on the floor right below me!",
            hint = "The first riddle is on the bench on the veranda, right next to where you start." },
        new TrailProps.Clue { place = "below the school bell", spot = new Vector3(4.5f, F, 2.45f), yaw = 0f,
            riddle = "Riddle 2: I'm covered in papers pinned up for everyone to read. Look on the floor below me!",
            hint = "Riddle 1 means the SCHOOL BELL, high up on the veranda. The note is on the floor under it." },
        new TrailProps.Clue { place = "below the notice board", spot = new Vector3(1.8f, F, 2.55f), yaw = 0f,
            riddle = "Riddle 3: I stand tall and proud, and wave the school's colours up high. Look on my step!",
            hint = "Riddle 2 means the NOTICE BOARD on the veranda wall. The note is on the floor under it." },
        new TrailProps.Clue { place = "the flag pole", spot = new Vector3(2.4f, 0.2f, -2.5f), yaw = 30f,
            riddle = "Riddle 4: You climb up my ladder and WHOOSH down my back. Look where you land!",
            hint = "Riddle 3 means the FLAG POLE in front of the school. The note is on its step." },
        new TrailProps.Clue { place = "the bottom of the slide", spot = new Vector3(8.5f, 0f, -3.95f), yaw = 90f,
            riddle = "Last riddle: the treasure is where the watchman sits and keeps an eye on the gate. Look by his door!",
            hint = "Riddle 4 means the SLIDE. The note is at the bottom, where you land." },
    };

    public override string Title => "Mr. Kapoor's Riddle Trail";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "Mr. Kapoor, the principal, loves riddles! He has made a riddle trail through the school, with a treasure at the end.\n\n" +
        "Each riddle describes something at school without saying its name - think about what it DOES. Go there to find the next " +
        "riddle. The first one is on the bench on the veranda, right next to you.\n\nStuck? Read the riddle again (press N), or open the Hints.";
    public override string Question => "Can you solve Mr. Kapoor's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You solved every riddle! By the watchman's door is Mr. Kapoor's treasure: gold coins and a golden 'Riddle Master' badge with " +
        "your name on it. Mr. Kapoor says you're the cleverest detective in the whole school!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Kapoor, new Vector3(3.0f, F, 1.0f)),
        new CastSpot(SchoolPeople.Sharma, new Vector3(-4.0f, F, 1.0f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(0f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Priya, new Vector3(4.5f, 0f, -4.6f)),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SchoolPeople.Kapoor), "kapoor", "A good detective thinks before running! My first riddle is on the veranda bench.");
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "Think about what each thing DOES at school, and you'll find it.");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "I love riddles! Well... the easy ones.");
        Say(Person(scene, SchoolPeople.Priya), "priya", "If you get stuck, your notebook keeps every riddle you've found.");

        TrailProps.BuildHunt(scene.game, "School Riddle Hunt", false, Clues, "Riddle",
            new Vector3(9.7f, 0f, -12.3f), 90f, "Mr. Kapoor's treasure",
            "The last riddle means the WATCHMAN'S CABIN, by the gate. The treasure is right outside its door.", AddBadge);
    }

    // A golden "Riddle Master" badge
    static void AddBadge(Transform chest)
    {
        GameObject badge = Shapes.Part(PrimitiveType.Cylinder, "Badge Gold", new Vector3(0.05f, 0.25f, 0.03f), new Vector3(0.09f, 0.006f, 0.09f), new Color(1f, 0.8f, 0.25f), chest, false, 0.9f);
        Shapes.Glow(badge, new Color(0.35f, 0.27f, 0.05f));
    }
}
