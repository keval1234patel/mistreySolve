using UnityEngine;

// Space puzzle 14 (medium): Commander Asha's big star map has vanished from the control desk - she needs it to plan
// tonight's star-watching! Meera borrowed it to copy the star patterns into her drawing pad. Five clues:
//   1. the empty map tube on the control desk, labelled STAR MAP
//   2. a trail of little gold glitter stars from the control desk to the sleeping pods
//   3. in Pod 2 (Meera's pod): the star map, unrolled, next to her drawing pad "MY STAR PATTERNS"
//   4. Meera's hand sparkles with gold glitter
//   5. the trick: Dr. Osei's notebook at the telescope: "Must compare these stars with the STAR MAP!"
public class StarMapPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "StarMap/";

    static readonly Color MapBlue = new Color(0.1f, 0.15f, 0.4f);
    static readonly Color Glitter = new Color(1f, 0.82f, 0.25f);

    public override string Title => "The Missing Star Map";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override string Story =>
        "Commander Asha's big STAR MAP has vanished from its tube on the control desk! She needs it to plan tonight's " +
        "star-watching at the big window.\n\n" +
        "Who took the star map? Find all 5 clues - and be careful, one clue might trick you!";

    public override string Question => "Who took the star map?";

    public override string Culprit => SpacePeople.Meera;

    public override string SolvedText =>
        "Correct! Meera borrowed the star map to copy the star patterns into her drawing pad - with gold glitter stars! She gives " +
        "it back, and Commander Asha loves her drawings so much that she pins them up by the window for everyone to see.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SpacePeople.Osei: return "Not Dr. Osei! He WANTED to compare his stars with the map - but he never got it. The map is in somebody's sleeping pod.";
            case SpacePeople.Asha: return "Not Commander Asha! It's her own star map - she's the one looking for it.";
            case SpacePeople.Rohan: return "Not Rohan! He's been in the galley - and there's no glitter on his hands.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Meera, AtRobotDock),
        new CastSpot(SpacePeople.Osei, AtTelescope),
        new CastSpot(SpacePeople.Asha, AtControlDesk),
        new CastSpot(SpacePeople.Rohan, AtGalley),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in SpacePuzzles/Resources/StarMap)
        Say(Person(scene, SpacePeople.Meera), "meera", "Stars are SO beautiful. I've been drawing all morning. Do you like glitter?");
        Say(Person(scene, SpacePeople.Osei), "osei", "A star map? I would love to look at it. I need it for my telescope work!");
        Say(Person(scene, SpacePeople.Asha), "asha", "My star map was in its tube this morning. Tonight we were going to find the Great Bear!");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "Maps are boring. Unless they're treasure maps!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildEmptyTubeClue();
        BuildGlitterTrailClue();
        BuildPodClue();
        BuildGlitterHandClue(scene);
        BuildNotebookClue();
    }

    // Clue 1: the empty map tube on the control desk, labelled STAR MAP
    static void BuildEmptyTubeClue()
    {
        Vector3 spot = SpaceBuilder.ControlDeskTop + new Vector3(-1.9f, 0.04f, -0.35f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Map Tube", null, spot, new Vector3(0.5f, 0.3f, 0.35f), new Vector3(0f, 0.08f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Map Tube", new Vector3(0f, 0.06f, 0f), new Vector3(0.12f, 0.2f, 0.12f), MapBlue * 1.6f, new Vector3(0f, 0f, 90f), clue, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Tube End Open", new Vector3(0.205f, 0.06f, 0f), new Vector3(0.1f, 0.004f, 0.1f), Color.black, new Vector3(0f, 0f, 90f), clue, false, 0.3f);
        Transform label = SchoolProps.OnSurface(clue, "Tube Label", new Vector3(0f, 0.06f, -0.062f), Vector3.back);
        SchoolProps.Write(label, "STAR MAP", Vector2.zero, 0.03f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "The map tube marked STAR MAP is lying open on the control desk - and it's EMPTY!",
            "Look on the control desk.");
    }

    // Clue 2: a trail of little gold glitter stars from the control desk to the sleeping pods
    static void BuildGlitterTrailClue()
    {
        Vector3[] path = { new Vector3(-9.0f, 0.006f, 6.4f), new Vector3(-4.0f, 0.006f, 0.8f), new Vector3(9.9f, 0.006f, -7.2f) };
        Transform clue = ClueBuilder.MakeClueArea("Clue - Glitter Trail", null, new Vector3(-4.0f, 0f, 0.8f), new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.05f, 0f));
        ClueBuilder.CoverTrail(clue, path, 0.8f); // every footprint/drip along the trail can be clicked
        for (int leg = 0; leg < 2; leg++)
            for (int i = 0; i < 20; i++)
            {
                Vector3 p = Vector3.Lerp(path[leg], path[leg + 1], i / 20f) + new Vector3(Mathf.Sin(i * 2.1f) * 0.15f, 0f, 0f);
                GameObject star = Shapes.Part(PrimitiveType.Sphere, "Glitter Star", p, new Vector3(0.035f, 0.004f, 0.035f), Glitter, null, false, 0.95f);
                Shapes.Glow(star, Glitter * 0.4f);
            }

        ClueBuilder.AddClue(clue.gameObject,
            "Tiny GOLD GLITTER STARS sparkle on the floor! They start at the control desk and go right across the hall... to the sleeping pods.",
            "Look at the floor between the control desk and the sleeping pods.");
    }

    // Clue 3: in Pod 2 (Meera's pod): the star map unrolled, with her drawing pad of glittery star patterns
    static void BuildPodClue()
    {
        Transform name = SchoolProps.OnSurface(null, "Pod Name", new Vector3(SpaceBuilder.PodX[1], 1.95f, -7.59f), Vector3.forward);
        SchoolProps.Write(name, "MEERA", Vector2.zero, 0.1f, new Color(0.85f, 0.25f, 0.55f));
        Vector3 bed = SpaceBuilder.PodMattress(1);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Map in the Pod", null, bed + new Vector3(0.15f, 0f, 0.35f), new Vector3(1.1f, 0.3f, 0.6f), new Vector3(0f, 0.08f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Star Map Paper", new Vector3(-0.2f, 0.004f, 0f), new Vector3(0.5f, 0.004f, 0.35f), MapBlue, clue, false, 0.3f);
        for (int i = 0; i < 9; i++)
        {
            GameObject s = Shapes.Part(PrimitiveType.Sphere, "Map Star", new Vector3(-0.4f + (i % 5) * 0.1f, 0.008f, -0.12f + (i / 5) * 0.15f + (i % 2) * 0.04f), Vector3.one * 0.015f, Color.white, clue, false, 0.8f);
            Shapes.Glow(s, new Color(0.5f, 0.5f, 0.5f));
        }
        SchoolProps.Note(clue, new Vector3(0.28f, 0.004f, 0f), 0f, new Vector2(0.22f, 0.26f), "MY STAR\nPATTERNS\nby Meera", 0.022f, new Color(0.85f, 0.25f, 0.55f));
        SchoolProps.Blobs(clue, new Vector3(0.28f, 0.01f, -0.06f), new Vector3(0.15f, 0.003f, 0.1f), 8, 0.012f, Glitter, 0.95f, 501);

        ClueBuilder.AddClue(clue.gameObject,
            "In POD 2 - Meera's pod: the STAR MAP, unrolled - and a drawing pad called \"MY STAR PATTERNS by Meera\", covered in gold glitter!",
            "Look inside the sleeping pods.");
    }

    // Clue 4: gold glitter on Meera's hand
    static void BuildGlitterHandClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, SpacePeople.Meera, "Clue - Glittery Hand", Glitter, 510);
        ClueBuilder.AddClue(clue.gameObject,
            "Meera's hand sparkles with GOLD GLITTER - just like the little glitter stars on the floor!",
            "Look at everyone's hands.");
    }

    // Clue 5 (the trick): Dr. Osei's notebook at the telescope
    static void BuildNotebookClue()
    {
        Vector3 spot = SpaceBuilder.TelescopeSpot + new Vector3(-0.6f, 0f, -0.3f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Osei's Notebook", null, spot, new Vector3(0.45f, 0.25f, 0.45f), new Vector3(0f, 0.06f, 0f));
        SchoolProps.Note(clue, new Vector3(0f, 0.006f, 0f), 0f, new Vector2(0.24f, 0.28f), "TELESCOPE NOTES\nStar 1... Star 2...\nMust compare these\nstars with the\nSTAR MAP! - Dr. O", 0.017f, SpacePeople.ScienceOrange * 0.8f);

        ClueBuilder.AddClue(clue.gameObject,
            "Dr. Osei's notebook, by the telescope: \"TELESCOPE NOTES... Must compare these stars with the STAR MAP!\" Did he take it...? (Wanting to see the map isn't the same as taking it. Where is the map NOW?)",
            "Look on the floor by the telescope.");
    }
}
