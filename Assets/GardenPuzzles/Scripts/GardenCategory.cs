// The second category: mysteries in the family's back garden, with a new suspect - Raju the gardener.
// 20 puzzles: mysteries and other kinds of game take turns, in the same order of kinds as the kitchen
// (put it back, treasure hunts, delivery helper, hide and seek, what changed?, sound detective, crack the code).
// To add another garden puzzle, write a new GardenPuzzle class and add it to the list below.
public static class GardenCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Garden", // used for saving: do not change it later
            Title = "Garden Detectives",
            PlaceName = "garden",
            BuildPersonForPhoto = PeopleBuilder.BuildByName,
            // A sunny afternoon outside: birdsong, wind in the trees, birds flying over
            Mood = new PlaceMood { SoundTheme = "garden", Outdoors = true, Warmth = 0.06f },
            Description = "Something strange keeps happening in the back garden! Follow the tracks, look for clues, and catch the culprit.",
            BuildPlace = GardenBuilder.Build,
            Puzzles = new Puzzle[]
            {
                // Mysteries and other games take turns (the same kinds in the same order as the kitchen), getting harder
                new TrampledTulipsPuzzle(),    // Puzzle 1  - Mystery (easy)
                new PlantingPuzzle(),          // Puzzle 2  - Put It Back (easy: plant each seedling by its marker)
                new RunningHosePuzzle(),       // Puzzle 3  - Mystery (easy)
                new SeedTinHuntPuzzle(),       // Puzzle 4  - Treasure Hunt (easy)
                new GardenHelperPuzzle(),      // Puzzle 5  - Delivery Helper (easy)
                new StrawberryPuzzle(),        // Puzzle 6  - Mystery (easy)
                new GardenHideSeekPuzzle(),    // Puzzle 7  - Hide and Seek (easy)
                new OpenShedPuzzle(),          // Puzzle 8  - Mystery (easy)
                new GardenWhatChangedPuzzle(), // Puzzle 9  - What Changed? (easy)
                new ChalkDrawingPuzzle(),      // Puzzle 10 - Mystery (easy)
                new GardenSoundsPuzzle(),      // Puzzle 11 - Sound Detective (easy)
                new MissingGnomePuzzle(),      // Puzzle 12 - Mystery (medium)
                new RajusSeedBoxPuzzle(),      // Puzzle 13 - Crack the Code (easy)
                new DugHolesPuzzle(),          // Puzzle 14 - Mystery (medium)
                new HidingWordsHuntPuzzle(),   // Puzzle 15 - Treasure Hunt (medium: under, behind, on top, inside)
                new FishFoodPuzzle(),          // Puzzle 16 - Mystery (medium)
                new RecyclingPuzzle(),         // Puzzle 17 - Put It Back (medium: sort the rubbish into the bins)
                new RainFootprintsPuzzle(),    // Puzzle 18 - Mystery (hard)
                new DadsRiddleHuntPuzzle(),    // Puzzle 19 - Treasure Hunt (a little harder: solve the riddles)
                new PrizePumpkinPuzzle(),      // Puzzle 20 - Mystery (hard, the big finale)
            },
        };
    }
}
