using UnityEngine;

// FindSpot is something the player must find and click in one of the "find it" games:
//   - What Changed?    : a thing that changed while the player's eyes were closed
//   - Hide and Seek    : a hiding place where someone is hiding
//   - Sound Detective  : the thing making the sound
// It is an invisible clickable box. Each game decides when it can be clicked (Active) and what happens then
// (the "found" action). Finding it counts as one task step, with a sparkle and a "ding".
[RequireComponent(typeof(BoxCollider))]
public class FindSpot : Interactable
{
    // ---------- Set by the game ----------
    // Set from code only (never saved in the scene), so Unity doesn't try to serialize it
    [System.NonSerialized] public TaskStep step; // the task step "find this"
    [TextArea] public string foundText = "";   // what the message says when it is found
    public System.Action found;                // something extra to do when it is found (or null)

    public System.Action foundQuietly;         // when continuing a saved task: what to do instead of "found" (null = do "found")
    [System.NonSerialized] public bool canBeRedone = true; // false for quick timed games that can't be continued half way

    public bool IsFound { get; private set; }

    // Continuing a saved task: it was found last time (no sparkle, message or "ding")
    public void FindQuietly()
    {
        if (IsFound) return;
        IsFound = true;
        if (area != null) area.enabled = false;
        promptText = "";
        (foundQuietly ?? found)?.Invoke();
    }

    BoxCollider area;

    // Make a find spot: an invisible box at "position" (in the world), "size" big. prompt = what it says when looked at
    // ("" = nothing, so it doesn't give itself away).
    public static FindSpot Create(string name, Vector3 position, Vector3 size, string prompt, string text, TaskStep step)
    {
        FindSpot spot = new GameObject("Find Spot - " + name).AddComponent<FindSpot>();
        spot.transform.position = position;
        spot.area = spot.GetComponent<BoxCollider>();
        spot.area.size = size;
        spot.promptText = prompt;
        spot.foundText = text;
        spot.step = step;
        return spot;
    }

    // Switch it on or off (it can only be looked at and clicked while it is on)
    public bool Active
    {
        get => area != null && area.enabled;
        set { if (area != null) area.enabled = value && !IsFound; }
    }

    // Clicked: found!
    public override void Interact()
    {
        if (IsFound) return;
        IsFound = true;
        area.enabled = false;
        promptText = "";
        SparkleBurst.Spawn(transform.position);
        if (!string.IsNullOrEmpty(foundText)) UIManager.Instance.ShowMessage(foundText);
        found?.Invoke();
        GameManager.Instance.OnTaskStepDone(step);
    }
}
