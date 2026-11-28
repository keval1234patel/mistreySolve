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
    }

    // Update runs every frame
    void Update()
    {
        GameManager game = GameManager.Instance;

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

        LookAround();
        Move();
        FindTarget();

        // E key or left mouse click interacts with the target
        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            if (CurrentTarget != null) CurrentTarget.Interact();
            else ShowTooFarMessageIfNeeded(); // maybe they clicked on someone far away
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
        }
    }
}
