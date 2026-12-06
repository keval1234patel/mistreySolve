using UnityEngine;

// The three treasure hunts of "Space Station Secrets" (task puzzles, not mysteries), easy to a little harder:
//   SpaceHuntPuzzle         - easy: the clues name the place, and the note being looked for glows
//   SpaceHidingHuntPuzzle   - medium: "hiding words" (ON, UNDER, NEXT TO, IN FRONT OF, BEHIND), and the notes don't glow
//   SpaceRiddleHuntPuzzle   - a little harder: friendly riddles about what things on the station DO
// Nobody did anything wrong, so nobody blushes at the end.

// ================= Easy =================

// Space puzzle 4: "Commander Asha's Space Hunt"
public class SpaceHuntPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "SpaceHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the bench by the window", spot = SpaceBuilder.ObservationBench + new Vector3(0.3f, SpaceBuilder.BenchSeatY + 0.02f, 0.05f), yaw = 0f,
            riddle = "Clue 1: Go to the table where a little EARTH spins in the air!",
            hint = "The first clue is on the bench in front of the big window." },
        new TrailProps.Clue { place = "the mission table", spot = SpaceBuilder.MissionTableTop + new Vector3(0.75f, 0.002f, 0f), yaw = 0f,
            riddle = "Clue 2: Now find Chef Marco's FOOD machine in the galley!",
            hint = "Clue 2 is on the round mission table, under the spinning hologram." },
        new TrailProps.Clue { place = "the food machine", spot = SpaceBuilder.GalleyTop(1.9f) + new Vector3(-0.05f, 0.002f, 0f), yaw = -90f,
            riddle = "Clue 3: Next, find where the space TOMATOES grow!",
            hint = "Clue 3 is on Chef Marco's counter, next to the food machine." },
        new TrailProps.Clue { place = "the space garden", spot = SpaceBuilder.TomatoSpots[1] + new Vector3(0.6f, 0.005f, 0.3f), yaw = 90f,
            riddle = "Last clue: the treasure is next to Bolt the robot's charging DOCK!",
            hint = "Clue 4 is on the floor in front of the tomato plants, in the space garden." },
    };

    public override string Title => "Commander Asha's Space Hunt";
    public override bool IsTask => true;
    public override string TaskCounterText => "Treasure hunt";
    public override string Story =>
        "Welcome to Star Base Seven! To say hello, Commander Asha has hidden a treasure somewhere on the station - and made a " +
        "treasure hunt to find it.\n\nThe first clue is on the bench in front of the big window. Each clue is a little rolled-up " +
        "note that tells you where to find the next one. The note you're looking for glows softly.\n\nFollow all the clues to find " +
        "the treasure!";
    public override string Question => "Can you find Commander Asha's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! By Bolt's dock is Commander Asha's treasure: a real astronaut badge, a packet of astronaut ice cream and a " +
        "glow-in-the-dark star map! Welcome to space, explorer!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Asha, AtControlDesk),
        new CastSpot(SpacePeople.Rohan, AtWindow),
        new CastSpot(SpacePeople.Meera, AtDiningTable),
        new CastSpot(SpacePeople.Dadi, InTheMiddle),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SpacePeople.Asha), "asha", "Welcome aboard! I hid a treasure for you. The first clue is on the bench by the big window.");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "A treasure hunt in SPACE? This is the best day ever!");
        Say(Person(scene, SpacePeople.Meera), "meera", "The note you need glows a little. Look carefully!");
        Say(Person(scene, SpacePeople.Dadi), "dadi", "Read each clue slowly, beta. It tells you where to go next.");

        TrailProps.BuildHunt(scene.game, "Space Hunt", true, Clues, "Clue",
            new Vector3(SpaceBuilder.RobotHome.x, 0f, SpaceBuilder.RobotHome.z - 1.1f), 180f, "Commander Asha's treasure",
            "The treasure is right next to Bolt's charging dock, between the dock and the wall.", AddBadge);
    }

    // An astronaut badge and a packet of astronaut ice cream
    static void AddBadge(Transform chest)
    {
        GameObject badge = Shapes.Part(PrimitiveType.Cylinder, "Astronaut Badge", new Vector3(-0.08f, 0.25f, 0.02f), new Vector3(0.07f, 0.005f, 0.07f), new Color(1f, 0.82f, 0.25f), chest, false, 0.9f);
        Shapes.Glow(badge, new Color(0.35f, 0.28f, 0.05f));
        Shapes.Part(PrimitiveType.Cube, "Ice Cream Packet", new Vector3(0.08f, 0.26f, 0.0f), new Vector3(0.1f, 0.02f, 0.14f), new Color(0.95f, 0.55f, 0.75f), chest, false, 0.6f);
    }
}

// ================= Medium =================

// Space puzzle 15: "Chef Marco's Hiding Spots"
public class SpaceHidingHuntPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "SpaceHidingHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "on the dining table", spot = SpaceBuilder.DiningTableTop + new Vector3(0f, 0.004f, -0.45f), yaw = -90f,
            riddle = "Note 1: Look UNDER the commander's chair!",
            hint = "The first note is on the dining table in the galley." },
        new TrailProps.Clue { place = "under the commander's chair", spot = SpaceBuilder.CaptainChair + new Vector3(0.15f, 0.005f, 0.1f), yaw = 0f,
            riddle = "Note 2: Now look NEXT TO Bolt the robot's charging dock!",
            hint = "UNDER the chair means on the floor beneath its seat. It's the blue chair in front of the control desk." },
        new TrailProps.Clue { place = "next to Bolt's dock", spot = new Vector3(SpaceBuilder.RobotHome.x - 0.85f, 0.005f, SpaceBuilder.RobotHome.z), yaw = 0f,
            riddle = "Note 3: Next, look IN FRONT OF the big round airlock door!",
            hint = "NEXT TO the dock means on the floor just beside Bolt's glowing charging pad." },
        new TrailProps.Clue { place = "in front of the airlock", spot = new Vector3(0.6f, 0.005f, SpaceBuilder.MinZ + 0.8f), yaw = 0f,
            riddle = "Note 4: Look BEHIND the tomato plants in the space garden!",
            hint = "IN FRONT OF the airlock means on the floor right in front of the big round door with yellow stripes." },
        new TrailProps.Clue { place = "behind the tomato plants", spot = new Vector3(-12.95f, 0.005f, 1.1f), yaw = 90f,
            riddle = "Last note: the treasure is UNDER the round mission table!",
            hint = "BEHIND the tomato plants means between the plant pots and the shelves against the wall." },
    };

    public override string Title => "Chef Marco's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Chef Marco has hidden a treasure round the station, using hiding words: ON, UNDER, NEXT TO, IN FRONT OF and BEHIND!\n\n" +
        "Every note tells you a place AND a hiding word, so read carefully. The notes don't glow this time. His first note is on " +
        "the dining table in the galley.\n\nFollow all the notes to find the treasure!";
    public override string Question => "Can you find Chef Marco's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Under the mission table is Chef Marco's treasure: his secret recipe for space pizza, a chef's " +
        "hat just your size, and a cupcake with a rocket on top!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Marco, AtGalley),
        new CastSpot(SpacePeople.Asha, AtTelescope),
        new CastSpot(SpacePeople.Meera, AtPods),
        new CastSpot(SpacePeople.Dad, AtWindow),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SpacePeople.Marco), "marco", "I hid my notes with hiding words! The first one is on the dining table. Buona fortuna - good luck!");
        Say(Person(scene, SpacePeople.Asha), "asha", "UNDER and ON are different! Read every word carefully.");
        Say(Person(scene, SpacePeople.Meera), "meera", "Behind the tomato plants? Mind you don't squash them!");
        Say(Person(scene, SpacePeople.Dad), "dad", "The little words tell you exactly where to look!");

        TrailProps.BuildHunt(scene.game, "Space Hiding Hunt", false, Clues, "Note",
            new Vector3(0f, 0f, -0.55f), 0f, "Chef Marco's treasure",
            "UNDER the mission table means on the floor beneath the round table, under the hologram.", AddCupcake);
    }

    // A cupcake with a little rocket on top
    static void AddCupcake(Transform chest)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Cupcake Case", new Vector3(0f, 0.26f, 0f), new Vector3(0.08f, 0.03f, 0.08f), new Color(0.3f, 0.5f, 0.9f), chest, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Cupcake Icing", new Vector3(0f, 0.3f, 0f), new Vector3(0.09f, 0.06f, 0.09f), new Color(1f, 0.75f, 0.85f), chest, false, 0.3f);
        Shapes.Part(PrimitiveType.Capsule, "Toy Rocket", new Vector3(0f, 0.36f, 0f), new Vector3(0.02f, 0.04f, 0.02f), Color.white, chest, false, 0.6f);
    }
}

// ================= A little harder =================

// Space puzzle 19: "Dr. Osei's Riddle Trail"
public class SpaceRiddleHuntPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "SpaceRiddleHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the bench by the window", spot = SpaceBuilder.ObservationBench + new Vector3(-0.4f, SpaceBuilder.BenchSeatY + 0.02f, 0.05f), yaw = 0f,
            riddle = "Riddle 1: I'm the planet with the shiny RINGS round my middle. Your next riddle is on the floor in front of my stand!",
            hint = "The first riddle is on the bench in front of the big window." },
        new TrailProps.Clue { place = "Saturn's stand", spot = SpaceBuilder.PlanetStandSpot(5) + new Vector3(0f, 0.005f, -0.45f), yaw = 0f,
            riddle = "Riddle 2: I'm cold inside, and I'm full of sweet treats that astronauts love to eat!",
            hint = "The planet with shiny rings = SATURN. It's on stand number 6, by the window." },
        new TrailProps.Clue { place = "the freezer", spot = new Vector3(SpaceBuilder.FreezerSpot.x - 0.8f, 0.005f, SpaceBuilder.FreezerSpot.z), yaw = 90f,
            riddle = "Riddle 3: I'm round and I'm heavy, and behind me is the way out into space. Never open me without a helmet!",
            hint = "Cold inside, full of sweet treats = the FREEZER of astronaut ice cream, in the galley." },
        new TrailProps.Clue { place = "the airlock", spot = new Vector3(-0.6f, 0.005f, SpaceBuilder.MinZ + 0.8f), yaw = 0f,
            riddle = "Last riddle: I beep and I bleep, I hover and float, and I sleep on a pad that glows! The treasure is right beside my pad.",
            hint = "Round, heavy, and the way out into space = the AIRLOCK door, in the middle of the south wall." },
    };

    public override string Title => "Dr. Osei's Riddle Trail";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "Dr. Osei loves riddles almost as much as he loves science, and he's made a riddle trail all round the station!\n\n" +
        "Each riddle describes something on Star Base Seven - what it looks like, or what it DOES. Work out what it is, and go and " +
        "find the next riddle there. His first riddle is on the bench by the big window.\n\nSolve all the riddles to find the treasure!";
    public override string Question => "Can you solve Dr. Osei's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You solved every riddle! Beside Bolt's dock is Dr. Osei's treasure: a real mini telescope, a moon-rock crystal and a " +
        "certificate that says \"SPACE SCIENTIST\" - with your name on it!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Osei, AtLab),
        new CastSpot(SpacePeople.Asha, AtControlDesk),
        new CastSpot(SpacePeople.Rohan, AtMissionTable),
        new CastSpot(SpacePeople.Mom, AtDiningTable),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SpacePeople.Osei), "osei", "Riddle time! My first riddle is on the bench by the big window. Think like a scientist!");
        Say(Person(scene, SpacePeople.Asha), "asha", "Think about what each thing DOES on the station, and you'll find it.");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "I love riddles! Well... the easy ones.");
        Say(Person(scene, SpacePeople.Mom), "mom", "If you get stuck, your notebook keeps every riddle you've found.");

        TrailProps.BuildHunt(scene.game, "Space Riddle Hunt", false, Clues, "Riddle",
            new Vector3(SpaceBuilder.RobotHome.x + 1.15f, 0f, SpaceBuilder.RobotHome.z), 90f, "Dr. Osei's treasure",
            "Beeps, bleeps, hovers and sleeps on a glowing pad = BOLT the robot. The treasure is right beside his charging dock.", AddTelescope);
    }

    // A little toy telescope and a sparkly crystal
    static void AddTelescope(Transform chest)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Mini Telescope", new Vector3(-0.05f, 0.27f, 0f), new Vector3(0.04f, 0.1f, 0.04f), Color.white, new Vector3(0f, 0f, 70f), chest, false, 0.6f);
        GameObject crystal = Shapes.Part(PrimitiveType.Sphere, "Moon Crystal", new Vector3(0.1f, 0.27f, 0f), new Vector3(0.05f, 0.07f, 0.05f), new Color(0.7f, 0.85f, 1f), chest, false, 0.95f);
        Shapes.Glow(crystal, new Color(0.2f, 0.3f, 0.4f));
    }
}
