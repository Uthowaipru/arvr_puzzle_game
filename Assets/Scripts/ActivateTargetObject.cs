using UnityEngine;

public class ActivateTargetObject : MonoBehaviour
{
    public GameObject targetObejct;
    public bool turnOffOnExit = false;


    public void Start()
    {
        targetObejct.SetActive(false);
    }

    // For a solid object
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) targetObejct.SetActive(true);
    }

    private void OnCollisionExit(Collision collision)
    {
        if (turnOffOnExit && collision.gameObject.CompareTag("Player")) targetObejct.SetActive(false);
    }

    // For an object with "Is Trigger" ticked
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) targetObejct.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (turnOffOnExit && other.CompareTag("Player")) targetObejct.SetActive(false);
    }
}
