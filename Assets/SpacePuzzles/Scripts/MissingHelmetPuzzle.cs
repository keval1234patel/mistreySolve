using UnityEngine;

// Space puzzle 6 (easy): Commander Asha's helmet has vanished from the helmet shelf - and her space walk is at 11:00!
// Dad borrowed it to take a photo of himself as an astronaut. Three clues: a round brown coffee ring on the shelf where
// the helmet stood, drips of coffee from the shelf to the window, and the helmet on the observation bench next to Dad's
// newspaper.
public class MissingHelmetPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "MissingHelmet/";

    static readonly Color Coffee = new Color(0.4f, 0.25f, 0.12f);

    public override string Title => "The Missing Helmet";

    public override string Story =>
        "Commander Asha's helmet has vanished! Her space walk is at 11:00, and she can't go without it.\n\nWho took " +
        "it? Find all 3 clues.";

    public override string Question => "Who took Commander Asha's helmet?";

    public override string Culprit => SpacePeople.Dad;

    public override string SolvedText =>
        "Correct! Dad always wanted to be an astronaut. He borrowed the helmet for a photo in front of the Earth! He " +
        "gave it back in time.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SpacePeople.Asha: return "Not Commander Asha! It's her own helmet.";
            case SpacePeople.Meera: return "Not Meera! She doesn't drink coffee.";
            case SpacePeople.Marco: return "Not Chef Marco! He drinks tea, not coffee.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Dad, AtMissionTable),
        new CastSpot(SpacePeople.Asha, AtHelmets),
        new CastSpot(SpacePeople.Meera, AtGreenhouse),
        new CastSpot(SpacePeople.Marco, AtGalley),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SpaceBuilder.Helmets[0].gameObject.SetActive(false); // the commander's helmet (the blue one) is gone

        // What each person says (in SpacePuzzles/Resources/MissingHelmet)
        Say(Person(scene, SpacePeople.Dad), "dad", "A helmet? I've just been enjoying the view. And my coffee. Lovely view.");
        Say(Person(scene, SpacePeople.Asha), "asha", "My helmet! My space walk is at 11:00 and I can't go outside without it!");
        Say(Person(scene, SpacePeople.Meera), "meera", "I've been watering the space tomatoes. They're growing so fast!");
        Say(Person(scene, SpacePeople.Marco), "marco", "I have been making breakfast. Who would take a helmet? It doesn't even fit in the oven!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildCoffeeRingClue();
        BuildDripsClue();
        BuildHelmetClue();
    }

    // Clue 1: a round brown coffee ring on the shelf, where the commander's helmet stood
    static void BuildCoffeeRingClue()
    {
        Vector3 spot = new Vector3(SpaceBuilder.HelmetX[0], SpaceBuilder.HelmetShelfY, SpaceBuilder.HelmetShelfZ);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Coffee Ring", null, spot, new Vector3(0.5f, 0.3f, 0.45f), new Vector3(0f, 0.1f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Ring", new Vector3(0.1f, 0.003f, 0.05f), new Vector3(0.09f, 0.002f, 0.09f), Coffee, clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Coffee Ring Middle", new Vector3(0.1f, 0.004f, 0.05f), new Vector3(0.075f, 0.002f, 0.075f), new Color(0.78f, 0.8f, 0.83f), clue, false, 0.85f);

        ClueBuilder.AddClue(clue.gameObject,
            "The helmet is gone. In its place is a coffee ring from a mug!",
            "Look at the helmet shelf by the airlock.");
    }

    // Clue 2: drips of coffee from the helmet shelf to the observation bench by the window
    static void BuildDripsClue()
    {
        Vector3 from = new Vector3(SpaceBuilder.HelmetX[0], 0.006f, -7.9f), to = new Vector3(0.6f, 0.006f, 5.6f);
        Vector3 middle = new Vector3(1.6f, 0f, -1.2f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Coffee Drips", null, middle, new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.05f, 0f));
        ClueBuilder.CoverTrail(clue, new[] { from, to }, 0.7f); // every footprint/drip along the trail can be clicked
        for (int i = 0; i < 30; i++)
        {
            Vector3 drop = Vector3.Lerp(from, to, i / 29f) + new Vector3(Mathf.Sin(i * 1.4f) * 0.1f, 0f, 0f);
            if (Mathf.Abs(drop.x) < 1.2f && Mathf.Abs(drop.z) < 1.2f) continue; // round the mission table
            Shapes.Part(PrimitiveType.Cylinder, "Coffee Drip", drop, new Vector3(0.045f, 0.002f, 0.04f), Coffee, null, false, 0.6f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Drips of coffee go from the helmet shelf towards the big window.",
            "Look at the floor between the helmet shelf and the window.");
    }

    // Clue 3: the commander's helmet on the observation bench, next to a newspaper
    static void BuildHelmetClue()
    {
        Vector3 seat = SpaceBuilder.ObservationBench + new Vector3(-0.3f, SpaceBuilder.BenchSeatY, 0f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - The Helmet", null, seat, new Vector3(1.2f, 0.45f, 0.5f), new Vector3(0.25f, 0.18f, 0f));
        SpaceProps.Helmet(clue, Vector3.zero, 20f, SpacePeople.CommanderBlue);
        RailwayProps.Newspaper(clue, new Vector3(0.45f, 0.004f, 0f), 180f, "SPACE NEWS");

        ClueBuilder.AddClue(clue.gameObject,
            "The commander's helmet is on the window bench, next to a newspaper. Somebody was posing for a photo!",
            "Look on the bench in front of the big window.");
    }
}
