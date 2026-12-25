using System.Collections.Generic;
using UnityEngine;

// First-person player: WASD to walk, mouse to look, E / left click to interact,
// Tab to free the mouse cursor (to click on-screen buttons), or to open the answer panel
// once every clue is found.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    // Walking speed in metres per second
    public float moveSpeed = 3.5f;

    // How fast the camera turns when the mouse moves
    public float mouseSensitivity = 2.5f;

    // How far away (metres) the player can interact with things
    public float interactDistance = 3f;

    // How far we check when the player clicks on something that is out of reach (metres)
    const float TooFarCheckDistance = 30f;

    // Stop the player looking further up/down than this (degrees) so they can't flip over
    const float MaxLookAngle = 80f;

    // Downward pull so the player stays on the floor
    const float Gravity = -9.81f;

    // The thing the player is currently looking at (null if nothing). UIManager reads this.
    public Interactable CurrentTarget { get; private set; }

    // Where the look-ray hit the target (the close-up looks at this spot)
    Vector3 targetPoint;

    // ---------- Clue close-up (like a detective leaning in to look) ----------
    // When a clue is found for the first time, the camera turns to it and gently zooms in, then zooms back out.
    const float CloseUpTurnSeconds = 0.35f;   // turning to look at the clue
    const float CloseUpHoldSeconds = 0.9f;    // looking at it
    const float CloseUpBackSeconds = 0.4f;    // zooming back out
    const float CloseUpZoomFov = 40f;         // field of view while zoomed in (normal is about 60)
    bool closeUp;
    float closeUpStart, normalFov;
    float fromYaw, fromPitch, toYaw, toPitch;

    // True while the camera is doing its close-up (the player cannot walk or look around then)
    public bool IsInCloseUp => closeUp;

    // References set up in Start
    CharacterController controller;
    Camera playerCamera;

    // Current up/down camera angle
    float pitch;

    // Current falling speed (only used for gravity)
    float verticalVelocity;

    // Start runs once: find our components
    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>();
        normalFov = playerCamera.fieldOfView;
        if (TouchInput.Active) StartCoroutine(BuildWalkPaths());
    }

    // Phones: once the place is built (wait one frame, so every puzzle object is in its spot), work out the
    // walkable floor, so tap-to-walk can go around furniture
    System.Collections.IEnumerator BuildWalkPaths()
    {
        yield return null;
        WalkPaths.Build(controller);
    }

    void OnDestroy()
    {
        WalkPaths.Clear(); // the next puzzle builds its own
    }

    // Update runs every frame
    void Update()
    {
        GameManager game = GameManager.Instance;

        // No GameManager in this scene (or it's not set up yet): do nothing this frame instead of crashing
        if (game == null) return;

        // Tab key:
        //   - all clues found: opens the "Who ate the cake?" answer panel (Tab again goes back)
        //   - otherwise: frees / locks the mouse while exploring
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (game.State == GameState.Playing && game.AllCluesFound) UIManager.Instance.OpenAccusePanel(game);
            else if (game.State == GameState.Accusing) game.CloseAccusation();
            else if (game.State == GameState.Playing) game.SetMouseFree(!game.MouseFree);
        }

        // Only move, look and interact while exploring with the mouse locked
        if (!game.CanPlayerAct)
        {
            CurrentTarget = null;
            if (walking) { walking = false; walkFor = null; lookAtSparkleWhenDone = false; WalkMarker.Hide(); } // a panel opened: stop walking
            return;
        }

        // During the clue close-up the camera moves by itself
        if (closeUp)
        {
            UpdateCloseUp();
            return;
        }

        LookAround();
        Move();
        FindTarget();
        UpdateZoom();

        // On a phone: a tap walks to the floor, or walks up to a person or thing and talks to / inspects it
        TouchControls touch = TouchInput.Active ? TouchControls.Instance : null;
        if (touch != null)
        {
            if (touch.Tapped) TapAt(game, touch.TapPoint);
            return;
        }

        // E key or left mouse click interacts with the target
        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            if (CurrentTarget != null)
            {
                int cluesBefore = game.CluesFound;
                CurrentTarget.Interact();
                if (game.CluesFound > cluesBefore) StartCloseUp(targetPoint); // a new clue: take a closer look!
            }
            else ShowTooFarMessageIfNeeded(); // maybe they clicked on someone far away
        }
    }

    // ==================== Phones: tap to walk, tap to talk ====================
    // Tap the floor: the player walks there by themselves. Tap a person or thing that is far away: the player walks up
    // to it and then talks to them / inspects it. A close one is inspected at once. Moving the joystick stops the walk.
    const float WalkTurnSpeed = 220f;         // degrees per second while turning towards where they are walking
    const float StopNearPerson = 1.5f;        // metres from a person where the walk ends
    const float StopNearThing = 1.2f;         // metres from a thing where the walk ends
    const float StopOnFloor = 0.12f;          // metres from a tapped spot on the floor
    const float StuckSeconds = 0.4f;          // a walk blocked (by furniture) this long stops
    const float FloorNormal = 0.6f;           // a surface this flat counts as floor
    const float InFrontOfWall = 0.45f;        // a tapped wall: walk to just in front of it

    bool walking;
    Vector3 walkTarget;
    float walkStopDistance;
    Interactable walkFor;     // what to talk to / inspect when the walk ends (null = just walk)
    Vector3 walkForPoint;     // the spot on it that was tapped
    bool walkToThing;         // walking to a person or thing (they must be able to see it at the end), not to a floor spot
    Vector3 Feet => transform.position + controller.center + Vector3.down * (controller.height / 2f);
    Vector3 stuckCheckPosition;
    float stuckCheckTime;
    int stuckCheckFrame;
    const int StuckFrames = 8;                // ...and at least this many frames
    const float CornerReached = 0.25f;        // this close to a corner of the route: go on to the next one
    readonly List<Vector3> route = new List<Vector3>(); // the way round the furniture (empty = straight there)
    int routeIndex;                           // the corner being walked to

    // True while walking by themselves to a tapped spot
    public bool IsWalkingToTap => walking;

    // A tap on the screen (phone)
    void TapAt(GameManager game, Vector2 screenPoint)
    {
        Ray ray = playerCamera.ScreenPointToRay(screenPoint);
        if (!Physics.Raycast(ray, out RaycastHit hit, TooFarCheckDistance, ~0, QueryTriggerInteraction.Ignore)) return;

        Interactable tapped = hit.collider.GetComponentInParent<Interactable>();
        if (tapped != null && hit.distance <= interactDistance)
        {
            // Close enough: inspect it / talk to them now
            walking = false;
            UseThing(game, tapped, hit.collider.bounds.center);
            return;
        }

        if (tapped != null)
        {
            // Far away: walk up to them first
            SuspectNPC person = tapped as SuspectNPC;
            SuspectNPC wearer = person == null ? hit.collider.GetComponentInParent<SuspectNPC>() : null;
            if (person != null) StartWalk(person.transform.position, StopNearPerson, person, hit.collider.bounds.center, true);
            else if (wearer != null) StartWalk(wearer.transform.position, StopNearPerson, tapped, hit.collider.bounds.center, true); // a clue on someone (cake on a hoodie): walk up to them, then inspect it
            else StartWalk(hit.point, StopNearThing, tapped, hit.collider.bounds.center, true);
            return;
        }

        // An invisible wall (the sides of the beach pier) is in front of floor the player can walk to (the sand below
        // the pier): the tap is for that floor, so walk there (down the pier's ramp), not to the wall
        if (IsInvisibleWall(hit.collider) && TryFloorPastInvisibleWalls(ray, out Vector3 floorSpot))
        {
            StartWalk(floorSpot, StopOnFloor, null, floorSpot, false, true);
            return;
        }

        // The floor (or a wall or a piece of furniture): walk there
        Vector3 spot = hit.point;
        if (hit.normal.y < FloorNormal) spot += new Vector3(hit.normal.x, 0f, hit.normal.z).normalized * InFrontOfWall;
        StartWalk(spot, StopOnFloor, null, spot, false);
    }

    // An invisible wall: a solid box with its picture switched off (not a clue's invisible click box)
    static bool IsInvisibleWall(Collider c)
    {
        Renderer r = c.GetComponent<Renderer>();
        return r != null && !r.enabled && c.GetComponentInParent<Interactable>() == null;
    }

    // Look past the invisible walls along the tap's ray: if the first real thing behind them is floor the player can
    // walk to, that is the spot. Anything else (a person, a clue, a wall, the sea): false, and the tap works as before.
    static readonly RaycastHit[] tapHits = new RaycastHit[32];
    bool TryFloorPastInvisibleWalls(Ray ray, out Vector3 floorSpot)
    {
        floorSpot = Vector3.zero;
        int count = Physics.RaycastNonAlloc(ray, tapHits, TooFarCheckDistance, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(tapHits, 0, count, Comparer<RaycastHit>.Create((a, b) => a.distance.CompareTo(b.distance)));
        for (int i = 0; i < count; i++)
        {
            Collider c = tapHits[i].collider;
            if (c is CharacterController || IsInvisibleWall(c)) continue;
            if (c.GetComponentInParent<Interactable>() != null || tapHits[i].normal.y < FloorNormal) return false;
            if (!WalkPaths.CanReachFloor(transform.position, tapHits[i].point)) return false;
            floorSpot = tapHits[i].point;
            return true;
        }
        return false;
    }

    // toThing = the walk is to a person or thing (at thingPoint), not just to a spot on the floor
    // toFloorHere = target is a spot on the floor, maybe lower or higher than the player (the sand below the pier)
    void StartWalk(Vector3 target, float stopDistance, Interactable thing, Vector3 thingPoint, bool toThing, bool toFloorHere = false)
    {
        walking = true;
        walkToThing = toThing;
        lookAtSparkleWhenDone = false; // a new walk (GoToSparkle sets it again after this)
        walkTarget = target;
        walkStopDistance = stopDistance;
        walkFor = thing;
        walkForPoint = thingPoint;
        stuckCheckPosition = transform.position;
        stuckCheckTime = Time.time;
        stuckCheckFrame = Time.frameCount;

        // The way there, around furniture (no route found: straight there, as before)
        if (toThing) WalkPaths.TryRouteToSee(transform.position, target, thingPoint, route); // never behind a wall
        else WalkPaths.TryRoute(transform.position, target, route, toFloorHere);
        routeIndex = 0;

        // A small gold ring on the floor shows where they are going
        Vector3 feet = Feet;
        float markerY = toFloorHere ? target.y : thing == null ? Mathf.Max(feet.y, target.y) : feet.y;
        WalkMarker.Show(new Vector3(target.x, markerY, target.z));
    }

    // One step of the walk to a tapped spot: the direction to walk in (world space, length 0 to 1)
    Vector3 WalkStep()
    {
        Vector3 to = walkTarget - transform.position;
        to.y = 0f;
        float distance = to.magnitude;
        // Near enough (but not if a wall is in between: then go on round to the door)
        if (distance <= walkStopDistance && (!walkToThing || route.Count == 0 || WalkPaths.CanSee(Feet, walkForPoint))) { EndWalk(); return Vector3.zero; }

        // Blocked by something (a table, a wall)? Stop instead of pushing against it
        // (also a few frames must pass, so one slow frame on a busy phone doesn't count as being stuck)
        if (Time.time - stuckCheckTime > StuckSeconds && Time.frameCount - stuckCheckFrame >= StuckFrames)
        {
            if ((transform.position - stuckCheckPosition).sqrMagnitude < 0.03f * 0.03f) { EndWalk(); return Vector3.zero; }
            stuckCheckPosition = transform.position;
            stuckCheckTime = Time.time;
            stuckCheckFrame = Time.frameCount;
        }

        // Following a route round the furniture: head for the next corner (the last corner is the end of the way)
        Vector3 heading = to;
        float left = Mathf.Max(0f, distance - walkStopDistance);
        while (routeIndex < route.Count)
        {
            Vector3 toCorner = route[routeIndex] - transform.position;
            toCorner.y = 0f;
            bool lastCorner = routeIndex == route.Count - 1;
            if (toCorner.magnitude > (lastCorner ? StopOnFloor : CornerReached))
            {
                heading = toCorner;
                if (lastCorner) left = Mathf.Min(left, toCorner.magnitude);
                else left = 1f; // not slowing down yet
                break;
            }
            if (lastCorner) { EndWalk(); return Vector3.zero; } // as close as the floor goes
            routeIndex++;
        }

        // Turn towards where we are going (the camera follows), and slow down a little at the end
        Quaternion facing = Quaternion.LookRotation(heading);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, WalkTurnSpeed * Time.deltaTime);
        return heading.normalized * Mathf.Clamp(left + 0.3f, 0.35f, 1f);
    }

    // ---------- The hints' SPARKLE: take the player to the sparkling clue ----------
    // The player walks there by themselves (round the furniture, like a tap-to-walk), then turns to look at it.
    // They still tap the clue themselves, so it is a hint and not "find it for me".
    const float AlreadyNearSparkle = 2f;      // this close (metres): just turn to look, no walk
    bool lookAtSparkleWhenDone;               // the walk is to a sparkle: turn to look at it at the end
    Vector3 sparklePoint;

    // point = the middle of the sparkling thing. person = the person it is on (a clue on someone), or null.
    public void GoToSparkle(Vector3 point, SuspectNPC person)
    {
        if (controller == null) return;
        Vector3 standAt = person != null ? person.transform.position : point;
        Vector3 flat = standAt - transform.position;
        flat.y = 0f;
        if (flat.magnitude <= AlreadyNearSparkle && WalkPaths.CanSee(Feet, point)) // (not through a wall)
        {
            walking = false;
            WalkMarker.Hide();
            StartCloseUp(point, false); // close already: just turn to it
            return;
        }
        StartWalk(standAt, person != null ? StopNearPerson : StopNearThing, null, point, true);
        lookAtSparkleWhenDone = true;
        sparklePoint = point;
    }

    // The "... has something NEW to say" sign was tapped: walk to that person and talk to them (the same as tapping
    // on them, but from anywhere, even another room)
    public void GoToPerson(SuspectNPC person)
    {
        GameManager game = GameManager.Instance;
        if (controller == null || person == null || game == null || !game.CanPlayerAct) return;
        closeUp = false; // still looking closely at a clue: stop that and go

        Collider body = person.GetComponent<Collider>();
        Vector3 point = body != null ? body.bounds.center : person.transform.position + Vector3.up;
        Vector3 flat = person.transform.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude <= AlreadyNearSparkle && WalkPaths.CanSee(Feet, point))
        {
            walking = false;
            WalkMarker.Hide();
            UseThing(game, person, point); // next to them already
            return;
        }
        StartWalk(person.transform.position, StopNearPerson, person, point, true);
    }

    // The walk is over: talk to the person / inspect the thing that was tapped (if it was a person or thing)
    void EndWalk()
    {
        walking = false;
        WalkMarker.Hide();
        Interactable thing = walkFor;
        walkFor = null;
        if (lookAtSparkleWhenDone)
        {
            lookAtSparkleWhenDone = false;
            StartCloseUp(sparklePoint, false); // there (or as near as the floor goes): look at the sparkles
            return;
        }
        if (thing == null || GameManager.Instance == null) return;

        // A person: talk to them when near enough (they don't have to be exactly in the middle of the screen)
        Vector3 toThing = walkForPoint - playerCamera.transform.position;
        if (thing is SuspectNPC person)
        {
            Vector3 flat = person.transform.position - transform.position;
            flat.y = 0f;
            if (flat.magnitude <= interactDistance) UseThing(GameManager.Instance, person, walkForPoint);
            return;
        }

        // A clue on a person: they stand right in front of us, so inspect it if it is within reach
        if (thing.GetComponentInParent<SuspectNPC>() != null)
        {
            if (toThing.magnitude <= interactDistance) UseThing(GameManager.Instance, thing, walkForPoint);
            else StartCloseUp(walkForPoint, false);
            return;
        }

        // A thing: only if nothing is in the way and it is within reach
        if (Physics.Raycast(playerCamera.transform.position, toThing.normalized, out RaycastHit hit, interactDistance, ~0, QueryTriggerInteraction.Ignore)
            && hit.collider.GetComponentInParent<Interactable>() == thing)
            UseThing(GameManager.Instance, thing, hit.collider.bounds.center);
        else StartCloseUp(walkForPoint, false); // at least turn to look at it
    }

    // Talk to a person / inspect a thing, then turn to it (and zoom in on a new clue)
    void UseThing(GameManager game, Interactable thing, Vector3 point)
    {
        int cluesBefore = game.CluesFound;
        thing.Interact();
        if (game.CluesFound > cluesBefore) StartCloseUp(point); // a new clue: take a closer look! (GameManager buzzes)
        else if (thing is SuspectNPC) StartCloseUp(point, false); // face the person who is talking
    }

    // "Continue my case": stand where the player stood last time
    public void PlaceAt(Vector3 position, float yaw)
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        controller.enabled = false; // a CharacterController must be off to be moved straight to a spot
        transform.position = position;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        controller.enabled = true;
    }

    // ==================== Zoom (phones: the magnifier button) ====================
    // The view zooms in, so small clues (a stain, a crumb) are easy to see and tap on a small screen.
    public bool Zoomed { get; set; }
    const float ZoomFov = 28f;          // field of view while zoomed in (normal is about 60)
    const float ZoomSpeed = 120f;       // degrees of field of view per second
    float RestingFov => Zoomed ? ZoomFov : normalFov;

    void UpdateZoom()
    {
        playerCamera.fieldOfView = Mathf.MoveTowards(playerCamera.fieldOfView, RestingFov, ZoomSpeed * Time.deltaTime);
    }

    // Start the close-up: remember where we are looking now, and work out how to look at the clue.
    // zoom = false only turns to look at the point (used to face a person who is talking).
    bool closeUpZooms = true;
    void StartCloseUp(Vector3 point, bool zoom = true)
    {
        closeUpZooms = zoom;
        Vector3 toClue = point - playerCamera.transform.position;
        if (toClue.sqrMagnitude < 0.0001f) return;
        fromYaw = transform.eulerAngles.y;
        fromPitch = pitch;
        toYaw = Mathf.Atan2(toClue.x, toClue.z) * Mathf.Rad2Deg;
        float flat = new Vector2(toClue.x, toClue.z).magnitude;
        toPitch = Mathf.Clamp(-Mathf.Atan2(toClue.y, flat) * Mathf.Rad2Deg, -MaxLookAngle, MaxLookAngle);
        closeUpStart = Time.time;
        closeUp = true;
    }

    // Turn to the clue and zoom in, hold, then zoom back out (the player keeps looking at the clue)
    void UpdateCloseUp()
    {
        float t = Time.time - closeUpStart;
        float turn = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / CloseUpTurnSeconds));
        transform.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(fromYaw, toYaw, turn), 0f);
        pitch = Mathf.Lerp(fromPitch, toPitch, turn);
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Only turning (to face a person): done as soon as the turn is finished
        if (!closeUpZooms)
        {
            if (t >= CloseUpTurnSeconds) closeUp = false;
            return;
        }

        float zoomIn = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / CloseUpTurnSeconds));
        float zoomOut = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - CloseUpTurnSeconds - CloseUpHoldSeconds) / CloseUpBackSeconds));
        float closest = Mathf.Min(CloseUpZoomFov, RestingFov * 0.75f); // already zoomed in: lean in a little more
        playerCamera.fieldOfView = Mathf.Lerp(RestingFov, closest, zoomIn * (1f - zoomOut));

        if (t >= CloseUpTurnSeconds + CloseUpHoldSeconds + CloseUpBackSeconds)
        {
            playerCamera.fieldOfView = RestingFov;
            closeUp = false;
        }
    }

    // Turn the body left/right and the camera up/down using the mouse
    void LookAround()
    {
        float mouseX, mouseY;
        if (TouchInput.Active && TouchControls.Instance != null)
        {
            // Phone: dragging a finger turns (already in degrees)
            // (zoomed in, it turns slower, so the view doesn't jump about)
            float zoomSlow = playerCamera.fieldOfView / normalFov;
            mouseX = TouchControls.Instance.Look.x * zoomSlow;
            mouseY = TouchControls.Instance.Look.y * zoomSlow;
        }
        else
        {
            mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        }

        transform.Rotate(0f, mouseX, 0f); // turn the whole body sideways

        pitch = Mathf.Clamp(pitch - mouseY, -MaxLookAngle, MaxLookAngle);
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f); // tilt only the camera
    }

    // Walk with WASD / arrow keys, relative to where the player is facing
    void Move()
    {
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        if (TouchInput.Active && TouchControls.Instance != null)
        {
            Vector2 stick = TouchControls.Instance.Move; // phone: the joystick under the left thumb
            input += new Vector3(stick.x, 0f, stick.y);
        }

        Vector3 move;
        if (input.sqrMagnitude > 0.01f && walking) { walking = false; walkFor = null; lookAtSparkleWhenDone = false; WalkMarker.Hide(); } // the player takes over
        if (walking) move = WalkStep() * moveSpeed; // phone: walking by themselves to a tapped spot
        else move = transform.TransformDirection(Vector3.ClampMagnitude(input, 1f)) * moveSpeed;

        // Simple gravity: keep a small downward push while grounded, fall otherwise
        verticalVelocity = controller.isGrounded ? -1f : verticalVelocity + Gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }

    // If the player clicked on a person who is out of reach, tell them to walk closer.
    // (Clues get no message, otherwise clicking around from far away would give them away.)
    void ShowTooFarMessageIfNeeded()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, TooFarCheckDistance, ~0, QueryTriggerInteraction.Ignore)) return;

        // Clues worn by a suspect are part of them, so this also finds the person behind such a clue
        SuspectNPC suspect = hit.collider.GetComponentInParent<SuspectNPC>();
        if (suspect != null)
        {
            UIManager.Instance.ShowMessage(suspect.suspectName + " is too far away. Walk closer to talk to " + suspect.suspectName + "!");
        }
    }

    // Shoot an invisible ray from the centre of the screen to see what we are looking at
    void FindTarget()
    {
        CurrentTarget = null;
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            // The collider may be on a child (e.g. one footprint), so search upward for the script
            CurrentTarget = hit.collider.GetComponentInParent<Interactable>();
            targetPoint = hit.collider.bounds.center; // the middle of what we are looking at
        }
    }
}
