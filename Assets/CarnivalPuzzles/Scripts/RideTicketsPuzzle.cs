using System.Collections.Generic;
using UnityEngine;

// Carnival puzzle 4: "Ride Ticket Rush!" - an easy task puzzle (not a mystery): counting from 1 to 5.
// Mr. Singh dropped his ticket bag, and bundles of tickets scattered across the fair. Every ride has a ticket box with a
// big number on it: the player counts the tickets in each bundle and puts it in the box with the same number.
// When a box gets its tickets, its lamp turns green - and the Ferris wheel and the carousel start turning!
// Mr. Singh dropped the bag, so he is the "Culprit" only so that he blushes at the end.
public class RideTicketsPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "RideTickets/";

    // ---------- Colours ----------
    static readonly Color TicketOrange = new Color(1f, 0.55f, 0.15f);
    static readonly Color BoxRed = new Color(0.8f, 0.15f, 0.18f);
    static readonly Color LampRed = new Color(1f, 0.15f, 0.1f);
    static readonly Color LampGreen = new Color(0.2f, 1f, 0.3f);
    const float TicketGap = 0.06f;   // tickets in a bundle are laid out side by side, so they can be counted

    // Each ride: its name, how many tickets it needs, where its ticket box stands and which way the box faces
    struct Ride
    {
        public string name;
        public int tickets;
        public Vector3 box;
        public Vector3 facing;     // the box's front faces this spot (where people walk)
    }

    static readonly Ride[] Rides =
    {
        new Ride { name = "the Ferris wheel", tickets = 5, box = new Vector3(-2.9f, 0f, 17.4f), facing = new Vector3(0f, 0f, 14f) },
        new Ride { name = "the carousel", tickets = 4, box = new Vector3(-4.3f, 0f, 10.9f), facing = new Vector3(0f, 0f, 10.9f) },
        new Ride { name = "the strongman bell", tickets = 3, box = new Vector3(2.9f, 0f, -3.6f), facing = new Vector3(0f, 0f, -3.6f) },
        new Ride { name = "the mirror maze", tickets = 2, box = new Vector3(6.2f, 0f, 6.5f), facing = new Vector3(2f, 0f, 6.5f) },
        new Ride { name = "the petting zoo", tickets = 1, box = new Vector3(6.6f, 0f, 14.6f), facing = new Vector3(3f, 0f, 14.6f) },
    };

    // Where each bundle of tickets landed (the number of tickets in it, and the hint)
    struct Bundle
    {
        public int tickets;
        public string hint;
    }

    static readonly Bundle[] Bundles =
    {
        new Bundle { tickets = 1, hint = "A bundle landed on Auntie Rosa's counter." },
        new Bundle { tickets = 2, hint = "A bundle is on the ground beside Bubbles' balloon cart." },
        new Bundle { tickets = 3, hint = "A bundle landed on the ring toss counter." },
        new Bundle { tickets = 4, hint = "A bundle is on the ground in front of the ticket booth." },
        new Bundle { tickets = 5, hint = "A bundle landed on the prize stand counter." },
    };

    public override string Title => "Ride Ticket Rush!";

    public override bool IsTask => true;

    public override string TaskCounterText => "Rides opened";

    public override string Story =>
        "Mr. Singh dropped his ticket bag, and bundles of tickets scattered all across the fair! No ride can open until its " +
        "ticket box has exactly the right number of tickets.\n\n" +
        "Every ticket box has a big number on it. Find the 5 bundles of tickets, count the tickets in each one, and put it in " +
        "the box with the same number. Click a bundle to pick it up, then click the ticket box.\n\n" +
        "Watch the rides wake up one by one!";

    public override string Question => "Can you open every ride?";

    // Not a mystery: Mr. Singh dropped the bag, so he is the one who blushes when every ride is open
    public override string Culprit => CarnivalPeople.Singh;

    public override string SolvedText =>
        "Well done! Every ride has its tickets: the Ferris wheel and the carousel are turning, the bell is ready to ring, " +
        "the mirror maze is open and the goats are waiting for visitors. Mr. Singh promises to zip up his ticket bag next time!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Singh, AtTicketBooth),
        new CastSpot(CarnivalPeople.Bubbles, AtBalloonCart),
        new CastSpot(CarnivalPeople.Rohan, AtTheCrossroads),
        new CastSpot(CarnivalPeople.Dadi, OnCrossPathEast),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in CarnivalPuzzles/Resources/RideTickets)
        Say(Person(scene, CarnivalPeople.Singh), "singh", "Oh dear, I dropped my whole ticket bag! Every ride needs the right number of tickets before it can open.");
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "Honk honk! Count carefully - one, two, three!");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "I want to go on the Ferris wheel! It needs FIVE tickets!");
        Say(Person(scene, CarnivalPeople.Dadi), "dadi", "Look at the big number on each ticket box, beta.");

        // The big rides wait until they have their tickets
        CarnivalBuilder.Motion.wheelRunning = false;
        CarnivalBuilder.Motion.carouselRunning = false;

        PutBackTask task = new GameObject("Ride Tickets Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);

        // The ticket boxes
        var boxOf = new Dictionary<int, PutBackOutline>();
        var lampOf = new Dictionary<int, Renderer>();
        foreach (Ride ride in Rides)
        {
            boxOf[ride.tickets] = BuildTicketBox(task, ride, out Renderer lamp);
            lampOf[ride.tickets] = lamp;
        }

        // The bundles of tickets, scattered across the fair
        Vector3[] spots =
        {
            CarnivalBuilder.RosasStall.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.RosasStall, 0.6f)),
            CarnivalBuilder.CartSpot + new Vector3(0.6f, 0.01f, 0.6f),
            CarnivalBuilder.RingToss.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.RingToss, 0.6f)),
            new Vector3(-2.4f, 0.01f, -11.0f),
            CarnivalBuilder.PrizeStand.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.PrizeStand, -0.8f)),
        };
        var countOf = new Dictionary<PutBackItem, int>();
        var needsOf = new Dictionary<PutBackOutline, int>();
        foreach (var pair in boxOf) needsOf[pair.Value] = pair.Key;
        for (int i = 0; i < Bundles.Length; i++)
        {
            int count = Bundles[i].tickets;
            Renderer lamp = lampOf[count];
            PutBackItem bundle = AddBundle(scene.game, task, Bundles[i], spots[i], boxOf[count]);
            bundle.landed = () => OpenRide(count, lamp);
            countOf[bundle] = count;
        }

        // The tip for the wrong box: count again
        task.wrongPlaceTip = (bundle, box) =>
            "Hmm, " + RideNeeding(needsOf[box]).name + " needs " + needsOf[box] + " ticket" + (needsOf[box] == 1 ? "" : "s") +
            ". Count again - this bundle has " + countOf[bundle] + "!";
    }

    // The ride that needs this many tickets
    static Ride RideNeeding(int tickets) => System.Array.Find(Rides, r => r.tickets == tickets);

    // A ride gets its tickets: its lamp turns green, and the big rides start turning
    static void OpenRide(int tickets, Renderer lamp)
    {
        lamp.material.color = LampGreen;
        lamp.material.SetColor("_EmissionColor", LampGreen);
        if (tickets == 5) CarnivalBuilder.Motion.wheelRunning = true;
        if (tickets == 4) CarnivalBuilder.Motion.carouselRunning = true;
    }

    // ================= Ticket boxes =================

    // A red ticket box on a post: a big white number on the front, the ride's name, a slot on top and a lamp
    // (red = closed, green = open)
    static PutBackOutline BuildTicketBox(PutBackTask task, Ride ride, out Renderer lamp)
    {
        Transform box = new GameObject("Ticket Box - " + ride.name).transform;
        Vector3 away = ride.box - ride.facing;
        away.y = 0f;
        box.SetPositionAndRotation(ride.box, Quaternion.LookRotation(away)); // its front (-Z) faces the walkway
        Shapes.Part(PrimitiveType.Cube, "Ticket Box Paint", new Vector3(0f, 0.55f, 0f), new Vector3(0.4f, 0.5f, 0.3f), BoxRed, box, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Ticket Box Post Paint", new Vector3(0f, 0.15f, 0f), new Vector3(0.08f, 0.15f, 0.08f), new Color(0.2f, 0.2f, 0.22f), box, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Ticket Slot Paint", new Vector3(0f, 0.801f, 0f), new Vector3(0.2f, 0.004f, 0.03f), Color.black, box, false, 0.3f);

        // The big number on the front, and the ride's name under it
        Transform front = SchoolProps.OnSurface(box, "Ticket Box Front", new Vector3(0f, 0.6f, -0.151f), Vector3.back);
        GameObject plate = Shapes.Part(PrimitiveType.Cylinder, "Number Plate Paint", new Vector3(0f, 0f, 0.002f), new Vector3(0.24f, 0.002f, 0.24f), Color.white, new Vector3(90f, 0f, 0f), front, false, 0.3f);
        SchoolProps.Write(front, ride.tickets.ToString(), Vector2.zero, 0.18f, BoxRed);
        SchoolProps.Write(front, ride.name.Substring(4).ToUpper(), new Vector2(0f, -0.19f), 0.035f, Color.white);

        // The lamp on top: red until the ride has its tickets
        GameObject light = Shapes.Part(PrimitiveType.Sphere, "Ticket Box Lamp Glow", new Vector3(0f, 0.88f, 0.08f), Vector3.one * 0.09f, LampRed, box, false, 0.8f);
        Shapes.Glow(light, LampRed);
        lamp = light.GetComponent<Renderer>();

        // Where the tickets go in: the slot on top
        Transform slot = new GameObject("Ticket Slot").transform;
        slot.SetParent(box, false);
        slot.localPosition = new Vector3(0f, 0.82f, 0f);

        PutBackOutline place = box.gameObject.AddComponent<PutBackOutline>();
        place.task = task;
        place.hangPoint = slot;
        place.capacity = 1;
        place.placeName = ride.name + "'s ticket box";
        place.paint = new[] { plate.GetComponent<Renderer>() };
        place.holdingPrompt = "Put {0} in " + ride.name + "'s ticket box (" + ride.tickets + ")";
        place.emptyHandsPrompt = ride.name.Substring(4) + ": " + ride.tickets + " ticket" + (ride.tickets == 1 ? "" : "s");
        place.emptyHandsText = Capitalised(ride.name) + " needs " + ride.tickets + " ticket" + (ride.tickets == 1 ? "" : "s") + ". Find a bundle with exactly that many!";
        place.Setup(new Vector3(0.55f, 1.0f, 0.5f), new Vector3(0f, 0.5f, 0f));
        return place;
    }

    // ================= Bundles of tickets =================

    // A bundle of tickets lying flat where it landed, laid out side by side so they can be counted
    static PutBackItem AddBundle(GameManager game, PutBackTask task, Bundle bundle, Vector3 spot, PutBackOutline box)
    {
        GameObject holder = new GameObject("Tickets - " + bundle.tickets);
        holder.transform.SetPositionAndRotation(spot + new Vector3(0f, 0.01f, 0f), Quaternion.Euler(0f, bundle.tickets * 37f, 0f));
        float width = (bundle.tickets - 1) * TicketGap;
        for (int i = 0; i < bundle.tickets; i++)
        {
            Vector3 at = new Vector3(-width / 2f + i * TicketGap, 0f, (i % 2) * 0.01f);
            Shapes.Part(PrimitiveType.Cube, "Ticket Paper", at, new Vector3(0.05f, 0.004f, 0.09f), TicketOrange, new Vector3(0f, (i - bundle.tickets / 2) * 4f, 0f), holder.transform, false, 0.3f);
            Shapes.Part(PrimitiveType.Cube, "Ticket Stripe Paper", at + new Vector3(0f, 0.003f, 0f), new Vector3(0.05f, 0.002f, 0.015f), Color.white, holder.transform, false, 0.3f);
        }

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = "the bundle of tickets";
        item.holdTip = "You count them: " + CountAloud(bundle.tickets) + "! Which ticket box has that number?";
        item.home = box;
        item.task = task;
        item.hideOnArrival = true; // the tickets drop into the box
        item.Setup(new Vector3(width + 0.12f, 0.08f, 0.16f));
        box.accepts.Add(item);

        item.step = new TaskStep("the " + bundle.tickets + " ticket" + (bundle.tickets == 1 ? "" : "s") + " for " + RideNeeding(bundle.tickets).name, bundle.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }

    // "1, 2, 3"
    static string CountAloud(int n)
    {
        string said = "";
        for (int i = 1; i <= n; i++) said += (i > 1 ? ", " : "") + i;
        return said + (n == 1 ? " ticket" : " tickets");
    }

    // "the carousel" -> "The carousel"
    static string Capitalised(string text) => string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0]) + text.Substring(1);
}
