using UnityEngine;

// Zoo puzzle 1 (easy): Keeper Tara's bucket of bananas for the monkeys is empty! Leo the zoo guide was so hungry after
// his morning tours that he ate them. Three clues: the empty bucket on the feeding table (with Tara's note
// "MONKEY LUNCH: 10 bananas"), banana peels on the fountain bench next to a ZOO TOURS leaflet, and half a banana
// in Leo's hand.
public class MissingBananasPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "MissingBananas/";

    public override string Title => "The Missing Bananas";

    public override string Story =>
        "Keeper Tara's bucket of bananas for the monkeys is empty! The monkeys are hungry.\n\nWho took the bananas? " +
        "Find all 3 clues.";

    public override string Question => "Who took the bananas?";

    public override string Culprit => ZooPeople.Leo;

    public override string SolvedText =>
        "Correct! Leo was so hungry after his zoo tours that he ate the monkeys' bananas. He said sorry and bought " +
        "new ones for the monkeys!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case ZooPeople.Tara: return "Not Keeper Tara! She filled the bucket for the monkeys.";
            case ZooPeople.Rohan: return "Not Rohan! His hands are empty. Who is holding a banana?";
            case ZooPeople.Dadi: return "Not Dadi! She was watching the ducks all morning.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Tara, AtKeeperHut),
        new CastSpot(ZooPeople.Leo, AtMapBoard),
        new CastSpot(ZooPeople.Rohan, AtMonkeys),
        new CastSpot(ZooPeople.Dadi, AtDuckPond),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in ZooPuzzles/Resources/MissingBananas)
        Say(Person(scene, ZooPeople.Tara), "tara", "My banana bucket is empty! The monkeys will be so hungry. Who took the bananas?");
        Say(Person(scene, ZooPeople.Leo), "leo", "Bananas? I've been busy giving zoo tours all morning. Phew, I'm tired!");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "The monkeys keep looking at me. I don't have any bananas, I promise!");
        Say(Person(scene, ZooPeople.Dadi), "dadi", "I've been watching the ducks, dear. They are so sweet!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildBucketClue();
        BuildPeelsClue();
        BuildBananaInHandClue(scene);
    }

    // Clue 1: the empty banana bucket on the feeding table, with Keeper Tara's note
    static void BuildBucketClue()
    {
        Transform clue = ClueAt("Clue - Empty Bucket", ZooBuilder.KeeperTableTop + new Vector3(0.2f, 0f, 0f), new Vector3(0.8f, 0.45f, 0.6f));
        Transform bucket = ZooProps.Bucket(clue, new Vector3(0.05f, 0f, 0.05f), new Color(1f, 0.82f, 0.2f), "Banana Bucket");
        Shapes.Part(PrimitiveType.Cylinder, "Bucket Inside", new Vector3(0f, 0.282f, 0f), new Vector3(0.27f, 0.002f, 0.27f), new Color(0.35f, 0.3f, 0.2f), bucket, false, 0.3f);
        PaperNote(clue, new Vector3(-0.25f, 0.002f, -0.1f), 0f, new Vector2(0.22f, 0.16f), "MONKEY LUNCH\n10 bananas\n- Tara", 0.024f);

        ClueBuilder.AddClue(clue.gameObject,
            "The monkeys' bucket is empty! The note says: MONKEY LUNCH, 10 bananas.",
            "Look at the feeding table by Keeper Tara's hut.");
    }

    // Clue 2: banana peels on the bench by the fountain, next to a ZOO TOURS leaflet
    static void BuildPeelsClue()
    {
        Transform clue = ClueAt("Clue - Banana Peels", ZooBuilder.FountainBench + new Vector3(0f, ZooBuilder.BenchSeatY, 0f), new Vector3(0.5f, 0.3f, 1.3f));
        ZooProps.BananaPeel(clue, new Vector3(0.02f, 0f, -0.35f), 20f);
        ZooProps.BananaPeel(clue, new Vector3(-0.05f, 0f, -0.05f), 80f);
        ZooProps.BananaPeel(clue, new Vector3(0.04f, 0f, 0.2f), 140f);
        Transform leaflet = SchoolProps.FlatOn(clue, "Leaflet", new Vector3(0f, 0.003f, 0.47f), 90f);
        Shapes.Part(PrimitiveType.Cube, "Leaflet Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.2f, 0.14f, 0.002f), ZooPeople.GuideGreen, leaflet, false, 0.1f);
        SchoolProps.Write(leaflet, "ZOO TOURS\nwith your guide!", Vector2.zero, 0.022f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "Banana peels on the bench! Next to them is a ZOO TOURS leaflet. Who gives the zoo tours?",
            "Look on the bench by the fountain.");
    }

    // Clue 3: half a banana in Leo's hand
    static void BuildBananaInHandClue(PuzzleScene scene)
    {
        Transform clue = InHand(scene, ZooPeople.Leo, "Clue - Half a Banana");
        GameObject banana = Shapes.Part(PrimitiveType.Capsule, "Half Banana", new Vector3(0f, 0.05f, -0.03f), new Vector3(0.045f, 0.07f, 0.045f), new Color(1f, 0.88f, 0.25f), new Vector3(15f, 0f, 0f), clue, false, 0.4f);
        Shapes.Glow(banana, new Color(0.25f, 0.2f, 0.02f));
        Shapes.Part(PrimitiveType.Sphere, "Banana Bite", new Vector3(0f, 0.115f, -0.015f), new Vector3(0.04f, 0.015f, 0.04f), new Color(1f, 0.97f, 0.85f), clue, false, 0.3f);
        for (int i = 0; i < 3; i++) // the peel hanging down round his hand
            Shapes.Part(PrimitiveType.Capsule, "Peel Flap", new Vector3(Mathf.Sin(i * 2.1f) * 0.03f, 0.0f, -0.03f + Mathf.Cos(i * 2.1f) * 0.03f), new Vector3(0.025f, 0.045f, 0.01f), new Color(0.98f, 0.85f, 0.3f), new Vector3(0f, i * 120f, 0f), clue, false, 0.3f);

        ClueBuilder.AddClue(clue.gameObject,
            "Leo is holding half a banana!",
            "Look at everyone's hands.");
    }
}
