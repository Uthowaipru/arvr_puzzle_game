using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    public enum Mode { ThirdPerson, TopDown }

    public Transform target;
    public Mode mode = Mode.ThirdPerson;

    [Header("Third Person")]
    public float distance = 5f;
    public float height = 1.5f;                       // look-at point above the player's feet
    public float mouseSensitivity = 0.1f;
    public float stickSensitivity = 120f;
    public Vector2 pitchLimits = new Vector2(-20f, 70f);

    [Header("Top Down")]
    public Vector3 topDownOffset = new Vector3(0f, 10f, -6f);
    public float topDownPitch = 60f;

    [Header("Smoothing")]
    public float positionSmoothTime = 0.12f;
    public float rotationSharpness = 12f;             // higher = snappier

    [Header("Obstacles")]
    public LayerMask obstacleMask = ~0;               // set to walls/environment, NOT the Player layer
    public float collisionRadius = 0.3f;
    public float minDistance = 0.5f;                  // closest the camera may get to the player

    private InputAction mouseLook, stickLook, toggle;
    private Vector3 velocity;
    private float yaw, pitch = 20f;

    private void Awake()
    {
        mouseLook = new InputAction(binding: "<Mouse>/delta");
        stickLook = new InputAction(binding: "<Gamepad>/rightStick");
        toggle = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/c");
        toggle.AddBinding("<Gamepad>/buttonNorth");
        yaw = transform.eulerAngles.y;
    }

    private void OnEnable()
    {
        mouseLook.Enable(); stickLook.Enable(); toggle.Enable();
        ApplyCursor();
    }

    private void OnDisable()
    {
        mouseLook.Disable(); stickLook.Disable(); toggle.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        if (toggle.WasPressedThisFrame())
        {
            mode = mode == Mode.ThirdPerson ? Mode.TopDown : Mode.ThirdPerson;
            ApplyCursor();
        }

        Quaternion wantedRotation;
        Vector3 wantedPosition;

        if (mode == Mode.ThirdPerson)
        {
            Vector2 look = stickLook.ReadValue<Vector2>() * stickSensitivity * Time.deltaTime;
            if (Cursor.lockState == CursorLockMode.Locked)
                look += mouseLook.ReadValue<Vector2>() * mouseSensitivity;

            yaw += look.x;
            pitch = Mathf.Clamp(pitch - look.y, pitchLimits.x, pitchLimits.y);

            wantedRotation = Quaternion.Euler(pitch, yaw, 0f);
            wantedPosition = target.position + Vector3.up * height - wantedRotation * Vector3.forward * distance;
        }
        else
        {
            wantedRotation = Quaternion.Euler(topDownPitch, 0f, 0f);
            wantedPosition = target.position + topDownOffset;
        }

        // Smoothing also gives a nice blend when you toggle modes
        Vector3 smoothed = Vector3.SmoothDamp(transform.position, wantedPosition, ref velocity, positionSmoothTime);
        transform.position = AvoidObstacles(target.position + Vector3.up * height, smoothed);
        transform.rotation = Quaternion.Slerp(transform.rotation, wantedRotation, 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime));
    }

    // If something is between the player and the camera, move the camera in front of it
    private Vector3 AvoidObstacles(Vector3 pivot, Vector3 cameraPosition)
    {
        Vector3 toCamera = cameraPosition - pivot;
        float distance = toCamera.magnitude;
        if (distance < 0.01f) return cameraPosition;

        Vector3 direction = toCamera / distance;
        if (Physics.SphereCast(pivot, collisionRadius, direction, out RaycastHit hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
            return pivot + direction * Mathf.Max(hit.distance, minDistance);

        return cameraPosition;
    }

    private void ApplyCursor()
    {
        Cursor.lockState = mode == Mode.ThirdPerson ? CursorLockMode.Locked : CursorLockMode.None;
    }
}