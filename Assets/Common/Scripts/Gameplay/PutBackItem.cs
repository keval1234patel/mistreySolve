using UnityEngine;

// PutBackItem is something lying around that the player must put back in its place ("Put It Back!",
// "Pack Away the Shopping!"). Look at it and click (or press E) to pick it up: it floats in front of you.
// Then click its place (a PutBackOutline): if it belongs there, it flies onto its spot (or into the fridge,
// the cupboard... and disappears inside); if not, it wobbles and stays in your hand.
// PutBackTask decides what happens; this script only moves the item (held, put down, flying home, placed).
[RequireComponent(typeof(BoxCollider))]
public class PutBackItem : Interactable
{
    // ---------- How it looks while held and when it flies home ----------
    static readonly Vector3 HeldOffset = new Vector3(0.32f, -0.3f, 0.8f);         // lower right, in front of the camera
    static readonly Quaternion HeldTilt = Quaternion.Euler(-20f, -25f, -50f);      // held at a slant, so it doesn't block the view
    const float FlySeconds = 0.4f;               // the flight from your hand onto its spot
    const float WobbleSeconds = 0.5f;            // "No, not there!" wobble
    const float WobbleDegrees = 18f;
    const float WobblesPerSecond = 14f;

    // ---------- Set by the puzzle ----------
    public string itemName = "the thing";        // e.g. "the ladle" (used in messages)
    public string shapeHint = "its own shape";   // e.g. "a small round bowl on a long, thin stick"
    public float length = 0.3f;                  // how long it is (metres), for "too big / too small" tips
    public PutBackOutline home;                  // the place where it belongs
    public Transform target;                     // the exact spot it flies to (on a peg, in the fruit bowl, at a door...)
    public bool hideOnArrival;                   // true = it goes inside something (a fridge, a cupboard) and disappears

    // A thing made of parts that go in different places (a jam jar: a glass jar and a metal lid).
    // While holding it, press R to take it apart (see PutBackTask). It has no place of its own.
    public PutBackItem[] splitsInto;
    public string splitTip = "";                 // what to say if the player tries to put it somewhere before taking it apart
    public string splitMessage = "";             // what to say when it comes apart

    // What to say when it is picked up ("" = the task's usual tip, e.g. "Which bin does it go in?")
    public string holdTip = "";

    // Something extra to do when it lands in its place (for example a planted seedling grows), or null
    public System.Action landed;
    // Set from code only (never saved in the scene), so Unity doesn't try to serialize it
    [System.NonSerialized] public TaskStep step; // the task step "put this back"
    public PutBackTask task;                     // the puzzle's task controller

    // ---------- What is happening to it now ----------
    public bool IsHeld { get; private set; }
    public bool IsPlaced { get; private set; }

    BoxCollider area;
    Vector3 restPosition;            // where it was lying (it goes back there if the player picks up something else)
    Quaternion restRotation;
    float wobbleStart = -10f;
    bool flying;
    float flyStart;
    Vector3 flyFromPosition;
    Quaternion flyFromRotation;

    // Remember where it lies, and set its clickable box (size = how big it is, in its own space)
    public void Setup(Vector3 boxSize)
    {
        area = GetComponent<BoxCollider>();
        area.size = boxSize;
        restPosition = transform.position;
        restRotation = transform.rotation;
        promptText = "Pick up " + itemName;
    }

    // Move the spot where it lies (it is put there now, and goes back there if the player swaps it for something else)
    public void LieAt(Vector3 position, Quaternion rotation)
    {
        restPosition = position;
        restRotation = rotation;
        transform.SetParent(null, false);
        transform.SetPositionAndRotation(position, rotation);
    }

    // Clicked: ask the task to pick it up (nothing happens once it is back in its place)
    public override void Interact()
    {
        if (!IsPlaced) task.PickUp(this);
    }

    // Float in front of the camera
    public void Hold(Transform camera)
    {
        IsHeld = true;
        area.enabled = false; // so the player's look-ray goes through it, to the outlines on the board
        transform.SetParent(camera, false);
        transform.localPosition = HeldOffset;
        transform.localRotation = HeldTilt;
    }

    // Put it back down where it was lying
    public void PutDown()
    {
        IsHeld = false;
        transform.SetParent(null, false);
        transform.position = restPosition;
        transform.rotation = restRotation;
        area.enabled = true;
    }

    // "That's not the right spot!": a quick shake in the player's hand
    public void Wobble()
    {
        wobbleStart = Time.time;
    }

    // The right place: fly from the hand to its landing spot
    public void FlyHome()
    {
        IsHeld = false;
        IsPlaced = true;
        promptText = "";
        transform.SetParent(null, true);
        flyFromPosition = transform.position;
        flyFromRotation = transform.rotation;
        flyStart = Time.time;
        flying = true;
    }

    // Continuing a saved task: it is already in its place (no flight, sparkle or message)
    public System.Action landedQuietly;          // instead of "landed" when continuing (null = do "landed": a lamp lights up...)
    public void SnapHome()
    {
        IsHeld = false;
        IsPlaced = true;
        flying = false;
        promptText = "";
        transform.SetParent(target, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        (landedQuietly ?? landed)?.Invoke();
        if (hideOnArrival) gameObject.SetActive(false);
    }

    // Every frame: the wobble while held, or the flight home
    void Update()
    {
        if (IsHeld)
        {
            float t = Time.time - wobbleStart;
            float shake = t < WobbleSeconds ? Mathf.Sin(t * WobblesPerSecond * Mathf.PI * 2f) * WobbleDegrees * (1f - t / WobbleSeconds) : 0f;
            transform.localRotation = HeldTilt * Quaternion.Euler(0f, 0f, shake);
        }
        else if (flying)
        {
            float t = Mathf.Clamp01((Time.time - flyStart) / FlySeconds);
            float smooth = t * t * (3f - 2f * t);
            Vector3 arc = Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.15f; // a little hop on the way
            transform.position = Vector3.Lerp(flyFromPosition, target.position, smooth) + arc;
            transform.rotation = Quaternion.Slerp(flyFromRotation, target.rotation, smooth);
            if (t >= 1f)
            {
                flying = false;
                transform.SetParent(target, false);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
                task.Landed(this);
                landed?.Invoke();
                if (hideOnArrival) gameObject.SetActive(false); // it has gone inside
            }
        }
    }
}
