using System.Collections.Generic;
using UnityEngine;

// TaskResume lets a task puzzle (not a mystery) carry on later, like a mystery does. When a saved task is continued,
// each step that was done is done again, quietly (no sparkle, "ding" or message), in the same order: an item goes
// straight to its place, a treasure-hunt note counts as found (and the next one appears), a find spot counts as found.
// A few quick timed games (What Changed?, Sound Detective) can't be put back half way, so those start fresh.
public static class TaskResume
{
    // What puts this step back as done (null = this step can't be put back)
    public static System.Action RedoFor(TaskStep step)
    {
        foreach (PutBackItem item in AllInScene<PutBackItem>())
            if (item.step == step && item.task != null) return () => item.task.PlaceQuietly(item);
        foreach (TrailStop stop in AllInScene<TrailStop>())
            if (stop.step == step && stop.trail != null) return () => stop.trail.FindQuietly(stop);
        foreach (FindSpot spot in AllInScene<FindSpot>())
            if (spot.step == step) return spot.canBeRedone ? spot.FindQuietly : (System.Action)null;
        // A code lock's "open it" is always the last step (it solves the puzzle), so it never needs putting back
        foreach (CodeLock codeLock in AllInScene<CodeLock>())
            if (codeLock.openStep == step) return () => { };
        return null;
    }

    // True when every step of this task can be put back (then the task can be saved and continued later)
    public static bool CanResume(IReadOnlyList<TaskStep> steps)
    {
        if (steps.Count == 0) return false;
        foreach (TaskStep step in steps)
            if (RedoFor(step) == null) return false;
        return true;
    }

    // Every object of this kind in the scene, also switched-off ones (the later treasure-hunt notes, a jar's lid)
    public static IEnumerable<T> AllInScene<T>() where T : Component
    {
        foreach (T thing in Resources.FindObjectsOfTypeAll<T>())
            if (thing.gameObject.scene.IsValid()) yield return thing;
    }
}
