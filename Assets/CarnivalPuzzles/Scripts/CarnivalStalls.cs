using System.Collections.Generic;
using UnityEngine;

// The stalls, tents and other places at the carnival (part of CarnivalBuilder):
//   the ticket booth and the lost-and-found tent by the entrance, Auntie Rosa's candy floss and popcorn stall,
//   Bubbles' balloon cart, the ring toss, the prize stand with its giant teddy, Bubbles' big-top show tent,
//   the mirror maze and the petting zoo with three goats.
// Every stall is built the same way (Stall): a striped canopy with a scalloped edge and bulbs, a counter at the
// front, a sign on top and a warm light inside. In a stall's own space +Z points out to the customers,
// so puzzles can put things on its counter with simple numbers (see CounterSpot).
public static partial class CarnivalBuilder
{
    // ---------- Stall sizes ----------
    const float StallWallHeight = 2.8f;
    public const float CounterTopY = 1.03f;        // the top of every counter
    const float CounterDepth = 0.5f;

    // Each stall: where it is, which way it faces (yaw), and how wide and deep it is
    static readonly Vector3 TicketBoothCentre = new Vector3(-4.0f, 0f, -12.8f);
    const float TicketBoothWidth = 2.0f, TicketBoothDepth = 1.6f;
    static readonly Vector3 LostAndFoundCentre = new Vector3(4.0f, 0f, -12.8f);
    const float LostAndFoundWidth = 2.2f, LostAndFoundDepth = 1.8f;
    static readonly Vector3 RosasStallCentre = new Vector3(-5.3f, 0f, -6.4f);
    const float RosasStallWidth = 3.4f, RosasStallDepth = 2.2f;
    static readonly Vector3 RingTossCentre = new Vector3(5.4f, 0f, -9.4f);
    const float RingTossWidth = 3.4f, RingTossDepth = 2.6f;
    static readonly Vector3 PrizeStandCentre = new Vector3(5.3f, 0f, -2.1f);
    const float PrizeStandWidth = 3.2f, PrizeStandDepth = 1.8f;

    // ---------- The stalls (their own space: +Z = out to the customers) ----------
    public static Transform TicketBooth { get; private set; }
    public static Transform LostAndFound { get; private set; }
    public static Transform RosasStall { get; private set; }
    public static Transform RingToss { get; private set; }
    public static Transform PrizeStand { get; private set; }

    // ---------- Things a puzzle can change ----------
    public static Transform TicketBox { get; private set; }        // the blue ticket box on the ticket booth's counter
    public static Transform GiantCandyFloss { get; private set; }  // Rosa's giant candy floss on its stand
    public static Transform PopcornDial { get; private set; }      // the popcorn machine's dial (turn it to change the level)
    public static Transform PopcornInside { get; private set; }    // the popcorn inside the machine's glass
    public static Transform CartBalloons { get; private set; }     // the bunch of balloons on Bubbles' cart
    public static Transform RingTossBottles { get; private set; }  // the wide-necked bottles on the ring toss
    public static Transform RingTossPrizes { get; private set; }   // the prizes on the ring toss's back shelf
    public static Transform GiantTeddy { get; private set; }       // the top prize on the prize stand
    public static Transform TentPosterWords { get; private set; }  // the words on Bubbles' show poster
    public static Transform TentPoster { get; private set; }       // the poster's surface (to write new words on)
    public static Transform PenGate { get; private set; }          // the petting zoo's gate (turn it to open it)
    static GameObject penGateBlocker;

    // The mirror maze's arrow signs and the petting zoo's goats
    public class MazeSign
    {
        public Transform sign;   // the whole sign (on the wall)
        public Transform arrow;  // the arrow on it (turn it to point another way)
    }
    static readonly List<MazeSign> mazeSigns = new List<MazeSign>();
    public static List<MazeSign> MazeSigns => mazeSigns;
    static readonly List<Transform> goats = new List<Transform>();
    public static List<Transform> Goats => goats;

    // ---------- Places that puzzles use (world positions) ----------
    public static readonly Vector3 CartSpot = new Vector3(-3.4f, 0f, -1.6f);        // Bubbles' balloon cart
    public static readonly Vector3 CartKnot = new Vector3(-0.38f, 1.85f, -0.15f);   // where the balloons are tied on its pole (in the cart's own space)
    public static readonly Vector3 TentCentre = new Vector3(-9.6f, 0f, 16.6f);      // Bubbles' big top
    const float TentRadius = 3f;
    public static readonly Vector3 TentDoor = new Vector3(-6.6f, 0f, 16.6f);        // its doorway (facing east)
    public static readonly Vector3 TentStool = new Vector3(-6.1f, 0f, 17.7f);       // the stool beside the doorway
    public static readonly Vector3 MazeCentre = new Vector3(9.6f, 0f, 8.2f);        // the mirror maze
    const float MazeHalf = 3f, MazeHeight = 3f;
    public static readonly Vector3 PenCorner = new Vector3(7.2f, 0f, 14.2f);        // the petting zoo's south-west corner
    const float PenWidth = 5f, PenDepth = 4.2f;
    const float PenGateSouthZ = 15.6f, PenGateWidth = 1.2f;
    public static readonly Vector3 PenGateLatchOnGate = new Vector3(-0.04f, 0.9f, PenGateWidth - 0.05f); // in the gate's own space

    static readonly Color Blue = new Color(0.2f, 0.45f, 0.9f);
    static readonly Color Pink = new Color(1f, 0.45f, 0.65f);
    static readonly Color Cream = new Color(0.97f, 0.94f, 0.86f);
    static readonly Color Wood = new Color(0.6f, 0.42f, 0.26f);
    static readonly Color Straw = new Color(0.9f, 0.78f, 0.4f);
    static readonly Color WarmInside = new Color(1f, 0.8f, 0.55f);

    // A spot on a stall's counter, in the stall's own space: "across" = left/right along the counter
    public static Vector3 CounterSpot(Transform stall, float across)
    {
        return new Vector3(across, CounterTopY, StallDepth(stall) / 2f - 0.2f);
    }

    // How deep a stall is (from its back wall to the front of its counter)
    static float StallDepth(Transform stall)
    {
        if (stall == TicketBooth) return TicketBoothDepth;
        if (stall == LostAndFound) return LostAndFoundDepth;
        if (stall == RosasStall) return RosasStallDepth;
        if (stall == RingToss) return RingTossDepth;
        return PrizeStandDepth;
    }

    // ================= A stall =================

    // One stall: a wooden floor, back and side walls, a counter with striped front, corner posts,
    // a striped canopy sloping down to the front with a scalloped, bulb-covered edge, a sign on top
    // and a warm light inside. Returns the stall (its own space: +Z = out to the customers).
    static Transform Stall(string name, Vector3 centre, float yaw, float width, float depth, Color stripeA, Color stripeB, string sign, Color signBoard, Color signInk)
    {
        Transform s = new GameObject(name).transform;
        s.localPosition = centre;
        s.localRotation = Quaternion.Euler(0f, yaw, 0f);
        float front = depth / 2f;

        Shapes.Part(PrimitiveType.Cube, "Stall Floor Deck", new Vector3(0f, 0.04f, 0f), new Vector3(width, 0.08f, depth), Wood, s, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Stall Back Panel", new Vector3(0f, StallWallHeight / 2f, -front), new Vector3(width, StallWallHeight, 0.08f), stripeB * 0.95f, s, true, 0.2f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Stall Side Panel", new Vector3(side * width / 2f, StallWallHeight / 2f, 0f), new Vector3(0.08f, StallWallHeight, depth), stripeA, s, true, 0.2f);
            Shapes.Part(PrimitiveType.Cylinder, "Stall Upright", new Vector3(side * (width / 2f - 0.05f), StallWallHeight / 2f, front), new Vector3(0.1f, StallWallHeight / 2f, 0.1f), stripeA, s, false, 0.4f);
        }

        // The counter: a wooden top over a front of vertical stripes
        Shapes.Part(PrimitiveType.Cube, "Counter Top", new Vector3(0f, CounterTopY - 0.03f, front - 0.2f), new Vector3(width - 0.1f, 0.06f, CounterDepth), new Color(0.72f, 0.52f, 0.32f), s, true, 0.3f);
        int stripes = Mathf.RoundToInt(width / 0.28f);
        float stripeWidth = (width - 0.1f) / stripes;
        for (int i = 0; i < stripes; i++)
            Shapes.Part(PrimitiveType.Cube, "Counter Stripe", new Vector3(-width / 2f + 0.05f + (i + 0.5f) * stripeWidth, 0.5f, front), new Vector3(stripeWidth, 1.0f, 0.05f), i % 2 == 0 ? stripeA : stripeB, s, false, 0.3f);
        Blocker(s, new Vector3(0f, 0.5f, front), new Vector3(width, 1f, 0.1f));

        // The canopy: stripes running from the back down to the front, hanging out over the counter
        const float Overhang = 0.5f, Tilt = 10f;
        int canopyStripes = Mathf.Max(4, Mathf.RoundToInt(width / 0.42f));
        float canopyStripe = width / canopyStripes;
        float canopyLength = depth + Overhang;
        for (int i = 0; i < canopyStripes; i++)
            Shapes.Part(PrimitiveType.Cube, "Canopy Stripe", new Vector3(-width / 2f + (i + 0.5f) * canopyStripe, StallWallHeight + 0.12f, Overhang / 2f),
                new Vector3(canopyStripe + 0.01f, 0.05f, canopyLength), i % 2 == 0 ? stripeA : stripeB, new Vector3(Tilt, 0f, 0f), s, false, 0.3f);
        float edgeY = StallWallHeight + 0.12f - Mathf.Sin(Tilt * Mathf.Deg2Rad) * canopyLength / 2f;
        float edgeZ = Overhang / 2f + canopyLength / 2f;
        int scallops = Mathf.RoundToInt(width / 0.3f);
        for (int i = 0; i < scallops; i++)
        {
            float x = -width / 2f + (i + 0.5f) * width / scallops;
            Shapes.Part(PrimitiveType.Sphere, "Canopy Scallop", new Vector3(x, edgeY - 0.05f, edgeZ), new Vector3(width / scallops, 0.26f, 0.03f), i % 2 == 0 ? stripeA : stripeB, s, false, 0.3f);
            CarnivalProps.Bulb(s, new Vector3(x, edgeY - 0.22f, edgeZ + 0.03f), i % 2 == 0 ? Yellow : Color.white, 0.08f);
        }

        // The sign on top of the canopy, and the warm light inside (and a softer one on the customers)
        CarnivalProps.Sign(s, new Vector3(0f, StallWallHeight + 0.72f, front - 0.1f), Vector3.forward, new Vector2(width * 0.9f, 0.55f), sign, signBoard, signInk, Mathf.Min(0.24f, width * 0.9f / (sign.Length * 0.55f)));
        CarnivalProps.Glow(s, new Vector3(0f, 2.2f, front - 0.4f), WarmInside, 6f, 1.4f);
        CarnivalProps.Glow(s, new Vector3(0f, 2.3f, front + 1.2f), WarmInside, 5f, 0.6f);
        return s;
    }

    // ================= By the entrance =================

    // The ticket booth: a little red-and-white kiosk with a price board, a roll of tickets and the blue ticket box
    static void BuildTicketBooth()
    {
        Transform s = TicketBooth = Stall("Ticket Booth", TicketBoothCentre, 90f, TicketBoothWidth, TicketBoothDepth, Red, Color.white, "TICKETS", Yellow, Red);
        CarnivalProps.Sign(s, new Vector3(0f, 1.85f, -TicketBoothDepth / 2f + 0.05f), Vector3.forward, new Vector2(1.6f, 0.75f),
            "RIDES ........ 2 tickets\nGAMES ...... 1 ticket\nCANDY FLOSS .. 1 ticket", Cream, new Color(0.3f, 0.1f, 0.1f), 0.075f);

        // A big roll of red tickets, and a few loose tickets
        Vector3 roll = CounterSpot(s, -0.55f);
        Shapes.Part(PrimitiveType.Cylinder, "Ticket Roll", roll + new Vector3(0f, 0.08f, 0f), new Vector3(0.16f, 0.06f, 0.16f), Red, new Vector3(0f, 0f, 90f), s, false, 0.3f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Ticket Card", roll + new Vector3(0.15f + i * 0.06f, 0.003f, 0.08f - i * 0.03f), new Vector3(0.05f, 0.002f, 0.1f), Red * 1.05f, new Vector3(0f, i * 20f, 0f), s, false);

        // The ticket box: a blue metal box with a handle and a slot
        TicketBox = new GameObject("Ticket Box").transform;
        TicketBox.SetParent(s, false);
        TicketBox.localPosition = CounterSpot(s, 0.35f);
        Shapes.Part(PrimitiveType.Cube, "Ticket Box Metal", new Vector3(0f, 0.08f, 0f), new Vector3(0.32f, 0.16f, 0.22f), Blue, TicketBox, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Box Handle", new Vector3(0f, 0.18f, 0f), new Vector3(0.12f, 0.02f, 0.02f), Color.black, TicketBox, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Box Slot", new Vector3(0f, 0.161f, 0.05f), new Vector3(0.12f, 0.002f, 0.015f), Color.black, TicketBox, false);
    }

    // The lost-and-found tent: a blue-and-white stall with a locked cupboard and a shelf of lost things
    static void BuildLostAndFound()
    {
        Transform s = LostAndFound = Stall("Lost And Found Tent", LostAndFoundCentre, -90f, LostAndFoundWidth, LostAndFoundDepth, Blue, Color.white, "LOST & FOUND", Color.white, Blue);
        float back = -LostAndFoundDepth / 2f;

        // The cupboard where found things are locked away, with a padlock on its doors
        Shapes.Part(PrimitiveType.Cube, "Lost Cupboard", new Vector3(-0.5f, 0.9f, back + 0.3f), new Vector3(0.8f, 1.6f, 0.45f), Wood, s, true, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Cupboard Door Line", new Vector3(-0.5f, 0.9f, back + 0.526f), new Vector3(0.01f, 1.5f, 0.005f), Wood * 0.6f, s, false);
        Shapes.Part(PrimitiveType.Cube, "Padlock Metal", new Vector3(-0.5f, 1.0f, back + 0.54f), new Vector3(0.08f, 0.09f, 0.03f), Gold, s, false, 0.9f);

        // A shelf of lost things: an umbrella, a cap, one lonely shoe and a little teddy
        Shapes.Part(PrimitiveType.Cube, "Shelf", new Vector3(0.5f, 1.5f, back + 0.2f), new Vector3(0.9f, 0.04f, 0.3f), Wood, s, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Lost Umbrella Cloth", new Vector3(0.25f, 1.65f, back + 0.2f), new Vector3(0.06f, 0.13f, 0.06f), new Color(0.3f, 0.3f, 0.7f), new Vector3(0f, 0f, 80f), s, false, 0.3f);
        Shapes.Part(PrimitiveType.Sphere, "Lost Cap", new Vector3(0.55f, 1.57f, back + 0.2f), new Vector3(0.18f, 0.08f, 0.18f), new Color(0.2f, 0.6f, 0.3f), s, false, 0.2f);
        CarnivalProps.TeddyBear(s, new Vector3(0.8f, 1.52f, back + 0.2f), 0.8f, new Color(0.7f, 0.5f, 0.3f), 0f);
        Shapes.Part(PrimitiveType.Sphere, "Lost Shoe", new Vector3(0.4f, 0.12f, back + 0.3f), new Vector3(0.1f, 0.08f, 0.24f), new Color(0.9f, 0.3f, 0.5f), s, false, 0.4f);
        CarnivalProps.Sign(s, new Vector3(0.5f, 2.0f, back + 0.05f), Vector3.forward, new Vector2(0.9f, 0.3f), "Ask Mr. Singh for the key", Cream, Blue, 0.06f);
    }

    // ================= Auntie Rosa's stall =================

    // Candy floss and popcorn: a pink-and-white stall with a spinning candy-floss tub, a glass popcorn
    // machine glowing yellow inside (with its LOW-HIGH-MAX dial), the giant candy floss on its stand,
    // bags of candy floss hanging at the back and boxes of popcorn on a shelf
    static void BuildRosasStall()
    {
        Transform s = RosasStall = Stall("Rosas Stall", RosasStallCentre, 90f, RosasStallWidth, RosasStallDepth, Pink, Color.white, "ROSA'S CANDY FLOSS & POPCORN", Color.white, new Color(0.85f, 0.15f, 0.45f));
        float back = -RosasStallDepth / 2f;

        // The candy-floss machine: a steel tub with pink floss swirling inside
        Vector3 tub = CounterSpot(s, 1.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Candy Floss Machine Steel", tub + new Vector3(0f, 0.12f, -0.05f), new Vector3(0.5f, 0.12f, 0.5f), new Color(0.8f, 0.82f, 0.85f), s, false, 0.8f);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Sphere, "Candy Floss Puff", tub + new Vector3(Mathf.Cos(i) * 0.12f, 0.24f, -0.05f + Mathf.Sin(i) * 0.12f), Vector3.one * 0.12f, CarnivalProps.CandyPink, s, false, 0.05f);

        // The popcorn machine: a red base with the dial, glass walls, a red roof with POPCORN on it, and popcorn inside
        Transform machine = new GameObject("Popcorn Machine").transform;
        machine.SetParent(s, false);
        machine.localPosition = CounterSpot(s, -1.0f) + new Vector3(0f, 0f, -0.05f);
        Shapes.Part(PrimitiveType.Cube, "Popcorn Machine Base", new Vector3(0f, 0.12f, 0f), new Vector3(0.62f, 0.24f, 0.44f), Red, machine, false, 0.6f);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Popcorn Glass", new Vector3(0f, 0.53f, 0f), new Vector3(0.6f, 0.58f, 0.42f), new Color(0.9f, 0.95f, 1f), machine, false, 0.95f);
        Shapes.SeeThrough(glass, 0.18f);
        Shapes.Part(PrimitiveType.Cube, "Popcorn Machine Lid", new Vector3(0f, 0.87f, 0f), new Vector3(0.66f, 0.1f, 0.46f), Red, machine, false, 0.6f);
        Transform word = SchoolProps.OnSurface(machine, "Popcorn Word", new Vector3(0f, 0.87f, 0.231f), Vector3.forward);
        SchoolProps.Write(word, "POPCORN", Vector2.zero, 0.07f, Yellow);
        Shapes.Part(PrimitiveType.Cylinder, "Popcorn Kettle Steel", new Vector3(0f, 0.72f, 0f), new Vector3(0.2f, 0.06f, 0.2f), new Color(0.75f, 0.75f, 0.78f), machine, false, 0.8f);
        PopcornInside = new GameObject("Popcorn Inside").transform;
        PopcornInside.SetParent(machine, false);
        CarnivalProps.PopcornPile(PopcornInside, new Vector3(0f, 0.24f, 0f), 0.25f, 0.12f, 40, 21);
        CarnivalProps.Glow(machine, new Vector3(0f, 0.6f, 0.4f), new Color(1f, 0.85f, 0.5f), 2.5f, 1.2f);

        // The dial on the front of the base: LOW, HIGH and MAX, with its pointer on LOW
        Transform dialFace = SchoolProps.OnSurface(machine, "Dial Face", new Vector3(0f, 0.12f, 0.221f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cylinder, "Dial Plate", new Vector3(0f, 0f, -0.003f), new Vector3(0.13f, 0.003f, 0.13f), Color.white, new Vector3(90f, 0f, 0f), dialFace, false, 0.6f);
        SchoolProps.Write(dialFace, "LOW", new Vector2(-0.085f, 0.05f), 0.022f, Color.white);
        SchoolProps.Write(dialFace, "HIGH", new Vector2(0f, 0.085f), 0.022f, Color.white);
        SchoolProps.Write(dialFace, "MAX", new Vector2(0.085f, 0.05f), 0.022f, Yellow);
        PopcornDial = new GameObject("Popcorn Dial").transform;
        PopcornDial.SetParent(dialFace, false);
        PopcornDial.localPosition = new Vector3(0f, 0f, -0.008f);
        PopcornDial.localRotation = Quaternion.Euler(0f, 0f, 50f); // pointing at LOW
        Shapes.Part(PrimitiveType.Cube, "Dial Pointer", new Vector3(0f, 0.03f, 0f), new Vector3(0.012f, 0.06f, 0.006f), Color.black, PopcornDial, false, 0.5f);

        // The giant candy floss on its stand in the middle of the counter, with a little sign
        Vector3 stand = CounterSpot(s, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Floss Stand Steel", stand + new Vector3(0f, 0.12f, 0f), new Vector3(0.06f, 0.12f, 0.06f), new Color(0.8f, 0.82f, 0.85f), s, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Floss Stand Foot", stand + new Vector3(0f, 0.01f, 0f), new Vector3(0.2f, 0.01f, 0.2f), new Color(0.8f, 0.82f, 0.85f), s, false, 0.8f);
        GiantCandyFloss = CarnivalProps.CandyFloss(s, stand + new Vector3(0f, 0.2f, 0f), 2.2f, Vector3.zero);
        CarnivalProps.Sign(s, stand + new Vector3(0f, 0.08f, 0.2f), Vector3.forward, new Vector2(0.4f, 0.14f), "GIANT CANDY FLOSS", Cream, new Color(0.85f, 0.15f, 0.45f), 0.03f);

        // Bags of candy floss hanging along the back, and boxes of popcorn on a shelf
        Shapes.Part(PrimitiveType.Cube, "Hanging Rail", new Vector3(0f, 2.3f, back + 0.15f), new Vector3(RosasStallWidth - 0.3f, 0.03f, 0.03f), Color.white, s, false, 0.5f);
        for (int i = 0; i < 7; i++)
        {
            float x = -1.3f + i * 0.43f;
            CarnivalProps.CandyFloss(s, new Vector3(x, 1.85f, back + 0.15f), 1f, new Vector3(180f, 0f, 0f));
            GameObject bag = Shapes.Part(PrimitiveType.Cube, "Floss Bag Plastic", new Vector3(x, 1.68f, back + 0.15f), new Vector3(0.26f, 0.32f, 0.2f), Color.white, s, false, 0.9f);
            Shapes.SeeThrough(bag, 0.15f);
        }
        Shapes.Part(PrimitiveType.Cube, "Shelf", new Vector3(0f, 1.2f, back + 0.18f), new Vector3(RosasStallWidth - 0.3f, 0.04f, 0.3f), Wood, s, false, 0.3f);
        for (int i = 0; i < 6; i++)
            CarnivalProps.PopcornBox(s, new Vector3(-1.2f + i * 0.48f, 1.22f, back + 0.18f), i * 15f);
        CarnivalProps.Glow(s, new Vector3(0f, 1.6f, 0.2f), new Color(1f, 0.6f, 0.8f), 4f, 0.8f);
    }

    // ================= Bubbles' balloon cart =================

    // A little yellow cart on two wheels, with a striped skirt, a helium tank, a sign, and a big bunch of balloons
    static void BuildBalloonCart()
    {
        Transform cart = new GameObject("Balloon Cart").transform;
        cart.localPosition = CartSpot;
        Shapes.Part(PrimitiveType.Cube, "Balloon Cart Box", new Vector3(0f, 0.7f, 0f), new Vector3(1.1f, 0.6f, 0.65f), Yellow, cart, true, 0.5f);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Cube, "Cart Stripe", new Vector3(-0.46f + i * 0.184f, 0.7f, 0.33f), new Vector3(0.09f, 0.6f, 0.01f), Red, cart, false, 0.5f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Cart Wheel", new Vector3(side * 0.35f, 0.3f, 0.35f), new Vector3(0.55f, 0.03f, 0.55f), Color.black, new Vector3(90f, 0f, 0f), cart, false, 0.3f);
            Shapes.Part(PrimitiveType.Cylinder, "Cart Wheel Hub", new Vector3(side * 0.35f, 0.3f, 0.37f), new Vector3(0.12f, 0.02f, 0.12f), Gold, new Vector3(90f, 0f, 0f), cart, false, 0.8f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Cart Handle Bar", new Vector3(-0.75f, 0.95f, 0f), new Vector3(0.04f, 0.3f, 0.04f), Color.black, new Vector3(0f, 0f, 90f), cart, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Helium Tank Steel", new Vector3(0.75f, 0.55f, -0.1f), new Vector3(0.25f, 0.55f, 0.25f), new Color(0.6f, 0.62f, 0.66f), cart, true, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Tank Valve Steel", new Vector3(0.75f, 1.15f, -0.1f), new Vector3(0.06f, 0.06f, 0.06f), Gold, cart, false, 0.9f);
        CarnivalProps.Sign(cart, new Vector3(0f, 1.18f, 0.2f), Vector3.right, new Vector2(0.55f, 0.28f), "BUBBLES'\nBALLOONS", Color.white, Red, 0.07f);

        // The balloon pole: tall, red-and-white striped, at the back corner of the cart (so the sign doesn't hide it),
        // with a gold ball on top and a white knot near the top where the big bunch of balloons is tied
        Vector3 knot = CartKnot;
        for (int band = 0; band < 10; band++)
            Shapes.Part(PrimitiveType.Cylinder, "Balloon Pole Band", new Vector3(knot.x, 1.05f + band * 0.1f, knot.z), new Vector3(0.065f, 0.05f, 0.065f), band % 2 == 0 ? Red : Color.white, cart, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Balloon Pole Top", new Vector3(knot.x, 2.06f, knot.z), Vector3.one * 0.09f, Gold, cart, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Balloon Knot", knot, new Vector3(0.085f, 0.025f, 0.085f), Color.white, cart, false, 0.3f);
        CartBalloons = new GameObject("Cart Balloons").transform;
        CartBalloons.SetParent(cart, false);
        for (int i = 0; i < 16; i++)
        {
            float angle = i * 2.4f; // spread round like the seeds of a sunflower
            float radius = 0.18f + 0.06f * (i % 5);
            Vector3 top = knot + new Vector3(Mathf.Cos(angle) * radius, 0.9f + (i % 4) * 0.22f, Mathf.Sin(angle) * radius);
            CarnivalProps.Balloon(CartBalloons, top, CarnivalProps.FairColors[i % 6], 0f);
            CarnivalProps.Piece(CartBalloons, "Balloon String", knot, top + Vector3.down * 0.17f, 0.005f, Color.white);
        }
    }

    // Some balloons that got away, floating high over the fair (the runaway balloons)
    public static void RunawayBalloons(int count)
    {
        Transform sky = new GameObject("Runaway Balloons").transform;
        for (int i = 0; i < count; i++)
        {
            Vector3 spot = new Vector3(-2f + i * 0.7f, 9f + (i % 3) * 1.3f + i * 0.4f, 6f + (i % 2) * 2f);
            CarnivalProps.Balloon(sky, spot, CarnivalProps.FairColors[(i + 2) % 6], 0.6f);
        }
    }

    // ================= Ring toss and prizes =================

    // Ring toss: a blue-and-yellow stall with three steps of glass bottles (throw a ring over a neck to win),
    // a pile of rings on the counter, and the prizes on a shelf at the back
    static void BuildRingToss()
    {
        Transform s = RingToss = Stall("Ring Toss", RingTossCentre, -90f, RingTossWidth, RingTossDepth, Blue, Yellow, "RING TOSS!  3 rings - 1 ticket", Yellow, Blue);
        float back = -RingTossDepth / 2f;

        // Three steps of bottles, each step higher and further back
        RingTossBottles = new GameObject("Ring Toss Bottles").transform;
        RingTossBottles.SetParent(s, false);
        Color[] glass = { new Color(0.2f, 0.6f, 0.35f), new Color(0.3f, 0.5f, 0.85f), new Color(0.6f, 0.35f, 0.15f) };
        for (int step = 0; step < 3; step++)
        {
            float z = back + 1.05f - step * 0.32f;
            float y = 0.55f + step * 0.25f;
            Shapes.Part(PrimitiveType.Cube, "Bottle Step Table", new Vector3(0f, y / 2f, z), new Vector3(2.6f, y, 0.32f), step % 2 == 0 ? Red : Color.white, s, false, 0.3f);
            for (int i = 0; i < 7; i++)
                CarnivalProps.TossBottle(RingTossBottles, new Vector3(-1.05f + i * 0.35f, y, z), glass[(i + step) % 3], true); // wide necks: the ring only just fits, so it is hard to win
        }

        // Rings ready to throw, laid out in two rows of three on the counter, none on top of another, so all 6 can be
        // counted (the Crack the Code puzzle asks how many there are)
        for (int i = 0; i < 6; i++)
            CarnivalProps.TossRing(s, CounterSpot(s, -1.1f + (i % 3) * 0.22f) + new Vector3(0f, 0.01f, i / 3 == 0 ? -0.11f : 0.11f), 0.09f, CarnivalProps.FairColors[i % 6], new Vector3(0f, i * 25f, 0f));

        // The prizes on a shelf at the back: little teddies and balls
        Shapes.Part(PrimitiveType.Cube, "Shelf", new Vector3(0f, 1.6f, back + 0.2f), new Vector3(RingTossWidth - 0.3f, 0.04f, 0.32f), Wood, s, false, 0.3f);
        RingTossPrizes = new GameObject("Ring Toss Prizes").transform;
        RingTossPrizes.SetParent(s, false);
        for (int i = 0; i < 8; i++)
        {
            if (i % 3 == 2) Shapes.Part(PrimitiveType.Sphere, "Ball", new Vector3(-1.3f + i * 0.37f, 1.73f, back + 0.2f), Vector3.one * 0.2f, CarnivalProps.FairColors[i % 6], RingTossPrizes, false, 0.6f);
            else CarnivalProps.TeddyBear(RingTossPrizes, new Vector3(-1.3f + i * 0.37f, 1.62f, back + 0.2f), 0.9f, CarnivalProps.FairColors[(i + 1) % 6], 0f);
        }
    }

    // The prize stand: shelves of teddies and toys, with the GIANT teddy on the top shelf as the top prize
    static void BuildPrizeStand()
    {
        Transform s = PrizeStand = Stall("Prize Stand", PrizeStandCentre, -90f, PrizeStandWidth, PrizeStandDepth, Red, Yellow, "PRIZES", Red, Yellow);
        float back = -PrizeStandDepth / 2f;
        for (int row = 0; row < 2; row++)
        {
            float y = 1.15f + row * 0.5f;
            Shapes.Part(PrimitiveType.Cube, "Shelf", new Vector3(0f, y, back + 0.22f), new Vector3(PrizeStandWidth - 0.3f, 0.04f, 0.36f), Wood, s, false, 0.3f);
            for (int i = 0; i < 7; i++)
            {
                if (row == 1 && Mathf.Abs(i - 3) <= 1) continue; // room in the middle of the top shelf for the giant teddy
                Vector3 spot = new Vector3(-1.2f + i * 0.4f, y + 0.02f, back + 0.22f);
                if ((i + row) % 3 == 0) Shapes.Part(PrimitiveType.Sphere, "Ball", spot + Vector3.up * 0.1f, Vector3.one * 0.2f, CarnivalProps.FairColors[(i + row) % 6], s, false, 0.6f);
                else CarnivalProps.TeddyBear(s, spot, 1f, CarnivalProps.FairColors[(i * 2 + row) % 6], 0f);
            }
        }

        // The giant teddy: a huge brown bear with a red bow, and a TOP PRIZE label under it
        GiantTeddy = CarnivalProps.TeddyBear(s, new Vector3(0f, 1.67f, back + 0.25f), 3.2f, new Color(0.6f, 0.4f, 0.22f), 0f);
        CarnivalProps.Sign(s, new Vector3(0f, 1.6f, back + 0.42f), Vector3.forward, new Vector2(0.9f, 0.16f), "* TOP PRIZE *", Yellow, Red, 0.07f);
    }

    // ================= Bubbles' big top =================

    // A round red-and-white striped circus tent with a pointed roof, a flag, bulbs round the edge,
    // its doorway facing the walkway (with the curtains tied back), a stool beside it and the show's poster
    static void BuildClownTent()
    {
        Transform tent = new GameObject("Big Top Tent").transform;
        Vector3 c = TentCentre;
        const int Panels = 24;
        const float WallHeight = 2.4f, RoofTop = 4.8f;
        for (int i = 0; i < Panels; i++)
        {
            float a = (i + 0.5f) * 360f / Panels;
            if (Mathf.Abs(Mathf.DeltaAngle(a, 90f)) < 16f) continue; // the doorway, facing east
            Vector3 spot = c + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, WallHeight / 2f, TentRadius);
            Shapes.Part(PrimitiveType.Cube, "Tent Cloth Panel", spot, new Vector3(2f * Mathf.PI * TentRadius / Panels + 0.02f, WallHeight, 0.06f), i % 2 == 0 ? Red : Color.white, new Vector3(0f, a, 0f), tent, true, 0.2f);
        }

        // The pointed roof
        float slope = Mathf.Atan2(RoofTop - WallHeight, TentRadius + 0.2f) * Mathf.Rad2Deg;
        float roofLength = Mathf.Sqrt((TentRadius + 0.2f) * (TentRadius + 0.2f) + (RoofTop - WallHeight) * (RoofTop - WallHeight));
        for (int i = 0; i < Panels; i++)
        {
            float a = (i + 0.5f) * 360f / Panels;
            Vector3 middle = c + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, (RoofTop + WallHeight) / 2f, (TentRadius + 0.2f) / 2f);
            Shapes.Part(PrimitiveType.Cube, "Tent Roof Cloth", middle, new Vector3(2f * Mathf.PI * TentRadius / Panels * 1.1f, 0.05f, roofLength), i % 2 == 0 ? Red : Color.white, new Vector3(slope, a, 0f), tent, false, 0.2f);
            CarnivalProps.Bulb(tent, c + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, WallHeight - 0.05f, TentRadius + 0.25f), i % 2 == 0 ? Yellow : Color.white, 0.09f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Tent Flag Pole", c + new Vector3(0f, RoofTop + 0.5f, 0f), new Vector3(0.05f, 0.6f, 0.05f), Gold, tent, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Tent Flag", c + new Vector3(0.3f, RoofTop + 0.9f, 0f), new Vector3(0.55f, 0.32f, 0.02f), Yellow, tent, false, 0.3f);

        // The doorway: curtains tied back at the sides, a little stage and a pink spotlight inside
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Tent Curtain", TentDoor + new Vector3(-0.05f, 1.2f, side * 0.72f), new Vector3(0.08f, 2.4f, 0.3f), new Color(0.6f, 0.08f, 0.15f), tent, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Tent Stage Platform", c + new Vector3(-1.2f, 0.2f, 0f), new Vector3(2.6f, 0.2f, 2.6f), new Color(0.35f, 0.15f, 0.4f), tent, true, 0.3f);
        CarnivalProps.Glow(tent, c + new Vector3(-0.8f, 2.2f, 0f), new Color(1f, 0.5f, 0.75f), 5f, 1.6f);
        CarnivalProps.Glow(tent, TentDoor + new Vector3(1.2f, 2.3f, 0f), WarmInside, 6f, 1.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Stool Seat", TentStool + new Vector3(0f, 0.55f, 0f), new Vector3(0.4f, 0.03f, 0.4f), Blue, tent, true, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Stool Leg", TentStool + new Vector3(0f, 0.27f, 0f), new Vector3(0.06f, 0.27f, 0.06f), Gold, tent, false, 0.6f);

        // The show's poster on a stand, facing the walkway
        Vector3 posterFoot = new Vector3(-5.8f, 0f, 15.0f);
        Shapes.Part(PrimitiveType.Cube, "Poster Stand Leg", posterFoot + new Vector3(0f, 0.6f, 0f), new Vector3(0.06f, 1.2f, 0.06f), Wood, tent, true, 0.3f);
        TentPoster = CarnivalProps.Sign(tent, posterFoot + new Vector3(0.05f, 1.75f, 0f), Vector3.right, new Vector2(1.1f, 1.2f), "", Yellow, Red, 0.1f);
        SchoolProps.Write(TentPoster, "BUBBLES'\nFUNNY SHOW", new Vector2(0f, 0.38f), 0.12f, Red);
        TentPosterWords = new GameObject("Poster Words").transform;
        TentPosterWords.SetParent(TentPoster, false);
        SchoolProps.Write(TentPosterWords, "Tonight at 7!\nJokes - Juggling\nBalloon animals", new Vector2(0f, -0.2f), 0.075f, new Color(0.2f, 0.2f, 0.5f));
        for (int side = -1; side <= 1; side += 2) // a big clown face drawn on it: two eyes and a red nose
            Shapes.Part(PrimitiveType.Sphere, "Poster Eye", new Vector3(side * 0.08f, 0.1f, -0.005f), new Vector3(0.05f, 0.05f, 0.01f), Color.black, TentPoster, false);
        Shapes.Part(PrimitiveType.Sphere, "Poster Nose", new Vector3(0f, 0.04f, -0.005f), new Vector3(0.07f, 0.07f, 0.01f), Red, TentPoster, false);
    }

    // ================= Mirror maze =================

    // A purple building full of mirrors. You go in on the west side, up the first corridor, back down the
    // middle one and out through the door on the east side. Arrow signs show the way, and coloured lights
    // and bulbs make the mirrors sparkle.
    static void BuildMirrorMaze()
    {
        Transform maze = new GameObject("Mirror Maze").transform;
        maze.localPosition = MazeCentre;
        Color outside = new Color(0.4f, 0.18f, 0.6f);
        float h = MazeHalf;

        // The floor (black and white squares) and the roof
        for (int i = 0; i < 6; i++)
            for (int j = 0; j < 6; j++)
                Shapes.Part(PrimitiveType.Cube, "Maze Floor Tile", new Vector3(-h + 0.5f + i, 0.01f, -h + 0.5f + j), new Vector3(1f, 0.02f, 1f), (i + j) % 2 == 0 ? Color.black : Color.white, maze, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Maze Roof", new Vector3(0f, MazeHeight + 0.05f, 0f), new Vector3(h * 2f + 0.3f, 0.1f, h * 2f + 0.3f), outside * 0.7f, maze, false, 0.2f);

        // The outside walls: a doorway in the west (in) and the east (out)
        MazeWall(maze, new Vector3(-h, 0f, -h), new Vector3(-h, 0f, -0.7f), outside);
        MazeWall(maze, new Vector3(-h, 0f, 0.7f), new Vector3(-h, 0f, h), outside);
        MazeWall(maze, new Vector3(h, 0f, -h), new Vector3(h, 0f, 0.7f), outside);
        MazeWall(maze, new Vector3(h, 0f, 2.1f), new Vector3(h, 0f, h), outside);
        MazeWall(maze, new Vector3(-h, 0f, -h), new Vector3(h, 0f, -h), outside);
        MazeWall(maze, new Vector3(-h, 0f, h), new Vector3(h, 0f, h), outside);
        Shapes.Part(PrimitiveType.Cube, "Maze Wall", new Vector3(-h, MazeHeight - 0.3f, 0f), new Vector3(0.12f, 0.6f, 1.4f), outside, maze, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Maze Wall", new Vector3(h, MazeHeight - 0.3f, 1.4f), new Vector3(0.12f, 0.6f, 1.4f), outside, maze, false, 0.3f);

        // The inside walls, covered in mirrors: up the first corridor, round, down the middle and out
        MazeWall(maze, new Vector3(-1f, 0f, -h), new Vector3(-1f, 0f, 1.5f), new Color(0.75f, 0.8f, 0.85f));
        MazeWall(maze, new Vector3(1f, 0f, -1.5f), new Vector3(1f, 0f, h), new Color(0.75f, 0.8f, 0.85f));
        float[] mirrorZ = { -2.2f, -1.2f, -0.2f, 0.8f };
        foreach (float z in mirrorZ)
        {
            MazeMirror(maze, new Vector3(-1.07f, 0f, z), Vector3.left);
            MazeMirror(maze, new Vector3(-0.93f, 0f, z), Vector3.right);
            MazeMirror(maze, new Vector3(0.93f, 0f, z + 1.3f), Vector3.left);
            MazeMirror(maze, new Vector3(1.07f, 0f, z + 1.3f), Vector3.right);
        }

        // The arrow signs that show the way (a puzzle can turn them)
        // (they hang above the mirrors; the arrow points left or right as you look at the sign)
        MazeArrowSign(maze, new Vector3(-1.08f, SignHeight, -0.2f), Vector3.left, ArrowLeft);    // facing you as you come in: go left (north)
        MazeArrowSign(maze, new Vector3(0.92f, SignHeight, 1.8f), Vector3.left, ArrowRight);     // top of the middle corridor: go right (south)
        MazeArrowSign(maze, new Vector3(0f, SignHeight, -h + 0.08f), Vector3.forward, ArrowLeft); // bottom of the middle: go left (east)
        MazeArrowSign(maze, new Vector3(h - 0.08f, SignHeight, -1.0f), Vector3.left, ArrowLeft); // last corridor: go left (north) to the exit

        // Coloured lights in each corridor, and bulbs along the top of the walls
        CarnivalProps.Glow(maze, new Vector3(-2f, 2.4f, 0f), new Color(0.8f, 0.4f, 1f), 5f, 1.5f);
        CarnivalProps.Glow(maze, new Vector3(0f, 2.4f, 0.5f), new Color(0.4f, 0.7f, 1f), 5f, 1.5f);
        CarnivalProps.Glow(maze, new Vector3(2f, 2.4f, -0.5f), new Color(1f, 0.5f, 0.8f), 5f, 1.5f);
        for (int i = 0; i < 10; i++)
        {
            CarnivalProps.Bulb(maze, new Vector3(-h + 0.3f + i * 0.6f, MazeHeight - 0.15f, -h + 0.12f), CarnivalProps.FairColors[i % 6], 0.08f);
            CarnivalProps.Bulb(maze, new Vector3(-h + 0.3f + i * 0.6f, MazeHeight - 0.15f, h - 0.12f), CarnivalProps.FairColors[(i + 3) % 6], 0.08f);
        }

        // The big sign over the way in, with bulbs round it
        CarnivalProps.Sign(maze, new Vector3(-h - 0.1f, MazeHeight + 0.45f, 0f), Vector3.left, new Vector2(3.2f, 0.7f), "MIRROR MAZE", Yellow, new Color(0.4f, 0.1f, 0.55f), 0.38f);
        for (int i = 0; i < 14; i++)
            CarnivalProps.Bulb(maze, new Vector3(-h - 0.16f, MazeHeight + 0.85f, -1.6f + i * 0.246f), i % 2 == 0 ? Yellow : Color.white, 0.09f);
        CarnivalProps.Sign(maze, new Vector3(h + 0.08f, 2.72f, 1.4f), Vector3.right, new Vector2(0.8f, 0.3f), "EXIT", Color.white, Red, 0.16f);
        CarnivalProps.Glow(maze, new Vector3(-h - 1.5f, 2.6f, 0f), WarmInside, 6f, 1.1f);
    }

    // One straight maze wall from a to b (in the maze's space), with an invisible wall in it
    static void MazeWall(Transform maze, Vector3 a, Vector3 b, Color color)
    {
        Vector3 along = b - a;
        bool alongX = Mathf.Abs(along.x) > Mathf.Abs(along.z);
        Vector3 size = alongX ? new Vector3(along.magnitude, MazeHeight, 0.12f) : new Vector3(0.12f, MazeHeight, along.magnitude);
        Shapes.Part(PrimitiveType.Cube, "Maze Wall", (a + b) / 2f + Vector3.up * MazeHeight / 2f, size, color, maze, true, 0.3f);
    }

    // A tall, shiny mirror on a maze wall, facing "outward", with a gold frame
    static void MazeMirror(Transform maze, Vector3 foot, Vector3 outward)
    {
        Transform surface = SchoolProps.OnSurface(maze, "Mirror", foot + Vector3.up * 1.3f, outward);
        Shapes.Part(PrimitiveType.Cube, "Mirror Gilt", new Vector3(0f, 0f, 0.004f), new Vector3(0.84f, 2.2f, 0.01f), Gold, surface, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Mirror Glass", new Vector3(0f, 0f, -0.002f), new Vector3(0.76f, 2.1f, 0.01f), new Color(0.82f, 0.88f, 0.95f), surface, false, 1f);
    }

    // The arrow signs hang this high, above the mirrors. An arrow turned by 0 degrees points to the right of
    // someone reading the sign, and by 180 to their left.
    const float SignHeight = 2.62f;
    public const float ArrowRight = 0f, ArrowLeft = 180f;

    // An arrow sign on a maze wall, facing "outward"; arrowAngle = ArrowLeft or ArrowRight
    static void MazeArrowSign(Transform maze, Vector3 position, Vector3 outward, float arrowAngle)
    {
        Transform sign = CarnivalProps.Sign(maze, position, outward, new Vector2(0.6f, 0.45f), "", Yellow, Color.black, 0.1f);
        SchoolProps.Write(sign, "THIS WAY", new Vector2(0f, 0.15f), 0.07f, Red);
        Transform arrow = new GameObject("Arrow").transform;
        arrow.SetParent(sign, false);
        arrow.localPosition = new Vector3(0f, -0.06f, 0f);
        arrow.localRotation = Quaternion.Euler(0f, 0f, arrowAngle);
        SchoolProps.Line(arrow, new Vector2(-0.16f, 0f), new Vector2(0.14f, 0f), 0.04f, Red);
        SchoolProps.Line(arrow, new Vector2(0.16f, 0f), new Vector2(0.06f, 0.08f), 0.04f, Red);
        SchoolProps.Line(arrow, new Vector2(0.16f, 0f), new Vector2(0.06f, -0.08f), 0.04f, Red);
        mazeSigns.Add(new MazeSign { sign = sign, arrow = arrow });
    }

    // ================= Petting zoo =================

    // A wooden pen with three friendly goats, a little shelter with a straw roof, hay bales, a water trough,
    // a gate on the west side (shut) and a sign asking everyone to close it
    static void BuildPettingZoo()
    {
        Transform zoo = new GameObject("Petting Zoo").transform;
        Vector3 sw = PenCorner;
        Vector3 se = sw + new Vector3(PenWidth, 0f, 0f), nw = sw + new Vector3(0f, 0f, PenDepth), ne = nw + new Vector3(PenWidth, 0f, 0f);
        PenFence(zoo, sw, se);
        PenFence(zoo, se, ne);
        PenFence(zoo, nw, ne);
        PenFence(zoo, sw, new Vector3(sw.x, 0f, PenGateSouthZ));
        PenFence(zoo, new Vector3(sw.x, 0f, PenGateSouthZ + PenGateWidth), nw);

        // The gate: wooden rails on a hinge at its south end, shut
        PenGate = new GameObject("Pen Gate").transform;
        PenGate.SetParent(zoo, false);
        PenGate.localPosition = new Vector3(sw.x, 0f, PenGateSouthZ);
        for (int r = 0; r < 3; r++)
            Shapes.Part(PrimitiveType.Cube, "Gate Rail", new Vector3(0f, 0.3f + r * 0.3f, PenGateWidth / 2f), new Vector3(0.05f, 0.08f, PenGateWidth), Wood * 1.1f, PenGate, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Gate Rail", new Vector3(0f, 0.6f, PenGateWidth / 2f), new Vector3(0.05f, 0.08f, PenGateWidth * 1.25f), Wood * 1.1f, new Vector3(52f, 0f, 0f), PenGate, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Gate Latch Metal", PenGateLatchOnGate, new Vector3(0.03f, 0.04f, 0.12f), new Color(0.3f, 0.3f, 0.32f), PenGate, false, 0.7f);
        penGateBlocker = Shapes.Part(PrimitiveType.Cube, "Blocker", new Vector3(sw.x, 0.8f, PenGateSouthZ + PenGateWidth / 2f), new Vector3(0.15f, 1.6f, PenGateWidth), Color.clear, zoo, true);
        penGateBlocker.GetComponent<Renderer>().enabled = false;

        // A little shelter with a straw roof in the far corner, hay bales and a water trough
        Vector3 shelter = ne + new Vector3(-1.1f, 0f, -0.9f);
        foreach (Vector3 corner in new[] { new Vector3(-0.8f, 0f, -0.6f), new Vector3(0.8f, 0f, -0.6f), new Vector3(-0.8f, 0f, 0.6f), new Vector3(0.8f, 0f, 0.6f) })
            Shapes.Part(PrimitiveType.Cube, "Shelter Post", shelter + corner + new Vector3(0f, 0.8f, 0f), new Vector3(0.1f, 1.6f, 0.1f), Wood, zoo, true, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Straw Thatch", shelter + new Vector3(0f, 1.75f, 0f), new Vector3(2f, 0.15f, 1.6f), Straw, new Vector3(-8f, 0f, 0f), zoo, false, 0.1f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Hay Bale", shelter + new Vector3(-0.4f + i * 0.8f, 0.2f, 0.2f), new Vector3(0.7f, 0.4f, 0.45f), Straw, zoo, true, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Water Trough", sw + new Vector3(3.6f, 0.2f, 0.6f), new Vector3(1.2f, 0.4f, 0.4f), Wood, zoo, true, 0.2f);
        GameObject water = Shapes.Part(PrimitiveType.Cube, "Water", sw + new Vector3(3.6f, 0.38f, 0.6f), new Vector3(1.1f, 0.02f, 0.3f), new Color(0.35f, 0.55f, 0.75f), zoo, false, 0.95f);
        Shapes.SeeThrough(water, 0.7f);
        for (int i = 0; i < 10; i++) // straw scattered on the ground
            Shapes.Part(PrimitiveType.Cube, "Straw Bits", sw + new Vector3(0.6f + (i * 1.7f) % 4.2f, 0.01f, 0.5f + (i * 1.3f) % 3.4f), new Vector3(0.4f, 0.01f, 0.3f), Straw * 0.9f, new Vector3(0f, i * 37f, 0f), zoo, false, 0.05f);

        // The goats: Pepper (white), Ginger (brown) and Coco (cream)
        goats.Add(CarnivalProps.Goat(zoo, sw + new Vector3(1.6f, 0f, 2.6f), 120f, new Color(0.95f, 0.94f, 0.9f)));
        goats.Add(CarnivalProps.Goat(zoo, sw + new Vector3(2.9f, 0f, 1.5f), 200f, new Color(0.62f, 0.4f, 0.22f)));
        goats.Add(CarnivalProps.Goat(zoo, sw + new Vector3(3.4f, 0f, 3.1f), 300f, new Color(0.9f, 0.82f, 0.62f)));

        // The sign by the gate, and a lantern
        CarnivalProps.SignOnPost(zoo, new Vector3(sw.x - 0.3f, 0f, PenGateSouthZ - 0.6f), Vector3.left, 1.2f, new Vector2(1.1f, 0.55f), "PETTING ZOO\nPlease close\nthe gate!", Cream, new Color(0.2f, 0.4f, 0.15f), 0.08f);
        CarnivalProps.LampPost(zoo, sw + new Vector3(-0.5f, 0f, PenDepth + 0.3f), true);
    }

    // One side of the pen's wooden fence from a to b, with an invisible wall
    static void PenFence(Transform parent, Vector3 a, Vector3 b)
    {
        Vector3 along = b - a;
        float yaw = Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg;
        for (int r = 0; r < 3; r++)
            Shapes.Part(PrimitiveType.Cube, "Pen Fence Rail", (a + b) / 2f + Vector3.up * (0.3f + r * 0.3f), new Vector3(0.05f, 0.08f, along.magnitude), Wood, new Vector3(0f, yaw, 0f), parent, false, 0.2f);
        for (float d = 0f; d <= along.magnitude + 0.01f; d += 1f)
            Shapes.Part(PrimitiveType.Cube, "Pen Fence Post", a + along.normalized * d + Vector3.up * 0.55f, new Vector3(0.1f, 1.1f, 0.1f), Wood * 0.85f, parent, false, 0.2f);
        Blocker(parent, (a + b) / 2f + Vector3.up * 0.8f, new Vector3(0.15f, 1.6f, along.magnitude), yaw);
    }

    // Open the petting zoo's gate by this many degrees (0 = shut)
    public static void OpenPenGate(float degrees)
    {
        PenGate.localRotation = Quaternion.Euler(0f, degrees, 0f);
        penGateBlocker.SetActive(degrees < 1f);
    }
}
