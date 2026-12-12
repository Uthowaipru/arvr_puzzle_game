using UnityEngine;
using UnityEngine.SceneManagement;


public class Obstacle : MonoBehaviour
{
    // For a solid obstacle
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Restart();
        }
    }

    // For an obstacle with "Is Trigger" ticked
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Restart();
        }
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
