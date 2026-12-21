using System.Collections.Generic;
using UnityEngine;

// PutBackOutline is a place where items belong in a "put things back" task puzzle:
//   - in "Put It Back!" it is a painted outline (silhouette) on the tool board, for exactly one tool
//   - in "Pack Away the Shopping!" it is a storage place (the fridge, the fruit bowl...) for several things
// Clicking it while holding an item tries to put that item here (PutBackTask checks if it belongs).
// Every place glows softly all the time - empty hands or not, full or not - so the places are easy to spot.
// Because they all glow the same, the glow never gives away the answer (if full places stopped glowing, the last
// ones still glowing would be the answer), so the player matches each item themselves.
// A place can have a door or lid that pops open for a moment when something goes in.
[RequireComponent(typeof(BoxCollider))]
public class PutBackOutline : Interactable
{
    // ---------- Glow ----------
    static readonly Color SoftGlow = new Color(0.25f, 0.23f, 0.18f);      // "things are kept here"
    const float PulsesPerSecond = 1.2f;

    // ---------- The door "pop" ----------
    const float DoorPopSeconds = 0.9f;   // open and shut again

    // ---------- Set by the puzzle ----------
    public readonly List<PutBackItem> accepts = new List<PutBackItem>(); // the items that belong here
    public Transform hangPoint;                     // where a single item hangs (for one-item outlines)
    public Renderer[] paint;                        // the parts that glow (a painted outline, or a label)
    public PutBackTask task;
    public string placeName = "here";               // e.g. "the fridge" (used in messages)
    // While holding something made of parts. On a phone " (R)" is dropped: the glowing "Take apart" button is next to it
    const string TakeApartFirstPrompt = "First take {0} apart (R)";
    public string holdingPrompt = "Hang {0} here";  // the prompt while holding an item ({0} = the item's name)
    public string emptyHandsPrompt = "What belongs here?";  // the prompt with empty hands
    public string emptyHandsText = "Something belongs here. Find it, then click here!"; // the message when clicked with empty hands
    public System.Action onEmptyHands;              // instead of that message: something else to do (e.g. a person asks for something)
    public Transform door;                          // a door or lid that pops open when something goes in (optional)
    public Vector3 doorOpenTurn;                    // how it turns when it opens (degrees)
    public int capacity;                            // how many items fit here (0 = every item it accepts); e.g. a hook that
                                                    // takes either of two "E" balloons, but only one of them
    public bool inOrder;                            // the items must go in one by one, in the order of "accepts" (a recipe)

    // True once every item that belongs here is in (or on its way)
    public bool IsFilled { get; private set; }

    BoxCollider area;
    int itemsComing;                     // items accepted so far
    Quaternion doorShut;
    float doorPopStart = -10f;

    // Set its clickable box (in its own space), and get the glowing parts ready
    public void Setup(Vector3 boxSize, Vector3 boxCentre)
    {
        area = GetComponent<BoxCollider>();
        area.size = boxSize;
        area.center = boxCentre;
        if (paint == null) paint = new Renderer[0];
        foreach (Renderer part in paint)
        {
            part.material.EnableKeyword("_EMISSION");
            part.material.SetColor("_EmissionColor", Color.black);
        }
        if (door != null) doorShut = door.localRotation;
    }

    // How many items have gone in so far
    public int ItemsIn => itemsComing;

    // The item that must go in next, for a place that takes them in order (null when it is full)
    public PutBackItem NextInOrder => itemsComing < accepts.Count ? accepts[itemsComing] : null;

    // Does this item belong here (now)? In a place that takes things in order, only the next one does.
    public bool Accepts(PutBackItem item) => inOrder ? item == NextInOrder : accepts.Contains(item);

    // Clicked: let the task decide (does the item in the player's hand belong here?)
    public override void Interact()
    {
        if (!IsFilled) task.TryPlace(this);
    }

    // An item that belongs here has been accepted: once all of them are in, the place is full
    public void TakeItem()
    {
        itemsComing++;
        if (itemsComing >= (capacity > 0 ? capacity : accepts.Count))
        {
            IsFilled = true;
            area.enabled = false;
            promptText = "";
        }
    }

    // An item has just gone in: pop the door open and shut
    public void PopDoor()
    {
        doorPopStart = Time.time;
    }

    // Every frame: the prompt text, the glow and the door
    void Update()
    {
        if (door != null)
        {
            float t = (Time.time - doorPopStart) / DoorPopSeconds;
            float open = t >= 0f && t < 1f ? Mathf.Sin(t * Mathf.PI) : 0f;
            door.localRotation = doorShut * Quaternion.Euler(doorOpenTurn * open);
        }

        // The same soft glow on every place, always (also when it is full): it never gives away the right one
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * PulsesPerSecond * Mathf.PI * 2f);
        SetGlow(SoftGlow * pulse);

        if (IsFilled) return;
        PutBackItem held = task.Held;
        // Something made of parts (a jar with its lid) goes in no place until it is taken apart: say that first
        bool mustTakeApart = held != null && held.splitsInto != null && held.splitsInto.Length > 0;
        promptText = held == null ? emptyHandsPrompt
                   : mustTakeApart ? string.Format(TakeApartFirstPrompt, held.itemName)
                   : string.Format(holdingPrompt, held.itemName);
    }

    void SetGlow(Color colour)
    {
        foreach (Renderer part in paint) part.material.SetColor("_EmissionColor", colour);
    }
}
