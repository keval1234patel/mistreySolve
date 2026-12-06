// The seventh category: mysteries at Sunnyvale Junction, a busy little railway station with an old steam engine.
// Eight people are at the station (the family: Rohan, Meera, Dad, Mom and Dadi, and the people who work there:
// Mr. Bose the station master, Lata who runs the chai stall, and Mr. Fernandes the engine driver), and each puzzle
// picks its own four suspects.
// 20 puzzles: mysteries and other kinds of game take turns, in the same order of kinds as the kitchen
// (put it back, treasure hunts, delivery helper, hide and seek, what changed?, sound detective, crack the code),
// getting harder towards the end (the last one has two culprits).
// To add another railway puzzle, write a new RailwayPuzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
public static class RailwayCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Railway", // used for saving: do not change it later
            Title = "Railway Station Riddles",
            PlaceName = "railway station",
            BuildPersonForPhoto = RailwayPeople.BuildForPhoto,
            // A bright morning at the station: the steam engine hissing, trains, announcements' chimes and a chugging tune
            Mood = new PlaceMood { SoundTheme = "railway", Outdoors = true, Warmth = 0.05f },
            Description = "All aboard! At Sunnyvale Junction, whistles vanish, horns toot and goats catch trains. Can you solve every mystery before the train leaves?",
            BuildPlace = RailwayBuilder.Build,
            Puzzles = new Puzzle[]
            {
                // Mysteries and other games take turns (the same kinds in the same order as the kitchen), getting harder
                new VanishingWhistlePuzzle(),     // Puzzle 1  - Mystery (easy)
                new LuggageTrolleyPuzzle(),       // Puzzle 2  - Put It Back (easy)
                new MissingChaiPuzzle(),          // Puzzle 3  - Mystery (easy)
                new StationHuntPuzzle(),          // Puzzle 4  - Treasure Hunt (easy)
                new StationHelperPuzzle(),        // Puzzle 5  - Delivery Helper (easy)
                new WhoTootedPuzzle(),            // Puzzle 6  - Mystery (easy)
                new StationHideSeekPuzzle(),      // Puzzle 7  - Hide and Seek (easy)
                new PuddlePuzzle(),               // Puzzle 8  - Mystery (easy)
                new StationWhatChangedPuzzle(),   // Puzzle 9  - What Changed? (easy)
                new PigeonPartyPuzzle(),          // Puzzle 10 - Mystery (easy)
                new StationSoundsPuzzle(),        // Puzzle 11 - Sound Detective (easy)
                new GoatOnTrainPuzzle(),          // Puzzle 12 - Mystery (medium)
                new LostPropertyBoxPuzzle(),      // Puzzle 13 - Crack the Code (easy)
                new SootyFootprintsPuzzle(),      // Puzzle 14 - Mystery (medium)
                new StationHidingHuntPuzzle(),    // Puzzle 15 - Treasure Hunt (medium)
                new RunawayTrolleyPuzzle(),       // Puzzle 16 - Mystery (medium)
                new ParcelSortPuzzle(),           // Puzzle 17 - Put It Back (medium)
                new ClockRanFastPuzzle(),         // Puzzle 18 - Mystery (hard)
                new StationRiddleHuntPuzzle(),    // Puzzle 19 - Treasure Hunt (a little harder)
                new MissingSamosasPuzzle(),       // Puzzle 20 - Mystery (hard, the big finale: two culprits)
            },
        };
    }
}
