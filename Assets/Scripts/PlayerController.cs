using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    public float speed = 5f;          
    public float acceleration = 40f;  

    private Rigidbody rb;
    private InputAction moveAction;
    private Vector2 input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation; // stop the player from tipping over

  
        moveAction = new InputAction(type: InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick");
    }

    private void OnEnable() { moveAction.Enable(); }
    private void OnDisable() { moveAction.Disable(); }

    private void Update()
    {
        input = moveAction.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {

        Vector3 direction = new Vector3(input.x, 0f, input.y);
        Vector3 targetVelocity = direction * speed;


        Vector3 current = rb.linearVelocity;
        Vector3 flat = new Vector3(current.x, 0f, current.z);
        flat = Vector3.MoveTowards(flat, targetVelocity, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(flat.x, current.y, flat.z);


        if (direction != Vector3.zero)
        {
            transform.forward = direction;
        }
    }
}