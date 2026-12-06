// The third category: mysteries at Sunrise Public School, with the children of Class 5B, their teacher
// Mrs. Sharma, the principal Mr. Kapoor and Gopal the watchman. Each puzzle has its own four suspects.
// 20 puzzles: mysteries and other kinds of game take turns, in the same order of kinds as the kitchen
// (put it back, treasure hunts, delivery helper, hide and seek, what changed?, sound detective, crack the code),
// getting harder towards the end (the last one has two culprits).
// To add another school puzzle, write a new SchoolPuzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
public static class SchoolCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "School", // used for saving: do not change it later
            Title = "School Day Secrets",
            PlaceName = "school",
            BuildPersonForPhoto = SchoolPeople.BuildForPhoto, // the children in their school uniforms
            // A fresh school morning: children playing in the distance, dust in the sunlight in Class 5B and the lab
            Mood = new PlaceMood
            {
                SoundTheme = "school", Outdoors = true, Warmth = 0.02f,
                DustAreas = new[]
                {
                    new UnityEngine.Bounds(new UnityEngine.Vector3(-8f, 1.8f, 7f), new UnityEngine.Vector3(9f, 2.4f, 7f)),
                    new UnityEngine.Bounds(new UnityEngine.Vector3(0.5f, 1.8f, 7f), new UnityEngine.Vector3(6f, 2.4f, 7f)),
                },
            },
            Description = "Strange things keep happening at Sunrise Public School! Meet the children, the teachers and the watchman, look for clues, and find out who did it.",
            BuildPlace = SchoolBuilder.Build,
            Puzzles = new Puzzle[]
            {
                // Mysteries and other games take turns (the same kinds in the same order as the kitchen), getting harder
                new BlackboardPuzzle(),       // Puzzle 1  - Mystery (easy)
                new LostPropertyPuzzle(),     // Puzzle 2  - Put It Back (easy)
                new LunchBoxPuzzle(),         // Puzzle 3  - Mystery (easy)
                new SchoolPlaygroundHuntPuzzle(), // Puzzle 4  - Treasure Hunt (easy)
                new SchoolHelperPuzzle(),     // Puzzle 5  - Delivery Helper (easy)
                new FlowerPotPuzzle(),        // Puzzle 6  - Mystery (easy)
                new SchoolHideSeekPuzzle(),   // Puzzle 7  - Hide and Seek (easy)
                new YellowFootprintsPuzzle(), // Puzzle 8  - Mystery (easy)
                new SchoolWhatChangedPuzzle(), // Puzzle 9  - What Changed? (easy)
                new PaperPlanesPuzzle(),      // Puzzle 10 - Mystery (easy)
                new SchoolSoundsPuzzle(),     // Puzzle 11 - Sound Detective (easy)
                new SqueakyCupboardPuzzle(),  // Puzzle 12 - Mystery (medium)
                new SharmaPrizeBoxPuzzle(),   // Puzzle 13 - Crack the Code (easy)
                new VanishingTrophyPuzzle(),  // Puzzle 14 - Mystery (medium)
                new SchoolHidingHuntPuzzle(), // Puzzle 15 - Treasure Hunt (medium)
                new MrBonesPuzzle(),          // Puzzle 16 - Mystery (medium)
                new LunchBoxMixUpPuzzle(),    // Puzzle 17 - Task (medium)
                new EarlyBellPuzzle(),        // Puzzle 18 - Mystery (hard)
                new SchoolRiddleHuntPuzzle(), // Puzzle 19 - Treasure Hunt (a little harder)
                new SecretPlanPuzzle(),       // Puzzle 20 - Mystery (hard, the big finale)
            },
        };
    }
}
