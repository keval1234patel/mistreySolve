using UnityEngine;

// Zoo puzzle 20 (hard, TWO culprits): it's Ellie the baby elephant's birthday! Keeper Tara made a party cake for the
// visitors, but half of it was eaten before the party. Rohan and Dad sneaked "a tiny taste" (then another, and
// another) on the bench by the fountain. Six clues:
//   1. the cake on the feeding table, half gone, with a card "ELLIE'S PARTY at 3:00. Please don't touch!"
//   2. the keeper's notice board: "1:00 cake ready / 2:00 HALF GONE! / 3:00 party time" (times)
//   3. on the fountain bench: TWO plates with pink crumbs and TWO forks
//   4. a newspaper next to the plates, with cake crumbs on it (Dad reads the newspaper)
//   5. pink icing on Rohan's fingers
//   6. the trick: Meera has something pink too - but it's a strawberry ice lolly from the kiosk
// "Ask again": once the plates are found, Dad owns up for both of them.
// The player must pick BOTH Rohan and Dad.
public class EllieCakePuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "EllieCake/";

    static readonly Color Icing = new Color(1f, 0.6f, 0.78f);
    static readonly Color Sponge = new Color(0.95f, 0.85f, 0.6f);

    public override string Title => "Ellie's Birthday Cake";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "It's Ellie the baby elephant's birthday! Keeper Tara made a party cake for everyone, but half of it was " +
        "eaten before the party!\n\nWho ate the cake? Find all 6 clues and check the times. More than one person " +
        "may have done it!";

    public override string Question => "Who ate Ellie's party cake?";

    // Two people did it together, and the answer panel lets the player tick more than one name
    public override string Culprit => ZooPeople.Rohan;
    public override string[] Culprits => new[] { ZooPeople.Rohan, ZooPeople.Dad };
    public override bool AskForSeveralCulprits => true;

    public override string SolvedText =>
        "Correct! Rohan and Dad sneaked some of Ellie's party cake. They said sorry and helped Keeper Tara bake a new " +
        "one. Happy birthday, Ellie!";

    // A wrong answer explains what is missing or who did not do it
    public override string WrongTextForChoice(string[] chosen)
    {
        bool rohan = System.Array.IndexOf(chosen, ZooPeople.Rohan) >= 0;
        bool dad = System.Array.IndexOf(chosen, ZooPeople.Dad) >= 0;
        if (System.Array.IndexOf(chosen, ZooPeople.Tara) >= 0)
            return "Not Keeper Tara! She made the cake for the party.";
        if (System.Array.IndexOf(chosen, ZooPeople.Meera) >= 0)
            return "Not Meera! Her pink treat is an ice lolly, not cake.";
        if (rohan && !dad)
            return "You found one! But there are two plates. Whose newspaper is on the bench?";
        if (dad && !rohan)
            return "You found one! But there are two plates. Who has pink icing on his fingers?";
        return WrongText;
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Rohan, AtMonkeys),
        new CastSpot(ZooPeople.Dad, AtElephants),
        new CastSpot(ZooPeople.Meera, AtKiosk),
        new CastSpot(ZooPeople.Tara, AtKeeperHut),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        ZooBuilder.KeeperBoardText.text = "ELLIE'S PARTY\n1:00 cake ready\n2:00 HALF GONE!\n3:00 party time";
        ZooBuilder.HutClock.Set(2, 15);
        ZooBuilder.ShopClock.Set(2, 15);
        ZooBuilder.CarrotCrate.SetActive(false);
        BuildBirthdayDecorations();

        // What each person says (in ZooPuzzles/Resources/EllieCake)
        SuspectNPC dad = Person(scene, ZooPeople.Dad);
        Say(Person(scene, ZooPeople.Rohan), "rohan", "Cake? What cake? I've been at Monkey Island all afternoon.");
        Say(dad, "dad", "I was reading my newspaper by the elephants, from 1:00 to 2:00. Yes. Definitely by the elephants.");
        Say(Person(scene, ZooPeople.Meera), "meera", "I bought a strawberry ice lolly at the kiosk. It's pink and yummy!");
        Say(Person(scene, ZooPeople.Tara), "tara", "Half of Ellie's party cake is gone! It was ready at 1:00, and by 2:00 half of it was gone!");

        // The 6 clues (the Hints panel lists them in this order)
        BuildCakeClue();
        BuildBoardClue();
        ClueObject plates = BuildPlatesClue();
        BuildNewspaperClue();
        BuildIcingClue(scene);
        BuildLollyClue(scene);

        // "Ask again": once the plates are found, Dad owns up for both of them
        SayAgain(dad, plates, "dad_again", "Oh dear. You found our plates! Rohan and I just wanted a tiny taste. Then another tiny taste. Sorry, Tara!");
    }

    // A HAPPY BIRTHDAY ELLIE sign and balloons by the elephant yard (just for looks)
    static void BuildBirthdayDecorations()
    {
        CarnivalProps.SignOnPost(null, new Vector3(-6.6f, 0f, 11.8f), Vector3.back, 1.0f, new Vector2(1.6f, 0.5f), "HAPPY BIRTHDAY\nELLIE!", new Color(1f, 0.6f, 0.78f), Color.white, 0.13f);
        Color[] colours = { new Color(1f, 0.4f, 0.6f), new Color(0.3f, 0.6f, 1f), new Color(1f, 0.85f, 0.2f) };
        for (int i = 0; i < 3; i++)
            CarnivalProps.Balloon(null, new Vector3(-7.6f + i * 0.25f, 2.1f + (i % 2) * 0.2f, 11.9f), colours[i], 1.2f);
    }

    // One slice of cake (a wedge-shaped block, pointing at the middle) with pink icing and a cherry
    static void Slice(Transform parent, Vector3 middle, float angle)
    {
        Quaternion turn = Quaternion.Euler(0f, angle, 0f);
        Vector3 spot = middle + turn * new Vector3(0f, 0.06f, 0.075f);
        Shapes.Part(PrimitiveType.Cube, "Cake Slice", spot, new Vector3(0.09f, 0.12f, 0.15f), Sponge, new Vector3(0f, angle, 0f), parent, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Cake Icing", spot + new Vector3(0f, 0.065f, 0f), new Vector3(0.095f, 0.015f, 0.155f), Icing, new Vector3(0f, angle, 0f), parent, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Cherry", middle + turn * new Vector3(0f, 0.085f, 0.11f), Vector3.one * 0.025f, new Color(0.85f, 0.05f, 0.1f), parent, false, 0.8f);
    }

    // Clue 1: the cake on its stand, half gone, with the party card
    static void BuildCakeClue()
    {
        Transform clue = ClueAt("Clue - Half a Cake", ZooBuilder.KeeperTableTop + new Vector3(0.0f, 0f, 0f), new Vector3(1.2f, 0.5f, 0.65f));
        Shapes.Part(PrimitiveType.Cylinder, "Cake Stand", new Vector3(-0.2f, 0.02f, 0f), new Vector3(0.38f, 0.02f, 0.38f), Color.white, clue, false, 0.6f);
        for (int i = 0; i < 4; i++) // four of the eight slices are left
            Slice(clue, new Vector3(-0.2f, 0.04f, 0f), 180f + i * 45f);
        Blobs(clue, new Vector3(-0.15f, 0.045f, 0.08f), new Vector3(0.2f, 0f, 0.15f), 10, 0.02f, Sponge, 0.2f, 201);
        PaperNote(clue, new Vector3(0.3f, 0.002f, 0f), 0f, new Vector2(0.3f, 0.22f), "ELLIE'S PARTY\nat 3:00\nPlease don't\ntouch!", 0.026f);

        ClueBuilder.AddClue(clue.gameObject,
            "Half the cake is gone! The card says: ELLIE'S PARTY at 3:00. Please don't touch!",
            "Look at the cake on the feeding table by the keeper's hut.");
    }

    // Clue 2: the keeper's notice board, with the times
    static void BuildBoardClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Party Board", null, new Vector3(-7.9f, 1.35f, 4.65f), new Vector3(1.4f, 1.0f, 0.3f), Vector3.zero);
        ClueBuilder.AddClue(clue.gameObject,
            "The notice board says: 1:00 cake ready. 2:00 HALF GONE! It was eaten between 1:00 and 2:00.",
            "Read the notice board on the keeper's hut.");
    }

    // Clue 3: two plates with pink crumbs and two forks, on the fountain bench
    static ClueObject BuildPlatesClue()
    {
        Transform clue = ClueAt("Clue - Two Plates", ZooBuilder.FountainBench + new Vector3(0f, ZooBuilder.BenchSeatY, -0.35f), new Vector3(0.5f, 0.3f, 0.6f));
        for (int p = 0; p < 2; p++)
        {
            Vector3 plate = new Vector3(0f, 0.005f, -0.13f + p * 0.26f);
            Shapes.Part(PrimitiveType.Cylinder, "Paper Plate", plate, new Vector3(0.2f, 0.005f, 0.2f), Color.white, clue, false, 0.3f);
            Blobs(clue, plate + new Vector3(0f, 0.01f, 0f), new Vector3(0.1f, 0f, 0.1f), 8, 0.03f, p == 0 ? Icing : Sponge, 0.3f, 210 + p);
            Shapes.Part(PrimitiveType.Cube, "Fork Steel", plate + new Vector3(0.03f, 0.012f, 0f), new Vector3(0.015f, 0.006f, 0.15f), new Color(0.78f, 0.8f, 0.83f), new Vector3(0f, 30f - p * 60f, 0f), clue, false, 0.9f);
        }

        return ClueBuilder.AddClue(clue.gameObject,
            "On the bench by the fountain: 2 plates with pink cake crumbs and 2 forks. Two people ate cake here!",
            "Look on the bench by the fountain.");
    }

    // Clue 4: a newspaper on the same bench, with cake crumbs on it
    static void BuildNewspaperClue()
    {
        Transform clue = ClueAt("Clue - Crumby Newspaper", ZooBuilder.FountainBench + new Vector3(0f, ZooBuilder.BenchSeatY, 0.35f), new Vector3(0.5f, 0.3f, 0.6f));
        Transform paper = SchoolProps.FlatOn(clue, "Newspaper", new Vector3(0f, 0.004f, 0f), 90f);
        Shapes.Part(PrimitiveType.Cube, "Newspaper Sheet", new Vector3(0f, 0f, -0.001f), new Vector3(0.42f, 0.3f, 0.002f), new Color(0.9f, 0.9f, 0.86f), paper, false, 0.05f);
        SchoolProps.Write(paper, "ZOO NEWS", new Vector2(0f, 0.11f), 0.04f, Color.black);
        for (int line = 0; line < 4; line++)
            SchoolProps.Line(paper, new Vector2(-0.17f, 0.04f - line * 0.045f), new Vector2(0.17f, 0.04f - line * 0.045f), 0.012f, new Color(0.5f, 0.5f, 0.5f));
        Blobs(clue, new Vector3(0f, 0.012f, 0f), new Vector3(0.25f, 0f, 0.3f), 16, 0.03f, Icing, 0.3f, 220);

        ClueBuilder.AddClue(clue.gameObject,
            "A newspaper next to the plates, with pink cake crumbs on it! Who was reading a newspaper?",
            "Look on the bench by the fountain, next to the plates.");
    }

    // Clue 5: pink icing on Rohan's fingers
    static void BuildIcingClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, ZooPeople.Rohan, "Clue - Icing Fingers", Icing, 230);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has pink icing on his fingers! The cake has pink icing too.",
            "Look at everyone's hands.");
    }

    // Clue 6 (the trick): Meera's pink strawberry ice lolly
    static void BuildLollyClue(PuzzleScene scene)
    {
        Transform clue = InHand(scene, ZooPeople.Meera, "Clue - Ice Lolly");
        GameObject lolly = Shapes.Part(PrimitiveType.Capsule, "Ice Lolly", new Vector3(0f, 0.1f, -0.03f), new Vector3(0.05f, 0.07f, 0.03f), new Color(1f, 0.45f, 0.6f), clue, false, 0.6f);
        Shapes.Glow(lolly, new Color(0.25f, 0.08f, 0.12f));
        Shapes.Part(PrimitiveType.Cube, "Lolly Stick", new Vector3(0f, 0.02f, -0.03f), new Vector3(0.012f, 0.07f, 0.004f), new Color(0.9f, 0.8f, 0.6f), clue, false, 0.1f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera has something pink! But it's a strawberry ice lolly from the snack kiosk, not cake.",
            "Look at everyone's hands.");
    }
}
