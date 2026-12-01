using UnityEngine;

// Carnival puzzle 4 (easy): popcorn is pouring out of Auntie Rosa's popcorn machine - the dial is on MAX.
// Mom turned it up to make enough popcorn for the whole family. Three clues: one of her gold bangles
// in the spilt popcorn, her popcorn list ("for Rohan, Meera, Dad, Dadi + me!"), and butter on her dupatta.
public class PopcornPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "Popcorn/";

    static readonly Color Gold = new Color(0.95f, 0.78f, 0.3f);

    public override string Title => "Popcorn Everywhere!";

    public override string Story =>
        "POP! POP! POP! Popcorn is pouring out of Auntie Rosa's popcorn machine - all over the counter and onto the ground! " +
        "Somebody turned the dial right up to MAX.\n\n" +
        "Who did it? Find all 3 clues.";

    public override string Question => "Who turned the popcorn machine up to MAX?";

    public override string Culprit => CarnivalPeople.Mom;

    public override string SolvedText =>
        "Correct! Mom wanted popcorn for the whole family, so she turned the dial up to MAX to make it faster - " +
        "and the machine popped and popped and popped! Auntie Rosa laughed and gave everyone a free box.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Rosa: return "Not Auntie Rosa! She'd never waste her own popcorn - she went to fetch more corn.";
            case CarnivalPeople.Rohan: return "Not Rohan! He was busy trying to ring the bell.";
            case CarnivalPeople.Dadi: return "Not Dadi! She was helping Bubbles at the balloon cart.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Mom, AtPrizeStand),
        new CastSpot(CarnivalPeople.Rosa, BesideRosasStall),
        new CastSpot(CarnivalPeople.Rohan, AtStriker),
        new CastSpot(CarnivalPeople.Dadi, AtBalloonCart),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BuildPopcornFlood();

        // What each person says (in CarnivalPuzzles/Resources/Popcorn)
        Say(Person(scene, CarnivalPeople.Mom), "mom", "Popcorn? I've been looking at the prizes. Aren't these teddies lovely?");
        Say(Person(scene, CarnivalPeople.Rosa), "rosa", "My poor machine! I went to fetch more corn, and when I came back, popcorn everywhere!");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "I'm trying to ring the bell. I got GOOD! Well, nearly.");
        Say(Person(scene, CarnivalPeople.Dadi), "dadi", "I was helping Bubbles with his balloons. Such pretty colours.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildBangleClue(scene);
        BuildListClue();
        BuildButterClue(scene);
    }

    // The machine is overflowing: the dial on MAX, popcorn heaped in the glass, all over the counter and on the ground
    static void BuildPopcornFlood()
    {
        Transform stall = CarnivalBuilder.RosasStall;
        CarnivalBuilder.PopcornDial.localRotation = Quaternion.Euler(0f, 0f, -50f); // pointing at MAX
        CarnivalProps.PopcornPile(CarnivalBuilder.PopcornInside, new Vector3(0f, 0.3f, 0f), 0.27f, 0.3f, 90, 31);
        Vector3 counter = CarnivalBuilder.CounterSpot(stall, -1.0f);
        CarnivalProps.PopcornPile(stall, counter + new Vector3(0.15f, 0f, -0.02f), 0.26f, 0.12f, 90, 32);
        CarnivalProps.PopcornPile(stall, counter + new Vector3(0.5f, 0f, 0f), 0.22f, 0.06f, 45, 33);

        // Popcorn spilling over the front of the counter and in heaps on the ground
        Vector3 ground = stall.TransformPoint(new Vector3(-1.0f, 0f, 1.6f));
        CarnivalProps.PopcornPile(null, ground, 0.8f, 0.18f, 160, 34);
        CarnivalProps.PopcornPile(null, ground + new Vector3(0.4f, 0f, 0.7f), 0.45f, 0.08f, 60, 35);
    }

    // Clue 1: one of Mom's gold bangles, half buried in the popcorn on the counter (she has one fewer on her wrist)
    static void BuildBangleClue(PuzzleScene scene)
    {
        Transform stall = CarnivalBuilder.RosasStall;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Gold Bangle", stall, CarnivalBuilder.CounterSpot(stall, -0.55f) + new Vector3(0f, 0f, 0.1f), new Vector3(0.3f, 0.2f, 0.3f), new Vector3(0f, 0.05f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Bangle", new Vector3(0f, 0.03f, 0f), new Vector3(0.075f, 0.005f, 0.075f), Gold, new Vector3(20f, 0f, 10f), clue, false, 0.9f);
        CarnivalProps.PopcornPile(clue, new Vector3(0.03f, 0f, 0.03f), 0.06f, 0.03f, 8, 36);

        // Mom is wearing one bangle fewer
        Transform mom = Person(scene, CarnivalPeople.Mom).transform;
        for (int i = mom.childCount - 1; i >= 0; i--)
            if (mom.GetChild(i).name == "Bangle")
            {
                mom.GetChild(i).gameObject.SetActive(false);
                break;
            }

        ClueBuilder.AddClue(clue.gameObject,
            "A thin GOLD BANGLE is half buried in the popcorn on the counter. Somebody lost it while they were at the machine. Who wears gold bangles?",
            "Search through the popcorn on Auntie Rosa's counter.");
    }

    // Clue 2: a shopping list on the counter: "Popcorn for: Rohan, Meera, Dad, Dadi + me!"
    static void BuildListClue()
    {
        Transform stall = CarnivalBuilder.RosasStall;
        Vector3 spot = CarnivalBuilder.CounterSpot(stall, 0.6f) + new Vector3(0f, 0.002f, 0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Popcorn List", stall, spot, new Vector3(0.3f, 0.12f, 0.32f), new Vector3(0f, 0.03f, 0f));
        SchoolProps.Note(clue, Vector3.zero, 180f, new Vector2(0.17f, 0.22f), "POPCORN for:\nRohan\nMeera\nDad\nDadi\n+ me!\n\nTurn it up\n= quicker!", 0.016f, new Color(0.1f, 0.45f, 0.45f));

        ClueBuilder.AddClue(clue.gameObject,
            "A list on the counter says: \"POPCORN for: Rohan, Meera, Dad, Dadi + me! Turn it up = quicker!\" The writer lists the whole family... except one person, who wrote \"me\".",
            "Is there any paper on the counter? Read it carefully - who is missing from the list?");
    }

    // Clue 3: greasy butter spots on Mom's pink dupatta
    static void BuildButterClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, CarnivalPeople.Mom, "Clue - Butter on Dupatta", new Vector3(0.14f, 1.15f, 0.15f), new Vector3(0.2f, 0.32f, 0.1f));
        Blobs(clue, new Vector3(0f, 0f, -0.015f), new Vector3(0.06f, 0.22f, 0.004f), 7, 0.028f, CarnivalProps.Butter, 0.8f, 37);

        ClueBuilder.AddClue(clue.gameObject,
            "There are shiny yellow BUTTER spots on Mom's pink dupatta - popcorn butter!",
            "Look at everyone's clothes. Has anybody been splashed with butter?");
    }
}
