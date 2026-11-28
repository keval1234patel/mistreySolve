using UnityEngine;

// A suspect the player can talk to. Talking plays their voice clip and shows their line.
// Small animations make them feel alive: they breathe, blink, turn their head toward the
// player when the player is close, and move their mouth while their voice clip plays.
[RequireComponent(typeof(AudioSource))]
public class SuspectNPC : Interactable
{
    // The suspect's name (also used for the floating label and the accuse buttons)
    public string suspectName = "Someone";

    // What the suspect says when the player talks to them
    [TextArea] public string dialogue = "...";

    // "Ask again": after the player finds secondLineAfter, the suspect says secondLine instead
    // (usually admitting something). Not used unless a puzzle calls AddSecondLine.
    [TextArea] public string secondLine = "";
    public ClueObject secondLineAfter;
    AudioClip firstVoice, secondVoice; // the recorded voices for the two lines
    bool heardSecondLine;              // true once the player has listened to the new line

    // True when the player has found the right clue but has not talked to this suspect again yet.
    // While it is true, a "?" marker floats above their head and the clue text says "ask again".
    public bool HasNewLineWaiting =>
        secondLineAfter != null && secondLineAfter.IsFound && secondLine != "" && !heardSecondLine;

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
    const float MouthOpenAmount = 3f;        // how wide the mouth opens while talking
    const float MouthSpeed = 16f;            // how fast the mouth moves while talking
    const float BreathSeconds = 3.5f;        // one slow breath in and out takes this long
    const float BreathAmount = 0.025f;       // the chest grows 2.5% when breathing in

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
    }

    // Called when the player presses E on this suspect
    public override void Interact()
    {
        // Once the player has found the right clue, the suspect has something new to say
        bool sayNewLine = secondLineAfter != null && secondLineAfter.IsFound && secondLine != "";
        string line = sayNewLine ? secondLine : dialogue;
        if (secondLineAfter != null) Voice.clip = sayNewLine ? secondVoice : firstVoice;
        if (sayNewLine) heardSecondLine = true; // the "?" marker goes away

        // Let the GameManager stop any other voice and play ours
        GameManager.Instance.PlayVoice(Voice);

        // Show "Name: line" at the bottom of the screen, and write it in the detective notebook
        UIManager.Instance.ShowMessage(suspectName + ": \"" + line + "\"");
        GameManager.Instance.RecordStatement(suspectName, line);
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
        TurnHeadToPlayer();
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

        float open = Voice.isPlaying ? 1f + MouthOpenAmount * Mathf.Abs(Mathf.Sin(Time.time * MouthSpeed)) : 1f;
        mouth.localScale = new Vector3(mouthStartScale.x, mouthStartScale.y * open, mouthStartScale.z);
    }

    // Smoothly turn the head to look at the player when they are close, otherwise look ahead
    void TurnHeadToPlayer()
    {
        if (head == null) return;

        Quaternion goal = Quaternion.identity; // looking straight ahead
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

        head.localRotation = Quaternion.Slerp(head.localRotation, goal, Time.deltaTime * HeadTurnSpeed);
    }
}
