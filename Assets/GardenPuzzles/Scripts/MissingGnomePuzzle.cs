using UnityEngine;

// Garden puzzle 6 (medium): Mom's garden gnome, Mr. Whiskers, has gone from the flower bed.
// Rohan took him for a game of hide-and-seek and hid him behind the shed.
// Four clues, one of them a trick: Raju's wheelbarrow is nearby, but it is full of leaves.
public class MissingGnomePuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "MissingGnome/";

    // Where Rohan hid the gnome: behind the shed, between the shed and the north fence
    static readonly Vector3 HidingPlace = new Vector3(-6.0f, 0f, 9.25f);

    // Colours used in this puzzle
    static readonly Color Soil = new Color(0.27f, 0.18f, 0.11f);
    static readonly Color Card = new Color(0.98f, 0.97f, 0.92f);
    static readonly Color MarkerRed = new Color(0.8f, 0.1f, 0.1f);

    public override string Title => "The Missing Garden Gnome";

    public override string Story =>
        "Mom's favourite garden gnome, Mr. Whiskers, has disappeared from the flower bed!\n\n" +
        "Find all 4 clues. Careful - one of the clues is a trick!";

    public override string Question => "Who took the gnome?";

    public override string Culprit => "Rohan";

    // Two magnifying glasses: one clue points the wrong way
    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string SolvedText =>
        "Correct! Rohan was playing hide-and-seek with Mr. Whiskers. He carried him behind the shed - that's why his hands are covered in soil from the flower bed!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Raju": return "Not Raju! His wheelbarrow is piled high with leaves - there's no room for a gnome. Whose hands are covered in soil?";
            case "Meera": return "Not Meera! Her hands are clean. Who said they were counting to one hundred?";
            case "Dad": return "Not Dad! He wants to help find the gnome. Whose hands are muddy?";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // Move the gnome from the flower bed to his hiding place behind the shed
        GardenBuilder.Gnome.position = HidingPlace;
        GardenBuilder.Gnome.rotation = Quaternion.Euler(0f, 100f, 0f); // peeking out towards the garden

        // What each suspect says (in GardenPuzzles/Resources/MissingGnome)
        Say(scene.rohan, "rohan", "Gnome? What gnome? I was just... counting. To one hundred.");
        Say(scene.meera, "meera", "Rohan said he was playing hide-and-seek. But I wasn't playing with him!");
        Say(scene.dad, "dad", "I'll help you look! Mom will be so sad if Mr. Whiskers is lost.");
        Say(scene.raju, "raju", "I was raking leaves all morning. Look, my wheelbarrow is full!");

        // The 4 clues (the Hints panel lists them in this order)
        BuildEmptySpotClue();
        BuildHiddenGnomeClue();
        BuildSoilyHandsClue(scene.rohan.transform, scene.rohanRightPalm);
        BuildWheelbarrowClue(new Vector3(5.8f, 0f, 3.6f)); // the trick
    }

    // Clue 1: a round, flat mark in the soil where the gnome used to stand
    static void BuildEmptySpotClue()
    {
        Vector3 spot = GardenBuilder.GnomeSpot;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Spot", null, spot,
            new Vector3(0.45f, 0.25f, 0.45f), new Vector3(0f, 0.08f, 0f));

        // A pressed-down circle and a ring round its edge
        Shapes.Part(PrimitiveType.Cylinder, "Flat Soil", new Vector3(0f, 0.002f, 0f), new Vector3(0.2f, 0.002f, 0.2f), GardenBuilder.WetSoil, clue, false, 0.2f);
        GroundCircle(clue, new Vector3(0f, 0.004f, 0f), 0.1f, 0.015f, GardenBuilder.WetSoil * 0.7f, 12);

        ClueBuilder.AddClue(clue.gameObject,
            "There is a round, flat mark in the soil where the gnome used to stand. He was picked up, not knocked over.",
            "Look where the gnome used to stand, in the flower bed.");
    }

    // Clue 2: the gnome hiding behind the shed, with a "FIND ME!" card round his neck
    static void BuildHiddenGnomeClue()
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Hidden Gnome", null, HidingPlace,
            new Vector3(0.5f, 0.7f, 0.5f), new Vector3(0f, 0.3f, 0f));

        // The card hangs on a string in front of his coat (built in the gnome's own space, so it turns with him)
        Transform gnome = GardenBuilder.Gnome;
        Shapes.Part(PrimitiveType.Cube, "Card", new Vector3(0f, 0.18f, 0.085f), new Vector3(0.12f, 0.08f, 0.004f), Card, gnome, false);
        Shapes.Part(PrimitiveType.Cube, "Card Writing", new Vector3(0f, 0.19f, 0.088f), new Vector3(0.09f, 0.015f, 0.002f), MarkerRed, gnome, false);
        Shapes.Part(PrimitiveType.Cube, "Card Writing", new Vector3(0f, 0.165f, 0.088f), new Vector3(0.06f, 0.012f, 0.002f), MarkerRed, gnome, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Card String", new Vector3(side * 0.04f, 0.24f, 0.075f), new Vector3(0.004f, 0.1f, 0.004f), Color.white, new Vector3(0f, 0f, side * 25f), gnome, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Mr. Whiskers is hiding behind the shed! A card round his neck says 'HIDE AND SEEK - FIND ME!'",
            "Gnomes can't walk. Look in good hiding places - like behind something big.");
    }

    // Clue 3: Rohan's right hand is covered in dark soil from the flower bed
    static void BuildSoilyHandsClue(Transform rohan, Vector3 rightPalm)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Soily Hands", rohan, rightPalm,
            new Vector3(0.16f, 0.22f, 0.18f), new Vector3(0f, -0.02f, 0.05f));
        Blobs(clue, new Vector3(0f, -0.03f, 0.01f), new Vector3(0.05f, 0.1f, 0.06f), 9, 0.025f, Soil, 0.2f, 14);

        // Soil smudges on his white T-shirt too, where he held the gnome
        Blobs(rohan, new Vector3(0.05f, 1.1f, 0.13f), new Vector3(0.16f, 0.1f, 0.01f), 4, 0.04f, Soil, 0.1f, 15);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's hands are covered in dark soil - the same soil as the flower bed. There's soil on his T-shirt too!",
            "Picking up a gnome from a flower bed makes your hands dirty. Look at everyone's hands.");
    }

    // Clue 4 (the trick): Raju's wheelbarrow next to the flower bed, piled high with leaves
    static void BuildWheelbarrowClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Wheelbarrow of Leaves", null, position,
            new Vector3(1.0f, 1.0f, 1.8f), new Vector3(0f, 0.5f, -0.15f));

        Transform tray = GardenBuilder.BuildWheelbarrow(position, 0f);
        tray.parent.SetParent(clue, true);
        GardenBuilder.BuildLeafPile(tray, new Vector3(0f, 0f, 0f), new Vector3(0.55f, 0.4f, 0.75f));

        ClueBuilder.AddClue(clue.gameObject,
            "Raju's wheelbarrow is next to the flower bed. But it is piled high with leaves - there's no room in it for a heavy gnome!",
            "Is there anything nearby that could carry a gnome?");
    }
}
