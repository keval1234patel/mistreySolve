using UnityEngine;

// Garden puzzle 3 (easy): Raju's strawberries have all been picked. Meera ate them by the swing.
// Three clues: the empty strawberry plants, red juice on Meera's fingers, and strawberry tops
// in her toy basket next to the swing.
public class StrawberryPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "Strawberries/";

    // Colours used in this puzzle
    static readonly Color StrawberryJuice = new Color(0.75f, 0.05f, 0.1f);
    static readonly Color StrawberryRed = new Color(0.85f, 0.08f, 0.1f);
    static readonly Color BasketPink = new Color(0.95f, 0.55f, 0.7f);
    static readonly Color TopGreen = new Color(0.25f, 0.55f, 0.2f);

    public override string Title => "Who Picked the Strawberries?";

    public override string Story =>
        "Raju has been growing juicy red strawberries in the vegetable bed. Today they were going to be picked for dessert... " +
        "but they are all gone!\n\nFind all 3 clues to find out who picked them.";

    public override string Question => "Who picked the strawberries?";

    public override string Culprit => "Meera";

    public override string SolvedText =>
        "Correct! Meera picked all the strawberries and ate them by the swing. Her red fingers and the strawberry tops in her basket give her away!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Rohan": return "Not Rohan! He doesn't even like strawberries, and his hands are clean.";
            case "Dad": return "Not Dad! His hands are clean - and he was looking forward to them!";
            case "Raju": return "Not Raju! He grew them for the family. Whose basket is by the swing?";
            default: return WrongText;
        }
    }

    // Set up the garden for this puzzle
    public override void Build(PuzzleScene scene)
    {
        GardenBuilder.StrawberryFruit.gameObject.SetActive(false); // every berry has been picked

        // What each suspect says (in GardenPuzzles/Resources/Strawberries)
        Say(scene.meera, "meera", "Strawberries? I've just been playing on the swing all day!");
        Say(scene.rohan, "rohan", "I don't even like strawberries. Yuck!");
        Say(scene.dad, "dad", "I was going to have them with ice cream tonight. Oh no!");
        Say(scene.raju, "raju", "I looked after those strawberries for weeks! Who picked them?");

        // The 3 clues (the Hints panel lists them in this order)
        BuildEmptyPlantsClue();
        BuildRedFingersClue(scene.meera.transform, scene.meeraRightPalm);
        BuildBasketClue(GardenBuilder.SwingCentre + new Vector3(-1.3f, 0f, -0.9f));
    }

    // Clue 1: the strawberry plants have only green leaves left
    static void BuildEmptyPlantsClue()
    {
        Vector3 plants = GardenBuilder.VegBedCentre + new Vector3(-0.85f, GardenBuilder.VegBedSoilTop, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Strawberry Plants", null, plants,
            new Vector3(1.5f, 0.3f, 1.25f), new Vector3(0f, 0.1f, 0f));

        ClueBuilder.AddClue(clue.gameObject,
            "The strawberry plants are empty. Only green leaves are left - every single strawberry has been picked!",
            "Look at the strawberry plants in the vegetable bed.");
    }

    // Clue 2: Meera's fingers are red and sticky with strawberry juice
    static void BuildRedFingersClue(Transform meera, Vector3 rightPalm)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Red Fingers", meera, rightPalm,
            new Vector3(0.14f, 0.16f, 0.18f), new Vector3(0f, 0f, 0.04f));

        // Red juice smudges on the palm and along the fingers (which point forward)
        Blobs(clue, new Vector3(0f, 0f, 0.04f), new Vector3(0.04f, 0.05f, 0.08f), 8, 0.02f, StrawberryJuice, 0.75f, 3);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's fingers are red and sticky with strawberry juice!",
            "Strawberry juice is very red. Look at everyone's hands.");
    }

    // Clue 3: Meera's pink toy basket by the swing, full of green strawberry tops
    static void BuildBasketClue(Vector3 position)
    {
        Transform clue = ClueBuilder.MakeClueArea("Clue - Toy Basket", null, position,
            new Vector3(0.55f, 0.45f, 0.5f), new Vector3(0f, 0.15f, 0f));

        // A round pink basket with a handle
        Shapes.Part(PrimitiveType.Cylinder, "Basket", new Vector3(0f, 0.08f, 0f), new Vector3(0.32f, 0.08f, 0.24f), BasketPink, clue, false, 0.2f);
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Basket Weave", new Vector3(0f, 0.03f + i * 0.035f, 0f), new Vector3(0.325f, 0.006f, 0.245f), BasketPink * 0.85f, clue, false);
        Shapes.Part(PrimitiveType.Cube, "Basket Handle", new Vector3(0f, 0.24f, 0f), new Vector3(0.3f, 0.015f, 0.02f), BasketPink * 0.9f, clue, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Handle Side", new Vector3(side * 0.15f, 0.2f, 0f), new Vector3(0.015f, 0.09f, 0.02f), BasketPink * 0.9f, clue, false);

        // Green strawberry tops (the bits you don't eat) piled inside, and one half-eaten berry
        for (int i = 0; i < 9; i++)
        {
            Vector3 spot = new Vector3(-0.09f + (i % 3) * 0.09f, 0.165f + (i / 3) * 0.005f, -0.06f + (i / 3) * 0.06f);
            Shapes.Part(PrimitiveType.Cylinder, "Strawberry Top", spot, new Vector3(0.04f, 0.004f, 0.04f), TopGreen, new Vector3(i * 9f, i * 40f, 0f), clue, false, 0.3f);
        }
        Shapes.Part(PrimitiveType.Sphere, "Half-eaten Strawberry", new Vector3(0.05f, 0.18f, 0.06f), new Vector3(0.032f, 0.025f, 0.032f), StrawberryRed, clue, false, 0.6f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera's pink toy basket is by the swing. Inside are lots of green strawberry tops - the bits you don't eat!",
            "Look near the swing.");
    }
}
