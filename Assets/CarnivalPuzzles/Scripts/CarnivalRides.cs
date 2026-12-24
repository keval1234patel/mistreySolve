using UnityEngine;

// The rides of the carnival (part of CarnivalBuilder):
//   the giant Ferris wheel at the north end, covered in chasing bulbs, with twelve coloured gondolas,
//   the carousel with its striped roof and galloping painted horses, and the ride's control box,
//   and the "test your strength" tower: hit the pad with the big hammer and try to ring the bell!
// CarnivalMotion turns the wheel and the carousel.
public static partial class CarnivalBuilder
{
    // ---------- Ferris wheel ----------
    static readonly Vector3 WheelCentre = new Vector3(0f, 7.7f, 20.8f);
    const float WheelRadius = 6f;
    const int Gondolas = 12;
    const float RimHalfDepth = 0.45f;              // the wheel has two rims, one in front of the other

    // ---------- Carousel ----------
    public static readonly Vector3 CarouselCentre = new Vector3(-8.5f, 0f, 8.5f);
    const float CarouselRadius = 3.4f;
    const int CarouselHorses = 8;

    // The carousel's control box (beside the walkway), and the spot in front of its lever
    public static readonly Vector3 ControlBoxSpot = new Vector3(-4.35f, 0f, 6.0f);
    public static readonly Vector3 InFrontOfControlBox = new Vector3(-3.85f, 0f, 6.0f);

    // ---------- Test-your-strength tower ----------
    public static readonly Vector3 StrikerSpot = new Vector3(3.8f, 0f, -4.6f);   // the middle of its base
    const float StrikerTop = 5.2f;

    // Things a puzzle can change
    public static Transform CarouselLever { get; private set; }   // the control box's lever (up = running)
    public static Transform StrikerPuck { get; private set; }     // the red puck that shoots up the tower

    static readonly Color Steel = new Color(0.7f, 0.72f, 0.76f);
    static readonly Color Gold = new Color(0.95f, 0.75f, 0.25f);

    // ================= Ferris wheel =================

    // The giant wheel: two white rims joined by spokes, a red hub with a glowing star, bulbs all over,
    // twelve gondolas hanging from the rim, the steel legs that hold it up, and the boarding platform
    static void BuildFerrisWheel()
    {
        Transform ride = new GameObject("Ferris Wheel Ride").transform;

        // The legs: two steel A-frames from the ground up to the axle
        for (int side = -1; side <= 1; side += 2)
            for (int frontBack = -1; frontBack <= 1; frontBack += 2)
            {
                Vector3 foot = new Vector3(side * 3.6f, 0f, WheelCentre.z + frontBack * 1.3f);
                Vector3 axle = new Vector3(0f, WheelCentre.y, WheelCentre.z + frontBack * 0.7f);
                CarnivalProps.Piece(ride, "Wheel Leg Steel", foot, axle, 0.22f, Steel, 0.5f);
            }
        Shapes.Part(PrimitiveType.Cylinder, "Wheel Axle Steel", WheelCentre, new Vector3(0.35f, 0.8f, 0.35f), Steel, new Vector3(90f, 0f, 0f), ride, false, 0.6f);
        Blocker(ride, new Vector3(0f, 1.5f, WheelCentre.z), new Vector3(8.4f, 3f, 3.4f));

        // The turning wheel
        Transform wheel = new GameObject("Ferris Wheel").transform;
        wheel.SetParent(ride, false);
        wheel.localPosition = WheelCentre;
        Motion.wheel = wheel;
        const int RimPieces = 36;
        for (int f = -1; f <= 1; f += 2)
        {
            float z = f * RimHalfDepth;
            for (int i = 0; i < RimPieces; i++)
            {
                float a1 = i * Mathf.PI * 2f / RimPieces, a2 = (i + 1) * Mathf.PI * 2f / RimPieces;
                CarnivalProps.Piece(wheel, "Wheel Rim", new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * WheelRadius + Vector3.forward * z,
                    new Vector3(Mathf.Cos(a2), Mathf.Sin(a2), 0f) * WheelRadius + Vector3.forward * z, 0.14f, Color.white, 0.5f);
                CarnivalProps.Piece(wheel, "Wheel Rim", new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * 2.4f + Vector3.forward * z,
                    new Vector3(Mathf.Cos(a2), Mathf.Sin(a2), 0f) * 2.4f + Vector3.forward * z, 0.08f, Color.white, 0.5f);
            }
            for (int i = 0; i < Gondolas; i++)
            {
                float a = i * Mathf.PI * 2f / Gondolas;
                Vector3 end = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * WheelRadius;
                CarnivalProps.Piece(wheel, "Wheel Spoke", Vector3.forward * z, end + Vector3.forward * z, 0.09f, Color.white, 0.5f);
            }
        }

        // Bulbs: all round the front rim, along every front spoke, and round the inner ring
        for (int i = 0; i < 48; i++)
        {
            float a = i * Mathf.PI * 2f / 48;
            CarnivalProps.Bulb(wheel, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * WheelRadius + Vector3.back * (RimHalfDepth + 0.1f), CarnivalProps.FairColors[i % 6], 0.16f);
        }
        for (int i = 0; i < Gondolas; i++)
        {
            float a = i * Mathf.PI * 2f / Gondolas;
            for (int b = 1; b <= 4; b++)
                CarnivalProps.Bulb(wheel, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (WheelRadius * b / 5f) + Vector3.back * (RimHalfDepth + 0.08f), b % 2 == 0 ? Gold : Color.white, 0.13f);
        }

        // The hub: a red drum with a glowing yellow star in the middle
        Shapes.Part(PrimitiveType.Cylinder, "Wheel Hub", Vector3.zero, new Vector3(1.3f, 0.55f, 1.3f), Red, new Vector3(90f, 0f, 0f), wheel, false, 0.5f);
        for (int i = 0; i < 5; i++)
        {
            GameObject point = Shapes.Part(PrimitiveType.Cube, "Hub Star", new Vector3(0f, 0f, -0.57f), new Vector3(0.18f, 0.9f, 0.02f), Yellow, new Vector3(0f, 0f, i * 36f), wheel, false, 0.5f);
            Shapes.Glow(point, Yellow * 0.8f);
        }

        // The gondolas: open cabins with a seat, a roof and a lamp, hanging from the rim (they stay upright as it turns)
        for (int i = 0; i < Gondolas; i++)
        {
            float a = i * Mathf.PI * 2f / Gondolas;
            Transform pivot = new GameObject("Gondola Pivot").transform;
            pivot.SetParent(wheel, false);
            pivot.localPosition = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * WheelRadius;
            Motion.gondolas.Add(pivot);
            Color paint = CarnivalProps.FairColors[i % CarnivalProps.FairColors.Length];
            Shapes.Part(PrimitiveType.Cube, "Gondola Hanger", new Vector3(0f, -0.25f, 0f), new Vector3(0.06f, 0.5f, 0.06f), Steel, pivot, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Gondola Roof", new Vector3(0f, -0.5f, 0f), new Vector3(1.3f, 0.08f, 1.0f), paint, pivot, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Gondola Floor", new Vector3(0f, -1.3f, 0f), new Vector3(1.2f, 0.08f, 0.9f), paint, pivot, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Gondola Front", new Vector3(0f, -1.1f, -0.42f), new Vector3(1.2f, 0.4f, 0.05f), paint, pivot, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Gondola Front", new Vector3(0f, -1.1f, 0.42f), new Vector3(1.2f, 0.4f, 0.05f), paint, pivot, false, 0.5f);
            for (int side = -1; side <= 1; side += 2)
                Shapes.Part(PrimitiveType.Cube, "Gondola Rod", new Vector3(side * 0.58f, -0.9f, 0f), new Vector3(0.04f, 0.8f, 0.04f), Steel, pivot, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Gondola Seat Cushion", new Vector3(0f, -1.1f, 0.25f), new Vector3(1.0f, 0.1f, 0.3f), Color.white, pivot, false, 0.2f);
            CarnivalProps.Bulb(pivot, new Vector3(0f, -0.43f, 0f), Yellow, 0.12f);
        }

        // The boarding platform and the ride's sign, and the coloured light that bathes the wheel
        Shapes.Part(PrimitiveType.Cube, "Wheel Platform", new Vector3(0f, 0.12f, 18.4f), new Vector3(4.6f, 0.24f, 1.6f), new Color(0.55f, 0.4f, 0.3f), ride, true, 0.2f);
        CarnivalProps.SignOnPost(ride, new Vector3(-3f, 0f, 17.3f), Vector3.back, 1.7f, new Vector2(1.7f, 0.5f), "FERRIS WHEEL", Purple, Yellow, 0.2f);
        CarnivalProps.Glow(ride, WheelCentre + new Vector3(0f, 0f, -3f), new Color(1f, 0.45f, 0.8f), 16f, 1.6f);
        CarnivalProps.Glow(ride, new Vector3(0f, 2f, 17f), new Color(1f, 0.8f, 0.55f), 8f, 1f);
    }

    // ================= Carousel =================

    // The carousel: a round painted platform with galloping horses on golden rods, a mirrored centre,
    // a red-and-white striped roof with a scalloped edge full of bulbs, and a fence round it
    static void BuildCarousel()
    {
        Transform ride = new GameObject("Carousel Ride").transform;
        Vector3 c = CarouselCentre;
        Shapes.Part(PrimitiveType.Cylinder, "Carousel Base", c + new Vector3(0f, 0.15f, 0f), new Vector3(CarouselRadius * 2f, 0.15f, CarouselRadius * 2f), new Color(0.5f, 0.15f, 0.2f), ride, false, 0.3f);
        Blocker(ride, c + new Vector3(0f, 1f, 0f), new Vector3(CarouselRadius * 2f + 0.7f, 2f, CarouselRadius * 2f + 0.7f));

        // A little golden fence round the ride
        for (int i = 0; i < 24; i++)
        {
            float a1 = i * Mathf.PI * 2f / 24, a2 = (i + 1) * Mathf.PI * 2f / 24;
            float r = CarouselRadius + 0.3f;
            CarnivalProps.Piece(ride, "Carousel Fence Rail", c + new Vector3(Mathf.Cos(a1) * r, 0.7f, Mathf.Sin(a1) * r), c + new Vector3(Mathf.Cos(a2) * r, 0.7f, Mathf.Sin(a2) * r), 0.05f, Gold, 0.8f);
            Shapes.Part(PrimitiveType.Cylinder, "Carousel Fence Post", c + new Vector3(Mathf.Cos(a1) * r, 0.35f, Mathf.Sin(a1) * r), new Vector3(0.05f, 0.35f, 0.05f), Gold, ride, false, 0.8f);
        }

        // The turning part
        Transform turning = new GameObject("Carousel").transform;
        turning.SetParent(ride, false);
        turning.localPosition = c + new Vector3(0f, 0.3f, 0f);
        Motion.carousel = turning;
        Shapes.Part(PrimitiveType.Cylinder, "Carousel Floor Deck", new Vector3(0f, 0.01f, 0f), new Vector3(CarouselRadius * 2f - 0.2f, 0.02f, CarouselRadius * 2f - 0.2f), new Color(0.7f, 0.5f, 0.3f), turning, false, 0.3f);

        // The middle: a column covered with mirrors and painted panels, with bulbs round it
        Shapes.Part(PrimitiveType.Cylinder, "Carousel Column", new Vector3(0f, 1.45f, 0f), new Vector3(1.4f, 1.45f, 1.4f), new Color(0.95f, 0.85f, 0.55f), turning, false, 0.5f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * 45f;
            Vector3 spot = Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 1.5f, 0.71f);
            Shapes.Part(PrimitiveType.Cube, i % 2 == 0 ? "Carousel Mirror Glass" : "Carousel Painting", spot, new Vector3(0.45f, 1.5f, 0.03f),
                i % 2 == 0 ? new Color(0.8f, 0.85f, 0.9f) : CarnivalProps.FairColors[i % 6], new Vector3(0f, a, 0f), turning, false, i % 2 == 0 ? 1f : 0.4f);
            CarnivalProps.Bulb(turning, Quaternion.Euler(0f, a + 22.5f, 0f) * new Vector3(0f, 2.6f, 0.72f), Yellow, 0.1f);
        }

        // The roof: red and white stripes sloping down from a golden top, with a scalloped, bulb-covered edge
        const int RoofStripes = 16;
        for (int i = 0; i < RoofStripes; i++)
        {
            float a = (i + 0.5f) * 360f / RoofStripes;
            Vector3 middle = Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 3.5f, CarouselRadius * 0.5f);
            float width = 2f * Mathf.PI * CarouselRadius / RoofStripes * 1.08f;
            Shapes.Part(PrimitiveType.Cube, "Carousel Canopy Stripe", middle, new Vector3(width, 0.06f, CarouselRadius + 0.3f), i % 2 == 0 ? Red : Color.white, new Vector3(17f, a, 0f), turning, false, 0.4f);
        }
        GameObject finial = Shapes.Part(PrimitiveType.Sphere, "Carousel Top", new Vector3(0f, 4.15f, 0f), Vector3.one * 0.5f, Gold, turning, false, 0.9f);
        Shapes.Glow(finial, Gold * 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Carousel Flag", new Vector3(0.25f, 4.8f, 0f), new Vector3(0.45f, 0.3f, 0.02f), Red, turning, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Carousel Flag Rod", new Vector3(0f, 4.6f, 0f), new Vector3(0.03f, 0.45f, 0.03f), Gold, turning, false, 0.8f);
        const int Scallops = 32;
        for (int i = 0; i < Scallops; i++)
        {
            float a = (i + 0.5f) * 360f / Scallops;
            Vector3 spot = Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 2.9f, CarouselRadius + 0.2f);
            Shapes.Part(PrimitiveType.Sphere, "Carousel Valance", spot, new Vector3(0.68f, 0.5f, 0.05f), i % 2 == 0 ? Yellow : Red, new Vector3(0f, a, 0f), turning, false, 0.4f);
            CarnivalProps.Bulb(turning, Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 3.03f, CarouselRadius + 0.24f), i % 2 == 0 ? Color.white : Yellow, 0.1f);
        }

        // The horses on their golden rods, galloping round
        Color[] coats = { Color.white, new Color(0.15f, 0.12f, 0.12f), new Color(1f, 0.7f, 0.85f), new Color(0.95f, 0.85f, 0.6f), new Color(0.6f, 0.78f, 1f), new Color(0.7f, 0.45f, 0.25f) };
        for (int i = 0; i < CarouselHorses; i++)
        {
            float a = i * 360f / CarouselHorses;
            Vector3 spot = Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, CarouselRadius - 0.75f);
            Shapes.Part(PrimitiveType.Cylinder, "Carousel Rod", spot + new Vector3(0f, 1.45f, 0f), new Vector3(0.05f, 1.45f, 0.05f), Gold, turning, false, 0.9f);
            Transform horse = CarouselHorse(turning, spot + new Vector3(0f, 1.05f, 0f), a + 90f, coats[i % coats.Length], CarnivalProps.FairColors[i % 6]);
            Motion.horses.Add(horse);
        }

        // Warm light under the roof, so the horses and mirrors shine
        CarnivalProps.Glow(ride, c + new Vector3(0f, 2.5f, 0f), new Color(1f, 0.8f, 0.55f), 9f, 1.6f);
        CarnivalProps.Glow(ride, c + new Vector3(3f, 2.2f, -3f), new Color(1f, 0.5f, 0.7f), 7f, 0.9f);

        BuildControlBox(ride);
    }

    // One painted carousel horse, galloping (front legs up), with a saddle, a mane and a tail.
    // It faces along "yaw" (the way the carousel turns).
    static Transform CarouselHorse(Transform parent, Vector3 position, float yaw, Color coat, Color saddle)
    {
        Transform horse = new GameObject("Carousel Horse").transform;
        horse.SetParent(parent, false);
        horse.localPosition = position;
        horse.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color mane = coat.grayscale > 0.5f ? new Color(0.9f, 0.6f, 0.2f) : new Color(0.95f, 0.95f, 0.9f);
        Shapes.Part(PrimitiveType.Capsule, "Horse Body", Vector3.zero, new Vector3(0.32f, 0.42f, 0.3f), coat, new Vector3(90f, 0f, 0f), horse, false, 0.7f);
        Shapes.Part(PrimitiveType.Capsule, "Horse Neck", new Vector3(0f, 0.22f, 0.32f), new Vector3(0.16f, 0.22f, 0.18f), coat, new Vector3(30f, 0f, 0f), horse, false, 0.7f);
        Shapes.Part(PrimitiveType.Capsule, "Horse Head", new Vector3(0f, 0.42f, 0.46f), new Vector3(0.14f, 0.17f, 0.14f), coat, new Vector3(110f, 0f, 0f), horse, false, 0.7f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Horse Eye", new Vector3(side * 0.06f, 0.47f, 0.5f), Vector3.one * 0.03f, new Color(0.05f, 0.05f, 0.05f), horse, false, 0.9f);
            Shapes.Part(PrimitiveType.Capsule, "Horse Ear", new Vector3(side * 0.04f, 0.56f, 0.42f), new Vector3(0.035f, 0.05f, 0.035f), coat, horse, false, 0.7f);
            // Front legs bent up in a gallop, back legs reaching back
            Shapes.Part(PrimitiveType.Capsule, "Horse Leg", new Vector3(side * 0.09f, -0.12f, 0.34f), new Vector3(0.07f, 0.17f, 0.07f), coat, new Vector3(-70f, 0f, 0f), horse, false, 0.7f);
            Shapes.Part(PrimitiveType.Capsule, "Horse Leg", new Vector3(side * 0.09f, -0.25f, -0.34f), new Vector3(0.07f, 0.2f, 0.07f), coat, new Vector3(40f, 0f, 0f), horse, false, 0.7f);
            Shapes.Part(PrimitiveType.Sphere, "Horse Hoof", new Vector3(side * 0.09f, -0.08f, 0.5f), Vector3.one * 0.07f, Gold, horse, false, 0.9f);
        }
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Horse Mane", new Vector3(0f, 0.18f + i * 0.08f, 0.22f + i * 0.06f), new Vector3(0.06f, 0.1f, 0.08f), mane, horse, false, 0.4f);
        Shapes.Part(PrimitiveType.Capsule, "Horse Tail", new Vector3(0f, 0.0f, -0.45f), new Vector3(0.07f, 0.18f, 0.07f), mane, new Vector3(-30f, 0f, 0f), horse, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Horse Saddle", new Vector3(0f, 0.15f, -0.02f), new Vector3(0.34f, 0.05f, 0.3f), saddle, horse, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Horse Saddle Gold", new Vector3(0f, 0.08f, -0.02f), new Vector3(0.36f, 0.12f, 0.03f), Gold, horse, false, 0.9f);
        return horse;
    }

    // The ride's control box beside the walkway: a green metal cabinet with a GO and a STOP button,
    // a big lever (up = running, down = stopped), a STAFF ONLY sign and Mr. Singh's stool
    static void BuildControlBox(Transform parent)
    {
        Transform box = new GameObject("Carousel Control Box").transform;
        box.SetParent(parent, false);
        box.localPosition = ControlBoxSpot;
        Color green = new Color(0.2f, 0.42f, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Control Box Metal", new Vector3(0f, 0.5f, 0f), new Vector3(0.45f, 1.0f, 0.6f), green, box, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Control Panel Metal", new Vector3(0.05f, 1.03f, 0f), new Vector3(0.5f, 0.06f, 0.65f), green * 0.8f, box, false, 0.5f);
        GameObject go = Shapes.Part(PrimitiveType.Cylinder, "Control Button", new Vector3(0.02f, 1.07f, 0.16f), new Vector3(0.09f, 0.02f, 0.09f), new Color(0.2f, 0.9f, 0.3f), box, false, 0.6f);
        Shapes.Glow(go, new Color(0.1f, 0.5f, 0.15f));
        GameObject stop = Shapes.Part(PrimitiveType.Cylinder, "Control Button", new Vector3(0.02f, 1.07f, -0.16f), new Vector3(0.11f, 0.025f, 0.11f), new Color(0.95f, 0.15f, 0.12f), box, false, 0.6f);
        Shapes.Glow(stop, new Color(0.5f, 0.05f, 0.05f));
        // The words under the buttons, readable by the operator standing on the walkway side (the top of the words points west)
        Transform labels = SchoolProps.FlatOn(box, "Button Words", new Vector3(0.18f, 1.063f, 0f), -90f);
        SchoolProps.Write(labels, "STOP          GO", Vector2.zero, 0.035f, Color.white);

        // The big lever on the side facing the walkway, standing up (the ride is running)
        CarouselLever = new GameObject("Control Lever").transform;
        CarouselLever.SetParent(box, false);
        CarouselLever.localPosition = new Vector3(0.24f, 0.75f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Lever Steel", new Vector3(0.02f, 0.18f, 0f), new Vector3(0.04f, 0.36f, 0.04f), Steel, CarouselLever, false, 0.8f);
        Shapes.Part(PrimitiveType.Sphere, "Lever Knob", new Vector3(0.02f, 0.38f, 0f), Vector3.one * 0.08f, new Color(0.9f, 0.1f, 0.1f), CarouselLever, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Lever Slot Metal", new Vector3(0.226f, 0.75f, 0f), new Vector3(0.01f, 0.06f, 0.2f), Color.black, box, false);

        // The sign on its front, and the operator's stool
        CarnivalProps.Sign(box, new Vector3(0.235f, 0.45f, 0f), Vector3.right, new Vector2(0.5f, 0.32f), "RIDE CONTROL\nSTAFF ONLY", Yellow, Color.black, 0.06f);
        Shapes.Part(PrimitiveType.Cylinder, "Stool Seat", new Vector3(0f, 0.6f, 0.75f), new Vector3(0.35f, 0.03f, 0.35f), Red, box, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Stool Leg Steel", new Vector3(0f, 0.3f, 0.75f), new Vector3(0.05f, 0.3f, 0.05f), Steel, box, false, 0.6f);
        CarnivalProps.SignOnPost(parent, ControlBoxSpot + new Vector3(0.2f, 0f, 1.6f), Vector3.right, 0.75f, new Vector2(1.3f, 0.45f), "CAROUSEL\n2 tickets", Red, Yellow, 0.14f);
    }

    // Put the carousel's lever down (the ride is stopped)
    public static void PullLeverDown()
    {
        CarouselLever.localRotation = Quaternion.Euler(0f, 0f, -75f);
    }

    // ================= Test your strength =================

    // The tall striped tower with a bell at the top: hit the pad with the hammer, and the red puck shoots up
    // the rail. Words up the side say how strong you are. Bulbs run up both edges.
    static void BuildStriker()
    {
        Transform striker = new GameObject("Strength Tester").transform;
        striker.localPosition = StrikerSpot;
        Shapes.Part(PrimitiveType.Cube, "Striker Plinth", new Vector3(0f, 0.2f, 0f), new Vector3(1f, 0.4f, 1f), Red, striker, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Striker Tower Board", new Vector3(0.1f, 0.4f + StrikerTop / 2f, 0f), new Vector3(0.15f, StrikerTop, 0.75f), Color.white, striker, true, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Striker Tower Edge", new Vector3(0.05f, 0.4f + StrikerTop / 2f, side * 0.39f), new Vector3(0.18f, StrikerTop, 0.06f), Red, striker, false, 0.4f);

        // The scale up the front, with words from "WEAK" at the bottom to "HERO!" at the top
        Transform scale = SchoolProps.OnSurface(striker, "Striker Scale", new Vector3(0.02f, 0f, 0f), Vector3.left);
        string[] words = { "WEAK", "OK", "GOOD", "STRONG", "HERO!" };
        for (int i = 0; i < words.Length; i++)
        {
            float y = 1.2f + i * 0.9f;
            SchoolProps.Write(scale, words[i], new Vector2(-0.1f, y), 0.13f, CarnivalProps.FairColors[(i * 2) % 6] * 0.9f);
            SchoolProps.Line(scale, new Vector2(-0.3f, y - 0.45f), new Vector2(0.3f, y - 0.45f), 0.025f, Color.black);
        }
        for (int i = 0; i < 18; i++)
            for (int side = -1; side <= 1; side += 2)
                CarnivalProps.Bulb(striker, new Vector3(-0.08f, 0.6f + i * StrikerTop / 18f, side * 0.39f), i % 2 == 0 ? Yellow : Color.white, 0.08f);

        // The rail and the red puck at the bottom of it, and the gold bell at the top
        Shapes.Part(PrimitiveType.Cylinder, "Striker Rail Steel", new Vector3(-0.08f, 0.4f + StrikerTop / 2f, -0.15f), new Vector3(0.03f, StrikerTop / 2f, 0.03f), Steel, striker, false, 0.8f);
        StrikerPuck = Shapes.Part(PrimitiveType.Cylinder, "Striker Puck", new Vector3(-0.08f, 0.55f, -0.15f), new Vector3(0.12f, 0.06f, 0.12f), Red, striker, false, 0.6f).transform;
        Shapes.Part(PrimitiveType.Sphere, "Striker Bell", new Vector3(-0.05f, 0.4f + StrikerTop + 0.15f, -0.15f), new Vector3(0.35f, 0.3f, 0.35f), Gold, striker, false, 0.95f);

        // The pad you hit, at the front, and the big wooden hammer leaning on the plinth
        Shapes.Part(PrimitiveType.Cube, "Striker Pad", new Vector3(-0.62f, 0.1f, -0.15f), new Vector3(0.35f, 0.2f, 0.35f), Yellow, striker, true, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Striker Target", new Vector3(-0.62f, 0.205f, -0.15f), new Vector3(0.22f, 0.006f, 0.22f), Red, striker, false, 0.5f);
        CarnivalProps.Piece(striker, "Hammer Handle", new Vector3(-0.55f, 0.02f, 0.45f), new Vector3(-0.52f, 1.0f, 0.3f), 0.05f, new Color(0.7f, 0.55f, 0.35f));
        Shapes.Part(PrimitiveType.Cylinder, "Hammer Head", new Vector3(-0.52f, 1.05f, 0.3f), new Vector3(0.18f, 0.16f, 0.18f), new Color(0.55f, 0.35f, 0.2f), new Vector3(90f, 0f, 0f), striker, false, 0.3f);

        // The sign at the top, and a warm light so it shows up in the dark
        CarnivalProps.Sign(striker, new Vector3(-0.1f, 0.4f + StrikerTop + 0.7f, 0f), Vector3.left, new Vector2(1.7f, 0.45f), "RING THE BELL!", Yellow, Red, 0.2f);
        CarnivalProps.Glow(striker, new Vector3(-1.4f, 3f, 0f), new Color(1f, 0.78f, 0.5f), 7f, 1.2f);
    }
}
