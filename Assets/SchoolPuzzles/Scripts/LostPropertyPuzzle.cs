using System.Collections.Generic;
using UnityEngine;

// School puzzle 4: "Lost Property Rescue!" - an easy task puzzle (not a mystery), a break among the easy mysteries.
// Gopal emptied the Lost Property box to clean it, and the wind from the open window blew everything around Class 5B.
// There are four cubbies at the back of the classroom, each with a child's name and colour. Every lost thing has a
// coloured sticker with its owner's first letter: the player matches the colours. Two things each, eight in all.
// The gentle tricky pair: two water bottles that look exactly the same - only their stickers are different.
// Gopal made the mess, so he is the "Culprit" only so that he blushes at the end.
public class LostPropertyPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "LostProperty/";
    const float F = SchoolBuilder.FloorY;

    // The player starts just inside Class 5B, at the back (near the cubbies)
    public override Vector3 PlayerStart => SchoolBuilder.ClassroomStart;
    public override float PlayerFacing => SchoolBuilder.ClassroomStartFacing;

    // ---------- The cubbies: a row of four against the classroom's back (east) wall, under the charts ----------
    const float CubbyWallX = SchoolBuilder.ClassroomEastX - 0.1f;   // the wall's inside face
    const float CubbyDepth = 0.4f;
    const float CubbyWidth = 0.8f;
    const float CubbyHeight = 0.8f;
    const float FirstCubbyZ = 6.4f;
    const float CubbyBottom = F + 0.12f;
    static readonly Color CubbyWood = new Color(0.82f, 0.68f, 0.48f);
    static readonly Vector2 LabelSize = new Vector2(0.7f, 0.13f);
    const int YellowOwner = 2;                                               // Aarav (LostThings.ColourWords[2] is YELLOW)
    static readonly Color BrightYellow = new Color(1f, 0.85f, 0.1f);         // a clear sunny yellow, also in the shade
    static readonly Color DarkBrownWords = new Color(0.3f, 0.2f, 0.05f);

    // Each lost thing: where the wind blew it (its middle), how it lies, and its hint
    struct BlownThing
    {
        public LostThing thing;
        public Vector3 position;
        public Vector3 turn;
        public string hint;
    }

    static readonly BlownThing[] Things =
    {
        new BlownThing { thing = LostThing.RohanBottle, position = SchoolBuilder.DeskTop(0, 1) + new Vector3(0f, 0.12f, 0.2f), turn = new Vector3(0f, -90f, 0f), hint = "A water bottle is standing on a desk in the front row, in the middle." },
        new BlownThing { thing = LostThing.RohanCap, position = SchoolBuilder.TeacherChairSpot + new Vector3(0f, 0.52f, 0f), turn = new Vector3(0f, -90f, 0f), hint = "The cricket cap landed on the teacher's chair." },
        new BlownThing { thing = LostThing.MeeraPencilCase, position = new Vector3(-12.3f, SchoolBuilder.DaisTop + 0.03f, 5.0f), turn = new Vector3(0f, -90f, 0f), hint = "The pencil case is on the teacher's platform, under the blackboard." },
        new BlownThing { thing = LostThing.MeeraHairBow, position = SchoolBuilder.DeskTop(3, 1) + new Vector3(0f, 0.025f, 0f), turn = new Vector3(0f, -90f, 0f), hint = "The hair bow is on a desk in the back row, in the middle." },
        new BlownThing { thing = LostThing.AaravFootball, position = new Vector3(-10.2f, F + 0.11f, 10.4f), turn = Vector3.zero, hint = "The football rolled to the corner by the steel cupboard." },
        new BlownThing { thing = LostThing.AaravBottle, position = SchoolBuilder.BenchSeat(2, 0) + new Vector3(0f, 0.06f, 0f), turn = new Vector3(0f, 0f, 90f), hint = "A water bottle is lying on a bench by the window." },
        new BlownThing { thing = LostThing.PriyaNotebook, position = SchoolBuilder.DeskTop(0, 2) + new Vector3(0f, 0.013f, 0f), turn = new Vector3(0f, 80f, 0f), hint = "The notebook is on a front-row desk, near the back wall." },
        new BlownThing { thing = LostThing.PriyaGlassesCase, position = new Vector3(-4.3f, F + 0.03f, 3.9f), turn = new Vector3(0f, 20f, 0f), hint = "The glasses case is on the floor by the classroom door." },
    };

    public override string Title => "Lost Property Rescue!";

    public override bool IsTask => true;

    public override string TaskCounterText => "Things returned";

    public override string Story =>
        "The wind blew the Lost Property things all over the classroom!\n\nPut each thing in its owner's cubby, at the " +
        "back of the room. Each thing has a coloured sticker. Click a thing, then click the cubby with the same " +
        "colour.\n\nCareful: two water bottles look the same!";

    public override string Question => "Can you return every lost thing?";

    // Not a mystery: Gopal emptied the box, so he is the one who blushes when everything is back
    public override string Culprit => SchoolPeople.Gopal;

    public override string SolvedText =>
        "Well done! Every lost thing is back in the right cubby.";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Gopal, new Vector3(-4.0f, F, 10.3f)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(-5.0f, F, SchoolBuilder.SouthAisleStandZ)),
        new CastSpot(SchoolPeople.Meera, new Vector3(-6.4f, F, 8.6f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(-8.8f, F, SchoolBuilder.SouthAisleStandZ)),
    };

    // Set up the school for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in SchoolPuzzles/Resources/LostProperty)
        Say(Person(scene, SchoolPeople.Gopal), "gopal", "Sorry, children! I opened the Lost Property box to clean it, and the wind blew everything away!");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "My cubby has a BLUE sticker. I lost my water bottle AND my cricket cap!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "Mine is the PINK cubby. I can't find my pencil case or my hair bow!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "Yellow is my colour! Have you seen my football and my water bottle?");

        PutBackTask task = new GameObject("Lost Property Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Look at its sticker, then click the cubby with the same colour!";

        PutBackOutline[] cubbies = new PutBackOutline[LostThings.Owners.Length];
        for (int i = 0; i < cubbies.Length; i++) cubbies[i] = BuildCubby(task, i);

        var ownerOf = new Dictionary<PutBackItem, int>();
        var cubbyOwner = new Dictionary<PutBackOutline, int>();
        for (int i = 0; i < cubbies.Length; i++) cubbyOwner[cubbies[i]] = i;
        int[] landed = new int[cubbies.Length];
        foreach (BlownThing blown in Things)
        {
            int owner = LostThings.OwnerOf(blown.thing);
            PutBackItem item = AddThing(scene.game, task, blown, cubbies[owner], landed[owner]++);
            ownerOf[item] = owner;
        }

        // The tip for the wrong cubby: compare the colours
        task.wrongPlaceTip = (item, cubby) =>
            "Hmm, this cubby is " + LostThings.ColourWords[cubbyOwner[cubby]] + ", but " + item.itemName + " has a " +
            LostThings.ColourWords[ownerOf[item]] + " sticker. Match the colours!";
    }

    // The middle of cubby number i (on the floor of the cubby, at the front)
    static Vector3 CubbyCentre(int i) => new Vector3(CubbyWallX - CubbyDepth / 2f, CubbyBottom, FirstCubbyZ + i * CubbyWidth);

    // One open wooden cubby with its owner's coloured name label above it
    static PutBackOutline BuildCubby(PutBackTask task, int owner)
    {
        Vector3 c = CubbyCentre(owner);
        Transform cubby = new GameObject("Cubby - " + LostThings.Owners[owner]).transform;
        cubby.position = c;
        Shapes.Part(PrimitiveType.Cube, "Cubby Shelf Wood", new Vector3(0f, -0.015f, 0f), new Vector3(CubbyDepth, 0.03f, CubbyWidth), CubbyWood, cubby, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cubby Shelf Wood", new Vector3(0f, CubbyHeight, 0f), new Vector3(CubbyDepth, 0.03f, CubbyWidth), CubbyWood, cubby, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cubby Back Wood", new Vector3(CubbyDepth / 2f - 0.01f, CubbyHeight / 2f, 0f), new Vector3(0.02f, CubbyHeight, CubbyWidth), CubbyWood * 0.85f, cubby, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Cubby Side Wood", new Vector3(0f, CubbyHeight / 2f, side * (CubbyWidth / 2f - 0.01f)), new Vector3(CubbyDepth, CubbyHeight, 0.02f), CubbyWood, cubby, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cubby Legs Wood", new Vector3(0f, -(CubbyBottom - F) / 2f - 0.015f, 0f), new Vector3(CubbyDepth, CubbyBottom - F, CubbyWidth - 0.1f), CubbyWood * 0.8f, cubby, false, 0.3f);

        // A coloured stripe along the back inside, and the name label above
        Color colour = LostThings.OwnerColours[owner];
        // Yellow made darker turns olive green in the shade by the wall: Aarav's yellow stays bright, with dark words
        bool yellow = owner == YellowOwner;
        Color plateColour = yellow ? BrightYellow : colour * 0.85f;
        Color wordsColour = yellow ? DarkBrownWords : Color.white;
        if (yellow) colour = BrightYellow;
        Shapes.Part(PrimitiveType.Cube, "Cubby Stripe Paint", new Vector3(CubbyDepth / 2f - 0.022f, CubbyHeight * 0.6f, 0f), new Vector3(0.004f, 0.08f, CubbyWidth - 0.04f), colour, cubby, false, 0.3f);
        Transform sign = PlaceLabel.Make(cubby, "Cubby Label", new Vector3(-CubbyDepth / 2f - 0.002f, CubbyHeight + 0.1f, 0f), Vector3.left,
            LostThings.Owners[owner].ToUpper(), plateColour, LabelSize, 0.07f, wordsColour, out Renderer plate);
        Vector3 icon = PlaceLabel.IconSpot(LabelSize);
        Shapes.Part(PrimitiveType.Cylinder, "Label Initial Paint", icon, new Vector3(0.09f, 0.002f, 0.09f), Color.white, new Vector3(90f, 0f, 0f), sign, false, 0.3f);
        SchoolProps.Write(sign, LostThings.Owners[owner].Substring(0, 1), new Vector2(icon.x, icon.y), 0.06f, yellow ? DarkBrownWords : colour * 0.8f).transform.localPosition += new Vector3(0f, 0f, -0.003f);

        PutBackOutline place = new GameObject("Place - " + LostThings.Owners[owner] + "'s cubby").AddComponent<PutBackOutline>();
        place.transform.position = c + new Vector3(0f, CubbyHeight / 2f, 0f);
        place.task = task;
        place.placeName = LostThings.Owners[owner] + "'s " + LostThings.ColourWords[owner] + " cubby";
        place.paint = new[] { plate };
        place.holdingPrompt = "Put {0} in " + place.placeName;
        place.emptyHandsPrompt = "Whose things go here?";
        place.emptyHandsText = "This is " + place.placeName + ". Find the lost things with a " + LostThings.ColourWords[owner] + " sticker!";
        place.Setup(new Vector3(CubbyDepth + 0.1f, CubbyHeight + 0.35f, CubbyWidth), new Vector3(0f, 0.1f, 0f));
        return place;
    }

    // One lost thing where the wind blew it; it goes into its owner's cubby (the first on the left, the second on the right)
    static PutBackItem AddThing(GameManager game, PutBackTask task, BlownThing blown, PutBackOutline cubby, int slot)
    {
        GameObject holder = new GameObject("Lost Thing - " + LostThings.NameOf(blown.thing));
        holder.transform.SetPositionAndRotation(blown.position, Quaternion.Euler(blown.turn));
        LostThings.Build(blown.thing, holder.transform);

        // Its spot in the cubby, standing up and facing the room
        int owner = LostThings.OwnerOf(blown.thing);
        Vector3 size = LostThings.SizeOf(blown.thing);
        Transform spot = new GameObject("Cubby Spot").transform;
        spot.SetPositionAndRotation(CubbyCentre(owner) + new Vector3(-0.03f, size.y / 2f, slot == 0 ? -0.18f : 0.18f), Quaternion.Euler(0f, 90f, 0f)); // its sticker (front) faces the room

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = LostThings.NameOf(blown.thing);
        item.holdTip = "It has a " + LostThings.ColourWords[owner] + " sticker with a big \"" + LostThings.Owners[owner].Substring(0, 1) + "\" on it. Click the cubby with the same colour!";
        item.home = cubby;
        item.target = spot;
        item.task = task;
        item.Setup(size + new Vector3(0.06f, 0.06f, 0.06f));
        cubby.accepts.Add(item);

        item.step = new TaskStep(LostThings.Owners[owner] + "'s " + item.itemName.Substring(4), blown.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}
