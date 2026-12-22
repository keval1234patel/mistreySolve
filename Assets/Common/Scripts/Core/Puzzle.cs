using System.Collections.Generic;
using UnityEngine;

// The things a puzzle can use when it sets itself up: the GameManager and the
// suspects that are already standing in the place (kitchen, garden...).
public class PuzzleScene
{
    // Everyone standing in the place, by name (the school fills these in, because each school
    // puzzle has its own four people). rightPalms = centre of each person's right hand (in their body space).
    public readonly Dictionary<string, SuspectNPC> people = new Dictionary<string, SuspectNPC>();
    public readonly Dictionary<string, Vector3> rightPalms = new Dictionary<string, Vector3>();

    public GameManager game;
    public SuspectNPC rohan;
    public SuspectNPC meera;
    public SuspectNPC dad;
    public Vector3 meeraRightPalm; // centre of Meera's raised right hand (in her body space)
    public Vector3 rohanRightPalm; // centre of Rohan's free right hand, hanging by his side (in his body space)
    public Vector3 dadMug;         // centre of the coffee mug in Dad's hand (in his body space)

    // Raju the gardener (only in the garden; null in the kitchen)
    public SuspectNPC raju;
    public Vector3 rajuRightPalm;  // centre of Raju's free right hand (in his body space)
    public Transform rajuHat;      // his straw hat (a puzzle can take it off him)
}

// How hard a puzzle is. Shown in the story popup as 1, 2 or 3 magnifying glasses.
// (Stars are kept for rewards the player earns, so difficulty uses magnifying glasses instead.)
public enum PuzzleDifficulty
{
    Easy = 1,   // one magnifying glass
    Medium = 2, // two magnifying glasses
    Hard = 3    // three magnifying glasses
}

// One clue and what it means, for "Show answer"
public class ClueMeaning
{
    public readonly string clue, meaning;
    public ClueMeaning(string clue, string meaning) { this.clue = clue; this.meaning = meaning; }
}

// The whole answer of a mystery, explained: who did it, what happened, what every clue means and how to work it out.
// Shown by "Show answer" at the bottom of the Hints panel.
public class AnswerGuide
{
    public readonly string who, whatHappened;
    public readonly ClueMeaning[] clues; // in the same order as the puzzle's clues
    public readonly string[] steps;
    public AnswerGuide(string who, string whatHappened, ClueMeaning[] clues, string[] steps)
    {
        this.who = who;
        this.whatHappened = whatHappened;
        this.clues = clues;
        this.steps = steps;
    }
}

// Puzzle is the "recipe" for one mystery. To make a new puzzle, create a class that
// inherits from Puzzle, fill in the texts, add its clues in Build(), and list it in PuzzleLibrary.
public abstract class Puzzle
{
    // Short name, shown as "Puzzle 1 of 2: <Title>"
    public abstract string Title { get; }

    // How hard this puzzle is (Easy unless a puzzle says otherwise)
    public virtual PuzzleDifficulty Difficulty => PuzzleDifficulty.Easy;

    // ---------- Task puzzles (not mysteries) ----------
    // A "task" puzzle, like "Put It Back!", has no clues to find and no culprit to name: the player does a job
    // (its TaskSteps, see GameManager.RegisterTaskStep), and the puzzle is solved as soon as every step is done.
    public virtual bool IsTask => false;

    // What the counter at the top of the screen says while playing a task, e.g. "Tools put back"
    public virtual string TaskCounterText => "Done";

    // The big title of the "solved" popup, and the words on its rubber stamp
    public virtual string SolvedTitle => IsTask ? "All done!" : "Case closed!";
    public virtual string StampText => IsTask ? "WELL DONE!" : "CASE CLOSED";

    // The heading over the people's cards on the story screen
    public virtual string PeopleHeading => IsTask ? "Meet the family" : "Meet the suspects";

    // The story shown before the puzzle starts
    public abstract string Story { get; }

    // The question on the answer button and panel, e.g. "Who ate the cake?"
    public abstract string Question { get; }

    // The suspect's name that is the right answer
    public abstract string Culprit { get; }

    // Everyone who did it. Usually just the Culprit; a puzzle where several people did it lists them all.
    public virtual string[] Culprits => new[] { Culprit };

    // True if the answer panel should let the player pick more than one suspect.
    // (Set it on puzzles with several culprits; the panel then does not give away how many there are.)
    public virtual bool AskForSeveralCulprits => false;

    // The question as the player sees it: when several people did it, it says how many, so nobody stops at one
    public string QuestionForPlayer => AskForSeveralCulprits ? Question + " (" + NumberWord(Culprits.Length) + " people did it!)" : Question;

    // 2 -> "TWO" (small numbers as words, for messages)
    public static string NumberWord(int n)
    {
        string[] words = { "NO", "ONE", "TWO", "THREE", "FOUR", "FIVE" };
        return n >= 0 && n < words.Length ? words[n] : n.ToString();
    }

    // Message shown when the player picks the right suspect
    public abstract string SolvedText { get; }

    // The answer explained, for "Show answer" in the Hints panel (null = this puzzle doesn't offer it).
    // Every category's mysteries have their words in AnswerBook (one <Category>Answers file each).
    public virtual AnswerGuide Answer => AnswerBook.For(this);

    // Message shown for a wrong answer (the player can try again)
    public virtual string WrongText => "Not quite! Look at your clues again.";

    // Message for a wrong answer about one particular suspect. A puzzle can override this
    // to explain why that person is not the culprit (harder puzzles use it to teach the player).
    public virtual string WrongTextFor(string suspectName) => WrongText;

    // Message for a wrong answer when the player picked one or more suspects.
    // By default one suspect uses WrongTextFor; puzzles with several culprits can explain mixed answers.
    public virtual string WrongTextForChoice(string[] chosen) => chosen.Length == 1 ? WrongTextFor(chosen[0]) : WrongText;

    // Add this puzzle's props, clues and suspect dialogue to the kitchen
    public abstract void Build(PuzzleScene scene);
}
