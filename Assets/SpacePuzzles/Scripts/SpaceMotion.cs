using System.Collections.Generic;
using UnityEngine;

// SpaceMotion makes the space station feel alive:
//   - some of the stars outside twinkle (they grow and shrink a little)
//   - the Earth turns slowly below the window, and the hologram of the Earth spins above the mission table
//   - Bolt the robot hovers, bobbing gently up and down and turning a little from side to side
//   - the purple grow lights in the greenhouse pulse softly, and some of the control desk's buttons blink
// Nothing here is a clue or a wall, so the player is never pushed about. SpaceBuilder adds it.
public class SpaceMotion : MonoBehaviour
{
    // ---------- How things move ----------
    const float TwinkleSpeed = 2.5f, TwinkleAmount = 0.35f;
    const float EarthDegreesPerSecond = 0.6f;
    const float HologramDegreesPerSecond = 25f;
    const float RobotBob = 0.05f;                    // how far Bolt floats up and down (metres)
    const float RobotBobSpeed = 2f;                  // how quickly he bobs
    const float RobotTurnDegrees = 12f, RobotTurnSpeed = 0.5f;
    const float BlinkSeconds = 0.8f;

    // ---------- Things to move (filled in by SpaceBuilder) ----------
    public readonly List<Transform> twinklingStars = new List<Transform>();
    public Transform earth;
    public Transform hologram;
    public Transform robot;
    public readonly List<Renderer> growLights = new List<Renderer>();
    public readonly List<Renderer> blinkingButtons = new List<Renderer>();

    // A puzzle can stop Bolt hovering in place (for example when it moves him somewhere else and he should stay still)
    public bool robotHovers = true;

    readonly List<Vector3> starSizes = new List<Vector3>();
    readonly List<Color> buttonColours = new List<Color>();
    Vector3 robotRest;
    float robotYaw;

    // Remember how everything looked at the start
    void Start()
    {
        foreach (Transform star in twinklingStars) starSizes.Add(star.localScale);
        foreach (Renderer button in blinkingButtons) buttonColours.Add(button.material.color);
        if (robot != null) { robotRest = robot.position; robotYaw = robot.eulerAngles.y; }
    }

    // Every frame: twinkle, turn, spin, hover, pulse and blink
    void Update()
    {
        float t = Time.time;

        for (int i = 0; i < twinklingStars.Count; i++)
            twinklingStars[i].localScale = starSizes[i] * (1f + TwinkleAmount * Mathf.Sin(t * TwinkleSpeed + i * 1.7f));

        if (earth != null) earth.Rotate(0f, EarthDegreesPerSecond * Time.deltaTime, 0f, Space.Self);
        if (hologram != null) hologram.Rotate(0f, HologramDegreesPerSecond * Time.deltaTime, 0f, Space.Self);

        // Bolt floats where he is (a puzzle may have moved him: he bobs round wherever his "rest" spot is now)
        if (robot != null && robotHovers)
        {
            if (Mathf.Abs(robot.position.x - robotRest.x) > 0.2f || Mathf.Abs(robot.position.z - robotRest.z) > 0.2f)
            {
                robotRest = robot.position;
                robotYaw = robot.eulerAngles.y;
            }
            robot.position = robotRest + Vector3.up * (RobotBob * Mathf.Sin(t * RobotBobSpeed));
            robot.rotation = Quaternion.Euler(0f, robotYaw + RobotTurnDegrees * Mathf.Sin(t * RobotTurnSpeed), 0f);
        }

        float pulse = 0.85f + 0.15f * Mathf.Sin(t * 1.5f);
        foreach (Renderer light in growLights)
            if (light != null) light.material.SetColor("_EmissionColor", new Color(0.75f, 0.3f, 1f) * 0.7f * pulse);

        bool on = Mathf.Repeat(t, BlinkSeconds * 2f) < BlinkSeconds;
        for (int i = 0; i < blinkingButtons.Count; i++)
        {
            if (blinkingButtons[i] == null) continue;
            Color c = buttonColours[i];
            blinkingButtons[i].material.EnableKeyword("_EMISSION");
            blinkingButtons[i].material.SetColor("_EmissionColor", (i % 2 == 0) == on ? c * 0.8f : Color.black);
        }
    }
}
