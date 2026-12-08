using UnityEngine;

// TrailStop is one stop on a treasure hunt: a rolled-up clue note (or, at the very end, the treasure chest).
// Only the stop the player is looking for right now is in the world (TreasureTrail hides the later ones), so the
// hunt can only be done in order. Clicking a found note again shows its riddle again.
[RequireComponent(typeof(BoxCollider))]
public class TrailStop : Interactable
{
    // ---------- The soft glow of the note being looked for (easy hunts only) ----------
    static readonly Color GlowColour = new Color(1f, 0.85f, 0.4f);
    const float GlowPulsesPerSecond = 1.1f;
    const float GlowStrength = 0.35f;

    // ---------- Set by the hunt ----------
    public TreasureTrail trail;
    [TextArea] public string riddle = "";       // what this note says: the riddle that leads to the next stop
    // Set from code only (never saved in the scene), so Unity doesn't try to serialize it
    [System.NonSerialized] public TaskStep step; // the task step "find this stop"
    public bool isTreasure;                      // the last stop: the treasure chest
    public Transform lid;                        // the chest's lid (it opens when the treasure is found)
    public Renderer[] glowParts;                 // the parts that glow softly while it is the stop being looked for

    public bool IsFound { get; private set; }

    // Set its prompt and its clickable box (in its own space)
    public void Setup(Vector3 boxSize, Vector3 boxCentre)
    {
        promptText = isTreasure ? "Open the treasure chest!" : "Read the clue";
        BoxCollider area = GetComponent<BoxCollider>();
        area.size = boxSize;
        area.center = boxCentre;
        if (glowParts != null)
            foreach (Renderer part in glowParts) part.material.EnableKeyword("_EMISSION");
    }

    // Clicked: the trail decides what happens (found for the first time, or read again)
    public override void Interact()
    {
        trail.Clicked(this);
    }

    // Mark it as found (the trail calls this)
    public void MarkFound()
    {
        IsFound = true;
        promptText = isTreasure ? "" : "Read the clue again";
        SetGlow(Color.black);
    }

    // Every frame until it is found: the gentle glow (only if this hunt makes its notes glow)
    void Update()
    {
        if (IsFound || !trail.glowingNotes || glowParts == null) return;
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * GlowPulsesPerSecond * Mathf.PI * 2f);
        SetGlow(GlowColour * GlowStrength * pulse);
    }

    void SetGlow(Color colour)
    {
        if (glowParts == null) return;
        foreach (Renderer part in glowParts) part.material.SetColor("_EmissionColor", colour);
    }
}
