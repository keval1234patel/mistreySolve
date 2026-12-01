using UnityEngine;

// Beach puzzle 3 (easy): Dad's brand-new sunglasses have vanished from his towel.
// Meera was playing pirates: she buried them as "treasure" and drew a map! Three clues: a big X in the sand
// with a sunglasses arm poking out, her pink spade with MEERA on it, and the treasure map in her hand.
public class SunglassesPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "Sunglasses/";

    static readonly Color DugSand = new Color(0.78f, 0.66f, 0.46f);
    static readonly Color SpadePink = new Color(1f, 0.45f, 0.7f);

    // Where the "treasure" is buried, near the water
    static readonly Vector3 TreasureSpot = new Vector3(-2.2f, 0f, 8.8f);

    public override string Title => "Who Buried Dad's Sunglasses?";

    public override string Story =>
        "Dad put his brand-new, super-shiny sunglasses down on his towel for one minute... and now they've vanished!\n\n" +
        "Who took Dad's sunglasses? Find all 3 clues.";

    public override string Question => "Who took Dad's sunglasses?";

    public override string Culprit => BeachPeople.Meera;

    public override string SolvedText =>
        "Correct! Meera was playing pirates: she buried Dad's sparkly sunglasses as \"treasure\" - and drew a treasure map so Dad " +
        "could find them! Dad loved the treasure hunt (and he got his sunglasses back, only a little bit sandy).";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case BeachPeople.Dad: return "Not Dad! They're his own new sunglasses - he's been looking for them everywhere.";
            case BeachPeople.Rohan: return "Not Rohan! He's been playing cricket all afternoon - and that pink spade isn't his.";
            case BeachPeople.Kiran: return "Not Kiran! She's been up on her tower, keeping everyone safe.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Meera, AtSandcastles),
        new CastSpot(BeachPeople.Dad, AtPicnic),
        new CastSpot(BeachPeople.Rohan, AtCricketPitch),
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in BeachPuzzles/Resources/Sunglasses)
        Say(Person(scene, BeachPeople.Meera), "meera", "Have you ever been on a treasure hunt? It's the best game ever! Just saying.");
        Say(Person(scene, BeachPeople.Dad), "dad", "My brand new sunglasses! I only put them on my towel for one minute!");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "I've been batting all afternoon. Thirty-two runs, and not out!");
        Say(Person(scene, BeachPeople.Kiran), "kiran", "I saw something sparkly being carried towards the water. I couldn't see who.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildTreasureClue();
        BuildSpadeClue();
        BuildMapClue(scene);
    }

    // Clue 1: a big X drawn in the sand over a little mound, with one arm of the sunglasses poking out
    static void BuildTreasureClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - X Marks the Spot", null, TreasureSpot, new Vector3(1.2f, 0.3f, 1.2f), new Vector3(0f, 0.08f, 0f));
        Strip(clue, new Vector3(-0.45f, 0.004f, -0.45f), new Vector3(0.45f, 0.004f, 0.45f), 0.07f, 0.008f, DugSand);
        Strip(clue, new Vector3(-0.45f, 0.004f, 0.45f), new Vector3(0.45f, 0.004f, -0.45f), 0.07f, 0.008f, DugSand);
        Shapes.Part(PrimitiveType.Sphere, "Castle Sand Heap", new Vector3(0f, 0f, 0f), new Vector3(0.35f, 0.12f, 0.35f), BeachProps.SandColor * 0.96f, clue, false, 0.05f);
        // The arm and a corner of a lens of the sunglasses, sticking out of the mound
        Shapes.Part(PrimitiveType.Cube, "Sun Glasses Arm", new Vector3(0.1f, 0.06f, 0.05f), new Vector3(0.12f, 0.008f, 0.008f), Color.black, new Vector3(0f, 30f, 25f), clue, false, 0.9f);
        GameObject lens = Shapes.Part(PrimitiveType.Sphere, "Sun Glasses Lens", new Vector3(0.04f, 0.05f, 0.08f), new Vector3(0.05f, 0.03f, 0.012f), new Color(0.15f, 0.12f, 0.2f), new Vector3(30f, 20f, 0f), clue, false, 0.98f);
        Shapes.Glow(lens, new Color(0.15f, 0.12f, 0.05f)); // it glints in the sun

        ClueBuilder.AddClue(clue.gameObject,
            "X marks the spot! A big X is drawn in the sand over a little mound - and the arm of a pair of shiny SUNGLASSES is poking out of it!",
            "Look for something drawn in the sand near the water.");
    }

    // Clue 2: a pink toy spade with MEERA written on its handle, left next to the X
    static void BuildSpadeClue()
    {
        Vector3 spot = TreasureSpot + new Vector3(-1.2f, 0.005f, -0.7f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Pink Spade", null, spot, new Vector3(0.5f, 0.15f, 0.5f), new Vector3(0f, 0.04f, 0f));
        BeachProps.Spade(clue, Vector3.zero, 40f, SpadePink, "MEERA", false);

        ClueBuilder.AddClue(clue.gameObject,
            "A pink toy spade is lying near the X. Written on its handle: MEERA.",
            "Who did the digging? Look on the sand near the X.");
    }

    // Clue 3: the treasure map, held up in Meera's hand: "Dad's sparkly treasure" with an X by the sea
    static void BuildMapClue(PuzzleScene scene)
    {
        Vector3 palm = RightPalm(scene, BeachPeople.Meera);
        Transform clue = ClueOnPerson(scene, BeachPeople.Meera, "Clue - Treasure Map", palm + new Vector3(0f, 0.1f, 0.04f), new Vector3(0.32f, 0.34f, 0.2f));
        Transform map = SchoolProps.OnSurface(clue, "Map", new Vector3(0f, 0.02f, 0.02f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Paper", new Vector3(0f, 0f, 0.001f), new Vector3(0.24f, 0.2f, 0.002f), new Color(0.97f, 0.9f, 0.7f), map, false, 0.05f);
        SchoolProps.Write(map, "TREASURE MAP", new Vector2(0f, 0.075f), 0.022f, new Color(0.6f, 0.3f, 0.1f));
        SchoolProps.Write(map, "Dad's sparkly\ntreasure!", new Vector2(-0.03f, -0.02f), 0.017f, SchoolProps.Ink);
        SchoolProps.Line(map, new Vector2(0.06f, -0.07f), new Vector2(0.09f, -0.04f), 0.006f, new Color(0.85f, 0.1f, 0.1f), 0.001f);
        SchoolProps.Line(map, new Vector2(0.06f, -0.04f), new Vector2(0.09f, -0.07f), 0.006f, new Color(0.85f, 0.1f, 0.1f), 0.001f);
        SchoolProps.Line(map, new Vector2(-0.11f, -0.085f), new Vector2(0.11f, -0.085f), 0.008f, new Color(0.3f, 0.6f, 0.9f), 0.001f); // the sea

        ClueBuilder.AddClue(clue.gameObject,
            "Meera is holding a TREASURE MAP! It shows the sea, a big red X, and says: \"Dad's sparkly treasure!\"",
            "Look at what people are holding in their hands.");
    }
}
