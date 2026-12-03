// The second category: mysteries in the family's back garden, with a new suspect - Raju the gardener.
// 7 easy puzzles first ("Planting Day!", puzzle 4, is a task, and "Raju's Secret Seed Tin", puzzle 7, an easy treasure
// hunt), then "Meera's Hiding Places" (a slightly harder hunt), 3 medium mysteries (each with a trick clue),
// "Recycling Rescue!" (a task) and "Dad's Riddle Hunt" (a harder hunt), then 2 hard ones ("ask again", times, reasons).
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
                new PlantingPuzzle(),        // Puzzle 4 (easy, not a mystery: plant each seedling by its marker)
                new OpenShedPuzzle(),        // Puzzle 5 (easy)
                new ChalkDrawingPuzzle(),    // Puzzle 6 (easy)
                new SeedTinHuntPuzzle(),     // Puzzle 7 (easy treasure hunt: follow the clue notes)
                new HidingWordsHuntPuzzle(), // Puzzle 8 (treasure hunt, a little harder: under, behind, on top, inside)
                new MissingGnomePuzzle(),    // Puzzle 9 (medium)
                new DugHolesPuzzle(),        // Puzzle 10 (medium)
                new FishFoodPuzzle(),        // Puzzle 11 (medium)
                new RecyclingPuzzle(),       // Puzzle 12 (medium, not a mystery: sort the rubbish into the recycling bins)
                new DadsRiddleHuntPuzzle(),  // Puzzle 13 (a harder treasure hunt: solve the riddles)
                new RainFootprintsPuzzle(),  // Puzzle 14 (hard)
                new PrizePumpkinPuzzle(),    // Puzzle 15 (hard)
            },
        };
    }
}
