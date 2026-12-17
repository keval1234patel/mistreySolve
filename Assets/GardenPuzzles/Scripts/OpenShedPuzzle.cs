using UnityEngine;

// Garden puzzle 4 (easy): the shed was left open all night and the neighbour's cat got in.
// Raju forgot to lock it. Three clues: his gardener's key ring still in the lock, his straw hat
// on the shed hook (so he is not wearing it today), and his wheelbarrow parked by the door.
public class OpenShedPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "OpenShed/";

    // How far the shed door is open (degrees)
    const float DoorOpenAngle = 100f;

    // Colours used in this puzzle
    static readonly Color KeySilver = new Color(0.78f, 0.78f, 0.8f);
    static readonly Color Terracotta = new Color(0.75f, 0.4f, 0.25f);
    static readonly Color Weeds = new Color(0.35f, 0.55f, 0.2f);
    static readonly Color PawPrint = new Color(0.3f, 0.22f, 0.15f);

    public override string Title => "Who Left the Shed Open?";

    public override string Story =>
        "The shed was left open all night. The neighbour's cat got in and knocked over the pots!\n\nFind all 3 clues. " +
        "Who forgot to lock it?";

    public override string Question => "Who left the shed open?";

    public override string Culprit => "Raju";

    public override string SolvedText =>
        "Correct! Raju forgot to lock the shed. His key is in the lock and his hat is on the hook.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan": return "Not Rohan! He's scared of the spiders in the shed, and he has no key.";
            case "Meera": return "Not Meera! She has no key. Whose key ring has a little spade on it?";
            case "Dad": return "Not Dad! He doesn't even have a shed key. Who does?";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        GardenBuilder.OpenShedDoor(DoorOpenAngle);
        BuildCatMess();

        // Raju is not wearing his hat today: it is still hanging on the shed hook
        scene.rajuHat.gameObject.SetActive(false);

        // What each suspect says (in GardenPuzzles/Resources/OpenShed)
        Say(scene.raju, "raju", "I always lock the shed when I go home. Always! ...I think.");
        Say(scene.rohan, "rohan", "I never go in the shed. It's full of spiders!");
        Say(scene.meera, "meera", "The cat was so funny this morning. It had soil all over its nose!");
        Say(scene.dad, "dad", "I don't even have a shed key. Only Raju has one.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildKeyClue();
        BuildHatClue();
        BuildWheelbarrowClue(new Vector3(-3.75f, 0f, 5.55f)); // just right of the door, handles towards the shed
    }

    // Broken flower pots and spilled soil inside the shed door, with little cat paw prints (not a clue)
    static void BuildCatMess()
    {
        Transform mess = new GameObject("Cat Mess").transform;
        Vector3 floor = new Vector3(GardenBuilder.ShedCentre.x, 0.125f, GardenBuilder.ShedFrontZ + 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Spilled Soil", floor, new Vector3(0.6f, 0.03f, 0.4f), new Color(0.27f, 0.18f, 0.11f), mess, false);
        for (int i = 0; i < 6; i++)
            Shapes.Part(PrimitiveType.Cube, "Pot Piece", floor + new Vector3(-0.25f + i * 0.1f, 0.015f, (i % 2) * 0.12f - 0.05f), new Vector3(0.07f, 0.02f, 0.05f), Terracotta, new Vector3(0f, i * 50f, i * 10f), mess, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Tipped Pot", floor + new Vector3(0.35f, 0.08f, 0.15f), new Vector3(0.16f, 0.08f, 0.16f), Terracotta, new Vector3(0f, 0f, 90f), mess, false, 0.2f);

        // A line of little paw prints leading out of the shed
        for (int i = 0; i < 6; i++)
        {
            Vector3 paw = new Vector3(GardenBuilder.ShedCentre.x + 0.1f + (i % 2) * 0.08f, 0.026f, GardenBuilder.ShedFrontZ - 0.2f - i * 0.18f);
            Shapes.Part(PrimitiveType.Cylinder, "Paw Print", paw, new Vector3(0.035f, 0.002f, 0.035f), PawPrint, mess, false);
        }
    }

    // Clue 1: the shed key is still in the lock, on a key ring with a little silver spade charm
    static void BuildKeyClue()
    {
        Transform door = GardenBuilder.ShedDoor;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Key in the Lock", door, GardenBuilder.ShedLockLocal,
            new Vector3(0.3f, 0.45f, 0.3f), new Vector3(0f, -0.1f, -0.1f));

        // The key and its ring are built 1.7x real size, so they show up on a phone
        Transform keys = new GameObject("Key and Ring").transform;
        keys.SetParent(clue, false);
        keys.localScale = Vector3.one * 1.7f;
        // Key sticking out of the lock (towards the outside of the door, which is local -Z)
        Shapes.Part(PrimitiveType.Cube, "Key", new Vector3(0f, 0f, -0.03f), new Vector3(0.008f, 0.012f, 0.05f), KeySilver, keys, false, 0.85f);
        Shapes.Part(PrimitiveType.Cylinder, "Key Bow", new Vector3(0f, 0f, -0.065f), new Vector3(0.035f, 0.004f, 0.035f), KeySilver, new Vector3(0f, 0f, 90f), keys, false, 0.85f);

        // The key ring hanging down, with a tiny garden spade on it
        Shapes.Part(PrimitiveType.Cylinder, "Key Ring", new Vector3(0f, -0.04f, -0.075f), new Vector3(0.045f, 0.003f, 0.045f), KeySilver, new Vector3(0f, 0f, 90f), keys, false, 0.85f);
        Shapes.Part(PrimitiveType.Cube, "Spade Charm Blade", new Vector3(0f, -0.11f, -0.075f), new Vector3(0.005f, 0.05f, 0.035f), KeySilver, keys, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Spade Charm Handle", new Vector3(0f, -0.07f, -0.075f), new Vector3(0.005f, 0.04f, 0.008f), new Color(0.55f, 0.35f, 0.2f), keys, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Key Tag", new Vector3(0f, -0.06f, -0.085f), new Vector3(0.003f, 0.03f, 0.022f), new Color(0.9f, 0.12f, 0.12f), keys, false, 0.5f); // bright red tag

        ClueBuilder.AddClue(clue.gameObject,
            "The shed key is still in the lock! Its key ring has a tiny spade on it, a gardener's key ring.",
            "Look at the shed door's lock.");
    }

    // Clue 2: Raju's straw hat hanging on the hook next to the shed door
    static void BuildHatClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Hat on the Hook", null, GardenBuilder.ShedHook,
            new Vector3(0.5f, 0.5f, 0.25f), new Vector3(0f, -0.12f, -0.12f));

        // The hat hangs flat against the wall, its top pointing out into the garden
        Transform hat = PeopleBuilder.BuildStrawHatOnly(clue);
        hat.localPosition = new Vector3(0f, -0.12f, -0.07f);
        hat.localRotation = Quaternion.Euler(-80f, 0f, 0f);

        ClueBuilder.AddClue(clue.gameObject,
            "Raju's straw hat is on the hook by the shed door. He left it there last night!",
            "Look next to the shed door.");
    }

    // Clue 3: Raju's green wheelbarrow parked right by the shed door, still full of yesterday's weeds
    static void BuildWheelbarrowClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wheelbarrow by the Shed", null, position,
            new Vector3(1.0f, 0.9f, 1.8f), new Vector3(0f, 0.45f, 0f));
        clue.rotation = Quaternion.Euler(0f, 170f, 0f);

        Transform tray = GardenBuilder.BuildWheelbarrow(position, 170f);
        tray.parent.SetParent(clue, true);

        // A heap of pulled-up weeds in the tray
        for (int i = 0; i < 10; i++)
        {
            Vector3 spot = new Vector3(-0.18f + (i % 4) * 0.12f, 0.05f + (i / 4) * 0.04f, -0.25f + (i % 3) * 0.2f);
            Shapes.Part(PrimitiveType.Sphere, "Weed", spot, new Vector3(0.14f, 0.09f, 0.12f), Weeds * (0.85f + (i % 3) * 0.1f), new Vector3(0f, i * 37f, 0f), tray, false, 0.15f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Raju's wheelbarrow is by the shed door, still full of weeds.",
            "What is next to the shed?");
    }
}
