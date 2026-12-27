using System.Collections.Generic;
using UnityEngine;

// SpacePlaces builds everything inside the station hall (the other half of SpaceBuilder): the observation deck with
// its bench, telescope and model planets, the control desk, the mission table and its hologram, the galley, the
// greenhouse, the science lab, the airlock with the suits, helmets and the clock, the sleeping pods and Bolt's dock.
public static partial class SpaceBuilder
{
    // ---------- Colours ----------
    static readonly Color DeskGrey = new Color(0.35f, 0.38f, 0.44f);
    static readonly Color CounterWhite = new Color(0.92f, 0.93f, 0.95f);
    static readonly Color GrowPurple = new Color(0.75f, 0.3f, 1f);
    static readonly Color[] Blankets = { new Color(0.95f, 0.55f, 0.2f), new Color(0.35f, 0.6f, 0.9f), new Color(0.6f, 0.4f, 0.8f) };

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 ObservationBench = new Vector3(0f, 0f, 6.3f);       // the bench facing the window
    public const float BenchSeatY = 0.47f;
    public static readonly Vector3 TelescopeSpot = new Vector3(7.0f, 0f, 7.4f);
    public const float PlanetStandTopY = 0.6f;
    public static Vector3 PlanetStandSpot(int index) => new Vector3(-5.6f + index * 1.6f, 0f, 8.1f);  // planet stands 1 to 8 (0 to 7)
    public static readonly Vector3 ControlDeskTop = new Vector3(-10.5f, 0.9f, 7.9f);
    public static readonly Vector3 CaptainChair = new Vector3(-10.5f, 0f, 6.7f);
    public static readonly Vector3 MissionTableTop = new Vector3(0f, 0.85f, 0f);
    public const float GalleyFrontX = 12.9f, GalleyTopY = 0.95f;
    public static Vector3 GalleyTop(float z) => new Vector3(13.35f, GalleyTopY, z);   // a spot on Chef Marco's counter
    public static readonly Vector3 FreezerSpot = new Vector3(13.35f, 0f, 5.3f);       // its door faces west
    public static readonly Vector3 DiningTableTop = new Vector3(10.2f, 0.75f, -0.4f);
    public const float LabTopY = 0.9f;
    public static Vector3 LabTop(float x) => new Vector3(x, LabTopY, -8.3f);           // a spot on the lab bench
    public static readonly Vector3 MoonRockCaseSpot = new Vector3(-8.4f, LabTopY, -8.3f);
    public static readonly Vector3 AirlockDoor = new Vector3(0f, 1.3f, MinZ + 0.15f);
    public static readonly Vector3 ClockCentre = new Vector3(0f, 3.23f, MinZ + 0.17f); // above the AIRLOCK sign, below the pipes
    public static readonly float[] SuitPegX = { -4.7f, -3.7f, -2.7f };
    public const float SuitPegY = 2.0f;
    public static readonly float[] HelmetX = { 2.7f, 3.7f, 4.7f };
    public const float HelmetShelfY = 1.47f, HelmetShelfZ = -8.62f;
    public static readonly float[] PodX = { 7.45f, 9.95f, 12.45f };
    public static Vector3 PodMattress(int index) => new Vector3(PodX[index], 0.62f, -8.2f);  // the top of pod 1, 2 or 3's mattress
    public static readonly Vector3 RobotHome = new Vector3(4.6f, 0.15f, -5.4f);
    public static readonly Vector3 GogglesSpot = new Vector3(-13.25f, 0.62f, -1.6f);     // a free place between the lettuces
    public static readonly Vector3[] TomatoSpots = { new Vector3(-12.5f, 0f, -2.2f), new Vector3(-12.5f, 0f, 0f), new Vector3(-12.5f, 0f, 2.2f) };

    // ---------- Things a puzzle can change (filled in every time the station is built) ----------
    public static readonly List<Transform> Helmets = new List<Transform>();
    public static readonly List<Transform> TomatoPlants = new List<Transform>();
    public static readonly List<Transform> PlanetStands = new List<Transform>();
    public static Transform PlanetModels { get; private set; }    // the eight model planets on their stands
    public static Transform FoodTray { get; private set; }        // the tray of food pouches on Chef Marco's counter
    public static Transform MoonRock { get; private set; }        // the moon rock in its glass case
    public static Transform Robot { get; private set; }           // Bolt the robot
    public static TextMesh RobotFace { get; private set; }        // what Bolt's face screen shows
    public static TextMesh ControlScreen { get; private set; }    // the words on the control desk's big screen
    public static Transform ControlButtons { get; private set; }  // the coloured buttons on the control desk
    public static Transform Hologram { get; private set; }        // the spinning hologram of the Earth
    public static Transform IceCreams { get; private set; }       // the astronaut ice creams in the freezer
    static TextMesh clockText;

    // The planets of the model, in order from the Sun: name, size, colour, band colour, rings
    public struct PlanetInfo
    {
        public string name;
        public float size;
        public Color colour, band;
        public bool rings;
    }

    public static readonly PlanetInfo[] Planets =
    {
        new PlanetInfo { name = "Mercury", size = 0.14f, colour = new Color(0.6f, 0.58f, 0.55f), band = new Color(0.5f, 0.48f, 0.45f) },
        new PlanetInfo { name = "Venus", size = 0.2f, colour = new Color(0.95f, 0.8f, 0.5f), band = new Color(0.9f, 0.7f, 0.4f) },
        new PlanetInfo { name = "Earth", size = 0.21f, colour = new Color(0.2f, 0.45f, 0.9f), band = new Color(0.3f, 0.65f, 0.3f) },
        new PlanetInfo { name = "Mars", size = 0.17f, colour = new Color(0.85f, 0.35f, 0.2f), band = new Color(0.7f, 0.28f, 0.15f) },
        new PlanetInfo { name = "Jupiter", size = 0.42f, colour = new Color(0.9f, 0.7f, 0.5f), band = new Color(0.75f, 0.45f, 0.3f) },
        new PlanetInfo { name = "Saturn", size = 0.34f, colour = new Color(0.95f, 0.85f, 0.55f), band = new Color(0.85f, 0.7f, 0.45f), rings = true },
        new PlanetInfo { name = "Uranus", size = 0.27f, colour = new Color(0.6f, 0.88f, 0.9f), band = new Color(0.5f, 0.8f, 0.85f) },
        new PlanetInfo { name = "Neptune", size = 0.26f, colour = new Color(0.25f, 0.4f, 0.95f), band = new Color(0.2f, 0.3f, 0.8f) },
    };

    // Set the time on the big digital clock above the airlock, e.g. SetClock(7, 0) shows 7:00
    public static void SetClock(int hours, int minutes)
    {
        if (clockText != null) clockText.text = hours + ":" + minutes.ToString("00");
    }

    // ================= Observation deck =================

    // A bench facing the big window, a telescope on a tripod, and the row of eight numbered planet stands with the
    // model planets on them (with a little glowing Sun at the start of the row)
    static void BuildObservationDeck()
    {
        Transform deck = new GameObject("Observation Deck").transform;
        CarnivalProps.Bench(deck, ObservationBench, 0f);

        // The telescope: a tripod and a long white tube pointing up at the window
        Vector3 t = TelescopeSpot;
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Tripod Leg Steel", t + Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0.6f, 0.2f), new Vector3(0.03f, 0.62f, 0.03f), Steel, Quaternion.Euler(0f, i * 120f, 0f).eulerAngles + new Vector3(-18f, 0f, 0f), deck, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Telescope Tube", t + new Vector3(0f, 1.35f, 0.15f), new Vector3(0.16f, 0.5f, 0.16f), Color.white, new Vector3(60f, 0f, 0f), deck, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Telescope Lens", t + new Vector3(0f, 1.6f, 0.58f), new Vector3(0.17f, 0.02f, 0.17f), new Color(0.2f, 0.3f, 0.5f), new Vector3(60f, 0f, 0f), deck, false, 0.95f);

        // The planet stands, numbered 1 to 8, with the model Sun at the start
        GameObject sunModel = Shapes.Part(PrimitiveType.Sphere, "Model Sun", PlanetStandSpot(0) + new Vector3(-1.6f, PlanetStandTopY + 0.3f, 0f), Vector3.one * 0.6f, new Color(1f, 0.8f, 0.2f), deck, false, 0.5f);
        Shapes.Glow(sunModel, new Color(0.9f, 0.6f, 0.1f));
        Shapes.Part(PrimitiveType.Cylinder, "Stand Pole Steel", PlanetStandSpot(0) + new Vector3(-1.6f, PlanetStandTopY / 2f, 0f), new Vector3(0.06f, PlanetStandTopY / 2f, 0.06f), Steel, deck, false, 0.8f);
        PlanetModels = new GameObject("Model Planets").transform;
        PlanetModels.SetParent(deck, false);
        for (int i = 0; i < Planets.Length; i++)
        {
            Vector3 spot = PlanetStandSpot(i);
            Transform stand = new GameObject("Planet Stand " + (i + 1)).transform;
            stand.SetParent(deck, false);
            stand.localPosition = spot;
            Shapes.Part(PrimitiveType.Cylinder, "Stand Base Steel", new Vector3(0f, 0.02f, 0f), new Vector3(0.3f, 0.02f, 0.3f), Steel, stand, false, 0.8f);
            Shapes.Part(PrimitiveType.Cylinder, "Stand Pole Steel", new Vector3(0f, PlanetStandTopY / 2f, 0f), new Vector3(0.04f, PlanetStandTopY / 2f, 0.04f), Steel, stand, false, 0.8f);
            Shapes.Part(PrimitiveType.Cylinder, "Stand Cup Steel", new Vector3(0f, PlanetStandTopY, 0f), new Vector3(0.12f, 0.01f, 0.12f), Steel, stand, false, 0.8f);
            Transform plate = SchoolProps.OnSurface(stand, "Stand Number", new Vector3(0f, 0.3f, -0.045f), Vector3.back);
            Shapes.Part(PrimitiveType.Cube, "Number Plate", new Vector3(0f, 0f, -0.001f), new Vector3(0.1f, 0.1f, 0.004f), TrimBlue, plate, false, 0.4f);
            SchoolProps.Write(plate, (i + 1).ToString(), Vector2.zero, 0.07f, Color.white).transform.localPosition += new Vector3(0f, 0f, -0.003f);
            PlanetStands.Add(stand);
            SpaceProps.Planet(PlanetModels, spot + new Vector3(0f, PlanetStandTopY + Planets[i].size / 2f, 0f), Planets[i].size, Planets[i].colour, Planets[i].band, Planets[i].rings);
        }
    }

    // ================= Control desk =================

    // The control desk in the north-west corner: a long grey desk with glowing screens, rows of coloured buttons and a
    // big lever, and the commander's chair in front of it
    static void BuildControlDesk()
    {
        Transform desk = new GameObject("Control Desk").transform;
        Vector3 top = ControlDeskTop;
        Shapes.Part(PrimitiveType.Cube, "Desk Body", new Vector3(top.x, top.y / 2f, top.z + 0.15f), new Vector3(4.6f, top.y, 1.1f), DeskGrey, desk, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Desk Top", new Vector3(top.x, top.y + 0.02f, top.z + 0.15f), new Vector3(4.7f, 0.04f, 1.2f), DeskGrey * 0.8f, desk, false, 0.6f);

        // Three screens standing at the back of the desk; the middle one shows a message
        for (int s = -1; s <= 1; s++)
        {
            Vector3 c = new Vector3(top.x + s * 1.5f, top.y + 0.5f, top.z + 0.55f);
            Shapes.Part(PrimitiveType.Cube, "Screen Frame", c, new Vector3(1.3f, 0.75f, 0.06f), Black, new Vector3(-12f, 0f, 0f), desk, false, 0.6f);
            GameObject screen = Shapes.Part(PrimitiveType.Cube, "Screen Glow", c + new Vector3(0f, 0f, -0.035f), new Vector3(1.2f, 0.65f, 0.01f), s == 0 ? new Color(0.1f, 0.3f, 0.2f) : new Color(0.1f, 0.2f, 0.4f), new Vector3(-12f, 0f, 0f), desk, false, 0.9f);
            Shapes.Glow(screen, s == 0 ? new Color(0.05f, 0.25f, 0.12f) : new Color(0.05f, 0.12f, 0.3f));
        }
        Transform words = SchoolProps.OnSurface(desk, "Screen Words", new Vector3(top.x, top.y + 0.5f, top.z + 0.505f), Vector3.back);
        words.localRotation *= Quaternion.Euler(-12f, 0f, 0f);
        ControlScreen = SchoolProps.Write(words, "ALL SYSTEMS OK", Vector2.zero, 0.09f, new Color(0.4f, 1f, 0.5f));

        // Rows of coloured buttons (some blink, in SpaceMotion) and a big red lever
        ControlButtons = new GameObject("Control Buttons").transform;
        ControlButtons.SetParent(desk, false);
        Color[] colours = { new Color(1f, 0.25f, 0.2f), new Color(0.2f, 0.9f, 0.3f), new Color(1f, 0.85f, 0.2f), new Color(0.3f, 0.6f, 1f) };
        for (int row = 0; row < 2; row++)
            for (int i = 0; i < 12; i++)
            {
                GameObject button = Shapes.Part(PrimitiveType.Cylinder, "Control Button", new Vector3(top.x - 1.9f + i * 0.33f, top.y + 0.05f, top.z - 0.25f + row * 0.18f), new Vector3(0.08f, 0.015f, 0.08f), colours[(i + row) % colours.Length], ControlButtons, false, 0.7f);
                if ((i + row * 5) % 3 == 0) Motion.blinkingButtons.Add(button.GetComponent<Renderer>());
            }
        Shapes.Part(PrimitiveType.Cylinder, "Lever Steel", new Vector3(top.x + 2.0f, top.y + 0.2f, top.z), new Vector3(0.03f, 0.18f, 0.03f), Steel, new Vector3(-20f, 0f, 0f), desk, false, 0.8f);
        Shapes.Part(PrimitiveType.Sphere, "Lever Knob", new Vector3(top.x + 2.0f, top.y + 0.38f, top.z - 0.06f), Vector3.one * 0.07f, new Color(0.9f, 0.15f, 0.15f), desk, false, 0.7f);

        // The commander's chair, facing the desk
        Shapes.Part(PrimitiveType.Cylinder, "Chair Post Steel", CaptainChair + new Vector3(0f, 0.25f, 0f), new Vector3(0.08f, 0.25f, 0.08f), Steel, desk, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Chair Seat", CaptainChair + new Vector3(0f, 0.5f, 0f), new Vector3(0.55f, 0.08f, 0.5f), TrimBlue, desk, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Chair Back", CaptainChair + new Vector3(0f, 0.85f, -0.24f), new Vector3(0.55f, 0.65f, 0.08f), TrimBlue, desk, false, 0.4f);

        // The schedule board on the west wall, near the desk
        Transform board = SchoolProps.OnSurface(desk, "Schedule Board", new Vector3(MinX + 0.02f, 2.0f, 5.6f), Vector3.right);
        Shapes.Part(PrimitiveType.Cube, "Board Paint", new Vector3(0f, 0f, -0.005f), new Vector3(1.6f, 1.1f, 0.01f), new Color(0.12f, 0.18f, 0.3f), board, false, 0.3f);
        SchoolProps.Write(board, "STATION DAY", new Vector2(0f, 0.38f), 0.1f, new Color(1f, 0.85f, 0.3f)).transform.localPosition += new Vector3(0f, 0f, -0.012f);
        SchoolProps.Write(board, "7:00  Wake up\n8:00  Breakfast\n10:00  Science\n12:00  Lunch\n9:00 pm  Bedtime", new Vector2(0f, -0.1f), 0.075f, Color.white).transform.localPosition += new Vector3(0f, 0f, -0.012f);
    }

    // ================= Mission table =================

    // A round white table in the middle of the hall, with stools, and a see-through hologram of the Earth spinning
    // above it
    static void BuildMissionTable()
    {
        Transform table = new GameObject("Mission Table").transform;
        Vector3 top = MissionTableTop;
        Shapes.Part(PrimitiveType.Cylinder, "Table Top", top + new Vector3(0f, -0.03f, 0f), new Vector3(2f, 0.03f, 2f), CounterWhite, table, true, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Table Rim", top + new Vector3(0f, -0.03f, 0f), new Vector3(2.04f, 0.02f, 2.04f), TrimBlue, table, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Table Post Steel", new Vector3(top.x, top.y / 2f, top.z), new Vector3(0.25f, top.y / 2f, 0.25f), Steel, table, false, 0.8f);
        GameObject projector = Shapes.Part(PrimitiveType.Cylinder, "Hologram Projector", top + new Vector3(0f, 0.02f, 0f), new Vector3(0.3f, 0.02f, 0.3f), new Color(0.4f, 0.8f, 1f), table, false, 0.8f);
        Shapes.Glow(projector, new Color(0.2f, 0.5f, 0.7f));
        for (int i = 0; i < 4; i++)
        {
            Vector3 stool = top + Quaternion.Euler(0f, 45f + i * 90f, 0f) * new Vector3(0f, 0f, 1.5f);
            Shapes.Part(PrimitiveType.Cylinder, "Stool Seat", new Vector3(stool.x, 0.5f, stool.z), new Vector3(0.45f, 0.04f, 0.45f), TrimOrange, table, true, 0.4f);
            Shapes.Part(PrimitiveType.Cylinder, "Stool Post Steel", new Vector3(stool.x, 0.25f, stool.z), new Vector3(0.06f, 0.25f, 0.06f), Steel, table, false, 0.8f);
        }

        // The hologram: a see-through blue Earth with glowing green land, and a ring round it
        Hologram = new GameObject("Hologram").transform;
        Hologram.SetParent(table, false);
        Hologram.localPosition = top + new Vector3(0f, 0.6f, 0f);
        GameObject globe = Shapes.Part(PrimitiveType.Sphere, "Hologram Globe", Vector3.zero, Vector3.one * 0.7f, new Color(0.3f, 0.7f, 1f), Hologram, false, 0.9f);
        Shapes.SeeThrough(globe, 0.35f);
        Shapes.Glow(globe, new Color(0.15f, 0.45f, 0.7f));
        for (int i = 0; i < 4; i++)
        {
            // Each patch of land is turned to face outwards, so it lies flat on the globe like a continent
            Quaternion onGlobe = Quaternion.Euler(Rand(-40f, 40f), i * 90f, 0f);
            GameObject land = Shapes.Part(PrimitiveType.Sphere, "Hologram Land", onGlobe * Vector3.forward * 0.31f, new Vector3(0.22f, 0.16f, 0.08f), new Color(0.4f, 1f, 0.5f), onGlobe.eulerAngles, Hologram, false, 0.8f);
            Shapes.Glow(land, new Color(0.2f, 0.6f, 0.25f));
        }
        Motion.hologram = Hologram;
    }

    // ================= The galley =================

    // Chef Marco's kitchen along the east wall: a long white counter with the food machine, juice pouches, a tray of
    // food pouches and a bowl of space apples, a dining table with stools, and the tall freezer full of astronaut ice cream
    static void BuildGalley()
    {
        Transform g = new GameObject("Galley").transform;
        Shapes.Part(PrimitiveType.Cube, "Galley Counter", new Vector3(13.35f, GalleyTopY / 2f, 0f), new Vector3(0.9f, GalleyTopY, 7f), CounterWhite, g, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Counter Stripe", new Vector3(GalleyFrontX - 0.005f, 0.75f, 0f), new Vector3(0.01f, 0.08f, 7f), TrimOrange, g, false, 0.4f);
        CarnivalProps.Sign(g, new Vector3(MaxX - 0.02f, 3.0f, 0f), Vector3.left, new Vector2(1.8f, 0.4f), "GALLEY", TrimOrange, Color.white, 0.2f);

        // The food machine: a big box with a glowing screen, buttons and a slot
        Vector3 m = GalleyTop(2.6f);
        Shapes.Part(PrimitiveType.Cube, "Food Machine", m + new Vector3(0f, 0.45f, 0f), new Vector3(0.7f, 0.9f, 0.8f), Steel, g, false, 0.8f);
        GameObject screen = Shapes.Part(PrimitiveType.Cube, "Machine Screen", m + new Vector3(-0.355f, 0.65f, 0f), new Vector3(0.01f, 0.25f, 0.45f), new Color(0.3f, 0.75f, 0.95f), g, false, 0.9f);
        Shapes.Glow(screen, new Color(0.15f, 0.35f, 0.5f));
        Transform words = SchoolProps.OnSurface(g, "Machine Words", m + new Vector3(-0.362f, 0.65f, 0f), Vector3.left);
        SchoolProps.Write(words, "FOOD", Vector2.zero, 0.08f, Color.white);
        Shapes.Part(PrimitiveType.Cube, "Machine Slot", m + new Vector3(-0.355f, 0.25f, 0f), new Vector3(0.01f, 0.18f, 0.35f), Black, g, false, 0.5f);

        // Juice pouches, the tray of food pouches, and a bowl of space apples
        Color[] juices = { new Color(1f, 0.6f, 0.15f), new Color(0.6f, 0.2f, 0.7f), new Color(0.95f, 0.85f, 0.2f) };
        for (int i = 0; i < juices.Length; i++)
            SpaceProps.JuicePouch(g, GalleyTop(1.2f) + new Vector3(0f, 0f, -0.3f + i * 0.15f), juices[i]);
        FoodTray = new GameObject("Food Tray").transform;
        FoodTray.SetParent(g, false);
        Shapes.Part(PrimitiveType.Cube, "Tray Steel", GalleyTop(-0.6f) + new Vector3(0f, 0.01f, 0f), new Vector3(0.6f, 0.02f, 0.7f), Steel, FoodTray, false, 0.85f);
        string[] foods = { "PIZZA", "CURRY", "SOUP", "PUDDING" };
        Color[] labels = { new Color(0.9f, 0.3f, 0.2f), new Color(0.95f, 0.7f, 0.15f), new Color(0.3f, 0.65f, 0.3f), new Color(0.55f, 0.3f, 0.2f) };
        for (int i = 0; i < foods.Length; i++)
            SpaceProps.FoodPouch(FoodTray, GalleyTop(-0.85f + (i % 2) * 0.5f) + new Vector3((i / 2) * 0.2f - 0.1f, 0.02f, 0f), -90f, labels[i], foods[i]);
        Shapes.Part(PrimitiveType.Sphere, "Apple Bowl", GalleyTop(-2.4f) + new Vector3(0f, 0.04f, 0f), new Vector3(0.3f, 0.1f, 0.3f), TrimBlue, g, false, 0.6f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Space Apple", GalleyTop(-2.4f) + Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0f, 0.1f, 0.06f), Vector3.one * 0.08f, new Color(0.85f, 0.15f, 0.15f), g, false, 0.6f);

        // The dining table and its stools
        Vector3 t = DiningTableTop;
        Shapes.Part(PrimitiveType.Cube, "Dining Table Top", t + new Vector3(0f, -0.02f, 0f), new Vector3(0.9f, 0.04f, 1.6f), CounterWhite, g, true, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Table Post Steel", new Vector3(t.x, t.y / 2f, t.z), new Vector3(0.15f, t.y / 2f, 0.15f), Steel, g, false, 0.8f);
        foreach (Vector3 s in new[] { new Vector3(-0.75f, 0f, -0.4f), new Vector3(-0.75f, 0f, 0.4f), new Vector3(0.75f, 0f, -0.4f), new Vector3(0.75f, 0f, 0.4f) })
        {
            Shapes.Part(PrimitiveType.Cylinder, "Stool Seat", new Vector3(t.x + s.x, 0.48f, t.z + s.z), new Vector3(0.38f, 0.04f, 0.38f), TrimOrange, g, true, 0.4f);
            Shapes.Part(PrimitiveType.Cylinder, "Stool Post Steel", new Vector3(t.x + s.x, 0.24f, t.z + s.z), new Vector3(0.05f, 0.24f, 0.05f), Steel, g, false, 0.8f);
        }

        // The tall freezer, its glass door facing west, with ice-cream packets inside
        Vector3 f = FreezerSpot;
        Shapes.Part(PrimitiveType.Cube, "Freezer", f + new Vector3(0f, 1f, 0f), new Vector3(0.9f, 2f, 1.0f), Color.white, g, true, 0.5f);
        GameObject door = Shapes.Part(PrimitiveType.Cube, "Freezer Door Glass", f + new Vector3(-0.455f, 1.1f, 0f), new Vector3(0.01f, 1.5f, 0.8f), new Color(0.7f, 0.9f, 1f), g, false, 0.95f);
        Shapes.SeeThrough(door, 0.4f);
        IceCreams = new GameObject("Ice Creams").transform;
        IceCreams.SetParent(g, false);
        for (int shelf = 0; shelf < 3; shelf++)
            for (int i = 0; i < 3; i++)
                Shapes.Part(PrimitiveType.Cube, "Ice Cream Packet", f + new Vector3(-0.35f, 0.55f + shelf * 0.45f, -0.25f + i * 0.25f), new Vector3(0.05f, 0.14f, 0.18f), new Color(0.95f, 0.55f, 0.75f), IceCreams, false, 0.6f);
        CarnivalProps.Sign(g, f + new Vector3(-0.46f, 2.15f, 0f), Vector3.left, new Vector2(0.85f, 0.2f), "ICE CREAM", new Color(0.95f, 0.55f, 0.75f), Color.white, 0.1f);
    }

    // ================= The greenhouse =================

    // The space garden along the west wall: two racks of lettuce trays under glowing purple grow lights, and three
    // pots of space tomatoes in front
    static void BuildGreenhouse()
    {
        Transform gh = new GameObject("Greenhouse").transform;
        CarnivalProps.Sign(gh, new Vector3(MinX + 0.02f, 3.2f, 0f), Vector3.right, new Vector2(2.2f, 0.4f), "SPACE GARDEN", new Color(0.3f, 0.6f, 0.3f), Color.white, 0.2f);
        foreach (float zc in new[] { -1.75f, 1.75f })
        {
            for (int s = 0; s < 3; s++)
            {
                float y = 0.6f + s * 0.6f;
                Shapes.Part(PrimitiveType.Cube, "Shelf Steel", new Vector3(-13.55f, y, zc), new Vector3(0.6f, 0.04f, 2.9f), Steel, gh, s == 0, 0.8f);
                PlacePlants.BuildSaladShelf(gh, new Vector3(-13.55f, y + 0.02f, zc), new Vector2(0.5f, 2.7f), 2, 9, 0.11f, GogglesSpot, 40 + s);
                GameObject light = Shapes.Part(PrimitiveType.Cube, "Grow Light", new Vector3(-13.55f, y + 0.5f, zc), new Vector3(0.12f, 0.03f, 2.7f), GrowPurple, gh, false, 0.6f);
                Shapes.Glow(light, GrowPurple * 0.7f);
                Motion.growLights.Add(light.GetComponent<Renderer>());
            }
            for (int side = -1; side <= 1; side += 2)
                Shapes.Part(PrimitiveType.Cube, "Rack Post Steel", new Vector3(-13.55f, 1.2f, zc + side * 1.45f), new Vector3(0.05f, 2.4f, 0.05f), Steel, gh, false, 0.8f);
        }
        CarnivalProps.Glow(gh, new Vector3(-12.6f, 2.2f, 0f), GrowPurple, 5f, 0.5f);
        foreach (Vector3 spot in TomatoSpots)
            TomatoPlants.Add(SpaceProps.TomatoPlant(gh, spot, 5));
    }

    // ================= The science lab =================

    // Dr. Osei's lab bench along the south wall: a microscope, test tubes, a tray of rock samples, and the glass case with
    // the precious moon rock, plus a whiteboard of experiments
    static void BuildLab()
    {
        Transform lab = new GameObject("Science Lab").transform;
        Shapes.Part(PrimitiveType.Cube, "Lab Bench", new Vector3(-10.1f, LabTopY / 2f, -8.3f), new Vector3(5.4f, LabTopY, 0.8f), CounterWhite, lab, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Bench Stripe", new Vector3(-10.1f, 0.7f, -7.895f), new Vector3(5.4f, 0.08f, 0.01f), TrimBlue, lab, false, 0.4f);
        CarnivalProps.Sign(lab, new Vector3(-10.1f, 3.3f, MinZ + 0.02f), Vector3.forward, new Vector2(2.2f, 0.4f), "SCIENCE LAB", TrimBlue, Color.white, 0.2f);

        // The microscope
        Vector3 mic = LabTop(-12.1f);
        Shapes.Part(PrimitiveType.Cube, "Microscope Base", mic + new Vector3(0f, 0.03f, 0f), new Vector3(0.2f, 0.06f, 0.25f), Black, lab, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Microscope Arm", mic + new Vector3(0f, 0.2f, 0.08f), new Vector3(0.05f, 0.3f, 0.05f), Black, lab, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Microscope Tube Steel", mic + new Vector3(0f, 0.3f, 0.0f), new Vector3(0.05f, 0.12f, 0.05f), Steel, new Vector3(-25f, 0f, 0f), lab, false, 0.85f);

        // A rack of coloured test tubes
        Vector3 rack = LabTop(-11.1f);
        Shapes.Part(PrimitiveType.Cube, "Tube Rack", rack + new Vector3(0f, 0.05f, 0f), new Vector3(0.4f, 0.1f, 0.1f), Steel, lab, false, 0.8f);
        Color[] liquids = { new Color(0.3f, 0.9f, 0.4f), new Color(0.9f, 0.3f, 0.6f), new Color(0.3f, 0.6f, 1f), new Color(1f, 0.85f, 0.2f) };
        for (int i = 0; i < liquids.Length; i++)
        {
            GameObject tube = Shapes.Part(PrimitiveType.Cylinder, "Test Tube Glass", rack + new Vector3(-0.15f + i * 0.1f, 0.15f, 0f), new Vector3(0.035f, 0.1f, 0.035f), new Color(0.85f, 0.92f, 0.95f), lab, false, 0.95f);
            Shapes.SeeThrough(tube, 0.4f);
            Shapes.Part(PrimitiveType.Cylinder, "Tube Liquid", rack + new Vector3(-0.15f + i * 0.1f, 0.11f, 0f), new Vector3(0.03f, 0.05f, 0.03f), liquids[i], lab, false, 0.6f);
        }

        // A tray of ordinary rock samples
        Vector3 tray = LabTop(-10.0f);
        Shapes.Part(PrimitiveType.Cube, "Sample Tray", tray + new Vector3(0f, 0.01f, 0f), new Vector3(0.5f, 0.02f, 0.3f), Steel, lab, false, 0.8f);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Sphere, "Rock Sample", tray + new Vector3(-0.15f + i * 0.15f, 0.05f, 0f), new Vector3(0.09f, 0.06f, 0.08f), new Color(0.5f, 0.4f, 0.32f) * (0.9f + i * 0.08f), lab, false, 0.2f);

        // The moon rock in its glass case on a stand, with a label
        Vector3 c = MoonRockCaseSpot;
        Shapes.Part(PrimitiveType.Cube, "Case Stand Steel", c + new Vector3(0f, 0.04f, 0f), new Vector3(0.45f, 0.08f, 0.45f), Steel, lab, false, 0.85f);
        GameObject glass = Shapes.Part(PrimitiveType.Cube, "Case Glass", c + new Vector3(0f, 0.28f, 0f), new Vector3(0.4f, 0.4f, 0.4f), new Color(0.8f, 0.9f, 1f), lab, false, 0.98f);
        Shapes.SeeThrough(glass, 0.2f);
        MoonRock = SpaceProps.MoonRock(lab, c + new Vector3(0f, 0.08f, 0f), 0.16f);
        Transform label = SchoolProps.OnSurface(lab, "Case Label", c + new Vector3(0f, 0.04f, 0.23f), Vector3.forward);
        SchoolProps.Write(label, "MOON ROCK - DO NOT TOUCH", Vector2.zero, 0.022f, Color.white);

        // The whiteboard of experiments on the wall above the bench
        Transform board = SchoolProps.OnSurface(lab, "Experiment Board", new Vector3(-10.6f, 2.1f, MinZ + 0.02f), Vector3.forward);
        Shapes.Part(PrimitiveType.Cube, "Whiteboard Paint", new Vector3(0f, 0f, -0.005f), new Vector3(2.0f, 1.0f, 0.01f), Color.white, board, false, 0.3f);
        SchoolProps.Write(board, "EXPERIMENTS\n1. Grow tomatoes in space\n2. Study the moon rock\n3. Teach Bolt to dance?", new Vector2(0f, 0f), 0.07f, TrimBlue).transform.localPosition += new Vector3(0f, 0f, -0.012f);
    }

    // ================= The airlock =================

    // The big round airlock door in the middle of the south wall, with yellow-and-black stripes round it and the digital
    // clock above it; the rack of space suits to its left and the shelf of helmets to its right
    static void BuildAirlock()
    {
        Transform a = new GameObject("Airlock").transform;
        Vector3 d = AirlockDoor;
        Shapes.Part(PrimitiveType.Cylinder, "Airlock Ring", d, new Vector3(2.7f, 0.12f, 2.7f), new Color(1f, 0.82f, 0.1f), new Vector3(90f, 0f, 0f), a, false, 0.5f);
        for (int i = 0; i < 8; i++) // black warning stripes on the yellow ring
            Shapes.Part(PrimitiveType.Cube, "Warning Stripe", d + Quaternion.Euler(0f, 0f, i * 45f) * new Vector3(0f, 1.25f, 0f) + new Vector3(0f, 0f, 0.07f), new Vector3(0.12f, 0.22f, 0.01f), Black, new Vector3(0f, 0f, i * 45f + 30f), a, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Airlock Door Steel", d + new Vector3(0f, 0f, 0.08f), new Vector3(2.2f, 0.08f, 2.2f), Steel, new Vector3(90f, 0f, 0f), a, false, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Airlock Wheel", d + new Vector3(0f, 0f, 0.14f), new Vector3(0.6f, 0.03f, 0.6f), new Color(0.85f, 0.15f, 0.15f), new Vector3(90f, 0f, 0f), a, false, 0.6f);
        CarnivalProps.Sign(a, d + new Vector3(0f, 1.5f, 0.02f), Vector3.forward, new Vector2(1.6f, 0.3f), "AIRLOCK", Black, new Color(1f, 0.82f, 0.1f), 0.17f);

        // The big digital clock above the airlock
        Shapes.Part(PrimitiveType.Cube, "Clock Box", ClockCentre + new Vector3(0f, 0f, 0.02f), new Vector3(1.1f, 0.45f, 0.08f), Black, a, false, 0.6f);
        Transform face = SchoolProps.OnSurface(a, "Clock Face", ClockCentre + new Vector3(0f, 0f, 0.065f), Vector3.forward);
        clockText = SchoolProps.Write(face, "10:00", Vector2.zero, 0.3f, new Color(0.3f, 1f, 0.4f));

        // The rack of space suits (one for each grown-up who works here)
        Shapes.Part(PrimitiveType.Cylinder, "Suit Rail Steel", new Vector3(-3.7f, SuitPegY + 0.05f, MinZ + 0.3f), new Vector3(0.04f, 1.6f, 0.04f), Steel, new Vector3(0f, 0f, 90f), a, false, 0.85f);
        string[] names = { "ASHA", "OSEI", "MARCO" };
        Color[] stripes = { SpacePeople.CommanderBlue, SpacePeople.ScienceOrange, SpacePeople.CookGreen };
        for (int i = 0; i < SuitPegX.Length; i++)
            SpaceProps.HangingSuit(a, new Vector3(SuitPegX[i], SuitPegY, MinZ + 0.38f), stripes[i], names[i]);

        // The shelf of helmets
        Shapes.Part(PrimitiveType.Cube, "Helmet Shelf Steel", new Vector3(3.7f, HelmetShelfY - 0.02f, MinZ + 0.38f), new Vector3(3.2f, 0.04f, 0.45f), Steel, a, false, 0.85f);
        for (int i = 0; i < HelmetX.Length; i++)
            Helmets.Add(SpaceProps.Helmet(a, new Vector3(HelmetX[i], HelmetShelfY, HelmetShelfZ), 0f, stripes[i]));
        CarnivalProps.Sign(a, new Vector3(3.7f, 2.2f, MinZ + 0.02f), Vector3.forward, new Vector2(1.4f, 0.3f), "HELMETS", TrimBlue, Color.white, 0.15f);
    }

    // ================= The sleeping pods =================

    // Three cosy sleeping pods in the south-east wall: round-cornered openings with a mattress, a pillow, a coloured
    // blanket and a little reading light, and POD 1, 2, 3 above them
    static void BuildPods()
    {
        Transform pods = new GameObject("Sleeping Pods").transform;
        const float X0 = 6.2f, X1 = 13.8f, Front = -7.6f, Bottom = 0.45f, Top = 1.55f, BlockTop = 2.6f, HalfWidth = 0.95f;
        float back = MinZ, depth = Front - back, midZ = (Front + back) / 2f;

        // The block of wall the pods are cut into: below, above, and between the three openings
        Shapes.Part(PrimitiveType.Cube, "Pod Wall", new Vector3((X0 + X1) / 2f, Bottom / 2f, midZ), new Vector3(X1 - X0, Bottom, depth), WallWhite, pods, true, 0.25f);
        Shapes.Part(PrimitiveType.Cube, "Pod Wall", new Vector3((X0 + X1) / 2f, (Top + BlockTop) / 2f, midZ), new Vector3(X1 - X0, BlockTop - Top, depth), WallWhite, pods, true, 0.25f);
        float last = X0;
        foreach (float x in PodX)
        {
            Shapes.Part(PrimitiveType.Cube, "Pod Wall", new Vector3((last + x - HalfWidth) / 2f, (Bottom + Top) / 2f, midZ), new Vector3(x - HalfWidth - last, Top - Bottom, depth), WallWhite, pods, true, 0.25f);
            last = x + HalfWidth;
        }
        Shapes.Part(PrimitiveType.Cube, "Pod Wall", new Vector3((last + X1) / 2f, (Bottom + Top) / 2f, midZ), new Vector3(X1 - last, Top - Bottom, depth), WallWhite, pods, true, 0.25f);
        CarnivalProps.Sign(pods, new Vector3((X0 + X1) / 2f, 2.3f, Front + 0.02f), Vector3.forward, new Vector2(2.6f, 0.35f), "SLEEPING PODS", TrimBlue, Color.white, 0.17f);

        // Inside each pod: a mattress, a pillow, a blanket, a reading light, and its number above the opening
        for (int i = 0; i < PodX.Length; i++)
        {
            float x = PodX[i];
            Shapes.Part(PrimitiveType.Cube, "Pod Mattress", new Vector3(x, Bottom + 0.08f, midZ), new Vector3(HalfWidth * 2f - 0.05f, 0.16f, depth - 0.05f), Color.white, pods, false, 0.2f);
            // The blanket's top is at PodMattress's height, so notes and toys the puzzles put "on the mattress" lie on top of it
            Shapes.Part(PrimitiveType.Cube, "Pod Blanket", new Vector3(x + 0.25f, Bottom + 0.164f, midZ), new Vector3(HalfWidth * 2f - 0.6f, 0.012f, depth - 0.1f), Blankets[i], pods, false, 0.15f);
            Shapes.Part(PrimitiveType.Capsule, "Pod Pillow", new Vector3(x - HalfWidth + 0.3f, Bottom + 0.21f, midZ), new Vector3(0.2f, 0.2f, 0.45f), Color.white, new Vector3(90f, 0f, 0f), pods, false, 0.2f);
            GameObject light = Shapes.Part(PrimitiveType.Sphere, "Pod Light", new Vector3(x - HalfWidth + 0.15f, Top - 0.1f, back + 0.3f), Vector3.one * 0.08f, new Color(1f, 0.9f, 0.6f), pods, false, 0.6f);
            Shapes.Glow(light, new Color(0.6f, 0.5f, 0.3f));
            Transform label = SchoolProps.OnSurface(pods, "Pod Number", new Vector3(x, Top + 0.2f, Front + 0.01f), Vector3.forward);
            SchoolProps.Write(label, "POD " + (i + 1), Vector2.zero, 0.12f, TrimBlue);
        }
    }

    // ================= Bolt's charging dock =================

    // A round charging pad that glows, with Bolt the robot hovering just above it
    static void BuildRobotDock()
    {
        Transform dock = new GameObject("Robot Dock").transform;
        Vector3 pad = new Vector3(RobotHome.x, 0f, RobotHome.z);
        Shapes.Part(PrimitiveType.Cylinder, "Charging Pad Steel", pad + new Vector3(0f, 0.03f, 0f), new Vector3(0.9f, 0.03f, 0.9f), Steel, dock, false, 0.85f);
        GameObject ring = Shapes.Part(PrimitiveType.Cylinder, "Charging Ring", pad + new Vector3(0f, 0.062f, 0f), new Vector3(0.7f, 0.004f, 0.7f), new Color(0.3f, 0.9f, 1f), dock, false, 0.8f);
        Shapes.Glow(ring, new Color(0.15f, 0.5f, 0.6f));
        Transform sign = SchoolProps.FlatOn(dock, "Dock Words", pad + new Vector3(0f, 0.066f, -0.6f), 0f);
        SchoolProps.Write(sign, "BOLT'S DOCK", Vector2.zero, 0.07f, TrimBlue);

        Robot = SpaceProps.Robot(null, RobotHome, 0f, out TextMesh face);
        RobotFace = face;
        Motion.robot = Robot;
    }
}
