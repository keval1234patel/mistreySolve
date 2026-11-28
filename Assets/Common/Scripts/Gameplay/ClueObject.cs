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
        if (!IsFound)
        {
            IsFound = true;
            GameManager.Instance.OnClueFound();
        }

        // Always show the clue text, so the player can re-read it.
        // If this clue gives a suspect something new to say, tell the player to go and ask them again.
        string message = clueText;
        if (askAgainSuspect != null && askAgainSuspect.HasNewLineWaiting)
            message += "\n" + AskAgainText(askAgainSuspect.suspectName);
        UIManager.Instance.ShowMessage(message);
    }

    // The tip added under the clue text, e.g. "Hmm... Meera might have more to say now. Ask Meera again!"
    static string AskAgainText(string suspectName)
    {
        return "Hmm... " + suspectName + " might have more to say now. Ask " + suspectName + " again!";
    }
}
