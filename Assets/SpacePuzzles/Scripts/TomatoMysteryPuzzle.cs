using UnityEngine;

// Space puzzle 8 (easy): the space tomatoes - the first tomatoes ever grown on Star Base Seven - have been picked before
// Dr. Osei could measure them! Chef Marco picked them for his famous space salad. Three clues: neatly snipped stems on
// the tomato plants, drips of tomato juice going east to the galley, and a big salad bowl full of space tomatoes on
// Chef Marco's counter.
public class TomatoMysteryPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "TomatoMystery/";

    static readonly Color Stem = new Color(0.35f, 0.55f, 0.25f);

    public override string Title => "The Great Tomato Mystery";

    public override string Story =>
        "The first space tomatoes were ready for Dr. Osei to measure. But this morning, every one has been " +
        "picked!\n\nWho picked them? Find all 3 clues.";

    public override string Question => "Who picked the space tomatoes?";

    public override string Culprit => SpacePeople.Marco;

    public override string SolvedText =>
        "Correct! Chef Marco couldn't resist the ripe tomatoes. He picked them all for his space salad! Then he and " +
        "Dr. Osei measured them together.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SpacePeople.Osei: return "Not Dr. Osei! He wanted to measure them.";
            case SpacePeople.Mom: return "Not Mom! She was in the pods, and the juice drips go to the galley.";
            case SpacePeople.Rohan: return "Not Rohan! He doesn't like tomatoes, and the stems were cut with scissors.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Marco, AtDiningTable),
        new CastSpot(SpacePeople.Osei, AtGreenhouse),
        new CastSpot(SpacePeople.Mom, AtPods),
        new CastSpot(SpacePeople.Rohan, AtWindow),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The tomato plants have no tomatoes left
        foreach (Transform plant in SpaceBuilder.TomatoPlants)
            foreach (Transform part in plant)
                if (part.name == "Tomato") part.gameObject.SetActive(false);

        // What each person says (in SpacePuzzles/Resources/TomatoMystery)
        Say(Person(scene, SpacePeople.Marco), "marco", "Tomatoes? Me? I have been cooking a very special lunch. You will love it!");
        Say(Person(scene, SpacePeople.Osei), "osei", "My space tomatoes! I was going to measure them today. They were the first ever grown up here!");
        Say(Person(scene, SpacePeople.Mom), "mom", "I've been unpacking in the sleeping pods. I didn't see anyone in the garden.");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "Tomatoes? Yuck! I'd never pick a tomato!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildStemsClue();
        BuildJuiceClue();
        BuildSaladClue();
    }

    // Clue 1: neatly snipped stems on the tomato plants
    static void BuildStemsClue()
    {
        Vector3 plant = SpaceBuilder.TomatoSpots[1];
        Transform clue = ClueBuilder.MakeClueArea("Clue - Snipped Stems", null, plant, new Vector3(0.7f, 0.8f, 0.7f), new Vector3(0f, 0.4f, 0f));
        // All three plants were picked, so every plant has snipped stems, and clicking any of them finds this clue
        // (the middle plant has the clue's own click box; the other two get one each, as children of the clue)
        foreach (Vector3 spot in SpaceBuilder.TomatoSpots)
        {
            Vector3 here = spot - plant; // this plant, in the clue's space
            if (here.sqrMagnitude > 0.0001f)
            {
                Transform extra = new GameObject("Snipped Stems Click Area").transform;
                extra.SetParent(clue, false);
                extra.localPosition = here;
                BoxCollider box = extra.gameObject.AddComponent<BoxCollider>();
                box.size = new Vector3(0.7f, 0.8f, 0.7f);
                box.center = new Vector3(0f, 0.4f, 0f);
            }
            for (int i = 0; i < 4; i++)
            {
                Vector3 stub = here + Quaternion.Euler(0f, i * 90f + 20f, 0f) * new Vector3(0f, 0.47f, 0.17f);
                PlacePlants.BuildStalk(clue, here + new Vector3(0f, 0.53f, 0f), stub + new Vector3(0f, 0.04f, 0f), 0.006f);
                Shapes.Part(PrimitiveType.Cylinder, "Snipped Stem", stub, new Vector3(0.025f, 0.045f, 0.025f), Stem, clue, false, 0.2f);
                Shapes.Part(PrimitiveType.Cylinder, "Cut End", stub + new Vector3(0f, -0.046f, 0f), new Vector3(0.028f, 0.004f, 0.028f), new Color(0.92f, 0.95f, 0.7f), clue, false, 0.4f); // pale, freshly cut
            }
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Every tomato is gone! The stems were cut neatly with kitchen scissors.",
            "Look at the tomato plants in the space garden.");
    }

    // Clue 2: drips of red tomato juice, going east from the garden to the galley
    static void BuildJuiceClue()
    {
        Vector3 from = new Vector3(-11.8f, 0.006f, 0.4f), to = new Vector3(12.4f, 0.006f, -1.6f);
        Vector3 middle = new Vector3(-4.0f, 0f, -0.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Tomato Juice", null, middle, new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.05f, 0f));
        // (the drips go round the south side of the mission table)
        ClueBuilder.CoverTrail(clue, new[] { from, new Vector3(-1.4f, 0f, -1.8f), new Vector3(1.4f, 0f, -1.95f), to }, 0.9f); // every footprint/drip along the trail can be clicked
        for (int i = 0; i < 40; i++)
        {
            Vector3 drop = Vector3.Lerp(from, to, i / 39f) + new Vector3(0f, 0f, Mathf.Sin(i * 1.3f) * 0.12f);
            if (Mathf.Abs(drop.x) < 1.2f && Mathf.Abs(drop.z) < 1.2f) drop.z -= 1.3f; // round the mission table
            Shapes.Part(PrimitiveType.Cylinder, "Tomato Drip", drop, new Vector3(0.045f, 0.002f, 0.04f), SpaceProps.TomatoRed * 0.9f, null, false, 0.6f);
        }

        ClueBuilder.AddClue(clue.gameObject,
            "Drips of tomato juice go from the space garden to the galley!",
            "Look at the floor between the garden and the galley.");
    }

    // Clue 3: a big salad bowl full of space tomatoes, and a pair of kitchen scissors, on Chef Marco's counter
    static void BuildSaladClue()
    {
        Vector3 spot = SpaceBuilder.GalleyTop(-1.8f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Salad Bowl", null, spot, new Vector3(0.6f, 0.4f, 0.7f), new Vector3(0f, 0.12f, 0f));
        Shapes.Part(PrimitiveType.Sphere, "Salad Bowl", new Vector3(0f, 0.06f, 0f), new Vector3(0.4f, 0.16f, 0.4f), new Color(0.95f, 0.95f, 0.95f), clue, false, 0.6f);
        SchoolProps.Blobs(clue, new Vector3(0f, 0.13f, 0f), new Vector3(0.28f, 0.03f, 0.28f), 8, 0.06f, SpaceProps.LeafGreen, 0.3f, 401);
        for (int i = 0; i < 7; i++)
            Shapes.Part(PrimitiveType.Sphere, "Tomato", Quaternion.Euler(0f, i * 51f, 0f) * new Vector3(0f, 0.15f, 0.09f), Vector3.one * 0.07f, SpaceProps.TomatoRed, clue, false, 0.7f);
        CarnivalProps.Scissors(clue, new Vector3(0f, 0.005f, -0.28f), 30f, new Color(0.2f, 0.55f, 0.35f));

        ClueBuilder.AddClue(clue.gameObject,
            "On Chef Marco's counter: a bowl of space tomatoes, and green kitchen scissors!",
            "Look on Chef Marco's counter.");
    }
}
