using UnityEngine;

// Carnival puzzle 1 (easy): Auntie Rosa's giant candy floss has vanished from its stand.
// Dad couldn't resist! Three clues: pink fluff stuck in his moustache, an empty candy floss stick
// in his shirt pocket, and sticky pink fingerprints on his coffee mug.
public class CandyFlossPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CandyFloss/";

    public override string Title => "Who Ate the Candy Floss?";

    public override string Story =>
        "Auntie Rosa made a GIANT candy floss - the biggest ever - as the prize for tonight's Biggest Smile contest. " +
        "She turned round to fill the sugar jar... and when she looked back, it was gone! Only the empty stand is left.\n\n" +
        "Who ate the giant candy floss? Find all 3 clues.";

    public override string Question => "Who ate the giant candy floss?";

    public override string Culprit => CarnivalPeople.Dad;

    public override string SolvedText =>
        "Correct! Dad couldn't resist! While Auntie Rosa was filling the sugar jar, he took \"just one tiny taste\"... " +
        "and then another... and then the whole giant candy floss! The pink fluff in his moustache gave him away.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Rosa: return "Not Auntie Rosa! She made it to give away as a prize - and there's no pink fluff on her.";
            case CarnivalPeople.Meera: return "Not Meera! She wanted to win it fairly in the Biggest Smile contest.";
            case CarnivalPeople.Bubbles: return "Not Bubbles! His hands were busy twisting balloon dogs.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Dad, AtStriker),
        new CastSpot(CarnivalPeople.Rosa, BesideRosasStall),
        new CastSpot(CarnivalPeople.Meera, AtRingToss),
        new CastSpot(CarnivalPeople.Bubbles, AtBalloonCart),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        CarnivalBuilder.GiantCandyFloss.gameObject.SetActive(false); // only the empty stand is left

        // What each person says (in CarnivalPuzzles/Resources/CandyFloss)
        Say(Person(scene, CarnivalPeople.Dad), "dad", "Candy floss? No, no. I've only had my coffee. Mmm, lovely coffee.");
        Say(Person(scene, CarnivalPeople.Rosa), "rosa", "My giant candy floss! I only turned round for one minute to fill the sugar jar!");
        Say(Person(scene, CarnivalPeople.Meera), "meera", "I wanted to win that giant candy floss in the Biggest Smile contest!");
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "Honk honk! I was busy making a balloon dog. Look, isn't he cute?");

        // The 3 clues (the Hints panel lists them in this order)
        BuildMoustacheClue(scene);
        BuildPocketClue(scene);
        BuildMugClue(scene);
    }

    // Clue 1: little pink puffs of candy floss stuck in Dad's moustache (on his head, so they move with it)
    static void BuildMoustacheClue(PuzzleScene scene)
    {
        Transform head = Person(scene, CarnivalPeople.Dad).head;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Fluff in Moustache", head, new Vector3(0f, 0.08f, 0.13f), new Vector3(0.22f, 0.14f, 0.12f), new Vector3(0f, 0f, 0.02f));
        Vector3[] puffs = { new Vector3(-0.035f, 0f, 0f), new Vector3(0.025f, 0.004f, 0.002f), new Vector3(0.045f, -0.006f, -0.004f), new Vector3(-0.012f, -0.012f, 0.004f) };
        for (int i = 0; i < puffs.Length; i++)
            Shapes.Part(PrimitiveType.Sphere, "Candy Floss Puff", puffs[i], Vector3.one * (0.022f + (i % 2) * 0.008f), CarnivalProps.CandyPink, clue, false, 0.05f);

        ClueBuilder.AddClue(clue.gameObject,
            "There are little puffs of PINK candy floss stuck in Dad's moustache!",
            "Look closely at everyone's faces. Has anyone got something pink on them?");
    }

    // Clue 2: an empty candy floss stick poking out of Dad's shirt pocket, with a wisp of pink still on it
    static void BuildPocketClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, CarnivalPeople.Dad, "Clue - Stick in Pocket", new Vector3(-0.09f, 1.3f, 0.14f), new Vector3(0.16f, 0.26f, 0.1f));
        Color shirt = new Color(0.3f, 0.55f, 0.38f);
        Shapes.Part(PrimitiveType.Cube, "Shirt Pocket", new Vector3(0f, -0.02f, -0.012f), new Vector3(0.1f, 0.11f, 0.008f), shirt * 0.9f, clue, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Candy Floss Stick", new Vector3(0.01f, 0.05f, -0.005f), new Vector3(0.012f, 0.09f, 0.012f), new Color(0.95f, 0.95f, 0.9f), new Vector3(0f, 0f, -12f), clue, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Candy Floss Puff", new Vector3(0.025f, 0.14f, -0.005f), Vector3.one * 0.03f, CarnivalProps.CandyPink, clue, false, 0.05f);

        ClueBuilder.AddClue(clue.gameObject,
            "An empty candy floss stick is poking out of Dad's shirt pocket - with a little wisp of pink still stuck to the top!",
            "Check everyone's pockets. Is anything poking out?");
    }

    // Clue 3: sticky pink fingerprints all over Dad's coffee mug
    static void BuildMugClue(PuzzleScene scene)
    {
        Vector3 mug = RightPalm(scene, CarnivalPeople.Dad);
        Transform clue = ClueOnPerson(scene, CarnivalPeople.Dad, "Clue - Sticky Mug", mug, new Vector3(0.18f, 0.18f, 0.18f));
        for (int i = 0; i < 5; i++)
        {
            float angle = (i * 50f - 100f) * Mathf.Deg2Rad; // round the front of the mug
            Vector3 spot = new Vector3(Mathf.Sin(angle) * 0.041f, -0.02f + (i % 2) * 0.03f, Mathf.Cos(angle) * 0.041f);
            Shapes.Part(PrimitiveType.Sphere, "Sticky Fingerprint", spot, new Vector3(0.016f, 0.022f, 0.016f), CarnivalProps.CandyPink * 0.95f, clue, false, 0.7f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Dad's coffee mug is covered in sticky PINK fingerprints - as if someone held it with candy floss fingers!",
            "Look at what people are holding. Is anything sticky?");
    }
}
