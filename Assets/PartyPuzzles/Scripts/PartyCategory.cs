// The fourth category: mysteries at Meera's birthday party, in the family's house on an early evening.
// Eight people are at the party (the family, Dadi, Aarav and Priya, and Mr. Mystico the magician),
// and each puzzle picks its own four suspects.
// 5 easy puzzles first, then 3 medium (each with a trick clue), then 2 hard ones (times and "ask again";
// the last one has two culprits).
// To add another party puzzle, write a new PartyPuzzle class and add it to the list below.
public static class PartyCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Party", // used for saving: do not change it later
            Title = "Mystery at the Birthday Party",
            PlaceName = "party",
            BuildPersonForPhoto = PartyPeople.BuildForPhoto, // everyone in their party clothes
            // A cosy early evening: party music only (no background chatter), warm lamps and twinkling fairy lights
            Mood = new PlaceMood { SoundTheme = "party", Outdoors = false, Warmth = 0.11f },
            Description = "It's Meera's birthday! Balloons, presents, cake and a real magician... but things keep going wrong. Can you solve every party mystery?",
            BuildPlace = PartyBuilder.Build,
            Puzzles = new Puzzle[]
            {
                new PoppedBalloonsPuzzle(),  // Puzzle 1 (easy)
                new PeekedPresentsPuzzle(),  // Puzzle 2 (easy)
                new MusicStoppedPuzzle(),    // Puzzle 3 (easy)
                new PartyHatsPuzzle(),       // Puzzle 4 (easy)
                new PuppyPuzzle(),           // Puzzle 5 (easy)
                new MagicWandPuzzle(),       // Puzzle 6 (medium)
                new MeltedIceCreamPuzzle(),  // Puzzle 7 (medium)
                new SeatMixUpPuzzle(),       // Puzzle 8 (medium)
                new MissingPresentPuzzle(),  // Puzzle 9 (hard)
                new CakeMysteryPuzzle(),     // Puzzle 10 (hard, two culprits)
            },
        };
    }
}
