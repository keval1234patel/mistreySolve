using UnityEngine;

// A clue the player can inspect. It looks like a normal part of the scene: it never glows
// and shows no "Press E" prompt, so the player has to notice it. If they get stuck,
// the Hints panel shows each clue's hintText. Inspecting it the first time counts it as "found".
public class ClueObject : Interactable
{
    // The sentence shown on screen when the player inspects this clue
    public string clueText = "A clue!";

    // The tip shown in the Hints panel, telling the player where to look (without giving the clue away)
    public string hintText = "Look around carefully.";

    // Remembers whether this clue was already found, so it only counts once
    public bool IsFound { get; private set; }

    // The suspect who has something new to say once this clue is found ("ask again").
    // Set by SuspectNPC.AddSecondLine; empty for most clues.
    [HideInInspector] public SuspectNPC askAgainSuspect;

    // Another clue hidden in the same place ("look again"). While it is not found yet, this clue's
    // text ends with a tip telling the player to look at the same thing again.
    // Set by SharedClueSpot.SetClues; empty for most clues.
    [HideInInspector] public ClueObject moreToFindHere;

    // The tip added under the clue text while the other clue in the same place is still not found
    const string LookAgainText = "Hmm... look again. Is there something else strange here?";

    // Added under the first clue found in a puzzle
    const string SavedInNotebookText = "(Written in your detective notebook - press N to read it again.)";

    // Awake runs as soon as the clue is created: tell the GameManager about it,
    // so it can count the clues and list their hints in the same order they were added
    void Awake()
    {
        promptText = ""; // no prompt: a clue must not stand out from the rest of the scene
        if (GameManager.Instance != null) GameManager.Instance.RegisterClue(this);
    }

    // Called when the player presses E (or clicks) on this clue
    public override void Interact()
    {
        // Only the first inspection counts toward the clue counter
        bool firstClueOfPuzzle = !IsFound && GameManager.Instance.CluesFound == 0;
        if (!IsFound)
        {
            IsFound = true;
            GameManager.Instance.OnClueFound();

            // A clue found ON someone (muddy shoes, chalky fingers...): they react with a little "Oh no!"
            SuspectNPC owner = GetComponentInParent<SuspectNPC>();
            if (owner != null && !GameManager.Instance.Restoring) owner.ReactToClue(); // (not when a saved case is put back)
        }

        // Always show the clue text, so the player can re-read it.
        // If this clue gives a suspect something new to say, tell the player to go and ask them again.
        string message = clueText;
        if (askAgainSuspect != null && askAgainSuspect.HasNewLineWaiting)
            message += "\n" + AskAgainText(askAgainSuspect.suspectName);
        // If another clue is hidden in the same place and not found yet, tell the player to look again
        if (moreToFindHere != null && !moreToFindHere.IsFound)
            message += "\n" + LookAgainText;
        // The very first clue: tell the player it is kept in their notebook, so they know where to read it again
        if (firstClueOfPuzzle)
            message += "\n" + SavedInNotebookText;
        UIManager.Instance.ShowMessage(message);
    }

    // The tip added under the clue text, e.g. "Hmm... Meera might have more to say now. Ask Meera again!"
    static string AskAgainText(string suspectName)
    {
        return "Hmm... " + suspectName + " might have more to say now. Ask " + suspectName + " again!";
    }
}
