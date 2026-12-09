using System.Collections.Generic;
using UnityEngine;

// ArmGestures makes a person's arms move a little, so they don't stand stiff like a statue:
//  - while standing, the arms sway gently (in time with their slow weight shift)
//  - while talking, a free arm comes forward and the elbow bends, like a natural hand gesture
// CharacterBuilder builds each arm as loose parts (upper arm, elbow, forearm, cuff, hand) straight under
// the person, so this script first groups them: a "Shoulder Pivot" holds the whole arm, and an
// "Elbow Pivot" inside it holds the forearm and hand. Then it only turns those two pivots.
// An arm is left completely still when it holds something (a mug, a cricket bat) or has a clue on it
// (cake on the fingers, paint on the hand), so puzzles and held things never move out of place.
[RequireComponent(typeof(SuspectNPC))]
public class ArmGestures : MonoBehaviour
{
    // Arm measurements, the same as in CharacterBuilder (in the person's own space, before their size)
    const float ShoulderX = 0.24f;
    const float ShoulderY = 1.43f;
    const float ElbowY = 1.13f;

    // A forearm that already points forward (holding a cup) is a "holding" pose: leave that arm alone
    const float HoldingForwardZ = 0.1f;

    // Anything else this close to the hand (metres, before the person's size) counts as held or as a clue on the hand
    const float HandKeepClear = 0.16f;

    // Anything else this close to the sleeve or forearm (metres, before the person's size) counts as lying on the arm
    const float ArmTouchMargin = 0.02f;

    // ---------- How they move ----------
    const float IdleSwayDegrees = 2.5f;      // gentle forward/back sway while standing
    const float IdleSwaySpeed = 0.6f;
    const float TalkLiftDegrees = 22f;       // while talking the arm comes this far forward...
    const float TalkLiftWobble = 7f;         // ...moving a little as they speak
    const float TalkElbowBend = 60f;         // and the elbow bends this much
    const float TalkElbowWobble = 14f;
    const float TalkOutward = 6f;            // the arm opens a little away from the body
    const float RestOutward = 2f;            // arms rest slightly away from the body
    const float BlendSpeed = 3f;             // how quickly they start / stop gesturing

    // The arm parts CharacterBuilder makes, and which of them hang from the elbow
    static readonly HashSet<string> ArmParts = new HashSet<string> { "Upper Arm", "Sleeve Hem", "Bare Upper Arm", "Elbow", "Forearm", "Cuff", "Hand" };
    static readonly HashSet<string> ForearmParts = new HashSet<string> { "Forearm", "Cuff", "Hand" };

    // Body parts that hang near the hand but are not held (they never stop an arm from moving)
    static readonly HashSet<string> BodyParts = new HashSet<string>
    {
        "Thigh", "Hips", "Chest", "Shoulder", "Neck", "Knee", "Shin", "Pants Hem", "Shoe", "Shoe Sole", "Shoe Toe", "Laces",
        "Belt", "Pocket", "Drawstring", "Hood", "Collar", "T-shirt Collar", "Button", "Head", "Upper Arm", "Elbow", "Hand",
        "Forearm", "Cuff", "Sleeve Hem", "Bare Upper Arm",
    };

    // Words in the names of clothes (a skirt or coat hanging next to the hand is not something held)
    static readonly HashSet<string> ClothingWords = new HashSet<string>
    {
        "Skirt", "Pleat", "Shorts", "Shirt", "Kurta", "Sari", "Coat", "Apron", "Belt", "Blouse", "Tummy", "Dress", "Sundress",
        "Overalls", "Pinafore", "Trim", "Stripe", "Strap", "Untucked", "Jacket", "Vest", "Waistcoat", "Dupatta",
        "Drape", "Pallu", "Tunic", "Uniform", "Hem", "Sleeve", "Jumper", "Sweater", "Cardigan", "Hoodie", "Frock",
        "Trousers", "Pants", "Jeans", "Dungarees", "Lab", "Suit", "Tie", "Scarf", "Shawl", "Cape", "Robe", "Gown",
    };

    // The parts a bare hand is made of (anything else inside the hand is being held)
    static readonly HashSet<string> HandParts = new HashSet<string> { "Palm", "Finger", "Thumb" };

    // One moving arm: its two pivots and which side it is on (-1 left, +1 right)
    class Arm
    {
        public Transform shoulder, elbow, hand;
        public float side;
        public float phase;  // each arm moves at a slightly different moment
        public bool frozen;  // something was put in this hand later: the arm stays still from then on
    }

    readonly List<Arm> arms = new List<Arm>();
    SuspectNPC person;
    float talkBlend;   // 0 = standing, 1 = fully gesturing
    float timeOffset;  // so people don't all sway together
    int lastChildCount; // when something new is attached to the person, check the hands again

    // Why an arm stays still ("left: holding 'Coffee Mug'"), for checking the puzzles
    public readonly List<string> StillReasons = new List<string>();
    string lastReason = "";

    // The arms that move (for checking in tests): 0, 1 or 2
    public int MovingArmCount { get { int n = 0; foreach (Arm a in arms) if (!a.frozen) n++; return n; } }

    void Start()
    {
        person = GetComponent<SuspectNPC>();
        timeOffset = Random.Range(0f, 10f);
        for (int side = -1; side <= 1; side += 2) TrySetUpArm(side);
        lastChildCount = transform.childCount;
    }

    // Group one arm's parts under a shoulder and an elbow pivot, unless the arm must stay still
    void TrySetUpArm(float side)
    {
        // This side's arm parts (straight under the person, on this side of the body)
        List<Transform> parts = new List<Transform>();
        Transform hand = null;
        foreach (Transform child in transform)
        {
            if (!ArmParts.Contains(child.name)) continue;
            if (Mathf.Sign(child.localPosition.x == 0f ? CentreX(child) : child.localPosition.x) != side) continue;
            parts.Add(child);
            if (child.name == "Hand") hand = child;
        }
        if (hand == null) return;

        string sideName = side < 0 ? "left" : "right";

        // Holding something out in front (like a mug): keep this arm as it is
        if (hand.localPosition.z > HoldingForwardZ) { StillReasons.Add(sideName + ": arm held forward"); return; }

        // Something held in this hand, or a clue on it: keep this arm as it is
        List<Transform> riders = new List<Transform>();
        if (HandIsBusy(hand, parts, riders)) { StillReasons.Add(sideName + ": " + lastReason); return; }

        // Make the pivots at the shoulder and the elbow (in the person's own space, so they turn with them)
        Arm arm = new Arm { side = side, phase = side > 0 ? 0f : 1.7f, hand = hand };
        arm.shoulder = new GameObject("Shoulder Pivot").transform;
        arm.shoulder.SetParent(transform, false);
        arm.shoulder.localPosition = new Vector3(side * ShoulderX, ShoulderY, 0f);
        arm.elbow = new GameObject("Elbow Pivot").transform;
        arm.elbow.SetParent(arm.shoulder, false);
        arm.elbow.localPosition = new Vector3(0f, ElbowY - ShoulderY, 0f);

        // Move the parts into the pivots without moving them on screen
        foreach (Transform part in parts)
            part.SetParent(ForearmParts.Contains(part.name) ? arm.elbow : arm.shoulder, true);

        // Clothing that sits on the arm (a sleeve trim, a stripe on the sleeve) moves with it
        foreach (Transform rider in riders)
        {
            TryBounds(rider, out Bounds b);
            bool onForearm = transform.InverseTransformPoint(b.center).y < ElbowY;
            rider.SetParent(onForearm ? arm.elbow : arm.shoulder, true);
        }
        arms.Add(arm);
    }

    // True when the hand holds something or has a clue on or next to it (also hidden clues that appear later)
    // riders: clothing lying on the arm is added here (it will move with the arm); may be null
    bool HandIsBusy(Transform hand, ICollection<Transform> armParts, List<Transform> riders)
    {
        // Something put inside the hand itself
        foreach (Transform piece in hand)
            if (!HandParts.Contains(piece.name)) { lastReason = "holding '" + piece.name + "'"; return true; }

        // Something next to the hand (a held mug, a bat, cake on the fingers...)
        Vector3 handWorld = hand.position;
        float clear = HandKeepClear * transform.lossyScale.y;
        List<Bounds> armBounds = BoundsOfArm(hand, armParts);
        foreach (Transform child in transform)
        {
            if (BodyParts.Contains(child.name) || child.name == "Shoulder Pivot" || armParts.Contains(child)) continue;

            // Clothes (skirts, shorts, coats hanging next to the hands) never stop an arm.
            // A piece of clothing lying ON the arm (sleeve trim) moves with the arm instead.
            if (IsClothing(child.name))
            {
                if (riders != null && TryBounds(child, out Bounds cloth) && CentreOnArm(cloth.center, armBounds)) riders.Add(child);
                continue;
            }

            if (DistanceTo(child, handWorld) < clear) { lastReason = "'" + child.name + "' at the hand"; return true; }

            // ...or touching the sleeve or forearm (paint on a sleeve, a bag strap over the arm): if the arm
            // moved, it would leave that thing floating in the air
            if (!TryBounds(child, out Bounds thing)) continue;
            foreach (Bounds part in armBounds)
                if (part.Intersects(thing)) { lastReason = "'" + child.name + "' on the arm"; return true; }
        }
        return false;
    }

    // True for the clothes the character builders make (never for clues, which are always named "Clue ...")
    static bool IsClothing(string name)
    {
        if (name.StartsWith("Clue")) return false;
        foreach (string word in name.Split(' '))
            if (ClothingWords.Contains(word)) return true;
        return false;
    }

    // True when a point lies inside one of the arm's boxes (the thing sits on the arm, not just next to it)
    static bool CentreOnArm(Vector3 point, List<Bounds> armBounds)
    {
        foreach (Bounds part in armBounds)
            if (part.Contains(point)) return true;
        return false;
    }

    // The arm's parts as boxes, grown a little so things lying on the sleeve count as touching
    List<Bounds> BoundsOfArm(Transform hand, ICollection<Transform> armParts)
    {
        List<Bounds> boxes = new List<Bounds>();
        IEnumerable<Transform> parts = armParts.Count > 0 ? armParts : (IEnumerable<Transform>)new[] { hand.parent != null ? hand.parent.parent : hand };
        float grow = ArmTouchMargin * transform.lossyScale.y;
        foreach (Transform part in parts)
            foreach (Renderer r in part.GetComponentsInChildren<Renderer>(true))
            {
                Bounds b = r.bounds;
                b.Expand(grow);
                boxes.Add(b);
            }
        return boxes;
    }

    static bool TryBounds(Transform part, out Bounds b)
    {
        bool found = false;
        b = new Bounds(part.position, Vector3.zero);
        foreach (Renderer r in part.GetComponentsInChildren<Renderer>(true))
        {
            if (!found) { b = r.bounds; found = true; }
            else b.Encapsulate(r.bounds);
        }
        return found;
    }

    // Something new was attached to the person during play: an arm whose hand is now busy goes back
    // to its normal pose and stays still, so the new thing (or clue) stays exactly where it was put
    void CheckHandsAgain()
    {
        foreach (Arm arm in arms)
        {
            if (arm.frozen || !HandIsBusy(arm.hand, new Transform[0], null)) continue;
            arm.frozen = true;
            StillReasons.Add((arm.side < 0 ? "left" : "right") + " (later): " + lastReason);
            arm.shoulder.localRotation = Quaternion.identity;
            arm.elbow.localRotation = Quaternion.identity;
        }
    }

    // Where a part really is when its own position is in the middle (smooth limbs keep their shape in the mesh)
    static float CentreX(Transform part)
    {
        Renderer r = part.GetComponent<Renderer>();
        return r != null ? part.parent.InverseTransformPoint(r.bounds.center).x : 0f;
    }

    // How far a part (all of it, including its children) is from a point
    static float DistanceTo(Transform part, Vector3 point)
    {
        bool found = false;
        Bounds b = new Bounds(part.position, Vector3.zero);
        foreach (Renderer r in part.GetComponentsInChildren<Renderer>(true)) // hidden parts too (clues that appear later)
        {
            if (!found) { b = r.bounds; found = true; }
            else b.Encapsulate(r.bounds);
        }
        return found ? Mathf.Sqrt(b.SqrDistance(point)) : Vector3.Distance(part.position, point);
    }

    void Update()
    {
        if (arms.Count == 0) return;

        if (transform.childCount != lastChildCount)
        {
            lastChildCount = transform.childCount;
            CheckHandsAgain();
        }

        bool talking = person != null && person.Voice != null && person.Voice.isPlaying;
        talkBlend = Mathf.MoveTowards(talkBlend, talking ? 1f : 0f, Time.deltaTime * BlendSpeed);
        float w = Mathf.SmoothStep(0f, 1f, talkBlend);
        float t = Time.time + timeOffset;

        foreach (Arm arm in arms)
        {
            if (arm.frozen) continue;

            // Standing: a slow, small sway. Talking: forward and bent, moving with the words.
            float sway = Mathf.Sin(t * IdleSwaySpeed + arm.phase) * IdleSwayDegrees;
            float lift = TalkLiftDegrees + Mathf.Sin(t * 1.7f + arm.phase) * TalkLiftWobble;
            float bend = TalkElbowBend + Mathf.Sin(t * 2.3f + arm.phase) * TalkElbowWobble;

            // The right arm gestures most while talking and the left one joins in a little
            // (when only one arm is free, that arm does the whole gesture)
            float share = arms.Count == 1 || arm.side > 0 ? 1f : 0.35f;
            float pitch = Mathf.Lerp(sway, -lift * share, w);                 // negative = forward
            float roll = arm.side * Mathf.Lerp(RestOutward, TalkOutward * share, w);
            arm.shoulder.localRotation = Quaternion.Euler(pitch, 0f, roll);
            arm.elbow.localRotation = Quaternion.Euler(-bend * share * w, 0f, 0f);
        }
    }
}
