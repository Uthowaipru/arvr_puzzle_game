using UnityEngine;


public class ObjectMover : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Transform goingTo;

    private void Awake()
    {

        if (pointA.IsChildOf(transform)) pointA.SetParent(null);
        if (pointB.IsChildOf(transform)) pointB.SetParent(null);

        goingTo = pointB;
    }

    private void Update()
    {

        transform.position = Vector3.MoveTowards(transform.position, goingTo.position, speed * Time.deltaTime);


        if (transform.position == goingTo.position)
        {
            if (goingTo == pointA) goingTo = pointB;
            else goingTo = pointA;
        }
    }

    // Draws the points in the Scene view so you can see them
    private void OnDrawGizmos()
    {
        if (pointA == null || pointB == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(pointA.position, pointB.position);

        Gizmos.color = Color.green;   // green = Point A
        Gizmos.DrawSphere(pointA.position, 0.3f);

        Gizmos.color = Color.red;     // red = Point B
        Gizmos.DrawSphere(pointB.position, 0.3f);
    }
}