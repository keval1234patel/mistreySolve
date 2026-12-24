using System.Collections.Generic;
using UnityEngine;

// The inside of the party house (the other half of PartyBuilder):
//   Living room - sofa and coffee table, the musical-chairs game in the middle, the TV and the music
//                 speaker plugged into the wall, the magician's corner, a small table of party hats by the door
//   Dining room - the party table with plates, cups and name cards, the cake table, the presents table,
//                 the freezer full of ice cream, and a sideboard with snacks
//   Decorations - balloons, bunting, the "HAPPY BIRTHDAY MEERA" banner, fairy lights and confetti
public static partial class PartyBuilder
{
    // ---------- Living room ----------
    public static readonly Vector3 SofaSeat = new Vector3(-6.35f, FloorY + 0.45f, 4.3f);       // the sofa faces east
    public static readonly Vector3 CoffeeTableTop = new Vector3(-5.0f, FloorY + 0.42f, 4.3f);
    public static readonly Vector3 MusicalChairsCentre = new Vector3(-2.6f, FloorY, 4.5f);
    public static readonly Vector3 SpeakerSpot = new Vector3(-1.2f, FloorY, 8.55f);
    public static readonly Vector3 SocketSpot = new Vector3(-0.7f, FloorY + 0.3f, BackZ - WallThickness / 2f);
    public static readonly Vector3 MagicTableTop = new Vector3(-6.0f, FloorY + 0.75f, 8.2f);
    public static readonly Vector3 ArmchairSeat = new Vector3(-6.15f, FloorY + 0.45f, 1.35f);
    public static readonly Vector3 HatTableTop = new Vector3(-2.6f, FloorY + 0.75f, 0.45f);    // by the front door
    public static readonly Vector3 PhotoBoardCentre = new Vector3(ArchwayX - WallThickness / 2f, FloorY + 1.55f, 7.75f); // on the living-room side of the archway wall

    // ---------- Dining room ----------
    public static readonly Vector3 PartyTableTop = new Vector3(4f, FloorY + 0.76f, 4.5f);
    public static readonly Vector3 CakeTableTop = new Vector3(5.6f, FloorY + 0.8f, 8.45f);
    public static readonly Vector3 PresentsTableTop = new Vector3(6.5f, FloorY + 0.75f, 2.2f);
    public static readonly Vector3 SideboardTop = new Vector3(2.4f, FloorY + 0.8f, 8.62f);
    public static readonly Vector3 FreezerSpot = new Vector3(6.62f, FloorY, 6.1f);             // its door faces west
    const float FreezerHeight = 1.8f, FreezerWidth = 0.65f, FreezerDepth = 0.62f;

    // The seats at the party table: where each person's name card normally is (south side faces north)
    public static readonly Vector3[] TableSeats =
    {
        new Vector3(3.1f, FloorY, 3.6f), new Vector3(4f, FloorY, 3.6f), new Vector3(4.9f, FloorY, 3.6f),
        new Vector3(3.1f, FloorY, 5.4f), new Vector3(4f, FloorY, 5.4f), new Vector3(4.9f, FloorY, 5.4f),
    };
    public static readonly string[] UsualSeating = { "ROHAN", "MEERA", "PRIYA", "AARAV", "DADI", "MOM" };

    // ---------- Things a puzzle can change (filled in every time the house is built) ----------
    public static Transform WindowBalloons { get; private set; }  // the bunch of balloons by the living-room window
    public static Transform SpeakerCable { get; private set; }    // the speaker's cable, plugged into the wall socket
    public static Transform HatPile { get; private set; }         // the party hats on the little table by the door
    public static Transform NameCards { get; private set; }       // the name cards on the party table
    public static Transform Cake { get; private set; }            // the birthday cake (whole)
    public static Transform Presents { get; private set; }        // all the presents on the presents table
    public static Transform BigPresent { get; private set; }      // Dad's big present (in the middle)
    public static Transform FreezerDoor { get; private set; }     // the freezer door's hinge (turn it to open)
    public static Transform IceCreams { get; private set; }       // the ice-cream tubs inside the freezer
    public static Transform TopHatOnTable { get; private set; }   // the magician's spare top hat on his table

    // Open the freezer door by this many degrees (0 = shut)
    public static void OpenFreezer(float degrees)
    {
        FreezerDoor.localRotation = Quaternion.Euler(0f, -degrees, 0f); // swings out into the room (west)
        // The invisible wall across the front stands in for the shut door: with the door open it must go, or taps
        // on the notes and ice cream inside would hit it instead
        if (freezerBlocker != null) freezerBlocker.enabled = degrees < 1f;
    }
    static Collider freezerBlocker;

    static readonly Color SofaBlue = new Color(0.25f, 0.4f, 0.62f);
    static readonly Color FurnitureWood = new Color(0.5f, 0.32f, 0.18f);
    static readonly Color TableClothWhite = new Color(0.98f, 0.97f, 0.94f);

    // ================= Living room =================

    static void BuildLivingRoom()
    {
        Transform room = new GameObject("Living Room").transform;

        // A big rug in the middle, the sofa against the west wall, the coffee table and an armchair
        Shapes.Part(PrimitiveType.Cube, "Rug", new Vector3(-4.2f, FloorY + 0.008f, 4.4f), new Vector3(3.6f, 0.008f, 3.4f), new Color(0.65f, 0.2f, 0.2f), room, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Rug Middle", new Vector3(-4.2f, FloorY + 0.013f, 4.4f), new Vector3(3.1f, 0.006f, 2.9f), new Color(0.92f, 0.82f, 0.62f), room, false, 0.05f);
        Sofa(room, new Vector3(SofaSeat.x, FloorY, SofaSeat.z), 90f, 2.2f);
        Sofa(room, new Vector3(ArmchairSeat.x, FloorY, ArmchairSeat.z), 50f, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Coffee Table Top", CoffeeTableTop + new Vector3(0f, -0.02f, 0f), new Vector3(0.6f, 0.04f, 1.1f), FurnitureWood, room, true, 0.5f);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(CoffeeTableTop.x + x * 0.25f, FloorY + 0.2f, CoffeeTableTop.z + z * 0.48f), new Vector3(0.04f, 0.4f, 0.04f), FurnitureWood * 0.85f, room, false);
        PartyProps.PaperPlate(room, CoffeeTableTop + new Vector3(0.05f, 0f, -0.25f), PartyProps.PartyColors[2], false);
        Shapes.Part(PrimitiveType.Sphere, "Snack Bowl", CoffeeTableTop + new Vector3(0f, 0.04f, 0.25f), new Vector3(0.2f, 0.08f, 0.2f), new Color(0.95f, 0.95f, 0.95f), room, false, 0.7f);
        SchoolProps.Blobs(room, CoffeeTableTop + new Vector3(0f, 0.085f, 0.25f), new Vector3(0.12f, 0.02f, 0.12f), 9, 0.03f, new Color(0.95f, 0.75f, 0.35f), 0.2f, 3); // crisps

        // Musical chairs: six chairs back to back in the middle of the room
        for (int i = 0; i < 3; i++)
        {
            float x = MusicalChairsCentre.x - 0.8f + i * 0.8f;
            SchoolProps.Chair(room, new Vector3(x, FloorY, MusicalChairsCentre.z - 0.35f), 180f, PartyProps.PartyColors[i]);
            SchoolProps.Chair(room, new Vector3(x, FloorY, MusicalChairsCentre.z + 0.35f), 0f, PartyProps.PartyColors[i + 3]);
        }

        // TV unit with the TV on the wall, the music speaker on the floor and its cable plugged into the wall socket
        Shapes.Part(PrimitiveType.Cube, "TV Unit", new Vector3(-2.4f, FloorY + 0.27f, 8.65f), new Vector3(1.8f, 0.54f, 0.42f), FurnitureWood, room, true, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "TV Screen", new Vector3(-2.4f, FloorY + 1.45f, BackZ - 0.13f), new Vector3(1.25f, 0.72f, 0.05f), new Color(0.05f, 0.05f, 0.06f), room, false, 0.9f);
        Speaker(room, SpeakerSpot);
        Shapes.Part(PrimitiveType.Cube, "Wall Socket", SocketSpot + new Vector3(0f, 0f, -0.006f), new Vector3(0.12f, 0.08f, 0.012f), Color.white, room, false, 0.5f);
        SpeakerCable = new GameObject("Speaker Cable").transform;
        SpeakerCable.SetParent(room, false);
        Cable(SpeakerCable, SpeakerSpot + new Vector3(0.12f, 0.1f, 0.05f), SocketSpot + new Vector3(0f, 0f, -0.04f));
        Shapes.Part(PrimitiveType.Cube, "Plug", SocketSpot + new Vector3(0f, 0f, -0.03f), new Vector3(0.04f, 0.04f, 0.04f), Color.white, SpeakerCable, false, 0.5f);

        // The magician's corner: a round red rug, his table with a black cloth, a spare top hat, a toy rabbit and a poster
        Shapes.Part(PrimitiveType.Cylinder, "Magic Rug", new Vector3(-5.5f, FloorY + 0.008f, 7.5f), new Vector3(2.0f, 0.004f, 2.0f), new Color(0.6f, 0.1f, 0.15f), room, false, 0.05f);
        Shapes.Part(PrimitiveType.Cylinder, "Magic Table", MagicTableTop + new Vector3(0f, -0.38f, 0f), new Vector3(0.7f, 0.38f, 0.7f), new Color(0.06f, 0.06f, 0.08f), room, true, 0.3f);
        for (int i = 0; i < 8; i++)
            Shapes.Part(PrimitiveType.Sphere, "Cloth Star", MagicTableTop + Quaternion.Euler(0f, i * 45f, 0f) * new Vector3(0f, -0.25f, 0.352f), new Vector3(0.05f, 0.05f, 0.01f), new Color(0.95f, 0.78f, 0.3f), new Vector3(0f, i * 45f, 0f), room, false, 0.8f);
        TopHatOnTable = PartyProps.TopHat(room, MagicTableTop + new Vector3(0.12f, 0f, 0.05f), false);
        PartyProps.ToyRabbit(room, MagicTableTop + new Vector3(-0.17f, 0f, -0.12f), 120f);
        Transform poster = SchoolProps.OnSurface(room, "Magic Poster", new Vector3(MinX + WallThickness / 2f, FloorY + 1.75f, 7.3f), Vector3.right); // on the west wall, by the magic corner
        Shapes.Part(PrimitiveType.Cube, "Poster Paper", new Vector3(0f, 0f, -0.002f), new Vector3(0.7f, 0.9f, 0.004f), new Color(0.12f, 0.08f, 0.25f), poster, false, 0.2f);
        SchoolProps.Write(poster, "THE GREAT\nMYSTICO\n\nMagic Show\n6:00 pm", new Vector2(0f, 0.02f), 0.075f, new Color(1f, 0.82f, 0.3f)).transform.localPosition += new Vector3(0f, 0f, -0.002f);

        // The little table by the front door with a pile of party hats on it
        Shapes.Part(PrimitiveType.Cube, "Hat Table Top", HatTableTop + new Vector3(0f, -0.02f, 0f), new Vector3(0.8f, 0.04f, 0.5f), TableClothWhite, room, true, 0.3f);
        for (int x = -1; x <= 1; x += 2)
            Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(HatTableTop.x + x * 0.35f, FloorY + 0.36f, HatTableTop.z), new Vector3(0.04f, 0.72f, 0.4f), FurnitureWood, room, false);
        HatPile = new GameObject("Party Hats").transform;
        HatPile.SetParent(room, false);
        for (int i = 0; i < 6; i++)
            PartyProps.PartyHat(HatPile, HatTableTop + new Vector3(-0.27f + (i % 3) * 0.27f, 0f, -0.1f + (i / 3) * 0.2f), PartyProps.PartyColors[i], new Vector3(0f, i * 40f, 0f));

        // Family photos on the wall above the sofa, a tall plant in the corner, and the lights
        for (int i = 0; i < 3; i++)
        {
            Transform frame = SchoolProps.OnSurface(room, "Family Photo", new Vector3(MinX + WallThickness / 2f, FloorY + 1.75f + (i % 2) * 0.15f, 3.4f + i * 0.9f), Vector3.right);
            Shapes.Part(PrimitiveType.Cube, "Photo Frame", new Vector3(0f, 0f, -0.01f), new Vector3(0.45f, 0.35f, 0.02f), FurnitureWood * 0.7f, frame, false, 0.5f);
            Shapes.Part(PrimitiveType.Cube, "Photo Picture", new Vector3(0f, 0f, -0.021f), new Vector3(0.37f, 0.27f, 0.002f), new Color(0.55f + i * 0.1f, 0.7f, 0.85f - i * 0.1f), frame, false, 0.6f);
        }
        TallPlant(room, new Vector3(0.45f, FloorY, 8.45f));
        Lamp(room, new Vector3(-4.6f, FloorY + 2.6f, 3.2f), 7.5f, 0.85f, true);
        Lamp(room, new Vector3(-2.4f, FloorY + 2.6f, 6.6f), 7.5f, 0.85f, true);
    }

    // A comfy sofa (or an armchair if it is short). yaw = which way someone sitting on it faces.
    static void Sofa(Transform parent, Vector3 floorSpot, float yaw, float length)
    {
        Transform sofa = new GameObject(length > 1.2f ? "Sofa" : "Armchair").transform;
        sofa.SetParent(parent, false);
        sofa.localPosition = floorSpot;
        sofa.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Sofa Seat", new Vector3(0f, 0.3f, 0f), new Vector3(length, 0.3f, 0.75f), SofaBlue, sofa, true, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Sofa Back", new Vector3(0f, 0.62f, -0.32f), new Vector3(length, 0.6f, 0.18f), SofaBlue, sofa, true, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Sofa Arm", new Vector3(side * (length / 2f - 0.08f), 0.5f, 0f), new Vector3(0.16f, 0.4f, 0.75f), SofaBlue * 0.9f, sofa, true, 0.1f);
        int cushions = Mathf.Max(1, Mathf.RoundToInt((length - 0.3f) / 0.65f));
        for (int i = 0; i < cushions; i++)
        {
            float x = -length / 2f + 0.15f + (length - 0.3f) * (i + 0.5f) / cushions;
            Shapes.Part(PrimitiveType.Cube, "Cushion", new Vector3(x, 0.5f, 0.02f), new Vector3((length - 0.3f) / cushions - 0.03f, 0.1f, 0.6f), SofaBlue * 1.08f, sofa, false, 0.1f);
            Shapes.Part(PrimitiveType.Cube, "Cushion", new Vector3(x, 0.75f, -0.2f), new Vector3((length - 0.3f) / cushions - 0.05f, 0.35f, 0.12f), PartyProps.PartyColors[i % PartyProps.PartyColors.Length] * 0.9f, new Vector3(-12f, 0f, 0f), sofa, false, 0.1f);
        }
    }

    // A tall black music speaker standing on the floor, with two round speaker cones and a blue light
    static void Speaker(Transform parent, Vector3 floorSpot)
    {
        Shapes.Part(PrimitiveType.Cube, "Speaker Box", floorSpot + new Vector3(0f, 0.32f, 0f), new Vector3(0.32f, 0.64f, 0.3f), new Color(0.08f, 0.08f, 0.09f), parent, true, 0.4f);
        for (int i = 0; i < 2; i++)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Speaker Cone", floorSpot + new Vector3(0f, 0.22f + i * 0.25f, -0.152f), new Vector3(0.22f - i * 0.08f, 0.004f, 0.22f - i * 0.08f), new Color(0.2f, 0.2f, 0.22f), new Vector3(90f, 0f, 0f), parent, false, 0.6f);
            Shapes.Part(PrimitiveType.Cylinder, "Speaker Cone Middle", floorSpot + new Vector3(0f, 0.22f + i * 0.25f, -0.156f), new Vector3(0.06f, 0.004f, 0.06f), new Color(0.35f, 0.35f, 0.38f), new Vector3(90f, 0f, 0f), parent, false, 0.7f);
        }
    }

    // A black cable between two points, made of a few straight pieces sagging along the floor
    public static void Cable(Transform parent, Vector3 from, Vector3 to)
    {
        Vector3 middle = new Vector3((from.x + to.x) / 2f, FloorY + 0.012f, (from.z + to.z) / 2f - 0.05f);
        foreach ((Vector3 a, Vector3 b) in new[] { (from, middle), (middle, to) })
        {
            Vector3 along = b - a;
            Shapes.Part(PrimitiveType.Cube, "Cable", (a + b) / 2f, new Vector3(0.015f, 0.015f, along.magnitude), new Color(0.05f, 0.05f, 0.05f), Quaternion.LookRotation(along).eulerAngles, parent, false, 0.3f);
        }
    }

    // A tall indoor plant in a white pot
    static void TallPlant(Transform parent, Vector3 floorSpot)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Plant Pot", floorSpot + new Vector3(0f, 0.2f, 0f), new Vector3(0.36f, 0.2f, 0.36f), Color.white, parent, true, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Pot Soil", floorSpot + new Vector3(0f, 0.4f, 0f), new Vector3(0.32f, 0.005f, 0.32f), new Color(0.25f, 0.17f, 0.1f), parent, false, 0.05f);
        PlacePlants.BuildTallLeafPlant("Pot Leaves", parent, floorSpot + new Vector3(0f, 0.4f, 0f), 0.95f, 0.27f, Leaves, 21);
    }

    // ================= Dining room =================

    static void BuildDiningRoom()
    {
        Transform room = new GameObject("Dining Room").transform;

        // The party table with a white tablecloth, a plate and a cup at every seat, and the chairs
        Vector3 top = PartyTableTop;
        Shapes.Part(PrimitiveType.Cube, "Party Table Top", top + new Vector3(0f, -0.02f, 0f), new Vector3(2.4f, 0.04f, 1.2f), FurnitureWood, room, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Table Cloth", top + new Vector3(0f, 0.002f, 0f), new Vector3(2.5f, 0.004f, 1.3f), TableClothWhite, room, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Table Cloth Side", top + new Vector3(0f, -0.12f, side * 0.651f), new Vector3(2.5f, 0.24f, 0.004f), TableClothWhite, room, false, 0.1f);
        SchoolProps.Blobs(room, top + new Vector3(0f, 0.006f, 0f), new Vector3(2.2f, 0.001f, 1.1f), 30, 0.025f, PartyProps.PartyColors[1], 0.3f, 11); // confetti on the cloth
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(top.x + x * 1.1f, FloorY + (top.y - FloorY) / 2f, top.z + z * 0.5f), new Vector3(0.06f, top.y - FloorY - 0.04f, 0.06f), FurnitureWood * 0.85f, room, false);
        for (int i = 0; i < TableSeats.Length; i++)
        {
            bool south = TableSeats[i].z < top.z;
            SchoolProps.Chair(room, TableSeats[i], south ? 0f : 180f, FurnitureWood * 1.1f);
            Vector3 place = new Vector3(TableSeats[i].x, top.y + 0.004f, top.z + (south ? -0.35f : 0.35f));
            PartyProps.PaperPlate(room, place, PartyProps.PartyColors[i], false);
            PartyProps.PartyCup(room, place + new Vector3(0.22f, 0f, south ? 0.1f : -0.1f), PartyProps.PartyColors[(i + 2) % PartyProps.PartyColors.Length]);
        }
        PlaceNameCards(UsualSeating);

        // The cake table against the north wall, with the cake and a stack of plates and a knife
        Shapes.Part(PrimitiveType.Cube, "Cake Table Top", CakeTableTop + new Vector3(0f, -0.02f, 0f), new Vector3(1.3f, 0.04f, 0.7f), TableClothWhite, room, true, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Table Cloth Front", CakeTableTop + new Vector3(0f, -0.3f, -0.352f), new Vector3(1.32f, 0.56f, 0.006f), new Color(1f, 0.75f, 0.85f), room, false, 0.1f);
        for (int x = -1; x <= 1; x += 2)
            Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(CakeTableTop.x + x * 0.6f, FloorY + 0.39f, CakeTableTop.z + 0.25f), new Vector3(0.05f, 0.78f, 0.05f), FurnitureWood, room, false);
        Cake = PartyProps.BirthdayCake(room, CakeTableTop, false);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Plate Stack", CakeTableTop + new Vector3(-0.45f, 0.004f + i * 0.006f, 0.05f), new Vector3(0.2f, 0.003f, 0.2f), PartyProps.PartyColors[i], room, false, 0.4f);
        Shapes.Part(PrimitiveType.Cube, "Cake Knife", CakeTableTop + new Vector3(0.35f, 0.006f, -0.15f), new Vector3(0.03f, 0.006f, 0.25f), new Color(0.85f, 0.87f, 0.9f), new Vector3(0f, 20f, 0f), room, false, 0.9f);

        // The presents table against the east wall, with a pile of presents (Dad's big one in the middle)
        Shapes.Part(PrimitiveType.Cube, "Presents Table Top", PresentsTableTop + new Vector3(0f, -0.02f, 0f), new Vector3(0.7f, 0.04f, 1.4f), TableClothWhite, room, true, 0.2f);
        for (int z = -1; z <= 1; z += 2)
            Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(PresentsTableTop.x, FloorY + 0.36f, PresentsTableTop.z + z * 0.62f), new Vector3(0.6f, 0.72f, 0.04f), FurnitureWood, room, false);
        Presents = new GameObject("Presents").transform;
        Presents.SetParent(room, false);
        PartyProps.Present(Presents, PresentsTableTop + new Vector3(0.05f, 0f, -0.5f), new Vector3(0.24f, 0.18f, 0.24f), PartyProps.PartyColors[2], Color.white, 10f);
        PartyProps.Present(Presents, PresentsTableTop + new Vector3(-0.05f, 0f, 0.5f), new Vector3(0.22f, 0.22f, 0.22f), PartyProps.PartyColors[3], PartyProps.PartyColors[1], -15f);
        PartyProps.Present(Presents, PresentsTableTop + new Vector3(0.12f, 0f, 0.2f), new Vector3(0.18f, 0.12f, 0.26f), PartyProps.PartyColors[4], Color.white, 5f);
        PartyProps.Present(Presents, PresentsTableTop + new Vector3(0.05f, 0.18f, -0.5f), new Vector3(0.14f, 0.1f, 0.14f), PartyProps.PartyColors[0], PartyProps.PartyColors[1], 30f);
        BigPresent = PartyProps.Present(Presents, PresentsTableTop + new Vector3(0f, 0f, -0.12f), new Vector3(0.34f, 0.32f, 0.34f), new Color(0.95f, 0.85f, 0.3f), new Color(0.85f, 0.1f, 0.2f), 0f);

        BuildFreezer(room);

        // The sideboard with snacks and a jug of juice
        Shapes.Part(PrimitiveType.Cube, "Sideboard", SideboardTop + new Vector3(0f, -0.4f, 0f), new Vector3(1.6f, 0.8f, 0.45f), FurnitureWood, room, true, 0.4f);
        for (int i = 0; i < 3; i++)
        {
            Vector3 bowl = SideboardTop + new Vector3(-0.5f + i * 0.5f, 0.04f, 0f);
            Shapes.Part(PrimitiveType.Sphere, "Snack Bowl", bowl, new Vector3(0.22f, 0.08f, 0.22f), Color.white, room, false, 0.7f);
            SchoolProps.Blobs(room, bowl + Vector3.up * 0.045f, new Vector3(0.13f, 0.02f, 0.13f), 8, 0.028f, i == 1 ? new Color(0.45f, 0.25f, 0.12f) : new Color(0.95f, 0.75f, 0.35f), 0.2f, 20 + i);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Juice Jug", SideboardTop + new Vector3(0.7f, 0.12f, 0f), new Vector3(0.12f, 0.12f, 0.12f), new Color(1f, 0.6f, 0.15f), room, false, 0.8f);

        Lamp(room, new Vector3(4f, FloorY + 2.6f, 4.5f), 8f, 1f, true);
        Lamp(room, new Vector3(5.5f, FloorY + 2.4f, 7.8f), 5f, 0.5f, false); // a little extra light on the cake
    }

    // Put a name card at each seat of the party table, e.g. PlaceNameCards(UsualSeating). Replaces any cards already there.
    public static Transform PlaceNameCards(string[] names)
    {
        if (NameCards != null) Object.Destroy(NameCards.gameObject);
        NameCards = new GameObject("Name Cards").transform;
        for (int i = 0; i < TableSeats.Length && i < names.Length; i++)
        {
            bool south = TableSeats[i].z < PartyTableTop.z;
            Vector3 card = new Vector3(TableSeats[i].x - 0.15f, PartyTableTop.y + 0.004f, PartyTableTop.z + (south ? -0.5f : 0.5f));
            PartyProps.NameCard(NameCards, card, south ? Vector3.back : Vector3.forward, names[i], new Color(1f, 0.97f, 0.88f));
        }
        return NameCards;
    }

    // The tall white freezer against the east wall: hollow, with shelves of ice cream and a door on a hinge
    static void BuildFreezer(Transform parent)
    {
        Vector3 spot = FreezerSpot;
        Color white = new Color(0.93f, 0.94f, 0.95f);
        float frontX = spot.x - FreezerDepth / 2f;
        Shapes.Part(PrimitiveType.Cube, "Freezer Back", new Vector3(spot.x + FreezerDepth / 2f - 0.02f, FloorY + FreezerHeight / 2f, spot.z), new Vector3(0.04f, FreezerHeight, FreezerWidth), white, parent, true, 0.6f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Freezer Side", new Vector3(spot.x, FloorY + FreezerHeight / 2f, spot.z + side * (FreezerWidth / 2f - 0.02f)), new Vector3(FreezerDepth, FreezerHeight, 0.04f), white, parent, true, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Freezer Top", new Vector3(spot.x, FloorY + FreezerHeight - 0.02f, spot.z), new Vector3(FreezerDepth, 0.04f, FreezerWidth), white, parent, true, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Freezer Bottom", new Vector3(spot.x, FloorY + 0.05f, spot.z), new Vector3(FreezerDepth, 0.1f, FreezerWidth), white * 0.9f, parent, true, 0.6f);
        // Icy blue lining on the inside walls (thin panels, so the freezer is hollow and what is on its shelves shows)
        Color icy = new Color(0.85f, 0.92f, 0.97f);
        float insideHeight = FreezerHeight - 0.14f;
        Shapes.Part(PrimitiveType.Cube, "Freezer Inside", new Vector3(spot.x + FreezerDepth / 2f - 0.045f, FloorY + FreezerHeight / 2f, spot.z), new Vector3(0.01f, insideHeight, FreezerWidth - 0.08f), icy, parent, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Freezer Inside", new Vector3(spot.x + 0.01f, FloorY + FreezerHeight / 2f, spot.z + side * (FreezerWidth / 2f - 0.045f)), new Vector3(FreezerDepth - 0.08f, insideHeight, 0.01f), icy, parent, false, 0.3f);

        // Shelves full of ice-cream tubs
        IceCreams = new GameObject("Ice Creams").transform;
        IceCreams.SetParent(parent, false);
        for (int shelf = 0; shelf < 3; shelf++)
        {
            float y = FloorY + 0.35f + shelf * 0.45f;
            Shapes.Part(PrimitiveType.Cube, "Freezer Shelf", new Vector3(spot.x - 0.02f, y, spot.z), new Vector3(FreezerDepth - 0.1f, 0.012f, FreezerWidth - 0.08f), new Color(0.8f, 0.9f, 0.95f), parent, false, 0.8f);
            for (int t = 0; t < 2; t++)
            {
                Vector3 tub = new Vector3(spot.x - 0.08f, y + 0.07f, spot.z - 0.13f + t * 0.26f);
                Color flavour = new[] { new Color(0.98f, 0.9f, 0.75f), new Color(0.95f, 0.6f, 0.7f), new Color(0.5f, 0.32f, 0.2f) }[(shelf + t) % 3];
                Shapes.Part(PrimitiveType.Cylinder, "Ice Cream Tub", tub, new Vector3(0.18f, 0.065f, 0.18f), Color.white, IceCreams, false, 0.5f);
                Shapes.Part(PrimitiveType.Cylinder, "Tub Lid", tub + Vector3.up * 0.068f, new Vector3(0.185f, 0.006f, 0.185f), flavour, IceCreams, false, 0.5f);
            }
        }

        // The door, hinged on its south side, with a long handle
        FreezerDoor = new GameObject("Freezer Door").transform;
        FreezerDoor.SetParent(parent, false);
        FreezerDoor.localPosition = new Vector3(frontX, FloorY, spot.z - FreezerWidth / 2f);
        Shapes.Part(PrimitiveType.Cube, "Freezer Door Panel", new Vector3(-0.025f, FreezerHeight / 2f, FreezerWidth / 2f), new Vector3(0.05f, FreezerHeight - 0.02f, FreezerWidth), white, FreezerDoor, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Freezer Handle", new Vector3(-0.07f, FreezerHeight * 0.6f, FreezerWidth - 0.08f), new Vector3(0.03f, 0.5f, 0.03f), new Color(0.7f, 0.72f, 0.75f), FreezerDoor, false, 0.9f);
        Transform label = SchoolProps.OnSurface(FreezerDoor, "Freezer Label", new Vector3(-0.051f, FreezerHeight * 0.85f, FreezerWidth / 2f), Vector3.left);
        SchoolProps.Write(label, "ICE CREAM!", Vector2.zero, 0.05f, new Color(0.2f, 0.4f, 0.8f));
        GameObject blocker = Shapes.Part(PrimitiveType.Cube, "Freezer Blocker", new Vector3(frontX - 0.03f, FloorY + FreezerHeight / 2f, spot.z), new Vector3(0.04f, FreezerHeight, FreezerWidth), Color.clear, parent);
        blocker.GetComponent<Renderer>().enabled = false;
        freezerBlocker = blocker.GetComponent<Collider>();
    }

    // ================= Decorations =================

    // Balloons, bunting, the banner, fairy lights and confetti all over the party rooms
    static void BuildDecorations()
    {
        Transform decor = new GameObject("Party Decorations").transform;

        // Bunches of balloons in the corners, and the bunch by the living-room window
        Vector3[] corners = { new Vector3(-6.55f, FloorY, 0.55f), new Vector3(0.55f, FloorY, 1.0f), new Vector3(1.35f, FloorY, 7.6f), new Vector3(6.55f, FloorY, 8.55f), new Vector3(6.55f, FloorY, 0.55f) };
        for (int i = 0; i < corners.Length; i++) PartyProps.BalloonBunch(decor, corners[i], 4 + i % 2, 1.6f, i + 1);
        WindowBalloons = PartyProps.BalloonBunch(decor, new Vector3(-1.0f, FloorY, 0.55f), 6, 1.5f, 9);

        // Bunting: strings of little coloured flags criss-crossing under the ceiling of both rooms
        float y = FloorY + RoomHeight - 0.35f;
        Bunting(decor, new Vector3(MinX + 0.2f, y, 0.4f), new Vector3(ArchwayX - 0.2f, y, BackZ - 0.4f));
        Bunting(decor, new Vector3(MinX + 0.2f, y, BackZ - 0.4f), new Vector3(ArchwayX - 0.2f, y, 0.4f));
        Bunting(decor, new Vector3(ArchwayX + 0.2f, y, 0.4f), new Vector3(MaxX - 0.2f, y, BackZ - 0.4f));
        Bunting(decor, new Vector3(ArchwayX + 0.2f, y, BackZ - 0.4f), new Vector3(MaxX - 0.2f, y, 0.4f));

        // "HAPPY BIRTHDAY MEERA!" on letter cards above the cake
        const string BannerText = "HAPPY BIRTHDAY MEERA!";
        Transform banner = SchoolProps.OnSurface(decor, "Birthday Banner", new Vector3(CakeTableTop.x - 0.5f, FloorY + 2.55f, BackZ - WallThickness / 2f), Vector3.back); // above the window
        float spacing = 0.16f;
        for (int i = 0; i < BannerText.Length; i++)
        {
            if (BannerText[i] == ' ') continue;
            float x = (i - (BannerText.Length - 1) / 2f) * spacing;
            float sag = -Mathf.Sin(i / (float)(BannerText.Length - 1) * Mathf.PI) * 0.08f;
            Shapes.Part(PrimitiveType.Cube, "Banner Card", new Vector3(x, sag, -0.01f), new Vector3(0.14f, 0.18f, 0.004f), PartyProps.PartyColors[i % PartyProps.PartyColors.Length], new Vector3(0f, 0f, (i % 2 == 0 ? 4f : -4f)), banner, false, 0.3f);
            SchoolProps.Write(banner, BannerText[i].ToString(), new Vector2(x, sag), 0.11f, Color.white).transform.localPosition += new Vector3(0f, 0f, -0.01f);
        }

        // Twinkling fairy lights along the top of the walls
        FairyLights(decor, new Vector3(MinX + 0.15f, FloorY + 2.93f, BackZ - 0.15f), new Vector3(MaxX - 0.15f, FloorY + 2.93f, BackZ - 0.15f));
        FairyLights(decor, new Vector3(MinX + 0.15f, FloorY + 2.93f, FrontZ + 0.15f), new Vector3(MaxX - 0.15f, FloorY + 2.93f, FrontZ + 0.15f));

        // Confetti on the floor round the musical chairs and the party table
        Confetti(decor, new Vector3(MusicalChairsCentre.x, FloorY + 0.017f, MusicalChairsCentre.z), new Vector2(3.2f, 2.4f), 70, 31);
        Confetti(decor, new Vector3(PartyTableTop.x, FloorY + 0.006f, PartyTableTop.z), new Vector2(3.6f, 3f), 60, 32);
    }

    // A string of little triangle flags hanging between two points, sagging in the middle
    static void Bunting(Transform parent, Vector3 from, Vector3 to)
    {
        const int Flags = 22;
        Vector3 previous = from;
        for (int i = 1; i <= Flags; i++)
        {
            float t = i / (float)Flags;
            Vector3 point = Vector3.Lerp(from, to, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * 0.35f;
            Vector3 along = point - previous;
            Shapes.Part(PrimitiveType.Cube, "Bunting String", (previous + point) / 2f, new Vector3(0.006f, 0.006f, along.magnitude), Color.white, Quaternion.LookRotation(along).eulerAngles, parent, false);
            // A flag: a small diamond turned so its lower half hangs below the string like a triangle
            Shapes.Part(PrimitiveType.Cube, "Bunting Flag", point + Vector3.down * 0.07f, new Vector3(0.12f, 0.12f, 0.004f), PartyProps.PartyColors[i % PartyProps.PartyColors.Length],
                (Quaternion.LookRotation(Vector3.Cross(Vector3.up, along.normalized)) * Quaternion.Euler(0f, 0f, 45f)).eulerAngles, parent, false, 0.3f);
            previous = point;
        }
    }

    // A string of small glowing bulbs along a wall, in warm white and soft colours
    static void FairyLights(Transform parent, Vector3 from, Vector3 to)
    {
        Color[] bulbs = { new Color(1f, 0.85f, 0.55f), new Color(1f, 0.6f, 0.7f), new Color(0.6f, 0.8f, 1f), new Color(1f, 0.85f, 0.55f) };
        int count = Mathf.RoundToInt(Vector3.Distance(from, to) / 0.28f);
        for (int i = 0; i <= count; i++)
        {
            float t = i / (float)count;
            Vector3 spot = Vector3.Lerp(from, to, t) + Vector3.down * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 6f)) * 0.12f; // little loops
            GameObject bulb = Shapes.Part(PrimitiveType.Sphere, "Fairy Light", spot, Vector3.one * 0.04f, bulbs[i % bulbs.Length], parent, false, 0.8f);
            Shapes.Glow(bulb, bulbs[i % bulbs.Length] * 0.9f);
            bulb.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    // Little bits of coloured paper scattered on the floor
    static void Confetti(Transform parent, Vector3 centre, Vector2 area, int count, int seed)
    {
        System.Random r = new System.Random(seed);
        for (int i = 0; i < count; i++)
        {
            Vector3 spot = centre + new Vector3(((float)r.NextDouble() - 0.5f) * area.x, 0f, ((float)r.NextDouble() - 0.5f) * area.y);
            Shapes.Part(PrimitiveType.Cube, "Confetti", spot, new Vector3(0.02f, 0.002f, 0.015f), PartyProps.PartyColors[i % PartyProps.PartyColors.Length], new Vector3(0f, (float)r.NextDouble() * 180f, 0f), parent, false, 0.4f);
        }
    }
}
