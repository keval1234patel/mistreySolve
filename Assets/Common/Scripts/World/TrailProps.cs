using UnityEngine;

// TrailProps builds the pieces of a treasure hunt (see TreasureTrail): the rolled-up clue notes and the treasure
// chest. Every place can use them, so all the hunts look alike and players recognise a clue note at once.
public static class TrailProps
{
    // ---------- Colours ----------
    static readonly Color ScrollPaper = new Color(0.98f, 0.92f, 0.75f);
    static readonly Color RibbonRed = new Color(0.85f, 0.15f, 0.15f);
    static readonly Color ChestWood = new Color(0.5f, 0.3f, 0.15f);
    static readonly Color ChestGold = new Color(0.95f, 0.75f, 0.2f);
    const float ScrollLength = 0.2f, ScrollThickness = 0.05f;

    // ---------- A whole hunt in one go ----------

    // One clue of a hunt: the place where its note lies, the spot and turn, the riddle it shows (leading to the
    // NEXT stop), and the hint for finding it
    public struct Clue
    {
        public string place;
        public Vector3 spot;
        public float yaw;
        public string riddle;
        public string hint;
    }

    // Build a complete treasure hunt: the trail, its clue notes in order, and the treasure chest at the end
    // (every note and the chest is one task step). stepWord names the steps in the notebook ("Clue" or "Riddle").
    public static TreasureTrail BuildHunt(GameManager game, string huntName, bool glowingNotes, Clue[] clues, string stepWord,
        Vector3 treasureSpot, float treasureYaw, string treasureName, string treasureHint, System.Action<Transform> fillTreasure)
    {
        TreasureTrail trail = new GameObject(huntName).AddComponent<TreasureTrail>();
        trail.glowingNotes = glowingNotes;
        for (int i = 0; i < clues.Length; i++)
        {
            TaskStep step = new TaskStep(stepWord + " " + (i + 1) + " (found at " + clues[i].place + "): \"" + clues[i].riddle + "\"", clues[i].hint);
            game.RegisterTaskStep(step);
            trail.AddStop(ClueNote(clues[i].place, clues[i].spot, clues[i].yaw, clues[i].riddle, step));
        }
        TaskStep treasureStep = new TaskStep("The treasure: " + treasureName, treasureHint);
        game.RegisterTaskStep(treasureStep);
        trail.AddStop(TreasureChest(treasureSpot, treasureYaw, treasureStep, fillTreasure));
        return trail;
    }

    // A clue note: a little rolled-up paper scroll tied with a red ribbon, lying at "position" (turned by "yaw").
    // "riddle" is what it says when it is found.
    public static TrailStop ClueNote(string name, Vector3 position, float yaw, string riddle, TaskStep step)
    {
        GameObject note = new GameObject("Clue Note - " + name);
        note.transform.SetPositionAndRotation(position + new Vector3(0f, ScrollThickness / 2f, 0f), Quaternion.Euler(0f, yaw, 0f));
        GameObject scroll = Shapes.Part(PrimitiveType.Cylinder, "Scroll Paper", Vector3.zero, new Vector3(ScrollThickness, ScrollLength / 2f, ScrollThickness), ScrollPaper, new Vector3(0f, 0f, 90f), note.transform, false, 0.2f);
        for (int end = -1; end <= 1; end += 2) // the curled ends
            Shapes.Part(PrimitiveType.Cylinder, "Scroll Paper", new Vector3(end * ScrollLength / 2f, 0f, 0f), new Vector3(ScrollThickness * 1.25f, 0.006f, ScrollThickness * 1.25f), ScrollPaper * 0.95f, new Vector3(0f, 0f, 90f), note.transform, false, 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Scroll Ribbon", Vector3.zero, new Vector3(ScrollThickness * 1.1f, 0.012f, ScrollThickness * 1.1f), RibbonRed, new Vector3(0f, 0f, 90f), note.transform, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Scroll Ribbon Bow", new Vector3(0f, ScrollThickness * 0.55f, 0f), new Vector3(0.04f, 0.02f, 0.03f), RibbonRed, note.transform, false, 0.4f);

        TrailStop stop = note.AddComponent<TrailStop>();
        stop.riddle = riddle;
        stop.step = step;
        stop.glowParts = new[] { scroll.GetComponent<Renderer>() };
        stop.Setup(new Vector3(ScrollLength + 0.12f, 0.15f, 0.18f), Vector3.zero); // a little bigger than the note, so it is easy to click
        return stop;
    }

    // The treasure: a wooden chest with gold bands and a lid that opens, full of glowing gold coins and whatever
    // the hunt's treasure is ("fillTreasure" adds it, inside the chest's own space). The chest faces "yaw".
    public static TrailStop TreasureChest(Vector3 position, float yaw, TaskStep step, System.Action<Transform> fillTreasure)
    {
        GameObject chest = new GameObject("Treasure Chest");
        chest.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        Transform c = chest.transform;
        Shapes.Part(PrimitiveType.Cube, "Chest Wood", new Vector3(0f, 0.12f, 0f), new Vector3(0.5f, 0.24f, 0.32f), ChestWood, c, false, 0.3f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Chest Band Gold", new Vector3(side * 0.18f, 0.12f, 0f), new Vector3(0.04f, 0.245f, 0.325f), ChestGold, c, false, 0.8f);

        // The treasure inside: gold coins (and the hunt's own treasure)
        for (int i = 0; i < 9; i++)
        {
            GameObject coin = Shapes.Part(PrimitiveType.Cylinder, "Gold Coin", new Vector3(-0.15f + (i % 3) * 0.15f, 0.235f + (i / 3) * 0.004f, -0.08f + (i / 3) * 0.08f), new Vector3(0.06f, 0.004f, 0.06f), ChestGold, new Vector3(i * 7f, 0f, i * 5f), c, false, 0.9f);
            Shapes.Glow(coin, ChestGold * 0.35f);
        }
        fillTreasure?.Invoke(c);

        // The lid, hinged along the back edge
        Transform lid = new GameObject("Chest Lid Hinge").transform;
        lid.SetParent(c, false);
        lid.localPosition = new Vector3(0f, 0.24f, 0.16f);
        Shapes.Part(PrimitiveType.Cube, "Chest Lid Wood", new Vector3(0f, 0.04f, -0.16f), new Vector3(0.52f, 0.08f, 0.34f), ChestWood * 1.1f, lid, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Chest Lock Gold", new Vector3(0f, 0.0f, -0.33f), new Vector3(0.07f, 0.08f, 0.02f), ChestGold, lid, false, 0.8f);

        TrailStop stop = chest.AddComponent<TrailStop>();
        stop.isTreasure = true;
        stop.lid = lid;
        stop.step = step;
        stop.Setup(new Vector3(0.6f, 0.45f, 0.45f), new Vector3(0f, 0.2f, 0f));
        return stop;
    }
}
