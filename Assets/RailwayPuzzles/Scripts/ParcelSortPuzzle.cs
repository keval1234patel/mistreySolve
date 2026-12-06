using System.Collections.Generic;
using UnityEngine;

// Railway puzzle 17: "Sort the Parcels!" - a medium task puzzle (not a mystery): reading and sorting.
// The parcel office's six parcels got muddled all over the platform. Three big hampers stand by the parcel office,
// one for each train line, and each hamper's sign lists the towns its train goes to:
//   HILL LINE (green): Pinewood, Snowpeak     SEA LINE (blue): Sandy Bay, Coral Cove     CITY LINE (red): Metro Town, Big Bridge
// Every parcel has a label with a town on it. The player reads the label, finds the hamper whose sign lists that town,
// and puts the parcel in. Nobody did anything wrong, so nobody blushes: everyone just smiles at the end.
public class ParcelSortPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "ParcelSort/";

    // One hamper (a train line): its name, its colour, the towns it goes to, and where it stands
    struct Line
    {
        public string name;
        public Color colour;
        public string[] towns;
        public Vector3 spot;
    }

    static readonly Line[] Lines =
    {
        new Line { name = "HILL LINE", colour = new Color(0.2f, 0.6f, 0.3f), towns = new[] { "PINEWOOD", "SNOWPEAK" }, spot = new Vector3(-19.0f, 0f, -4.7f) },
        new Line { name = "SEA LINE", colour = new Color(0.2f, 0.45f, 0.85f), towns = new[] { "SANDY BAY", "CORAL COVE" }, spot = new Vector3(-17.0f, 0f, -4.7f) },
        new Line { name = "CITY LINE", colour = new Color(0.8f, 0.2f, 0.2f), towns = new[] { "METRO TOWN", "BIG BRIDGE" }, spot = new Vector3(-15.0f, 0f, -4.7f) },
    };

    // One parcel: the town on its label, which line it goes on, where it lies, its size, and its hint
    struct ParcelInfo
    {
        public string town;
        public int line;
        public Vector3 spot;
        public Vector3 size;
        public string hint;
    }

    static readonly ParcelInfo[] Parcels =
    {
        new ParcelInfo { town = "SNOWPEAK", line = 0, spot = new Vector3(-12.2f, 0f, -1.3f), size = new Vector3(0.4f, 0.28f, 0.32f), hint = "A parcel is on the platform near the bench at the west end." },
        new ParcelInfo { town = "CORAL COVE", line = 1, spot = new Vector3(-8.8f, 0f, -7.6f), size = new Vector3(0.34f, 0.22f, 0.3f), hint = "A parcel is in the waiting room." },
        new ParcelInfo { town = "METRO TOWN", line = 2, spot = new Vector3(-3.0f, 0f, -1.6f), size = new Vector3(0.38f, 0.3f, 0.34f), hint = "A parcel is on the platform near the ticket office." },
        new ParcelInfo { town = "PINEWOOD", line = 0, spot = new Vector3(3.0f, 0f, -1.2f), size = new Vector3(0.3f, 0.2f, 0.26f), hint = "A parcel is on the platform near the big clock." },
        new ParcelInfo { town = "BIG BRIDGE", line = 2, spot = new Vector3(9.8f, 0f, -1.0f), size = new Vector3(0.42f, 0.26f, 0.3f), hint = "A parcel is on the platform near the steam engine." },
        new ParcelInfo { town = "SANDY BAY", line = 1, spot = new Vector3(15.8f, 0f, -1.4f), size = new Vector3(0.36f, 0.24f, 0.32f), hint = "A parcel is on the platform at the east end, near the bookstall." },
    };

    public override string Title => "Sort the Parcels!";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Parcels sorted";

    public override string Story =>
        "Oh no - the parcel office's six parcels have been muddled up all over the platform, and the trains are coming!\n\n" +
        "Three big hampers stand by the parcel office: the HILL LINE, the SEA LINE and the CITY LINE. Each hamper's sign lists the " +
        "towns its train goes to. Read the town on each parcel's label, find the hamper with that town on its sign, and put the " +
        "parcel in.\n\nClick a parcel to pick it up, then click the right hamper.";

    public override string Question => "Can you sort all the parcels?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "Well done! Every parcel is in the right hamper, and each one will reach the right town. Mr. Bose says you're the best " +
        "parcel sorter Sunnyvale Junction has ever had!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Bose, new Vector3(-17.0f, 0f, -2.8f)),
        new CastSpot(RailwayPeople.Meera, AtCarriageDoor),
        new CastSpot(RailwayPeople.Dadi, InWaitingRoom),
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The luggage trolley is parked out of the way, further along the platform
        RailwayBuilder.LuggageTrolley.position = new Vector3(-11.0f, 0f, -0.9f);

        // What each person says (in RailwayPuzzles/Resources/ParcelSort)
        Say(Person(scene, RailwayPeople.Bose), "bose", "Read the town on each parcel, then find the hamper with that town on its sign. Every parcel must reach the right town!");
        Say(Person(scene, RailwayPeople.Meera), "meera", "Coral Cove sounds like the seaside. But check the signs to be sure!");
        Say(Person(scene, RailwayPeople.Dadi), "dadi", "Read slowly, beta. The town's name is on the label on top of each parcel.");
        Say(Person(scene, RailwayPeople.Lata), "lata", "I saw a parcel by the steam engine, and another one in the waiting room!");

        PutBackTask task = new GameObject("Parcel Sort Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Read the town on the label - then find the hamper whose sign lists that town!";

        PutBackOutline[] hampers = new PutBackOutline[Lines.Length];
        for (int i = 0; i < Lines.Length; i++) hampers[i] = BuildHamper(task, Lines[i]);

        Dictionary<PutBackItem, ParcelInfo> parcelOf = new Dictionary<PutBackItem, ParcelInfo>();
        for (int i = 0; i < Parcels.Length; i++)
        {
            PutBackItem item = AddParcel(scene.game, task, Parcels[i], hampers[Parcels[i].line], i);
            parcelOf[item] = Parcels[i];
        }

        // The tip for the wrong hamper
        task.wrongPlaceTip = (item, place) =>
            parcelOf.TryGetValue(item, out ParcelInfo parcel)
                ? "This parcel is going to " + parcel.town + ". Is " + parcel.town + " on the sign of " + place.placeName + "? Look at the other signs!"
                : "Read the town on the parcel's label!";
    }

    // One big open hamper with a coloured sign listing its towns
    static PutBackOutline BuildHamper(PutBackTask task, Line line)
    {
        Transform hamper = new GameObject("Hamper - " + line.name).transform;
        hamper.position = line.spot;
        Color wicker = new Color(0.72f, 0.55f, 0.32f);
        const float W = 1.0f, D = 0.7f, H = 0.6f;
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Hamper Wicker", new Vector3(side * W / 2f, H / 2f, 0f), new Vector3(0.04f, H, D), wicker, hamper, true, 0.15f);
            Shapes.Part(PrimitiveType.Cube, "Hamper Wicker", new Vector3(0f, H / 2f, side * D / 2f), new Vector3(W, H, 0.04f), wicker, hamper, true, 0.15f);
        }
        Shapes.Part(PrimitiveType.Cube, "Hamper Bottom", new Vector3(0f, 0.03f, 0f), new Vector3(W, 0.06f, D), wicker * 0.85f, hamper, false, 0.15f);

        // The sign on the front (facing the platform): the line's name and its towns
        Transform sign = SchoolProps.OnSurface(hamper, "Hamper Sign", new Vector3(0f, H * 0.55f, D / 2f + 0.025f), Vector3.forward);
        GameObject board = Shapes.Part(PrimitiveType.Cube, "Sign Paint", new Vector3(0f, 0f, 0.005f), new Vector3(0.9f, 0.5f, 0.01f), line.colour, sign, false, 0.3f);
        SchoolProps.Write(sign, line.name, new Vector2(0f, 0.15f), 0.07f, Color.white);
        SchoolProps.Write(sign, line.towns[0] + "\n" + line.towns[1], new Vector2(0f, -0.07f), 0.06f, Color.white);

        PutBackOutline place = new GameObject("Place - " + line.name).AddComponent<PutBackOutline>();
        place.transform.position = line.spot + new Vector3(0f, 0.35f, 0f);
        place.task = task;
        place.placeName = "the " + line.name + " hamper";
        place.paint = new[] { board.GetComponent<Renderer>() };
        place.holdingPrompt = "Put {0} in the " + line.name + " hamper";
        place.emptyHandsPrompt = "The " + line.name + " hamper";
        place.emptyHandsText = "The " + line.name + " goes to " + line.towns[0] + " and " + line.towns[1] + ". Find the parcels for those towns!";
        place.Setup(new Vector3(W, 0.8f, D + 0.1f), Vector3.zero);
        return place;
    }

    // One parcel lying on the platform; it goes into its line's hamper
    static PutBackItem AddParcel(GameManager game, PutBackTask task, ParcelInfo parcel, PutBackOutline hamper, int index)
    {
        GameObject holder = new GameObject("Parcel - " + parcel.town);
        holder.transform.SetPositionAndRotation(parcel.spot + new Vector3(0f, parcel.size.y / 2f, 0f), Quaternion.Euler(0f, index * 37f - 40f, 0f));
        RailwayProps.Parcel(holder.transform, new Vector3(0f, -parcel.size.y / 2f, 0f), 0f, parcel.size, parcel.town, Color.white);

        Transform spot = new GameObject("Hamper Spot").transform;
        spot.position = hamper.transform.position + new Vector3((index % 2 == 0 ? -0.2f : 0.2f), -0.1f, 0f);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = "the " + parcel.town + " parcel";
        item.home = hamper;
        item.target = spot;
        item.task = task;
        item.Setup(parcel.size + new Vector3(0.08f, 0.1f, 0.08f));
        hamper.accepts.Add(item);

        item.step = new TaskStep("the " + parcel.town + " parcel", parcel.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}
