using UnityEngine;

// Zoo puzzle 3 (easy): a sign at the duck pond says PLEASE DON'T FEED THE DUCKS BREAD - but someone did!
// Dadi fed them her bread (she didn't see the sign). Three clues: bread crumbs on the grass by the pond (and bread
// floating on the water), a paper BREAD bag on the duck bench next to a ball of knitting wool, and crumbs on Dadi's
// fingers. Dadi says she was knitting by the fountain - but her knitting is by the pond!
public class DuckBreadPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "DuckBread/";

    static readonly Color Bread = new Color(0.93f, 0.82f, 0.6f);

    public override string Title => "Who Fed the Ducks?";

    public override string Story =>
        "The sign at the duck pond says: PLEASE DON'T FEED THE DUCKS BREAD. But someone did! Now the ducks have " +
        "tummy aches.\n\nWho fed the ducks? Find all 3 clues.";

    public override string Question => "Who fed bread to the ducks?";

    public override string Culprit => ZooPeople.Dadi;

    public override string SolvedText =>
        "Correct! Dadi fed the ducks her bread. Keeper Tara gave her some proper duck food instead, and the ducks " +
        "quacked thank you!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case ZooPeople.Meera: return "Not Meera! She knows bread is bad for ducks, and her hands are clean.";
            case ZooPeople.Gupta: return "Not Mr. Gupta! He was in his gift shop all morning.";
            case ZooPeople.Dad: return "Not Dad! He only has his coffee. Who was knitting?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Dadi, AtFountain),
        new CastSpot(ZooPeople.Meera, AtPhotoBoard),
        GuptaInShop,
        new CastSpot(ZooPeople.Dad, AtDuckPond),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The sign by the pond
        CarnivalProps.SignOnPost(null, new Vector3(11.2f, 0f, 3.6f), Vector3.back, 0.9f, new Vector2(1.3f, 0.5f), "PLEASE DON'T FEED\nTHE DUCKS BREAD!", Color.white, new Color(0.8f, 0.15f, 0.15f), 0.1f);

        // What each person says (in ZooPuzzles/Resources/DuckBread)
        Say(Person(scene, ZooPeople.Dadi), "dadi", "I've been knitting by the fountain all morning, dear. Very quiet and peaceful.");
        Say(Person(scene, ZooPeople.Meera), "meera", "Poor ducks! Bread is bad for them. Keeper Tara says they should eat duck food.");
        Say(Person(scene, ZooPeople.Gupta), "gupta", "I've been in my gift shop all morning. Lots of visitors today!");
        Say(Person(scene, ZooPeople.Dad), "dad", "The ducks don't look very happy. I'd share my coffee, but ducks don't drink coffee.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildCrumbsClue();
        BuildBagClue();
        BuildCrumbyHandClue(scene);
    }

    // Clue 1: bread crumbs on the grass by the pond fence, and pieces of bread floating on the water
    static void BuildCrumbsClue()
    {
        Transform clue = ClueAt("Clue - Bread Crumbs", new Vector3(10.2f, 0f, 2.95f), new Vector3(1.4f, 0.25f, 0.8f));
        Blobs(clue, new Vector3(0f, 0.01f, 0f), new Vector3(1.1f, 0f, 0.5f), 30, 0.05f, Bread, 0.1f, 33);
        for (int i = 0; i < 6; i++) // a few bigger torn pieces of bread with brown crust
        {
            Vector3 p = new Vector3(-0.45f + i * 0.18f, 0.02f, Mathf.Sin(i * 2.4f) * 0.2f);
            Shapes.Part(PrimitiveType.Cube, "Bread Piece", p, new Vector3(0.09f, 0.03f, 0.07f), Bread, new Vector3(0f, i * 53f, 0f), clue, false, 0.1f);
            Shapes.Part(PrimitiveType.Cube, "Bread Crust", p + Quaternion.Euler(0f, i * 53f, 0f) * new Vector3(0f, 0f, 0.037f), new Vector3(0.09f, 0.032f, 0.012f), new Color(0.72f, 0.48f, 0.22f), new Vector3(0f, i * 53f, 0f), clue, false, 0.1f);
        }
        for (int i = 0; i < 9; i++) // bread floating on the pond
        {
            float a = Mathf.PI * (1.2f + i * 0.08f);
            Vector3 p = ZooBuilder.PondCentre + new Vector3(Mathf.Cos(a) * (1.0f + (i % 3) * 0.3f), 0.06f, Mathf.Sin(a) * (1.0f + (i % 3) * 0.3f));
            Shapes.Part(PrimitiveType.Cube, "Floating Bread", p, new Vector3(0.07f, 0.02f, 0.06f), Bread, new Vector3(0f, i * 37f, 0f), null, false, 0.1f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Bread crumbs on the grass by the pond, and bread floating on the water!",
            "Look at the ground next to the duck pond fence.");
    }

    // Clue 2: a paper BREAD bag on the duck bench, next to a ball of knitting wool and two knitting needles
    static void BuildBagClue()
    {
        Transform clue = ClueAt("Clue - Bread Bag", ZooBuilder.DuckBench + new Vector3(0f, ZooBuilder.BenchSeatY, 0f), new Vector3(1.3f, 0.35f, 0.5f));
        Transform bag = new GameObject("Bread Bag").transform;
        bag.SetParent(clue, false);
        bag.localPosition = new Vector3(-0.3f, 0.06f, 0f);
        bag.localRotation = Quaternion.Euler(0f, 0f, 90f); // lying on its side
        Shapes.Part(PrimitiveType.Cube, "Paper Bag", new Vector3(0f, 0f, 0f), new Vector3(0.12f, 0.28f, 0.16f), new Color(0.8f, 0.65f, 0.45f), bag, false, 0.1f);
        Transform label = SchoolProps.FlatOn(clue, "Bag Label", new Vector3(-0.3f, 0.123f, 0f), 0f);
        SchoolProps.Write(label, "BREAD", Vector2.zero, 0.05f, new Color(0.5f, 0.25f, 0.1f));
        Blobs(clue, new Vector3(-0.05f, 0.01f, 0.05f), new Vector3(0.2f, 0f, 0.15f), 10, 0.025f, Bread, 0.1f, 44);
        Shapes.Part(PrimitiveType.Sphere, "Wool Ball", new Vector3(0.3f, 0.06f, 0f), Vector3.one * 0.12f, new Color(0.95f, 0.45f, 0.65f), clue, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Knitting Needle", new Vector3(0.32f, 0.08f, side * 0.02f), new Vector3(0.008f, 0.12f, 0.008f), new Color(0.78f, 0.8f, 0.83f), new Vector3(70f, side * 25f, 0f), clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "An empty BREAD bag on the duck pond bench, next to some knitting! Who was knitting?",
            "Look on the bench in front of the duck pond.");
    }

    // Clue 3: bread crumbs on Dadi's fingers
    static void BuildCrumbyHandClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, ZooPeople.Dadi, "Clue - Crumby Fingers", Bread, 310);
        ClueBuilder.AddClue(clue.gameObject,
            "Dadi has bread crumbs on her fingers!",
            "Look at everyone's hands.");
    }
}
