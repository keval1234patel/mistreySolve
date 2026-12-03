// The sixth category: mysteries on a sunny beach holiday.
// Eight people are on the beach (the family: Rohan, Meera, Dad, Mom and Dadi, and the people who work there:
// Kiran the lifeguard, Uncle Joe the ice-cream man and Captain Pinto the old fisherman), and each puzzle picks
// its own four suspects.
// 6 easy puzzles first ("Meera's Bucket Tower!", puzzle 4, is a task, not a mystery), then 3 medium (each with a
// trick clue), then "The Big Beach Dig" (a map-grid task), then 2 hard ones (times, the tide and "ask again";
// the last one has two culprits).
// To add another beach puzzle, write a new BeachPuzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
public static class BeachCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Beach", // used for saving: do not change it later
            Title = "Beach Holiday Mysteries",
            PlaceName = "beach",
            BuildPersonForPhoto = BeachPeople.BuildForPhoto,
            // A sunny summer afternoon: waves, seagulls and a happy island tune (the seagulls are made by BeachMotion)
            Mood = new PlaceMood { SoundTheme = "beach", Outdoors = false, Warmth = 0.05f },
            Description = "Sun, sand and sandcastles! But on this beach holiday, strange things keep happening. Can you solve every seaside mystery?",
            BuildPlace = BeachBuilder.Build,
            Puzzles = new Puzzle[]
            {
                new SandcastlePuzzle(),        // Puzzle 1 (easy)
                new SandwichPuzzle(),          // Puzzle 2 (easy)
                new SunglassesPuzzle(),        // Puzzle 3 (easy)
                new BucketTowerPuzzle(),       // Puzzle 4 (easy, not a mystery: stack the buckets, biggest first)
                new WhistlePuzzle(),           // Puzzle 5 (easy)
                new BeachHutPuzzle(),          // Puzzle 6 (easy)
                new BeachSeasideHuntPuzzle(),  // Puzzle 7 (easy treasure hunt)
                new BeachHidingHuntPuzzle(),   // Puzzle 8 (medium treasure hunt: hiding words)
                new BottlePuzzle(),            // Puzzle 9 (medium)
                new SwimFlagsPuzzle(),         // Puzzle 10 (medium)
                new FootprintsPuzzle(),        // Puzzle 11 (medium)
                new BeachDigPuzzle(),          // Puzzle 12 (medium, not a mystery: plant the flags on the map grid)
                new BeachRiddleHuntPuzzle(),   // Puzzle 13 (a little harder treasure hunt: riddles)
                new GoldenSpadePuzzle(),       // Puzzle 14 (hard)
                new GiantHolePuzzle(),         // Puzzle 15 (hard, two culprits)
            },
        };
    }
}
