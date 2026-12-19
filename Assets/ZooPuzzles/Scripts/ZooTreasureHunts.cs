using UnityEngine;

// The three treasure hunts of "Zoo Day Mysteries" (task puzzles, not mysteries), easy to a little harder:
//   ZooHuntPuzzle         - easy: the clues name the place, and the note being looked for glows
//   ZooHidingHuntPuzzle   - medium: "hiding words" (ON, UNDER, NEXT TO, IN FRONT OF, BEHIND), and the notes don't glow
//   ZooRiddleHuntPuzzle   - a little harder: friendly riddles about the animals
// Nobody did anything wrong, so nobody blushes at the end.

// ================= Easy =================

// Zoo puzzle 4: "Leo's Zoo Hunt"
public class ZooHuntPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ZooHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the bench by the fountain", spot = ZooBuilder.FountainBench + new Vector3(0f, ZooBuilder.BenchSeatY + 0.02f, 0.3f), yaw = 90f,
            riddle = "Clue 1: Go to the pool where the PENGUINS swim!",
            hint = "The first clue is on the bench next to the fountain." },
        new TrailProps.Clue { place = "the penguin pool", spot = new Vector3(8.2f, 0.005f, -1.1f), yaw = 0f,
            riddle = "Clue 2: Now find the tallest animals in the zoo, the GIRAFFES!",
            hint = "Clue 2 is on the grass by the PENGUIN POOL sign." },
        new TrailProps.Clue { place = "the giraffes", spot = new Vector3(3.3f, 0.005f, 11.75f), yaw = 180f,
            riddle = "Clue 3: Next, go to the GIFT SHOP and look on the counter!",
            hint = "Clue 3 is on the ground next to the GIRAFFES sign." },
        new TrailProps.Clue { place = "the gift shop", spot = ZooBuilder.GiftCounterTop + new Vector3(0.05f, 0.005f, 1.2f), yaw = -90f,
            riddle = "Last clue: the treasure is next to the big PHOTO BOARD with the tiger!",
            hint = "Clue 4 is on Mr. Gupta's counter in the gift shop." },
    };

    public override string Title => "Leo's Zoo Hunt";
    public override bool IsTask => true;
    public override string TaskCounterText => "Treasure hunt";
    public override string Story =>
        "Leo the zoo guide hid a treasure in the zoo!\n\nThe first clue is on the bench next to the fountain. Each " +
        "clue tells you where the next one is. Look for the glowing notes.";
    public override string Question => "Can you find Leo's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! A cuddly lion, a zoo sticker book and a JUNIOR ZOOKEEPER badge!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Leo, AtGate),
        new CastSpot(ZooPeople.Rohan, AtPenguins),
        new CastSpot(ZooPeople.Meera, AtFountainEast),
        new CastSpot(ZooPeople.Dadi, AtStatue),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, ZooPeople.Leo), "leo", "Welcome to the zoo! I hid a treasure for you. The first clue is on the bench by the fountain.");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "A treasure hunt at the zoo? Yes! Let's go!");
        Say(Person(scene, ZooPeople.Meera), "meera", "The note you need glows a little. Look carefully!");
        Say(Person(scene, ZooPeople.Dadi), "dadi", "Read each clue slowly, beta. It tells you where to go next.");

        TrailProps.BuildHunt(scene.game, "Zoo Hunt", true, Clues, "Clue",
            new Vector3(12.9f, 0f, 6.9f), -90f, "Leo's treasure",
            "The treasure is in front of the tiger photo board.", AddToyLion);
    }

    // A little cuddly lion and a gold badge
    static void AddToyLion(Transform chest)
    {
        ZooProps.Lion(chest, new Vector3(-0.06f, 0.24f, 0f), 0f, 0.18f, true, false, out _);
        GameObject badge = Shapes.Part(PrimitiveType.Cylinder, "Zookeeper Badge", new Vector3(0.1f, 0.25f, 0.02f), new Vector3(0.07f, 0.005f, 0.07f), ZooBuilder.SunYellow, chest, false, 0.9f);
        Shapes.Glow(badge, new Color(0.35f, 0.28f, 0.05f));
    }
}

// ================= Medium =================

// Zoo puzzle 15: "Mr. Gupta's Hiding Spots"
public class ZooHidingHuntPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ZooHidingHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "on the gift shop counter", spot = ZooBuilder.GiftCounterTop + new Vector3(0.05f, 0.005f, -1.2f), yaw = -90f,
            riddle = "Note 1: Look UNDER the bench by the duck pond!",
            hint = "The first note is on the gift shop counter." },
        new TrailProps.Clue { place = "under the duck pond bench", spot = ZooBuilder.DuckBench + new Vector3(0.35f, 0.005f, 0f), yaw = 0f,
            riddle = "Note 2: Now look NEXT TO the zoo map board!",
            hint = "Look on the ground under the bench in front of the duck pond." },
        new TrailProps.Clue { place = "next to the zoo map", spot = ZooBuilder.MapBoardSpot + new Vector3(0f, 0.005f, -1.3f), yaw = 0f,
            riddle = "Note 3: Next, look IN FRONT OF the door of the keeper's hut!",
            hint = "Look on the ground beside the big zoo map board." },
        new TrailProps.Clue { place = "in front of the hut door", spot = ZooBuilder.HutDoor + new Vector3(0f, 0.005f, -0.55f), yaw = 0f,
            riddle = "Note 4: Look BEHIND the tiger photo board!",
            hint = "Look on the ground in front of the door of Keeper Tara's hut." },
        new TrailProps.Clue { place = "behind the photo board", spot = ZooBuilder.PhotoBoardSpot + new Vector3(0.7f, 0.005f, 0f), yaw = 90f,
            riddle = "Last note: the treasure is UNDER the picnic table!",
            hint = "Walk round to the back of the tiger photo board." },
    };

    public override string Title => "Mr. Gupta's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Mr. Gupta hid a treasure! His notes use hiding words: on, under, next to, in front of and behind.\n\nRead " +
        "each note carefully. The notes don't glow this time. His first note is on his gift shop counter.";
    public override string Question => "Can you find Mr. Gupta's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Mr. Gupta's treasure: a cuddly monkey, a zoo cap and a bag of gummy animals!";

    public override CastSpot[] Cast => new[]
    {
        GuptaInShop,
        new CastSpot(ZooPeople.Leo, AtPenguins),
        new CastSpot(ZooPeople.Meera, AtElephants),
        new CastSpot(ZooPeople.Dad, AtFountain),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, ZooPeople.Gupta), "gupta", "I hid my notes with hiding words! The first one is on my counter. Good luck!");
        Say(Person(scene, ZooPeople.Leo), "leo", "UNDER and NEXT TO are different! Read every word carefully.");
        Say(Person(scene, ZooPeople.Meera), "meera", "Behind the photo board? I love that tiger!");
        Say(Person(scene, ZooPeople.Dad), "dad", "The little words tell you exactly where to look!");

        TrailProps.BuildHunt(scene.game, "Zoo Hiding Hunt", false, Clues, "Note",
            new Vector3(ZooBuilder.PicnicTableTop.x, 0f, ZooBuilder.PicnicTableTop.z), 0f, "Mr. Gupta's treasure",
            "Look on the ground under the picnic table, near the snack kiosk.", AddMonkey);
    }

    // A little cuddly monkey and an orange zoo cap
    static void AddMonkey(Transform chest)
    {
        ZooProps.Monkey(chest, new Vector3(-0.06f, 0.22f, 0f), 0f, 0.35f, out _);
        Shapes.Part(PrimitiveType.Sphere, "Zoo Cap", new Vector3(0.1f, 0.24f, 0f), new Vector3(0.12f, 0.07f, 0.12f), ZooPeople.CapOrange, chest, false, 0.3f);
    }
}

// ================= A little harder =================

// Zoo puzzle 19: "Keeper Tara's Animal Riddles"
public class ZooRiddleHuntPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ZooRiddleHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the bench by the fountain", spot = ZooBuilder.FountainBenchEast + new Vector3(0f, ZooBuilder.BenchSeatY + 0.02f, -0.3f), yaw = -90f,
            riddle = "Riddle 1: I'm black and white. I can't fly, but I swim very fast! Your next riddle is by my sign.",
            hint = "The first riddle is on the bench on the east side of the fountain." },
        new TrailProps.Clue { place = "the penguin sign", spot = new Vector3(8.2f, 0.005f, -1.1f), yaw = 0f,
            riddle = "Riddle 2: I have a trunk, but I don't pack my clothes in it! Find my sign.",
            hint = "Riddle 1 is the penguins. Look by the PENGUIN POOL sign." },
        new TrailProps.Clue { place = "the elephant sign", spot = new Vector3(-10.0f, 0.005f, 11.7f), yaw = 180f,
            riddle = "Riddle 3: I'm made of stone. I never move, and my name is Roary! The next riddle is in front of me.",
            hint = "Riddle 2 is the elephants. Look by the ELEPHANTS sign." },
        new TrailProps.Clue { place = "the lion statue", spot = ZooBuilder.StatueTop + new Vector3(0.8f, -0.795f, 0f), yaw = 90f,
            riddle = "Last riddle: I'm red, blue or green. I can talk, I copy what you say, and I sit on a perch! The treasure is next to my home.",
            hint = "Riddle 3 is Roary, the lion statue by the main path." },
    };

    public override string Title => "Keeper Tara's Animal Riddles";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "Keeper Tara made a riddle trail around the zoo!\n\nEach riddle is about something in the zoo. Work out what " +
        "it is, then go there to find the next riddle. The first one is on the bench on the east side of the fountain.";
    public override string Question => "Can you solve Keeper Tara's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You solved every riddle! Keeper Tara's treasure: a toy parrot, a bag of animal stickers and a SUPER ZOO " +
        "DETECTIVE certificate!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Tara, AtKeeperHut),
        new CastSpot(ZooPeople.Leo, AtGate),
        new CastSpot(ZooPeople.Rohan, AtLions),
        new CastSpot(ZooPeople.Mom, AtDuckPond),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, ZooPeople.Tara), "tara", "Riddle time! My first riddle is on the bench by the fountain. Think about each animal!");
        Say(Person(scene, ZooPeople.Leo), "leo", "Think about what makes each animal special, and you'll find it.");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "I love riddles! Well... the easy ones.");
        Say(Person(scene, ZooPeople.Mom), "mom", "If you get stuck, your notebook keeps every riddle you've found.");

        TrailProps.BuildHunt(scene.game, "Zoo Riddle Hunt", false, Clues, "Riddle",
            ZooBuilder.ParrotSpot + new Vector3(1.85f, 0f, -0.3f), 90f, "Keeper Tara's treasure",
            "The last riddle is the parrots. The treasure is next to the parrot perch.", AddParrot);
    }

    // A little toy parrot and a certificate
    static void AddParrot(Transform chest)
    {
        ZooProps.Parrot(chest, new Vector3(-0.06f, 0.22f, 0f), 0f, 0.5f, new Color(0.9f, 0.15f, 0.15f), new Color(0.15f, 0.4f, 0.9f));
        Shapes.Part(PrimitiveType.Cube, "Certificate", new Vector3(0.1f, 0.23f, 0f), new Vector3(0.12f, 0.004f, 0.09f), new Color(0.98f, 0.95f, 0.8f), chest, false, 0.1f);
    }
}
