using UnityEngine;

// Museum puzzle 10 (easy): THE BIG MOUNTAIN painting in the art gallery is hanging upside down! Mr. Das dusted the
// paintings early in the morning, but he forgot his glasses and hung one back the wrong way. Three clues: the
// upside-down painting, a feather duster on the floor under it, and Mr. Das's glasses on his desk next to his list
// ("DUST THE PAINTINGS at 8:00").
public class UpsideDownPaintingPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "UpsideDownPainting/";

    const int MountainPainting = 1;

    public override string Title => "The Upside-Down Painting";

    public override string Story =>
        "One of the paintings in the art gallery is hanging upside down! Dr. Iyer is shocked.\n\nWho hung it the " +
        "wrong way? Find all 3 clues.";

    public override string Question => "Who hung the painting upside down?";

    public override string Culprit => MuseumPeople.Das;

    public override string SolvedText =>
        "Correct! Mr. Das dusted the paintings at 8:00, but he forgot his glasses and hung one back upside down. " +
        "Now he always wears his glasses!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case MuseumPeople.Iyer: return "Not Dr. Iyer! She found the painting, and she was shocked.";
            case MuseumPeople.Nina: return "Not Nina! Who was dusting the paintings at 8:00?";
            case MuseumPeople.Mom: return "Not Mom! The museum opened at 9:00. She came after the dusting.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Iyer, AtGallery),
        DasAtDesk,
        NinaAtDesk,
        new CastSpot(MuseumPeople.Mom, AtEastBench),
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in MuseumPuzzles/Resources/UpsideDownPainting)
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "The Big Mountain painting is upside down! The mountain is hanging from the sky. Who did this?");
        Say(Person(scene, MuseumPeople.Das), "das", "Good morning! I start work very early, before everybody else.");
        Say(Person(scene, MuseumPeople.Nina), "nina", "Upside down? Oh dear! I've been at the information desk all morning.");
        Say(Person(scene, MuseumPeople.Mom), "mom", "We just got here! The museum opened at 9:00.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildPaintingClue();
        BuildDusterClue();
        BuildGlassesClue();
    }

    // Clue 1: THE BIG MOUNTAIN, hanging upside down
    static void BuildPaintingClue()
    {
        Transform picture = MuseumBuilder.Paintings[MountainPainting];
        picture.localRotation *= Quaternion.Euler(0f, 0f, 180f);
        Vector3 spot = MuseumBuilder.PaintingSpots[MountainPainting] + Vector3.left * 0.1f;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Upside-Down Painting", null, spot, new Vector3(0.3f, 1.3f, 1.6f), Vector3.zero);

        ClueBuilder.AddClue(clue.gameObject,
            "THE BIG MOUNTAIN painting is upside down! The snow is at the bottom, and the grass is in the sky.",
            "Look at the paintings in the art gallery.");
    }

    // Clue 2: a feather duster on the floor under the painting
    static void BuildDusterClue()
    {
        Vector3 floor = new Vector3(MuseumBuilder.MaxX - 0.5f, 0f, MuseumBuilder.PaintingSpots[MountainPainting].z + 0.3f);
        Transform clue = ClueAt("Clue - Feather Duster", floor, new Vector3(0.7f, 0.3f, 0.7f));
        Shapes.Part(PrimitiveType.Cylinder, "Duster Handle", new Vector3(0f, 0.02f, -0.15f), new Vector3(0.025f, 0.2f, 0.025f), new Color(0.5f, 0.3f, 0.15f), new Vector3(90f, 20f, 0f), clue, false, 0.4f);
        Color[] feathers = { new Color(0.95f, 0.4f, 0.6f), new Color(1f, 0.85f, 0.3f), new Color(0.4f, 0.7f, 1f), new Color(0.95f, 0.4f, 0.6f) };
        for (int i = 0; i < 9; i++)
        {
            float a = (i - 4) * 14f;
            Quaternion turn = Quaternion.Euler(0f, 20f + a, 0f);
            Shapes.Part(PrimitiveType.Sphere, "Duster Feather", turn * new Vector3(0f, 0.04f, 0.14f) + new Vector3(0.07f, 0f, 0f), new Vector3(0.06f, 0.05f, 0.22f), feathers[i % 4], turn.eulerAngles, clue, false, 0.2f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "A feather duster on the floor, under the painting. Someone was dusting the paintings!",
            "Look on the floor under the upside-down painting.");
    }

    // Clue 3: Mr. Das's glasses on his desk, next to his list of jobs
    static void BuildGlassesClue()
    {
        Transform clue = ClueAt("Clue - Glasses and List", MuseumBuilder.GuardDeskTop + new Vector3(-0.1f, 0f, 0.12f), new Vector3(0.75f, 0.4f, 0.5f));
        PaperNote(clue, new Vector3(-0.13f, 0.002f, 0f), 180f, new Vector2(0.26f, 0.2f), "MR. DAS - JOBS\n7:30 open doors\n8:00 DUST THE\nPAINTINGS\n9:00 open museum", 0.022f);
        Transform glasses = new GameObject("Reading Glasses").transform;
        glasses.SetParent(clue, false);
        glasses.localPosition = new Vector3(0.17f, 0.012f, 0f);
        glasses.localRotation = Quaternion.Euler(0f, 15f, 0f);
        Color frame = new Color(0.15f, 0.15f, 0.18f);
        for (int side = -1; side <= 1; side += 2)
        {
            CarnivalProps.TossRing(glasses, new Vector3(side * 0.045f, 0f, 0f), 0.035f, frame, Vector3.zero);
            GameObject lens = Shapes.Part(PrimitiveType.Cylinder, "Lens Glass", new Vector3(side * 0.045f, 0f, 0f), new Vector3(0.065f, 0.002f, 0.065f), new Color(0.8f, 0.92f, 1f), glasses, false, 0.98f);
            Shapes.SeeThrough(lens, 0.4f);
            Shapes.Part(PrimitiveType.Cube, "Glasses Arm", new Vector3(side * 0.08f, 0f, 0.06f), new Vector3(0.008f, 0.008f, 0.12f), frame, glasses, false, 0.6f);
        }
        Shapes.Part(PrimitiveType.Cube, "Glasses Bridge", new Vector3(0f, 0.005f, 0f), new Vector3(0.025f, 0.008f, 0.008f), frame, glasses, false, 0.6f);

        ClueBuilder.AddClue(clue.gameObject,
            "Glasses on the guard's desk, and his list: 8:00 DUST THE PAINTINGS. Could he see well without them?",
            "Look on the guard's desk by the doors.");
    }
}
