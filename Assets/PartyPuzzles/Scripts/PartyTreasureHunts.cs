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
        "Mom hid a birthday treasure!\n\nThe first clue is on the coffee table. Each clue tells you where the next one " +
        "is. Look for the glowing notes.";
    public override string Question => "Can you find Mom's party treasure?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found it! Party bags full of sweets and chocolate coins for every guest!";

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
        Say(Person(scene, PartyPeople.Dadi), "dadi", "Read each clue slowly, dear. It tells you where to go next.");

        TrailProps.BuildHunt(scene.game, "Party Game Hunt", true, Clues, "Clue",
            new Vector3(-4.85f, F, -1.05f), 180f, "Mom's party treasure",
            "The treasure is on the porch, next to the bench. Go out of the front door.", AddPartyBags);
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
            hint = "Look on the floor under the party table, from one end." },
        new TrailProps.Clue { place = "behind the sofa", spot = new Vector3(-6.83f, F, 4.3f), yaw = 0f,
            riddle = "Note 3: Next, look INSIDE the freezer!",
            hint = "Look over the top of the sofa, behind it." },
        new TrailProps.Clue { place = "inside the freezer", spot = PartyBuilder.FreezerSpot + new Vector3(-0.05f, 0.1f, 0f), yaw = 90f, // side-on, so its whole length shows from the front
            riddle = "Note 4: Look ON TOP of the sideboard, between the snack bowls!",
            hint = "Look at the bottom of the open freezer." },
        new TrailProps.Clue { place = "on top of the sideboard", spot = PartyBuilder.SideboardTop + new Vector3(-0.25f, 0f, 0f), yaw = 90f,
            riddle = "Last note: the treasure is hidden NEXT TO the big flower pot in the front garden!",
            hint = "Look on top of the long cupboard, between the bowls." },
    };

    public override string Title => "Aarav's Hiding Spots";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Hiding spots found";
    public override string Story =>
        "Aarav hid a surprise for Meera! His notes use hiding words: under, behind, inside, on top and next " +
        "to.\n\nRead each note carefully. His first note is on the TV unit.";
    public override string Question => "Can you find Aarav's surprise?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "You found every hiding spot! Aarav's surprise was a new football and gold coins.";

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
            "The treasure is next to the big flower pot in the front garden.", AddFootball);

        // Note 3 is stuck standing up in the gap between the sofa's back and the wall, its top poking up over the
        // sofa (lying on the floor back there, the sofa hid it completely)
        // (it is hidden until note 2 is found, so GameObject.Find can't see it: look through all the notes)
        foreach (TrailStop note in Resources.FindObjectsOfTypeAll<TrailStop>())
            if (note.gameObject.scene.IsValid() && note.name == "Clue Note - behind the sofa")
                note.transform.SetPositionAndRotation(new Vector3(-6.83f, F + 0.98f, 4.3f), Quaternion.Euler(0f, 0f, 90f));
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
            hint = "The first riddle is on the armchair by the window." },
        new TrailProps.Clue { place = "in front of the speaker", spot = PartyBuilder.SpeakerSpot + new Vector3(0f, 0f, -0.45f), yaw = 90f,
            riddle = "Riddle 2: I'm as cold as ice, and I keep the ice cream frozen. Look on the floor in front of my door!",
            hint = "Riddle 1 is the music speaker by the TV. Look on the floor in front of it." },
        new TrailProps.Clue { place = "in front of the freezer", spot = PartyBuilder.FreezerSpot + new Vector3(-0.75f, 0f, -0.2f), yaw = 0f,
            riddle = "Riddle 3: Everyone sings to me today, and then they blow out my candles! Look on my table!",
            hint = "Riddle 2 is the freezer. Look on the floor in front of it." },
        new TrailProps.Clue { place = "the cake table", spot = PartyBuilder.CakeTableTop + new Vector3(0.45f, 0f, 0.15f), yaw = 0f,
            riddle = "Riddle 4: We're wrapped in shiny paper with bows on top, and nobody may peek inside until later! Look on the floor in front of us!",
            hint = "Riddle 3 is the birthday cake. The note is next to it." },
        new TrailProps.Clue { place = "in front of the presents", spot = new Vector3(6.0f, F, 2.2f), yaw = 90f,
            riddle = "Last riddle: the treasure waits where guests wipe their feet before they come in!",
            hint = "Riddle 4 is the presents. Look on the floor in front of their table." },
    };

    public override string Title => "The Great Mystico's Riddles";
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;
    public override bool IsTask => true;
    public override string TaskCounterText => "Riddles solved";
    public override string Story =>
        "The Great Mystico made a riddle trail with a treasure at the end!\n\nEach riddle describes something at the " +
        "party. Go there to find the next riddle. The first one is on the armchair.";
    public override string Question => "Can you solve the Great Mystico's riddles?";
    public override string Culprit => "Nobody"; // not a mystery: everyone just smiles at the end
    public override string SolvedText =>
        "Ta-daa! You solved every riddle! Mystico's treasure was a magic wand and sparkly gold coins.";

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
        Say(Person(scene, PartyPeople.Dadi), "dadi", "Think about what each thing DOES at a party, dear.");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "Riddles at a party? My brain is too full of cake!");
        Say(Person(scene, PartyPeople.Priya), "priya", "Your notebook keeps every riddle you've found. Press N!");

        TrailProps.BuildHunt(scene.game, "Party Riddle Hunt", false, Clues, "Riddle",
            new Vector3(PartyBuilder.FrontDoorX + 0.8f, F, -0.7f), 180f, "Mystico's treasure",
            "The last riddle is the door mat on the porch. The treasure is next to it.", AddWand);
    }

    // A little magic wand: black with white tips
    static void AddWand(Transform chest)
    {
        PartyProps.Wand(chest, new Vector3(0f, 0.25f, 0.02f), 80f);
    }
}
