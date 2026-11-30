using UnityEngine;

// Party puzzle 9 (hard): Dad's special present for Meera vanished from the presents table.
// Dad hid it himself, behind the big flower pot outside, for a treasure hunt! Five clues:
//   1. the party photos: the present is there at 5:00 and gone at 5:30 (times)
//   2. Dad's camera: no photos between 5:02 and 5:24 - but he says he took photos "every single minute"
//   3. the trick: sticky icing fingerprints on the presents table (Rohan's - he only wanted the cake)
//   4. the present's gift tag, lying in the front garden: "Love, Dad"
//   5. a treasure-hunt map in Dad's writing, leading to the big flower pot
// "Ask again": once the map is found, Dad owns up with a smile.
public class MissingPresentPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "MissingPresent/";

    public override string Title => "The Missing Birthday Present";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "Dad's big, special present for Meera has vanished from the presents table! Meera is nearly in tears.\n\n" +
        "Who took it? Find all 5 clues, and look carefully at the times!";

    public override string Question => "Who took the special present?";

    public override string Culprit => PartyPeople.Dad;

    public override string SolvedText =>
        "Correct! Dad took his own present! Between 5:02 and 5:24 - when he said he was taking photos - he hid it behind " +
        "the big flower pot outside and drew a treasure map, so Meera could have a birthday treasure hunt!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Rohan: return "Not Rohan! He only made the table sticky. The present went out of the front door - and the map is in Dad's writing.";
            case PartyPeople.Meera: return "Not Meera! It's her own present - she's been looking for it everywhere!";
            case PartyPeople.Mom: return "Not Mom! She counted the presents at 5:00. Look at the times on Dad's camera.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Dad, ByTheCake),
        new CastSpot(PartyPeople.Rohan, BehindTheChairs),
        new CastSpot(PartyPeople.Meera, ByTheTv),
        new CastSpot(PartyPeople.Mom, DiningByWindow),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        PartyBuilder.BigPresent.gameObject.SetActive(false); // the special present has gone from the table

        // ...it is outside, hidden behind the big flower pot (the end of the treasure hunt)
        PartyProps.Present(null, PartyBuilder.BigPotSpot + new Vector3(0.15f, 0f, 0.5f), new Vector3(0.34f, 0.32f, 0.34f), new Color(0.95f, 0.85f, 0.3f), new Color(0.85f, 0.1f, 0.2f), 20f);

        // What each person says (in PartyPuzzles/Resources/MissingPresent)
        SuspectNPC dad = Person(scene, PartyPeople.Dad);
        Say(dad, "dad", "I've been taking photos all the time! Every single minute!");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "I didn't touch any present! Okay, I touched the table. It was already sticky!");
        Say(Person(scene, PartyPeople.Meera), "meera", "Dad promised me a really special present. Now it's gone!");
        Say(Person(scene, PartyPeople.Mom), "mom", "At five o'clock, all the presents were on the table. I counted them!");

        // The 5 clues (the Hints panel lists them in this order)
        PhotoBoardClue();
        BuildCameraClue();
        BuildStickyTableClue();
        BuildGiftTagClue();
        ClueObject map = BuildMapClue();

        // "Ask again": once the map is found, Dad owns up
        SayAgain(dad, map, "dad_again", "Ha! You caught me! I hid it for a treasure hunt. Follow the map, Meera!");
    }

    // Clue 1: the party photos with times: the big present is there at 5:00 and gone at 5:30
    static void PhotoBoardClue()
    {
        Transform clue = PhotoBoard("Clue - Party Photos", new[] { ("4:50", "party"), ("5:00", "presents"), ("5:30", "presents gap"), ("5:40", "party") });
        ClueBuilder.AddClue(clue.gameObject,
            "The party photos have times on them. At 5:00 the big present is on the presents table - but in the 5:30 photo, it's gone!",
            "There are photos on the wall by the archway. Look at the times.");
    }

    // Clue 2: Dad's camera on the sideboard, showing the times of its photos - with a gap from 5:02 to 5:24
    static void BuildCameraClue()
    {
        Vector3 spot = PartyBuilder.SideboardTop + new Vector3(0.25f, 0f, -0.1f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Dad's Camera", null, spot, new Vector3(0.3f, 0.2f, 0.25f), new Vector3(0f, 0.06f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Camera Body", new Vector3(0f, 0.05f, 0f), new Vector3(0.15f, 0.1f, 0.07f), new Color(0.1f, 0.1f, 0.12f), clue, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Camera Lens", new Vector3(0f, 0.05f, 0.05f), new Vector3(0.07f, 0.03f, 0.07f), new Color(0.2f, 0.2f, 0.22f), new Vector3(90f, 0f, 0f), clue, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Camera Strap Tag", new Vector3(-0.08f, 0.09f, 0f), new Vector3(0.02f, 0.03f, 0.04f), new Color(0.3f, 0.55f, 0.38f), clue, false);
        GameObject screen = Shapes.Part(PrimitiveType.Cube, "Camera Screen", new Vector3(0f, 0.05f, -0.036f), new Vector3(0.11f, 0.075f, 0.002f), new Color(0.2f, 0.35f, 0.55f), clue, false, 0.9f);
        Shapes.Glow(screen, new Color(0.1f, 0.16f, 0.25f));
        Transform words = SchoolProps.OnSurface(clue, "Camera Screen Words", new Vector3(0f, 0.05f, -0.037f), Vector3.back);
        SchoolProps.Write(words, "DAD'S CAMERA\n4:58  5:00  5:02\n5:24  5:30  5:40", Vector2.zero, 0.009f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "Dad's camera shows the times of all its photos: 4:58, 5:00, 5:02... then nothing until 5:24! Dad took NO photos for 22 minutes - just when the present vanished.",
            "Dad says he was taking photos all the time. Check his camera.");
    }

    // Clue 3 (the trick): sticky pink icing fingerprints on the edge of the presents table
    static void BuildStickyTableClue()
    {
        Vector3 spot = PartyBuilder.PresentsTableTop + new Vector3(-0.34f, 0.002f, 0.1f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Sticky Fingerprints", null, spot, new Vector3(0.18f, 0.1f, 0.35f), new Vector3(0f, 0.02f, 0f));
        for (int i = 0; i < 4; i++)
            Shapes.Part(PrimitiveType.Sphere, "Icing Fingerprint", new Vector3(0.02f, 0.001f, -0.1f + i * 0.06f), new Vector3(0.022f, 0.003f, 0.03f), PartyProps.IcingPink, clue, false, 0.8f);

        ClueBuilder.AddClue(clue.gameObject,
            "There are sticky pink icing fingerprints on the edge of the presents table. Somebody with cakey fingers was here...",
            "Look at the edge of the presents table. Is it sticky?");
    }

    // Clue 4: the present's gift tag, fallen on the garden path: "To Meera, Love Dad"
    static void BuildGiftTagClue()
    {
        Vector3 spot = new Vector3(PartyBuilder.FrontDoorX + 0.75f, 0.03f, -3.4f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Gift Tag", null, spot, new Vector3(0.3f, 0.1f, 0.3f), new Vector3(0f, 0.02f, 0f));
        PartyProps.GiftTag(clue, Vector3.zero, 0f, "To Meera\nLove, Dad");
        Shapes.Part(PrimitiveType.Cube, "Tag Ribbon", new Vector3(-0.06f, 0.002f, 0.01f), new Vector3(0.06f, 0.002f, 0.008f), new Color(0.85f, 0.1f, 0.2f), new Vector3(0f, 30f, 0f), clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "A gift tag with a red ribbon is lying in the front garden: \"To Meera, Love, Dad\". It came off Dad's present - so the present went OUTSIDE!",
            "Has anything been dropped outside the front door?");
    }

    // Clue 5: the treasure-hunt map on the presents table, where the big present was, in Dad's writing
    static ClueObject BuildMapClue()
    {
        Vector3 spot = PartyBuilder.PresentsTableTop + new Vector3(0f, 0.002f, -0.12f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Treasure Map", null, spot, new Vector3(0.36f, 0.1f, 0.36f), new Vector3(0f, 0.02f, 0f));
        Transform map = SchoolProps.Note(clue, Vector3.zero, -90f, new Vector2(0.28f, 0.24f), "", 0.012f, SchoolProps.Ink);
        Color pen = new Color(0.55f, 0.3f, 0.12f);
        SchoolProps.Write(map, "MEERA'S TREASURE HUNT!", new Vector2(0f, 0.095f), 0.016f, new Color(0.75f, 0.15f, 0.2f));
        SchoolProps.Write(map, "Out of the front door,\n10 steps to the big pot...\nLook behind it!\n- Dad", new Vector2(-0.03f, 0.01f), 0.012f, pen);
        for (int i = 0; i < 5; i++) // a dotted path to a big red X
            SchoolProps.Line(map, new Vector2(-0.11f + i * 0.04f, -0.08f + (i % 2) * 0.012f), new Vector2(-0.095f + i * 0.04f, -0.075f + (i % 2) * 0.012f), 0.004f, pen, 0.001f);
        SchoolProps.Line(map, new Vector2(0.09f, -0.1f), new Vector2(0.12f, -0.07f), 0.008f, new Color(0.85f, 0.1f, 0.1f), 0.001f);
        SchoolProps.Line(map, new Vector2(0.09f, -0.07f), new Vector2(0.12f, -0.1f), 0.008f, new Color(0.85f, 0.1f, 0.1f), 0.001f);

        return ClueBuilder.AddClue(clue.gameObject,
            "A treasure map is lying where the big present used to be: \"MEERA'S TREASURE HUNT! Out of the front door, 10 steps to the big pot... Look behind it! - Dad\"",
            "Something was left where the big present was. Look at the presents table.");
    }
}
