using UnityEngine;

// The feelings a character's face can show
public enum Mood
{
    Happy,        // a big open smile and smiling eyes
    Calm,         // a small, friendly smile
    Cheeky,       // a sly little smile, one eyebrow up ("Who, me?")
    Sad,          // a frown, eyebrows up in the middle
    Worried,      // a wobbly mouth, worried eyebrows and a drop of sweat
    Scared,       // an "O" mouth, eyebrows high, small pupils and a drop of sweat
    Surprised,    // an "O" mouth and eyebrows shooting up
    Embarrassed,  // a shy smile and bright red cheeks (caught out!)
}

// FaceExpression changes a character's face to show how they feel: their mouth, eyebrows, eyelids,
// pupils, cheeks and a cartoon sweat drop. Every character has one (CharacterBuilder adds it), and
// MoodDirector decides how everyone feels as the puzzle goes on.
// A "resting" mood stays until it is changed; a "flash" mood shows for a few seconds and then the face
// goes back to its resting mood (e.g. a quick surprise when the player finds a clue on them).
public class FaceExpression : MonoBehaviour
{
    // ---------- How far each feature moves (metres and degrees, in head space) ----------
    const float SmilingEyesLift = 0.0045f;     // the lower eyelids rise when smiling (smiling eyes)
    const float SadLidDrop = 0.004f;           // the upper eyelids droop when sad
    const float SmallPupils = 0.7f;            // pupils shrink when scared
    const float EmbarrassedBlushAlpha = 0.8f;  // cheeks go bright red

    // ---------- The face parts (set by CharacterBuilder) ----------
    public GameObject[] mouths;                // one mouth shape for each MouthShape, only one shown at a time
    public Transform[] browShapes;             // the left and right eyebrow shapes (inside the "Eyebrow" groups)
    public float[] browSides;                  // -1 for the left eyebrow, +1 for the right
    public float browAngle;                    // the eyebrows' normal tilt (from the person's FaceShape)
    public Transform[] upperLids, lowerLids;
    public Transform[] pupils;
    public GameObject sweatDrop;
    public Material[] blush;                   // the see-through rosy cheeks
    public Mood restingMood = Mood.Happy;

    // The shapes of the mouth (the order of the "mouths" list)
    public enum MouthShape { BigSmile, Smile, CheekySmile, Frown, Wobbly, Oh }

    Vector3[] upperStart, lowerStart, pupilStart;
    float blushStartAlpha;
    Mood shown = (Mood)(-1);   // what the face shows right now
    Mood flashMood;
    float flashUntil = -1f;
    bool started;

    // Remember where everything starts, then show the resting mood
    void Start()
    {
        upperStart = Positions(upperLids);
        lowerStart = Positions(lowerLids);
        pupilStart = new Vector3[pupils.Length];
        for (int i = 0; i < pupils.Length; i++) pupilStart[i] = pupils[i].localScale;
        if (blush.Length > 0) blushStartAlpha = blush[0].color.a;
        started = true;
        Show(restingMood);
    }

    static Vector3[] Positions(Transform[] parts)
    {
        Vector3[] p = new Vector3[parts.Length];
        for (int i = 0; i < parts.Length; i++) p[i] = parts[i].localPosition;
        return p;
    }

    // Set the mood the face keeps (until it is changed again)
    public void SetResting(Mood mood)
    {
        restingMood = mood;
        if (started && Time.time >= flashUntil) Show(mood);
    }

    // Show a mood for a few seconds, then go back to the resting mood
    public void Flash(Mood mood, float seconds)
    {
        flashMood = mood;
        flashUntil = Time.time + seconds;
        if (started) Show(mood);
    }

    // Update runs every frame: when a flash is over, go back to the resting mood
    void Update()
    {
        Mood wanted = Time.time < flashUntil ? flashMood : restingMood;
        if (wanted != shown) Show(wanted);
    }

    // Change every part of the face to show one mood
    void Show(Mood mood)
    {
        shown = mood;
        MouthShape mouth;
        float browTurn, browLift, smileEyes = 0f, lidDrop = 0f, pupilSize = 1f;
        bool sweat = false, bigBlush = false;
        float cheekyLift = 0f; // one eyebrow higher than the other
        switch (mood)
        {
            case Mood.Happy: mouth = MouthShape.BigSmile; browTurn = 4f; browLift = 0.003f; smileEyes = 1f; break;
            case Mood.Calm: mouth = MouthShape.Smile; browTurn = 0f; browLift = 0f; smileEyes = 0.4f; break;
            case Mood.Cheeky: mouth = MouthShape.CheekySmile; browTurn = -2f; browLift = 0f; smileEyes = 0.6f; cheekyLift = 0.008f; break;
            case Mood.Sad: mouth = MouthShape.Frown; browTurn = 18f; browLift = 0.002f; lidDrop = 1f; break;
            case Mood.Worried: mouth = MouthShape.Wobbly; browTurn = 22f; browLift = 0.004f; sweat = true; break;
            case Mood.Scared: mouth = MouthShape.Oh; browTurn = 14f; browLift = 0.01f; pupilSize = SmallPupils; sweat = true; break;
            case Mood.Surprised: mouth = MouthShape.Oh; browTurn = 0f; browLift = 0.012f; pupilSize = 0.85f; break;
            default: mouth = MouthShape.Smile; browTurn = 10f; browLift = 0.002f; smileEyes = 0.7f; bigBlush = true; break; // Embarrassed
        }

        for (int i = 0; i < mouths.Length; i++)
            if (mouths[i] != null) mouths[i].SetActive(i == (int)mouth);

        // Eyebrows: turning them more "kind" raises their inner ends (worried, sad); lifting shows surprise
        for (int i = 0; i < browShapes.Length; i++)
        {
            float side = browSides[i];
            float lift = browLift + (side < 0 ? cheekyLift : -cheekyLift * 0.3f);
            browShapes[i].localRotation = Quaternion.Euler(0f, 0f, side * -(browAngle + browTurn));
            browShapes[i].localPosition = new Vector3(0f, lift, 0f);
        }
        for (int i = 0; i < lowerLids.Length; i++) lowerLids[i].localPosition = lowerStart[i] + Vector3.up * (SmilingEyesLift * smileEyes);
        for (int i = 0; i < upperLids.Length; i++) upperLids[i].localPosition = upperStart[i] + Vector3.down * (SadLidDrop * lidDrop);
        for (int i = 0; i < pupils.Length; i++) pupils[i].localScale = pupilStart[i] * pupilSize;
        if (sweatDrop != null) sweatDrop.SetActive(sweat);
        foreach (Material m in blush)
        {
            Color c = m.color;
            c.a = bigBlush ? EmbarrassedBlushAlpha : blushStartAlpha;
            m.color = c;
        }
    }
}
