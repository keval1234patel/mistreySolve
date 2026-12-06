// The sixth category: mysteries on a sunny beach holiday.
// Eight people are on the beach (the family: Rohan, Meera, Dad, Mom and Dadi, and the people who work there:
// Kiran the lifeguard, Uncle Joe the ice-cream man and Captain Pinto the old fisherman), and each puzzle picks
// its own four suspects.
// 20 puzzles: mysteries and other kinds of game take turns, in the same order of kinds as the kitchen
// (put it back, treasure hunts, delivery helper, hide and seek, what changed?, sound detective, crack the code),
// getting harder towards the end (the last one has two culprits).
// To add another beach puzzle, write a new BeachPuzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
public static class BeachCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Beach", // used for saving: do not change it later
            Title = "Beach Holiday Mysteries",
            PlaceName = "beach",
            BuildPersonForPhoto = BeachPeople.BuildForPhoto,
            // A sunny summer afternoon: waves, seagulls and a happy island tune (the seagulls are made by BeachMotion)
            Mood = new PlaceMood { SoundTheme = "beach", Outdoors = false, Warmth = 0.05f },
            Description = "Sun, sand and sandcastles! But on this beach holiday, strange things keep happening. Can you solve every seaside mystery?",
            BuildPlace = BeachBuilder.Build,
            Puzzles = new Puzzle[]
            {
                // Mysteries and other games take turns (the same kinds in the same order as the kitchen), getting harder
                new SandcastlePuzzle(),       // Puzzle 1  - Mystery (easy)
                new BucketTowerPuzzle(),      // Puzzle 2  - Put It Back (easy)
                new SandwichPuzzle(),         // Puzzle 3  - Mystery (easy)
                new BeachSeasideHuntPuzzle(), // Puzzle 4  - Treasure Hunt (easy)
                new BeachHelperPuzzle(),      // Puzzle 5  - Delivery Helper (easy)
                new SunglassesPuzzle(),       // Puzzle 6  - Mystery (easy)
                new BeachHideSeekPuzzle(),    // Puzzle 7  - Hide and Seek (easy)
                new WhistlePuzzle(),          // Puzzle 8  - Mystery (easy)
                new BeachWhatChangedPuzzle(), // Puzzle 9  - What Changed? (easy)
                new BeachHutPuzzle(),         // Puzzle 10 - Mystery (easy)
                new BeachSoundsPuzzle(),      // Puzzle 11 - Sound Detective (easy)
                new BottlePuzzle(),           // Puzzle 12 - Mystery (medium)
                new PintoTreasureChestPuzzle(), // Puzzle 13 - Crack the Code (easy)
                new SwimFlagsPuzzle(),        // Puzzle 14 - Mystery (medium)
                new BeachHidingHuntPuzzle(),  // Puzzle 15 - Treasure Hunt (medium)
                new FootprintsPuzzle(),       // Puzzle 16 - Mystery (medium)
                new BeachDigPuzzle(),         // Puzzle 17 - Task (medium)
                new GoldenSpadePuzzle(),      // Puzzle 18 - Mystery (hard)
                new BeachRiddleHuntPuzzle(),  // Puzzle 19 - Treasure Hunt (a little harder)
                new GiantHolePuzzle(),        // Puzzle 20 - Mystery (hard, the big finale)
            },
        };
    }
}
