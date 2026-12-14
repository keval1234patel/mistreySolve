using UnityEngine;

// TaskSparkle: "make it sparkle" for task puzzles (Put It Back!, treasure hunts, Hide and Seek...).
// Little bursts of golden sparkles keep popping out of the place of one task step, so the player sees WHERE to go
// but still does the step themselves. For an item to put back, the item sparkles; once it is in the player's hand,
// its place sparkles instead. It stops by itself once the step is done.
public class TaskSparkle : MonoBehaviour
{
    const float SecondsBetweenBursts = 0.7f;

    TaskStep step;
    StepPlace place;
    float nextBurst;

    // The one sparkling now (only one step sparkles at a time)
    static TaskSparkle current;

    // Start sparkling at a step's place (any older sparkle is stopped first)
    public static void Begin(TaskStep step, StepPlace place)
    {
        if (current != null) Destroy(current.gameObject);
        GameObject sparkle = new GameObject("Task Sparkle");
        current = sparkle.AddComponent<TaskSparkle>();
        current.step = step;
        current.place = place;
    }

    // Every frame: a new burst now and then, only while the player is exploring
    void Update()
    {
        if (step == null || step.IsDone || place == null) { Destroy(gameObject); return; }
        GameManager game = GameManager.Instance;
        if (game == null || game.State != GameState.Playing || Time.time < nextBurst) return;
        Vector3? at = place.Now();
        if (!at.HasValue) return; // its place can't be seen right now (for example between rounds)
        nextBurst = Time.time + SecondsBetweenBursts;
        SparkleBurst.Spawn(at.Value);
    }
}

// StepPlace: where in the world one task step is done, worked out once from the thing that belongs to the step
// (an item to put back, a find spot, a treasure-hunt stop or a code lock). Now() says where it is at this moment.
// A step with nothing in the world (like counting for a code) has no place, and For() returns null.
public class StepPlace
{
    PutBackItem item;    // an item to put back (or deliver)
    PutBackItem whole;   // ...or the thing it is part of, until that is taken apart (a jam jar and its lid)
    FindSpot spot;       // a spot to find
    TrailStop stop;      // a treasure-hunt note or chest
    CodeLock codeLock;   // a box to open

    // The place of a step (null if the step has nothing in the world to show)
    public static StepPlace For(TaskStep step)
    {
        StepPlace place = new StepPlace();
        foreach (PutBackItem thing in TaskResume.AllInScene<PutBackItem>())
            if (thing.step == step) place.item = thing;
        if (place.item != null)
        {
            foreach (PutBackItem thing in TaskResume.AllInScene<PutBackItem>())
                if (thing.splitsInto != null && System.Array.IndexOf(thing.splitsInto, place.item) >= 0) place.whole = thing;
            return place;
        }
        foreach (FindSpot thing in TaskResume.AllInScene<FindSpot>())
            if (thing.step == step) { place.spot = thing; return place; }
        foreach (TrailStop thing in TaskResume.AllInScene<TrailStop>())
            if (thing.step == step) { place.stop = thing; return place; }
        foreach (CodeLock thing in TaskResume.AllInScene<CodeLock>())
            if (thing.openStep == step) { place.codeLock = thing; return place; }
        return null;
    }

    // True while the player is holding this step's item (then its place is the one to show)
    public bool IsHeld => item != null && item.IsHeld;

    // Where it is right now (null if it can't be found right now: done already, not there yet, or switched off)
    public Vector3? Now()
    {
        if (item != null)
        {
            if (item.IsPlaced) return null;
            if (item.IsHeld) return item.home != null ? CentreOf(item.home) : (Vector3?)null;
            if (item.gameObject.activeInHierarchy) return CentreOf(item);
            // Still part of something bigger: show the whole thing (until it is in the player's hand)
            if (whole != null && whole.gameObject.activeInHierarchy && !whole.IsHeld && !whole.IsPlaced) return CentreOf(whole);
            return null;
        }
        if (spot != null) return spot.Active && !spot.IsFound ? CentreOf(spot) : (Vector3?)null;
        if (stop != null) return stop.gameObject.activeInHierarchy && !stop.IsFound ? CentreOf(stop) : (Vector3?)null;
        if (codeLock != null) return !codeLock.IsOpen ? CentreOf(codeLock) : (Vector3?)null;
        return null;
    }

    // The middle of a thing in the world: the middle of its clickable box (or of what it looks like)
    static Vector3 CentreOf(Component thing)
    {
        Collider box = thing.GetComponent<Collider>();
        if (box != null && box.enabled) return box.bounds.center;
        Renderer look = thing.GetComponentInChildren<Renderer>();
        return look != null ? look.bounds.center : thing.transform.position;
    }
}
