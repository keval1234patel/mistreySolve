using System.Collections.Generic;
using UnityEngine;

// WhatChanged runs a "What Changed?" (spot the difference) game:
//   1. LOOK   : the player has some seconds to look around and remember the place (a countdown shows at the top)
//   2. DARK   : "Close your eyes!" - the screen goes dark for a moment, and the changes happen
//   3. FIND   : the player clicks each thing that changed (FindSpots; they only switch on now)
// The game gives it its changes with AddChange: the spot to click and what to change.
public class WhatChanged : MonoBehaviour
{
    // ---------- Timing ----------
    public float lookSeconds = 20f;          // time to look round and remember
    const float DarkSeconds = 2.5f;          // the screen stays dark this long (the changes happen in the middle)
    const float FadeSeconds = 0.5f;          // fading to dark and back

    enum Phase { Waiting, Looking, Dark, Finding }

    // One change: the clickable spot, and what to change when the player's eyes are closed
    struct Change
    {
        public FindSpot spot;
        public System.Action makeChange;
    }

    readonly List<Change> changes = new List<Change>();
    Phase phase = Phase.Waiting;
    float timeLeft;
    float darkStart;
    bool changed;
    Texture2D black;

    // Add one change (its spot stays switched off until the changes have happened)
    public void AddChange(FindSpot spot, System.Action makeChange)
    {
        spot.Active = false;
        spot.canBeRedone = false; // a quick memory game: it starts fresh rather than half way
        changes.Add(new Change { spot = spot, makeChange = makeChange });
    }

    // Every frame: count down while looking, then the dark moment, then finding
    void Update()
    {
        GameManager game = GameManager.Instance;
        if (game == null) return;

        switch (phase)
        {
            case Phase.Waiting: // starts when the player presses Start on the story screen
                if (game.State == GameState.Playing) { phase = Phase.Looking; timeLeft = lookSeconds; }
                break;

            case Phase.Looking:
                if (game.State != GameState.Playing) break; // the clock stops while the story screen is open
                timeLeft -= Time.deltaTime;
                game.TaskNote = "Look carefully and remember everything!  " + Mathf.CeilToInt(Mathf.Max(0f, timeLeft));
                if (timeLeft <= 0f) { phase = Phase.Dark; darkStart = Time.time; game.TaskNote = "Close your eyes..."; }
                break;

            case Phase.Dark:
                // In the middle of the dark moment, everything changes
                if (!changed && Time.time - darkStart > FadeSeconds)
                {
                    changed = true;
                    foreach (Change c in changes) c.makeChange?.Invoke();
                }
                if (Time.time - darkStart > DarkSeconds)
                {
                    phase = Phase.Finding;
                    foreach (Change c in changes) c.spot.Active = true;
                    game.TaskNote = "Open your eyes! What changed? Click it!";
                    UIManager.Instance.ShowMessage("Open your eyes! " + changes.Count + " things have changed. Can you find them all?");
                }
                break;

            case Phase.Finding:
                if (game.State == GameState.Solved) game.TaskNote = "";
                break;
        }
    }

    // The dark screen ("Close your eyes!"), drawn over everything
    void OnGUI()
    {
        if (phase != Phase.Dark) return;
        float t = Time.time - darkStart;
        float alpha = Mathf.Clamp01(Mathf.Min(t, DarkSeconds - t) / FadeSeconds);
        if (black == null)
        {
            black = new Texture2D(1, 1);
            black.SetPixel(0, 0, Color.black);
            black.Apply();
        }
        GUI.depth = -100; // on top of everything else
        Color old = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, alpha);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), black);
        GUIStyle words = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(Screen.height * 0.06f), alignment = TextAnchor.MiddleCenter };
        words.normal.textColor = Color.white;
        GUI.Label(new Rect(0f, 0f, Screen.width, Screen.height), "Close your eyes...\n3... 2... 1...", words);
        GUI.color = old;
    }
}
