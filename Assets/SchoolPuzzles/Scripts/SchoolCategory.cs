// The third category: mysteries at Sunrise Public School, with the children of Class 5B, their teacher
// Mrs. Sharma, the principal Mr. Kapoor and Gopal the watchman. Each puzzle has its own four suspects.
// 5 easy puzzles first, then 3 medium (each with a trick clue), then 2 hard ones ("ask again" and times).
// To add another school puzzle, write a new SchoolPuzzle class and add it to the list below.
public static class SchoolCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "School", // used for saving: do not change it later
            Title = "School Day Secrets",
            PlaceName = "school",
            Description = "Strange things keep happening at Sunrise Public School! Meet the children, the teachers and the watchman, look for clues, and find out who did it.",
            BuildPlace = SchoolBuilder.Build,
            Puzzles = new Puzzle[]
            {
                new BlackboardPuzzle(),       // Puzzle 1 (easy)
                new LunchBoxPuzzle(),         // Puzzle 2 (easy)
                new FlowerPotPuzzle(),        // Puzzle 3 (easy)
                new YellowFootprintsPuzzle(), // Puzzle 4 (easy)
                new PaperPlanesPuzzle(),      // Puzzle 5 (easy)
                new SqueakyCupboardPuzzle(),  // Puzzle 6 (medium)
                new VanishingTrophyPuzzle(),  // Puzzle 7 (medium)
                new MrBonesPuzzle(),          // Puzzle 8 (medium)
                new EarlyBellPuzzle(),        // Puzzle 9 (hard)
                new VolcanoPuzzle(),          // Puzzle 10 (hard)
            },
        };
    }
}
