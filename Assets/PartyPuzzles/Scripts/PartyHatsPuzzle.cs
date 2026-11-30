using UnityEngine;

// Party puzzle 4 (easy): all the party hats have vanished from the little table by the door.
// Dadi took them to sew new elastic on (the old elastic kept snapping) - and left her glasses behind!
// Three clues: Dadi's glasses on the empty hat table, her open sewing box with elastic, and the hats in her knitting bag.
public class PartyHatsPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PartyHats/";

    static readonly Color Wicker = new Color(0.72f, 0.55f, 0.32f);
    static readonly Color Wool = new Color(0.85f, 0.35f, 0.45f);

    public override string Title => "Where Did the Party Hats Go?";

    public override string Story =>
        "It's time to put on the party hats! But the little table by the front door is empty - every single hat has vanished!\n\n" +
        "Who took them? Find all 3 clues.";

    public override string Question => "Who took the party hats?";

    public override string Culprit => PartyPeople.Dadi;

    public override string SolvedText =>
        "Correct! The hats' elastic kept snapping, so Dadi took them all to sew on new elastic - and left her glasses " +
        "on the hat table. Thank you, Dadi! Now nobody's hat will fall off.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Meera: return "Not Meera! She really wanted to wear her party hat.";
            case PartyPeople.Priya: return "Not Priya! She noticed the broken elastic, but she didn't take the hats.";
            case PartyPeople.Mystico: return "Not Mr. Mystico! His top hat is the only hat he needs.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Dadi, BySofa),
        new CastSpot(PartyPeople.Meera, DiningByArch),
        new CastSpot(PartyPeople.Priya, ByTheTv),
        new CastSpot(PartyPeople.Mystico, ByTheMagicCorner),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        PartyBuilder.HatPile.gameObject.SetActive(false); // the hats are gone!
        PartyPeople.TakeOffGlasses(Person(scene, PartyPeople.Dadi));

        // What each person says (in PartyPuzzles/Resources/PartyHats)
        Say(Person(scene, PartyPeople.Dadi), "dadi", "Party hats? Hmm, I can't see a thing without my glasses, dear.");
        Say(Person(scene, PartyPeople.Meera), "meera", "The hats were on the little table by the door. Now they're all gone!");
        Say(Person(scene, PartyPeople.Priya), "priya", "Some of the hats had broken elastic. They kept falling off!");
        Say(Person(scene, PartyPeople.Mystico), "mystico", "Ha! I can make hats disappear... but not today, I promise!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildGlassesClue();
        BuildSewingBoxClue();
        BuildKnittingBagClue();
    }

    // Clue 1: Dadi's glasses, left on the empty hat table
    static void BuildGlassesClue()
    {
        Vector3 spot = PartyBuilder.HatTableTop + new Vector3(0.1f, 0f, -0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Glasses", null, spot, new Vector3(0.5f, 0.15f, 0.4f), new Vector3(0f, 0.04f, 0f));
        Color frame = new Color(0.55f, 0.4f, 0.25f);
        for (int side = -1; side <= 1; side += 2)
        {
            Transform lens = SchoolProps.OnSurface(clue, "Glasses Lens", new Vector3(side * 0.04f, 0.022f, 0f), Vector3.back);
            SchoolProps.Circle(lens, Vector2.zero, 0.022f, 0.005f, frame, 14);
            Shapes.Part(PrimitiveType.Cube, "Glasses Arm", new Vector3(side * 0.065f, 0.006f, 0.06f), new Vector3(0.004f, 0.004f, 0.12f), frame, clue, false);
        }
        Shapes.Part(PrimitiveType.Cube, "Glasses Bridge", new Vector3(0f, 0.025f, 0f), new Vector3(0.025f, 0.004f, 0.004f), frame, clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "The hat table is empty - except for a pair of old-fashioned reading glasses! Somebody took off their glasses here.",
            "Look at the little table where the hats were. What was left behind?");
    }

    // Clue 2: Dadi's open sewing box on the coffee table, with a card of new elastic, needles and thread
    static void BuildSewingBoxClue()
    {
        Vector3 spot = PartyBuilder.CoffeeTableTop; // between the plate and the snack bowl
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sewing Box", null, spot, new Vector3(0.4f, 0.25f, 0.4f), new Vector3(0f, 0.08f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Sewing Box", new Vector3(0f, 0.04f, 0f), new Vector3(0.28f, 0.08f, 0.2f), Wicker, clue, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Sewing Box Lid", new Vector3(0.15f, 0.09f, 0f), new Vector3(0.01f, 0.1f, 0.2f), Wicker, new Vector3(0f, 0f, -20f), clue, false, 0.2f);
        Transform lid = SchoolProps.OnSurface(clue, "Lid Name", new Vector3(0.162f, 0.09f, 0f), Quaternion.Euler(0f, 0f, -20f) * Vector3.right);
        SchoolProps.Write(lid, "DADI", Vector2.zero, 0.035f, new Color(0.5f, 0.12f, 0.15f));
        Shapes.Part(PrimitiveType.Cube, "Elastic Card", new Vector3(-0.05f, 0.085f, 0f), new Vector3(0.08f, 0.01f, 0.1f), Color.white, new Vector3(0f, 0f, 8f), clue, false);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Elastic", new Vector3(-0.05f, 0.092f, -0.03f + i * 0.02f), new Vector3(0.085f, 0.004f, 0.008f), new Color(0.98f, 0.98f, 0.98f), new Vector3(0f, 0f, 8f), clue, false);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Thread Reel", new Vector3(0.06f, 0.1f, -0.06f + i * 0.06f), new Vector3(0.035f, 0.02f, 0.035f), PartyProps.PartyColors[i], clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Pin Cushion", new Vector3(-0.1f, 0.1f, 0.06f), new Vector3(0.06f, 0.04f, 0.06f), new Color(0.85f, 0.15f, 0.2f), clue, false, 0.1f);

        ClueBuilder.AddClue(clue.gameObject,
            "An open sewing box with \"DADI\" on the lid is on the coffee table. A new card of white elastic has been opened - some of it is cut off!",
            "Somebody has been sewing. What is open on the coffee table?");
    }

    // Clue 3: Dadi's knitting bag on the sofa, with the party hats inside (each with new elastic)
    static void BuildKnittingBagClue()
    {
        Vector3 seat = PartyBuilder.SofaSeat + new Vector3(0.05f, 0.11f, -0.55f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Knitting Bag", null, seat, new Vector3(0.45f, 0.55f, 0.45f), new Vector3(0f, 0.2f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Knitting Bag", new Vector3(0f, 0.13f, 0f), new Vector3(0.3f, 0.13f, 0.26f), new Color(0.35f, 0.5f, 0.35f), clue, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Bag Handle", new Vector3(side * 0.09f, 0.3f, 0f), new Vector3(0.02f, 0.1f, 0.02f), new Color(0.55f, 0.35f, 0.2f), clue, false);
        Shapes.Part(PrimitiveType.Sphere, "Ball of Wool", new Vector3(0.08f, 0.27f, 0.06f), Vector3.one * 0.08f, Wool, clue, false, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Knitting Needle", new Vector3(0.06f, 0.3f, 0.05f), new Vector3(0.006f, 0.12f, 0.006f), new Color(0.8f, 0.8f, 0.85f), new Vector3(0f, 0f, 30f), clue, false, 0.9f);
        for (int i = 0; i < 4; i++)
        {
            Transform hat = PartyProps.PartyHat(clue, new Vector3(-0.08f + (i % 2) * 0.08f, 0.2f + (i / 2) * 0.04f, -0.05f + (i % 2) * 0.04f), PartyProps.PartyColors[i], new Vector3(-25f + i * 12f, i * 50f, 15f));
            Shapes.Part(PrimitiveType.Cube, "New Elastic", new Vector3(0f, 0.0f, 0f), new Vector3(0.14f, 0.004f, 0.004f), Color.white, hat, false);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "A knitting bag is on the sofa, next to a ball of wool - and all the party hats are inside it, each with a brand-new white elastic!",
            "Look on the sofa. What is in the bag?");
    }
}
