using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// RailwayMotion makes the station feel alive:
//   - puffs of white steam rise from the steam engine's chimney, grow, drift and fade away, again and again
//   - pigeons on the platform peck at the ground (their heads bob down and up)
//   - the ceiling fan in the waiting room turns round and round
// Nothing here is a clue or a wall, so the player is never pushed about. RailwayBuilder adds it.
public class RailwayMotion : MonoBehaviour
{
    // ---------- Steam ----------
    const int SteamPuffs = 7;                    // puffs in the air at once
    const float PuffSeconds = 3.5f;              // how long one puff takes to rise and fade
    const float PuffRise = 3.2f;                 // how high a puff rises (metres)
    const float PuffDrift = 1.6f;                // how far the breeze carries it east
    const float PuffStartSize = 0.35f, PuffEndSize = 1.6f;
    const float PuffAlpha = 0.7f;                // how solid a new puff is

    // ---------- Pigeons and the fan ----------
    const float PeckSeconds = 1.3f;              // one peck, down and up
    const float PeckDepth = 0.06f;               // how far the head dips
    const float FanDegreesPerSecond = 360f;

    // ---------- Things to move (filled in by RailwayBuilder) ----------
    public Vector3 chimneyTop;
    public Transform fan;
    public readonly List<Transform> pigeonHeads = new List<Transform>();

    // Steam can be switched off (for example if a puzzle says the engine's fire went out)
    public bool steaming = true;

    readonly List<Transform> puffs = new List<Transform>();
    readonly List<Material> puffMaterials = new List<Material>();
    readonly List<float> headRestY = new List<float>();

    // Make the steam puffs once, at the start
    void Start()
    {
        for (int i = 0; i < SteamPuffs; i++)
        {
            GameObject puff = Shapes.Part(PrimitiveType.Sphere, "Steam Puff", chimneyTop, Vector3.one * PuffStartSize, Color.white, transform, false, 0f);
            Shapes.SeeThrough(puff, PuffAlpha);
            Shapes.Glow(puff, new Color(0.25f, 0.25f, 0.25f));
            puff.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            puffs.Add(puff.transform);
            puffMaterials.Add(puff.GetComponent<Renderer>().material);
        }
        foreach (Transform head in pigeonHeads) headRestY.Add(head.localPosition.y);
    }

    // Every frame: move each puff along its rise, peck the pigeons' heads, and turn the fan
    void Update()
    {
        float t = Time.time;

        for (int i = 0; i < puffs.Count; i++)
        {
            // Each puff is at its own point in the rise, spread out so a new one starts every half second
            float life = Mathf.Repeat(t / PuffSeconds + i / (float)SteamPuffs, 1f);
            puffs[i].gameObject.SetActive(steaming);
            if (!steaming) continue;
            puffs[i].position = chimneyTop + new Vector3(life * PuffDrift, life * PuffRise, Mathf.Sin(life * 6f + i) * 0.2f);
            puffs[i].localScale = Vector3.one * Mathf.Lerp(PuffStartSize, PuffEndSize, life);
            Color c = puffMaterials[i].color;
            c.a = PuffAlpha * (1f - life);
            puffMaterials[i].color = c;
        }

        for (int i = 0; i < pigeonHeads.Count; i++)
        {
            if (pigeonHeads[i] == null) continue;
            float peck = Mathf.Max(0f, Mathf.Sin((t + i * 0.7f) / PeckSeconds * Mathf.PI * 2f)); // down for half of each cycle
            Vector3 p = pigeonHeads[i].localPosition;
            p.y = headRestY[i] - peck * PeckDepth;
            pigeonHeads[i].localPosition = p;
        }

        if (fan != null) fan.Rotate(0f, FanDegreesPerSecond * Time.deltaTime, 0f, Space.Self);
    }
}
