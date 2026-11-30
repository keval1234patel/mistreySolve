using UnityEngine;

// School puzzle 5 (easy): the classroom is full of paper planes after assembly.
// Aarav stayed behind and folded his maths homework into planes. Three clues: an unfolded plane
// with his name on it, his notebook with pages torn out, and more planes stuffed in his bag.
public class PaperPlanesPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "PaperPlanes/";
    const float F = SchoolBuilder.FloorY;

    static readonly Color PageWhite = new Color(0.97f, 0.97f, 0.94f);
    static readonly Color AaravsBag = new Color(0.2f, 0.5f, 0.3f);

    // Aarav's desk (third row, north column) and the bench behind it
    const int AaravRow = 2, AaravColumn = 2;

    public override string Title => "The Paper Plane Attack";

    public override string Story =>
        "When Class 5B came back from morning assembly, the classroom was full of paper planes! " +
        "On the desks, on the floor, even on the window sills!\n\n" +
        "Who made them all? Find all 3 clues.";

    public override string Question => "Who made all the paper planes?";

    public override string Culprit => SchoolPeople.Aarav;

    public override string SolvedText =>
        "Correct! Aarav stayed behind during assembly and folded his maths homework into a whole air force of paper planes! " +
        "The torn notebook and the planes in his bag give him away.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Rohan: return "Not Rohan! The planes are made from Aarav's homework, not his.";
            case SchoolPeople.Meera: return "Not Meera! She was singing at assembly.";
            case SchoolPeople.Priya: return "Not Priya! She was at assembly with the rest of the class.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Aarav, new Vector3(-6.0f, F, SchoolBuilder.NorthAisleStandZ)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(-8.6f, F, SchoolBuilder.NorthAisleStandZ)),
        new CastSpot(SchoolPeople.Meera, new Vector3(-7.2f, F, SchoolBuilder.SouthAisleStandZ)),
        new CastSpot(SchoolPeople.Priya, new Vector3(-3.9f, F, 9.2f)),
    };

    public override Vector3 PlayerStart => SchoolBuilder.ClassroomStart;
    public override float PlayerFacing => SchoolBuilder.ClassroomStartFacing;

    // Set up the classroom for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(9, 30); // just after assembly
        ScatterPaperPlanes();

        // What each person says (in SchoolPuzzles/Resources/PaperPlanes)
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "Paper planes? Wow! Who made those? They fly really well!");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "I can't even fold a paper plane. Mine always crash straight down!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "I was at assembly, singing in the front row.");
        Say(Person(scene, SchoolPeople.Priya), "priya", "As class monitor, I was at assembly too. I always stand at the front.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildUnfoldedPlaneClue();
        BuildTornNotebookClue();
        BuildBagOfPlanesClue();
    }

    // Paper planes everywhere: on desks, benches, the floor, window sills and the teacher's desk (not clues)
    static void ScatterPaperPlanes()
    {
        Transform planes = new GameObject("Paper Planes").transform;
        System.Random random = new System.Random(505); // the same mess every time
        for (int i = 0; i < 14; i++)
        {
            int row = i % SchoolBuilder.DeskRowsX.Length, column = (i / 4) % SchoolBuilder.DeskColumnsZ.Length;
            if (row == AaravRow && column == AaravColumn) continue; // his desk has the notebook on it
            bool onFloor = i % 3 == 0;
            Vector3 desk = SchoolBuilder.DeskTop(row, column);
            Vector3 spot = onFloor
                ? new Vector3(desk.x + 0.6f, F + 0.012f, desk.z + 0.75f)      // on the floor in the aisle
                : desk + new Vector3(0f, 0.012f, (float)random.NextDouble() * 0.6f - 0.3f);
            float yaw = (float)random.NextDouble() * 360f;
            SchoolProps.PaperPlane(planes, spot, new Vector3(0f, yaw, onFloor ? 15f : 0f), PageWhite);
        }
        // Two on the window sills, one on the blackboard ledge, one on the teacher's chair
        SchoolProps.PaperPlane(planes, new Vector3(-10.8f, F + 0.95f, 3.2f), new Vector3(0f, 80f, 0f), PageWhite);
        SchoolProps.PaperPlane(planes, new Vector3(-7.8f, F + 0.95f, 3.2f), new Vector3(0f, 100f, 0f), PageWhite);
        SchoolProps.PaperPlane(planes, new Vector3(SchoolBuilder.BlackboardFaceX + 0.06f, SchoolBuilder.BlackboardCentre.y - 0.63f, 8f), new Vector3(0f, 0f, 0f), PageWhite);
        SchoolProps.PaperPlane(planes, SchoolBuilder.TeacherChairSpot + new Vector3(0f, 0.48f, 0f), new Vector3(0f, 30f, 0f), PageWhite);
    }

    // Clue 1: one plane unfolded on Mrs. Sharma's desk - it is Aarav's maths homework
    static void BuildUnfoldedPlaneClue()
    {
        Vector3 spot = SchoolBuilder.TeacherDeskTop + new Vector3(0.12f, 0f, -0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Unfolded Plane", null, spot, new Vector3(0.3f, 0.1f, 0.36f), new Vector3(0f, 0.03f, 0f));

        // The flattened page: readable from the class side (its top points west)
        Transform page = SchoolProps.Note(clue, new Vector3(0f, 0.002f, 0f), -90f, new Vector2(0.21f, 0.28f), "", 0.02f, SchoolProps.Ink);
        SchoolProps.Write(page, "MATHS HOMEWORK\nName: AARAV  5B\n\n7 x 8 = 56\n9 x 6 = 54\n12 x 3 = 36", new Vector2(0f, 0.02f), 0.019f, SchoolProps.Ink);
        SchoolProps.Line(page, new Vector2(0f, -0.14f), new Vector2(0f, 0.14f), 0.002f, new Color(0.75f, 0.75f, 0.75f), 0.006f); // fold lines
        SchoolProps.Line(page, new Vector2(-0.1f, 0.06f), new Vector2(0f, 0.14f), 0.002f, new Color(0.75f, 0.75f, 0.75f), 0.006f);
        SchoolProps.Line(page, new Vector2(0.1f, 0.06f), new Vector2(0f, 0.14f), 0.002f, new Color(0.75f, 0.75f, 0.75f), 0.006f);

        ClueBuilder.AddClue(clue.gameObject,
            "Someone unfolded one of the planes on Mrs. Sharma's desk. It's a page of maths homework - and the name on it says AARAV!",
            "Has anyone unfolded a plane? Look on the teacher's desk.");
    }

    // Clue 2: Aarav's maths notebook on his desk, with lots of pages torn out
    static void BuildTornNotebookClue()
    {
        Vector3 spot = SchoolBuilder.DeskTop(AaravRow, AaravColumn) + new Vector3(0f, 0f, -0.15f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Torn Notebook", null, spot, new Vector3(0.4f, 0.1f, 0.5f), new Vector3(0f, 0.03f, 0f));

        string[] lines = { "AARAV - MATHS", "", "5 x 5 = 25", "6 x 4 = 24" };
        Transform book = SchoolProps.OpenBook(clue, new Vector3(0f, 0.002f, 0f), -90f, new Color(0.15f, 0.45f, 0.75f), lines, 0.016f, SchoolProps.Ink);

        // Ragged stubs of torn-out pages along the spine
        for (int i = 0; i < 9; i++)
            Shapes.Part(PrimitiveType.Cube, "Torn Page Stub", new Vector3(0.008f + (i % 3) * 0.004f, 0.12f - i * 0.03f, -0.024f - (i % 2) * 0.002f), new Vector3(0.012f + (i % 3) * 0.006f, 0.022f, 0.002f), PageWhite, new Vector3(0f, 0f, (i % 2 == 0 ? 20f : -15f)), book, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Aarav's maths notebook is open on his desk. Lots of pages have been torn out - you can see the ragged edges!",
            "Look at the notebooks on the desks. Whose is missing pages?");
    }

    // Clue 3: Aarav's school bag on his bench, stuffed with more folded paper planes
    static void BuildBagOfPlanesClue()
    {
        Vector3 seat = SchoolBuilder.BenchSeat(AaravRow, AaravColumn) + new Vector3(0f, 0.02f, 0.25f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Bag of Planes", null, seat, new Vector3(0.4f, 0.65f, 0.45f), new Vector3(0f, 0.28f, 0f));
        SchoolProps.SchoolBag(clue, Vector3.zero, 90f, AaravsBag);

        // Planes poking out of the top of the bag (and one fallen on the bench)
        for (int i = 0; i < 4; i++)
            SchoolProps.PaperPlane(clue, new Vector3(-0.01f, 0.48f + i * 0.02f, -0.08f + i * 0.05f), new Vector3(-60f + i * 10f, 90f + i * 25f, 0f), PageWhite);
        SchoolProps.PaperPlane(clue, new Vector3(0.02f, 0.01f, -0.22f), new Vector3(0f, 40f, 0f), PageWhite);

        ClueBuilder.AddClue(clue.gameObject,
            "Aarav's school bag is stuffed with even more folded paper planes!",
            "Look inside the school bags.");
    }
}
