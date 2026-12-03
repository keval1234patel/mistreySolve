// The fifth category: mysteries at the town carnival, on a starry night full of lights.
// Eight people are at the carnival (the family: Rohan, Meera, Dad, Mom and Dadi, and the people who work there:
// Mr. Singh the owner, Bubbles the Clown and Auntie Rosa), and each puzzle picks its own four suspects.
// 6 easy puzzles first ("Ride Ticket Rush!", puzzle 4, is a counting task, not a mystery), then 3 medium (each with
// a trick clue), then "Light Up the Carousel!" (a pattern task), then 2 hard ones (times and "ask again";
// the last one has two culprits).
// To add another carnival puzzle, write a new CarnivalPuzzle class and add it to the list below.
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
            Description = "The carnival is in town! Rides, candy floss, games and a real clown... but someone keeps causing trouble. Can you solve every carnival caper?",
            BuildPlace = CarnivalBuilder.Build,
            Puzzles = new Puzzle[]
            {
                new CandyFlossPuzzle(),        // Puzzle 1 (easy)
                new RunawayBalloonsPuzzle(),   // Puzzle 2 (easy)
                new CarouselStoppedPuzzle(),   // Puzzle 3 (easy)
                new RideTicketsPuzzle(),       // Puzzle 4 (easy, not a mystery: count the tickets for each ride)
                new PopcornPuzzle(),           // Puzzle 5 (easy)
                new GiantTeddyPuzzle(),        // Puzzle 6 (easy)
                new RingTossPuzzle(),          // Puzzle 7 (medium)
                new StrongmanBellPuzzle(),     // Puzzle 8 (medium)
                new MirrorMazePuzzle(),        // Puzzle 9 (medium)
                new CarouselLightsPuzzle(),    // Puzzle 10 (medium, not a mystery: complete the light patterns)
                new TicketBoxPuzzle(),         // Puzzle 11 (hard)
                new GoatsPuzzle(),             // Puzzle 12 (hard, two culprits)
            },
        };
    }
}
