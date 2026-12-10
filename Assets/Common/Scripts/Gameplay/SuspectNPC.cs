using UnityEngine;

// A suspect the player can talk to. Talking plays their voice clip and shows their line.
// Small animations make them feel alive: they breathe, blink, turn their head toward the
// player when the player is close, and move their mouth while their voice clip plays.
[RequireComponent(typeof(AudioSource))]
public class SuspectNPC : Interactable
{
    // The suspect's name (also used for the floating label and the accuse buttons)
    public string suspectName = "Someone";

    // True while the name label above their head is hidden (for example while they hide in Hide and Seek)
    [HideInInspector] public bool nameHidden;

    // What the suspect says when the player talks to them
    [TextArea] public string dialogue = "...";

    // "Ask again": after the player finds secondLineAfter, the suspect says secondLine instead
    // (usually admitting something). Not used unless a puzzle calls AddSecondLine.
    [TextArea] public string secondLine = "";
    public ClueObject secondLineAfter;
    AudioClip firstVoice, secondVoice; // the recorded voices for the two lines
    bool heardSecondLine;              // true once the player has listened to the new line
    bool heardFirstLine;               // true once the player has heard their normal line at least once

    // True when the player has found the right clue but has not talked to this suspect again yet.
    // While it is true, a "?" marker floats above their head and the clue text says "ask again".
    public bool HasNewLineWaiting =>
        secondLineAfter != null && secondLineAfter.IsFound && secondLine != "" && !heardSecondLine;

    // The colour of this person's skin (set by CharacterBuilder), so SurfaceDresser keeps skin smooth
    // and only gives their clothes a fabric texture
    [HideInInspector] public Color skinColor;

    // How high above the suspect's feet the name label floats (metres)
    public float labelHeight = 2.15f;

    // Body parts used for the animations (set by CharacterBuilder)
    public Transform head;
    public Transform eyes;
    public Transform mouth;
    public Transform chest;

    // ---------- Animation settings ----------
    const float LookAtPlayerDistance = 4f;   // turn the head when the player is closer than this (metres)
    const float MaxHeadTurn = 60f;           // can't turn the head further than this (degrees)
    const float MaxHeadTilt = 20f;           // can't look up/down further than this (degrees)
    const float HeadTurnSpeed = 4f;          // how quickly the head turns
    const float BlinkLength = 0.12f;         // a blink lasts this many seconds
    const float MinBlinkGap = 2f;            // time between blinks is random between these
    const float MaxBlinkGap = 5f;
    const float MouthClosed = 0.6f;          // while talking, the mouth goes from this size...
    const float MouthOpenAmount = 1.2f;      // ...up to this much bigger
    const float MouthSpeed = 16f;            // how fast the mouth moves while talking
    const float BreathSeconds = 3.5f;        // one slow breath in and out takes this long
    const float BreathAmount = 0.025f;       // the chest grows 2.5% when breathing in

    // ---------- Feeling alive ----------
    const float WeightShiftSpeed = 0.35f;    // slowly shifting weight from one foot to the other
    const float WeightShiftLean = 1.2f;      // degrees they lean to the side
    const float WeightShiftTurn = 2f;        // degrees they turn a little while shifting
    const float MaxBodyTurn = 28f;           // while talking, they turn their body this far towards the player
    const float BodyTurnSpeed = 2.5f;
    const float IdleGlanceTurn = 22f;        // when nobody is near, they slowly look around (degrees)
    const float IdleGlanceTilt = 6f;
    const float NodDegrees = 3f;             // small nods while talking
    const float NodSpeed = 5f;
    const float EyebrowRaise = 0.006f;       // eyebrows lift this much (metres) while talking...
    const float SurprisedEyebrowRaise = 0.014f; // ...and more when surprised
    const float ReactSeconds = 0.7f;         // the little "Oh no!" reaction when a clue about them is found
    const float ReactHop = 0.05f;            // metres they hop up
    const float ReactHeadShake = 12f;        // degrees they shake their head

    // Eyebrows (found on the head by name), and where they started
    Transform[] eyebrows = new Transform[0];
    Vector3[] eyebrowStart = new Vector3[0];

    // Where and how they stood when the place was built (everything moves around this)
    Vector3 startPosition;
    Quaternion startRotation;
    float bodyTurn;              // how far they are turned towards the player right now (degrees)
    float reactStart = -100f;    // when the last reaction started

    // This suspect's own AudioSource (holds their voice clip)
    public AudioSource Voice { get; private set; }

    // Original sizes of the eyes and mouth, so we can go back to them
    Vector3 eyesStartScale, mouthStartScale, chestStartScale;

    // Each person breathes at a slightly different moment, so they don't move in sync
    float breathOffset;

    // When the next blink starts
    float nextBlinkTime;

    // Awake runs as soon as the script is added: grab our AudioSource so it is ready early
    void Awake()
    {
        Voice = GetComponent<AudioSource>();
        Voice.playOnAwake = false; // only speak when the player talks to us
        promptText = "Press E to talk";
    }

    // Start runs once before the first frame: remember the normal eye and mouth sizes
    void Start()
    {
        if (eyes != null) eyesStartScale = eyes.localScale;
        if (mouth != null) mouthStartScale = mouth.localScale;
        if (chest != null) chestStartScale = chest.localScale;
        breathOffset = Random.Range(0f, BreathSeconds);
        nextBlinkTime = Time.time + Random.Range(MinBlinkGap, MaxBlinkGap);

        startPosition = transform.position;
        startRotation = transform.rotation;
        FindEyebrows();
    }

    // Find the eyebrows on the head (CharacterBuilder names them "Eyebrow")
    void FindEyebrows()
    {
        if (head == null) return;
        System.Collections.Generic.List<Transform> found = new System.Collections.Generic.List<Transform>();
        foreach (Transform t in head.GetComponentsInChildren<Transform>())
            if (t.name == "Eyebrow") found.Add(t);
        eyebrows = found.ToArray();
        eyebrowStart = new Vector3[eyebrows.Length];
        for (int i = 0; i < eyebrows.Length; i++) eyebrowStart[i] = eyebrows[i].localPosition;
    }

    // A little surprised hop and head shake, e.g. when the player finds a clue on them ("Oh no!")
    public void ReactToClue()
    {
        reactStart = Time.time;
        MoodDirector.ClueFoundOn(this); // a surprised face for a moment
    }

    // How far through the reaction they are (0 to 1), or -1 if they are not reacting
    float ReactionProgress()
    {
        float age = Time.time - reactStart;
        return age >= 0f && age < ReactSeconds ? age / ReactSeconds : -1f;
    }

    // Called when the player presses E on this suspect
    public override void Interact()
    {
        // Once the player has found the right clue, the suspect has something new to say
        // The normal line always comes first: if the player found the clue before ever talking to us,
        // we first say our normal line (the "?" marker stays), and the new line the next time.
        bool sayNewLine = secondLineAfter != null && secondLineAfter.IsFound && secondLine != "" && heardFirstLine;
        string line = sayNewLine ? secondLine : dialogue;
        if (secondLineAfter != null) Voice.clip = sayNewLine ? secondVoice : firstVoice;
        if (sayNewLine && !heardSecondLine)
        {
            ReactToClue();               // caught out: a little "Oops!"
            MoodDirector.OwnedUp(this);  // ...and an embarrassed face from now on
        }
        if (sayNewLine) heardSecondLine = true; // the "?" marker goes away
        else heardFirstLine = true;

        // Let the GameManager stop any other voice and play ours
        GameManager.Instance.PlayVoice(Voice);

        // Show "Name: line" at the bottom of the screen, and write it in the detective notebook
        UIManager.Instance.ShowSpeech(this, suspectName + ": \"" + line + "\"");
        GameManager.Instance.RecordStatement(suspectName, line);
    }

    // "Continue my case": put back whether the player had already heard this person's lines
    public void RestoreHeard(bool heardFirst, bool heardSecond)
    {
        heardFirstLine = heardFirst || heardSecond;
        heardSecondLine = heardSecond;
        if (heardSecond) MoodDirector.OwnedUp(this); // they had owned up: still embarrassed
    }

    // Give this suspect a second line, said after the player finds a clue ("ask again").
    // Call it after the normal line and voice are set up. voice can be null (text only).
    public void AddSecondLine(ClueObject afterClue, string line, AudioClip voice)
    {
        secondLineAfter = afterClue;
        secondLine = line;
        afterClue.askAgainSuspect = this; // so the clue can tell the player to come back and ask again
        firstVoice = Voice.clip;
        secondVoice = voice;
    }

    // Update runs every frame: play the little animations
    void Update()
    {
        Breathe();
        Blink();
        MoveMouth();
        MoveBody();
        TurnHeadToPlayer();
        MoveEyebrows();
    }

    // Shift weight slowly, turn a little towards the player while talking, and hop when surprised
    void MoveBody()
    {
        float wantedTurn = 0f;
        Camera cam = Camera.main;
        if (Voice.isPlaying && cam != null)
        {
            Vector3 toPlayer = Quaternion.Inverse(startRotation) * (cam.transform.position - startPosition);
            wantedTurn = Mathf.Clamp(Mathf.Atan2(toPlayer.x, toPlayer.z) * Mathf.Rad2Deg, -MaxBodyTurn, MaxBodyTurn);
        }
        bodyTurn = Mathf.Lerp(bodyTurn, wantedTurn, Time.deltaTime * BodyTurnSpeed);

        float shift = Mathf.Sin(Time.time * WeightShiftSpeed + breathOffset);
        transform.rotation = startRotation * Quaternion.Euler(0f, bodyTurn + shift * WeightShiftTurn, shift * WeightShiftLean);

        float react = ReactionProgress();
        float hop = react >= 0f ? Mathf.Sin(react * Mathf.PI) * ReactHop : 0f;
        transform.position = startPosition + Vector3.up * hop;
    }

    // Lift the eyebrows a little while talking, and high when surprised
    void MoveEyebrows()
    {
        float lift = Voice.isPlaying ? EyebrowRaise * (0.5f + 0.5f * Mathf.Sin(Time.time * 6f)) : 0f;
        if (ReactionProgress() >= 0f) lift = SurprisedEyebrowRaise;
        for (int i = 0; i < eyebrows.Length; i++)
            if (eyebrows[i] != null) eyebrows[i].localPosition = eyebrowStart[i] + Vector3.up * lift;
    }

    // Gently grow and shrink the chest, like breathing in and out
    void Breathe()
    {
        if (chest == null) return;

        float breath = Mathf.Sin((Time.time + breathOffset) * 2f * Mathf.PI / BreathSeconds); // -1 to 1
        float grow = 1f + BreathAmount * (breath + 1f) * 0.5f;
        chest.localScale = new Vector3(chestStartScale.x * grow, chestStartScale.y, chestStartScale.z * grow);
    }

    // Close the eyes for a moment every few seconds
    void Blink()
    {
        if (eyes == null) return;

        bool blinking = Time.time >= nextBlinkTime && Time.time < nextBlinkTime + BlinkLength;
        eyes.localScale = blinking ? new Vector3(eyesStartScale.x, eyesStartScale.y * 0.1f, eyesStartScale.z) : eyesStartScale;

        // After a blink, pick when the next one happens
        if (Time.time >= nextBlinkTime + BlinkLength)
            nextBlinkTime = Time.time + Random.Range(MinBlinkGap, MaxBlinkGap);
    }

    // Open and close the mouth while this suspect's voice clip is playing
    void MoveMouth()
    {
        if (mouth == null) return;

        float open = Voice.isPlaying ? MouthClosed + MouthOpenAmount * Mathf.Abs(Mathf.Sin(Time.time * MouthSpeed)) : 1f;
        mouth.localScale = new Vector3(mouthStartScale.x, mouthStartScale.y * open, mouthStartScale.z);
    }

    // Smoothly turn the head to look at the player when they are close, otherwise look ahead
    void TurnHeadToPlayer()
    {
        if (head == null) return;

        // Nobody near: slowly look around
        float t = Time.time;
        Quaternion goal = Quaternion.Euler(Mathf.Sin(t * 0.23f + breathOffset) * IdleGlanceTilt, Mathf.Sin(t * 0.13f + breathOffset * 2f) * IdleGlanceTurn, 0f);
        Camera cam = Camera.main;

        if (cam != null && Vector3.Distance(cam.transform.position, head.position) < LookAtPlayerDistance)
        {
            // Where the player's eyes are, seen from our body (so "forward" means our forward)
            Vector3 local = transform.InverseTransformDirection(cam.transform.position - head.position);
            float flatDistance = new Vector2(local.x, local.z).magnitude;
            float turn = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -MaxHeadTurn, MaxHeadTurn);
            float tilt = Mathf.Clamp(-Mathf.Atan2(local.y, flatDistance) * Mathf.Rad2Deg, -MaxHeadTilt, MaxHeadTilt);
            goal = Quaternion.Euler(tilt, turn, 0f);
        }

        // Small nods while talking, and a quick head shake when surprised
        if (Voice.isPlaying) goal *= Quaternion.Euler(Mathf.Sin(t * NodSpeed) * NodDegrees, 0f, 0f);
        head.localRotation = Quaternion.Slerp(head.localRotation, goal, Time.deltaTime * HeadTurnSpeed);
        float react = ReactionProgress();
        if (react >= 0f) head.localRotation *= Quaternion.Euler(0f, Mathf.Sin(react * 28f) * ReactHeadShake * (1f - react), 0f);
    }
}
