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
                // Mysteries and other games take turns, and it gets harder as you go
                new MissingCakePuzzle(),       // Puzzle 1  - Mystery (easy)
                new PutItBackPuzzle(),         // Puzzle 2  - Put It Back (easy)
                new BrokenVasePuzzle(),        // Puzzle 3  - Mystery (easy)
                new SnackHuntPuzzle(),         // Puzzle 4  - Treasure Hunt (easy)
                new DeliveryHelperPuzzle(),    // Puzzle 5  - Delivery Helper (easy)
                new MuddyFootprintsPuzzle(),   // Puzzle 6  - Mystery (medium)
                new KitchenHideSeekPuzzle(),   // Puzzle 7  - Hide and Seek (easy)
                new CookieJarPuzzle(),         // Puzzle 8  - Mystery (medium)
                new WhatChangedPuzzle(),       // Puzzle 9  - What Changed? (easy)
                new SpilledMilkPuzzle(),       // Puzzle 10 - Mystery (medium)
                new SoundDetectivePuzzle(),    // Puzzle 11 - Sound Detective (easy)
                new BurntToastPuzzle(),        // Puzzle 12 - Mystery (hard)
                new CrackTheCodePuzzle(),      // Puzzle 13 - Crack the Code (easy)
                new OpenFridgePuzzle(),        // Puzzle 14 - Mystery (hard)
                new KitchenHidingHuntPuzzle(), // Puzzle 15 - Treasure Hunt (medium)
                new LemonadePuzzle(),          // Puzzle 16 - Mystery (hard)
                new ShoppingPuzzle(),          // Puzzle 17 - Put It Back (medium)
                new BirthdayPresentPuzzle(),   // Puzzle 18 - Mystery (hard)
                new RiddleTrailPuzzle(),       // Puzzle 19 - Treasure Hunt (medium)
                new KitchenMixUpPuzzle(),      // Puzzle 20 - Mystery (hard, the big finale)
            },
        };
    }
}
