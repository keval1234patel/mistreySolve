// The ninth category: mysteries at Sunny Hills Zoo, on a sunny day out.
// Eight people are at the zoo (the family: Rohan, Meera, Dad, Mom and Dadi, on a day out, and the zoo people:
// Keeper Tara the zookeeper, Mr. Gupta from the gift shop and Leo the zoo guide), and each puzzle picks its own four.
// 20 puzzles: mysteries and other kinds of game take turns, in the same order of kinds as the kitchen
// (put it back, treasure hunts, delivery helper, hide and seek, what changed?, sound detective, crack the code),
// getting a little harder towards the end (the last one has two culprits).
// To add another zoo puzzle, write a new ZooPuzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
public static class ZooCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Zoo", // used for saving: do not change it later
            Title = "Zoo Day Mysteries",
            PlaceName = "zoo",
            BuildPersonForPhoto = ZooPeople.BuildForPhoto,
            // A sunny zoo: birds singing, animal calls far away, and a happy, bouncy tune
            Mood = new PlaceMood { SoundTheme = "zoo", Outdoors = true, Warmth = 0.06f },
            Description = "A day out at Sunny Hills Zoo! Bananas vanish, ducks get bread and a giraffe grows a moustache. " +
                "Can you solve every case?",
            BuildPlace = ZooBuilder.Build,
            Puzzles = new Puzzle[]
            {
                // Mysteries and other games take turns (the same kinds in the same order as the kitchen), getting harder
                new MissingBananasPuzzle(),       // Puzzle 1  - Mystery (easy)
                new FeedingTimePuzzle(),          // Puzzle 2  - Put It Back (easy)
                new DuckBreadPuzzle(),            // Puzzle 3  - Mystery (easy)
                new ZooHuntPuzzle(),              // Puzzle 4  - Treasure Hunt (easy)
                new ZooHelperPuzzle(),            // Puzzle 5  - Delivery Helper (easy)
                new GiraffeMoustachePuzzle(),     // Puzzle 6  - Mystery (easy)
                new ZooHideSeekPuzzle(),          // Puzzle 7  - Hide and Seek (easy)
                new PenguinBallPuzzle(),          // Puzzle 8  - Mystery (easy)
                new ZooWhatChangedPuzzle(),       // Puzzle 9  - What Changed? (easy)
                new GummyJarPuzzle(),             // Puzzle 10 - Mystery (easy)
                new ZooSoundsPuzzle(),            // Puzzle 11 - Sound Detective (easy)
                new PopcornPicnicPuzzle(),        // Puzzle 12 - Mystery (medium)
                new FoodBoxPuzzle(),              // Puzzle 13 - Crack the Code (easy)
                new StatueCrownPuzzle(),          // Puzzle 14 - Mystery (medium)
                new ZooHidingHuntPuzzle(),        // Puzzle 15 - Treasure Hunt (medium)
                new PenguinBubblesPuzzle(),       // Puzzle 16 - Mystery (medium)
                new ToyLineUpPuzzle(),            // Puzzle 17 - Put It Back (medium)
                new BigPuddlePuzzle(),            // Puzzle 18 - Mystery (hard)
                new ZooRiddleHuntPuzzle(),        // Puzzle 19 - Treasure Hunt (a little harder)
                new EllieCakePuzzle(),            // Puzzle 20 - Mystery (hard, the big finale: two culprits)
            },
        };
    }
}
