using System.Collections.Generic;
using UnityEngine;

// EasyTapAreas makes small clickable areas a little bigger once a puzzle is built, so a finger can hit them easily on a
// phone (a bit of tape on a hoodie, a crumb, a hair clip...). Only the invisible click box grows: the clue itself looks
// the same. Areas that are big enough already are left alone, and an area never grows over another clickable thing
// next to it. It works for every puzzle, so a new puzzle needs nothing special.
public static class EasyTapAreas
{
    // The smallest comfortable size of an area, in metres
    const float OnPerson = 0.24f;        // a clue on someone (not bigger, so the person can still be tapped to talk)
    const float OnThing = 0.28f;         // a clue, a note or a sign in the place
    const float OnItem = 0.22f;          // a thing to pick up (they often lie close together)
    const float RoomyArea = 0.5f;        // an area this big is easy to hit, even when a small one takes a bit of it

    // If the whole growth doesn't fit next to a neighbour, try a part of it
    static readonly float[] Shares = { 1f, 0.75f, 0.5f, 0.25f };

    // One click box as it stands in the world: its middle, its three directions and half its size along each of them
    struct Block
    {
        public Vector3 centre;
        public Vector3[] axes;
        public Vector3 half;
    }

    // Make every small area of the puzzle that was just built easier to tap
    public static void Apply()
    {
        List<Interactable> things = new List<Interactable>(TaskResume.AllInScene<Interactable>());

        // Every click box, with the thing it belongs to
        List<KeyValuePair<Interactable, BoxCollider>> boxes = new List<KeyValuePair<Interactable, BoxCollider>>();
        foreach (Interactable thing in things)
            foreach (BoxCollider box in thing.GetComponentsInChildren<BoxCollider>(true))
                if (box.GetComponentInParent<Interactable>(true) == thing)
                    boxes.Add(new KeyValuePair<Interactable, BoxCollider>(thing, box));

        // The parts of something that comes apart (a jar and its lid) keep their size: it is used to lay them on the floor
        HashSet<Interactable> parts = new HashSet<Interactable>();
        foreach (Interactable thing in things)
            if (thing is PutBackItem whole && whole.splitsInto != null)
                foreach (PutBackItem part in whole.splitsInto) parts.Add(part);

        foreach (Interactable thing in things)
        {
            float smallest = SmallestSize(thing);
            if (smallest <= 0f || parts.Contains(thing)) continue;
            BoxCollider box = thing.GetComponent<BoxCollider>();
            if (box != null) Grow(thing, box, smallest, boxes);
        }
    }

    // How big this thing's area should be at least (0 = leave it as it is: people, places to put things, code wheels)
    static float SmallestSize(Interactable thing)
    {
        if (thing is ClueObject || thing is SharedClueSpot)
            return thing.GetComponentInParent<SuspectNPC>(true) != null ? OnPerson : OnThing;
        if (thing is TrailStop || thing is FindSpot || thing is ReadableSign) return OnThing;
        if (thing is PutBackItem) return OnItem;
        return 0f;
    }

    static void Grow(Interactable thing, BoxCollider box, float smallest, List<KeyValuePair<Interactable, BoxCollider>> boxes)
    {
        SuspectNPC wearer = thing.GetComponentInParent<SuspectNPC>(true);
        Vector3 scale = box.transform.lossyScale;
        Vector3 size = Vector3.Scale(box.size, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));

        // The directions from longest to shortest. The shortest one is how thick it is: a flat note stays flat
        // (only on a person it grows too, because a clue in a hand can be seen from any side)
        int[] order = { 0, 1, 2 };
        System.Array.Sort(order, (a, b) => size[b].CompareTo(size[a]));
        int directions = wearer != null ? 3 : 2;

        // The neighbours it must not grow over: not itself or the person wearing it, and not something that it was
        // already in front of and that stays easy to hit anyway
        Block now = BlockOf(box, box.size);
        List<Block> neighbours = new List<Block>();
        foreach (KeyValuePair<Interactable, BoxCollider> other in boxes)
        {
            if (other.Key == thing || other.Key == wearer) continue;
            Block block = BlockOf(other.Value, other.Value.size);
            if (Touching(now, block) && (other.Key is SuspectNPC || IsRoomy(block))) continue;
            neighbours.Add(block);
        }

        for (int i = 0; i < directions; i++)
        {
            int axis = order[i];
            if (size[axis] >= smallest || Mathf.Approximately(scale[axis], 0f)) continue;
            float was = box.size[axis], wanted = smallest / Mathf.Abs(scale[axis]);
            foreach (float share in Shares)
            {
                Vector3 bigger = box.size;
                bigger[axis] = Mathf.Lerp(was, wanted, share);
                Block grown = BlockOf(box, bigger);
                if (neighbours.Exists(n => Touching(grown, n))) continue;
                box.size = bigger;
                break;
            }
        }
    }

    // Two of its sides are long enough to be hit easily
    static bool IsRoomy(Block b)
    {
        int longSides = 0;
        for (int i = 0; i < 3; i++)
            if (b.half[i] * 2f >= RoomyArea) longSides++;
        return longSides >= 2;
    }

    // Worked out from the transform (not from the physics), so it is also right for things that are still hidden
    static Block BlockOf(BoxCollider box, Vector3 size)
    {
        Transform t = box.transform;
        Vector3 scale = t.lossyScale;
        return new Block
        {
            centre = t.TransformPoint(box.center),
            axes = new[] { t.right, t.up, t.forward },
            half = new Vector3(Mathf.Abs(scale.x * size.x), Mathf.Abs(scale.y * size.y), Mathf.Abs(scale.z * size.z)) / 2f,
        };
    }

    // Do two (turned) boxes overlap? They don't if there is any direction in which a gap can be seen between them.
    static bool Touching(Block a, Block b)
    {
        Vector3 between = b.centre - a.centre;
        for (int i = 0; i < 3; i++)
            if (GapAlong(a.axes[i], between, a, b) || GapAlong(b.axes[i], between, a, b)) return false;
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                Vector3 direction = Vector3.Cross(a.axes[i], b.axes[j]);
                if (direction.sqrMagnitude > 0.0001f && GapAlong(direction.normalized, between, a, b)) return false;
            }
        return true;
    }

    static bool GapAlong(Vector3 direction, Vector3 between, Block a, Block b) =>
        Mathf.Abs(Vector3.Dot(between, direction)) >= Reach(a, direction) + Reach(b, direction);

    // How far a box reaches from its middle in one direction
    static float Reach(Block block, Vector3 direction)
    {
        float reach = 0f;
        for (int i = 0; i < 3; i++) reach += Mathf.Abs(Vector3.Dot(block.axes[i], direction)) * block.half[i];
        return reach;
    }
}
