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

    // Start the close-up: remember where we are looking now, and work out how to look at the clue
    void StartCloseUp(Vector3 point)
    {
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

        float zoomIn = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / CloseUpTurnSeconds));
        float zoomOut = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - CloseUpTurnSeconds - CloseUpHoldSeconds) / CloseUpBackSeconds));
        playerCamera.fieldOfView = Mathf.Lerp(normalFov, CloseUpZoomFov, zoomIn * (1f - zoomOut));

        if (t >= CloseUpTurnSeconds + CloseUpHoldSeconds + CloseUpBackSeconds)
        {
            playerCamera.fieldOfView = normalFov;
            closeUp = false;
        }
    }

    // Turn the body left/right and the camera up/down using the mouse
    void LookAround()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(0f, mouseX, 0f); // turn the whole body sideways

        pitch = Mathf.Clamp(pitch - mouseY, -MaxLookAngle, MaxLookAngle);
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f); // tilt only the camera
    }

    // Walk with WASD / arrow keys, relative to where the player is facing
    void Move()
    {
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        Vector3 move = transform.TransformDirection(Vector3.ClampMagnitude(input, 1f)) * moveSpeed;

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
