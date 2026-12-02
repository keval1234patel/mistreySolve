using System.Collections.Generic;
using UnityEngine;

// FloatingBubbles fills a room with soap bubbles: they puff out of a bubble machine's nozzle, drift across the room,
// float slowly up and wobble from side to side - and when one has floated far enough (or for long enough),
// it "pops" and a new one comes out of the machine. Used by "The Bubble Flood" party puzzle.
// The bubbles are only for looking at: they have no colliders, so they never get in the player's way.
public class FloatingBubbles : MonoBehaviour
{
    // ---------- How the bubbles move ----------
    const int BubbleCount = 70;                       // how many bubbles are in the air at once
    const float MinSize = 0.05f, MaxSize = 0.16f;     // bubble sizes (metres across)
    const float MinSpeed = 0.25f, MaxSpeed = 0.6f;    // how fast they drift away from the machine (metres per second)
    const float RiseSpeed = 0.06f;                    // how fast they float up
    const float WobbleSize = 0.12f;                   // how far they sway from side to side
    const float WobbleSpeed = 1.6f;
    const float MinLife = 7f, MaxLife = 16f;          // seconds before a bubble pops
    const float BubbleAlpha = 0.35f;                  // how see-through a bubble is (0 = invisible, 1 = solid)

    // The rainbow tints a soap bubble shows
    static readonly Color[] Tints =
    {
        new Color(0.75f, 0.9f, 1f), new Color(1f, 0.8f, 0.95f), new Color(0.85f, 1f, 0.85f), new Color(1f, 0.95f, 0.75f),
    };

    // ---------- Set up by the puzzle ----------
    public Vector3 nozzle;                            // where the bubbles come out
    public Vector3 roomMin, roomMax;                  // the room the bubbles stay inside (they pop at its walls)

    // One bubble: its object, where it is heading, its own wobble and how long it has left
    class Bubble
    {
        public Transform shape;
        public Vector3 drift;
        public float wobbleOffset;
        public float lifeLeft;
        public Vector3 basePosition;                  // where it would be without the wobble
    }

    readonly List<Bubble> bubbles = new List<Bubble>();

    // Start runs once: blow all the bubbles, spread out along their way, so the room is already full
    void Start()
    {
        for (int i = 0; i < BubbleCount; i++)
        {
            Bubble bubble = MakeBubble(i);
            Blow(bubble);
            // Move it part of the way along its journey, so they don't all start at the machine
            float alreadyFloating = Random.Range(0f, bubble.lifeLeft * 0.8f);
            bubble.basePosition += (bubble.drift + Vector3.up * RiseSpeed) * alreadyFloating;
            bubble.lifeLeft -= alreadyFloating;
            bubbles.Add(bubble);
        }
    }

    // Make one bubble: a shiny, see-through sphere with a little bright glint on its side
    Bubble MakeBubble(int number)
    {
        Color tint = Tints[number % Tints.Length];
        GameObject ball = Shapes.Part(PrimitiveType.Sphere, "Soap Bubble", Vector3.zero, Vector3.one, tint, transform, false, 1f);
        Shapes.SeeThrough(ball, BubbleAlpha);
        Shapes.Glow(ball, tint * 0.15f);
        ball.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        GameObject glint = Shapes.Part(PrimitiveType.Sphere, "Bubble Shine", new Vector3(-0.22f, 0.25f, -0.3f), Vector3.one * 0.2f, Color.white, ball.transform, false, 1f);
        Shapes.Glow(glint, Color.white * 0.8f);
        glint.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return new Bubble { shape = ball.transform };
    }

    // Blow a bubble out of the machine again: a new size, direction and life
    void Blow(Bubble bubble)
    {
        bubble.basePosition = nozzle + Random.insideUnitSphere * 0.05f;
        bubble.shape.localScale = Vector3.one * Random.Range(MinSize, MaxSize);
        // Mostly out into the room (away from the back wall), spreading left and right
        Vector3 direction = new Vector3(Random.Range(-1f, 1f), Random.Range(-0.1f, 0.25f), Random.Range(-1f, -0.3f)).normalized;
        bubble.drift = direction * Random.Range(MinSpeed, MaxSpeed);
        bubble.wobbleOffset = Random.Range(0f, 10f);
        bubble.lifeLeft = Random.Range(MinLife, MaxLife);
    }

    // Update runs every frame: move every bubble, and pop (re-blow) the old ones and the ones that touch a wall
    void Update()
    {
        float t = Time.time;
        foreach (Bubble bubble in bubbles)
        {
            bubble.lifeLeft -= Time.deltaTime;
            bubble.basePosition += (bubble.drift + Vector3.up * RiseSpeed) * Time.deltaTime;
            bubble.drift *= 1f - 0.08f * Time.deltaTime; // they slow down gently as they float

            Vector3 p = bubble.basePosition;
            bool outside = p.x < roomMin.x || p.x > roomMax.x || p.y > roomMax.y || p.z < roomMin.z || p.z > roomMax.z;
            if (bubble.lifeLeft <= 0f || outside)
            {
                Blow(bubble);
                p = bubble.basePosition;
            }

            // The sideways wobble
            float sway = Mathf.Sin(t * WobbleSpeed + bubble.wobbleOffset) * WobbleSize;
            bubble.shape.localPosition = p + new Vector3(sway, Mathf.Sin(t * WobbleSpeed * 0.7f + bubble.wobbleOffset) * 0.04f, sway * 0.5f);
        }
    }
}
