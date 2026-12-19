using System.Collections.Generic;
using UnityEngine;

// ZooMotion makes the zoo feel alive, gently and slowly:
//   - things that bob up and down (the monkeys, the penguins, the parrots, the fountain's water)
//   - things that swing to and fro (the elephants' trunks, the giraffes' necks, the lions' tails, a monkey's arm)
//   - the ducks paddle round and round the pond
// Nothing here is a clue or a wall, so the player is never pushed about. ZooBuilder adds it, and fills the lists.
public class ZooMotion : MonoBehaviour
{
    // Something that bobs up and down
    class Bob
    {
        public Transform thing;
        public Vector3 rest;
        public float height, speed, phase;
    }

    // Something that swings to and fro round one of its own axes
    class Swing
    {
        public Transform thing;
        public Quaternion rest;
        public Vector3 axis;
        public float degrees, speed, phase;
    }

    // A duck paddling in a circle
    class Paddle
    {
        public Transform duck;
        public Vector3 centre;
        public float radius, speed, phase, height;
    }

    readonly List<Bob> bobs = new List<Bob>();
    readonly List<Swing> swings = new List<Swing>();
    readonly List<Paddle> paddles = new List<Paddle>();

    // Make "thing" bob up and down by "height" metres, "speed" times as fast as normal
    public void AddBob(Transform thing, float height, float speed)
    {
        bobs.Add(new Bob { thing = thing, rest = thing.localPosition, height = height, speed = speed, phase = bobs.Count * 1.3f });
    }

    // Make "thing" swing round its own "axis" by up to "degrees" each way
    public void AddSwing(Transform thing, Vector3 axis, float degrees, float speed)
    {
        swings.Add(new Swing { thing = thing, rest = thing.localRotation, axis = axis, degrees = degrees, speed = speed, phase = swings.Count * 2.1f });
    }

    // Make a duck paddle round a circle of "radius" metres round "centre" (on the water at "centre.y")
    public void AddPaddle(Transform duck, Vector3 centre, float radius, float speed)
    {
        paddles.Add(new Paddle { duck = duck, centre = centre, radius = radius, speed = speed, phase = paddles.Count * 2.4f, height = centre.y });
    }

    // Every frame: bob, swing and paddle
    void Update()
    {
        float t = Time.time;

        foreach (Bob b in bobs)
            if (b.thing != null)
                b.thing.localPosition = b.rest + Vector3.up * (b.height * (0.5f + 0.5f * Mathf.Sin(t * b.speed + b.phase)));

        foreach (Swing s in swings)
            if (s.thing != null)
                s.thing.localRotation = s.rest * Quaternion.AngleAxis(s.degrees * Mathf.Sin(t * s.speed + s.phase), s.axis);

        foreach (Paddle p in paddles)
        {
            if (p.duck == null) continue;
            float a = t * p.speed + p.phase;
            Vector3 spot = p.centre + new Vector3(Mathf.Cos(a) * p.radius, 0f, Mathf.Sin(a) * p.radius);
            spot.y = p.height + 0.01f * Mathf.Sin(t * 3f + p.phase);
            p.duck.position = spot;
            // Face the way it is going (round the circle)
            Vector3 ahead = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a)) * Mathf.Sign(p.speed);
            p.duck.rotation = Quaternion.LookRotation(ahead, Vector3.up);
        }
    }
}
