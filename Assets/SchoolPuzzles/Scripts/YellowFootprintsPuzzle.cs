using UnityEngine;

// School puzzle 4 (easy): yellow paint footprints go all along the veranda into the staff room.
// Mrs. Sharma stepped in the spilled art paint without noticing and walked to the staff room for her tea.
// Three clues: the big sandal-shaped prints, her yellow soles, and the yellow fingerprint on her teacup.
public class YellowFootprintsPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "YellowFootprints/";
    const float F = SchoolBuilder.FloorY;

    static readonly Color PaintYellow = new Color(1f, 0.85f, 0.1f);
    static readonly Color TinRed = new Color(0.75f, 0.15f, 0.12f);
    static readonly Color TinBlue = new Color(0.15f, 0.35f, 0.75f);

    // Where the paint tins were knocked over (by the Class 5B door), and the path the footprints take
    static readonly Vector3 SpillSpot = new Vector3(-3.75f, F, 2.05f);
    static readonly Vector3[] PathPoints =
    {
        new Vector3(-3.3f, F, 1.9f),   // just past the spilled paint
        new Vector3(10.6f, F, 1.9f),   // all along the veranda
        new Vector3(11.0f, F, 3.3f),   // in through the staff room door
        new Vector3(11.35f, F, 5.2f),  // up to where Mrs. Sharma is standing
    };
    const float StepLength = 0.62f;   // a grown-up's step
    const float FeetApart = 0.11f;    // left and right feet

    public override string Title => "Yellow Footprints";

    public override string Story =>
        "Bright yellow footprints go all along the clean veranda! Mr. Kapoor is not happy.\n\nWho made them? Find all " +
        "3 clues.";

    public override string Question => "Who made the yellow footprints?";

    public override string Culprit => SchoolPeople.Sharma;

    public override string SolvedText =>
        "Correct! Mrs. Sharma stepped in spilled paint and walked to the staff room for tea. Her yellow sandals and " +
        "teacup gave her away!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Priya: return "Not Priya! The footprints are much bigger than a child's shoes.";
            case SchoolPeople.Aarav: return "Not Aarav! His shoes are dusty, not yellow. And the prints are grown-up size.";
            case SchoolPeople.Gopal: return "Not Gopal! He wears boots, but these prints are from sandals.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Sharma, new Vector3(11.6f, F, 5.7f)),
        new CastSpot(SchoolPeople.Priya, new Vector3(-2.4f, F, 1.25f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(3.0f, 0f, -3.2f)),
        new CastSpot(SchoolPeople.Gopal, new Vector3(6.0f, F, 1.0f)),
    };

    // The player starts on the veranda by the classroom, looking east along the footprints
    public override Vector3 PlayerStart => new Vector3(-5.6f, F, 1.5f);
    public override float PlayerFacing => 90f;

    // Set up the school for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(10, 30); // mid-morning
        BuildSpilledPaint();

        // What each person says (in SchoolPuzzles/Resources/YellowFootprints)
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "Yellow footprints? How strange! I've just been sitting here with my tea, marking homework.");
        Say(Person(scene, SchoolPeople.Priya), "priya", "The art paint tins were by our classroom door this morning. Somebody knocked them over!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "I was playing football in the playground. My shoes are dusty, not yellow!");
        Say(Person(scene, SchoolPeople.Gopal), "gopal", "I swept this whole veranda this morning. Now look at it!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildFootprintsClue();
        BuildYellowSandalsClue(scene);
        BuildTeacupClue();
    }

    // Three art paint tins by the classroom door: the yellow one knocked over in a big puddle
    static void BuildSpilledPaint()
    {
        Transform spill = new GameObject("Spilled Paint").transform;
        Shapes.Part(PrimitiveType.Cylinder, "Paint Puddle", SpillSpot + new Vector3(0.15f, 0.006f, -0.05f), new Vector3(0.6f, 0.003f, 0.45f), PaintYellow, spill, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Fallen Yellow Tin", SpillSpot + new Vector3(-0.08f, 0.08f, 0.05f), new Vector3(0.16f, 0.09f, 0.16f), PaintYellow * 0.9f, new Vector3(0f, 0f, 90f), spill, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Tin Mouth", SpillSpot + new Vector3(0.015f, 0.08f, 0.05f), new Vector3(0.14f, 0.002f, 0.14f), PaintYellow, new Vector3(0f, 0f, 90f), spill, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Red Paint Tin", SpillSpot + new Vector3(-0.25f, 0.09f, 0.3f), new Vector3(0.16f, 0.09f, 0.16f), TinRed, spill, true, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Blue Paint Tin", SpillSpot + new Vector3(0.0f, 0.09f, 0.38f), new Vector3(0.16f, 0.09f, 0.16f), TinBlue, spill, true, 0.6f);
        Transform label = SchoolProps.OnSurface(spill, "Tin Label", SpillSpot + new Vector3(-0.25f, 0.11f, 0.219f), Vector3.back);
        SchoolProps.Write(label, "ART", Vector2.zero, 0.04f, Color.white);
    }

    // Clue 1: big sandal-shaped yellow footprints from the paint to the staff room.
    // Every print can be clicked (each has its own small box), and they all give this one clue.
    static void BuildFootprintsClue()
    {
        Transform clue = new GameObject("Clue - Yellow Footprints").transform;
        int step = 0;
        for (int p = 0; p < PathPoints.Length - 1; p++)
        {
            Vector3 a = PathPoints[p], b = PathPoints[p + 1];
            Vector3 along = (b - a).normalized;
            Vector3 sideways = Vector3.Cross(Vector3.up, along);
            int count = Mathf.FloorToInt(Vector3.Distance(a, b) / StepLength);
            for (int i = 0; i < count; i++, step++)
            {
                float side = step % 2 == 0 ? -1f : 1f;
                Vector3 spot = a + along * (i * StepLength) + sideways * (side * FeetApart);
                float paintLeft = 1f - Mathf.Min(step / 40f, 0.55f); // the prints get fainter as the paint wears off
                BuildSandalPrint(clue, spot, Quaternion.LookRotation(along), paintLeft);
            }
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Yellow footprints go from the spilled paint into the staff room. They're grown-up sandals!",
            "Follow the yellow footprints.");
    }

    // One sandal print: a long sole with a separate round heel, and a small clickable box over it.
    // paintLeft = 1 for fresh, bright prints, smaller for the fainter ones further along.
    static void BuildSandalPrint(Transform parent, Vector3 position, Quaternion facing, float paintLeft)
    {
        Transform print = ClueBuilder.MakeClueArea("Sandal Print", parent, position + Vector3.up * 0.006f, new Vector3(0.24f, 0.15f, 0.4f), new Vector3(0f, 0.07f, 0f));
        print.localRotation = facing;
        Color paint = Color.Lerp(new Color(0.75f, 0.45f, 0.3f), PaintYellow, paintLeft); // fades towards the floor colour
        Shapes.Part(PrimitiveType.Sphere, "Sole Print", new Vector3(0f, 0f, 0.05f), new Vector3(0.1f, 0.003f, 0.19f), paint, print, false, 0.7f);
        Shapes.Part(PrimitiveType.Sphere, "Heel Print", new Vector3(0f, 0f, -0.1f), new Vector3(0.08f, 0.003f, 0.08f), paint, print, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Strap Mark", new Vector3(0f, 0.001f, 0.09f), new Vector3(0.1f, 0.002f, 0.015f), paint * 0.85f, print, false);
    }

    // Clue 2: yellow paint all over the soles of Mrs. Sharma's sandals
    static void BuildYellowSandalsClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, SchoolPeople.Sharma, "Clue - Yellow Sandals", new Vector3(0f, 0.05f, 0.12f), new Vector3(0.42f, 0.14f, 0.32f));
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 sole = new Vector3(side * 0.1f, -0.04f, -0.08f); // relative to the clue's middle
            Blobs(clue, sole, new Vector3(0.12f, 0.02f, 0.25f), 8, 0.05f, PaintYellow, 0.7f, 41 + side);
            // Paint on the front of each sandal, where it peeps out from under the sari (the rest is hidden by it)
            Blobs(clue, new Vector3(side * 0.1f, -0.02f, 0.01f), new Vector3(0.1f, 0.03f, 0.07f), 6, 0.05f, PaintYellow, 0.7f, 43 + side);
            Shapes.Part(PrimitiveType.Sphere, "Paint On Sandal Toe", new Vector3(side * 0.1f, -0.01f, 0.02f), new Vector3(0.1f, 0.035f, 0.08f), PaintYellow, clue, false, 0.7f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Mrs. Sharma's sandals are covered in yellow paint!",
            "Check everyone's shoes.");
    }

    // Clue 3: Mrs. Sharma's teacup on the staff table, with a yellow fingerprint on its handle
    static void BuildTeacupClue()
    {
        Vector3 spot = SchoolBuilder.StaffTableTop + new Vector3(0.45f, 0f, -0.85f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Teacup", null, spot, new Vector3(0.3f, 0.18f, 0.3f), new Vector3(0f, 0.06f, 0f));
        SchoolProps.Teacup(clue, Vector3.zero, new Color(0.95f, 0.92f, 0.85f));
        Shapes.Part(PrimitiveType.Sphere, "Yellow Fingerprint", new Vector3(0.057f, 0.045f, 0f), new Vector3(0.016f, 0.042f, 0.036f), PaintYellow, clue, false, 0.7f);
        Shapes.Part(PrimitiveType.Sphere, "Yellow Smudge", new Vector3(0.03f, 0.058f, -0.035f), new Vector3(0.034f, 0.03f, 0.008f), PaintYellow, clue, false, 0.7f);
        SchoolProps.ClosedBook(clue, new Vector3(-0.08f, 0f, 0.2f), 90f, new Color(0.85f, 0.45f, 0.1f), "5B HOMEWORK");
        Shapes.Part(PrimitiveType.Sphere, "Paint On Book", new Vector3(-0.05f, 0.015f, 0.15f), new Vector3(0.035f, 0.003f, 0.045f), PaintYellow, clue, false, 0.7f);

        ClueBuilder.AddClue(clue.gameObject,
            "Mrs. Sharma's teacup has a yellow fingerprint on it!",
            "Look at the cups on the staff table.");
    }
}
