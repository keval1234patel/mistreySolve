using UnityEngine;

// Space puzzle 1 (easy): Dr. Osei's precious moon rock has vanished from its glass case! Meera borrowed it to study it
// with her magnifying glass in her sleeping pod. Three clues: the empty case with a small fingerprint on the glass,
// a trail of grey moon dust from the lab to the sleeping pods, and the moon rock in Pod 2 (Meera's pod) next to a
// magnifying glass and a notebook "MY MOON ROCK STUDY".
public class MissingMoonRockPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "MissingMoonRock/";

    public override string Title => "The Missing Moon Rock";

    public override string Story =>
        "Dr. Osei's moon rock - a real piece of the Moon! - has vanished from its glass case in the science lab. It's very old and " +
        "very precious.\n\n" +
        "Who took the moon rock? Find all 3 clues.";

    public override string Question => "Who took the moon rock?";

    public override string Culprit => SpacePeople.Meera;

    public override string SolvedText =>
        "Correct! Meera borrowed the moon rock to study it under her magnifying glass in her sleeping pod - she wanted to find out " +
        "what the Moon is made of. She gives it straight back, and Dr. Osei is so impressed by her notes that he makes her his " +
        "assistant scientist for the day!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case SpacePeople.Osei: return "Not Dr. Osei! It's his own moon rock - and he's the one who's lost it.";
            case SpacePeople.Rohan: return "Not Rohan! He's been in the galley looking for snacks - and the moon dust trail goes to POD 2, not his pod.";
            case SpacePeople.Dadi: return "Not Dadi! She's been watching the Earth from the window all morning.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Meera, AtMissionTable),
        new CastSpot(SpacePeople.Osei, AtLab),
        new CastSpot(SpacePeople.Rohan, AtGalley),
        new CastSpot(SpacePeople.Dadi, AtWindow),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SpaceBuilder.MoonRock.gameObject.SetActive(false); // the case is empty

        // What each person says (in SpacePuzzles/Resources/MissingMoonRock)
        Say(Person(scene, SpacePeople.Meera), "meera", "I've been studying in my pod all morning. Science is SO interesting!");
        Say(Person(scene, SpacePeople.Osei), "osei", "My moon rock! It was in its case this morning. It's billions of years old!");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "Moon rocks are boring. I've been looking for snacks in the galley.");
        Say(Person(scene, SpacePeople.Dadi), "dadi", "A rock from the Moon? In my day, we just looked at the Moon from the roof!");

        // The 3 clues (the Hints panel lists them in this order)
        BuildEmptyCaseClue();
        BuildDustTrailClue();
        BuildPodClue();
    }

    // Clue 1: the empty glass case, with a small fingerprint on the glass
    static void BuildEmptyCaseClue()
    {
        Vector3 c = SpaceBuilder.MoonRockCaseSpot;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Empty Case", null, c + new Vector3(0f, 0.28f, 0f), new Vector3(0.5f, 0.5f, 0.5f), Vector3.zero);
        Transform glass = SchoolProps.OnSurface(clue, "Fingerprint", new Vector3(0.05f, 0.02f, 0.202f), Vector3.forward);
        SpaceProps.DustSmudge(glass, Vector2.zero, 0.025f);
        SpaceProps.DustSmudge(glass, new Vector2(0.03f, 0.03f), 0.018f);

        ClueBuilder.AddClue(clue.gameObject,
            "The moon rock's glass case is EMPTY! There's a SMALL grey fingerprint on the glass - a child-sized finger, covered in moon dust.",
            "Look at the glass case on the lab bench.");
    }

    // Clue 2: small, dusty footprints of dark moon dust, from the lab, across the hall, to the sleeping pods.
    // They are a darker grey than the floor (so they stand out), with puffs of dust beside them, and every footprint
    // along the whole trail can be clicked.
    static readonly Color DarkDust = new Color(0.32f, 0.32f, 0.34f);
    const float DustPrintLength = 0.2f, DustPrintWidth = 0.08f;  // child-sized footprints
    const int PrintsPerLeg = 12;

    static void BuildDustTrailClue()
    {
        Vector3[] path = { new Vector3(-8.0f, 0f, -7.3f), new Vector3(0f, 0f, -5.6f), new Vector3(9.9f, 0f, -7.2f) };
        Transform clue = ClueBuilder.MakeClueArea("Clue - Moon Dust Trail", null, path[1], new Vector3(1f, 0.2f, 1f), new Vector3(0f, 0.1f, 0f));
        ClueBuilder.CoverTrail(clue, path, 0.8f); // every footprint/drip along the trail can be clicked
        for (int leg = 0; leg < 2; leg++)
        {
            CarnivalProps.FootPrints(null, path[leg], path[leg + 1], PrintsPerLeg, DustPrintLength, DustPrintWidth, DarkDust);
            for (int i = 0; i < PrintsPerLeg; i++) // little puffs of dust beside the prints
            {
                Vector3 p = Vector3.Lerp(path[leg], path[leg + 1], (i + 0.5f) / PrintsPerLeg) + new Vector3(0f, 0.004f, Mathf.Sin(i * 1.9f) * 0.25f);
                Shapes.Part(PrimitiveType.Sphere, "Moon Dust", p, new Vector3(0.12f, 0.006f, 0.09f), DarkDust * 1.2f, null, false, 0.1f);
            }
        }

        // Then the same small feet walk out of the pods again, towards the middle of the hall (where Meera is now) -
        // but the moon dust is rubbing off the shoes, so each pair of prints is fainter, until they fade away completely
        Vector3 fadeEnd = new Vector3(3.4f, 0f, -2.2f);
        Color floor = new Color(0.62f, 0.64f, 0.68f);
        for (int pair = 0; pair < FadingPairs; pair++)
        {
            Vector3 a = Vector3.Lerp(path[2], fadeEnd, pair / (float)FadingPairs);
            Vector3 b = Vector3.Lerp(path[2], fadeEnd, (pair + 1) / (float)FadingPairs);
            Color faded = Color.Lerp(DarkDust, floor, (pair + 1) / (FadingPairs + 1f));
            CarnivalProps.FootPrints(null, a, b, 2, DustPrintLength, DustPrintWidth, faded);
        }
        ClueBuilder.CoverTrail(clue, new[] { path[2], fadeEnd }, 0.8f);

        ClueBuilder.AddClue(clue.gameObject,
            "SMALL DUSTY FOOTPRINTS of dark grey MOON DUST! They start at the science lab and walk all the way across the hall to the " +
            "sleeping pods. Then they come back OUT of the pods and walk towards the middle of the hall - getting fainter and fainter, " +
            "as the dust rubs off the shoes.",
            "Look at the floor between the science lab and the sleeping pods - you'll see little dusty footprints.");
    }

    const int FadingPairs = 5;   // pairs of prints walking away from the pods, each pair fainter than the last

    // Clue 3: in Pod 2 (Meera's pod): the moon rock, a magnifying glass and a notebook "MY MOON ROCK STUDY by Meera"
    static void BuildPodClue()
    {
        Vector3 bed = SpaceBuilder.PodMattress(1);
        Transform name = SchoolProps.OnSurface(null, "Pod Name", new Vector3(SpaceBuilder.PodX[1], 1.95f, -7.59f), Vector3.forward);
        SchoolProps.Write(name, "MEERA", Vector2.zero, 0.1f, new Color(0.85f, 0.25f, 0.55f));

        Transform clue = ClueBuilder.MakeClueArea("Clue - Rock in the Pod", null, bed + new Vector3(0.2f, 0f, 0.4f), new Vector3(1.0f, 0.35f, 0.6f), new Vector3(0f, 0.12f, 0f));
        SpaceProps.MoonRock(clue, new Vector3(-0.2f, 0f, 0f), 0.16f);
        Shapes.Part(PrimitiveType.Cylinder, "Magnifier Glass", new Vector3(0.1f, 0.01f, 0f), new Vector3(0.1f, 0.005f, 0.1f), new Color(0.8f, 0.9f, 1f), clue, false, 0.95f);
        Shapes.Part(PrimitiveType.Cube, "Magnifier Handle", new Vector3(0.2f, 0.01f, 0.03f), new Vector3(0.1f, 0.012f, 0.02f), new Color(0.2f, 0.2f, 0.25f), new Vector3(0f, -20f, 0f), clue, false, 0.5f);
        SchoolProps.Note(clue, new Vector3(0.32f, 0.004f, -0.05f), 0f, new Vector2(0.2f, 0.24f), "MY MOON ROCK\nSTUDY\nby Meera\n- grey\n- bumpy!", 0.02f, new Color(0.85f, 0.25f, 0.55f));

        ClueBuilder.AddClue(clue.gameObject,
            "In POD 2 - Meera's pod: the MOON ROCK, a magnifying glass, and a notebook: \"MY MOON ROCK STUDY by Meera - grey, bumpy!\"",
            "Look inside the sleeping pods.");
    }
}
