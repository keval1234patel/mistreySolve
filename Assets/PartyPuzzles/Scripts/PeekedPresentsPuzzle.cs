using UnityEngine;

// Party puzzle 2 (easy): one of the presents has a torn corner - someone peeked inside!
// It was Meera, the birthday girl herself. Three clues: pink glitter on the torn paper,
// the glitter pen in her hand, and her diary.
public class PeekedPresentsPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PeekedPresents/";

    static readonly Color GlitterPink = new Color(1f, 0.4f, 0.75f);

    public override string Title => "Who Peeked at the Presents?";

    public override string Story =>
        "Mom wrapped all of Meera's presents last night. But now one of them has a torn corner - somebody peeked inside!\n\n" +
        "Who was it? Find all 3 clues.";

    public override string Question => "Who peeked at the present?";

    public override string Culprit => PartyPeople.Meera;

    public override string SolvedText =>
        "Correct! It was the birthday girl herself! Meera just couldn't wait, so she tore a tiny corner to peek - " +
        "and left pink glitter from her pen all over the paper.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Rohan: return "Not Rohan! He only cares about the cake - and there's no pink glitter on him.";
            case PartyPeople.Mom: return "Not Mom! She wrapped the presents herself, so she already knows what's inside.";
            case PartyPeople.Dadi: return "Not Dadi! She is a very patient grandma, and she has no glitter pen.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Meera, ByTheTv),
        new CastSpot(PartyPeople.Rohan, DiningByArch),
        new CastSpot(PartyPeople.Mom, ByTheCake),
        new CastSpot(PartyPeople.Dadi, BySofa),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in PartyPuzzles/Resources/PeekedPresents)
        Say(Person(scene, PartyPeople.Meera), "meera", "Peek at my presents? Me? I would never! ...Well, not very much.");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "I only care about the cake, not the presents.");
        Say(Person(scene, PartyPeople.Mom), "mom", "I wrapped every present myself last night. They were perfect!");
        Say(Person(scene, PartyPeople.Dadi), "dadi", "When I was little, we never peeked. We were very patient children!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildTornPresentClue();
        BuildGlitterPenClue(scene);
        BuildDiaryClue();
    }

    // Clue 1: a present with one corner torn open, and pink glitter all round the tear
    static void BuildTornPresentClue()
    {
        Vector3 spot = new Vector3(6.0f, F, 1.45f); // on the floor in front of the presents table, with the bigger presents
        Transform clue = ClueBuilder.MakeClueArea("Clue - Torn Present", null, spot, new Vector3(0.34f, 0.32f, 0.34f), new Vector3(0f, 0.13f, 0f));
        Transform present = PartyProps.Present(clue, Vector3.zero, new Vector3(0.22f, 0.22f, 0.22f), new Color(0.3f, 0.6f, 0.95f), Color.white, 0f);

        // The torn corner (facing the room): the brown box shows through, with a flap of paper hanging down
        Vector3 corner = new Vector3(-0.1f, 0.17f, -0.1f);
        Shapes.Part(PrimitiveType.Cube, "Torn Hole", corner + new Vector3(0.012f, 0f, 0.012f), new Vector3(0.08f, 0.09f, 0.08f), new Color(0.72f, 0.55f, 0.35f), present, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Torn Paper Flap", corner + new Vector3(-0.025f, -0.06f, 0.01f), new Vector3(0.006f, 0.07f, 0.07f), new Color(0.3f, 0.6f, 0.95f), new Vector3(0f, 0f, 35f), present, false, 0.5f);
        for (int i = 0; i < 12; i++)
        {
            System.Random r = new System.Random(60 + i);
            Vector3 speck = corner + new Vector3(((float)r.NextDouble() - 0.8f) * 0.07f, ((float)r.NextDouble() - 0.5f) * 0.1f, ((float)r.NextDouble() - 0.8f) * 0.07f);
            GameObject glitter = Shapes.Part(PrimitiveType.Sphere, "Glitter", speck, Vector3.one * 0.011f, GlitterPink, present, false, 1f);
            Shapes.Glow(glitter, GlitterPink * 0.4f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "One present has a corner torn open, just enough to peek inside. There is sparkly PINK GLITTER all round the tear!",
            "Look closely at the presents. Has one been opened a little?");
    }

    // Clue 2: Meera is holding a sparkly pink glitter pen, and her fingers are covered in glitter
    static void BuildGlitterPenClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, PartyPeople.Meera, "Clue - Glitter Pen", GlitterPink, 70, true);
        Vector3 palm = RightPalm(scene, PartyPeople.Meera);
        Transform pen = new GameObject("Glitter Pen").transform;
        pen.SetParent(Person(scene, PartyPeople.Meera).transform, false);
        pen.localPosition = palm + new Vector3(0f, 0.02f, 0.02f);
        pen.localRotation = Quaternion.Euler(60f, 0f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Pen Body", Vector3.zero, new Vector3(0.018f, 0.07f, 0.018f), GlitterPink, pen, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Pen Star", new Vector3(0f, 0.08f, 0f), new Vector3(0.04f, 0.04f, 0.01f), new Color(1f, 0.85f, 0.3f), pen, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera is holding a sparkly pink glitter pen - and her fingers are covered in the same pink glitter!",
            "Look at everyone's hands. Who has pink glitter?");
    }

    // Clue 3: Meera's diary, open on the sofa
    static void BuildDiaryClue()
    {
        Vector3 seat = PartyBuilder.SofaSeat + new Vector3(0.1f, 0.105f, 0.35f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Diary", null, seat, new Vector3(0.45f, 0.15f, 0.4f), new Vector3(0f, 0.03f, 0f));
        string[] lines = { "Dear Diary,", "", "Today is my", "BIRTHDAY!!", "I peeked at ONE", "present. Just a", "tiny peek! :)", "    - Meera" };
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.002f, 0f), 90f, new Color(0.95f, 0.45f, 0.7f), lines, 0.016f, new Color(0.75f, 0.15f, 0.5f));

        ClueBuilder.AddClue(clue.gameObject,
            "A pink diary is open on the sofa. It says: \"Today is my BIRTHDAY!! I peeked at ONE present. Just a tiny peek! - Meera\"",
            "Someone left a book open on the sofa. What does it say?");
    }
}
