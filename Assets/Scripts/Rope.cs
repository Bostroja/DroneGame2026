
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Rope : MonoBehaviour
{
    public GameOverManager gameOverManager;
    public Transform drone;
    public Transform[] points;

    public Vector3 droneAttachmentOffset;

    [Header("Spring Settings")]
    public float springK = 50f;
    public float restLength = 0.5f;
    public float damping = 2f;
    public float breakForce = 500f;

    [HideInInspector]
    public float currentMaxForce;

    private Rigidbody[] bodies;
    private Rigidbody droneBody;
    private LineRenderer lr;

    private bool ropeBroken = false;
    private int breakIndex = -1;

    void Start()
    {
        if (drone == null || points == null || points.Length < 2)
        {
            Debug.LogError("Assign a drone and at least two rope points.");
            enabled = false;
            return;
        }

        lr = GetComponent<LineRenderer>();
        droneBody = drone.GetComponent<Rigidbody>();

        lr.positionCount = points.Length;

        bodies = new Rigidbody[points.Length];

        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] == null)
            {
                Debug.LogError("A rope point is missing.");
                enabled = false;
                return;
            }

            bodies[i] = points[i].GetComponent<Rigidbody>();

            if (bodies[i] == null && i != 0)
            {
                Debug.LogError("Every moving rope point needs a Rigidbody.");
                enabled = false;
                return;
            }

            if (bodies[i] != null)
            {
                bodies[i].linearDamping = 1f;
                bodies[i].angularDamping = 1f;
            }

            // Ignore collisions with the drone
            Collider sphereCollider = points[i].GetComponent<Collider>();

            if (sphereCollider != null)
            {
                Collider[] droneColliders =
                    drone.GetComponentsInChildren<Collider>();

                foreach (Collider droneCollider in droneColliders)
                {
                    Physics.IgnoreCollision(
                        sphereCollider, droneCollider);
                }
            }
        }

        // The top vertex is fixed
        bodies[0].isKinematic = true;

        // Attach top vertex to drone
        points[0].position =
            drone.position +
            drone.rotation * droneAttachmentOffset;
    }

    void FixedUpdate()
    {
        if (ropeBroken)
            return;

        // Keep the first vertex attached to the drone
        points[0].position =
            drone.position +
            drone.rotation * droneAttachmentOffset;

        ApplySpringForces();
    }

    void LateUpdate()
    {
        UpdateLineRenderer();
    }

    void ApplySpringForces()
    {
        currentMaxForce = 0f;

        // Calculate forces between adjacent vertices
        for (int i = 0; i < points.Length - 1; i++)
        {
            Rigidbody rb1 = bodies[i];
            Rigidbody rb2 = bodies[i + 1];

            Vector3 direction =
                points[i + 1].position - points[i].position;

            float distance = direction.magnitude;

            if (distance < 0.0001f)
                continue;

            direction.Normalize();

            // Hooke's law: F = -k * x
            float extension = distance - restLength;

            Vector3 springForce =
                springK * extension * direction;

            // Damping based on relative velocity
            Vector3 relativeVelocity =
                rb2.linearVelocity - rb1.linearVelocity;

            float velocityAlongSpring =
                Vector3.Dot(relativeVelocity, direction);

            Vector3 dampingForce =
                damping * velocityAlongSpring * direction;

            Vector3 totalForce =
                springForce + dampingForce;

            float forceMagnitude = totalForce.magnitude;

            currentMaxForce =
                Mathf.Max(currentMaxForce, forceMagnitude);

            // Check whether the rope breaks
            if (forceMagnitude > breakForce)
            {
                if (gameOverManager != null)
                    gameOverManager.TriggerGameOver(false);

                BreakRope(i);
                return;
            }

            // Apply equal and opposite forces
            // The top vertex is fixed and receives no spring force
            if (!rb1.isKinematic)
                rb1.AddForce(totalForce);

            if (!rb2.isKinematic)
                rb2.AddForce(-totalForce);

            // Transfer reaction force to the drone
            if (i == 0 && droneBody != null)
            {
                droneBody.AddForceAtPosition(
                    totalForce,
                    points[0].position
                );
            }
        }
    }

    void UpdateLineRenderer()
    {
        if (ropeBroken)
            lr.positionCount = breakIndex + 1;
        else
            lr.positionCount = points.Length;

        for (int i = 0; i < lr.positionCount; i++)
        {
            lr.SetPosition(i, points[i].position);
        }
    }

    void BreakRope(int index)
    {
        ropeBroken = true;
        breakIndex = index;

        // Release all rope vertices
        for (int i = 0; i < bodies.Length; i++)
        {
            if (bodies[i] != null)
                bodies[i].isKinematic = false;
        }
    }
}
