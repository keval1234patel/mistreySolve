using UnityEngine;

// The three treasure hunts of "Mystery at the Railway Station" (task puzzles, not mysteries), easy to a little harder:
//   StationHuntPuzzle        - easy: the clues name the place, and the note being looked for glows
//   StationHidingHuntPuzzle  - medium: "hiding words" (ON, UNDER, NEXT TO, IN FRONT OF), and the notes don't glow
//   StationRiddleHuntPuzzle  - a little harder: friendly riddles about what things at the station DO
// Nobody did anything wrong, so nobody blushes at the end.

// ================= Easy =================

// Railway puzzle 4: "Mr. Bose's Station Hunt"
public class StationHuntPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "StationHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the bench under the clock", spot = RailwayBuilder.PlatformBenches[1] + new Vector3(0.25f, RailwayBuilder.BenchSeatY + 0.02f, 0.05f), yaw = 0f,
            riddle = "Clue 1: Go to the red machine that tells you how HEAVY you are!",
            hint = "The first clue is on the bench near the big station clock." },
        new TrailProps.Clue { place = "the weighing machine", spot = RailwayBuilder.WeighingMachineSpot + new Vector3(0f, 0.125f, 0.17f), yaw = 0f,
            riddle = "Clue 2: Now go to the window where people buy their TICKETS!",
            hint = "Clue 2 is on the red weighing machine, on the step where you stand." },
        new TrailProps.Clue { place = "the ticket window", spot = RailwayBuilder.TicketLedgeTop + new Vector3(0.3f, 0.002f, 0f), yaw = 0f,
            riddle = "Clue 3: Next, find Lata's CHAI stall!",
            hint = "Clue 3 is on the little shelf under the ticket window." },
        new TrailProps.Clue { place = "the chai counter", spot = RailwayBuilder.ChaiCounterTop + new Vector3(0.65f, 0.002f, 0.15f), yaw = 0f,
            riddle = "Last clue: the treasure is next to the red FIRE buckets!",
            hint = "Clue 4 is on Lata's chai counter." },
    };

    public override string Title => "Mr. Bose's Station Hunt";
    public override bool IsTask => true;
    public override string TaskCounterText => "Treasure hunt";
    public override string Story =>
        "The train is a little late, so Mr. Bose has made a treasure hunt all round the station!\n\n" +
        "The first clue is on the bench near the big station clock. Each clue is a little rolled-up note that tells you where to " +
        "find the next one. The note you're looking for glows softly.\n\nFollow all the clues to find the treasure!";
    public override string Question => "Can you find Mr. Bose's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! By the fire buckets is Mr. Bose's treasure: a shiny toy steam engine, a real railway badge and a bag of " +
        "sweets for the journey! Mr. Bose says you'd make a fine station master.";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Bose, AtOfficeDoor),
        new CastSpot(RailwayPeople.Rohan, AtCarriageDoor),
        new CastSpot(RailwayPeople.Meera, AtBookstall),
        new CastSpot(RailwayPeople.Dadi, InWaitingRoom),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, RailwayPeople.Bose), "bose", "The train is a little late, so I made a treasure hunt! The first clue is on the bench near the clock.");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "A treasure hunt at a railway station? Brilliant!");
        Say(Person(scene, RailwayPeople.Meera), "meera", "The note you need glows a little. Look carefully!");
        Say(Person(scene, RailwayPeople.Dadi), "dadi", "Read each clue slowly, beta. It tells you where to go next.");

        TrailProps.BuildHunt(scene.game, "Station Hunt", true, Clues, "Clue",
            RailwayBuilder.FireBucketsSpot + new Vector3(0f, 0f, 1.05f), 180f, "Mr. Bose's treasure",
            "The treasure is in front of the red fire buckets, at the east end of the station.", AddToyEngine);
    }

    // A little toy steam engine and a railway badge
    static void AddToyEngine(Transform chest)
    {
        Shapes.Part(PrimitiveType.Cube, "Toy Engine Paint", new Vector3(-0.05f, 0.27f, 0.02f), new Vector3(0.16f, 0.06f, 0.07f), new Color(0.1f, 0.4f, 0.25f), chest, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Toy Chimney Paint", new Vector3(0.0f, 0.32f, 0.02f), new Vector3(0.025f, 0.025f, 0.025f), new Color(0.05f, 0.05f, 0.05f), chest, false, 0.5f);
        GameObject badge = Shapes.Part(PrimitiveType.Cylinder, "Railway Badge", new Vector3(0.12f, 0.25f, 0.0f), new Vector3(0.06f, 0.004f, 0.06f), new Color(1f, 0.82f, 0.25f), chest, false, 0.9f);
        Shapes.Glow(badge, new Color(0.35f, 0.28f, 0.05f));
    }
}

// ================= Medium =================

// Railway puzzle 15: "Lata's Hiding Spots"
public class StationHidingHuntPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "StationHidingHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the ticket window", spot = RailwayBuilder.TicketLedgeTop + new Vector3(-0.3f, 0.002f, 0f), yaw = 0f,
            riddle = "Note 1: Look UNDER the middle bench in the waiting room!",
            hint = "The first note is on the little shelf under the ticket window." },
        new TrailProps.Clue { place = "under the waiting-room bench", spot = RailwayBuilder.WaitingBenches[1] + new Vector3(0f, 0.012f, 0.05f), yaw = 0f,
            riddle = "Note 2: Now look NEXT TO the luggage trolley, on the side nearest the train!",
            hint = "UNDER the bench means on the floor beneath the seat. It's the middle bench in the waiting room." },
        new TrailProps.Clue { place = "next to the trolley", spot = RailwayBuilder.TrolleySpot + new Vector3(0.2f, 0.005f, 0.85f), yaw = 0f,
            riddle = "Note 3: Next, look ON Lata's chai counter!",
            hint = "NEXT TO the trolley, on the train side: on the floor just north of the luggage trolley, at the west end of the platform." },
        new TrailProps.Clue { place = "on the chai counter", spot = RailwayBuilder.ChaiCounterTop + new Vector3(0.65f, 0.002f, 0.15f), yaw = 0f,
            riddle = "Note 4: Look IN FRONT OF the steam engine, under its big lamp!",
            hint = "ON the chai counter means right on top of Lata's counter, next to the samosas." },
        new TrailProps.Clue { place = "in front of the engine", spot = new Vector3(12.6f, 0.005f, 1.45f), yaw = 0f,
            riddle = "Last note: the treasure is right UNDER the big station clock!",
            hint = "IN FRONT OF the engine: walk east along the platform to the very front of Little Star, where its lamp is." },
    };

    public override string Title => "Lata's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Lata has hidden a treasure round the station, using hiding words: ON, UNDER, NEXT TO and IN FRONT OF!\n\n" +
        "Every note tells you a place AND a hiding word, so read carefully. The notes don't glow this time. Her first note is on the " +
        "little shelf under the ticket window.\n\nFollow all the notes to find the treasure!";
    public override string Question => "Can you find Lata's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Under the clock is Lata's treasure: a box of her special cardamom biscuits, a little brass bell " +
        "and a free glass of chai for everyone!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
        new CastSpot(RailwayPeople.Fernandes, AtEngineCab),
        new CastSpot(RailwayPeople.Meera, AtBookstall),
        new CastSpot(RailwayPeople.Dad, AtTimetable),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, RailwayPeople.Lata), "lata", "I hid my notes with hiding words! The first one is under the ticket window.");
        Say(Person(scene, RailwayPeople.Fernandes), "fernandes", "In front of my engine? Mind you don't step on my oil can!");
        Say(Person(scene, RailwayPeople.Meera), "meera", "UNDER and ON are different! Read every word carefully.");
        Say(Person(scene, RailwayPeople.Dad), "dad", "The little words tell you exactly where to look!");

        TrailProps.BuildHunt(scene.game, "Station Hiding Hunt", false, Clues, "Note",
            new Vector3(0.4f, 0f, -1.7f), 180f, "Lata's treasure",
            "UNDER the clock means on the platform floor right below the big hanging station clock.", AddBiscuits);
    }

    // A box of biscuits and a little brass bell
    static void AddBiscuits(Transform chest)
    {
        Shapes.Part(PrimitiveType.Cube, "Biscuit Box Paper", new Vector3(-0.06f, 0.27f, 0.02f), new Vector3(0.14f, 0.05f, 0.1f), new Color(0.9f, 0.3f, 0.25f), chest, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Brass Bell", new Vector3(0.1f, 0.27f, 0.0f), new Vector3(0.06f, 0.07f, 0.06f), new Color(0.95f, 0.75f, 0.3f), chest, false, 0.9f);
    }
}

// ================= A little harder =================

// Railway puzzle 19: "Mr. Fernandes's Riddle Trail"
public class StationRiddleHuntPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "StationRiddleHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the waiting room", spot = RailwayBuilder.WaitingBenches[0] + new Vector3(0.2f, RailwayBuilder.BenchSeatY + 0.02f, 0.05f), yaw = 0f,
            riddle = "Riddle 1: I'm a big green board, covered in TIMES and TRAIN names. Your next riddle is on the floor below me!",
            hint = "The first riddle is on a bench in the waiting room." },
        new TrailProps.Clue { place = "below the departures board", spot = RailwayBuilder.TimetableCentre + new Vector3(0.3f, -2.095f, 0.4f), yaw = 0f,
            riddle = "Riddle 2: Stand on me, and I'll tell you how HEAVY you are! I'm red, and I have a round face.",
            hint = "A big green board with times and trains = the DEPARTURES board. The riddle is on the floor below it." },
        new TrailProps.Clue { place = "the weighing machine", spot = RailwayBuilder.WeighingMachineSpot + new Vector3(0f, 0.125f, 0.17f), yaw = 0f,
            riddle = "Riddle 3: I'm full of SAND, but I'm not at the beach. I'm red, and I'm ready to help if there's ever a FIRE!",
            hint = "Something that tells you how heavy you are = the red weighing machine, by the ticket office." },
        new TrailProps.Clue { place = "the fire buckets", spot = RailwayBuilder.FireBucketsSpot + new Vector3(-0.4f, 0.005f, 0.75f), yaw = 0f,
            riddle = "Last riddle: I puff and I chuff, I'm green and I shine. My name's on my side, and I pull the whole line! The treasure is in front of me.",
            hint = "Full of sand, ready for a fire = the red FIRE buckets, at the east end of the station." },
    };

    public override string Title => "Mr. Fernandes's Riddle Trail";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "Mr. Fernandes the engine driver loves riddles, and he's made a riddle trail all round the station!\n\n" +
        "Each riddle describes something at the station - what it looks like, or what it DOES. Work out what it is, and go and find " +
        "the next riddle there. His first riddle is on a bench in the waiting room.\n\nSolve all the riddles to find the treasure!";
    public override string Question => "Can you solve Mr. Fernandes's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You solved every riddle! In front of Little Star is Mr. Fernandes's treasure: a real driver's cap, a pair of goggles and " +
        "a ticket to ride up front in the engine cab - with a grown-up!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Fernandes, AtEngineCab),
        new CastSpot(RailwayPeople.Bose, UnderTheClock),
        new CastSpot(RailwayPeople.Rohan, AtTrolley),
        new CastSpot(RailwayPeople.Mom, AtTicketOffice),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, RailwayPeople.Fernandes), "fernandes", "Riddle time! My first riddle is on a bench in the waiting room. Think hard!");
        Say(Person(scene, RailwayPeople.Bose), "bose", "Think about what each thing DOES at a station, and you'll find it.");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "I love riddles! Well... the easy ones.");
        Say(Person(scene, RailwayPeople.Mom), "mom", "If you get stuck, your notebook keeps every riddle you've found.");

        TrailProps.BuildHunt(scene.game, "Station Riddle Hunt", false, Clues, "Riddle",
            new Vector3(RailwayBuilder.EngineFrontX - 0.6f, 0f, 1.2f), 180f, "Mr. Fernandes's treasure",
            "Puffs and chuffs, green and shiny, pulls the whole train = the steam engine, Little Star. The treasure is on the platform in front of it.", AddDriverCap);
    }

    // A little blue driver's cap and a pair of goggles
    static void AddDriverCap(Transform chest)
    {
        Shapes.Part(PrimitiveType.Sphere, "Driver Cap Cloth", new Vector3(-0.05f, 0.27f, 0.02f), new Vector3(0.14f, 0.06f, 0.14f), RailwayPeople.OverallBlue, chest, false, 0.2f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Goggle Glass", new Vector3(0.1f + side * 0.03f, 0.26f, 0.0f), new Vector3(0.045f, 0.01f, 0.045f), new Color(0.6f, 0.8f, 0.9f), chest, false, 0.95f);
    }
}
