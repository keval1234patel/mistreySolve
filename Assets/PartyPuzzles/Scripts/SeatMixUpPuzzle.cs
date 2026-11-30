using UnityEngine;

// Party puzzle 8 (medium): everyone's name cards at the party table have been swapped round!
// Mr. Mystico did it as a "Great Mix-Up" game: the new name cards are playing cards from his magic set,
// each with a gold star like the stars on his cape. Three clues point at him (his curly sign on the table,
// the playing-card name cards, his empty card box) and one is a trick: Priya's monitor badge on the table.
public class SeatMixUpPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "SeatMixUp/";

    static readonly Color StarGold = new Color(0.98f, 0.8f, 0.25f);
    static readonly Color CardRed = new Color(0.8f, 0.1f, 0.15f);

    // The mixed-up seating (in the same seat order as PartyBuilder.TableSeats)
    static readonly string[] MixedUp = { "DADI", "AARAV", "MOM", "ROHAN", "PRIYA", "MEERA" };

    public override string Title => "The Great Seat Mix-Up";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Mom put a name card at every seat of the party table. But now all the names are in the wrong places - " +
        "Meera is sitting next to Rohan, and Dadi is in the birthday girl's seat!\n\n" +
        "Who mixed them up? Find all 4 clues - but be careful, one clue is a trick!";

    public override string Question => "Who mixed up the seats?";

    public override string Culprit => PartyPeople.Mystico;

    public override string SolvedText =>
        "Correct! Mr. Mystico made his own \"Great Mix-Up\" game: he wrote everyone's names on cards from his magic set " +
        "and stuck his gold stars on them. Ta-daa! Now everyone has to find their seat... if they can!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Priya: return "Not Priya! She left her badge on the table, but the new name cards are cards from a magic set.";
            case PartyPeople.Mom: return "Not Mom! She put out the right name cards - somebody swapped them.";
            case PartyPeople.Meera: return "Not Meera! She does NOT want to sit next to Rohan!";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Mystico, ByTheMagicCorner),
        new CastSpot(PartyPeople.Priya, DiningByArch),
        new CastSpot(PartyPeople.Mom, ByTheCake),
        new CastSpot(PartyPeople.Meera, ByTheTv),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        PartyBuilder.NameCards.gameObject.SetActive(false); // the usual paper name cards are gone

        // What each person says (in PartyPuzzles/Resources/SeatMixUp)
        Say(Person(scene, PartyPeople.Mystico), "mystico", "A mix-up at the table? How very... mysterious! Ha ha!");
        Say(Person(scene, PartyPeople.Priya), "priya", "I always make the seating plans at school. But I didn't make this one!");
        Say(Person(scene, PartyPeople.Mom), "mom", "I put the name cards out myself. Now everybody is in the wrong seat!");
        Say(Person(scene, PartyPeople.Meera), "meera", "I'm sitting next to Rohan? Nooo! Who did this?");

        // The 4 clues (the Hints panel lists them in this order)
        BuildSignClue();
        BuildPlayingCardsClue();
        BuildEmptyCardBoxClue();
        BuildBadgeClue();
    }

    // Clue 1: a curly, starry sign standing in the middle of the table
    static void BuildSignClue()
    {
        Vector3 spot = PartyBuilder.PartyTableTop + new Vector3(0.3f, 0.004f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Mix-Up Sign", null, spot, new Vector3(0.4f, 0.32f, 0.25f), new Vector3(0f, 0.13f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Sign Card", new Vector3(0f, 0.12f, 0f), new Vector3(0.32f, 0.22f, 0.006f), new Color(0.15f, 0.08f, 0.3f), new Vector3(-10f, 0f, 0f), clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Sign Stand", new Vector3(0f, 0.06f, 0.05f), new Vector3(0.1f, 0.12f, 0.006f), new Color(0.15f, 0.08f, 0.3f), new Vector3(30f, 0f, 0f), clue, false, 0.3f);
        Transform words = new GameObject("Sign Words").transform;
        words.SetParent(clue, false);
        words.localPosition = new Vector3(0f, 0.12f, -0.006f);
        words.localRotation = Quaternion.Euler(-10f, 0f, 0f);
        Shapes.Text(words, "~ THE GREAT ~\nMIX-UP!\nFind your seat...\nif you can! *", Vector3.zero, 0.028f, StarGold);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Sign Star", new Vector3(-0.14f + (i % 2) * 0.28f, 0.03f + (i / 2) * 0.19f, -0.01f), new Vector3(0.025f, 0.025f, 0.004f), StarGold, clue, false, 0.8f);

        ClueBuilder.AddClue(clue.gameObject,
            "A starry sign on the table says, in curly gold writing: \"~ THE GREAT MIX-UP! ~ Find your seat... if you can!\" It looks like a magic-show poster!",
            "Read the sign in the middle of the party table.");
    }

    // Clue 2: the new name cards are playing cards (with a red heart), each with a gold star sticker.
    // Every card can be clicked (each has its own small box), and they all give this one clue.
    static void BuildPlayingCardsClue()
    {
        Transform clue = new GameObject("Clue - Playing Card Name Cards").transform;
        for (int i = 0; i < PartyBuilder.TableSeats.Length; i++)
        {
            bool south = PartyBuilder.TableSeats[i].z < PartyBuilder.PartyTableTop.z;
            Vector3 spot = new Vector3(PartyBuilder.TableSeats[i].x - 0.15f, PartyBuilder.PartyTableTop.y + 0.004f, PartyBuilder.PartyTableTop.z + (south ? -0.5f : 0.5f));
            Transform box = ClueBuilder.MakeClueArea("Card Click Area", clue, spot, new Vector3(0.18f, 0.12f, 0.12f), new Vector3(0f, 0.05f, 0f));
            box.localRotation = Quaternion.LookRotation(south ? Vector3.forward : Vector3.back);
            PlayingCardNameCard(box, MixedUp[i]);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "The new name cards are PLAYING CARDS, like the ones magicians use! Each has a name written on it in gold, and a shiny gold star sticker.",
            "Look closely at the name cards. What are they made from?");
    }

    // One playing card standing up as a name card: white, with a red heart in the corners, a name and a gold star
    static void PlayingCardNameCard(Transform holder, string name)
    {
        Shapes.Part(PrimitiveType.Cube, "Playing Card", new Vector3(0f, 0.045f, 0f), new Vector3(0.09f, 0.09f, 0.003f), Color.white, new Vector3(-12f, 0f, 0f), holder, false, 0.4f);
        Transform face = new GameObject("Card Face").transform;
        face.SetParent(holder, false);
        face.localPosition = new Vector3(0f, 0.045f, -0.004f);
        face.localRotation = Quaternion.Euler(-12f, 0f, 0f);
        Shapes.Text(face, name, new Vector3(0f, -0.005f, 0f), 0.018f, new Color(0.8f, 0.6f, 0.15f));
        foreach (Vector2 corner in new[] { new Vector2(-0.032f, 0.03f), new Vector2(0.032f, -0.03f) })
            Shapes.Part(PrimitiveType.Sphere, "Heart", new Vector3(corner.x, corner.y, 0f), new Vector3(0.012f, 0.012f, 0.002f), CardRed, face, false);
        Shapes.Part(PrimitiveType.Sphere, "Gold Star Sticker", new Vector3(0.028f, 0.03f, -0.001f), new Vector3(0.016f, 0.016f, 0.002f), StarGold, face, false, 0.9f);
    }

    // Clue 3: Mr. Mystico's card box on his magic table - open and empty - with a sheet of gold star stickers
    static void BuildEmptyCardBoxClue()
    {
        Vector3 spot = PartyBuilder.MagicTableTop + new Vector3(-0.1f, 0f, 0.15f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Card Box", null, spot, new Vector3(0.3f, 0.12f, 0.3f), new Vector3(0f, 0.03f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Card Box", new Vector3(0f, 0.02f, 0f), new Vector3(0.07f, 0.04f, 0.1f), new Color(0.55f, 0.1f, 0.15f), clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Card Box Lid", new Vector3(0f, 0.05f, 0.06f), new Vector3(0.07f, 0.004f, 0.03f), new Color(0.55f, 0.1f, 0.15f), new Vector3(-60f, 0f, 0f), clue, false, 0.4f);
        Transform label = SchoolProps.FlatOn(clue, "Card Box Words", new Vector3(0f, 0.041f, 0f), 0f);
        SchoolProps.Write(label, "MYSTICO'S\nMAGIC\nCARDS", Vector2.zero, 0.011f, StarGold);
        Transform sheet = SchoolProps.FlatOn(clue, "Sticker Sheet", new Vector3(0.09f, 0.002f, -0.04f), 15f);
        Shapes.Part(PrimitiveType.Cube, "Sticker Sheet", new Vector3(0f, 0f, -0.001f), new Vector3(0.08f, 0.1f, 0.002f), Color.white, sheet, false);
        for (int i = 0; i < 9; i++)
        {
            if (i < 6) continue; // six stickers are already used
            Shapes.Part(PrimitiveType.Sphere, "Gold Star Sticker", new Vector3(-0.025f + (i % 3) * 0.025f, -0.03f + (i / 3) * 0.03f, -0.003f), new Vector3(0.016f, 0.016f, 0.002f), StarGold, sheet, false, 0.9f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "On Mr. Mystico's magic table: an empty box that says \"MYSTICO'S MAGIC CARDS\", and a sheet of gold star stickers with six stars missing - one for each name card!",
            "A magician's table has lots of secrets. What is empty there?");
    }

    // Clue 4 (the trick): Priya's monitor badge, left on the party table
    static void BuildBadgeClue()
    {
        Vector3 spot = PartyBuilder.PartyTableTop + new Vector3(-0.85f, 0.004f, 0.1f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Monitor Badge", null, spot, new Vector3(0.18f, 0.08f, 0.18f), new Vector3(0f, 0.02f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Monitor Badge", new Vector3(0f, 0.003f, 0f), new Vector3(0.07f, 0.003f, 0.07f), StarGold, clue, false, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Monitor Badge Middle", new Vector3(0f, 0.006f, 0f), new Vector3(0.05f, 0.002f, 0.05f), new Color(0.15f, 0.3f, 0.65f), clue, false, 0.6f);
        Transform words = SchoolProps.FlatOn(clue, "Badge Words", new Vector3(0f, 0.0075f, 0f), 0f);
        SchoolProps.Write(words, "MONITOR", Vector2.zero, 0.01f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "Priya's school MONITOR badge is lying on the party table. Priya loves organising things... did she organise the seats too?",
            "Somebody left something shiny on the party table. Whose is it?");
    }
}
