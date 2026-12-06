// The fourth category: mysteries at Meera's birthday party, in the family's house on an early evening.
// Eight people are at the party (the family, Dadi, Aarav and Priya, and Mr. Mystico the magician),
// and each puzzle picks its own four suspects.
// 20 puzzles: mysteries and other kinds of game take turns, in the same order of kinds as the kitchen
// (put it back, treasure hunts, delivery helper, hide and seek, what changed?, sound detective, crack the code),
// getting harder towards the end (the last one has two culprits).
// To add another party puzzle, write a new PartyPuzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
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
                // Mysteries and other games take turns (the same kinds in the same order as the kitchen), getting harder
                new PoppedBalloonsPuzzle(),   // Puzzle 1  - Mystery (easy)
                new LetterBalloonsPuzzle(),   // Puzzle 2  - Put It Back (easy)
                new PeekedPresentsPuzzle(),   // Puzzle 3  - Mystery (easy)
                new PartyGameHuntPuzzle(),    // Puzzle 4  - Treasure Hunt (easy)
                new PartyHelperPuzzle(),      // Puzzle 5  - Delivery Helper (easy)
                new MusicStoppedPuzzle(),     // Puzzle 6  - Mystery (easy)
                new PartyHideSeekPuzzle(),    // Puzzle 7  - Hide and Seek (easy)
                new PartyHatsPuzzle(),        // Puzzle 8  - Mystery (easy)
                new PartyWhatChangedPuzzle(), // Puzzle 9  - What Changed? (easy)
                new PuppyPuzzle(),            // Puzzle 10 - Mystery (easy)
                new PartySoundsPuzzle(),      // Puzzle 11 - Sound Detective (easy)
                new MagicWandPuzzle(),        // Puzzle 12 - Mystery (medium)
                new DadiSurpriseBoxPuzzle(),  // Puzzle 13 - Crack the Code (easy)
                new MeltedIceCreamPuzzle(),   // Puzzle 14 - Mystery (medium)
                new PartyHidingHuntPuzzle(),  // Puzzle 15 - Treasure Hunt (medium)
                new BubbleFloodPuzzle(),      // Puzzle 16 - Mystery (medium)
                new PunchRecipePuzzle(),      // Puzzle 17 - Task (medium)
                new MissingPresentPuzzle(),   // Puzzle 18 - Mystery (hard)
                new PartyRiddleHuntPuzzle(),  // Puzzle 19 - Treasure Hunt (a little harder)
                new CakeMysteryPuzzle(),      // Puzzle 20 - Mystery (hard, the big finale)
            },
        };
    }
}
