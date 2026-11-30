// The third category: mysteries at Sunrise Public School, with the children of Class 5B, their teacher
// Mrs. Sharma, the principal Mr. Kapoor and Gopal the watchman. Each puzzle has its own four suspects.
// 5 easy puzzles first, then 3 medium (each with a trick clue), then 2 hard ones ("ask again" and times;
// the last one has two culprits).
// To add another school puzzle, write a new SchoolPuzzle class and add it to the list below.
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
                new BlackboardPuzzle(),       // Puzzle 1 (easy)
                new LunchBoxPuzzle(),         // Puzzle 2 (easy)
                new FlowerPotPuzzle(),        // Puzzle 3 (easy)
                new YellowFootprintsPuzzle(), // Puzzle 4 (easy)
                new PaperPlanesPuzzle(),      // Puzzle 5 (easy)
                new SqueakyCupboardPuzzle(),  // Puzzle 6 (medium)
                new VanishingTrophyPuzzle(),  // Puzzle 7 (medium)
                new MrBonesPuzzle(),          // Puzzle 8 (medium)
                new EarlyBellPuzzle(),        // Puzzle 9 (hard)
                new SecretPlanPuzzle(),       // Puzzle 10 (hard, two culprits)
            },
        };
    }
}
