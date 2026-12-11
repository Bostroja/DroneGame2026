using UnityEngine;

public class Magnet : MonoBehaviour
{
    public float magnetRange = 2f;
    public KeyCode toggleKey = KeyCode.M;
    public bool magnetActive = true;
    bool magnetOn = true;
    FixedJoint joint;

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {   
            magnetActive = !magnetActive;
            magnetOn = !magnetOn;

            if (!magnetOn)
                Release();
        }

        if (magnetOn && joint == null)
            TryAttach();
    }

    void TryAttach()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, magnetRange);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Weight"))
            {
                Rigidbody rb = hit.GetComponent<Rigidbody>();
                if (rb == null) return;

                joint = gameObject.AddComponent<FixedJoint>();
                joint.connectedBody = rb;
                joint.breakForce = Mathf.Infinity;
                joint.breakTorque = Mathf.Infinity;
                return;
            }
        }
    }

    void Release()
    {
        if (joint != null)
            Destroy(joint);
    }
}