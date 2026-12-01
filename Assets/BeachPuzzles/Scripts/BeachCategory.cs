// The sixth category: mysteries on a sunny beach holiday.
// Eight people are on the beach (the family: Rohan, Meera, Dad, Mom and Dadi, and the people who work there:
// Kiran the lifeguard, Uncle Joe the ice-cream man and Captain Pinto the old fisherman), and each puzzle picks
// its own four suspects.
// 5 easy puzzles first, then 3 medium (each with a trick clue), then 2 hard ones (times, the tide and
// "ask again"; the last one has two culprits).
// To add another beach puzzle, write a new BeachPuzzle class and add it to the list below.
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
                new WhistlePuzzle(),           // Puzzle 4 (easy)
                new BeachHutPuzzle(),          // Puzzle 5 (easy)
                new BottlePuzzle(),            // Puzzle 6 (medium)
                new SwimFlagsPuzzle(),         // Puzzle 7 (medium)
                new FootprintsPuzzle(),        // Puzzle 8 (medium)
                new GoldenSpadePuzzle(),       // Puzzle 9 (hard)
                new GiantHolePuzzle(),         // Puzzle 10 (hard, two culprits)
            },
        };
    }
}
