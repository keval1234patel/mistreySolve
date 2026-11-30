using System;

// A PuzzleCategory is a group of puzzles that all happen in the same place,
// for example "Trouble in the Kitchen" or (later) a school or a railway station.
// Inside a category the puzzles are played in order and usually get harder.
// The player picks a category on the first screen of the game.
public class PuzzleCategory
{
    // Short name used to save progress. Never change it after players have saved games,
    // or their progress for this category is lost.
    public string Id;

    // Name shown on the category screen, e.g. "Trouble in the Kitchen"
    public string Title;

    // The place in a few words, used in buttons like "Back to the kitchen" (e.g. "kitchen", "garden")
    public string PlaceName = "room";

    // How the place feels: its sounds, music, light and the little moving things in it
    public PlaceMood Mood = new PlaceMood();

    // Builds a fresh, clean copy of one person (by name) at a spot, facing another spot. The story screen's
    // "Meet the suspects" photos are taken of these copies, so a person looks the same in every puzzle
    // and no clue (like cake on someone's face) shows in their photo. Returns null for an unknown name.
    public Func<string, UnityEngine.Vector3, UnityEngine.Vector3, SuspectNPC> BuildPersonForPhoto;

    // One or two sentences shown under the title, to make players curious
    public string Description;

    // The puzzles in this category, first to last
    public Puzzle[] Puzzles;

    // Builds the place where this category's puzzles happen (room, suspects, player),
    // then lets the puzzle add its own clues. For the kitchen this is KitchenBuilder.Build.
    public Action<GameManager, Puzzle> BuildPlace;

    // How many puzzles this category has
    public int Count => Puzzles.Length;

    // How many of them the player has solved (read from the save)
    public int SolvedCount => Math.Min(SaveSystem.SolvedCount(Id), Count);

    // True when every puzzle in this category is solved
    public bool AllSolved => SolvedCount >= Count;

    // True if this puzzle has been solved before (it can be replayed at any time)
    public bool IsSolved(int puzzleIndex) => puzzleIndex < SolvedCount;

    // True if this puzzle can be played: every solved puzzle, plus the next one.
    // Later puzzles stay locked, so the difficulty still goes up step by step.
    public bool IsUnlocked(int puzzleIndex) => puzzleIndex >= 0 && puzzleIndex < Count && puzzleIndex <= SolvedCount;

    // The first puzzle that is not solved yet (what "Continue" plays)
    public int NextPuzzleIndex => Math.Min(SolvedCount, Count - 1);

    // Best stars earned on every puzzle of this category added together, and the most possible
    public int TotalStars
    {
        get
        {
            int total = 0;
            for (int i = 0; i < Count; i++) total += SaveSystem.BestStars(Id, i);
            return total;
        }
    }
    public int MaxStars => Count * GameManager.MaxStars;
}
