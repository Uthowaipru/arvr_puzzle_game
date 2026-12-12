using UnityEngine;


public class TopDownCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 10f, -6f); // how far the camera sits from the player
    public float smoothTime = 0.25f;                   // higher = slower, lazier camera

    private Vector3 velocity;

    private void Start()
    {
        transform.rotation = Quaternion.Euler(60f, 0f, 0f); // fixed top-down angle
    }

    private void LateUpdate()
    {
        Vector3 wantedPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, wantedPosition, ref velocity, smoothTime);
    }
}