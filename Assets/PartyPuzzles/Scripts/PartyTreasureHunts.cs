using UnityEngine;

// The three treasure hunts of "Mystery at the Birthday Party" (task puzzles, not mysteries), easy to a little harder:
//   PartyGameHuntPuzzle   - easy: the clues name the place, and the note being looked for glows
//   PartyHidingHuntPuzzle - medium: "hiding words" (UNDER, BEHIND, INSIDE, ON TOP, NEXT TO), and the notes don't glow
//   PartyRiddleHuntPuzzle - a little harder: friendly riddles about what things DO
// They are party games for Meera's birthday. Nobody did anything wrong, so nobody blushes at the end.

// ================= Easy =================

// Party puzzle 7: "Mom's Party Treasure Hunt"
public class PartyGameHuntPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PartyGameHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the coffee table", spot = PartyBuilder.CoffeeTableTop + new Vector3(-0.1f, 0f, 0f), yaw = 90f,
            riddle = "Clue 1: Go to the table where the big birthday CAKE is waiting!",
            hint = "The first clue is on the coffee table in front of the sofa." },
        new TrailProps.Clue { place = "the cake table", spot = PartyBuilder.CakeTableTop + new Vector3(0.45f, 0f, 0.15f), yaw = 0f,
            riddle = "Clue 2: Now find the table piled high with PRESENTS!",
            hint = "Clue 2 is on the cake table in the dining room, next to the cake." },
        new TrailProps.Clue { place = "the presents", spot = new Vector3(6.0f, F, 2.2f), yaw = 90f,
            riddle = "Clue 3: Next, look in the MAGIC corner, where the magician does his tricks!",
            hint = "Clue 3 is on the floor in front of the presents table." },
        new TrailProps.Clue { place = "the magic corner", spot = new Vector3(-5.3f, F + 0.01f, 7.4f), yaw = 30f,
            riddle = "Last clue: the treasure is out on the PORCH, by the bench!",
            hint = "Clue 4 is on the round red rug in the magic corner." },
    };

    public override string Title => "Mom's Party Treasure Hunt";
    public override bool IsTask => true;
    public override string TaskCounterText => "Treasure hunt";
    public override string Story =>
        "Party game time! Mom has hidden a treasure for Meera's birthday, with a trail of clues all round the house.\n\n" +
        "The first clue is on the coffee table in the living room. Each clue is a little rolled-up note that tells you where to " +
        "find the next one. The note you're looking for glows softly.\n\nFollow all the clues to find the treasure!";
    public override string Question => "Can you find Mom's party treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! On the porch is Mom's treasure: party bags full of sweets and gold chocolate coins for every guest. " +
        "Meera says it's the best party game ever!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Mom, ByTheTv),
        new CastSpot(PartyPeople.Meera, BySofa),
        new CastSpot(PartyPeople.Rohan, DiningByWindow),
        new CastSpot(PartyPeople.Dadi, ByTheCake),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, PartyPeople.Mom), "mom", "Party game time! I hid a treasure. The first clue is on the coffee table.");
        Say(Person(scene, PartyPeople.Meera), "meera", "A treasure hunt at MY party! The clue you need glows a little.");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "I bet it's near the cake. Everything good is near the cake!");
        Say(Person(scene, PartyPeople.Dadi), "dadi", "Read each clue slowly, beta. It tells you where to go next.");

        TrailProps.BuildHunt(scene.game, "Party Game Hunt", true, Clues, "Clue",
            new Vector3(-4.85f, F, -1.05f), 180f, "Mom's party treasure",
            "The treasure is out on the porch (go out of the front door), next to the bench.", AddPartyBags);
    }

    // Little paper party bags
    static void AddPartyBags(Transform chest)
    {
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Party Bag Paper", new Vector3(-0.12f + i * 0.12f, 0.29f, 0.03f), new Vector3(0.08f, 0.1f, 0.05f), PartyProps.PartyColors[i], chest, false, 0.4f);
    }
}

// ================= Medium =================

// Party puzzle 8: "Aarav's Hiding Spots"
public class PartyHidingHuntPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PartyHidingHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the TV unit", spot = new Vector3(-1.9f, F + 0.54f, 8.6f), yaw = 0f,
            riddle = "Note 1: Look UNDER the party table in the dining room!",
            hint = "The first note is on the TV unit, in the living room." },
        new TrailProps.Clue { place = "under the party table", spot = new Vector3(PartyBuilder.PartyTableTop.x, F, PartyBuilder.PartyTableTop.z), yaw = 90f,
            riddle = "Note 2: Now look BEHIND the sofa in the living room!",
            hint = "UNDER the party table means on the floor beneath it. Look in from one of its ends." },
        new TrailProps.Clue { place = "behind the sofa", spot = new Vector3(-6.83f, F, 4.3f), yaw = 0f,
            riddle = "Note 3: Next, look INSIDE the freezer!",
            hint = "BEHIND the sofa means in the gap between the sofa and the wall. Look over the top of the sofa!" },
        new TrailProps.Clue { place = "inside the freezer", spot = PartyBuilder.FreezerSpot + new Vector3(-0.05f, 0.1f, 0f), yaw = 0f,
            riddle = "Note 4: Look ON TOP of the sideboard, between the snack bowls!",
            hint = "INSIDE the freezer means at the very bottom of the open freezer, in the dining room." },
        new TrailProps.Clue { place = "on top of the sideboard", spot = PartyBuilder.SideboardTop + new Vector3(-0.25f, 0f, 0f), yaw = 90f,
            riddle = "Last note: the treasure is hidden NEXT TO the big flower pot in the front garden!",
            hint = "ON TOP of the sideboard means on the long cupboard against the dining-room wall, between the bowls." },
    };

    public override string Title => "Aarav's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Aarav has a birthday surprise for Meera, and he hid it using hiding words: UNDER, BEHIND, INSIDE, ON TOP and NEXT TO!\n\n" +
        "Every note tells you a place AND a hiding word, so read carefully. The notes don't glow this time. His first note is " +
        "on the TV unit in the living room.\n\nFollow all the notes to find the treasure!";
    public override string Question => "Can you find Aarav's surprise?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Next to the flower pot is Aarav's surprise: a brand-new football with a big bow, and gold " +
        "coins for everyone. Meera says it's her favourite present!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Aarav, BehindTheChairs),
        new CastSpot(PartyPeople.Priya, DiningByArch),
        new CastSpot(PartyPeople.Meera, BySofa),
        new CastSpot(PartyPeople.Dad, ByThePresents),
    };

    public override void Build(PuzzleScene scene)
    {
        PartyBuilder.OpenFreezer(75f); // a note is hidden inside it

        Say(Person(scene, PartyPeople.Aarav), "aarav", "I hid Meera's surprise with hiding words! The first note is on the TV unit.");
        Say(Person(scene, PartyPeople.Priya), "priya", "Read carefully! UNDER the table is not the same as ON the table.");
        Say(Person(scene, PartyPeople.Meera), "meera", "A surprise for me? Hurry, hurry!");
        Say(Person(scene, PartyPeople.Dad), "dad", "Behind the sofa? Look over the top of it!");

        TrailProps.BuildHunt(scene.game, "Party Hiding Hunt", false, Clues, "Note",
            PartyBuilder.BigPotSpot + new Vector3(0.65f, 0f, 0f), 90f, "Aarav's surprise",
            "The big flower pot is in the front garden, by the porch (go out of the front door). The treasure is next to it.", AddFootball);
    }

    // A small football with a bow on top
    static void AddFootball(Transform chest)
    {
        Shapes.Part(PrimitiveType.Sphere, "Football", new Vector3(0.05f, 0.3f, 0.02f), Vector3.one * 0.14f, Color.white, chest, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Gift Bow Ribbon", new Vector3(0.05f, 0.38f, 0.02f), new Vector3(0.08f, 0.04f, 0.05f), new Color(0.9f, 0.2f, 0.4f), chest, false, 0.5f);
    }
}

// ================= A little harder =================

// Party puzzle 13: "The Great Mystico's Riddles"
public class PartyRiddleHuntPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PartyRiddleHunt/";

    static readonly TrailProps.Clue[] Clues =
    {
        new TrailProps.Clue { place = "the armchair", spot = PartyBuilder.ArmchairSeat + new Vector3(0f, 0.1f, 0f), yaw = 50f,
            riddle = "Riddle 1: I make the music LOUD, but I can't sing a single note. Look on the floor right in front of me!",
            hint = "The first riddle is on the armchair, in the corner of the living room by the window." },
        new TrailProps.Clue { place = "in front of the speaker", spot = PartyBuilder.SpeakerSpot + new Vector3(0f, 0f, -0.45f), yaw = 90f,
            riddle = "Riddle 2: I'm as cold as ice, and I keep the ice cream frozen. Look on the floor in front of my door!",
            hint = "Riddle 1 means the music SPEAKER by the TV. The note is on the floor in front of it." },
        new TrailProps.Clue { place = "in front of the freezer", spot = PartyBuilder.FreezerSpot + new Vector3(-0.75f, 0f, -0.2f), yaw = 0f,
            riddle = "Riddle 3: Everyone sings to me today, and then they blow out my candles! Look on my table!",
            hint = "Riddle 2 means the FREEZER in the dining room. The note is on the floor in front of it." },
        new TrailProps.Clue { place = "the cake table", spot = PartyBuilder.CakeTableTop + new Vector3(0.45f, 0f, 0.15f), yaw = 0f,
            riddle = "Riddle 4: We're wrapped in shiny paper with bows on top, and nobody may peek inside until later! Look on the floor in front of us!",
            hint = "Riddle 3 means the birthday CAKE. The note is on its table, next to the cake." },
        new TrailProps.Clue { place = "in front of the presents", spot = new Vector3(6.0f, F, 2.2f), yaw = 90f,
            riddle = "Last riddle: the treasure waits where guests wipe their feet before they come in!",
            hint = "Riddle 4 means the PRESENTS. The note is on the floor in front of their table." },
    };

    public override string Title => "The Great Mystico's Riddles";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "The Great Mystico has a magical birthday riddle trail for you, with a treasure at the end!\n\n" +
        "Each riddle describes something at the party without saying its name - think about what it DOES. Go there to find the next " +
        "riddle. The first one is on the armchair in the living room.\n\nStuck? Read the riddle again (press N), or open the Hints.";
    public override string Question => "Can you solve the Great Mystico's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "Ta-daa! You solved every riddle! By the front door mat is Mystico's treasure: a real magic wand and gold coins that sparkle. " +
        "Mystico says you're a born magician!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Mystico, ByTheMagicCorner),
        new CastSpot(PartyPeople.Dadi, ByTheCake),
        new CastSpot(PartyPeople.Rohan, BehindTheChairs),
        new CastSpot(PartyPeople.Priya, DiningByWindow),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, PartyPeople.Mystico), "mystico", "Abracadabra! My first riddle waits on the armchair. Think, young detective, think!");
        Say(Person(scene, PartyPeople.Dadi), "dadi", "Think about what each thing DOES at a party, beta.");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "Riddles at a party? My brain is too full of cake!");
        Say(Person(scene, PartyPeople.Priya), "priya", "Your notebook keeps every riddle you've found. Press N!");

        TrailProps.BuildHunt(scene.game, "Party Riddle Hunt", false, Clues, "Riddle",
            new Vector3(PartyBuilder.FrontDoorX + 0.8f, F, -0.7f), 180f, "Mystico's treasure",
            "The last riddle means the DOOR MAT, outside the front door on the porch. The treasure is right next to it.", AddWand);
    }

    // A little magic wand: black with white tips
    static void AddWand(Transform chest)
    {
        PartyProps.Wand(chest, new Vector3(0f, 0.25f, 0.02f), 80f);
    }
}
