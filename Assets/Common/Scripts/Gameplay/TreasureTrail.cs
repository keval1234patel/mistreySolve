using System.Collections.Generic;
using UnityEngine;

// TreasureTrail runs a treasure hunt (a task puzzle): a chain of clue notes, each with a riddle that leads to the
// next one, and a treasure chest at the end.
//   - Only the stop being looked for is in the world: the later notes appear one by one, so the hunt goes in order
//   - Finding a note counts as a step (with a "ding" and a sparkle) and shows its riddle
//   - Finding the chest opens it, and the puzzle is solved
//   - Every found note can be clicked again to re-read its riddle (the notebook lists them too)
// Build the stops with TrailProps, add them in order with AddStop, and the trail does the rest.
public class TreasureTrail : MonoBehaviour
{
    const float LidOpenSeconds = 0.8f;
    const float LidOpenDegrees = 110f;        // the lid swings up and back

    // True for easy hunts: the note being looked for glows softly, so it is easy to spot once you're in the right place
    public bool glowingNotes;

    readonly List<TrailStop> stops = new List<TrailStop>();
    int current;            // the stop being looked for now
    Transform openingLid;
    float lidOpenStart = -1f;

    // Add the next stop of the trail (in order: the first clue first, the treasure last)
    public void AddStop(TrailStop stop)
    {
        stop.trail = this;
        stops.Add(stop);
        stop.gameObject.SetActive(stops.Count == 1); // only the first stop is there at the start
    }

    // A stop was clicked
    public void Clicked(TrailStop stop)
    {
        // A note found earlier: read its riddle again
        if (stop.IsFound)
        {
            if (!stop.isTreasure) UIManager.Instance.ShowMessage(stop.riddle);
            return;
        }

        stop.MarkFound();
        SparkleBurst.Spawn(stop.transform.position + Vector3.up * 0.1f);

        if (stop.isTreasure)
        {
            // The treasure! Open the lid (the puzzle is solved straight away)
            openingLid = stop.lid;
            lidOpenStart = Time.time;
            GameManager.Instance.OnTaskStepDone(stop.step);
            return;
        }

        UIManager.Instance.ShowMessage("CLUE " + (current + 1) + " FOUND!\n" + stop.riddle);
        current++;
        if (current < stops.Count) stops[current].gameObject.SetActive(true); // the next stop appears
        GameManager.Instance.OnTaskStepDone(stop.step);
    }

    // Continuing a saved hunt: this note was found last time (no sparkle or message), and the next stop appears
    public void FindQuietly(TrailStop stop)
    {
        if (stop.IsFound) return;
        stop.gameObject.SetActive(true);
        stop.MarkFound();
        if (stop.isTreasure)
        {
            if (stop.lid != null) stop.lid.localRotation = Quaternion.Euler(LidOpenDegrees, 0f, 0f);
            return;
        }
        int index = stops.IndexOf(stop);
        current = Mathf.Max(current, index + 1);
        if (current < stops.Count) stops[current].gameObject.SetActive(true);
    }

    // Every frame: open the chest's lid when the treasure is found
    void Update()
    {
        if (lidOpenStart < 0f || openingLid == null) return;
        float t = Mathf.Clamp01((Time.time - lidOpenStart) / LidOpenSeconds);
        openingLid.localRotation = Quaternion.Euler(LidOpenDegrees * (t * t * (3f - 2f * t)), 0f, 0f);
        if (t >= 1f) lidOpenStart = -1f;
    }
}
