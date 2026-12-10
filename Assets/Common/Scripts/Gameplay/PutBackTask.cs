using UnityEngine;

// PutBackTask runs a "put things in their place" puzzle ("Put It Back!", "Pack Away the Shopping!"):
// the player picks up items lying around and puts each one in the place where it belongs.
//   - Click an item: you hold it (one at a time; clicking another item swaps them)
//   - Click its place: it flies there with a sparkle and a "ding" (a task step done)
//   - Click the wrong place: it wobbles, a tip says why it doesn't belong there, and it costs a star (like a wrong answer)
//   - Click a place with empty hands: it tells you what belongs there
// When every item is in its place, GameManager solves the puzzle.
public class PutBackTask : MonoBehaviour
{
    // A long or short shape is "too big" / "too small" when the lengths differ by more than this
    const float SizeDifference = 1.2f;

    // ---------- Things made of parts (a jar and its lid) ----------
    const KeyCode SplitKey = KeyCode.R;          // press R while holding it to take it apart
    const float DropDistance = 0.8f;             // the other parts drop on the ground this far in front of the player
    const float DropGap = 0.18f;                 // ...side by side

    // What the player says when an item clicks into its place (in turn)
    static readonly string[] Cheers = { "Perfect fit!", "Click! It fits!", "Yes! That's its place.", "Great job!", "Spot on!", "Brilliant!" };

    // The tip when an item is put in the wrong place. A puzzle can give its own (e.g. "Ice cream would melt in
    // the fridge!"); without one, the tip compares the item's shape and size with the outline's.
    public System.Func<PutBackItem, PutBackOutline, string> wrongPlaceTip;

    // The item in the player's hand (null = empty hands)
    public PutBackItem Held { get; private set; }

    Transform playerCamera;
    int cheerIndex;

    // Remember the player's camera (held items float in front of it)
    public void Setup(Transform cameraTransform)
    {
        playerCamera = cameraTransform;
    }

    // Pick up an item (putting down the one already in the hand, if any)
    public void PickUp(PutBackItem item)
    {
        if (Held == item) return;
        string swapped = "";
        if (Held != null)
        {
            swapped = "You put down " + Held.itemName + ". ";
            Held.PutDown();
        }
        Held = item;
        item.Hold(playerCamera);
        GameManager.Instance.TaskNote = "Holding: " + item.itemName;
        string tip = string.IsNullOrEmpty(item.holdTip) ? pickUpTip : item.holdTip;
        UIManager.Instance.ShowMessage(swapped + "You picked up " + item.itemName + ". " + tip);
    }

    // What the message says after picking something up (what to do next)
    public string pickUpTip = "Now find the outline with the same shape!";

    // The player clicked a place: does the item in their hand belong there?
    public void TryPlace(PutBackOutline outline)
    {
        if (Held == null)
        {
            if (outline.onEmptyHands != null) outline.onEmptyHands();
            else UIManager.Instance.ShowMessage(outline.emptyHandsText);
            return;
        }

        if (outline.Accepts(Held))
        {
            // A one-item spot (a hook, a peg): the item hangs on it, whichever of the matching items it is
            if (outline.hangPoint != null)
            {
                Held.home = outline;
                Held.target = outline.hangPoint;
            }
            outline.TakeItem();
            Held.FlyHome();
            Held = null;
            GameManager.Instance.TaskNote = "";
            return;
        }

        // A thing made of parts must be taken apart first (no star is lost: it is a tip, not a mistake)
        if (Held.splitsInto != null && Held.splitsInto.Length > 0)
        {
            Held.Wobble();
            UIManager.Instance.ShowMessage(Held.splitTip);
            return;
        }

        // The wrong place
        GameManager.Instance.OnTaskMistake();
        Held.Wobble();
        string tip = wrongPlaceTip != null ? wrongPlaceTip(Held, outline) : WrongShapeTip(Held, outline.accepts[0]);
        UIManager.Instance.ShowMessage(tip);
    }

    // Continuing a saved task: put this item straight in its place, quietly (it was put there last time)
    public void PlaceQuietly(PutBackItem item)
    {
        if (item.IsPlaced) return;
        TakeApartQuietly(item);
        if (Held == item) { Held = null; GameManager.Instance.TaskNote = ""; }

        // Its own place, or (for things that can go on any of several hooks) the first free place that takes it
        PutBackOutline outline = item.home != null && !item.home.IsFilled && item.home.Accepts(item) ? item.home : null;
        if (outline == null)
            foreach (PutBackOutline place in TaskResume.AllInScene<PutBackOutline>())
                if (place.task == this && !place.IsFilled && place.Accepts(item)) { outline = place; break; }
        if (outline == null) return;

        if (outline.hangPoint != null)
        {
            item.home = outline;
            item.target = outline.hangPoint;
        }
        outline.TakeItem();
        item.gameObject.SetActive(true);
        item.SnapHome();
    }

    // A part of something taken apart last time (a jar's lid): take the whole thing apart again, with its other
    // parts lying where the whole thing was
    void TakeApartQuietly(PutBackItem part)
    {
        foreach (PutBackItem whole in TaskResume.AllInScene<PutBackItem>())
        {
            if (whole.task != this || whole.splitsInto == null || System.Array.IndexOf(whole.splitsInto, part) < 0) continue;
            if (!whole.gameObject.activeSelf) return; // already taken apart
            if (Held == whole) Held = null;
            Vector3 spot = whole.transform.position;
            Quaternion turn = whole.transform.rotation;
            whole.gameObject.SetActive(false);
            for (int i = 0; i < whole.splitsInto.Length; i++)
            {
                PutBackItem each = whole.splitsInto[i];
                each.gameObject.SetActive(true);
                if (!each.IsPlaced) each.LieAt(spot + turn * Vector3.right * (i * DropGap), turn);
            }
            return;
        }
    }

    // The task being played now (a phone shows a "Take apart" button for it)
    public static PutBackTask Current { get; private set; }
    void Awake() => Current = this;

    // True while the thing in the player's hand can be taken apart (a jar and its lid)
    public bool CanTakeApart => Held != null && Held.splitsInto != null && Held.splitsInto.Length > 0
                                && GameManager.Instance != null && GameManager.Instance.CanPlayerAct;

    // The phone's "Take apart" button (the same as pressing R)
    public void TakeApartFromButton()
    {
        if (CanTakeApart) TakeApart();
    }

    // Every frame: R takes apart the thing in the player's hand (if it is made of parts)
    void Update()
    {
        if (!CanTakeApart) return;
        if (Input.GetKeyDown(SplitKey)) TakeApart();
    }

    // Take the held thing apart: it disappears, its first part stays in the player's hand,
    // and the other parts drop onto the ground just in front of them
    void TakeApart()
    {
        PutBackItem whole = Held;
        Held = null;
        whole.gameObject.SetActive(false);

        Vector3 ahead = Vector3.ProjectOnPlane(playerCamera.forward, Vector3.up).normalized;
        Vector3 side = Vector3.Cross(Vector3.up, ahead);
        Vector3 ground = new Vector3(playerCamera.position.x, 0f, playerCamera.position.z) + ahead * DropDistance;
        for (int i = 0; i < whole.splitsInto.Length; i++)
        {
            PutBackItem part = whole.splitsInto[i];
            part.gameObject.SetActive(true);
            if (i == 0)
            {
                Held = part;
                part.Hold(playerCamera);
                GameManager.Instance.TaskNote = "Holding: " + part.itemName;
            }
            else
            {
                float lift = part.GetComponent<BoxCollider>().size.y / 2f;
                part.LieAt(ground + side * (i * DropGap) + Vector3.up * lift, Quaternion.LookRotation(ahead));
            }
        }
        UIManager.Instance.ShowMessage(whole.splitMessage);
    }

    // Called by an item when it lands on its spot: sparkle, the door pops, cheer, and count the step
    public void Landed(PutBackItem item)
    {
        SparkleBurst.Spawn(item.target.position);
        item.home.PopDoor();
        UIManager.Instance.ShowMessage(Cheers[cheerIndex++ % Cheers.Length] + " " + Capitalised(item.itemName) + " is in its place.");
        GameManager.Instance.OnTaskStepDone(item.step);
    }

    // Why the item doesn't fit that outline, and what shape to look for instead
    static string WrongShapeTip(PutBackItem held, PutBackItem outlineOwner)
    {
        string why;
        if (outlineOwner.length > held.length * SizeDifference) why = "Hmm, that space is too big for " + held.itemName + ".";
        else if (held.length > outlineOwner.length * SizeDifference) why = "Hmm, that space is too small for " + held.itemName + ".";
        else why = "Hmm, " + held.itemName + " doesn't fit that shape.";
        return why + " Look for " + held.shapeHint + "!";
    }

    // "the ladle" -> "The ladle"
    static string Capitalised(string text) => string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0]) + text.Substring(1);
}
