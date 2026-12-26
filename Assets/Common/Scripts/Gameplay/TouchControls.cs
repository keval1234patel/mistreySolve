using System.Collections.Generic;
using UnityEngine;

// TouchControls: playing with fingers on a phone or tablet.
//   - Left thumb: put it down anywhere on the lower left of the screen and a joystick appears under it; slide to walk
//   - Right thumb: drag anywhere else to look around
//   - A quick tap on a person or thing inspects it or talks to them (instead of aiming and pressing E)
// Fingers that start on an on-screen button are left to the button. PlayerController reads Move, Look and the tap.
// It is only added on a phone (see TouchInput.Active), so the computer controls are not changed.
[DefaultExecutionOrder(-50)] // read the fingers before PlayerController uses them in the same frame
public class TouchControls : MonoBehaviour
{
    public static TouchControls Instance { get; private set; }

    // ---------- What the player is doing this frame (read by PlayerController) ----------
    public Vector2 Move { get; private set; }        // walking: x = sideways, y = forwards (each -1 to 1)
    public Vector2 Look { get; private set; }        // turning this frame, in degrees (x = left/right, y = up/down)
    public bool Tapped { get; private set; }         // true for one frame after a quick tap
    public Vector2 TapPoint { get; private set; }    // where the tap was (screen pixels, from the bottom-left)

    // ---------- The joystick (UIManager draws it) ----------
    public bool JoystickHeld => joystickFinger != NoFinger;
    public Vector2 JoystickCentre { get; private set; } // screen pixels, from the bottom-left
    public Vector2 JoystickKnob { get; private set; }   // where the knob is drawn (screen pixels)
    public float JoystickRadius => Mathf.Clamp(Screen.height * 0.12f, 60f, 260f);

    // The joystick's resting place (shown faintly so the player knows where to put their thumb)
    public Vector2 JoystickHome => new Vector2(Screen.safeArea.xMin + JoystickRadius * 1.5f, Screen.safeArea.yMin + JoystickRadius * 1.5f);

    // The joystick can be started on the left part of the screen, below this height
    // (kept to the corner, so the rest of the floor can be tapped to walk there)
    const float JoystickZoneWidth = 0.3f;   // fraction of the screen's width
    const float JoystickZoneHeight = 0.5f;  // fraction of the screen's height (from the bottom)

    // Turning speed: dragging a finger across the whole width of the screen turns this many degrees
    const float DegreesPerScreenWidth = 170f;

    // A tap is short and hardly moves
    const float TapMaxSeconds = 0.35f;
    float TapMaxMove => Mathf.Max(12f, Screen.height * 0.03f);

    // Asks the UI whether a point (screen pixels, from the bottom-left) is on a button
    public System.Func<Vector2, bool> IsOnButton;

    const int NoFinger = int.MinValue;
    const int MouseFinger = -1; // the mouse, when testing in the Editor
    int joystickFinger = NoFinger;
    Vector2 joystickStart;    // where the thumb landed (a quick touch there that hardly moves is a tap, not walking)
    float joystickStartTime;
    bool joystickMovedTooFar;
    int lookFinger = NoFinger;
    Vector2 lookLast, lookStart;
    float lookStartTime;
    bool lookMovedTooFar;
    readonly HashSet<int> ignoredFingers = new HashSet<int>(); // fingers that started on a button

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        Look = Vector2.zero;
        Tapped = false;

        // Only while exploring: when a panel or popup is open, let go of everything
        GameManager game = GameManager.Instance;
        if (game == null || !game.CanPlayerAct || (game.Player != null && game.Player.IsInCloseUp))
        {
            ReleaseAll();
            return;
        }

        ForgetLiftedFingers();
        if (Input.touchCount > 0)
            foreach (Touch touch in Input.touches) HandleFinger(touch.fingerId, touch.phase, touch.position);
        else if (Application.isEditor) HandleMouseAsFinger();
    }

    // Sometimes a finger is lifted without the game ever hearing "Ended" (the app lost focus, a video ad, a system
    // swipe). The game then thought that finger was still looking around, and ignored every new touch outside the
    // walk stick: no looking, no tapping clues. So forget any finger that is no longer on the screen.
    // (A finger that has just been lifted is still in the list this frame, so its tap is not lost.)
    void ForgetLiftedFingers()
    {
        if (lookFinger != NoFinger && !IsOnScreen(lookFinger)) lookFinger = NoFinger;
        if (joystickFinger != NoFinger && !IsOnScreen(joystickFinger)) { joystickFinger = NoFinger; Move = Vector2.zero; }
        if (ignoredFingers.Count > 0) ignoredFingers.RemoveWhere(id => !IsOnScreen(id));
    }

    static bool IsOnScreen(int id)
    {
        if (id == MouseFinger) return Input.GetMouseButton(0) || Input.GetMouseButtonUp(0); // the Editor's mouse
        for (int i = 0; i < Input.touchCount; i++)
            if (Input.GetTouch(i).fingerId == id) return true;
        return false;
    }

    // In the Editor: the left mouse button acts as one finger
    void HandleMouseAsFinger()
    {
        Vector2 position = Input.mousePosition;
        if (Input.GetMouseButtonDown(0)) HandleFinger(MouseFinger, TouchPhase.Began, position);
        else if (Input.GetMouseButton(0)) HandleFinger(MouseFinger, TouchPhase.Moved, position);
        else if (Input.GetMouseButtonUp(0)) HandleFinger(MouseFinger, TouchPhase.Ended, position);
    }

    void HandleFinger(int id, TouchPhase phase, Vector2 position)
    {
        bool ended = phase == TouchPhase.Ended || phase == TouchPhase.Canceled;
        if (phase == TouchPhase.Began) StartFinger(id, position);

        if (ignoredFingers.Contains(id))
        {
            if (ended) ignoredFingers.Remove(id);
            return;
        }

        if (id == joystickFinger)
        {
            Vector2 offset = Vector2.ClampMagnitude(position - JoystickCentre, JoystickRadius);
            JoystickKnob = JoystickCentre + offset;
            Move = offset / JoystickRadius;
            if ((position - joystickStart).magnitude > TapMaxMove) joystickMovedTooFar = true;
            if (!joystickMovedTooFar) Move = Vector2.zero; // don't start walking until the thumb really slides
            if (ended)
            {
                joystickFinger = NoFinger;
                Move = Vector2.zero;
                if (!joystickMovedTooFar && Time.time - joystickStartTime <= TapMaxSeconds)
                {
                    Tapped = true; // a quick tap in the corner: tap the floor or the thing there
                    TapPoint = position;
                }
            }
        }
        else if (id == lookFinger)
        {
            Vector2 delta = position - lookLast;
            lookLast = position;
            float degreesPerPixel = DegreesPerScreenWidth / Mathf.Max(1, Screen.width);
            Look += delta * degreesPerPixel;
            if ((position - lookStart).magnitude > TapMaxMove) lookMovedTooFar = true;
            if (ended)
            {
                lookFinger = NoFinger;
                if (!lookMovedTooFar && Time.time - lookStartTime <= TapMaxSeconds)
                {
                    Tapped = true;
                    TapPoint = position;
                }
            }
        }
    }

    // A finger touched the screen: is it for a button, the joystick or looking around?
    void StartFinger(int id, Vector2 position)
    {
        if (IsOnButton != null && IsOnButton(position)) { ignoredFingers.Add(id); return; }

        bool inJoystickZone = position.x < Screen.width * JoystickZoneWidth && position.y < Screen.height * JoystickZoneHeight;
        if (inJoystickZone && joystickFinger == NoFinger)
        {
            joystickFinger = id;
            // Keep the whole joystick on the screen, even if the thumb lands near the edge
            Rect safe = Screen.safeArea;
            float r = JoystickRadius;
            JoystickCentre = new Vector2(Mathf.Clamp(position.x, safe.xMin + r, safe.xMax - r), Mathf.Clamp(position.y, safe.yMin + r, safe.yMax - r));
            JoystickKnob = position;
            joystickStart = position;
            joystickStartTime = Time.time;
            joystickMovedTooFar = false;
            Move = Vector2.zero;
        }
        else if (lookFinger == NoFinger)
        {
            lookFinger = id;
            lookLast = lookStart = position;
            lookStartTime = Time.time;
            lookMovedTooFar = false;
        }
        else ignoredFingers.Add(id); // a third finger: ignore it
    }

    void ReleaseAll()
    {
        joystickFinger = NoFinger;
        lookFinger = NoFinger;
        Move = Vector2.zero;
        ignoredFingers.Clear();
        // Fingers already on the screen when exploring starts again are ignored until they are lifted
        foreach (Touch touch in Input.touches) ignoredFingers.Add(touch.fingerId);
        if (Application.isEditor && Input.GetMouseButton(0)) ignoredFingers.Add(MouseFinger);
    }
}
