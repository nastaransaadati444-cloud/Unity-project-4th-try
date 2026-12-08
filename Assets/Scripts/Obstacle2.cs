using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Obstacle2 : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player touched obstacle, GAME OVER.");

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
