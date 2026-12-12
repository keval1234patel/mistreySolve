// The eighth category: mysteries on Star Base Seven, a friendly space station high above the Earth.
// Eight people are on the station (the family: Rohan, Meera, Dad, Mom and Dadi, on a space holiday, and the crew:
// Commander Asha, Dr. Osei the scientist and Chef Marco the space cook), and each puzzle picks its own four suspects.
// 20 puzzles: mysteries and other kinds of game take turns, in the same order of kinds as the kitchen
// (put it back, treasure hunts, delivery helper, hide and seek, what changed?, sound detective, crack the code),
// getting harder towards the end (the last one has two culprits).
// To add another space puzzle, write a new SpacePuzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
public static class SpaceCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Space", // used for saving: do not change it later
            Title = "Space Station Secrets",
            PlaceName = "space station",
            BuildPersonForPhoto = SpacePeople.BuildForPhoto,
            // Inside a space station: the hum of the machines, soft beeps, and a dreamy, starry tune
            Mood = new PlaceMood { SoundTheme = "space", Outdoors = false, Warmth = 0.02f },
            Description = "Blast off to Star Base Seven! Moon rocks vanish, robots play football and ice cream disappears. Can you solve " +
                "every case?",
            BuildPlace = SpaceBuilder.Build,
            Puzzles = new Puzzle[]
            {
                // Mysteries and other games take turns (the same kinds in the same order as the kitchen), getting harder
                new MissingMoonRockPuzzle(),      // Puzzle 1  - Mystery (easy)
                new HelmetShelfPuzzle(),          // Puzzle 2  - Put It Back (easy)
                new SpacePizzaPuzzle(),           // Puzzle 3  - Mystery (easy)
                new SpaceHuntPuzzle(),            // Puzzle 4  - Treasure Hunt (easy)
                new SpaceHelperPuzzle(),          // Puzzle 5  - Delivery Helper (easy)
                new MissingHelmetPuzzle(),        // Puzzle 6  - Mystery (easy)
                new SpaceHideSeekPuzzle(),        // Puzzle 7  - Hide and Seek (easy)
                new TomatoMysteryPuzzle(),        // Puzzle 8  - Mystery (easy)
                new SpaceWhatChangedPuzzle(),     // Puzzle 9  - What Changed? (easy)
                new DiscoStationPuzzle(),         // Puzzle 10 - Mystery (easy)
                new SpaceSoundsPuzzle(),          // Puzzle 11 - Sound Detective (easy)
                new RobotFootballPuzzle(),        // Puzzle 12 - Mystery (medium)
                new MissionBoxPuzzle(),           // Puzzle 13 - Crack the Code (easy)
                new StarMapPuzzle(),              // Puzzle 14 - Mystery (medium)
                new SpaceHidingHuntPuzzle(),      // Puzzle 15 - Treasure Hunt (medium)
                new StickyDeskPuzzle(),           // Puzzle 16 - Mystery (medium)
                new PlanetLineUpPuzzle(),         // Puzzle 17 - Put It Back (medium)
                new EarlyAlarmPuzzle(),           // Puzzle 18 - Mystery (hard)
                new SpaceRiddleHuntPuzzle(),      // Puzzle 19 - Treasure Hunt (a little harder)
                new IceCreamMysteryPuzzle(),      // Puzzle 20 - Mystery (hard, the big finale: two culprits)
            },
        };
    }
}
