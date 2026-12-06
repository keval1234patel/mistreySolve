using UnityEngine;

// CodeWheel is one number wheel of a CodeLock. Click it to turn it to the next number (0 to 9, then 0 again).
// It does NOT say whether its number is right - the player only finds out by pressing the lock's OPEN button
// with all the wheels set (so the player has to work the code out from the clues, not just keep clicking).
[RequireComponent(typeof(BoxCollider))]
public class CodeWheel : Interactable
{
    // ---------- Set by the game ----------
    public TextMesh numberText;              // the number showing on the wheel
    public string wheelName = "the wheel";   // e.g. "the first wheel"

    // The number the wheel shows now
    public int Number { get; private set; }

    // Set it up: its clickable box (in its own space), and the number it starts on
    public void Setup(Vector3 boxSize, int startNumber)
    {
        GetComponent<BoxCollider>().size = boxSize;
        Number = startNumber;
        promptText = "Turn " + wheelName;
        numberText.text = Number.ToString();
    }

    // Stop it turning (once the lock is open)
    public void Freeze()
    {
        promptText = "";
        GetComponent<BoxCollider>().enabled = false;
    }

    // Clicked: turn to the next number
    public override void Interact()
    {
        Number = (Number + 1) % 10;
        numberText.text = Number.ToString();
    }
}
