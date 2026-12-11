using UnityEngine;

public class PropellerSpin : MonoBehaviour
{
    public float spinSpeed = 800f;

    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }
}