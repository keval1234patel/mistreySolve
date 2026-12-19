// PuzzleLibrary is the list of all categories the player can choose from on the first screen.
// Each category has its own puzzles, played in order (see PuzzleCategory).
// To add a new category: make a class like KitchenCategory with a Create() method, then add it here.
// Folders:
//   Assets/Common         = shared by every puzzle (game flow, UI, saving, player, kitchen, suspects, clue helpers)
//   Assets/StarterPuzzles = the "Trouble in the Kitchen" category: 2 starter puzzles that teach how the game works
//   Assets/GardenPuzzles  = "Garden Detectives"
//   Assets/SchoolPuzzles  = "School Day Secrets"
//   Assets/PartyPuzzles   = "Mystery at the Birthday Party"
//   Assets/CarnivalPuzzles = "Carnival Capers"
//   Assets/BeachPuzzles   = "Beach Holiday Mysteries"
//   Assets/RailwayPuzzles = "Railway Station Riddles"
//   Assets/SpacePuzzles   = "Space Station Secrets"
//   Assets/ZooPuzzles     = "Zoo Day Mysteries"
//   Assets/MuseumPuzzles  = "Museum Mysteries"
// Put a new category in its own folder next to StarterPuzzles (for example Assets/SchoolPuzzles).
public static class PuzzleLibrary
{
    // Every category in the game, in the order they are shown
    public static readonly PuzzleCategory[] Categories =
    {
        KitchenCategory.Create(),
        GardenCategory.Create(),
        SchoolCategory.Create(),
        PartyCategory.Create(),
        CarnivalCategory.Create(),
        BeachCategory.Create(),
        RailwayCategory.Create(),
        SpaceCategory.Create(),
        ZooCategory.Create(),
        MuseumCategory.Create(),
    };
}
