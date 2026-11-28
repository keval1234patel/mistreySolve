// The first category: puzzles in the family kitchen. The first two are easy and teach how the game
// works; then they get harder.
// To add another kitchen puzzle, write a new Puzzle class and add it to the list below.
public static class KitchenCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Kitchen", // used for saving: do not change it later
            Title = "Trouble in the Kitchen",
            Description = "Strange things keep happening in the family kitchen. Look for clues and catch the culprit!",
            BuildPlace = KitchenBuilder.Build,
            Puzzles = new Puzzle[]
            {
                new MissingCakePuzzle(), // Puzzle 1
                new BrokenVasePuzzle(),  // Puzzle 2
                new MuddyFootprintsPuzzle(), // Puzzle 3 (medium)
            },
        };
    }
}
