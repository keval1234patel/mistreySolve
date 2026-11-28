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
        // Always show the clue text, so the player can re-read it
        UIManager.Instance.ShowMessage(clueText);

        // Only the first inspection counts toward the clue counter
        if (!IsFound)
        {
            IsFound = true;
            GameManager.Instance.OnClueFound();
        }
    }
}
