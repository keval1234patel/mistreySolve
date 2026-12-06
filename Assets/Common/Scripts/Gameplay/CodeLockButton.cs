using UnityEngine;

// CodeLockButton is the OPEN button on a CodeLock: clicking it tries the numbers the wheels show now.
[RequireComponent(typeof(BoxCollider))]
public class CodeLockButton : Interactable
{
    public CodeLock codeLock;   // the lock this button tries to open

    // Set it up: its clickable box (in its own space)
    public void Setup(Vector3 boxSize)
    {
        GetComponent<BoxCollider>().size = boxSize;
        promptText = "Press OPEN to try the code";
    }

    // Clicked: try the code (and stop being clickable once it's open)
    public override void Interact()
    {
        codeLock.TryOpen();
        if (codeLock.IsOpen)
        {
            promptText = "";
            GetComponent<BoxCollider>().enabled = false;
        }
    }
}
