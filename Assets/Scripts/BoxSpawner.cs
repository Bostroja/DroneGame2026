using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    public GameObject yellowBox;   // 10 kg
    public GameObject redBox;      // 25 kg
    public GameObject blackBox;    // 50 kg

    public int totalBoxes = 6;

    void Start()
    {
        SpawnBoxes();
    }

    void SpawnBoxes()
    {
        MeshRenderer mesh = GetComponent<MeshRenderer>();

        float width = mesh.bounds.size.x;
        float length = mesh.bounds.size.z;

        for (int i = 0; i < totalBoxes; i++)
        {
            // Choose random box type
            int type = Random.Range(0, 3);
            GameObject prefab;

            if (type == 0) prefab = yellowBox;
            else if (type == 1) prefab = redBox;
            else prefab = blackBox;

            // Random position on plane
            Vector3 pos = transform.position + new Vector3(
                Random.Range(-width / 2, width / 2),
                1f,
                Random.Range(-length / 2, length / 2)
            );

            // Spawn
            GameObject box = Instantiate(prefab, pos, Quaternion.identity);

            // Apply mass
            Rigidbody rb = box.GetComponent<Rigidbody>();
            if (rb != null)
            {
                if (prefab == yellowBox) rb.mass = 10f;
                else if (prefab == redBox) rb.mass = 25f;
                else rb.mass = 50f;
            }
        }
    }
}