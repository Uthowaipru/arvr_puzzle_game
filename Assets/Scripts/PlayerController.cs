using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float acceleration = 30f;   // how fast you reach full speed
    public float deceleration = 40f;   // how fast you stop
    public float turnSpeed = 720f;     // degrees per second

    private Rigidbody rb;
    private Transform cam;
    private InputAction moveAction;
    private Vector2 input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate; // removes physics jitter

        moveAction = new InputAction(type: InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick");
    }

    private void Start() { cam = Camera.main.transform; }
    private void OnEnable() { moveAction.Enable(); }
    private void OnDisable() { moveAction.Disable(); }

    private void Update()
    {
        input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f); // no faster diagonals
    }

    private void FixedUpdate()
    {
        // Move relative to where the camera is looking (works for both camera modes)
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 direction = forward * input.y + right * input.x;

        // Accelerate while holding input, brake faster when released
        Vector3 velocity = rb.linearVelocity;
        Vector3 flat = new Vector3(velocity.x, 0f, velocity.z);
        float rate = direction.sqrMagnitude > 0.01f ? acceleration : deceleration;
        flat = Vector3.MoveTowards(flat, direction * speed, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(flat.x, velocity.y, flat.z);

        // Turn smoothly toward the movement direction
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion wanted = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, wanted, turnSpeed * Time.fixedDeltaTime));
        }
    }
}
