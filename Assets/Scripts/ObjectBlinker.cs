using System.Collections;
using UnityEngine;


public class ObjectBlinker : MonoBehaviour
{
    public GameObject target;       
    public float visibleTime = 3f;  
    public float hiddenTime = 2f;   

    private void OnEnable()
    {
        StartCoroutine(Blink());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (target != null) target.SetActive(true); 
    }

    private IEnumerator Blink()
    {
        while (true)
        {
            target.SetActive(true);
            yield return new WaitForSeconds(visibleTime);

            target.SetActive(false);
            yield return new WaitForSeconds(hiddenTime);
        }
    }
}