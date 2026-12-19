using UnityEngine;

// Museum puzzle 18 (hard): the dinosaur egg is missing from its nest next to Rexy! Rohan wanted to hatch it and keep
// a baby dinosaur as a pet, so he wrapped it in a blanket on the gallery bench. Five clues, and the times matter:
//   1. the empty nest on Rexy's platform
//   2. Mr. Das's logbook: "10:00 egg is safe / 11:00 egg GONE!"
//   3. a sign on the cafe counter: "CAFE CLOSED 10:00 to 11:00" (Rohan says he was eating cake there then)
//   4. the egg, wrapped in a blanket on the gallery bench, with a note: "HATCH SOON, BABY DINO!"
//   5. the trick: Meera has an egg too - but it's a little chocolate egg in shiny paper
// "Ask again": once the cafe sign is found, Rohan owns up.
public class DinoEggPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "DinoEgg/";

    public override string Title => "The Missing Dinosaur Egg";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Hard;

    public override string Story =>
        "The dinosaur egg is missing from its nest next to Rexy! Mr. Das checks it every hour.\n\nWho took the egg? " +
        "Find all 5 clues and check the times. One clue may trick you!";

    public override string Question => "Who took the dinosaur egg?";

    public override string Culprit => MuseumPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan wanted to hatch the egg and keep a baby dinosaur as a pet! But it's a stone egg, millions of " +
        "years old. It's back in its nest now.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case MuseumPeople.Meera: return "Not Meera! Her egg is a little chocolate egg from the gift shop.";
            case MuseumPeople.Das: return "Not Mr. Das! He checks the egg every hour, and he told us it was gone.";
            case MuseumPeople.Mom: return "Not Mom! Who says he was at the cafe, when the cafe was closed?";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        DasAtDesk,
        new CastSpot(MuseumPeople.Rohan, AtCafeCounter),
        new CastSpot(MuseumPeople.Meera, AtInfoDesk),
        new CastSpot(MuseumPeople.Mom, AtJewels),
    };

    // Set up the museum for this puzzle
    public override void Build(PuzzleScene scene)
    {
        MuseumBuilder.GuardClock.Set(11, 15);

        // What each person says (in MuseumPuzzles/Resources/DinoEgg)
        SuspectNPC rohan = Person(scene, MuseumPeople.Rohan);
        Say(Person(scene, MuseumPeople.Das), "das", "I check the egg every hour. At 10:00 it was in its nest. At 11:00 it was gone!");
        Say(rohan, "rohan", "I was at the cafe from 10:00 to 11:00, eating cake. Yes. Lots and lots of cake.");
        Say(Person(scene, MuseumPeople.Meera), "meera", "I bought a chocolate egg at the gift shop. Do you want to see it?");
        Say(Person(scene, MuseumPeople.Mom), "mom", "I've been looking at the crowns all morning. They're so shiny!");

        // The 5 clues (the Hints panel lists them in this order)
        BuildNestClue();
        BuildLogbookClue();
        ClueObject cafeSign = BuildCafeSignClue();
        BuildBlanketClue();
        BuildChocolateEggClue(scene);

        // "Ask again": once the cafe sign is found, Rohan owns up
        SayAgain(rohan, cafeSign, "rohan_again", "Oh no, the cafe was closed! OK, it was me. I wanted to hatch a baby dinosaur!");
    }

    // Clue 1: the empty nest on Rexy's platform
    static void BuildNestClue()
    {
        MuseumBuilder.DinoEgg.SetActive(false);
        Transform clue = ClueAt("Clue - Empty Nest", MuseumBuilder.NestSpot, new Vector3(0.8f, 0.4f, 0.8f));

        ClueBuilder.AddClue(clue.gameObject,
            "The nest is empty! The dinosaur egg is gone.",
            "Look at the nest on Rexy's platform.");
    }

    // Clue 2: Mr. Das's logbook on his desk
    static void BuildLogbookClue()
    {
        Transform clue = ClueAt("Clue - Logbook", MuseumBuilder.GuardDeskTop + new Vector3(-0.1f, 0f, 0.12f), new Vector3(0.7f, 0.4f, 0.5f));
        SchoolProps.OpenBook(clue, new Vector3(0f, 0.004f, 0f), 180f, MuseumPeople.GuardNavy, new[] { "EGG CHECK", "", "10:00 egg", "is safe", "", "11:00 egg", "GONE!" }, 0.02f, SchoolProps.Ink, 0.16f, 0.24f);

        ClueBuilder.AddClue(clue.gameObject,
            "Mr. Das's logbook says: 10:00 egg is safe. 11:00 egg GONE! So it was taken between 10:00 and 11:00.",
            "Look on the guard's desk by the doors.");
    }

    // Clue 3: a CLOSED sign on the cafe counter
    static ClueObject BuildCafeSignClue()
    {
        Transform clue = ClueAt("Clue - Cafe Sign", MuseumBuilder.CafeCounterTop + new Vector3(0f, 0f, -0.3f), new Vector3(0.6f, 0.55f, 0.6f));
        Transform sign = CarnivalProps.Sign(clue, new Vector3(0f, 0.2f, 0f), Vector3.right, new Vector2(0.42f, 0.3f), "", new Color(0.85f, 0.15f, 0.15f), Color.white, 0.05f);
        SchoolProps.Write(sign, "CAFE CLOSED\n10:00 to 11:00", Vector2.zero, 0.042f, Color.white);
        Shapes.Part(PrimitiveType.Cube, "Sign Stand", new Vector3(0.02f, 0.02f, 0f), new Vector3(0.12f, 0.04f, 0.26f), new Color(0.3f, 0.3f, 0.32f), clue, false, 0.5f);

        return ClueBuilder.AddClue(clue.gameObject,
            "A sign on the cafe counter: CAFE CLOSED 10:00 to 11:00. Nobody could eat cake there then!",
            "Look on the cafe counter.");
    }

    // Clue 4: the egg, wrapped in a blanket on the gallery bench, with a note
    static void BuildBlanketClue()
    {
        Transform clue = ClueAt("Clue - Egg in a Blanket", OnBench(MuseumBuilder.GalleryBench, Vector3.zero), new Vector3(0.7f, 0.55f, 0.9f));
        Color blanket = new Color(0.4f, 0.7f, 0.95f);
        Shapes.Part(PrimitiveType.Sphere, "Blanket", new Vector3(0f, 0.06f, 0f), new Vector3(0.4f, 0.14f, 0.45f), blanket, clue, false, 0.1f);
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Sphere, "Blanket", new Vector3(Mathf.Cos(i * 1.26f) * 0.15f, 0.12f, Mathf.Sin(i * 1.26f) * 0.17f), new Vector3(0.14f, 0.1f, 0.14f), blanket * (i % 2 == 0 ? 1f : 0.9f), clue, false, 0.1f);
        GameObject egg = MuseumProps.DinoEgg(clue, new Vector3(0f, 0.1f, 0f), 0.95f, "Dinosaur Egg (in the blanket)");
        Shapes.Glow(egg.transform.GetChild(0).gameObject, new Color(0.12f, 0.11f, 0.08f));
        PaperNote(clue, new Vector3(-0.05f, 0.01f, 0.34f), 90f, new Vector2(0.2f, 0.14f), "HATCH SOON,\nBABY DINO!", 0.024f);

        ClueBuilder.AddClue(clue.gameObject,
            "The egg! It's wrapped in a blanket on the gallery bench, with a note: HATCH SOON, BABY DINO!",
            "Look on the bench in the art gallery.");
    }

    // Clue 5 (the trick): Meera's little chocolate egg in shiny paper
    static void BuildChocolateEggClue(PuzzleScene scene)
    {
        Transform clue = InHand(scene, MuseumPeople.Meera, "Clue - Chocolate Egg");
        GameObject foil = Shapes.Part(PrimitiveType.Sphere, "Egg Foil", new Vector3(0f, 0.05f, -0.02f), new Vector3(0.06f, 0.08f, 0.06f), new Color(0.95f, 0.3f, 0.55f), clue, false, 0.9f);
        Shapes.Glow(foil, new Color(0.2f, 0.05f, 0.1f));
        Shapes.Part(PrimitiveType.Cylinder, "Egg Foil", new Vector3(0f, 0.05f, -0.02f), new Vector3(0.062f, 0.006f, 0.062f), MuseumBuilder.Gold, clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "Meera has an egg too. But it's a little chocolate egg in shiny paper!",
            "Look at what everyone is holding.");
    }
}
