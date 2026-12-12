// The fifth category: mysteries at the town carnival, on a starry night full of lights.
// Eight people are at the carnival (the family: Rohan, Meera, Dad, Mom and Dadi, and the people who work there:
// Mr. Singh the owner, Bubbles the Clown and Auntie Rosa), and each puzzle picks its own four suspects.
// 20 puzzles: mysteries and other kinds of game take turns, in the same order of kinds as the kitchen
// (put it back, treasure hunts, delivery helper, hide and seek, what changed?, sound detective, crack the code),
// getting harder towards the end (the last one has two culprits).
// To add another carnival puzzle, write a new CarnivalPuzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
public static class CarnivalCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Carnival", // used for saving: do not change it later
            Title = "Carnival Capers",
            PlaceName = "carnival",
            BuildPersonForPhoto = CarnivalPeople.BuildForPhoto,
            // A starry night: carnival music, twinkling bulbs and the cosy glow of the stalls (no birds at night)
            Mood = new PlaceMood { SoundTheme = "carnival", Outdoors = false, Warmth = 0.08f },
            Description = "The carnival is in town! Rides, candy floss, games and a real clown. But someone keeps causing trouble. Can " +
                "you solve every case?",
            BuildPlace = CarnivalBuilder.Build,
            Puzzles = new Puzzle[]
            {
                // Mysteries and other games take turns (the same kinds in the same order as the kitchen), getting harder
                new CandyFlossPuzzle(),       // Puzzle 1  - Mystery (easy)
                new RideTicketsPuzzle(),      // Puzzle 2  - Put It Back (easy)
                new RunawayBalloonsPuzzle(),  // Puzzle 3  - Mystery (easy)
                new CarnivalFunHuntPuzzle(),  // Puzzle 4  - Treasure Hunt (easy)
                new CarnivalHelperPuzzle(),   // Puzzle 5  - Delivery Helper (easy)
                new CarouselStoppedPuzzle(),  // Puzzle 6  - Mystery (easy)
                new CarnivalHideSeekPuzzle(), // Puzzle 7  - Hide and Seek (easy)
                new PopcornPuzzle(),          // Puzzle 8  - Mystery (easy)
                new CarnivalWhatChangedPuzzle(), // Puzzle 9  - What Changed? (easy)
                new GiantTeddyPuzzle(),       // Puzzle 10 - Mystery (easy)
                new CarnivalSoundsPuzzle(),   // Puzzle 11 - Sound Detective (easy)
                new RingTossPuzzle(),         // Puzzle 12 - Mystery (medium)
                new SinghPrizeChestPuzzle(),  // Puzzle 13 - Crack the Code (easy)
                new StrongmanBellPuzzle(),    // Puzzle 14 - Mystery (medium)
                new CarnivalHidingHuntPuzzle(), // Puzzle 15 - Treasure Hunt (medium)
                new MirrorMazePuzzle(),       // Puzzle 16 - Mystery (medium)
                new CarouselLightsPuzzle(),   // Puzzle 17 - Task (medium)
                new TicketBoxPuzzle(),        // Puzzle 18 - Mystery (hard)
                new CarnivalRiddleHuntPuzzle(), // Puzzle 19 - Treasure Hunt (a little harder)
                new GoatsPuzzle(),            // Puzzle 20 - Mystery (hard, the big finale)
            },
        };
    }
}
