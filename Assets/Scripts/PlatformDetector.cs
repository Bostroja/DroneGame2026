
using UnityEngine;

public class PlatformDetector : MonoBehaviour
{
    public GameOverManager gameOverManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Weight"))
        {
            gameOverManager.BoxEnteredPlatform();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Weight"))
        {
            gameOverManager.BoxLeftPlatform();
        }
    }
}
