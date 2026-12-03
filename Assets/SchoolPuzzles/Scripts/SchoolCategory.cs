// The third category: mysteries at Sunrise Public School, with the children of Class 5B, their teacher
// Mrs. Sharma, the principal Mr. Kapoor and Gopal the watchman. Each puzzle has its own four suspects.
// 6 easy puzzles first ("Lost Property Rescue!", puzzle 4, is a task, not a mystery), then 3 medium (each with
// a trick clue), then "Lunch Box Mix-Up!" (a task solved with clues), then 2 hard ones ("ask again" and times;
// the last one has two culprits).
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
                new BlackboardPuzzle(),       // Puzzle 1 (easy)
                new LunchBoxPuzzle(),         // Puzzle 2 (easy)
                new FlowerPotPuzzle(),        // Puzzle 3 (easy)
                new LostPropertyPuzzle(),     // Puzzle 4 (easy, not a mystery: return the lost things to the cubbies)
                new YellowFootprintsPuzzle(), // Puzzle 5 (easy)
                new PaperPlanesPuzzle(),      // Puzzle 6 (easy)
                new SchoolPlaygroundHuntPuzzle(), // Puzzle 7 (easy treasure hunt)
                new SchoolHidingHuntPuzzle(),  // Puzzle 8 (medium treasure hunt: hiding words)
                new SqueakyCupboardPuzzle(),  // Puzzle 9 (medium)
                new VanishingTrophyPuzzle(),  // Puzzle 10 (medium)
                new MrBonesPuzzle(),          // Puzzle 11 (medium)
                new LunchBoxMixUpPuzzle(),    // Puzzle 12 (medium, not a mystery: whose lunch box is whose?)
                new SchoolRiddleHuntPuzzle(),  // Puzzle 13 (a little harder treasure hunt: riddles)
                new EarlyBellPuzzle(),        // Puzzle 14 (hard)
                new SecretPlanPuzzle(),       // Puzzle 15 (hard, two culprits)
            },
        };
    }
}
