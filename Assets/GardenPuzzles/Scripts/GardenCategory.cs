// The second category: mysteries in the family's back garden, with a new suspect - Raju the gardener.
// 5 easy puzzles first, then 3 medium (each with a trick clue), then 2 hard ones ("ask again", times, reasons).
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
                new TrampledTulipsPuzzle(),  // Puzzle 1 (easy)
                new RunningHosePuzzle(),     // Puzzle 2 (easy)
                new StrawberryPuzzle(),      // Puzzle 3 (easy)
                new OpenShedPuzzle(),        // Puzzle 4 (easy)
                new ChalkDrawingPuzzle(),    // Puzzle 5 (easy)
                new MissingGnomePuzzle(),    // Puzzle 6 (medium)
                new DugHolesPuzzle(),        // Puzzle 7 (medium)
                new FishFoodPuzzle(),        // Puzzle 8 (medium)
                new RainFootprintsPuzzle(),  // Puzzle 9 (hard)
                new PrizePumpkinPuzzle(),    // Puzzle 10 (hard)
            },
        };
    }
}
