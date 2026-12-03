using UnityEngine;

// The three treasure hunts of "Carnival Capers" (task puzzles, not mysteries), easy to a little harder:
//   CarnivalFunHuntPuzzle    - easy: the clues name the place, and the note being looked for glows
//   CarnivalHidingHuntPuzzle - medium: "hiding words" (UNDER, BEHIND, NEXT TO, ON), and the notes don't glow
//   CarnivalRiddleHuntPuzzle - a little harder: friendly riddles about what things DO
// Nobody did anything wrong, so nobody blushes at the end.

// ================= Easy =================

// Carnival puzzle 7: "Bubbles' Fun Hunt"
public class CarnivalFunHuntPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarnivalFunHunt/";

    public override string Title => "Bubbles' Fun Hunt";
    public override bool IsTask => true;
    public override string TaskCounterText => "Treasure hunt";
    public override string Story =>
        "Honk honk! Bubbles the Clown has hidden a treasure somewhere at the fair, and made a treasure hunt to find it.\n\n" +
        "The first clue is on the Lost & Found counter, near the entrance. Each clue is a little rolled-up note that tells you where " +
        "to find the next one. The note you're looking for glows softly.\n\nFollow all the clues to find the treasure!";
    public override string Question => "Can you find Bubbles' treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! By the big top is Bubbles' treasure: a red clown nose, a bag of sweets and gold coins! Bubbles honks his horn " +
        "three times - that means you're the best!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Bubbles, AtClownTent),
        new CastSpot(CarnivalPeople.Rohan, AtTheCrossroads),
        new CastSpot(CarnivalPeople.Meera, OnCrossPathEast),
        new CastSpot(CarnivalPeople.Dadi, AtTicketBooth),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "Honk honk! I hid a treasure! The first clue is on the Lost and Found counter.");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "A treasure hunt at the fair? This is the best night ever!");
        Say(Person(scene, CarnivalPeople.Meera), "meera", "The note you need glows a little. Look carefully!");
        Say(Person(scene, CarnivalPeople.Dadi), "dadi", "Read each clue slowly, beta. It tells you where to go next.");

        TrailProps.Clue[] clues =
        {
            new TrailProps.Clue { place = "the Lost & Found counter", spot = CarnivalBuilder.LostAndFound.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.LostAndFound, -0.5f)), yaw = 0f,
                riddle = "Clue 1: Go to the stall with the giant pink CANDY FLOSS!",
                hint = "The first clue is on the Lost & Found counter, near the entrance." },
            new TrailProps.Clue { place = "Auntie Rosa's counter", spot = CarnivalBuilder.RosasStall.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.RosasStall, 0.6f)), yaw = 0f,
                riddle = "Clue 2: Now find the CAROUSEL with the painted horses!",
                hint = "Clue 2 is on Auntie Rosa's candy floss counter." },
            new TrailProps.Clue { place = "the carousel", spot = new Vector3(-4.1f, 0f, 7.0f), yaw = 0f,
                riddle = "Clue 3: Next, look by the BIG WHEEL that goes round and round!",
                hint = "Clue 3 is on the ground by the carousel's control box, next to the path." },
            new TrailProps.Clue { place = "the Ferris wheel", spot = new Vector3(1.2f, 0.24f, 17.9f), yaw = 0f,
                riddle = "Last clue: the treasure is by Bubbles' big circus TENT!",
                hint = "Clue 4 is on the Ferris wheel's wooden platform." },
        };
        TrailProps.BuildHunt(scene.game, "Carnival Fun Hunt", true, clues, "Clue",
            CarnivalBuilder.TentDoor + new Vector3(0.6f, 0f, -0.9f), -90f, "Bubbles' treasure",
            "The treasure is by the doorway of Bubbles' big top (the striped circus tent).", AddClownNose);
    }

    // A red clown nose and a bag of sweets
    static void AddClownNose(Transform chest)
    {
        Shapes.Part(PrimitiveType.Sphere, "Clown Nose Paint", new Vector3(-0.06f, 0.27f, 0.03f), Vector3.one * 0.07f, new Color(0.95f, 0.1f, 0.1f), chest, false, 0.8f);
        Shapes.Part(PrimitiveType.Sphere, "Sweets Bag Paper", new Vector3(0.1f, 0.27f, 0.02f), new Vector3(0.12f, 0.07f, 0.1f), new Color(0.6f, 0.4f, 0.95f), chest, false, 0.6f);
    }
}

// ================= Medium =================

// Carnival puzzle 8: "Mr. Singh's Hiding Spots"
public class CarnivalHidingHuntPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarnivalHidingHunt/";

    public override string Title => "Mr. Singh's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Mr. Singh knows every corner of his fair - and he hid a treasure using hiding words: UNDER, BEHIND, NEXT TO and ON!\n\n" +
        "Every note tells you a place AND a hiding word, so read carefully. The notes don't glow this time. His first note is on the " +
        "ring toss counter.\n\nFollow all the notes to find the treasure!";
    public override string Question => "Can you find Mr. Singh's treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Behind the mirror maze is Mr. Singh's treasure: free ride tickets for the whole family, and " +
        "gold coins! Mr. Singh says you can ride the Ferris wheel first.";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Singh, AtMirrorMaze),
        new CastSpot(CarnivalPeople.Bubbles, AtPrizeStand),
        new CastSpot(CarnivalPeople.Rohan, AtTheCrossroads),
        new CastSpot(CarnivalPeople.Meera, OnCrossPathWest),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, CarnivalPeople.Singh), "singh", "I hid my notes with hiding words! The first one is on the ring toss counter.");
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "Under my balloon cart? Honk! Nobody looks there!");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "Behind means the other side. You have to walk round!");
        Say(Person(scene, CarnivalPeople.Meera), "meera", "Read every word. The little words tell you exactly where to look!");

        TrailProps.Clue[] clues =
        {
            new TrailProps.Clue { place = "the ring toss counter", spot = CarnivalBuilder.RingToss.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.RingToss, 0.4f)), yaw = 0f,
                riddle = "Note 1: Look UNDER Bubbles' balloon cart!",
                hint = "The first note is on the ring toss counter." },
            new TrailProps.Clue { place = "under the balloon cart", spot = CarnivalBuilder.CartSpot, yaw = 0f,
                riddle = "Note 2: Now look BEHIND the strongman bell tower - on the side away from the path!",
                hint = "UNDER the balloon cart means on the ground beneath its yellow box. Crouch down and look under it!" },
            new TrailProps.Clue { place = "behind the strongman bell", spot = new Vector3(4.55f, 0f, -4.6f), yaw = 0f,
                riddle = "Note 3: Next, look NEXT TO the gate of the goats' pen!",
                hint = "BEHIND the strongman bell means on its far side, away from the main path." },
            new TrailProps.Clue { place = "next to the goats' gate", spot = new Vector3(6.75f, 0f, 16.2f), yaw = 90f,
                riddle = "Note 4: Look ON the stool by Bubbles' tent!",
                hint = "NEXT TO the goats' gate means on the ground beside the petting zoo's gate." },
            new TrailProps.Clue { place = "on the stool", spot = CarnivalBuilder.TentStool + new Vector3(0f, 0.58f, 0f), yaw = 0f,
                riddle = "Last note: the treasure is hidden BEHIND the mirror maze!",
                hint = "ON the stool means on its seat. The stool is beside the doorway of Bubbles' big top." },
        };
        TrailProps.BuildHunt(scene.game, "Carnival Hiding Hunt", false, clues, "Note",
            new Vector3(9.6f, 0f, 11.75f), 90f, "Mr. Singh's treasure",
            "BEHIND the mirror maze means on its far side (the north side, towards the goats). Walk round it!", AddTickets);
    }

    // A fan of free ride tickets
    static void AddTickets(Transform chest)
    {
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Ticket Paper", new Vector3(-0.1f + i * 0.06f, 0.25f, 0.03f), new Vector3(0.05f, 0.004f, 0.09f), new Color(1f, 0.55f, 0.15f), new Vector3(0f, (i - 2) * 8f, 0f), chest, false, 0.3f);
    }
}

// ================= A little harder =================

// Carnival puzzle 13: "Auntie Rosa's Riddle Trail"
public class CarnivalRiddleHuntPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarnivalRiddleHunt/";

    public override string Title => "Auntie Rosa's Riddle Trail";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "Auntie Rosa loves riddles almost as much as candy floss! She has made a riddle trail round the fair, with a treasure at the end.\n\n" +
        "Each riddle describes something at the fair without saying its name - think about what it DOES. Go there to find the next " +
        "riddle. The first one is on her candy floss counter.\n\nStuck? Read the riddle again (press N), or open the Hints.";
    public override string Question => "Can you solve Auntie Rosa's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You solved every riddle! By the Lost & Found is Auntie Rosa's treasure: the biggest candy floss in the world, and gold coins! " +
        "Rosa says you're the cleverest visitor the fair has ever had.";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Rosa, AtRosasStall),
        new CastSpot(CarnivalPeople.Singh, AtTicketBooth),
        new CastSpot(CarnivalPeople.Dad, AtTheCrossroads),
        new CastSpot(CarnivalPeople.Dadi, OnCrossPathWest),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, CarnivalPeople.Rosa), "rosa", "Riddle time, sweetie! My first riddle is on my counter, next to the candy floss.");
        Say(Person(scene, CarnivalPeople.Singh), "singh", "Think about what each ride DOES, and you'll find it.");
        Say(Person(scene, CarnivalPeople.Dad), "dad", "If you get stuck, your notebook keeps every riddle you've found.");
        Say(Person(scene, CarnivalPeople.Dadi), "dadi", "Ooh, riddles! Read every word, beta - they're all hints.");

        TrailProps.Clue[] clues =
        {
            new TrailProps.Clue { place = "Auntie Rosa's counter", spot = CarnivalBuilder.RosasStall.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.RosasStall, 0.6f)), yaw = 0f,
                riddle = "Riddle 1: Hit me hard with a big hammer, and I'll make a bell go DING! Look at my feet, by the path!",
                hint = "The first riddle is on Auntie Rosa's candy floss counter." },
            new TrailProps.Clue { place = "the strongman bell", spot = new Vector3(3.05f, 0f, -4.6f), yaw = 0f,
                riddle = "Riddle 2: My horses go round and round but never get tired. Look by my control box!",
                hint = "Riddle 1 means the STRONGMAN BELL tower. The note is at its foot, on the path side." },
            new TrailProps.Clue { place = "the carousel", spot = new Vector3(-4.1f, 0f, 6.6f), yaw = 0f,
                riddle = "Riddle 3: Look into my walls and you'll see lots of YOU - just don't get lost! Look by my wall, next to the path!",
                hint = "Riddle 2 means the CAROUSEL. The note is on the ground by its control box." },
            new TrailProps.Clue { place = "the mirror maze", spot = new Vector3(6.25f, 0f, 7.6f), yaw = 0f,
                riddle = "Riddle 4: I go round and round so high that you can see the whole fair! Look on my platform!",
                hint = "Riddle 3 means the MIRROR MAZE. The note is on the ground by its wall, next to the path." },
            new TrailProps.Clue { place = "the Ferris wheel", spot = new Vector3(1.2f, 0.24f, 17.9f), yaw = 0f,
                riddle = "Last riddle: the treasure is where lost things wait for their owners. Look in front of its counter!",
                hint = "Riddle 4 means the FERRIS WHEEL. The note is on its wooden platform." },
        };
        TrailProps.BuildHunt(scene.game, "Carnival Riddle Hunt", false, clues, "Riddle",
            new Vector3(2.55f, 0f, -12.8f), 90f, "Auntie Rosa's treasure",
            "The last riddle means the LOST & FOUND tent, near the entrance. The treasure is in front of its counter.", AddCandyFloss);
    }

    // A giant candy floss on a stick
    static void AddCandyFloss(Transform chest)
    {
        CarnivalProps.CandyFloss(chest, new Vector3(0f, 0.3f, 0.02f), 0.6f, new Vector3(0f, 0f, 70f));
    }
}
