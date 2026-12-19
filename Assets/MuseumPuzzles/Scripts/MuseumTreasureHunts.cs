using UnityEngine;

// The three treasure hunts of "Museum Mysteries" (task puzzles, not mysteries), easy to a little harder:
//   MuseumHuntPuzzle        - easy: the clues name the place, and the note being looked for glows
//   MuseumHidingHuntPuzzle  - medium: "hiding words" (ON, UNDER, NEXT TO, IN FRONT OF, BEHIND), and the notes don't glow
//   MuseumRiddleHuntPuzzle  - a little harder: friendly riddles about the museum's treasures
// Nobody did anything wrong, so nobody blushes at the end.

// ================= Easy =================

// Museum puzzle 4: "Nina's Museum Hunt"
public class MuseumHuntPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MuseumHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the bench in front of Rexy", spot = OnBench(MuseumBuilder.WestBench, new Vector3(0.3f, 0.02f, 0f)), yaw = 0f,
            riddle = "Clue 1: Go to the gold MUMMY CASE in the Egypt corner!",
            hint = "The first clue is on the bench on the left, in front of Rexy." },
        new TrailProps.Clue { place = "the mummy case", spot = MuseumBuilder.MummyFront + new Vector3(0f, 0.005f, 0f), yaw = -90f,
            riddle = "Clue 2: Now find the CROWNS AND JEWELS!",
            hint = "Clue 2 is on the floor in front of the mummy case." },
        new TrailProps.Clue { place = "the crown case", spot = MuseumBuilder.CrownCase + new Vector3(0f, 0.005f, -0.85f), yaw = 0f,
            riddle = "Clue 3: Next, go to the CAFE and look on the counter!",
            hint = "Clue 3 is on the floor in front of the crown's glass case." },
        new TrailProps.Clue { place = "the cafe counter", spot = MuseumBuilder.CafeCounterTop + new Vector3(0.05f, 0.005f, -1.2f), yaw = -90f,
            riddle = "Last clue: the treasure is next to the KNIGHT in shining armour!",
            hint = "Clue 4 is on the cafe counter." },
    };

    public override string Title => "Nina's Museum Hunt";
    public override bool IsTask => true;
    public override string TaskCounterText => "Treasure hunt";
    public override string Story =>
        "Nina the museum guide hid a treasure in the museum!\n\nThe first clue is on a bench in front of Rexy. Each " +
        "clue tells you where the next one is. Look for the glowing notes.";
    public override string Question => "Can you find Nina's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! A toy dinosaur, a museum sticker book and a JUNIOR EXPLORER badge!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Nina, AtDoor),
        new CastSpot(MuseumPeople.Rohan, AtJewels),
        new CastSpot(MuseumPeople.Meera, AtEgypt),
        new CastSpot(MuseumPeople.Dadi, AtCafe),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, MuseumPeople.Nina), "nina", "Welcome to the museum! I hid a treasure for you. The first clue is on a bench in front of Rexy.");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "A treasure hunt in a museum? Yes! Let's go!");
        Say(Person(scene, MuseumPeople.Meera), "meera", "The note you need glows a little. Look carefully!");
        Say(Person(scene, MuseumPeople.Dadi), "dadi", "Read each clue slowly, beta. It tells you where to go next.");

        TrailProps.BuildHunt(scene.game, "Museum Hunt", true, Clues, "Clue",
            MuseumBuilder.KnightSpot + new Vector3(-1.3f, 0f, -0.4f), 180f, "Nina's treasure",
            "The treasure is next to the knight in shining armour.", AddToyDino);
    }

    // A little toy dinosaur and a gold badge
    static void AddToyDino(Transform chest)
    {
        MuseumProps.ToyDino(chest, new Vector3(-0.06f, 0.18f, 0f), 90f, 0.3f, new Color(0.35f, 0.75f, 0.35f));
        GameObject badge = Shapes.Part(PrimitiveType.Cylinder, "Explorer Badge", new Vector3(0.1f, 0.25f, 0.02f), new Vector3(0.07f, 0.005f, 0.07f), MuseumBuilder.Gold, chest, false, 0.9f);
        Shapes.Glow(badge, new Color(0.35f, 0.28f, 0.05f));
    }
}

// ================= Medium =================

// Museum puzzle 15: "Mr. Das's Hiding Spots"
public class MuseumHidingHuntPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MuseumHidingHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "on the guard's desk", spot = MuseumBuilder.GuardDeskTop + new Vector3(-0.3f, 0.005f, 0.15f), yaw = 180f,
            riddle = "Note 1: Look UNDER a table in the cafe!",
            hint = "The first note is on Mr. Das's desk." },
        new TrailProps.Clue { place = "under the cafe table", spot = new Vector3(MuseumBuilder.CafeTableA.x + 0.3f, 0.005f, MuseumBuilder.CafeTableA.z + 0.25f), yaw = 0f,
            riddle = "Note 2: Now look NEXT TO the meteorite!",
            hint = "Look on the floor under the north table in the cafe." },
        new TrailProps.Clue { place = "next to the meteorite", spot = new Vector3(MuseumBuilder.MeteoriteTop.x + 0.75f, 0.005f, MuseumBuilder.MeteoriteTop.z), yaw = 0f,
            riddle = "Note 3: Next, look IN FRONT OF the mummy case!",
            hint = "Look on the floor beside the meteorite." },
        new TrailProps.Clue { place = "in front of the mummy case", spot = MuseumBuilder.MummyFront + new Vector3(0f, 0.005f, 0f), yaw = -90f,
            riddle = "Note 4: Look BEHIND the DINOSAUR FACTS poster!",
            hint = "Look on the floor in front of the mummy case." },
        new TrailProps.Clue { place = "behind the poster", spot = MuseumBuilder.PosterSpot + new Vector3(0f, 0.005f, 0.55f), yaw = 0f,
            riddle = "Last note: the treasure is UNDER the painting of the big mountain!",
            hint = "Walk round to the back of the DINOSAUR FACTS poster." },
    };

    public override string Title => "Mr. Das's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Mr. Das hid a treasure! His notes use hiding words: on, under, next to, in front of and behind.\n\nRead each " +
        "note carefully. The notes don't glow this time. His first note is on his desk, by the front doors.";
    public override string Question => "Can you find Mr. Das's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Mr. Das's treasure: a toy knight's helmet, a museum cap and a bag of dinosaur " +
        "sweets!";

    public override CastSpot[] Cast => new[]
    {
        DasAtDesk,
        new CastSpot(MuseumPeople.Nina, AtKnight),
        new CastSpot(MuseumPeople.Meera, AtJewels),
        new CastSpot(MuseumPeople.Dad, AtWestBench),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, MuseumPeople.Das), "das", "I hid my notes with hiding words! The first one is on my desk. Good luck!");
        Say(Person(scene, MuseumPeople.Nina), "nina", "UNDER and NEXT TO are different! Read every word carefully.");
        Say(Person(scene, MuseumPeople.Meera), "meera", "Behind the poster? I love the dinosaur facts!");
        Say(Person(scene, MuseumPeople.Dad), "dad", "The little words tell you exactly where to look!");

        TrailProps.BuildHunt(scene.game, "Museum Hiding Hunt", false, Clues, "Note",
            new Vector3(MuseumBuilder.MaxX - 0.6f, 0f, MuseumBuilder.PaintingSpots[1].z), -90f, "Mr. Das's treasure",
            "Look on the floor under THE BIG MOUNTAIN painting, in the art gallery.", AddHelmet);
    }

    // A little silver knight's helmet and a red museum cap
    static void AddHelmet(Transform chest)
    {
        Shapes.Part(PrimitiveType.Sphere, "Toy Helmet Metal", new Vector3(-0.06f, 0.24f, 0f), new Vector3(0.12f, 0.14f, 0.12f), new Color(0.8f, 0.82f, 0.86f), chest, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Museum Cap", new Vector3(0.1f, 0.24f, 0f), new Vector3(0.12f, 0.07f, 0.12f), MuseumBuilder.MuseumRed, chest, false, 0.3f);
    }
}

// ================= A little harder =================

// Museum puzzle 19: "Dr. Iyer's Museum Riddles"
public class MuseumRiddleHuntPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MuseumRiddleHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the bench in front of Rexy", spot = OnBench(MuseumBuilder.EastBench, new Vector3(-0.3f, 0.02f, 0f)), yaw = 0f,
            riddle = "Riddle 1: I'm very big and very old. I'm only bones now, but once I was the king of the dinosaurs! Find my sign.",
            hint = "The first riddle is on the bench on the right, in front of Rexy." },
        new TrailProps.Clue { place = "Rexy's sign", spot = MuseumBuilder.RexySignFoot + new Vector3(0f, 0.005f, -0.5f), yaw = 0f,
            riddle = "Riddle 2: I wear a suit of metal, but nobody is inside me! Look in front of me.",
            hint = "Riddle 1 is Rexy the T. rex. Look by his sign." },
        new TrailProps.Clue { place = "the knight", spot = new Vector3(MuseumBuilder.KnightSpot.x, 0.005f, MuseumBuilder.KnightSpot.z - 0.8f), yaw = 0f,
            riddle = "Riddle 3: I am a rock, but I fell from the sky, all the way from space! Look next to me.",
            hint = "Riddle 2 is the knight in armour. Look in front of him." },
        new TrailProps.Clue { place = "the meteorite", spot = new Vector3(MuseumBuilder.MeteoriteTop.x - 0.75f, 0.005f, MuseumBuilder.MeteoriteTop.z), yaw = 0f,
            riddle = "Last riddle: Kings and queens wear me on their heads. The treasure is next to my glass case!",
            hint = "Riddle 3 is the meteorite. Look next to it." },
    };

    public override string Title => "Dr. Iyer's Museum Riddles";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "Dr. Iyer made a riddle trail around the museum!\n\nEach riddle is about a treasure in the museum. Work out " +
        "what it is, then go there to find the next riddle. The first one is on the bench on the right, in front of Rexy.";
    public override string Question => "Can you solve Dr. Iyer's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You solved every riddle! Dr. Iyer's treasure: a toy crown, a book of museum stickers and a SUPER MUSEUM " +
        "DETECTIVE certificate!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Iyer, AtCafe),
        new CastSpot(MuseumPeople.Nina, AtDoor),
        new CastSpot(MuseumPeople.Rohan, AtGallery),
        new CastSpot(MuseumPeople.Mom, AtMummy),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "Riddle time! My first riddle is on a bench in front of Rexy. Think about each treasure!");
        Say(Person(scene, MuseumPeople.Nina), "nina", "Think about what makes each treasure special, and you'll find it.");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "I love riddles! Well... the easy ones.");
        Say(Person(scene, MuseumPeople.Mom), "mom", "If you get stuck, your notebook keeps every riddle you've found.");

        TrailProps.BuildHunt(scene.game, "Museum Riddle Hunt", false, Clues, "Riddle",
            MuseumBuilder.CrownCase + new Vector3(-1.1f, 0f, 0f), 90f, "Dr. Iyer's treasure",
            "The last riddle is the crown. The treasure is next to the crown's glass case.", AddCrown);
    }

    // A little toy crown and a certificate
    static void AddCrown(Transform chest)
    {
        MuseumProps.Crown(chest, new Vector3(-0.06f, 0.2f, 0f), 0.5f, "Toy Crown");
        Shapes.Part(PrimitiveType.Cube, "Certificate", new Vector3(0.1f, 0.23f, 0f), new Vector3(0.12f, 0.004f, 0.09f), new Color(0.98f, 0.95f, 0.8f), chest, false, 0.1f);
    }
}
