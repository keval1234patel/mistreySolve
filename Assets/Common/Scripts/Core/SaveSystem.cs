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

    // ================= Updating old saves =================
    // Progress and stars are saved by a puzzle's position in its category. When a new puzzle is added in the
    // middle of a category, every puzzle after it moves down one place, so old saves must move with them.
    // The same when a category's puzzles are put in a new order. Each such change is listed here once, in the
    // order it was made; it is applied the first time the game starts after the update.

    // One puzzle added in the middle of a category: which category, where (0 = first), and how many
    // puzzles the category had before. "name" is remembered in the save so the change is only made once.
    // A NEW ORDER instead sets newOrder: for each new place, the old place (0 = first) of the puzzle now there,
    // or -1 for a brand-new puzzle (it starts with no stars).
    struct InsertedPuzzle
    {
        public string name, categoryId;
        public int index, oldCount;
        public int[] newOrder;
    }

    static readonly InsertedPuzzle[] InsertedPuzzles =
    {
        // "Put It Back!" became kitchen puzzle 3 (it was a list of 10)
        new InsertedPuzzle { name = "Kitchen.PutItBack", categoryId = "Kitchen", index = 2, oldCount = 10 },
        // "Pack Away the Shopping!" became kitchen puzzle 7 (it was a list of 11)
        new InsertedPuzzle { name = "Kitchen.Shopping", categoryId = "Kitchen", index = 6, oldCount = 11 },
        // "Recycling Rescue!" became garden puzzle 9 (it was a list of 10)
        new InsertedPuzzle { name = "Garden.Recycling", categoryId = "Garden", index = 8, oldCount = 10 },
        // "Planting Day!" became garden puzzle 4 (it was a list of 11)
        new InsertedPuzzle { name = "Garden.Planting", categoryId = "Garden", index = 3, oldCount = 11 },
        // "Lost Property Rescue!" became school puzzle 4 (it was a list of 10)
        new InsertedPuzzle { name = "School.LostProperty", categoryId = "School", index = 3, oldCount = 10 },
        // "Lunch Box Mix-Up!" became school puzzle 10 (it was a list of 11)
        new InsertedPuzzle { name = "School.LunchMixUp", categoryId = "School", index = 9, oldCount = 11 },
        // "Happy Birthday, Meera!" became party puzzle 4 (it was a list of 10)
        new InsertedPuzzle { name = "Party.LetterBalloons", categoryId = "Party", index = 3, oldCount = 10 },
        // "Dadi's Rainbow Punch" became party puzzle 10 (it was a list of 11)
        new InsertedPuzzle { name = "Party.PunchRecipe", categoryId = "Party", index = 9, oldCount = 11 },
        // "Ride Ticket Rush!" became carnival puzzle 4 (it was a list of 10)
        new InsertedPuzzle { name = "Carnival.RideTickets", categoryId = "Carnival", index = 3, oldCount = 10 },
        // "Light Up the Carousel!" became carnival puzzle 10 (it was a list of 11)
        new InsertedPuzzle { name = "Carnival.CarouselLights", categoryId = "Carnival", index = 9, oldCount = 11 },
        // "Meera's Bucket Tower!" became beach puzzle 4 (it was a list of 10)
        new InsertedPuzzle { name = "Beach.BucketTower", categoryId = "Beach", index = 3, oldCount = 10 },
        // "The Big Beach Dig" became beach puzzle 10 (it was a list of 11)
        new InsertedPuzzle { name = "Beach.BeachDig", categoryId = "Beach", index = 9, oldCount = 11 },
        // "Raju's Secret Seed Tin" became garden puzzle 7 (it was a list of 12)
        new InsertedPuzzle { name = "Garden.SeedTinHunt", categoryId = "Garden", index = 6, oldCount = 12 },
        // "Dad's Riddle Hunt" became garden puzzle 12 (it was a list of 13)
        new InsertedPuzzle { name = "Garden.RiddleHunt", categoryId = "Garden", index = 11, oldCount = 13 },
        // "Meera's Hiding Places" became garden puzzle 8 (it was a list of 14)
        new InsertedPuzzle { name = "Garden.HidingWordsHunt", categoryId = "Garden", index = 7, oldCount = 14 },
        // "Dad's Snack Hunt" became kitchen puzzle 4 (it was a list of 12)
        new InsertedPuzzle { name = "Kitchen.SnackHunt", categoryId = "Kitchen", index = 3, oldCount = 12 },
        // "Rohan's Riddle Trail" became kitchen puzzle 9 (it was a list of 13)
        new InsertedPuzzle { name = "Kitchen.RiddleTrail", categoryId = "Kitchen", index = 8, oldCount = 13 },
        // "Meera's Kitchen Hiding Spots" became kitchen puzzle 5 (it was a list of 14)
        new InsertedPuzzle { name = "Kitchen.HidingHunt", categoryId = "Kitchen", index = 4, oldCount = 14 },
        // the easy treasure hunt became school puzzle 7 (it was a list of 12)
        new InsertedPuzzle { name = "School.EasyHunt", categoryId = "School", index = 6, oldCount = 12 },
        // the medium treasure hunt became school puzzle 8 (it was a list of 13)
        new InsertedPuzzle { name = "School.MediumHunt", categoryId = "School", index = 7, oldCount = 13 },
        // the riddle treasure hunt became school puzzle 13 (it was a list of 14)
        new InsertedPuzzle { name = "School.RiddleHunt", categoryId = "School", index = 12, oldCount = 14 },
        // the easy treasure hunt became party puzzle 7 (it was a list of 12)
        new InsertedPuzzle { name = "Party.EasyHunt", categoryId = "Party", index = 6, oldCount = 12 },
        // the medium treasure hunt became party puzzle 8 (it was a list of 13)
        new InsertedPuzzle { name = "Party.MediumHunt", categoryId = "Party", index = 7, oldCount = 13 },
        // the riddle treasure hunt became party puzzle 13 (it was a list of 14)
        new InsertedPuzzle { name = "Party.RiddleHunt", categoryId = "Party", index = 12, oldCount = 14 },
        // the easy treasure hunt became carnival puzzle 7 (it was a list of 12)
        new InsertedPuzzle { name = "Carnival.EasyHunt", categoryId = "Carnival", index = 6, oldCount = 12 },
        // the medium treasure hunt became carnival puzzle 8 (it was a list of 13)
        new InsertedPuzzle { name = "Carnival.MediumHunt", categoryId = "Carnival", index = 7, oldCount = 13 },
        // the riddle treasure hunt became carnival puzzle 13 (it was a list of 14)
        new InsertedPuzzle { name = "Carnival.RiddleHunt", categoryId = "Carnival", index = 12, oldCount = 14 },
        // the easy treasure hunt became beach puzzle 7 (it was a list of 12)
        new InsertedPuzzle { name = "Beach.EasyHunt", categoryId = "Beach", index = 6, oldCount = 12 },
        // the medium treasure hunt became beach puzzle 8 (it was a list of 13)
        new InsertedPuzzle { name = "Beach.MediumHunt", categoryId = "Beach", index = 7, oldCount = 13 },
        // the riddle treasure hunt became beach puzzle 13 (it was a list of 14)
        new InsertedPuzzle { name = "Beach.RiddleHunt", categoryId = "Beach", index = 12, oldCount = 14 },
        // "Kitchen Helper" became kitchen puzzle 5 (it was a list of 15)
        new InsertedPuzzle { name = "Kitchen.DeliveryHelper", categoryId = "Kitchen", index = 4, oldCount = 15 },
        // "Hide and Seek" became kitchen puzzle 6 (it was a list of 16)
        new InsertedPuzzle { name = "Kitchen.HideSeek", categoryId = "Kitchen", index = 5, oldCount = 16 },
        // "What Changed?" became kitchen puzzle 7 (it was a list of 17)
        new InsertedPuzzle { name = "Kitchen.WhatChanged", categoryId = "Kitchen", index = 6, oldCount = 17 },
        // "Sound Detective" became kitchen puzzle 8 (it was a list of 18)
        new InsertedPuzzle { name = "Kitchen.SoundDetective", categoryId = "Kitchen", index = 7, oldCount = 18 },
        // "Crack the Code" became kitchen puzzle 9 (it was a list of 19)
        new InsertedPuzzle { name = "Kitchen.CrackTheCode", categoryId = "Kitchen", index = 8, oldCount = 19 },
        // The kitchen's 20 puzzles were mixed so mysteries and other games take turns (old places listed in new order)
        new InsertedPuzzle { name = "Kitchen.MixedOrder", categoryId = "Kitchen",
            newOrder = new[] { 0, 2, 1, 3, 4, 10, 5, 11, 6, 12, 7, 15, 8, 16, 9, 17, 13, 18, 14, 19 } },
        // 5 new garden games were added and the garden's puzzles mixed in the kitchen's order (it was a list of 15)
        new InsertedPuzzle { name = "Garden.NewGamesMixedOrder", categoryId = "Garden",
            newOrder = new[] { 0, 3, 1, 6, -1, 2, -1, 4, -1, 5, -1, 8, -1, 9, 7, 10, 11, 13, 12, 14 } },
        // 5 new school games were added and the puzzles mixed in the kitchen's order (it was a list of 15)
        new InsertedPuzzle { name = "School.NewGamesMixedOrder", categoryId = "School",
            newOrder = new[] { 0, 3, 1, 6, -1, 2, -1, 4, -1, 5, -1, 8, -1, 9, 7, 10, 11, 13, 12, 14 } },
        // 5 new party games were added and the puzzles mixed in the kitchen's order (it was a list of 15)
        new InsertedPuzzle { name = "Party.NewGamesMixedOrder", categoryId = "Party",
            newOrder = new[] { 0, 3, 1, 6, -1, 2, -1, 4, -1, 5, -1, 8, -1, 9, 7, 10, 11, 13, 12, 14 } },
        // 5 new carnival games were added and the puzzles mixed in the kitchen's order (it was a list of 15)
        new InsertedPuzzle { name = "Carnival.NewGamesMixedOrder", categoryId = "Carnival",
            newOrder = new[] { 0, 3, 1, 6, -1, 2, -1, 4, -1, 5, -1, 8, -1, 9, 7, 10, 11, 13, 12, 14 } },
        // 5 new beach games were added and the puzzles mixed in the kitchen's order (it was a list of 15)
        new InsertedPuzzle { name = "Beach.NewGamesMixedOrder", categoryId = "Beach",
            newOrder = new[] { 0, 3, 1, 6, -1, 2, -1, 4, -1, 5, -1, 8, -1, 9, 7, 10, 11, 13, 12, 14 } },
    };

    // Called once when the game starts: bring old saves up to date
    public static void ApplySaveUpdates()
    {
        foreach (InsertedPuzzle inserted in InsertedPuzzles)
        {
            string doneKey = KeyStart + "Update." + inserted.name;
            if (PlayerPrefs.GetInt(doneKey, 0) == 1) continue; // already done
            if (inserted.newOrder != null) Reorder(inserted);
            else MovePuzzlesDown(inserted);
            PlayerPrefs.SetInt(doneKey, 1);
            PlayerPrefs.Save();
        }
    }

    // Move the saved stars of every puzzle from "index" onwards one place down, and leave the new puzzle
    // with no stars. If the player had already got past that point, the new puzzle counts as solved
    // (so nothing after it gets locked); they can play it any time to earn its stars.
    static void MovePuzzlesDown(InsertedPuzzle inserted)
    {
        for (int i = inserted.oldCount - 1; i >= inserted.index; i--)
            PlayerPrefs.SetInt(StarsKeyFor(inserted.categoryId, i + 1), BestStars(inserted.categoryId, i));
        PlayerPrefs.DeleteKey(StarsKeyFor(inserted.categoryId, inserted.index));

        int solved = SolvedCount(inserted.categoryId);
        if (solved > inserted.index) PlayerPrefs.SetInt(KeyFor(inserted.categoryId), solved + 1);
    }

    // Put the saved stars in the category's new order. Progress never goes backwards: every puzzle up to the
    // furthest one the player had solved counts as solved (any they skipped can be played any time for stars).
    static void Reorder(InsertedPuzzle update)
    {
        int count = update.newOrder.Length;
        int[] oldStars = new int[count];
        for (int i = 0; i < count; i++) oldStars[i] = BestStars(update.categoryId, i);

        int oldSolved = SolvedCount(update.categoryId);
        int newSolved = 0;
        for (int newPlace = 0; newPlace < count; newPlace++)
        {
            int oldPlace = update.newOrder[newPlace];
            if (oldPlace < 0) { PlayerPrefs.DeleteKey(StarsKeyFor(update.categoryId, newPlace)); continue; } // a new puzzle
            if (oldStars[oldPlace] > 0) PlayerPrefs.SetInt(StarsKeyFor(update.categoryId, newPlace), oldStars[oldPlace]);
            else PlayerPrefs.DeleteKey(StarsKeyFor(update.categoryId, newPlace));
            if (oldPlace < oldSolved) newSolved = newPlace + 1;
        }
        if (oldSolved > 0) PlayerPrefs.SetInt(KeyFor(update.categoryId), Mathf.Max(oldSolved, newSolved));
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
