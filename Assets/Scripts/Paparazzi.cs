
using UnityEngine;

public class Paparazzi : MonoBehaviour
{
    public Transform player;

    public Camera cam1;   // Normal paparazzi view
    public Camera cam2;   // Close paparazzi view
    public Camera cam3;   // Overhead view

    int currentCam = 0;

    void Start()
    {
        SwitchCam(0);
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        if (currentCam == 0)
        {
            cam1.transform.position =
                player.position + new Vector3(0, 3, -10);

            cam1.transform.LookAt(player);
        }

        else if (currentCam == 1)
        {
            cam2.transform.position =
                player.position + new Vector3(0, 3, 5);

            cam2.transform.LookAt(player);
        }

        else if (currentCam == 2)
        {
            cam3.transform.position =
                player.position + new Vector3(0, 15, 0);

            cam3.transform.LookAt(player);
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            currentCam++;

            if (currentCam > 2)
                currentCam = 0;

            SwitchCam(currentCam);
        }
    }

    void SwitchCam(int index)
    {
        cam1.gameObject.SetActive(index == 0);
        cam2.gameObject.SetActive(index == 1);
        cam3.gameObject.SetActive(index == 2);
    }
}
