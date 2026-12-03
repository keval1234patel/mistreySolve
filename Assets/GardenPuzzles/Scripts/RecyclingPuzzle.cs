using System.Collections.Generic;
using UnityEngine;

// Garden puzzle 12: "Recycling Rescue!" - a task puzzle (not a mystery), like the kitchen's "Pack Away the Shopping!".
// Rohan forgot to tie the rubbish bag, and a gust of wind blew the rubbish all over the garden.
// The player puts each thing in the right recycling bin: PAPER & CARD, PLASTIC & TINS, GLASS or COMPOST.
// The tricky ones: the tin can (metal goes with plastic here), the egg shells (food waste: compost) and the jam jar,
// which is made of two parts: hold it and press R to twist the lid off; then the jar goes in GLASS and the lid in
// PLASTIC & TINS. Rohan made the mess, so he is the "Culprit" only so that he blushes at the end.
public class RecyclingPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "Recycling/";

    // The four recycling bins
    enum Bin { Paper, PlasticAndTins, Glass, Compost }

    // ---------- The bins stand in a row by the house wall, east of the patio, facing the garden ----------
    static readonly Vector3 FirstBinSpot = new Vector3(3.9f, 0f, -5.55f);
    const float BinGap = 0.75f;
    static readonly Vector3 BinSize = new Vector3(0.6f, 0.95f, 0.6f);
    static readonly Vector2 LabelSize = new Vector2(0.48f, 0.2f);
    static readonly Vector3 RubbishBagSpot = new Vector3(5.3f, 0f, -4.75f);   // the tipped-over bag, in front of the bins

    // Each bin: its colour, the darker colour of its label, its words and its name in messages
    static readonly Color[] BinColours = { new Color(0.2f, 0.45f, 0.85f), new Color(1f, 0.8f, 0.2f), new Color(0.25f, 0.6f, 0.3f), new Color(0.5f, 0.33f, 0.2f) };
    static readonly Color[] LabelColours = { new Color(0.1f, 0.25f, 0.6f), new Color(0.72f, 0.48f, 0.05f), new Color(0.1f, 0.38f, 0.15f), new Color(0.32f, 0.2f, 0.1f) };
    static readonly string[] BinWords = { "PAPER\n& CARD", "PLASTIC\n& TINS", "GLASS", "COMPOST" };
    static readonly string[] BinNames = { "the blue PAPER & CARD bin", "the yellow PLASTIC & TINS bin", "the green GLASS bin", "the brown COMPOST bin" };

    // Each thing: where the wind blew it, which way it lies, its bin, its hint and the tip for the wrong bin
    struct Rubbish
    {
        public Recyclable thing;
        public Vector3 position;
        public float turn;
        public bool onItsSide;     // bottles and cans lie on their side
        public Bin bin;
        public string hint, tip;
    }

    static readonly Rubbish[] Things =
    {
        new Rubbish { thing = Recyclable.Newspaper, position = new Vector3(1.2f, 0.015f, 3.5f), turn = 20f, bin = Bin.Paper,
            hint = "The newspaper blew onto the lawn near the bird bath.", tip = "Newspaper is paper. Which bin has PAPER on it?" },
        new Rubbish { thing = Recyclable.CerealBox, position = new Vector3(-2.35f, 0.475f, 1.2f), turn = -10f, bin = Bin.Paper,
            hint = "The flat cereal box landed on the bench.", tip = "A cereal box is made of card - and card goes with paper!" },
        new Rubbish { thing = Recyclable.PlasticBottle, position = new Vector3(-3.2f, 0.035f, -0.05f), turn = 40f, onItsSide = true, bin = Bin.PlasticAndTins,
            hint = "The plastic bottle rolled to the edge of the pond.", tip = "This bottle is plastic - light and squashy, not glass. Which bin is for plastic?" },
        new Rubbish { thing = Recyclable.TinCan, position = new Vector3(4.7f, 0.04f, 2.3f), turn = 70f, onItsSide = true, bin = Bin.PlasticAndTins,
            hint = "The tin can rolled under the swing.", tip = "A tin can is metal. In this garden, metal tins go in the same bin as plastic!" },
        new Rubbish { thing = Recyclable.GlassBottle, position = new Vector3(6.85f, 0.09f, 1.2f), turn = 15f, onItsSide = true, bin = Bin.Glass,
            hint = "The glass bottle rolled into the tulip bed.", tip = "That's glass - hard and see-through. Look for the GLASS bin!" },
        new Rubbish { thing = Recyclable.BananaPeel, position = new Vector3(0.1f, 0.03f, 2.6f), turn = 0f, bin = Bin.Compost,
            hint = "The banana peel is on the stepping-stone path.", tip = "A banana peel is food waste. It can turn into compost for the flowers!" },
        new Rubbish { thing = Recyclable.EggShells, position = new Vector3(-1.1f, 0.02f, 8.75f), turn = 30f, bin = Bin.Compost,
            hint = "The egg shells blew under a bush by the back fence.", tip = "Egg shells come from food - where does food waste go?" },
        new Rubbish { thing = Recyclable.GrassCuttings, position = new Vector3(1.3f, 0.04f, 7.25f), turn = 0f, bin = Bin.Compost,
            hint = "The grass cuttings landed next to the vegetable bed.", tip = "Grass cuttings are garden waste - they make great compost!" },
    };

    // The jam jar: it lies on the path by the shed, and comes apart into a glass jar and a metal lid
    static readonly Vector3 JamJarSpot = new Vector3(-4.4f, 0.065f, 6.15f);
    const string JarHint = "The jam jar is on the path by the shed. The jar is GLASS...";
    const string LidHint = "...and its lid is METAL. Hold the jar and press R to twist the lid off!";
    const string JarTip = "This jar is glass - look for the GLASS bin.";
    const string LidTip = "The lid is metal - metal goes in the bin with the tins!";

    public override string Title => "Recycling Rescue!";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Things recycled";

    public override string Story =>
        "WHOOSH! A big gust of wind knocked over the rubbish bag by the recycling bins, and rubbish blew all over the garden!\n\n" +
        "Find all the rubbish and put each thing in the right recycling bin: PAPER & CARD (blue), PLASTIC & TINS (yellow), " +
        "GLASS (green) or COMPOST (brown). The bins are by the house, next to the side gate. Click a thing to pick it up, " +
        "then click its bin.\n\n" +
        "Look closely: one thing is made of two parts that go in different bins!";

    public override string Question => "Can you recycle all the rubbish?";

    // Not a mystery: Rohan forgot to tie the bag, so he is the one who blushes when the garden is tidy again
    public override string Culprit => "Rohan";

    public override string SolvedText =>
        "Well done, recycling hero! Paper and card, plastic and tins, glass and compost are all in the right bins - and the " +
        "garden is tidy again. Rohan promises to tie the bag next time!";

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in GardenPuzzles/Resources/Recycling)
        Say(scene.dad, "dad", "What a windy day! Paper, plastic, glass, compost... every bin has a picture on it. Can you sort it all out?");
        Say(scene.rohan, "rohan", "I took the rubbish out! I just... forgot to tie the bag. Then the wind went WHOOSH!");
        Say(scene.meera, "meera", "Some things are made of two parts. Look closely before you put them in a bin!");
        Say(scene.raju, "raju", "Grass cuttings and food scraps make lovely compost for my flowers!");

        PutBackTask task = new GameObject("Recycling Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Which recycling bin does it go in? Click that bin!";

        // The four bins, and the tipped-over rubbish bag
        PutBackOutline[] bins = new PutBackOutline[BinWords.Length];
        for (int i = 0; i < bins.Length; i++) bins[i] = BuildBin(task, (Bin)i);
        BuildRubbishBag();

        // The rubbish blown round the garden (each with its own "wrong bin" tip)
        var tips = new Dictionary<PutBackItem, string>();
        foreach (Rubbish rubbish in Things)
        {
            Quaternion lying = Quaternion.Euler(0f, rubbish.turn, rubbish.onItsSide ? 90f : 0f);
            PutBackItem item = AddThing(scene.game, task, rubbish.thing, rubbish.position, lying, bins[(int)rubbish.bin], rubbish.hint);
            tips[item] = rubbish.tip;
        }

        // The jam jar, and the two parts it comes apart into (they appear when the player presses R)
        PutBackItem jar = AddThing(scene.game, task, Recyclable.JarGlass, JamJarSpot, Quaternion.identity, bins[(int)Bin.Glass], JarHint);
        PutBackItem lid = AddThing(scene.game, task, Recyclable.JarLid, JamJarSpot, Quaternion.identity, bins[(int)Bin.PlasticAndTins], LidHint);
        tips[jar] = JarTip;
        tips[lid] = LidTip;
        AddJamJar(task, jar, lid);

        task.wrongPlaceTip = (item, bin) => tips.TryGetValue(item, out string tip) ? tip : "Hmm, that doesn't go in there.";
    }

    // ================= The bins =================

    // One wheelie bin: a coloured body, a lid hinged at the back (it flips open when something goes in),
    // two wheels, a handle and a label with a picture on its front
    static PutBackOutline BuildBin(PutBackTask task, Bin which)
    {
        int i = (int)which;
        Transform bin = new GameObject("Recycling Bin - " + BinWords[i].Replace("\n", " ")).transform;
        bin.position = FirstBinSpot + new Vector3(i * BinGap, 0f, 0f);
        Color colour = BinColours[i];
        Shapes.Part(PrimitiveType.Cube, "Recycling Bin Paint", new Vector3(0f, BinSize.y / 2f, 0f), BinSize, colour, bin, false, 0.35f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Bin Wheel Paint", new Vector3(side * 0.24f, 0.07f, -0.3f), new Vector3(0.14f, 0.025f, 0.14f), new Color(0.12f, 0.12f, 0.12f), new Vector3(0f, 0f, 90f), bin, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Bin Handle Paint", new Vector3(0f, BinSize.y - 0.06f, -0.33f), new Vector3(0.04f, 0.22f, 0.04f), colour * 0.7f, new Vector3(0f, 0f, 90f), bin, false, 0.3f);

        // The lid, hinged along the back edge
        Transform hinge = new GameObject("Bin Lid Hinge").transform;
        hinge.SetParent(bin, false);
        hinge.localPosition = new Vector3(0f, BinSize.y, -BinSize.z / 2f);
        Shapes.Part(PrimitiveType.Cube, "Bin Lid Paint", new Vector3(0f, 0.025f, BinSize.z / 2f + 0.01f), new Vector3(BinSize.x + 0.04f, 0.05f, BinSize.z + 0.04f), colour * 0.8f, hinge, false, 0.35f);

        // The label on the front: its words, and a little picture
        Transform sign = PlaceLabel.Make(bin, "Bin Label", new Vector3(0f, 0.62f, BinSize.z / 2f + 0.002f), Vector3.forward,
            BinWords[i], LabelColours[i], LabelSize, 0.045f, out Renderer plate);
        DrawBinIcon(sign, which, PlaceLabel.IconSpot(LabelSize));

        // The clickable bin
        PutBackOutline place = new GameObject("Place - " + BinNames[i]).AddComponent<PutBackOutline>();
        place.transform.position = bin.position + new Vector3(0f, 0.55f, 0f);
        place.task = task;
        place.placeName = BinNames[i];
        place.paint = new[] { plate };
        place.holdingPrompt = "Put {0} in " + BinNames[i];
        place.emptyHandsPrompt = "What goes in " + BinNames[i] + "?";
        place.emptyHandsText = "This is " + BinNames[i] + ". Pick up some rubbish that belongs here, then click the bin!";
        place.door = hinge;
        place.doorOpenTurn = new Vector3(-70f, 0f, 0f);   // the front of the lid lifts up
        place.Setup(new Vector3(BinSize.x + 0.06f, 1.1f, BinSize.z + 0.06f), Vector3.zero);
        return place;
    }

    // The little picture on a bin's label
    static void DrawBinIcon(Transform sign, Bin which, Vector3 at)
    {
        switch (which)
        {
            case Bin.Paper: // a white page with lines of writing
                Shapes.Part(PrimitiveType.Cube, "Icon Paper Paint", at, new Vector3(0.07f, 0.1f, 0.004f), Color.white, sign, false, 0.3f);
                for (int line = 0; line < 3; line++)
                    Shapes.Part(PrimitiveType.Cube, "Icon Line Paint", at + new Vector3(0f, 0.025f - line * 0.025f, -0.002f), new Vector3(0.05f, 0.006f, 0.003f), new Color(0.4f, 0.4f, 0.45f), sign, false, 0.3f);
                break;
            case Bin.PlasticAndTins: // a blue bottle and a grey tin
                Shapes.Part(PrimitiveType.Capsule, "Icon Bottle Paint", at + new Vector3(-0.02f, 0.005f, 0f), new Vector3(0.035f, 0.045f, 0.004f), new Color(0.35f, 0.65f, 0.95f), sign, false, 0.3f);
                Shapes.Part(PrimitiveType.Cube, "Icon Tin Paint", at + new Vector3(0.025f, -0.02f, 0f), new Vector3(0.035f, 0.045f, 0.004f), new Color(0.8f, 0.8f, 0.83f), sign, false, 0.3f);
                break;
            case Bin.Glass: // a green bottle
                Shapes.Part(PrimitiveType.Capsule, "Icon Bottle Paint", at + new Vector3(0f, -0.015f, 0f), new Vector3(0.045f, 0.045f, 0.004f), new Color(0.45f, 0.85f, 0.5f), sign, false, 0.3f);
                Shapes.Part(PrimitiveType.Cube, "Icon Neck Paint", at + new Vector3(0f, 0.04f, 0f), new Vector3(0.016f, 0.04f, 0.004f), new Color(0.45f, 0.85f, 0.5f), sign, false, 0.3f);
                break;
            case Bin.Compost: // a green leaf and an apple core
                Shapes.Part(PrimitiveType.Sphere, "Icon Leaf Paint", at + new Vector3(-0.015f, 0.01f, 0f), new Vector3(0.06f, 0.03f, 0.004f), new Color(0.5f, 0.85f, 0.35f), new Vector3(0f, 0f, 40f), sign, false, 0.3f);
                Shapes.Part(PrimitiveType.Capsule, "Icon Core Paint", at + new Vector3(0.025f, -0.015f, 0f), new Vector3(0.025f, 0.025f, 0.004f), new Color(0.95f, 0.85f, 0.6f), sign, false, 0.3f);
                break;
        }
    }

    // A black rubbish bag lying on its side in front of the bins, open, with a few bits spilling out
    static void BuildRubbishBag()
    {
        Transform bag = new GameObject("Rubbish Bag").transform;
        bag.position = RubbishBagSpot;
        bag.rotation = Quaternion.Euler(0f, -30f, 0f);
        Color black = new Color(0.08f, 0.08f, 0.1f);
        Shapes.Part(PrimitiveType.Capsule, "Rubbish Bag Paint", new Vector3(0f, 0.2f, 0f), new Vector3(0.4f, 0.32f, 0.38f), black, new Vector3(0f, 0f, 80f), bag, false, 0.75f);
        Shapes.Part(PrimitiveType.Cylinder, "Rubbish Bag Paint", new Vector3(0.33f, 0.16f, 0f), new Vector3(0.26f, 0.03f, 0.26f), black, new Vector3(0f, 0f, 80f), bag, false, 0.75f);
        SchoolProps.Blobs(bag, new Vector3(0.55f, 0.02f, 0f), new Vector3(0.3f, 0.01f, 0.3f), 6, 0.035f, new Color(0.85f, 0.85f, 0.8f), 0.2f, 21);
    }

    // ================= The rubbish =================

    // One piece of rubbish: built where the wind blew it, and set up to be picked up and put in its bin
    static PutBackItem AddThing(GameManager game, PutBackTask task, Recyclable thing, Vector3 position, Quaternion lying, PutBackOutline bin, string hint)
    {
        GameObject holder = new GameObject("Rubbish - " + Recyclables.NameOf(thing));
        holder.transform.SetPositionAndRotation(position, lying);
        Recyclables.Build(thing, holder.transform);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = Recyclables.NameOf(thing);
        item.home = bin;
        item.task = task;
        item.target = bin.transform;   // flies to the top of its bin...
        item.hideOnArrival = true;     // ...and drops in
        item.Setup(Recyclables.SizeOf(thing) + new Vector3(0.06f, 0.06f, 0.06f));
        bin.accepts.Add(item);

        item.step = new TaskStep(item.itemName, hint);
        game.RegisterTaskStep(item.step);
        return item;
    }

    // The whole jam jar (glass jar + metal lid). It has no bin of its own: the player holds it and presses R
    // to twist the lid off. Until then, its two parts are hidden.
    static void AddJamJar(PutBackTask task, PutBackItem jarPart, PutBackItem lidPart)
    {
        GameObject holder = new GameObject("Rubbish - " + Recyclables.NameOf(Recyclable.JamJar));
        holder.transform.position = JamJarSpot;
        Recyclables.Build(Recyclable.JamJar, holder.transform);

        PutBackItem whole = holder.AddComponent<PutBackItem>();
        whole.itemName = Recyclables.NameOf(Recyclable.JamJar);
        whole.task = task;
        whole.holdTip = "It's made of two things! Press R to twist the lid off.";
        whole.splitsInto = new[] { jarPart, lidPart };
        whole.splitTip = "Almost! The jam jar is made of two things: a glass jar and a metal lid. Press R to twist the lid off first!";
        whole.splitMessage = "Twist, twist... POP! The lid is off. The glass jar is in your hand, and the metal lid is on the ground. They go in different bins!";
        whole.Setup(Recyclables.SizeOf(Recyclable.JamJar) + new Vector3(0.06f, 0.06f, 0.06f));

        jarPart.gameObject.SetActive(false);
        lidPart.gameObject.SetActive(false);
    }
}
