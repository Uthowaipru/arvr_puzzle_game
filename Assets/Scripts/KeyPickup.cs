using UnityEngine;


public class KeyPickup : MonoBehaviour
{
    public Vector3 carryOffset = new Vector3(0f, 1.2f, 0f); 

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance.CollectKey();


        transform.SetParent(other.transform);
        transform.localPosition = carryOffset;


        GetComponent<Collider>().enabled = false;
        KeyFloat floatScript = GetComponent<KeyFloat>();
        if (floatScript != null) floatScript.enabled = false;
    }
}