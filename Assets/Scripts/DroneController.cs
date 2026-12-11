
using UnityEngine;

public class DroneController : MonoBehaviour
{
    public float thrustPower = 20f;
    public float tiltSpeed = 60f;

    Rigidbody rb;
    float baseThrust;
    float defaultBaseThrust;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Only compensate for the drone's own weight
        defaultBaseThrust = rb.mass * Physics.gravity.magnitude;
        baseThrust = defaultBaseThrust;
    }

    void FixedUpdate()
    {
        // Base thrust controls
        if (Input.GetKey(KeyCode.Q))
            baseThrust += 0.2f;

        if (Input.GetKey(KeyCode.E))
            baseThrust -= 0.2f;

        if (Input.GetKey(KeyCode.R))
            baseThrust = defaultBaseThrust;

        // Thrust input
        float manualInput = Input.GetKey(KeyCode.W) ? 1f :
                            Input.GetKey(KeyCode.S) ? -1f : 0f;

        float thrust = 0f;

        if (manualInput != 0f)
        {
            thrust = manualInput * thrustPower;
        }
        else
        {
            // Automatic height stabilization
            float cosAngle = Vector3.Dot(transform.up, Vector3.up);
            cosAngle = Mathf.Clamp(cosAngle, 0.1f, 1f);

            thrust = baseThrust / cosAngle;
        }

        rb.AddForce(transform.up * thrust, ForceMode.Force);

        // Tilt controls
        float pitch = Input.GetKey(KeyCode.UpArrow) ? 1f :
                      Input.GetKey(KeyCode.DownArrow) ? -1f : 0f;

        float roll = Input.GetKey(KeyCode.RightArrow) ? 1f :
                     Input.GetKey(KeyCode.LeftArrow) ? -1f : 0f;

        Vector3 rot = new Vector3(pitch, 0f, -roll)
                      * tiltSpeed * Time.fixedDeltaTime;

        rb.MoveRotation(rb.rotation * Quaternion.Euler(rot));
    }
}
