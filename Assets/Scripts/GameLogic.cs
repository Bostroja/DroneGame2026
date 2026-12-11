
using UnityEngine;

public class gameLogic : MonoBehaviour
{
    public GameOverManager gameOverManager;

    private bool crashed = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (crashed)
            return;

        // Check if Player touches Terrain or Wall
        if ((CompareTag("Player") &&
             collision.gameObject.CompareTag("Terrain")) ||
            collision.gameObject.CompareTag("Wall") ||
            collision.gameObject.CompareTag("Terrain"))
        {
            crashed = true;

            // Stop drone controls
            DroneController controller = GetComponent<DroneController>();

            if (controller != null)
                controller.enabled = false;

            // Stop drone physics
            Rigidbody rb = GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }

            // Trigger Game Over
            if (gameOverManager != null)
            {
                gameOverManager.TriggerGameOver(true);
            }
            else
            {
                Debug.LogError("GameOverManager is not assigned!");
            }

            enabled = false;
        }
    }
}
