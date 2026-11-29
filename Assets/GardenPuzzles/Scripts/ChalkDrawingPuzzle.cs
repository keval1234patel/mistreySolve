using UnityEngine;

// Garden puzzle 5 (easy): Dad just washed the garden path and now there is a chalk drawing on it.
// Meera drew it. Three clues: the cat drawing signed with a big "M", pink chalk dust on
// Meera's hands, and a box of chalk in her hoodie pocket.
public class ChalkDrawingPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "ChalkDrawing/";

    // Where the drawing is: on the main path, a few steps up the lawn from the patio
    static readonly Vector3 DrawingCentre = new Vector3(0f, 0.027f, -1.2f);

    // Chalk colours
    static readonly Color ChalkPink = new Color(1f, 0.55f, 0.75f);
    static readonly Color ChalkBlue = new Color(0.45f, 0.7f, 1f);
    static readonly Color ChalkYellow = new Color(1f, 0.93f, 0.4f);
    static readonly Color ChalkWhite = new Color(0.97f, 0.97f, 0.95f);
    const float LineWidth = 0.025f;   // how thick the chalk lines are
    const float LineHeight = 0.002f;

    public override string Title => "The Chalk Drawing on the Path";

    public override string Story =>
        "Dad spent all morning washing the garden path. Now there is a big chalk drawing all over it!\n\n" +
        "Find all 3 clues to find the artist.";

    public override string Question => "Who drew on the path?";

    public override string Culprit => "Meera";

    public override string SolvedText =>
        "Correct! Meera drew the cat. It is signed with an 'M' for Meera, and her hands are pink with chalk dust!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan": return "Not Rohan! His name starts with 'R', and his hands are clean.";
            case "Dad": return "Not Dad! He just washed that path. Whose name starts with 'M'?";
            case "Raju": return "Not Raju! His name starts with 'R', not 'M'.";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each suspect says (in GardenPuzzles/Resources/ChalkDrawing)
        Say(scene.meera, "meera", "I love cats! But... I didn't draw anything. Not even a little bit.");
        Say(scene.rohan, "rohan", "I can't draw cats. I can only draw cricket bats!");
        Say(scene.dad, "dad", "I spent all morning washing that path!");
        Say(scene.raju, "raju", "It's a lovely drawing of a cat, but I only draw with seeds and soil.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildDrawingClue();
        BuildChalkyHandsClue(scene.meera.transform, scene.meeraRightPalm);
        BuildChalkBoxClue(scene.meera.transform);
    }

    // Clue 1: a big chalk cat on the path, signed with a big "M" in the corner.
    // It faces the patio, so it is the right way up when the player walks towards it.
    static void BuildDrawingClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Chalk Drawing", null, DrawingCentre,
            new Vector3(0.95f, 0.12f, 1.35f), new Vector3(0f, 0.04f, 0f));

        // Cat: a round body, a round head with two pointy ears, eyes, whiskers and a curly tail
        Vector3 body = new Vector3(0f, 0f, -0.15f), head = new Vector3(0f, 0f, 0.22f);
        GroundCircle(clue, body, 0.2f, LineWidth, ChalkPink);
        GroundCircle(clue, head, 0.13f, LineWidth, ChalkPink, 12);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 earBase1 = head + new Vector3(side * 0.04f, 0f, 0.12f), earBase2 = head + new Vector3(side * 0.12f, 0f, 0.05f);
            Vector3 earTip = head + new Vector3(side * 0.12f, 0f, 0.2f);
            Strip(clue, earBase1, earTip, LineWidth, LineHeight, ChalkPink);
            Strip(clue, earBase2, earTip, LineWidth, LineHeight, ChalkPink);
            Shapes.Part(PrimitiveType.Cylinder, "Chalk Eye", head + new Vector3(side * 0.05f, 0f, 0.03f), new Vector3(0.03f, LineHeight, 0.03f), ChalkBlue, clue, false);
            for (int w = -1; w <= 1; w++)
                Strip(clue, head + new Vector3(side * 0.06f, 0f, -0.03f), head + new Vector3(side * 0.2f, 0f, -0.03f + w * 0.04f), 0.01f, LineHeight, ChalkWhite);
        }
        Strip(clue, body + new Vector3(0.18f, 0f, -0.1f), body + new Vector3(0.32f, 0f, 0.02f), LineWidth, LineHeight, ChalkPink);
        Strip(clue, body + new Vector3(0.32f, 0f, 0.02f), body + new Vector3(0.3f, 0f, 0.15f), LineWidth, LineHeight, ChalkPink);

        // A yellow sun in the top corner
        GroundCircle(clue, new Vector3(-0.3f, 0f, 0.5f), 0.07f, LineWidth, ChalkYellow, 10);
        for (int r = 0; r < 8; r++)
        {
            Vector3 dir = Quaternion.Euler(0f, r * 45f, 0f) * Vector3.forward;
            Strip(clue, new Vector3(-0.3f, 0f, 0.5f) + dir * 0.1f, new Vector3(-0.3f, 0f, 0.5f) + dir * 0.15f, 0.015f, LineHeight, ChalkYellow);
        }

        // The signature: a big blue "M" in the bottom corner (read from the patio side)
        Vector3 m = new Vector3(0.22f, 0f, -0.5f);
        Vector3 bottomLeft = m + new Vector3(-0.1f, 0f, -0.08f), topLeft = m + new Vector3(-0.1f, 0f, 0.08f);
        Vector3 middle = m + new Vector3(0f, 0f, -0.02f);
        Vector3 topRight = m + new Vector3(0.1f, 0f, 0.08f), bottomRight = m + new Vector3(0.1f, 0f, -0.08f);
        Strip(clue, bottomLeft, topLeft, LineWidth, LineHeight, ChalkBlue);
        Strip(clue, topLeft, middle, LineWidth, LineHeight, ChalkBlue);
        Strip(clue, middle, topRight, LineWidth, LineHeight, ChalkBlue);
        Strip(clue, topRight, bottomRight, LineWidth, LineHeight, ChalkBlue);

        ClueBuilder.AddClue(clue.gameObject,
            "A big chalk drawing of a cat is on the clean path. In the corner it is signed with a big letter 'M'!",
            "Look at the garden path. Is there a name on the drawing?");
    }

    // Clue 2: Meera's hands are covered in pink chalk dust - the same pink as the cat
    static void BuildChalkyHandsClue(Transform meera, Vector3 rightPalm)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Chalky Hands", meera, rightPalm,
            new Vector3(0.14f, 0.16f, 0.18f), new Vector3(0f, 0f, 0.04f));
        Blobs(clue, new Vector3(0f, 0f, 0.03f), new Vector3(0.045f, 0.06f, 0.09f), 10, 0.022f, ChalkPink, 0f, 8);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's hands are covered in pink chalk dust - the same pink as the cat drawing!",
            "Chalk leaves dust on your fingers. Look at everyone's hands.");
    }

    // Clue 3: a box of coloured chalk sticking out of Meera's hoodie pocket
    static void BuildChalkBoxClue(Transform meera)
    {
        Vector3 pocket = PeopleBuilder.MeeraPocket + new Vector3(-0.06f, 0.02f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Chalk Box", meera, pocket,
            new Vector3(0.16f, 0.18f, 0.12f), new Vector3(0f, 0.02f, 0.04f));

        Shapes.Part(PrimitiveType.Cube, "Chalk Box", new Vector3(0f, 0.02f, 0.012f), new Vector3(0.08f, 0.07f, 0.025f), new Color(0.95f, 0.85f, 0.3f), clue, false, 0.2f);
        Color[] sticks = { ChalkPink, ChalkBlue, ChalkYellow, ChalkWhite };
        for (int i = 0; i < sticks.Length; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Chalk Stick", new Vector3(-0.027f + i * 0.018f, 0.07f, 0.012f), new Vector3(0.014f, 0.025f, 0.014f), sticks[i], clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "A box of coloured chalk is sticking out of Meera's hoodie pocket!",
            "Where would you keep chalk? Look in everyone's pockets.");
    }
}
