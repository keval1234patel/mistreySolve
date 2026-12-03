// A TaskStep is one job in a "task" puzzle (a puzzle that is not a mystery), for example
// "hang the ladle back on the tool board" in "Put It Back!". The puzzle is solved when every step is done.
// Like clues, the steps are listed in the Hints panel (with their hint) and in the notebook (once done).
public class TaskStep
{
    // What it is, for lists like the notebook, e.g. "the ladle"
    public string name;

    // The tip shown in the Hints panel, e.g. "The ladle fell into the sink."
    public string hint;

    // True once this step has been done
    public bool IsDone { get; private set; }

    // Make a step with its name and hint
    public TaskStep(string stepName, string hintText)
    {
        name = stepName;
        hint = hintText;
    }

    // Mark the step as done (only GameManager calls this, so it can count it)
    public void MarkDone() => IsDone = true;
}
