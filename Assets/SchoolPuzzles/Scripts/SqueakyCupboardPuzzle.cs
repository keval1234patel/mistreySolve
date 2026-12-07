using UnityEngine;

// School puzzle 6 (medium): a kitten was hiding in the Class 5B cupboard. Meera rescued it from the
// rain and hid it there with her milk. Three clues point at her (the saucer of milk, kitten hairs on
// her clothes, her empty lunch box and milk carton) and one is a trick: Gopal's torch by the cupboard
// (he only came to find out what was squeaking).
public class SqueakyCupboardPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "SqueakyCupboard/";
    const float F = SchoolBuilder.FloorY;

    static readonly Color KittenHair = new Color(0.95f, 0.58f, 0.22f);
    static readonly Color MeerasBoxPink = new Color(0.95f, 0.45f, 0.65f);

    // The bottom shelf inside the steel cupboard (the cupboard's doors face east)
    static readonly Vector3 CupboardFloor = new Vector3(SchoolBuilder.CupboardSpot.x + 0.03f, F + 0.12f, SchoolBuilder.CupboardSpot.z);

    public override string Title => "The Squeaky Cupboard";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Squeak! Squeak! Strange little sounds were coming from the class cupboard. When Mrs. Sharma opened it... " +
        "a tiny kitten was hiding inside!\n\n" +
        "Someone brought it to school. Find all 4 clues - but be careful, one clue is a trick!";

    public override string Question => "Who hid the kitten in the cupboard?";

    public override string Culprit => SchoolPeople.Meera;

    public override string SolvedText =>
        "Correct! Meera found the kitten shivering in the rain this morning, hid it in the cupboard and gave it her milk. " +
        "Mrs. Sharma says the kitten can live with Gopal at the gate - and Meera can visit every day!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SchoolPeople.Aarav: return "Not Aarav! He is scared of cats, and there are no kitten hairs on him.";
            case SchoolPeople.Gopal: return "Not Gopal! He only came with his torch to find out what was squeaking. Whose clothes have kitten hairs on them?";
            case SchoolPeople.Sharma: return "Not Mrs. Sharma! She got a big surprise when she opened the cupboard.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Meera, new Vector3(-10.0f, F, SchoolBuilder.NorthAisleStandZ)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(-3.9f, F, 9.2f)),
        new CastSpot(SchoolPeople.Gopal, new Vector3(-10.9f, F, 10.4f)),
        new CastSpot(SchoolPeople.Sharma, new Vector3(-11.0f, SchoolBuilder.DaisTop, 9.0f)),
    };

    public override Vector3 PlayerStart => SchoolBuilder.ClassroomStart;
    public override float PlayerFacing => SchoolBuilder.ClassroomStartFacing;

    // Set up the classroom for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SchoolBuilder.SetEveryClock(10, 30);
        SchoolBuilder.OpenCupboard(90f);

        // The kitten sits on a folded towel on the bottom shelf, looking out of the open cupboard
        Shapes.Part(PrimitiveType.Cube, "Folded Towel", CupboardFloor + new Vector3(0f, 0.015f, 0.18f), new Vector3(0.3f, 0.03f, 0.3f), new Color(0.6f, 0.8f, 0.95f), null, false, 0.05f);
        SchoolProps.Kitten(null, CupboardFloor + new Vector3(0f, 0.03f, 0.18f), 90f);

        // What each person says (in SchoolPuzzles/Resources/SqueakyCupboard)
        Say(Person(scene, SchoolPeople.Meera), "meera", "A kitten? In the cupboard? Wow... how very surprising!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "I'm scared of cats! I would never put one in a cupboard.");
        Say(Person(scene, SchoolPeople.Gopal), "gopal", "I heard squeaking and came running with my torch. I thought it was a mouse!");
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "When I opened the cupboard, there it was, drinking milk!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildSaucerClue();
        BuildKittenHairClue(scene);
        BuildLunchBoxClue();
        BuildTorchClue();
    }

    // Clue 1: a saucer of milk inside the cupboard, next to the kitten
    static void BuildSaucerClue()
    {
        Vector3 spot = CupboardFloor + new Vector3(0.03f, 0f, -0.2f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Saucer of Milk", null, spot, new Vector3(0.3f, 0.12f, 0.3f), new Vector3(0f, 0.05f, 0f));
        SchoolProps.SaucerOfMilk(clue, Vector3.zero);

        ClueBuilder.AddClue(clue.gameObject,
            "There's a saucer of milk inside the cupboard, right next to the kitten. Someone has been looking after it!",
            "Look inside the open cupboard.");
    }

    // Clue 2: little orange kitten hairs all over the front of Meera's pinafore and her sleeves
    static void BuildKittenHairClue(PuzzleScene scene)
    {
        Transform clue = ClueOnPerson(scene, SchoolPeople.Meera, "Clue - Kitten Hairs", new Vector3(0f, 1.2f, 0.18f), new Vector3(0.34f, 0.34f, 0.14f));
        System.Random random = new System.Random(61);
        for (int i = 0; i < 26; i++)
        {
            Vector3 spot = new Vector3(((float)random.NextDouble() - 0.5f) * 0.24f, ((float)random.NextDouble() - 0.5f) * 0.28f, -0.045f);
            float twist = (float)random.NextDouble() * 180f;
            Shapes.Part(PrimitiveType.Cube, "Kitten Hair", spot, new Vector3(0.004f, 0.03f, 0.003f), KittenHair, new Vector3(0f, 0f, twist), clue, false);
        }
        Blobs(clue, new Vector3(0f, -0.05f, -0.04f), new Vector3(0.2f, 0.2f, 0.01f), 5, 0.02f, KittenHair, 0.05f, 62); // little fluffy tufts

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's pinafore is covered in little orange hairs - kitten hairs!",
            "Look closely at everyone's clothes. Can you see any orange hairs?");
    }

    // Clue 3: Meera's lunch box, open and empty on her desk, with an empty milk carton beside it
    static void BuildLunchBoxClue()
    {
        Vector3 spot = SchoolBuilder.DeskTop(0, 2) + new Vector3(0f, 0f, 0.1f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Lunch Box", null, spot, new Vector3(0.36f, 0.16f, 0.5f), new Vector3(0f, 0.05f, 0f));

        // The open box, with its lid lying next to it (her name on the lid)
        Shapes.Part(PrimitiveType.Cube, "Box Bottom", new Vector3(0f, 0.004f, 0f), new Vector3(0.13f, 0.008f, 0.2f), MeerasBoxPink, clue, false, 0.5f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Box Side", new Vector3(side * 0.063f, 0.035f, 0f), new Vector3(0.006f, 0.07f, 0.2f), MeerasBoxPink, clue, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Box End", new Vector3(0f, 0.035f, side * 0.097f), new Vector3(0.13f, 0.07f, 0.006f), MeerasBoxPink, clue, false, 0.5f);
        }
        Shapes.Part(PrimitiveType.Cube, "Lid", new Vector3(0.02f, 0.005f, -0.2f), new Vector3(0.14f, 0.01f, 0.21f), Color.Lerp(MeerasBoxPink, Color.white, 0.35f), new Vector3(0f, 12f, 0f), clue, false, 0.6f);
        Transform name = SchoolProps.FlatOn(clue, "Lid Name", new Vector3(0.02f, 0.0115f, -0.2f), -78f);
        SchoolProps.Write(name, "MEERA", Vector2.zero, 0.025f, new Color(0.6f, 0.1f, 0.4f));
        Blobs(clue, new Vector3(0f, 0.01f, 0f), new Vector3(0.08f, 0.002f, 0.12f), 4, 0.012f, Color.white, 0.8f, 63); // drops of milk

        // An empty milk carton lying on its side
        Vector3 carton = new Vector3(-0.02f, 0.03f, 0.18f);
        Shapes.Part(PrimitiveType.Cube, "Milk Carton", carton, new Vector3(0.06f, 0.06f, 0.11f), Color.white, new Vector3(0f, 25f, 0f), clue, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Carton Stripe", carton + new Vector3(0f, 0.031f, 0f), new Vector3(0.061f, 0.002f, 0.08f), new Color(0.2f, 0.45f, 0.85f), new Vector3(0f, 25f, 0f), clue, false);
        Transform milk = SchoolProps.FlatOn(clue, "Carton Words", carton + new Vector3(0f, 0.033f, 0f), -65f);
        SchoolProps.Write(milk, "MILK", Vector2.zero, 0.018f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's lunch box is open on her desk. It's empty - and her milk carton is empty too!",
            "Check the lunch boxes. Whose milk is all gone?");
    }

    // Clue 4 (the trick): Gopal's torch on the floor in front of the cupboard
    static void BuildTorchClue()
    {
        Vector3 spot = new Vector3(-11.45f, F, 10.2f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Torch", null, spot, new Vector3(0.35f, 0.15f, 0.35f), new Vector3(0f, 0.05f, 0f));
        SchoolProps.Torch(clue, Vector3.zero, -120f);

        ClueBuilder.AddClue(clue.gameObject,
            "Gopal's big torch is lying on the floor in front of the cupboard. Was Gopal here? (Maybe he came with his torch to find out what was squeaking!)",
            "Something by the cupboard belongs to a grown-up. Whose is it - and why is it there?");
    }
}
