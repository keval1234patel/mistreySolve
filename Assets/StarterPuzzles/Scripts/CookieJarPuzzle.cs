using UnityEngine;

// Puzzle 4 (medium): Mom hid her chocolate-chip cookies on top of the tall fridge, and half are gone.
// Meera did it. The new thinking skill is "who can reach it?":
//   - the jar is so high that a child needs something to stand on, and there is a chair by the fridge
//   - the shoe marks on the chair are small and pink, like Meera's shoes
//   - misleading clue: Dad is tall and is eating biscuits, but they are plain shop biscuits, not Mom's cookies
public class CookieJarPuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder
    const string VoiceFolder = "CookieJar/";

    // Colours used in this puzzle
    static readonly Color CookieColor = new Color(0.78f, 0.55f, 0.3f);       // golden-brown baked cookie
    static readonly Color ChocolateChip = new Color(0.22f, 0.11f, 0.05f);    // dark chocolate chips
    static readonly Color PlainBiscuit = new Color(0.93f, 0.8f, 0.52f);      // pale shop biscuit, no chips
    static readonly Color JarColor = new Color(0.85f, 0.92f, 0.98f);         // pale blue ceramic jar
    static readonly Color JarBand = new Color(0.85f, 0.2f, 0.2f);            // red stripe round the jar
    static readonly Color PinkShoeMark = new Color(0.95f, 0.45f, 0.6f);      // the same pink as Meera's shoes
    static readonly Color PacketBlue = new Color(0.15f, 0.35f, 0.8f);        // the biscuit packet from the shop

    // The top of the fridge (the fridge is built by KitchenBuilder: 2 m tall, front face at x = -4.05)
    static readonly Vector3 FridgeTop = new Vector3(-4.2f, 2f, -2.35f);

    public override string Title => "The Cookie Jar Thief";

    public override string Story =>
        "Mom baked chocolate-chip cookies and hid the jar on top of the fridge, where the kids can't reach it. " +
        "Now the jar is open and half of the cookies are gone!\n\n" +
        "Find all 4 clues and figure out who took them. Think about it: who could reach that high?";

    public override string Question => "Who took the cookies?";

    public override string Culprit => "Meera";

    // Two magnifying glasses: the player has to think about height and shoe marks, and one clue is misleading
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string SolvedText =>
        "Correct! Meera took the cookies. She dragged a chair to the fridge and climbed up - her pink shoes left marks on the seat - " +
        "and a chocolate-chip cookie was still hiding in her hoodie pocket!";

    // A wrong answer explains why that person is not the culprit
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Dad":
                return "Not Dad! His biscuits are plain shop biscuits, not Mom's chocolate-chip cookies. And he is tall - he would not need a chair!";
            case "Rohan":
                return "Not Rohan! The shoe marks on the chair are pink, but Rohan's shoes are red. Look again!";
            default:
                return WrongText;
        }
    }

    // Set up the kitchen for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Props: the flower vase on the table and Rohan's ball at his feet
        KitchenBuilder.BuildFlowerVase();
        KitchenBuilder.BuildCricketBall(scene.rohan.transform, new Vector3(-0.5f, 0.036f, 0.35f));

        // What each suspect says, with their recorded voice (in StarterPuzzles/Resources/CookieJar)
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I can't even reach the top shelf! And I was outside practising my batting.");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "Cookies? I don't even know where Mom hides them!");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I'm just having my biscuits with my coffee, like every afternoon.");

        // The 4 clues (the Hints panel lists them in this order)
        BuildCookieJarClue();
        BuildChairClue(new Vector3(-3.75f, 0f, -2.5f)); // right in front of the fridge
        BuildBiscuitsClue(new Vector3(-4.55f, 0.91f, 0.07f)); // the misleading one, on the counter by the coffee machine
        BuildPocketClue(scene.meera.transform);
    }

    // Clue 1: the open cookie jar on top of the fridge, its lid off, a cookie on the edge and crumbs on the floor
    static void BuildCookieJarClue()
    {
        // The clickable box pokes out in front of the fridge and a little below its top,
        // so looking up at the jar from the floor finds it (and not the fridge)
        Transform clue = ClueBuilder.MakeClueArea("Clue - Open Cookie Jar", null, FridgeTop,
            new Vector3(0.6f, 0.5f, 0.5f), new Vector3(0f, 0.15f, 0f));

        // The jar with a red stripe, and two cookies sticking out of its open top
        Shapes.Part(PrimitiveType.Cylinder, "Cookie Jar", new Vector3(0f, 0.11f, 0f), new Vector3(0.2f, 0.11f, 0.2f), JarColor, clue, false, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Jar Stripe", new Vector3(0f, 0.15f, 0f), new Vector3(0.205f, 0.015f, 0.205f), JarBand, clue, false, 0.6f);
        Cookie(clue, new Vector3(0.02f, 0.24f, 0.03f), new Vector3(80f, 20f, 0f), CookieColor, true);
        Cookie(clue, new Vector3(-0.03f, 0.235f, -0.03f), new Vector3(70f, -30f, 0f), CookieColor, true);

        // The lid, taken off and left lying next to the jar
        Shapes.Part(PrimitiveType.Cylinder, "Jar Lid", new Vector3(0.05f, 0.01f, 0.18f), new Vector3(0.21f, 0.01f, 0.21f), JarColor, new Vector3(0f, 0f, 8f), clue, false, 0.85f);
        Shapes.Part(PrimitiveType.Sphere, "Lid Knob", new Vector3(0.05f, 0.03f, 0.18f), Vector3.one * 0.04f, JarBand, clue, false, 0.6f);

        // A cookie left on the front edge (half hanging over, so it can be seen from below)
        Cookie(clue, new Vector3(0.13f, 0.007f, -0.08f), Vector3.zero, CookieColor, true);

        // Crumbs that fell onto the floor in front of the fridge (the floor is 2 m below the jar)
        Vector3[] crumbs = { new Vector3(0.35f, -1.997f, 0.05f), new Vector3(0.45f, -1.997f, -0.1f), new Vector3(0.3f, -1.997f, -0.2f), new Vector3(0.55f, -1.997f, 0.1f) };
        foreach (Vector3 crumb in crumbs)
            Shapes.Part(PrimitiveType.Cube, "Cookie Crumb", crumb, Vector3.one * 0.015f, CookieColor, new Vector3(0f, crumb.x * 200f, 0f), clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Mom's cookie jar on top of the fridge is open and half empty. They are chocolate-chip cookies. The fridge is very tall - a child could not reach it alone!",
            "Mom hid the cookies somewhere high. Look up!");
    }

    // Clue 2: a dining chair dragged to the fridge, with small pink shoe marks on the seat
    static void BuildChairClue(Vector3 position)
    {
        Transform clue = new GameObject("Clue - Chair by the Fridge").transform;
        clue.position = position;

        // The chair, a little crooked as if it was pulled there in a hurry (its parts have their own colliders)
        KitchenBuilder.BuildChair(clue, Vector3.zero, 15f);

        // Two small shoe marks on the cushion (child-sized: about 17 cm long), in Meera's shoe pink
        Quaternion turn = Quaternion.Euler(0f, 15f, 0f); // same turn as the chair
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 mark = turn * new Vector3(side * 0.07f, 0.502f, 0.02f);
            Shapes.Part(PrimitiveType.Sphere, "Pink Shoe Mark", mark, new Vector3(0.07f, 0.004f, 0.17f), PinkShoeMark, new Vector3(0f, 15f + side * 5f, 0f), clue, false, 0.3f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "A chair has been dragged next to the fridge. On the seat there are small shoe marks - pink ones! Someone small stood on it to reach the top.",
            "How could someone small reach so high? Look for something to stand on.");
    }

    // Clue 3 (misleading): Dad's plate of plain shop biscuits next to his coffee
    static void BuildBiscuitsClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Dad's Biscuits", null, position,
            new Vector3(0.4f, 0.12f, 0.45f), new Vector3(0f, 0.05f, 0f));

        // A white plate with three plain biscuits (no chocolate chips)
        Shapes.Part(PrimitiveType.Cylinder, "Plate", new Vector3(0f, 0.005f, -0.05f), new Vector3(0.2f, 0.005f, 0.2f), Color.white, clue, false, 0.7f);
        Cookie(clue, new Vector3(-0.03f, 0.016f, -0.07f), Vector3.zero, PlainBiscuit, false);
        Cookie(clue, new Vector3(0.04f, 0.016f, -0.03f), Vector3.zero, PlainBiscuit, false);
        Cookie(clue, new Vector3(0.005f, 0.03f, -0.05f), new Vector3(0f, 0f, 6f), PlainBiscuit, false);

        // The open biscuit packet from the shop, lying beside the plate
        Shapes.Part(PrimitiveType.Cube, "Biscuit Packet", new Vector3(-0.05f, 0.025f, 0.13f), new Vector3(0.08f, 0.05f, 0.17f), PacketBlue, new Vector3(0f, 20f, 0f), clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Packet Label", new Vector3(-0.009f, 0.025f, 0.145f), new Vector3(0.002f, 0.03f, 0.08f), Color.yellow, new Vector3(0f, 20f, 0f), clue, false, 0.5f);

        ClueBuilder.AddClue(clue.gameObject,
            "Dad has a plate of biscuits next to his coffee. But look closely: they are plain biscuits from a shop packet - no chocolate chips. And Dad is tall: why would he need a chair?",
            "Someone near the coffee machine is eating a snack. Is it the same as the cookies in the jar?");
    }

    // Clue 4: a chocolate-chip cookie peeking out of Meera's hoodie pocket, with crumbs around it
    static void BuildPocketClue(Transform meera)
    {
        // Her front pocket is at this spot (measured in her own, unscaled body space)
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cookie in Pocket", meera, new Vector3(0f, 1.08f, 0.12f),
            new Vector3(0.28f, 0.18f, 0.08f), new Vector3(0f, 0f, 0.04f));

        // Half a cookie sticking up out of the pocket, standing on its edge
        Cookie(clue, new Vector3(0.05f, 0.045f, 0.008f), new Vector3(90f, 0f, 10f), CookieColor, true);

        // Crumbs on the hoodie around the pocket
        Vector3[] crumbs = { new Vector3(-0.04f, 0.02f, 0.012f), new Vector3(0.01f, -0.03f, 0.012f), new Vector3(0.09f, 0.0f, 0.011f), new Vector3(-0.08f, -0.02f, 0.011f) };
        for (int i = 0; i < crumbs.Length; i++)
            Shapes.Part(PrimitiveType.Cube, "Cookie Crumb", crumbs[i], Vector3.one * 0.012f, CookieColor, new Vector3(i * 30f, i * 45f, 0f), clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "There is a chocolate-chip cookie hiding in Meera's hoodie pocket, and crumbs all around it!",
            "Where would you hide a cookie? Look at everyone's pockets.");
    }

    // One round cookie or biscuit (a flat cylinder). withChips adds dark chocolate chips on top.
    static void Cookie(Transform parent, Vector3 position, Vector3 rotation, Color color, bool withChips)
    {
        GameObject cookie = Shapes.Part(PrimitiveType.Cylinder, "Cookie", position, new Vector3(0.07f, 0.006f, 0.07f), color, rotation, parent, false, 0.2f);
        if (!withChips) return;

        // Chips sit on the cookie's flat face, so they are children of the cookie and turn with it
        Vector3[] chips = { new Vector3(0.2f, 1f, 0.15f), new Vector3(-0.25f, 1f, -0.1f), new Vector3(0.05f, 1f, -0.3f), new Vector3(-0.1f, 1f, 0.3f) };
        foreach (Vector3 chip in chips)
            Shapes.Part(PrimitiveType.Sphere, "Chocolate Chip", chip, new Vector3(0.18f, 1.5f, 0.18f), ChocolateChip, cookie.transform, false, 0.4f);
    }
}
