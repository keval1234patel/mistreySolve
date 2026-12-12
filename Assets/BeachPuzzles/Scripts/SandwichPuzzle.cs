using UnityEngine;

// Beach puzzle 2 (easy): Mom's picnic sandwiches have vanished - and a box of WORMS was left in their place!
// Captain Pinto picked up the wrong blue box: he took the sandwiches to the pier as fishing bait, and left his bait
// box behind. Three clues: his bait box full of worms on the picnic towel, big rubber-boot prints from the picnic
// to the pier, and sandwiches in his bait bucket on the pier (one on his hook!).
public class SandwichPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "Sandwich/";

    static readonly Color BoxBlue = new Color(0.2f, 0.45f, 0.85f);
    static readonly Color WormPink = new Color(0.9f, 0.55f, 0.55f);
    static readonly Color BootPrint = new Color(0.68f, 0.56f, 0.4f);

    public override string Title => "The Seagull Sandwich Mystery";

    public override string Story =>
        "Mom's picnic sandwiches have vanished! In their place is a box of... worms!\n\nWho took the sandwiches? Find " +
        "all 3 clues.";

    public override string Question => "Who took Mom's sandwiches?";

    public override string Culprit => BeachPeople.Pinto;

    public override string SolvedText =>
        "Correct! Captain Pinto's blue bait box looks just like Mom's sandwich box. He took the wrong one! The fish " +
        "have been eating cheese sandwiches.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case BeachPeople.Mom: return "Not Mom! They were her own sandwiches.";
            case BeachPeople.Dadi: return "Not Dadi! Those boot prints are much too big for her.";
            case BeachPeople.Joe: return "Not Uncle Joe! He was selling ice cream all afternoon.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Pinto, OnThePier),
        new CastSpot(BeachPeople.Mom, AtPicnic),
        new CastSpot(BeachPeople.Dadi, AtBeachHuts),
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in BeachPuzzles/Resources/Sandwich)
        Say(Person(scene, BeachPeople.Pinto), "pinto", "Fishing is slow today. Mind you, the fish love my new bait. Best bait I've ever had!");
        Say(Person(scene, BeachPeople.Mom), "mom", "My sandwiches are gone! And look what was left in their place. Worms! Ugh!");
        Say(Person(scene, BeachPeople.Dadi), "dadi", "It must be those cheeky seagulls. One took my biscuit yesterday!");
        Say(Person(scene, BeachPeople.Joe), "joe", "Seagulls don't leave worms behind! Ha ha! Ice cream, anyone?");

        // The 3 clues (the Hints panel lists them in this order)
        BuildBaitBoxClue();
        BuildBootPrintsClue();
        BuildBaitBucketClue(scene);
    }

    // Clue 1: a blue box on the picnic towel, open, full of wriggly worms, with "BAIT - CAPT. PINTO" on it
    static void BuildBaitBoxClue()
    {
        Vector3 spot = BeachBuilder.PicnicSpot + new Vector3(0.5f, 0.012f, -0.9f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Box of Worms", null, spot, new Vector3(0.5f, 0.3f, 0.45f), new Vector3(0f, 0.1f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Bait Box Plastic", new Vector3(0f, 0.05f, 0f), new Vector3(0.3f, 0.1f, 0.2f), BoxBlue, clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Bait Box Lid", new Vector3(0f, 0.12f, -0.12f), new Vector3(0.3f, 0.02f, 0.2f), BoxBlue * 0.9f, new Vector3(-70f, 0f, 0f), clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Soil", new Vector3(0f, 0.095f, 0f), new Vector3(0.27f, 0.01f, 0.17f), new Color(0.3f, 0.22f, 0.15f), clue, false, 0.1f);
        for (int i = 0; i < 6; i++) // the wriggly worms
            Shapes.Part(PrimitiveType.Capsule, "Worm", new Vector3(-0.1f + i * 0.04f, 0.105f, -0.04f + (i % 3) * 0.04f), new Vector3(0.012f, 0.035f, 0.012f), WormPink, new Vector3(90f, i * 35f, 0f), clue, false, 0.6f);
        Transform label = SchoolProps.OnSurface(clue, "Bait Label", new Vector3(0f, 0.05f, 0.101f), Vector3.forward);
        SchoolProps.Write(label, "BAIT - CAPT. PINTO", Vector2.zero, 0.018f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "A blue box of worms says \"BAIT - CAPT. PINTO\". It looks just like Mom's sandwich box!",
            "Look on the picnic towel.");
    }

    // Clue 2: big rubber-boot prints with chunky treads, from the picnic towards the pier
    static void BuildBootPrintsClue()
    {
        Vector3 from = new Vector3(5.6f, 0f, 3.6f), to = new Vector3(7.7f, 0f, 5.9f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Rubber Boot Prints", null, (from + to) / 2f, new Vector3(2.4f, 0.2f, 2.6f), new Vector3(0f, 0.05f, 0f));
        CarnivalProps.FootPrints(clue, from - (from + to) / 2f, to - (from + to) / 2f, 6, 0.32f, 0.13f, BootPrint);
        CarnivalProps.FootPrints(null, to + new Vector3(0.2f, 0f, 0.3f), new Vector3(8.4f, 0f, 6.2f), 2, 0.32f, 0.13f, BootPrint);
        ClueBuilder.CoverTrail(clue, new[] { from, to, new Vector3(8.4f, 0f, 6.2f) }, 0.8f); // every part of the trail can be clicked

        ClueBuilder.AddClue(clue.gameObject,
            "Big rubber boot prints walk from the picnic towards the pier.",
            "Look at the sand between the picnic and the pier.");
    }

    // Clue 3: Captain Pinto's bait bucket on the pier, with Mom's sandwiches in it - and one on his hook!
    static void BuildBaitBucketClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, BeachPeople.Pinto, "Clue - Sandwiches in the Bucket", new Vector3(-0.45f, 0.2f, 0.3f), new Vector3(0.45f, 0.45f, 0.45f));
        CarnivalProps.Bucket(clue, new Vector3(0f, -0.2f, 0f), false);
        BeachProps.Sandwich(clue, new Vector3(0f, 0.06f, 0f), 30f, 1.2f);
        BeachProps.Sandwich(clue, new Vector3(0.04f, 0.04f, 0.05f), 75f, 1.2f);
        BeachProps.Sandwich(clue, new Vector3(0.18f, -0.19f, 0.12f), 10f, 1.2f); // one dropped on the deck

        ClueBuilder.AddClue(clue.gameObject,
            "Captain Pinto's bait bucket is full of Mom's sandwiches!",
            "Go up the pier. Look at Captain Pinto's things.");
    }
}
