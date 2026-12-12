using UnityEngine;

public class ActivateTargetComponent : MonoBehaviour
{
    public Behaviour targetComponent;   
    public bool turnOffOnExit = false;


    public void Start()
    {
        targetComponent.enabled = false;
    }
    
    // For a solid object
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) targetComponent.enabled = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (turnOffOnExit && collision.gameObject.CompareTag("Player")) targetComponent.enabled = false;
    }

    // For an object with "Is Trigger" ticked
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) targetComponent.enabled = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (turnOffOnExit && other.CompareTag("Player")) targetComponent.enabled = false;
    }
}