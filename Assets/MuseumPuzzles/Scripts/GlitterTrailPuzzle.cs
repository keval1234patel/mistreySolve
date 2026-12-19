using UnityEngine;

// Museum puzzle 16 (medium): gold glitter all over the jewel room floor! Dr. Iyer was polishing the Queen's crown with
// sparkly gold polish, and the bottle tipped over. Four clues:
//   1. a trail of gold glitter from the crown case to the STAFF ONLY door (Dr. Iyer's office)
//   2. a bottle of GOLD SPARKLE POLISH and a polishing cloth on the floor by the crown case
//   3. gold glitter on Dr. Iyer's hands
//   4. the trick: Meera's shoes sparkle too - but her sparkles are silver
// "Ask again": once the polish bottle is found, Dr. Iyer owns up.
public class GlitterTrailPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "GlitterTrail/";

    static readonly Color Glitter = new Color(1f, 0.82f, 0.2f);
    static readonly Color Silver = new Color(0.85f, 0.88f, 0.95f);

    public override string Title => "The Gold Glitter Trail";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Gold glitter is all over the jewel room floor! Mr. Das will need a very big broom.\n\nWho spilled the " +
        "glitter? Find all 4 clues. One clue may trick you!";

    public override string Question => "Who spilled the gold glitter?";

    public override string Culprit => MuseumPeople.Iyer;

    public override string SolvedText =>
        "Correct! Dr. Iyer was polishing the crown with sparkly gold polish, and the bottle tipped over. She laughed " +
        "and helped Mr. Das sweep it all up!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case MuseumPeople.Meera: return "Not Meera! Her shoes sparkle, but they are silver. The glitter is gold.";
            case MuseumPeople.Das: return "Not Mr. Das! He has to sweep it all up.";
            case MuseumPeople.Rohan: return "Not Rohan! Where does the glitter trail go? Who has gold on her hands?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Das, AtJewels + new Vector3(-1.2f, 0f, -0.6f)),
        new CastSpot(MuseumPeople.Iyer, new Vector3(12.4f, 0f, -0.2f)),
        new CastSpot(MuseumPeople.Meera, AtKnight),
        new CastSpot(MuseumPeople.Rohan, AtCafe),
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in MuseumPuzzles/Resources/GlitterTrail)
        SuspectNPC iyer = Person(scene, MuseumPeople.Iyer);
        Say(Person(scene, MuseumPeople.Das), "das", "Gold glitter everywhere in the jewel room! I'll be sweeping all day. Who spilled it?");
        Say(iyer, "iyer", "Glitter? Goodness me. I've been busy in my office all morning, behind the STAFF ONLY door.");
        Say(Person(scene, MuseumPeople.Meera), "meera", "Look at my new shoes! They sparkle when I walk. Sparkle, sparkle!");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "Glitter? I've been eating muffins at the cafe. There's no glitter in muffins!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildTrailClue();
        ClueObject bottle = BuildBottleClue();
        BuildGoldHandsClue(scene);
        BuildSilverShoesClue(scene);

        // "Ask again": once the polish bottle is found, Dr. Iyer owns up
        SayAgain(iyer, bottle, "iyer_again", "Oh dear, you found my polish bottle! Yes, it tipped over while I was polishing the crown. I'm so sorry!");
    }

    // Glittery gold specks (they shine a little), scattered round "centre" in "parent"
    static void Specks(Transform parent, Vector3 centre, float spread, int count, int seed, Color colour)
    {
        System.Random r = new System.Random(seed);
        for (int i = 0; i < count; i++)
        {
            Vector3 p = centre + new Vector3(((float)r.NextDouble() - 0.5f) * spread, 0f, ((float)r.NextDouble() - 0.5f) * spread);
            GameObject speck = Shapes.Part(PrimitiveType.Cube, "Glitter", p, new Vector3(0.03f, 0.006f, 0.03f), colour, new Vector3(0f, (float)r.NextDouble() * 90f, 0f), parent, false, 0.95f);
            Shapes.Glow(speck, colour * 0.4f);
        }
    }

    // Clue 1: a trail of gold glitter from the crown case to the STAFF ONLY door
    static void BuildTrailClue()
    {
        Vector3[] path = { MuseumBuilder.CrownCase + new Vector3(0.4f, 0f, -0.8f), new Vector3(10.6f, 0f, 4.0f), new Vector3(12.6f, 0f, 2.0f), MuseumBuilder.StaffDoor + new Vector3(-0.3f, 0f, 0f) };
        Transform clue = ClueBuilder.MakeClueArea("Clue - Glitter Trail", null, path[1], new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.1f, 0f));
        ClueBuilder.CoverTrail(clue, path, 0.9f);
        int seed = 500;
        for (int leg = 0; leg < path.Length - 1; leg++)
        {
            int heaps = Mathf.Max(3, (int)(Vector3.Distance(path[leg], path[leg + 1]) / 0.3f));
            for (int i = 0; i < heaps; i++)
                Specks(clue, clue.InverseTransformPoint(Vector3.Lerp(path[leg], path[leg + 1], (i + 0.5f) / heaps) + Vector3.up * 0.006f), 0.25f, 6, seed++, Glitter);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "A trail of gold glitter! It goes from the crown case to the STAFF ONLY door.",
            "Look at the floor in the jewel room.");
    }

    // Clue 2: a bottle of GOLD SPARKLE POLISH lying on its side, and a polishing cloth, by the crown case
    static ClueObject BuildBottleClue()
    {
        Transform clue = ClueAt("Clue - Polish Bottle", MuseumBuilder.CrownCase + new Vector3(-0.75f, 0f, -0.3f), new Vector3(0.6f, 0.3f, 0.6f));
        Transform bottle = new GameObject("Polish Bottle").transform;
        bottle.SetParent(clue, false);
        bottle.localPosition = new Vector3(0f, 0.05f, 0f);
        bottle.localRotation = Quaternion.Euler(0f, 0f, 90f); // lying on its side
        Shapes.Part(PrimitiveType.Cylinder, "Bottle", Vector3.zero, new Vector3(0.1f, 0.09f, 0.1f), Color.white, bottle, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", new Vector3(0f, 0.11f, 0f), new Vector3(0.05f, 0.03f, 0.05f), Glitter, bottle, false, 0.8f);
        Transform label = SchoolProps.OnSurface(clue, "Bottle Label", new Vector3(0f, 0.05f, -0.052f), Vector3.back);
        SchoolProps.Write(label, "GOLD\nSPARKLE\nPOLISH", Vector2.zero, 0.018f, new Color(0.6f, 0.4f, 0.05f));
        Specks(clue, new Vector3(-0.15f, 0.006f, 0f), 0.2f, 18, 900, Glitter);
        Shapes.Part(PrimitiveType.Cube, "Polishing Cloth", new Vector3(0.12f, 0.008f, 0.12f), new Vector3(0.18f, 0.012f, 0.15f), new Color(0.95f, 0.95f, 0.9f), new Vector3(0f, 25f, 0f), clue, false, 0.1f);

        return ClueBuilder.AddClue(clue.gameObject,
            "A bottle of GOLD SPARKLE POLISH and a polishing cloth, by the crown case. Who polishes the treasures?",
            "Look on the floor next to the crown's glass case.");
    }

    // Clue 3: gold glitter on Dr. Iyer's hands
    static void BuildGoldHandsClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, MuseumPeople.Iyer, "Clue - Gold Hands", Glitter, 61);
        foreach (Renderer speck in clue.GetComponentsInChildren<Renderer>())
            Shapes.Glow(speck.gameObject, Glitter * 0.35f);

        ClueBuilder.AddClue(clue.gameObject,
            "Dr. Iyer has gold glitter on her hands!",
            "Look at everyone's hands.");
    }

    // Clue 4 (the trick): Meera's sparkly silver shoes
    static void BuildSilverShoesClue(PuzzleScene scene)
    {
        Transform clue = MarksOnShoes(scene, MuseumPeople.Meera, "Clue - Silver Shoes", Silver, 71);
        foreach (Renderer speck in clue.GetComponentsInChildren<Renderer>())
            Shapes.Glow(speck.gameObject, Silver * 0.3f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's shoes sparkle too. But her sparkles are silver, not gold!",
            "Look at everyone's shoes.");
    }
}
