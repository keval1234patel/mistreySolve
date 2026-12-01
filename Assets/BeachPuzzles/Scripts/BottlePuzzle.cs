using UnityEngine;

// Beach puzzle 6 (medium, with a trick clue): a message in a bottle washed up: "Ahoy! Pirate treasure is buried
// on Seagull Island! - P.G." Who wrote it? Dadi - "Pirate Granny" - to give the children an adventure!
// Four clues: the message itself (on paper with a pink flower border, in curly writing), Dadi's notepad with the
// same flowery paper and a page torn out, her mango jam jar that has lost its cork, and the trick: Captain Pinto's
// boat is called SEAGULL (but he writes in big square capitals, not curly letters).
public class BottlePuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "Bottle/";

    static readonly Color FlowerPink = new Color(1f, 0.5f, 0.7f);
    static readonly Color CurlyInk = new Color(0.45f, 0.15f, 0.5f);
    static readonly Vector3 BottleSpot = new Vector3(-2.6f, 0.01f, 10.6f);

    public override string Title => "The Message in a Bottle";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Rohan found a bottle bobbing in the waves - with a message inside: \"Ahoy! Pirate treasure is buried on Seagull Island! " +
        "Look by the old lighthouse. - P.G.\" Everyone is VERY excited!\n\n" +
        "But who really wrote the message? Find all 4 clues - and watch out for a trick!";

    public override string Question => "Who wrote the message in the bottle?";

    public override string Culprit => BeachPeople.Dadi;

    public override string SolvedText =>
        "Correct! Dadi wrote the message on paper from her flowery notepad, pushed in the cork from her mango jam jar, and signed it " +
        "\"P.G.\" - for Pirate Granny! She wanted to give the children a real treasure adventure. The treasure? A big tin of her " +
        "homemade sweets, hidden by the lighthouse rocks!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case BeachPeople.Pinto: return "Not Captain Pinto! His boat is called SEAGULL, but he writes in big square capitals - not curly letters on flowery paper.";
            case BeachPeople.Rohan: return "Not Rohan! He found the bottle - and he's far too excited about the treasure to have written it.";
            case BeachPeople.Mom: return "Not Mom! She thought the paper looked familiar - but it isn't from her notebook.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Dadi, AtBeachHuts),
        new CastSpot(BeachPeople.Pinto, AtTheBoat),
        new CastSpot(BeachPeople.Rohan, AtWaterEdge),
        new CastSpot(BeachPeople.Mom, AtPicnic),
    };

    // Set up the beach for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in BeachPuzzles/Resources/Bottle)
        Say(Person(scene, BeachPeople.Dadi), "dadi", "A message in a bottle? How exciting! When I was a girl, we loved pirate stories.");
        Say(Person(scene, BeachPeople.Pinto), "pinto", "Seagull Island? I've sailed past it a hundred times. Never saw any treasure. Probably.");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "I found it bobbing in the waves! I'm going to dig up the whole island!");
        Say(Person(scene, BeachPeople.Mom), "mom", "Hmm. That flowery paper looks very familiar.");

        // The 4 clues (the Hints panel lists them in this order)
        BuildMessageClue();
        BuildNotepadClue();
        BuildJamJarClue();
        BuildBoatNameClue();
    }

    // A pink flower border round the edge of a sheet of paper (lying flat): little pink flowers all the way round
    static void FlowerBorder(Transform page, Vector2 size)
    {
        const float Gap = 0.035f;
        for (float x = -size.x / 2f + 0.015f; x <= size.x / 2f - 0.01f; x += Gap)
            for (int side = -1; side <= 1; side += 2)
                Shapes.Part(PrimitiveType.Sphere, "Paper Flower", new Vector3(x, side * (size.y / 2f - 0.014f), -0.003f), new Vector3(0.016f, 0.016f, 0.002f), FlowerPink, page, false, 0.3f);
        for (float y = -size.y / 2f + 0.05f; y <= size.y / 2f - 0.05f; y += Gap)
            for (int side = -1; side <= 1; side += 2)
                Shapes.Part(PrimitiveType.Sphere, "Paper Flower", new Vector3(side * (size.x / 2f - 0.014f), y, -0.003f), new Vector3(0.016f, 0.016f, 0.002f), FlowerPink, page, false, 0.3f);
    }

    // Clue 1: the bottle, and the message unrolled beside it: flowery paper, curly purple writing, signed P.G.
    static void BuildMessageClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - The Message", null, BottleSpot, new Vector3(0.8f, 0.2f, 0.6f), new Vector3(0f, 0.05f, 0f));
        BeachProps.MessageBottle(clue, new Vector3(-0.22f, 0f, 0f), 80f);
        Vector2 size = new Vector2(0.26f, 0.32f);
        Transform page = SchoolProps.Note(clue, new Vector3(0.15f, 0.002f, 0f), 180f, size, "Ahoy!\nPirate treasure\nis buried on\nSEAGULL ISLAND!\nLook by the old\nlighthouse.\n   - P.G.", 0.018f, CurlyInk);
        FlowerBorder(page, size);

        ClueBuilder.AddClue(clue.gameObject,
            "The message: \"Ahoy! Pirate treasure is buried on SEAGULL ISLAND! Look by the old lighthouse. - P.G.\" It's written in curly purple letters, on paper with a border of little PINK FLOWERS.",
            "Look at the bottle and its message by the water's edge.");
    }

    // Clue 2: Dadi's notepad on the step of the beach hut: the same flowery paper, with the top page torn out
    static void BuildNotepadClue()
    {
        Vector3 spot = BeachBuilder.HutFront(3) + new Vector3(0.45f, 0.17f, -0.2f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Flowery Notepad", null, spot, new Vector3(0.4f, 0.15f, 0.4f), new Vector3(0f, 0.04f, 0f));
        Vector2 size = new Vector2(0.2f, 0.26f);
        Transform pad = SchoolProps.Note(clue, Vector3.zero, 0f, size, "", 0.016f, CurlyInk);
        Shapes.Part(PrimitiveType.Cube, "Notepad Back", new Vector3(0f, 0f, 0.003f), new Vector3(0.21f, 0.27f, 0.006f), new Color(0.55f, 0.3f, 0.5f), pad, false, 0.3f);
        FlowerBorder(pad, size);
        for (int i = 0; i < 6; i++) // little torn scraps left at the top, where a page was ripped out
            Shapes.Part(PrimitiveType.Cube, "Paper Scrap", new Vector3(-0.08f + i * 0.032f, 0.135f, -0.004f), new Vector3(0.02f, 0.012f, 0.002f), Color.white, new Vector3(0f, 0f, i * 25f), pad, false, 0.1f);
        SchoolProps.Write(pad, "Dadi's\nNotes", new Vector2(0f, 0f), 0.022f, CurlyInk);

        ClueBuilder.AddClue(clue.gameObject,
            "\"Dadi's Notes\": a notepad with the very same PINK FLOWER border - and the top page has been torn out! Little scraps are still stuck at the top.",
            "Look on the step of the family's beach hut, number 3.");
    }

    // Clue 3: Dadi's jar of homemade mango jam, open - its cork is missing
    static void BuildJamJarClue()
    {
        Vector3 spot = BeachBuilder.HutFront(3) + new Vector3(-0.45f, 0.16f, -0.2f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Jam Jar", null, spot, new Vector3(0.3f, 0.35f, 0.3f), new Vector3(0f, 0.1f, 0f));
        GameObject jar = Shapes.Part(PrimitiveType.Cylinder, "Jam Jar Glass", new Vector3(0f, 0.07f, 0f), new Vector3(0.1f, 0.07f, 0.1f), new Color(0.9f, 0.95f, 1f), clue, false, 0.95f);
        Shapes.SeeThrough(jar, 0.35f);
        Shapes.Part(PrimitiveType.Cylinder, "Jam", new Vector3(0f, 0.05f, 0f), new Vector3(0.09f, 0.05f, 0.09f), new Color(1f, 0.65f, 0.1f), clue, false, 0.7f);
        Transform label = SchoolProps.OnSurface(clue, "Jam Label", new Vector3(0f, 0.07f, 0.051f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Label Paper", new Vector3(0f, 0f, 0.001f), new Vector3(0.07f, 0.04f, 0.002f), Color.white, label, false);
        SchoolProps.Write(label, "DADI'S\nMANGO JAM", Vector2.zero, 0.011f, CurlyInk);

        ClueBuilder.AddClue(clue.gameObject,
            "A jar of \"DADI'S MANGO JAM\" - open, with NO lid and no cork. The cork in the bottle is just the right size for this jar...",
            "Is there anything else on the step of beach hut 3?");
    }

    // Clue 4 (the trick): Captain Pinto's boat is called SEAGULL - like the island in the message!
    static void BuildBoatNameClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Boat Called SEAGULL", null, BeachBuilder.BoatSpot, new Vector3(1.6f, 1.2f, 3.6f), new Vector3(0f, 0.5f, 0f));

        ClueBuilder.AddClue(clue.gameObject,
            "Captain Pinto's boat is called SEAGULL - just like the island in the message! And he does love tall tales... But the name on his boat is painted in big SQUARE capitals, not curly letters.",
            "Have a look at Captain Pinto's boat. What is it called?");
    }
}
