using UnityEngine;

// The things a puzzle can use when it sets itself up: the GameManager and the three
// suspects that are already standing in the kitchen.
public class PuzzleScene
{
    public GameManager game;
    public SuspectNPC rohan;
    public SuspectNPC meera;
    public SuspectNPC dad;
    public Vector3 meeraRightPalm; // centre of Meera's raised right hand (in her body space)
}

// How hard a puzzle is. Shown in the story popup as 1, 2 or 3 magnifying glasses.
// (Stars are kept for rewards the player earns, so difficulty uses magnifying glasses instead.)
public enum PuzzleDifficulty
{
    Easy = 1,   // one magnifying glass
    Medium = 2, // two magnifying glasses
    Hard = 3    // three magnifying glasses
}

// Puzzle is the "recipe" for one mystery. To make a new puzzle, create a class that
// inherits from Puzzle, fill in the texts, add its clues in Build(), and list it in PuzzleLibrary.
public abstract class Puzzle
{
    // Short name, shown as "Puzzle 1 of 2: <Title>"
    public abstract string Title { get; }

    // How hard this puzzle is (Easy unless a puzzle says otherwise)
    public virtual PuzzleDifficulty Difficulty => PuzzleDifficulty.Easy;

    // The story shown before the puzzle starts
    public abstract string Story { get; }

    // The question on the answer button and panel, e.g. "Who ate the cake?"
    public abstract string Question { get; }

    // The suspect's name that is the right answer
    public abstract string Culprit { get; }

    // Message shown when the player picks the right suspect
    public abstract string SolvedText { get; }

    // Message shown for a wrong answer (the player can try again)
    public virtual string WrongText => "Not quite! Look at your clues again.";

    // Message for a wrong answer about one particular suspect. A puzzle can override this
    // to explain why that person is not the culprit (harder puzzles use it to teach the player).
    public virtual string WrongTextFor(string suspectName) => WrongText;

    // Add this puzzle's props, clues and suspect dialogue to the kitchen
    public abstract void Build(PuzzleScene scene);
}
