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
            hint = "The first clue is on the veranda bench next to you." },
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
        "Mrs. Sharma hid a treasure at school!\n\nThe first clue is on the veranda bench next to you. Each clue tells " +
        "you where the next one is. Look for the glowing notes.";
    public override string Question => "Can you find Mrs. Sharma's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! Gold star stickers and a medal for everyone in Class 5B!";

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
            "The treasure is in front of the bench under the big tree.", AddStars);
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
            hint = "The first note is on the veranda bench outside Class 5B." },
        new TrailProps.Clue { place = "on the tree seat", spot = new Vector3(-11.7f, 0.24f, -1.6f), yaw = 0f,
            riddle = "Note 2: Now look INSIDE the football goal near the school!",
            hint = "Look on the low wall round the tree, in the corner." },
        new TrailProps.Clue { place = "inside the football goal", spot = new Vector3(-1.45f, 0f, -7.25f), yaw = 90f,
            riddle = "Note 3: Next, look BEHIND the slide - by its ladder!",
            hint = "Look in the net of the goal nearest the flag pole." },
        new TrailProps.Clue { place = "behind the slide", spot = new Vector3(8.5f, 0f, -7.15f), yaw = 90f,
            riddle = "Note 4: Look NEXT TO the see-saw!",
            hint = "Look by the slide's ladder." },
        new TrailProps.Clue { place = "next to the see-saw", spot = new Vector3(5f, 0f, -9.6f), yaw = 0f,
            riddle = "Last note: the treasure is hidden NEXT TO the school gate!",
            hint = "Look on the ground next to the see-saw." },
    };

    public override string Title => "Gopal's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Gopal hid a treasure at school! His notes use hiding words: on, inside, behind and next to.\n\nRead each note " +
        "carefully. His first note is on the bench outside Class 5B.";
    public override string Question => "Can you find Gopal's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Gopal's treasure was gold coins and a shiny whistle.";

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
            "The treasure is next to the school gate, on the inside.", AddWhistle);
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
            hint = "The first riddle is on the veranda bench next to you." },
        new TrailProps.Clue { place = "below the school bell", spot = new Vector3(4.5f, F, 2.45f), yaw = 0f,
            riddle = "Riddle 2: I'm covered in papers pinned up for everyone to read. Look on the floor below me!",
            hint = "Riddle 1 is the school bell on the veranda. Look on the floor under it." },
        new TrailProps.Clue { place = "below the notice board", spot = new Vector3(1.8f, F, 2.55f), yaw = 0f,
            riddle = "Riddle 3: I stand tall and proud, and wave the school's colours up high. Look on my step!",
            hint = "Riddle 2 is the notice board. Look on the floor under it." },
        new TrailProps.Clue { place = "the flag pole", spot = new Vector3(2.4f, 0.2f, -2.5f), yaw = 30f,
            riddle = "Riddle 4: You climb up my ladder and WHOOSH down my back. Look where you land!",
            hint = "Riddle 3 is the flag pole. The note is on its step." },
        new TrailProps.Clue { place = "the bottom of the slide", spot = new Vector3(8.5f, 0f, -3.95f), yaw = 90f,
            riddle = "Last riddle: the treasure is where the watchman sits and keeps an eye on the gate. Look by his door!",
            hint = "Riddle 4 is the slide. Look at the bottom." },
    };

    public override string Title => "Mr. Kapoor's Riddle Trail";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "Mr. Kapoor, the principal, made a riddle trail with a treasure at the end!\n\nEach riddle describes something " +
        "at school. Go there to find the next riddle. The first one is on the veranda bench next to you.";
    public override string Question => "Can you solve Mr. Kapoor's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You solved every riddle! Mr. Kapoor's treasure was gold coins and a 'Riddle Master' badge.";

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
            "The last riddle is the watchman's cabin by the gate. The treasure is outside its door.", AddBadge);
    }

    // A golden "Riddle Master" badge
    static void AddBadge(Transform chest)
    {
        GameObject badge = Shapes.Part(PrimitiveType.Cylinder, "Badge Gold", new Vector3(0.05f, 0.25f, 0.03f), new Vector3(0.09f, 0.006f, 0.09f), new Color(1f, 0.8f, 0.25f), chest, false, 0.9f);
        Shapes.Glow(badge, new Color(0.35f, 0.27f, 0.05f));
    }
}
