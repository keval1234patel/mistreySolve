using UnityEngine;

// Interactable is the "parent" script for anything the player can look at and press E on.
// ClueObject and SuspectNPC both inherit from it, so the PlayerController only needs
// to know about this one type.
public abstract class Interactable : MonoBehaviour
{
    // Text shown in the middle of the screen when the player looks at this object
    public string promptText = "Press E";

    // Called by the PlayerController when the player presses E (or clicks) on this object.
    // Each child class decides what actually happens.
    public abstract void Interact();
}
