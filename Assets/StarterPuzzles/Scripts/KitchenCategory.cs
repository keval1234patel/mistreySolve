// The first category: puzzles in the family kitchen. The first two are easy and teach how the game
// works; then come breaks that are not mysteries ("Put It Back!", "Dad's Snack Hunt", "Pack Away the Shopping!",
// "Rohan's Riddle Trail") among mysteries that get harder.
// To add another kitchen puzzle, write a new Puzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
public static class KitchenCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Kitchen", // used for saving: do not change it later
            Title = "Trouble in the Kitchen",
            PlaceName = "kitchen",
            BuildPersonForPhoto = PeopleBuilder.BuildByName,
            // A cosy kitchen in the afternoon: a ticking clock, the fridge humming, dust floating in the light
            Mood = new PlaceMood { SoundTheme = "kitchen", Warmth = 0.09f, DustAreas = new[] { new UnityEngine.Bounds(new UnityEngine.Vector3(0f, 1.4f, 0f), new UnityEngine.Vector3(8f, 2.2f, 8f)) } },
            Description = "Strange things keep happening in the family kitchen. Look for clues and catch the culprit!",
            BuildPlace = KitchenBuilder.Build,
            Puzzles = new Puzzle[]
            {
                new MissingCakePuzzle(), // Puzzle 1
                new BrokenVasePuzzle(),  // Puzzle 2
                new PutItBackPuzzle(),   // Puzzle 3 (easy, not a mystery: put the tools back on their outlines)
                new SnackHuntPuzzle(),   // Puzzle 4 (easy treasure hunt: follow Dad's clue notes)
                new KitchenHidingHuntPuzzle(), // Puzzle 5 (medium treasure hunt: hiding words)
                new MuddyFootprintsPuzzle(), // Puzzle 6 (medium)
                new CookieJarPuzzle(),       // Puzzle 7 (medium)
                new SpilledMilkPuzzle(),     // Puzzle 8 (medium)
                new ShoppingPuzzle(),        // Puzzle 9 (medium, not a mystery: put the shopping away)
                new RiddleTrailPuzzle(),     // Puzzle 10 (treasure hunt, a little harder: Rohan's riddles)
                new BurntToastPuzzle(),      // Puzzle 11 (hard)
                new OpenFridgePuzzle(),      // Puzzle 12 (hard)
                new LemonadePuzzle(),        // Puzzle 13 (hard)
                new BirthdayPresentPuzzle(), // Puzzle 14 (hard)
                new KitchenMixUpPuzzle(),    // Puzzle 15 (hard)
            },
        };
    }
}
