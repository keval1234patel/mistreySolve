using UnityEngine;

// ReadableSign is something the player can look at and click to read, like a recipe card or an instructions note.
// Unlike a clue, it is not counted and it shows a prompt ("Read the recipe card"), because it is meant to be found.
[RequireComponent(typeof(BoxCollider))]
public class ReadableSign : Interactable
{
    // The words shown at the bottom of the screen when it is clicked
    [TextArea] public string text = "";

    // Set its words, its prompt and its clickable box (in its own space)
    public void Setup(string prompt, string words, Vector3 boxSize, Vector3 boxCentre)
    {
        promptText = prompt;
        text = words;
        BoxCollider area = GetComponent<BoxCollider>();
        area.size = boxSize;
        area.center = boxCentre;
    }

    // Clicked: show what it says
    public override void Interact()
    {
        UIManager.Instance.ShowMessage(text);
    }
}
