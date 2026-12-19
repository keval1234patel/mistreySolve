using UnityEngine;

// Zoo puzzle 16 (medium): bubbles are floating all round the penguin pool! Keeper Tara made them: penguins love chasing
// bubbles, and it's on her plan for the day. Four clues:
//   1. bubbles in the air and a soapy puddle by the penguin pool
//   2. the keeper's notice board: "11:00 PENGUIN BUBBLE FUN!"
//   3. on the keeper's feeding table: a giant bubble wand and an empty bottle of BUBBLE MIX
//   4. the trick: Meera has a little bubble wand - but it's dry and brand new (the price sticker is still on)
// "Ask again": once the notice board is read, Keeper Tara owns up.
public class PenguinBubblesPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "PenguinBubbles/";

    static readonly Color Soap = new Color(0.85f, 0.95f, 1f);

    public override string Title => "The Bubble Mystery";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Bubbles are floating all round the penguin pool! Where did they come from?\n\nWho made the bubbles? Find all 4 " +
        "clues. One clue may trick you!";

    public override string Question => "Who made the bubbles?";

    public override string Culprit => ZooPeople.Tara;

    public override string SolvedText =>
        "Correct! Keeper Tara made bubbles for the penguins, because penguins LOVE chasing bubbles. It was Penguin " +
        "Bubble Fun time!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case ZooPeople.Meera: return "Not Meera! Her bubble wand is dry and brand new.";
            case ZooPeople.Rohan: return "Not Rohan! He only popped the bubbles.";
            case ZooPeople.Gupta: return "Not Mr. Gupta! He was in his shop. Read the keeper's notice board.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Tara, AtKeeperHut),
        new CastSpot(ZooPeople.Meera, AtGiftShop),
        new CastSpot(ZooPeople.Rohan, AtPenguins),
        GuptaInShop,
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        ZooBuilder.KeeperBoardText.text = "FEEDING TIMES\nPenguins 10:00\n11:00 PENGUIN\nBUBBLE FUN!\nLions 2:00";
        ZooBuilder.HutClock.Set(11, 20);
        ZooBuilder.ShopClock.Set(11, 20);

        // What each person says (in ZooPuzzles/Resources/PenguinBubbles)
        SuspectNPC tara = Person(scene, ZooPeople.Tara);
        Say(tara, "tara", "Bubbles? How strange! I've been busy feeding the animals all morning.");
        Say(Person(scene, ZooPeople.Meera), "meera", "I just bought this bubble wand from the gift shop! I haven't tried it yet.");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "Bubbles! I tried to pop them all. There were HUNDREDS!");
        Say(Person(scene, ZooPeople.Gupta), "gupta", "I sold a little bubble wand to Meera, just now. Only one!");

        BuildFloatingBubbles();

        // The 4 clues (the Hints panel lists them in this order)
        BuildPuddleClue();
        ClueObject board = BuildBoardClue();
        BuildWandClue();
        BuildMeeraClue(scene);

        // "Ask again": once the notice board is read, Keeper Tara owns up
        SayAgain(tara, board, "tara_again", "Oh, you read my notice board! Yes, it was me. Penguins love chasing bubbles. It's good fun for them!");
    }

    // Shiny bubbles floating over the penguin pool and drifting up and down (just for looks)
    static void BuildFloatingBubbles()
    {
        Transform bubbles = new GameObject("Bubbles").transform;
        System.Random r = new System.Random(16);
        for (int i = 0; i < 26; i++)
        {
            float a = (float)r.NextDouble() * Mathf.PI * 2f;
            float d = (float)r.NextDouble() * 4.5f;
            Vector3 p = ZooBuilder.PenguinCentre + new Vector3(Mathf.Cos(a) * d - 1f, 0.8f + (float)r.NextDouble() * 1.8f, Mathf.Sin(a) * d + 1f);
            GameObject bubble = Shapes.Part(PrimitiveType.Sphere, "Bubble", p, Vector3.one * (0.1f + (float)r.NextDouble() * 0.15f), new Color(0.8f, 0.9f, 1f), bubbles, false, 1f);
            Shapes.Glow(bubble, new Color(0.15f, 0.12f, 0.2f));
            Shapes.SeeThrough(bubble, 0.35f);
            ZooBuilder.Motion.AddBob(bubble.transform, 0.3f + (float)r.NextDouble() * 0.3f, 0.6f + (float)r.NextDouble() * 0.8f);
        }
    }

    // Clue 1: a soapy puddle with foam by the penguin pool
    static void BuildPuddleClue()
    {
        Transform clue = ClueAt("Clue - Soapy Puddle", new Vector3(8.0f, 0f, -1.2f), new Vector3(1.2f, 0.3f, 1.0f));
        Shapes.Part(PrimitiveType.Cylinder, "Soapy Puddle", new Vector3(0f, 0.012f, 0f), new Vector3(0.9f, 0.002f, 0.7f), new Color(0.7f, 0.85f, 0.95f), clue, false, 0.95f);
        Blobs(clue, new Vector3(0f, 0.03f, 0f), new Vector3(0.7f, 0.02f, 0.5f), 18, 0.07f, Soap, 0.9f, 161);

        ClueBuilder.AddClue(clue.gameObject,
            "Bubbles everywhere, and a soapy puddle with foam by the penguin pool!",
            "Look at the ground by the penguin pool.");
    }

    // Clue 2: the keeper's notice board, with BUBBLE FUN on it
    static ClueObject BuildBoardClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Notice Board", null, new Vector3(-7.9f, 1.35f, 4.65f), new Vector3(1.4f, 1.0f, 0.3f), Vector3.zero);
        return ClueBuilder.AddClue(clue.gameObject,
            "The keeper's notice board says: 11:00 PENGUIN BUBBLE FUN! Someone planned the bubbles.",
            "Read the notice board on the keeper's hut.");
    }

    // Clue 3: a giant bubble wand and an empty bottle of bubble mix on the feeding table
    static void BuildWandClue()
    {
        Transform clue = ClueAt("Clue - Giant Bubble Wand", ZooBuilder.KeeperTableTop + new Vector3(0.25f, 0f, 0f), new Vector3(1.0f, 0.4f, 0.65f));
        Shapes.Part(PrimitiveType.Cylinder, "Wand Stick", new Vector3(-0.1f, 0.015f, 0f), new Vector3(0.025f, 0.22f, 0.025f), new Color(0.95f, 0.3f, 0.5f), new Vector3(0f, 0f, 90f), clue, false, 0.5f);
        CarnivalProps.TossRing(clue, new Vector3(0.28f, 0.015f, 0f), 0.13f, new Color(0.95f, 0.3f, 0.5f), Vector3.zero);
        Transform bottle = new GameObject("Bubble Bottle").transform;
        bottle.SetParent(clue, false);
        bottle.localPosition = new Vector3(-0.1f, 0.05f, 0.18f);
        bottle.localRotation = Quaternion.Euler(0f, 0f, 90f); // lying on its side: it's empty
        Shapes.Part(PrimitiveType.Cylinder, "Bottle", Vector3.zero, new Vector3(0.09f, 0.1f, 0.09f), new Color(0.4f, 0.75f, 0.95f), bottle, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", new Vector3(0f, 0.12f, 0f), new Vector3(0.05f, 0.02f, 0.05f), Color.white, bottle, false, 0.5f);
        Transform label = SchoolProps.OnSurface(clue, "Bottle Label", new Vector3(-0.1f, 0.05f, 0.13f), Vector3.back);
        SchoolProps.Write(label, "BUBBLE MIX", Vector2.zero, 0.022f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "On the keeper's feeding table: a giant bubble wand and an empty bottle of BUBBLE MIX!",
            "Look on the feeding table by the keeper's hut.");
    }

    // Clue 4 (the trick): Meera's little bubble wand, dry and brand new
    static void BuildMeeraClue(PuzzleScene scene)
    {
        Transform clue = InHand(scene, ZooPeople.Meera, "Clue - Little Wand");
        Shapes.Part(PrimitiveType.Cylinder, "Little Wand Stick", new Vector3(0f, 0.07f, -0.03f), new Vector3(0.02f, 0.09f, 0.02f), new Color(0.6f, 0.4f, 0.9f), clue, false, 0.5f);
        CarnivalProps.TossRing(clue, new Vector3(0f, 0.21f, -0.03f), 0.06f, new Color(0.6f, 0.4f, 0.9f), new Vector3(90f, 0f, 0f));
        GameObject sticker = Shapes.Part(PrimitiveType.Cube, "Price Sticker", new Vector3(0.016f, 0.07f, -0.03f), new Vector3(0.006f, 0.04f, 0.03f), Color.white, clue, false, 0.2f);
        Shapes.Glow(sticker, new Color(0.2f, 0.2f, 0.2f));

        ClueBuilder.AddClue(clue.gameObject,
            "Meera has a little bubble wand. But it's dry, and the price sticker is still on. She hasn't used it yet!",
            "Look at everyone's hands.");
    }
}
