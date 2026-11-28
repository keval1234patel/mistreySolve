using UnityEngine;

// SaveSystem remembers how many puzzles the player has solved in each category, even after
// the game is closed. It uses PlayerPrefs: Unity's simple built-in save storage (on Windows it
// is kept in the registry, on phones in the app's own storage).
// Puzzles inside a category are solved in order, so one number per category is enough:
// "2" for the kitchen means kitchen puzzles 1 and 2 are done and puzzle 3 is next.
public static class SaveSystem
{
    // Each category is saved under its own name, e.g. "MysteryGame.Kitchen.PuzzlesSolved"
    const string KeyStart = "MysteryGame.";
    const string KeyEnd = ".PuzzlesSolved";

    // The save name for one category
    static string KeyFor(string categoryId)
    {
        return KeyStart + categoryId + KeyEnd;
    }

    // How many puzzles of this category have been solved (0 if it was never played)
    public static int SolvedCount(string categoryId)
    {
        return PlayerPrefs.GetInt(KeyFor(categoryId), 0);
    }

    // Remember that a puzzle is solved. Replaying an old puzzle never lowers the progress.
    public static void MarkSolved(string categoryId, int puzzleIndex)
    {
        int solvedAfterThis = puzzleIndex + 1;
        if (solvedAfterThis > SolvedCount(categoryId))
        {
            PlayerPrefs.SetInt(KeyFor(categoryId), solvedAfterThis);
            PlayerPrefs.Save(); // write to disk now, in case the game is closed suddenly
        }
    }

    // Best stars ever earned on one puzzle are saved under e.g. "MysteryGame.Kitchen.Stars.0"
    // (0 = the category's first puzzle). Keep the puzzle order the same after release.
    static string StarsKeyFor(string categoryId, int puzzleIndex)
    {
        return KeyStart + categoryId + ".Stars." + puzzleIndex;
    }

    // The most stars the player has ever earned on this puzzle (0 = never solved)
    public static int BestStars(string categoryId, int puzzleIndex)
    {
        return PlayerPrefs.GetInt(StarsKeyFor(categoryId, puzzleIndex), 0);
    }

    // Remember the stars earned on a puzzle, but only if they beat the old best
    public static void SaveStars(string categoryId, int puzzleIndex, int stars)
    {
        if (stars > BestStars(categoryId, puzzleIndex))
        {
            PlayerPrefs.SetInt(StarsKeyFor(categoryId, puzzleIndex), stars);
            PlayerPrefs.Save();
        }
    }

    // Forget the progress of one category so it starts again from puzzle 1 (best stars are kept).
    // Not used by the game right now (any solved puzzle can be replayed from the puzzle list);
    // kept for a future "Reset progress" button in a settings screen.
    public static void ResetProgress(string categoryId)
    {
        PlayerPrefs.DeleteKey(KeyFor(categoryId));
        PlayerPrefs.Save();
    }
}
