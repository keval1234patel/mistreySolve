using UnityEngine;

// School puzzle 3 (easy): the big flower pot outside Class 5B is smashed. Rohan was kicking his
// football on the veranda; it broke the pot and rolled into the classroom. Three clues: the ball with
// a big "R" under a desk, soil on Rohan's knees, and his empty football bag.
public class FlowerPotPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "FlowerPot/";
    const float F = SchoolBuilder.FloorY;

    static readonly Color Clay = new Color(0.72f, 0.36f, 0.22f);
    static readonly Color Soil = new Color(0.27f, 0.18f, 0.11f);
    static readonly Color LeafGreen = new Color(0.22f, 0.45f, 0.2f);

    public override string Title => "The Broken Flower Pot";

    public override string Story =>
        "CRASH! The big flower pot on the veranda, right outside Class 5B, lies in pieces. There is soil everywhere!\n\n" +
        "Who broke it? Find all 3 clues.";

    public override string Question => "Who broke the flower pot?";

    public override string Culprit => SchoolPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan was kicking his football on the veranda. It smashed the pot and rolled into the classroom, " +
        "so he knelt down to tidy the mess and hid the ball under a desk!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Aarav: return "Not Aarav! The football with the big R is Rohan's, and Aarav's knees are clean.";
            case SchoolPeople.Priya: return "Not Priya! She doesn't play football, and her uniform is clean.";
            case SchoolPeople.Sharma: return "Not Mrs. Sharma! Teachers don't kick footballs on the veranda.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Rohan, new Vector3(-6.4f, F, 2.2f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(-8.5f, 0f, -2.6f)),
        new CastSpot(SchoolPeople.Priya, new Vector3(-2.3f, F, 1.6f)),
        new CastSpot(SchoolPeople.Sharma, new Vector3(-10.2f, F, 1.4f)),
    };

    // The player starts on the veranda near the classroom door, looking west at the broken pot
    public override Vector3 PlayerStart => new Vector3(-4.4f, F, 1.2f);
    public override float PlayerFacing => -90f;

    // Set up the school for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(11, 10); // break time
        BuildBrokenPot();

        // What each person says (in SchoolPuzzles/Resources/FlowerPot)
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "Football? I've just been sitting here reading my book. Very quietly!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "We're not allowed to play football on the veranda. I was out on the playground!");
        Say(Person(scene, SchoolPeople.Priya), "priya", "I heard a big crash, and then someone running into our classroom!");
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "No football near the classrooms. That is the school rule!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildFootballClue();
        BuildSoilyKneesClue(scene);
        BuildFootballBagClue();
    }

    // The smashed pot: curved pieces of clay, a heap of spilled soil and the plant lying on its side
    static void BuildBrokenPot()
    {
        SchoolBuilder.ClassroomPot.gameObject.SetActive(false);
        Transform mess = new GameObject("Broken Pot").transform;
        Vector3 c = SchoolBuilder.ClassroomPotSpot;

        Shapes.Part(PrimitiveType.Cylinder, "Pot Base", c + new Vector3(0f, 0.04f, 0f), new Vector3(0.36f, 0.04f, 0.36f), Clay, mess, false, 0.2f);
        System.Random random = new System.Random(303); // same pieces every time
        for (int i = 0; i < 11; i++)
        {
            float angle = i * 33f;
            float distance = 0.25f + (float)random.NextDouble() * 0.55f;
            Vector3 spot = c + Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, distance);
            float size = 0.08f + (float)random.NextDouble() * 0.1f;
            Shapes.Part(PrimitiveType.Cube, "Pot Piece", spot + Vector3.up * 0.015f, new Vector3(size, 0.015f, size * 0.7f), Clay * (0.9f + 0.1f * (i % 2)), new Vector3((float)random.NextDouble() * 30f, angle, (float)random.NextDouble() * 25f), mess, false, 0.2f);
        }
        // The rim lying in two curved pieces
        Shapes.Part(PrimitiveType.Cube, "Rim Piece", c + new Vector3(0.35f, 0.03f, -0.1f), new Vector3(0.22f, 0.04f, 0.05f), Clay * 0.9f, new Vector3(0f, 30f, 0f), mess, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Rim Piece", c + new Vector3(-0.3f, 0.03f, 0.2f), new Vector3(0.18f, 0.04f, 0.05f), Clay * 0.9f, new Vector3(0f, -50f, 0f), mess, false, 0.2f);

        // Spilled soil and the plant knocked over
        Shapes.Part(PrimitiveType.Sphere, "Soil Heap", c + new Vector3(0.1f, 0.03f, 0.05f), new Vector3(0.6f, 0.08f, 0.5f), Soil, mess, false, 0.05f);
        Blobs(mess, c + new Vector3(0.25f, 0.01f, 0.1f), new Vector3(1.2f, 0.01f, 0.9f), 18, 0.06f, Soil, 0.05f, 304);
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Sphere, "Fallen Leaves", c + new Vector3(0.4f + i * 0.08f, 0.09f, -0.15f + (i % 2) * 0.1f), new Vector3(0.2f, 0.14f, 0.18f), LeafGreen * (0.9f + 0.05f * i), mess, false, 0.15f);
        Shapes.Part(PrimitiveType.Sphere, "Root Ball", c + new Vector3(0.25f, 0.08f, -0.08f), new Vector3(0.18f, 0.14f, 0.16f), Soil * 0.9f, mess, false);
    }

    // Clue 1: Rohan's football (with a big "R" and soil on it), hidden under a desk in Class 5B
    static void BuildFootballClue()
    {
        Vector3 floor = new Vector3(SchoolBuilder.DeskRowsX[3] - 0.02f, F, SchoolBuilder.DeskColumnsZ[0] - 0.42f); // half under the desk, by the walkway along the wall
        Transform clue = ClueBuilder.MakeClueArea("Clue - Football", null, floor, new Vector3(0.4f, 0.3f, 0.4f), new Vector3(0f, 0.12f, 0f));
        SchoolProps.Football(clue, new Vector3(0f, 0.11f, 0f));
        Blobs(clue, new Vector3(0.06f, 0.1f, -0.04f), new Vector3(0.06f, 0.1f, 0.06f), 6, 0.03f, Soil, 0.1f, 305);

        // A big red "R" written on the ball, facing the walkway
        Vector3 facing = new Vector3(0.3f, 0f, -1f).normalized; // towards the walkway and the door
        Transform letter = SchoolProps.OnSurface(clue, "Letter R", new Vector3(0f, 0.12f, 0f) + facing * 0.108f, facing);
        SchoolProps.Write(letter, "R", Vector2.zero, 0.07f, new Color(0.85f, 0.1f, 0.1f));

        ClueBuilder.AddClue(clue.gameObject,
            "A football is hiding under a desk in Class 5B. It has a big red \"R\" on it - and soil from the flower pot stuck to it!",
            "Something rolled away after the crash. Look under the desks in the classroom!");
    }

    // Clue 2: fresh soil on the knees of Rohan's trousers
    static void BuildSoilyKneesClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, SchoolPeople.Rohan, "Clue - Soily Knees", new Vector3(0f, 0.5f, 0.12f), new Vector3(0.4f, 0.3f, 0.22f));
        for (int side = -1; side <= 1; side += 2)
            Blobs(clue, new Vector3(side * 0.1f, 0f, -0.05f), new Vector3(0.1f, 0.1f, 0.02f), 7, 0.04f, Soil, 0.05f, 306 + side);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's trousers have fresh soil on both knees - as if he knelt down by a broken flower pot to pick up the pieces!",
            "Look at everyone's clothes. Who has soil on them?");
    }

    // Clue 3: Rohan's school bag on the veranda bench, with his empty football net bag hanging out of it
    static void BuildFootballBagClue()
    {
        Vector3 seat = new Vector3(-9.3f, F + 0.465f, 2.45f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Football Bag", null, seat, new Vector3(0.7f, 0.6f, 0.45f), new Vector3(0.1f, 0.25f, 0f));
        SchoolProps.SchoolBag(clue, Vector3.zero, 180f, new Color(0.85f, 0.25f, 0.15f));

        // The empty net bag for a football: a green string bag hanging over the front of the bench
        Color net = new Color(0.15f, 0.5f, 0.25f);
        Vector3 bag = new Vector3(0.35f, 0.02f, -0.12f);
        Shapes.Part(PrimitiveType.Cube, "Net Bag", bag, new Vector3(0.22f, 0.02f, 0.3f), net, new Vector3(0f, 20f, 0f), clue, false, 0.1f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cube, "Net String", bag + new Vector3(-0.08f + i * 0.055f, 0.012f, 0f), new Vector3(0.008f, 0.006f, 0.3f), net * 0.7f, new Vector3(0f, 20f, 0f), clue, false);
        Shapes.Part(PrimitiveType.Cube, "Name Tag", bag + new Vector3(0.05f, 0.022f, -0.1f), new Vector3(0.1f, 0.003f, 0.05f), Color.white, new Vector3(0f, 20f, 0f), clue, false);
        Transform tag = SchoolProps.FlatOn(clue, "Name Tag Words", bag + new Vector3(0.05f, 0.025f, -0.1f), 200f);
        SchoolProps.Write(tag, "ROHAN", Vector2.zero, 0.022f, SchoolProps.Ink);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's school bag is open on the veranda bench. His football net bag is empty - and it has his name on it!",
            "Check the school bags on the veranda.");
    }
}
