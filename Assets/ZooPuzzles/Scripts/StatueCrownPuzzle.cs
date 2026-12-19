using UnityEngine;

// Zoo puzzle 14 (medium): someone dressed up Roary, the stone lion statue, in a gold paper crown and a zoo T-shirt!
// Mr. Gupta did it, to show off the new things in his gift shop. Four clues:
//   1. Roary wearing the gold crown and a blue T-shirt that still has its price tag on
//   2. on the gift shop counter: an empty crown stand and an empty T-shirt hanger
//   3. a little sign by the statue: "CROWNS AND T-SHIRTS AT THE GIFT SHOP!" (an advert)
//   4. the trick: Rohan has a paper crown too - but his is RED, and Roary's is gold
// "Ask again": once the little sign is found, Mr. Gupta owns up.
public class StatueCrownPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "StatueCrown/";

    static readonly Color CrownGold = new Color(1f, 0.8f, 0.2f);
    static readonly Color ShirtBlue = new Color(0.25f, 0.55f, 0.95f);

    public override string Title => "The Lion Statue's Crown";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Someone put a gold paper crown and a T-shirt on Roary, the stone lion! Keeper Tara wants to know who did " +
        "it.\n\nFind all 4 clues. One clue may trick you!";

    public override string Question => "Who dressed up the lion statue?";

    public override string Culprit => ZooPeople.Gupta;

    public override string SolvedText =>
        "Correct! Mr. Gupta dressed up Roary to show off his new crowns and T-shirts. Keeper Tara says Roary must " +
        "stay a plain stone lion!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case ZooPeople.Rohan: return "Not Rohan! His crown is red, but Roary's crown is gold.";
            case ZooPeople.Tara: return "Not Keeper Tara! She wants to know who did it.";
            case ZooPeople.Dadi: return "Not Dadi! She only saw someone with a box. Who sells crowns and T-shirts?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        GuptaInShop,
        new CastSpot(ZooPeople.Rohan, AtKiosk),
        new CastSpot(ZooPeople.Tara, AtMapBoard),
        new CastSpot(ZooPeople.Dadi, AtFountain),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in ZooPuzzles/Resources/StatueCrown)
        SuspectNPC gupta = Person(scene, ZooPeople.Gupta);
        Say(gupta, "gupta", "Roary looks very smart in a crown, doesn't he? Ha ha! Ahem. I've been in my shop all morning.");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "I got a paper crown from the kiosk. Mine is red. Red is the best colour!");
        Say(Person(scene, ZooPeople.Tara), "tara", "Roary is a statue, not a coat hanger! Who dressed him up?");
        Say(Person(scene, ZooPeople.Dadi), "dadi", "I saw someone near the statue early this morning, carrying a box. I didn't see who.");

        // The 4 clues (the Hints panel lists them in this order)
        BuildStatueClue();
        BuildCounterClue();
        ClueObject advert = BuildAdvertClue();
        BuildRedCrownClue(scene);

        // "Ask again": once the little sign is found, Mr. Gupta owns up
        SayAgain(gupta, advert, "gupta_again", "Oh dear, you found my little sign! Yes, it was me. Roary is the best advert in the whole zoo!");
    }

    // A paper crown: a ring with five points (local to parent)
    static void Crown(Transform parent, Vector3 spot, float size, Color colour)
    {
        Transform crown = new GameObject("Paper Crown").transform;
        crown.SetParent(parent, false);
        crown.localPosition = spot;
        crown.localScale = Vector3.one * size;
        Shapes.Part(PrimitiveType.Cylinder, "Crown Band", Vector3.zero, new Vector3(0.3f, 0.05f, 0.3f), colour, crown, false, 0.8f);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f;
            Shapes.Part(PrimitiveType.Cube, "Crown Point", new Vector3(Mathf.Cos(a) * 0.14f, 0.09f, Mathf.Sin(a) * 0.14f), new Vector3(0.06f, 0.08f, 0.01f), colour, new Vector3(0f, -a * Mathf.Rad2Deg + 90f, 45f), crown, false, 0.8f);
            Shapes.Part(PrimitiveType.Sphere, "Crown Jewel", new Vector3(Mathf.Cos(a) * 0.151f, 0.0f, Mathf.Sin(a) * 0.151f), Vector3.one * 0.03f, i % 2 == 0 ? new Color(0.9f, 0.15f, 0.2f) : new Color(0.2f, 0.5f, 0.95f), crown, false, 0.9f);
        }
    }

    // Clue 1: Roary in a gold crown and a blue T-shirt with the price tag still on
    static void BuildStatueClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Dressed-up Lion", null, ZooBuilder.StatueTop + new Vector3(0f, 0.4f, 0f), new Vector3(1.2f, 0.9f, 1.6f), Vector3.zero);
        Vector3 head = ZooBuilder.StatueHead - clue.position;
        Crown(clue, head + new Vector3(-0.05f, 0.2f, 0f), 1f, CrownGold);
        // The T-shirt lies over his back like a blanket (his body runs east-west)
        GameObject shirt = Shapes.Part(PrimitiveType.Cube, "Lion T-shirt", new Vector3(-0.05f, 0.1f, 0f), new Vector3(0.6f, 0.08f, 0.52f), ShirtBlue, clue, false, 0.1f);
        Shapes.Glow(shirt, ShirtBlue * 0.1f);
        Transform words = SchoolProps.FlatOn(clue, "Shirt Words", new Vector3(-0.05f, 0.142f, 0f), -90f);
        SchoolProps.Write(words, "I LOVE ZOO", Vector2.zero, 0.05f, Color.white);
        Transform tag = SchoolProps.OnSurface(clue, "Price Tag", new Vector3(0.12f, 0.02f, -0.265f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Tag Card", new Vector3(0f, 0f, 0.001f), new Vector3(0.1f, 0.07f, 0.003f), Color.white, tag, false, 0.1f);
        SchoolProps.Write(tag, "Rs 300", Vector2.zero, 0.022f, new Color(0.8f, 0.1f, 0.1f)).transform.localPosition += new Vector3(0f, 0f, -0.002f);

        ClueBuilder.AddClue(clue.gameObject,
            "Roary the lion is wearing a gold crown and a T-shirt. The T-shirt still has its price tag on!",
            "Look at the lion statue by the main path.");
    }

    // Clue 2: on the gift shop counter: an empty crown stand and an empty T-shirt hanger
    static void BuildCounterClue()
    {
        Transform clue = ClueAt("Clue - Empty Stand", ZooBuilder.GiftCounterTop + new Vector3(0.05f, 0f, -1.0f), new Vector3(0.6f, 0.7f, 0.9f));
        Shapes.Part(PrimitiveType.Cylinder, "Crown Stand", new Vector3(0f, 0.15f, -0.2f), new Vector3(0.03f, 0.15f, 0.03f), new Color(0.6f, 0.4f, 0.25f), clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Stand Top", new Vector3(0f, 0.32f, -0.2f), new Vector3(0.12f, 0.05f, 0.12f), new Color(0.6f, 0.4f, 0.25f), clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Hanger Pole", new Vector3(0f, 0.25f, 0.2f), new Vector3(0.025f, 0.25f, 0.025f), new Color(0.7f, 0.7f, 0.72f), clue, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Empty Hanger", new Vector3(0f, 0.46f, 0.2f), new Vector3(0.02f, 0.02f, 0.3f), new Color(0.7f, 0.7f, 0.72f), clue, false, 0.8f);
        Transform card = SchoolProps.OnSurface(clue, "Stand Card", new Vector3(0.12f, 0.08f, -0.2f), Vector3.right);
        Shapes.Part(PrimitiveType.Cube, "Card", new Vector3(0f, 0f, 0.001f), new Vector3(0.2f, 0.12f, 0.003f), Color.white, card, false, 0.1f);
        SchoolProps.Write(card, "GOLD CROWNS\nRs 50", Vector2.zero, 0.025f, new Color(0.8f, 0.1f, 0.1f)).transform.localPosition += new Vector3(0f, 0f, -0.002f);

        ClueBuilder.AddClue(clue.gameObject,
            "On the gift shop counter: an empty GOLD CROWNS stand and an empty T-shirt hanger.",
            "Look at the gift shop counter.");
    }

    // Clue 3: a little sign stuck in the grass by the statue: an advert for the gift shop
    static ClueObject BuildAdvertClue()
    {
        Vector3 foot = ZooBuilder.StatueTop + new Vector3(0.75f, -0.8f, 0.85f);
        Transform clue = ClueAt("Clue - Little Sign", foot, new Vector3(0.6f, 0.8f, 0.4f));
        Shapes.Part(PrimitiveType.Cylinder, "Sign Stick", new Vector3(0f, 0.25f, 0f), new Vector3(0.025f, 0.25f, 0.025f), ZooProps.Wood, clue, false, 0.2f);
        Transform board = CarnivalProps.Sign(clue, new Vector3(0f, 0.55f, 0f), Vector3.right, new Vector2(0.5f, 0.3f), "", ZooBuilder.SunYellow, Color.black, 0.04f);
        SchoolProps.Write(board, "CROWNS AND\nT-SHIRTS AT THE\nGIFT SHOP!", Vector2.zero, 0.04f, new Color(0.7f, 0.1f, 0.1f));

        return ClueBuilder.AddClue(clue.gameObject,
            "A little sign by the statue: CROWNS AND T-SHIRTS AT THE GIFT SHOP! Someone wants people to buy them.",
            "Look at the grass next to the lion statue.");
    }

    // Clue 4 (the trick): Rohan holding a RED paper crown
    static void BuildRedCrownClue(PuzzleScene scene)
    {
        Transform clue = InHand(scene, ZooPeople.Rohan, "Clue - Red Crown");
        Crown(clue, new Vector3(0f, 0.02f, -0.03f), 0.6f, new Color(0.9f, 0.15f, 0.15f));
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan is holding a paper crown. But his crown is RED, and Roary's crown is GOLD.",
            "Look at everyone's hands.");
    }
}
