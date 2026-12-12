using UnityEngine;

// Makes this object spin and float up and down (good for keys and pickups).
// Put it on the key object.
public class KeyFloat : MonoBehaviour
{
    public float rotateSpeed = 90f;   // degrees per second
    public float floatHeight = 0.25f; // how far it moves up and down
    public float floatSpeed = 2f;     // how fast it bobs

    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // Spin around the up axis
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);

        // Move up and down in a smooth wave around the start position
        float offset = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = startPosition + new Vector3(0f, offset, 0f);
    }
}
