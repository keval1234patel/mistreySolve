using UnityEngine;

// Zoo puzzle 10 (easy): Mr. Gupta's big jar of gummy animals is half empty, and nobody paid! Dad ate them while he read
// his newspaper by the fountain. Three clues: the half-empty jar on the gift shop counter, a newspaper on the fountain
// bench covered in gummy animals (Dad says he was reading his newspaper there), and a green gummy elephant floating
// in Dad's coffee!
public class GummyJarPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "GummyJar/";

    static readonly Color[] Gummy = { new Color(0.95f, 0.2f, 0.25f), new Color(0.3f, 0.85f, 0.3f), new Color(1f, 0.8f, 0.15f), new Color(1f, 0.5f, 0.1f), new Color(0.65f, 0.3f, 0.9f) };

    public override string Title => "The Gummy Animal Jar";

    public override string Story =>
        "Mr. Gupta's big jar of gummy animals is half empty! Nobody paid for them.\n\nWho ate the gummies? Find all 3 " +
        "clues.";

    public override string Question => "Who ate the gummy animals?";

    public override string Culprit => ZooPeople.Dad;

    public override string SolvedText =>
        "Correct! Dad ate the gummies while he read his newspaper. One even fell into his coffee! He paid Mr. Gupta " +
        "for all of them.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case ZooPeople.Gupta: return "Not Mr. Gupta! It's his own shop, and he's upset about the gummies.";
            case ZooPeople.Meera: return "Not Meera! She hasn't had any sweets. Whose newspaper is on the bench?";
            case ZooPeople.Leo: return "Not Leo! He was at the snack kiosk.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Dad, AtFountain),
        GuptaInShop,
        new CastSpot(ZooPeople.Meera, AtStatue),
        new CastSpot(ZooPeople.Leo, AtKiosk),
    };

    // Set up the zoo for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in ZooPuzzles/Resources/GummyJar)
        Say(Person(scene, ZooPeople.Dad), "dad", "I've been reading my newspaper by the fountain. Very relaxing! Mmm, this coffee tastes funny.");
        Say(Person(scene, ZooPeople.Gupta), "gupta", "My gummy animals! Half of them are gone, and nobody paid for them!");
        Say(Person(scene, ZooPeople.Meera), "meera", "I love gummy animals, but I haven't had any. Too many sweets are bad for your teeth!");
        Say(Person(scene, ZooPeople.Leo), "leo", "I've been at the snack kiosk, helping with the ice creams.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildJarClue();
        BuildNewspaperClue();
        BuildCoffeeClue(scene);

        // A few dropped gummies along the main path, from the shop towards the fountain (just for looks)
        Vector3[] path = { new Vector3(-3.4f, 0f, -10.0f), new Vector3(-1.2f, 0f, -4.0f), new Vector3(-1.3f, 0f, 3.0f) };
        for (int leg = 0; leg < 2; leg++)
            for (int i = 0; i < 6; i++)
                OneGummy(null, Vector3.Lerp(path[leg], path[leg + 1], (i + 0.5f) / 6f) + new Vector3(0f, 0.02f, 0f), i + leg * 3);
    }

    // One little gummy animal (a jelly bear shape) lying down
    static void OneGummy(Transform parent, Vector3 spot, int colour)
    {
        Color c = Gummy[colour % Gummy.Length];
        Shapes.Part(PrimitiveType.Sphere, "Gummy", spot, new Vector3(0.035f, 0.02f, 0.05f), c, new Vector3(0f, colour * 47f, 0f), parent, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Gummy Head", spot + Quaternion.Euler(0f, colour * 47f, 0f) * new Vector3(0f, 0f, 0.03f), new Vector3(0.03f, 0.02f, 0.03f), c, parent, false, 0.9f);
    }

    // Clue 1: the gummy jar on the counter, only half full, with gummies spilt round it
    static void BuildJarClue()
    {
        Transform clue = ClueAt("Clue - Gummy Jar", ZooBuilder.GiftCounterTop + new Vector3(0.05f, 0f, 1.0f), new Vector3(0.6f, 0.55f, 0.6f));
        GameObject glass = Shapes.Part(PrimitiveType.Cylinder, "Jar Glass", new Vector3(0f, 0.17f, 0f), new Vector3(0.26f, 0.17f, 0.26f), new Color(0.85f, 0.95f, 1f), clue, false, 0.95f);
        Shapes.SeeThrough(glass, 0.25f);
        Shapes.Part(PrimitiveType.Cylinder, "Jar Lid", new Vector3(0.15f, 0.04f, 0.1f), new Vector3(0.24f, 0.02f, 0.24f), new Color(0.85f, 0.15f, 0.15f), new Vector3(0f, 0f, 70f), clue, false, 0.5f);
        Blobs(clue, new Vector3(0f, 0.05f, 0f), new Vector3(0.18f, 0.06f, 0.18f), 22, 0.04f, Gummy[0], 0.9f, 71);
        Blobs(clue, new Vector3(0f, 0.05f, 0f), new Vector3(0.18f, 0.06f, 0.18f), 18, 0.04f, Gummy[1], 0.9f, 72);
        for (int i = 0; i < 4; i++)
            OneGummy(clue, new Vector3(-0.2f + i * 0.08f, 0.012f, -0.2f + (i % 2) * 0.05f), i + 2);
        Transform label = SchoolProps.OnSurface(clue, "Jar Label", new Vector3(0.131f, 0.22f, 0f), Vector3.right);
        Shapes.Part(PrimitiveType.Cube, "Label Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.2f, 0.08f, 0.002f), ZooBuilder.SunYellow, label, false, 0.2f);
        SchoolProps.Write(label, "GUMMY\nANIMALS", Vector2.zero, 0.025f, new Color(0.7f, 0.1f, 0.1f)).transform.localPosition += new Vector3(0f, 0f, -0.003f);

        ClueBuilder.AddClue(clue.gameObject,
            "The gummy jar is only half full! Some gummies fell on the counter.",
            "Look at the jar on the gift shop counter.");
    }

    // Clue 2: a newspaper on the fountain bench, covered in gummy animals
    static void BuildNewspaperClue()
    {
        Transform clue = ClueAt("Clue - Newspaper", ZooBuilder.FountainBench + new Vector3(0f, ZooBuilder.BenchSeatY, 0.2f), new Vector3(0.5f, 0.3f, 0.8f));
        Transform paper = SchoolProps.FlatOn(clue, "Newspaper", new Vector3(0f, 0.004f, 0f), 90f);
        Shapes.Part(PrimitiveType.Cube, "Newspaper Sheet", new Vector3(0f, 0f, -0.001f), new Vector3(0.42f, 0.3f, 0.002f), new Color(0.9f, 0.9f, 0.86f), paper, false, 0.05f);
        SchoolProps.Write(paper, "ZOO NEWS", new Vector2(0f, 0.11f), 0.04f, Color.black);
        for (int line = 0; line < 4; line++)
            SchoolProps.Line(paper, new Vector2(-0.17f, 0.04f - line * 0.045f), new Vector2(0.17f, 0.04f - line * 0.045f), 0.012f, new Color(0.5f, 0.5f, 0.5f));
        for (int i = 0; i < 6; i++)
            OneGummy(clue, new Vector3(-0.08f + (i % 3) * 0.08f, 0.02f, -0.12f + (i / 3) * 0.2f), i);

        ClueBuilder.AddClue(clue.gameObject,
            "A newspaper on the bench by the fountain, with gummy animals all over it! Who was reading a newspaper?",
            "Look on the bench by the fountain.");
    }

    // Clue 3: a green gummy elephant floating in Dad's coffee
    static void BuildCoffeeClue(PuzzleScene scene)
    {
        Vector3 mug = RightPalm(scene, ZooPeople.Dad);
        Transform clue = ClueOnPerson(scene, ZooPeople.Dad, "Clue - Gummy in the Coffee", mug + new Vector3(0f, 0.04f, 0f), new Vector3(0.2f, 0.2f, 0.2f));
        Color green = Gummy[1];
        // A big gummy elephant (bigger than a real one, so it's easy to see) poking up out of the coffee
        GameObject body = Shapes.Part(PrimitiveType.Sphere, "Gummy Elephant", new Vector3(0f, 0.028f, 0f), new Vector3(0.09f, 0.05f, 0.072f), green, clue, false, 0.9f);
        Shapes.Glow(body, green * 0.3f);
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject ear = Shapes.Part(PrimitiveType.Sphere, "Gummy Ear", new Vector3(side * 0.038f, 0.045f, 0.022f), new Vector3(0.045f, 0.04f, 0.02f), green, clue, false, 0.9f);
            Shapes.Glow(ear, green * 0.3f);
        }
        Shapes.Part(PrimitiveType.Capsule, "Gummy Trunk", new Vector3(0f, 0.04f, 0.055f), new Vector3(0.022f, 0.032f, 0.022f), green, new Vector3(60f, 0f, 0f), clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "There's a green gummy elephant floating in Dad's coffee!",
            "Look closely at Dad's coffee mug.");
    }
}
