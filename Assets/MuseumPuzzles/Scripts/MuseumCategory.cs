// The tenth category: mysteries at the Hilltop City Museum, on a family day out.
// Eight people are at the museum (the family: Rohan, Meera, Dad, Mom and Dadi, and the museum people: Mr. Das the
// guard, Dr. Iyer the curator and Nina the guide), and each puzzle picks its own four.
// 20 puzzles: mysteries and other kinds of game take turns, in the same order of kinds as the kitchen
// (put it back, treasure hunts, delivery helper, hide and seek, what changed?, sound detective, crack the code),
// getting a little harder towards the end (the last one has two culprits).
// To add another museum puzzle, write a new MuseumPuzzle class and add it to the list below.
// Every category has 3 treasure hunts (easy, medium and a little harder) among its puzzles.
public static class MuseumCategory
{
    // Make the category with its title, description, place builder and puzzles
    public static PuzzleCategory Create()
    {
        return new PuzzleCategory
        {
            Id = "Museum", // used for saving: do not change it later
            Title = "Museum Mysteries",
            PlaceName = "museum",
            BuildPersonForPhoto = MuseumPeople.BuildForPhoto,
            // A big, quiet museum hall: soft footsteps and echoes, a ticking clock, and a calm, curious tune
            Mood = new PlaceMood { SoundTheme = "museum", Outdoors = false, Warmth = 0.04f,
                DustAreas = new[] { new UnityEngine.Bounds(new UnityEngine.Vector3(0f, 2.6f, 0f), new UnityEngine.Vector3(20f, 3f, 14f)) } },
            Description = "A day at the Hilltop City Museum! A dinosaur egg goes missing, a painting hangs upside down " +
                "and a mummy gets a scarf. Can you solve every case?",
            BuildPlace = MuseumBuilder.Build,
            Puzzles = new Puzzle[]
            {
                // Mysteries and other games take turns (the same kinds in the same order as the kitchen), getting harder
                new ChocolatePrintsPuzzle(),      // Puzzle 1  - Mystery (easy)
                new BackToRoomsPuzzle(),          // Puzzle 2  - Put It Back (easy)
                new MuddyShoesPuzzle(),           // Puzzle 3  - Mystery (easy)
                new MuseumHuntPuzzle(),           // Puzzle 4  - Treasure Hunt (easy)
                new MuseumHelperPuzzle(),         // Puzzle 5  - Delivery Helper (easy)
                new CatBowPuzzle(),               // Puzzle 6  - Mystery (easy)
                new MuseumHideSeekPuzzle(),       // Puzzle 7  - Hide and Seek (easy)
                new MissingToothPuzzle(),         // Puzzle 8  - Mystery (easy)
                new MuseumWhatChangedPuzzle(),    // Puzzle 9  - What Changed? (easy)
                new UpsideDownPaintingPuzzle(),   // Puzzle 10 - Mystery (easy)
                new MuseumSoundsPuzzle(),         // Puzzle 11 - Sound Detective (easy)
                new MummyScarfPuzzle(),           // Puzzle 12 - Mystery (medium)
                new MuseumCodePuzzle(),           // Puzzle 13 - Crack the Code (easy)
                new KnightSandwichPuzzle(),       // Puzzle 14 - Mystery (medium)
                new MuseumHidingHuntPuzzle(),     // Puzzle 15 - Treasure Hunt (medium)
                new GlitterTrailPuzzle(),         // Puzzle 16 - Mystery (medium)
                new ShapeMatchPuzzle(),           // Puzzle 17 - Put It Back (medium)
                new DinoEggPuzzle(),              // Puzzle 18 - Mystery (hard)
                new MuseumRiddleHuntPuzzle(),     // Puzzle 19 - Treasure Hunt (a little harder)
                new NightPizzaPuzzle(),           // Puzzle 20 - Mystery (hard, the big finale: two culprits)
            },
        };
    }
}
