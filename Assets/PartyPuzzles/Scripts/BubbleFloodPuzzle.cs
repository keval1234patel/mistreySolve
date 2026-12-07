using UnityEngine;

// Party puzzle 8 (medium): the bubble machine has gone crazy - bubbles are filling the whole living room!
// Dad poured the WHOLE bottle of bubble mix into it "to make it extra fun" (the bottle says one capful only),
// put his coffee mug down while he did it, and is now filming the bubbles on his phone.
// Three clues point at him (the coffee-mug ring next to the empty bottle, his soapy hand, his phone filming)
// and one is a trick: white foam on Rohan's face - but it's whipped cream from the cake, not bubble soap.
public class BubbleFloodPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "BubbleFlood/";

    // ---------- Colours ----------
    static readonly Color MachineBlue = new Color(0.25f, 0.6f, 0.95f);
    static readonly Color MachineYellow = new Color(1f, 0.82f, 0.2f);
    static readonly Color SoapFoam = new Color(0.92f, 0.96f, 1f);        // white, slightly blue soap foam
    static readonly Color BottlePink = new Color(1f, 0.45f, 0.7f);
    static readonly Color CoffeeStain = new Color(0.42f, 0.26f, 0.14f);
    static readonly Color WhippedCream = new Color(1f, 0.98f, 0.92f);    // creamy white (a little warmer than soap)

    // ---------- Where things are ----------
    // The bubble machine stands on the TV unit in the living room, blowing bubbles out into the room
    static readonly Vector3 MachineSpot = new Vector3(-3.0f, F + 0.54f, 8.6f);
    static readonly Vector3 NozzleOffset = new Vector3(0f, 0.17f, -0.14f);   // the round nozzle on the front of the machine
    // The living room, which the bubbles fill (they pop at its walls)
    static readonly Vector3 RoomMin = new Vector3(PartyBuilder.MinX + 0.3f, F, PartyBuilder.FrontZ + 0.3f);
    static readonly Vector3 RoomMax = new Vector3(PartyBuilder.ArchwayX - 0.3f, F + PartyBuilder.RoomHeight - 0.2f, PartyBuilder.BackZ - 0.3f);

    public override string Title => "The Bubble Flood";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "POP! POP! POP! The bubble machine has gone crazy - there are bubbles floating all over the living room! " +
        "Somebody filled it with far too much bubble mix.\n\n" +
        "Who did it? Find all 4 clues - but be careful, one clue is a trick!";

    public override string Question => "Who filled the bubble machine?";

    public override string Culprit => PartyPeople.Dad;

    public override string SolvedText =>
        "Correct! Dad poured the WHOLE bottle of bubble mix into the machine \"to make it extra fun\" - he put his coffee " +
        "down to do it and got soap all over his hand. Then he filmed the bubble flood on his phone! Meera says it's the best party ever.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Rohan: return "Not Rohan! The white stuff on his face is WHIPPED CREAM - he sneaked a taste of the cake. It isn't soap!";
            case PartyPeople.Meera: return "Not Meera! She was busy opening her birthday cards, and her hands aren't soapy.";
            case PartyPeople.Dadi: return "Not Dadi! She drinks chai from a glass, not coffee from a mug - and her hands aren't soapy.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Dad, DiningByArch),
        new CastSpot(PartyPeople.Rohan, ByTheCake),
        new CastSpot(PartyPeople.Meera, BySofa),
        new CastSpot(PartyPeople.Dadi, DiningByWindow),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        BuildBubbleMachine();

        // What each person says (in PartyPuzzles/Resources/BubbleFlood)
        Say(Person(scene, PartyPeople.Dad), "dad", "Bubbles everywhere? Wonderful! I mean... how strange! I've just been enjoying my coffee.");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "Don't look at me! I've been nowhere near that machine. Or the cake. Nowhere!");
        Say(Person(scene, PartyPeople.Meera), "meera", "It's raining bubbles on my birthday! Best party ever! But who did it?");
        Say(Person(scene, PartyPeople.Dadi), "dadi", "Somebody poured far too much soap into that little machine. I can smell it from here!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildBottleClue();
        BuildSoapyHandClue(scene);
        BuildPhoneClue();
        BuildCreamClue(scene);
    }

    // The bubble machine on the TV unit, overflowing with foam, and the bubbles floating all over the living room
    static void BuildBubbleMachine()
    {
        Transform machine = new GameObject("Bubble Machine").transform;
        machine.localPosition = MachineSpot;
        Shapes.Part(PrimitiveType.Cube, "Bubble Machine Body", new Vector3(0f, 0.1f, 0f), new Vector3(0.3f, 0.2f, 0.22f), MachineBlue, machine, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Bubble Machine Lid", new Vector3(0f, 0.21f, 0f), new Vector3(0.32f, 0.03f, 0.24f), MachineYellow, machine, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Bubble Machine Nozzle", NozzleOffset, new Vector3(0.12f, 0.02f, 0.12f), MachineYellow, new Vector3(90f, 0f, 0f), machine, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Bubble Machine Nozzle Hole", NozzleOffset + new Vector3(0f, 0f, -0.021f), new Vector3(0.08f, 0.002f, 0.08f), new Color(0.1f, 0.1f, 0.12f), new Vector3(90f, 0f, 0f), machine, false, 0.3f);
        Transform label = SchoolProps.OnSurface(machine, "Machine Label", new Vector3(0f, 0.07f, -0.111f), Vector3.back);
        SchoolProps.Write(label, "BUBBLE FUN", Vector2.zero, 0.03f, Color.white);

        // Soap foam bubbling up out of the machine and running down its sides onto the TV unit
        SchoolProps.Blobs(machine, new Vector3(0f, 0.25f, 0f), new Vector3(0.26f, 0.06f, 0.2f), 14, 0.06f, SoapFoam, 0.9f, 31);
        SchoolProps.Blobs(machine, new Vector3(0.05f, 0.02f, -0.15f), new Vector3(0.4f, 0.02f, 0.1f), 10, 0.05f, SoapFoam, 0.9f, 32);
        // A few bubbles resting on the floor of the living room
        Transform floorBubbles = new GameObject("Floor Foam").transform;
        SchoolProps.Blobs(floorBubbles, new Vector3(-3.0f, F + 0.02f, 7.9f), new Vector3(0.8f, 0.02f, 0.5f), 12, 0.07f, SoapFoam, 0.9f, 33);

        // The bubbles floating round the room
        FloatingBubbles bubbles = new GameObject("Floating Bubbles").AddComponent<FloatingBubbles>();
        bubbles.nozzle = MachineSpot + NozzleOffset + new Vector3(0f, 0f, -0.08f);
        bubbles.roomMin = RoomMin;
        bubbles.roomMax = RoomMax;
    }

    // Clue 1: the EMPTY bottle of bubble mix next to the machine ("Use ONE capful only!"), and a brown coffee-mug ring
    // beside it - somebody put their coffee down while they poured
    static void BuildBottleClue()
    {
        Vector3 spot = MachineSpot + new Vector3(0.42f, 0f, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Bubble Bottle", null, spot, new Vector3(0.45f, 0.3f, 0.3f), new Vector3(0.05f, 0.12f, 0f));

        // The bottle, lying on its side, empty, with its cap off
        Shapes.Part(PrimitiveType.Cylinder, "Bubble Bottle", new Vector3(0f, 0.045f, 0f), new Vector3(0.09f, 0.1f, 0.09f), BottlePink, new Vector3(0f, 0f, 90f), clue, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Bubble Bottle Neck", new Vector3(-0.12f, 0.045f, 0f), new Vector3(0.04f, 0.025f, 0.04f), BottlePink, new Vector3(0f, 0f, 90f), clue, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", new Vector3(-0.17f, 0.012f, 0.08f), new Vector3(0.045f, 0.012f, 0.045f), Color.white, clue, false, 0.5f);
        Transform label = SchoolProps.OnSurface(clue, "Bottle Label", new Vector3(0f, 0.045f, -0.047f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Label Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.17f, 0.07f, 0.002f), Color.white, label, false);
        SchoolProps.Write(label, "BUBBLE MIX\nUse ONE capful only!", Vector2.zero, 0.014f, new Color(0.6f, 0.1f, 0.4f));

        // The ring a coffee mug leaves on a shelf
        Transform ring = SchoolProps.FlatOn(clue, "Coffee Mark", new Vector3(0.17f, 0.002f, 0.06f), 0f);
        SchoolProps.Circle(ring, Vector2.zero, 0.04f, 0.007f, CoffeeStain, 14);

        ClueBuilder.AddClue(clue.gameObject,
            "An EMPTY bottle of bubble mix is lying next to the machine. It says \"Use ONE capful only!\" - and right beside it is a brown ring left by a COFFEE MUG.",
            "Where are all the bubbles coming from? Look closely around the bubble machine.");
    }

    // Clue 2: soap bubbles all over Dad's hand (the one holding his coffee mug)
    static void BuildSoapyHandClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, PartyPeople.Dad, "Clue - Soapy Hand", SoapFoam, 70, true);
        ClueBuilder.AddClue(clue.gameObject,
            "Dad's hand is covered in soapy bubbles - even his coffee mug is slippery with soap!",
            "Bubble mix is very soapy. Look at everyone's hands.");
    }

    // Clue 3: Dad's phone, propped up on the coffee table, still filming the bubbles
    static void BuildPhoneClue()
    {
        Vector3 spot = PartyBuilder.CoffeeTableTop + new Vector3(0.1f, 0f, -0.05f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Phone Filming", null, spot, new Vector3(0.3f, 0.25f, 0.2f), new Vector3(0f, 0.08f, 0f));

        // The phone stands up on its little stand, its camera facing the bubble machine and its screen facing the room
        Shapes.Part(PrimitiveType.Cube, "Phone Stand", new Vector3(0f, 0.02f, 0.03f), new Vector3(0.08f, 0.04f, 0.06f), new Color(0.2f, 0.2f, 0.22f), clue, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Phone", new Vector3(0f, 0.085f, 0f), new Vector3(0.075f, 0.15f, 0.01f), new Color(0.1f, 0.1f, 0.12f), clue, false, 0.8f);
        Transform screen = SchoolProps.OnSurface(clue, "Phone Screen Front", new Vector3(0f, 0.085f, -0.0055f), Vector3.back);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Phone Screen", new Vector3(0f, 0f, -0.001f), new Vector3(0.065f, 0.135f, 0.001f), new Color(0.25f, 0.45f, 0.75f), screen, false, 0.9f);
        Shapes.Glow(glass, new Color(0.12f, 0.2f, 0.35f));
        GameObject recordDot = Shapes.Part(PrimitiveType.Sphere, "Record Light", new Vector3(-0.02f, 0.055f, -0.002f), new Vector3(0.01f, 0.01f, 0.002f), new Color(1f, 0.15f, 0.15f), screen, false, 0.5f);
        Shapes.Glow(recordDot, new Color(0.8f, 0.05f, 0.05f));
        SchoolProps.Write(screen, "REC\n\nDAD'S\nVIDEO:\nBUBBLES!", new Vector2(0.005f, 0f), 0.011f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "A phone is standing on the coffee table, filming the bubbles! The screen says \"REC - DAD'S VIDEO: BUBBLES!\"",
            "Somebody wanted to remember the bubble flood. Is anything filming it?");
    }

    // Clue 4 (the trick): white foam on Rohan's nose and cheek - it looks like soap, but it's whipped cream from the cake
    static void BuildCreamClue(PuzzleScene scene)
    {
        SuspectNPC rohan = Person(scene, PartyPeople.Rohan);
        Transform clue = ClueBuilder.MakeClueArea("Clue - White Foam on Face", rohan.head, new Vector3(0.02f, 0.1f, 0.13f), new Vector3(0.18f, 0.12f, 0.1f), Vector3.zero);
        Shapes.Part(PrimitiveType.Sphere, "Cream on Nose", new Vector3(-0.02f, 0.02f, 0.005f), new Vector3(0.03f, 0.022f, 0.02f), WhippedCream, clue, false, 0.6f);
        Shapes.Part(PrimitiveType.Sphere, "Cream on Cheek", new Vector3(0.05f, -0.01f, -0.015f), new Vector3(0.04f, 0.025f, 0.015f), WhippedCream, new Vector3(0f, 0f, 20f), clue, false, 0.6f);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan has white foam on his nose and cheek! Is it bubble soap... or something else? (It smells sweet, like cake!)",
            "Is anyone's face covered in something white? Look closely.");
    }
}
