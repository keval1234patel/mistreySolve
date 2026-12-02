using UnityEngine;

// Party puzzle 6 (medium): Mr. Mystico's magic wand vanished just before his show.
// Rohan borrowed it to practise "The Vanishing Wand" trick from his magic book, and hid it under the sofa.
// Three clues point at him (his magic book, the silver magic sparkle from the wand's tips on his hand,
// the wand under the sofa) and one is a trick: GOLD glitter on Meera's hands. It looks like the wand's sparkle,
// but it comes from the thank-you card she made for Mr. Mystico - and the wand's sparkle is SILVER.
public class MagicWandPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "MagicWand/";

    static readonly Color MagicSilver = new Color(0.85f, 0.88f, 0.95f);   // the sparkle on the wand's tips
    static readonly Color CardGold = new Color(1f, 0.78f, 0.15f);          // the glitter on Meera's card (not the same!)

    public override string Title => "The Vanishing Magic Wand";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "The Great Mystico's magic show is about to start... but his magic wand has vanished! And this time, it wasn't a trick.\n\n" +
        "Who took it? Find all 4 clues - but be careful, one clue is a trick!";

    public override string Question => "Who took the magic wand?";

    public override string Culprit => PartyPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan borrowed the wand to practise \"The Vanishing Wand\" from his magic book - and he made it vanish " +
        "under the sofa! The silver magic sparkle on his hand gave him away.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Mystico: return "Not Mr. Mystico! A magician never loses his own wand on purpose. Who has silver sparkle on their hand?";
            case PartyPeople.Meera: return "Not Meera! Her glitter is GOLD, from the thank-you card she made. The wand's sparkle is SILVER - look again at whose hand is silver!";
            case PartyPeople.Dadi: return "Not Dadi! She saw someone near the sofa - but it wasn't her.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Mystico, ByTheMagicCorner),
        new CastSpot(PartyPeople.Rohan, DiningByArch),
        new CastSpot(PartyPeople.Meera, ByTheTv),
        new CastSpot(PartyPeople.Dadi, BySofa),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        PartyPeople.TakeWand(Person(scene, PartyPeople.Mystico)); // his hand is empty!

        // What each person says (in PartyPuzzles/Resources/MagicWand)
        Say(Person(scene, PartyPeople.Mystico), "mystico", "My magic wand has vanished! And not by magic - I would know!");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "Magic? I don't know any tricks. Pick a card... I mean, I didn't do it!");
        Say(Person(scene, PartyPeople.Meera), "meera", "Rohan has been reading a magic book all week.");
        Say(Person(scene, PartyPeople.Dadi), "dadi", "I saw somebody crawling near the sofa. Or was it the puppy?");

        // The 4 clues (the Hints panel lists them in this order)
        BuildMagicBookClue();
        BuildSparkleClue(scene);
        BuildWandUnderSofaClue();
        BuildGoldGlitterClue(scene);
    }

    // Clue 1: Rohan's magic book, open on the armchair at "The Vanishing Wand"
    static void BuildMagicBookClue()
    {
        Vector3 seat = PartyBuilder.ArmchairSeat + new Vector3(0f, 0.105f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Magic Book", null, seat, new Vector3(0.45f, 0.15f, 0.4f), new Vector3(0f, 0.03f, 0f));
        string[] lines = { "ROHAN'S MAGIC BOOK", "", "Trick 7:", "The Vanishing Wand!", "1. Borrow a wand", "2. Hide it, quick!", "3. ABRACADABRA!" };
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.002f, 0f), 50f, new Color(0.2f, 0.15f, 0.45f), lines, 0.015f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "A magic book is open on the armchair. It says \"ROHAN'S MAGIC BOOK - Trick 7: The Vanishing Wand! 1. Borrow a wand. 2. Hide it, quick!\"",
            "Someone has been learning magic tricks. Look on the armchair.");
    }

    // Clue 2: silver magic sparkle (from the tips of the wand) all over Rohan's hand
    static void BuildSparkleClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, PartyPeople.Rohan, "Clue - Silver Sparkle", MagicSilver, 80, true);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's hand is covered in shiny silver sparkle - the same magic sparkle as on the tips of Mr. Mystico's wand!",
            "Magic wands leave sparkle behind. Look at everyone's hands.");
    }

    // Clue 3: the wand, pushed under the sofa (one end sticking out)
    static void BuildWandUnderSofaClue()
    {
        Vector3 spot = new Vector3(-5.85f, F + 0.012f, 4.75f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wand Under Sofa", null, spot, new Vector3(0.45f, 0.12f, 0.45f), new Vector3(0.1f, 0.04f, 0f));
        Transform wand = PartyProps.Wand(clue, Vector3.zero, 70f);
        SchoolProps.Blobs(wand, new Vector3(0f, 0.155f, 0f), new Vector3(0.03f, 0.03f, 0.03f), 5, 0.012f, MagicSilver, 0.9f, 81);

        ClueBuilder.AddClue(clue.gameObject,
            "The magic wand is hidden under the sofa, with just one end sticking out!",
            "Where could something small be hidden in the living room? Look low down.");
    }

    // Clue 4 (the trick): GOLD glitter on Meera's hand, and the glittery thank-you card she made for Mr. Mystico
    // on the TV unit. It looks like the wand's sparkle at first - but the wand's sparkle is SILVER.
    static void BuildGoldGlitterClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, PartyPeople.Meera, "Clue - Gold Glitter", CardGold, 90, true);

        // The card, lying on top of the TV unit (readable from the room), with gold glitter all over it
        Transform card = new GameObject("Thank You Card").transform;
        card.localPosition = new Vector3(-1.9f, F + 0.542f, 8.6f);
        SchoolProps.Note(card, Vector3.zero, 0f, new Vector2(0.26f, 0.18f), "THANK YOU\nMR. MYSTICO!", 0.026f, new Color(0.85f, 0.2f, 0.5f));
        SchoolProps.Blobs(card, new Vector3(0f, 0.004f, 0f), new Vector3(0.22f, 0.003f, 0.15f), 18, 0.008f, CardGold, 0.95f, 91);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's hand is covered in GOLD glitter! A glittery card she made is lying on the TV unit: \"THANK YOU MR. MYSTICO!\" Is gold glitter the same as the wand's sparkle?",
            "Look at everyone's hands. Is all the sparkle the same colour?");
    }
}
