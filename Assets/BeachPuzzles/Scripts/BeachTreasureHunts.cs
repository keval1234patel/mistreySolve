using UnityEngine;

// The three treasure hunts of "Beach Holiday Mysteries" (task puzzles, not mysteries), easy to a little harder:
//   BeachSeasideHuntPuzzle - easy: the clues name the place, and the note being looked for glows
//   BeachHidingHuntPuzzle  - medium: "hiding words" (UNDER, NEXT TO, ON, BEHIND), and the notes don't glow
//   BeachRiddleHuntPuzzle  - a little harder: friendly riddles about what things DO
// Nobody did anything wrong, so nobody blushes at the end.

// ================= Easy =================

// Beach puzzle 7: "Captain Pinto's Seaside Hunt"
public class BeachSeasideHuntPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "SeasideHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the picnic towel", spot = new Vector3(3.8f, 0.02f, 3.4f), yaw = 20f,
            riddle = "Clue 1: Go to the tall LIFEGUARD tower!",
            hint = "The first clue is on the blue picnic towel, under the family's umbrella." },
        new TrailProps.Clue { place = "the lifeguard tower", spot = new Vector3(0.55f, 0f, 6.1f), yaw = 0f,
            riddle = "Clue 2: Now find Captain Pinto's little ROWING BOAT on the sand!",
            hint = "Clue 2 is on the sand by the ladder of the lifeguard tower." },
        new TrailProps.Clue { place = "the rowing boat", spot = new Vector3(14.6f, 0f, 8.0f), yaw = 30f,
            riddle = "Clue 3: Next, look where the long wooden PIER begins!",
            hint = "Clue 3 is on the sand next to Captain Pinto's rowing boat." },
        new TrailProps.Clue { place = "the pier", spot = new Vector3(BeachBuilder.PierX, 0f, 5.75f), yaw = 90f,
            riddle = "Last clue: the treasure is by the colourful BEACH HUTS!",
            hint = "Clue 4 is on the sand at the start of the pier." },
    };

    public override string Title => "Captain Pinto's Seaside Hunt";
    public override bool IsTask => true;
    public override string TaskCounterText => "Treasure hunt";
    public override string Story =>
        "Ahoy! Captain Pinto buried a treasure on the beach!\n\nThe first clue is on the family's picnic towel. Each " +
        "clue tells you where the next one is. Look for the glowing notes.";
    public override string Question => "Can you find Captain Pinto's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! Gold coins, a shiny shell and a ship in a bottle!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Pinto, AtTheBoat),
        new CastSpot(BeachPeople.Rohan, InTheMiddleOfTheBeach),
        new CastSpot(BeachPeople.Meera, AtSandcastles),
        new CastSpot(BeachPeople.Dadi, AtPicnic),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, BeachPeople.Pinto), "pinto", "Ahoy! I buried a treasure for you. The first clue is on the picnic towel.");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "Real pirate treasure? Let's go!");
        Say(Person(scene, BeachPeople.Meera), "meera", "The note you need glows a little. Look carefully!");
        Say(Person(scene, BeachPeople.Dadi), "dadi", "Read each clue slowly, beta. It tells you where to go next.");

        TrailProps.BuildHunt(scene.game, "Seaside Hunt", true, Clues, "Clue",
            BeachBuilder.HutFront(3) + new Vector3(0f, 0f, 0.65f), 180f, "Captain Pinto's treasure",
            "The treasure is in front of the beach huts, near the promenade.", AddShipInBottle);
    }

    // A little ship in a bottle and a pink shell
    static void AddShipInBottle(Transform chest)
    {
        GameObject bottle = Shapes.Part(PrimitiveType.Capsule, "Ship Bottle Glass", new Vector3(-0.04f, 0.27f, 0.03f), new Vector3(0.06f, 0.09f, 0.06f), new Color(0.75f, 0.9f, 0.95f), new Vector3(0f, 0f, 90f), chest, false, 0.95f);
        Shapes.SeeThrough(bottle, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Ship Sail Paper", new Vector3(-0.04f, 0.28f, 0.03f), new Vector3(0.04f, 0.035f, 0.004f), Color.white, chest, false, 0.3f);
        BeachProps.Shell(chest, new Vector3(0.12f, 0.245f, 0.02f), new Color(1f, 0.75f, 0.8f), 30f);
    }
}

// ================= Medium =================

// Beach puzzle 8: "Kiran's Hiding Spots"
public class BeachHidingHuntPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BeachHidingHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the judges' table", spot = BeachBuilder.JudgesTableTop + new Vector3(-0.45f, 0f, -0.1f), yaw = 0f,
            riddle = "Note 1: Look UNDER the striped umbrella near the beach huts!",
            hint = "The first note is on the judges' table at the sandcastle contest." },
        new TrailProps.Clue { place = "under the umbrella", spot = new Vector3(-10.15f, 0.02f, 7.4f), yaw = 30f,
            riddle = "Note 2: Now look NEXT TO the rock pool by the big rocks!",
            hint = "Look in the shade of the red-and-white umbrella near the rocks." },
        new TrailProps.Clue { place = "next to the rock pool", spot = new Vector3(-13.95f, 0f, 6.4f), yaw = 0f,
            riddle = "Note 3: Next, look NEXT TO the cricket stumps nearest the promenade!",
            hint = "Look beside the little pool among the rocks, at the west end." },
        new TrailProps.Clue { place = "next to the cricket stumps", spot = BeachBuilder.NearStumps + new Vector3(-0.55f, 0f, 0f), yaw = 90f,
            riddle = "Note 4: Look ON the very end of the long pier!",
            hint = "Look beside the stumps nearest the promenade, at the east end." },
        new TrailProps.Clue { place = "the end of the pier", spot = new Vector3(BeachBuilder.PierX + 0.6f, BeachBuilder.PierDeckY, 32.5f), yaw = 0f,
            riddle = "Last note: the treasure is hidden BEHIND Uncle Joe's ice-cream van!",
            hint = "Walk to the far end of the pier, by its bench." },
    };

    public override string Title => "Kiran's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Kiran the lifeguard hid a treasure! Her notes use hiding words: under, next to, on and behind.\n\nRead each " +
        "note carefully. The notes don't glow this time. Her first note is on the judges' table.";
    public override string Question => "Can you find Kiran's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Kiran's treasure: a lifeguard whistle and gold coins!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
        new CastSpot(BeachPeople.Meera, AtSandcastles),
        new CastSpot(BeachPeople.Dad, OnPromenade),
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, BeachPeople.Kiran), "kiran", "I hid my notes with hiding words! The first one is on the judges' table.");
        Say(Person(scene, BeachPeople.Meera), "meera", "The end of the pier? That's a long walk - race you!");
        Say(Person(scene, BeachPeople.Dad), "dad", "Read every word. The little words tell you exactly where to look!");
        Say(Person(scene, BeachPeople.Joe), "joe", "Behind my van? Hmm, I wonder what's back there...");

        TrailProps.BuildHunt(scene.game, "Beach Hiding Hunt", false, Clues, "Note",
            BeachBuilder.VanSpot + new Vector3(0f, 0.03f, -1.6f), 0f, "Kiran's treasure",
            "Walk round to the back of the ice-cream van, by the railing.", AddWhistle);
    }

    // A red lifeguard whistle on a cord
    static void AddWhistle(Transform chest)
    {
        Shapes.Part(PrimitiveType.Capsule, "Whistle Paint", new Vector3(0.02f, 0.255f, 0.03f), new Vector3(0.03f, 0.04f, 0.03f), BeachPeople.LifeguardRed, new Vector3(0f, 0f, 90f), chest, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Whistle Cord", new Vector3(-0.08f, 0.248f, 0.03f), new Vector3(0.12f, 0.004f, 0.01f), Color.white, chest, false, 0.3f);
    }
}

// ================= A little harder =================

// Beach puzzle 13: "Uncle Joe's Riddle Trail"
public class BeachRiddleHuntPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BeachRiddleHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the promenade", spot = new Vector3(0.7f, 0.03f, -7.2f), yaw = 0f,
            riddle = "Riddle 1: I sit up high and keep an eye on everyone who swims. Look by my ladder!",
            hint = "The first riddle is on the promenade, right in front of you." },
        new TrailProps.Clue { place = "the lifeguard tower", spot = new Vector3(0.55f, 0f, 6.1f), yaw = 0f,
            riddle = "Riddle 2: I tell you when the sea comes in and when it goes out. Look at the foot of my post!",
            hint = "Riddle 1 is the lifeguard tower. Look by its ladder." },
        new TrailProps.Clue { place = "the tide board", spot = BeachBuilder.TideBoardFoot + new Vector3(0.3f, 0f, -0.2f), yaw = 0f,
            riddle = "Riddle 3: I have oars but no legs, and I carry a fisherman out to sea. Look beside me!",
            hint = "Riddle 2 is the tide board. Look at the foot of its post." },
        new TrailProps.Clue { place = "the rowing boat", spot = new Vector3(14.6f, 0f, 8.0f), yaw = 30f,
            riddle = "Riddle 4: I'm a long wooden path that walks out over the waves. Look where I begin!",
            hint = "Riddle 3 is Captain Pinto's rowing boat. Look beside it." },
        new TrailProps.Clue { place = "the pier", spot = new Vector3(BeachBuilder.PierX, 0f, 5.75f), yaw = 90f,
            riddle = "Last riddle: the treasure is where crabs and starfish hide in little pools among the rocks!",
            hint = "Riddle 4 is the pier. Look where it begins." },
    };

    public override string Title => "Uncle Joe's Riddle Trail";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "Uncle Joe made a riddle trail with a treasure at the end!\n\nEach riddle describes something at the beach. " +
        "Think about what it does, then go there to find the next riddle. The first one is right in front of you.";
    public override string Question => "Can you solve Uncle Joe's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You solved every riddle! Uncle Joe's treasure: gold coins and a golden ice-cream scoop!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
        new CastSpot(BeachPeople.Rohan, InTheMiddleOfTheBeach),
        new CastSpot(BeachPeople.Kiran, AtWaterEdge),
        new CastSpot(BeachPeople.Mom, AtPicnic),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, BeachPeople.Joe), "joe", "Riddle time! My first riddle is on the promenade, right by your feet.");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "I'm good at riddles. Well... some riddles.");
        Say(Person(scene, BeachPeople.Kiran), "kiran", "Think about what each thing DOES on the beach, and you'll find it.");
        Say(Person(scene, BeachPeople.Mom), "mom", "If you get stuck, your notebook keeps every riddle you've found.");

        TrailProps.BuildHunt(scene.game, "Beach Riddle Hunt", false, Clues, "Riddle",
            new Vector3(-13.7f, 0f, 9.0f), -90f, "Uncle Joe's treasure",
            "The last riddle is the rock pools, at the west end. The treasure is next to them.", AddScoop);
    }

    // A golden ice-cream scoop
    static void AddScoop(Transform chest)
    {
        GameObject scoop = Shapes.Part(PrimitiveType.Sphere, "Scoop Gold", new Vector3(0.05f, 0.26f, 0.03f), new Vector3(0.06f, 0.04f, 0.06f), new Color(1f, 0.8f, 0.25f), chest, false, 0.9f);
        Shapes.Glow(scoop, new Color(0.35f, 0.27f, 0.05f));
        Shapes.Part(PrimitiveType.Cylinder, "Scoop Handle Gold", new Vector3(-0.05f, 0.255f, 0.03f), new Vector3(0.02f, 0.06f, 0.02f), new Color(1f, 0.8f, 0.25f), new Vector3(0f, 0f, 90f), chest, false, 0.9f);
    }
}
