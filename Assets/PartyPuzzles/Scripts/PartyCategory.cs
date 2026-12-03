// The fourth category: mysteries at Meera's birthday party, in the family's house on an early evening.
// Eight people are at the party (the family, Dadi, Aarav and Priya, and Mr. Mystico the magician),
// and each puzzle picks its own four suspects.
// 6 easy puzzles first ("Happy Birthday, Meera!", puzzle 4, is a task, not a mystery), then 3 medium (each with
// a trick clue), then "Dadi's Rainbow Punch" (a task done in order), then 2 hard ones (times and "ask again";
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
                new LetterBalloonsPuzzle(),  // Puzzle 4 (easy, not a mystery: spell MEERA with the letter balloons)
                new PartyHatsPuzzle(),       // Puzzle 5 (easy)
                new PuppyPuzzle(),           // Puzzle 6 (easy)
                new MagicWandPuzzle(),       // Puzzle 7 (medium)
                new MeltedIceCreamPuzzle(),  // Puzzle 8 (medium)
                new BubbleFloodPuzzle(),     // Puzzle 9 (medium)
                new PunchRecipePuzzle(),     // Puzzle 10 (medium, not a mystery: Dadi's punch, step by step)
                new MissingPresentPuzzle(),  // Puzzle 11 (hard)
                new CakeMysteryPuzzle(),     // Puzzle 12 (hard, two culprits)
            },
        };
    }
}
