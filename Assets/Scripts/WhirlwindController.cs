
using System.Collections.Generic;
using UnityEngine;

public class WhirlwindController : MonoBehaviour
{
    [Header("Droplet Settings")]
    public GameObject dropletPrefab;
    public Transform emitter;

    public float spawnRate = 0.05f;
    public float dropletLifetime = 5f;
    public float startSpeed = 5f;
    public float coneAngle = 20f;

    [Header("Whirlwind Forces")]
    public float liftForce = 12f;
    public float windForce = 1f;
    public float windGrowth = 1.5f;
    public float inwardForce = 10f;

    private class DropletData
    {
        public Rigidbody rb;
        public float lifetime;
    }

    private List<DropletData> droplets =
        new List<DropletData>();

    private float spawnTimer;

    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnRate)
        {
            spawnTimer = 0f;
            SpawnDroplet();
        }
    }

        void SpawnDroplet()
        {
            if (dropletPrefab == null || emitter == null)
                return;

            // NEW SPAWNING CODE
            Vector2 randomCircle = Random.insideUnitCircle * 3f;

            Vector3 spawnPosition = emitter.position +
                new Vector3(randomCircle.x, 0f, randomCircle.y);

            GameObject droplet = Instantiate(
                dropletPrefab,
                spawnPosition,
                Quaternion.identity
            );
        
        Rigidbody rb = droplet.GetComponent<Rigidbody>();

        if (rb == null)
        {
            Destroy(droplet);
            Debug.LogError("Droplet prefab needs a Rigidbody!");
            return;
        }

        // Random direction inside an upward cone
        float angle = Random.Range(0f, coneAngle);
        float rotation = Random.Range(0f, 360f);

        Vector3 direction = new Vector3(
            Mathf.Sin(angle * Mathf.Deg2Rad) *
                Mathf.Cos(rotation * Mathf.Deg2Rad),

            Mathf.Cos(angle * Mathf.Deg2Rad),

            Mathf.Sin(angle * Mathf.Deg2Rad) *
                Mathf.Sin(rotation * Mathf.Deg2Rad)
        );

        // Initial velocity
        rb.linearVelocity = direction * startSpeed;

        DropletData data = new DropletData();
        data.rb = rb;
        data.lifetime = dropletLifetime;

        droplets.Add(data);
    }

    void FixedUpdate()
    {
        Vector3 axis = transform.position;

        for (int i = droplets.Count - 1; i >= 0; i--)
        {
            DropletData droplet = droplets[i];

            if (droplet.rb == null)
            {
                droplets.RemoveAt(i);
                continue;
            }

            // Reduce lifetime
            droplet.lifetime -= Time.fixedDeltaTime;

            if (droplet.lifetime <= 0f)
            {
                Destroy(droplet.rb.gameObject);
                droplets.RemoveAt(i);
                continue;
            }

            Vector3 position = droplet.rb.position;

            // Distance from the whirlwind axis
            Vector3 offset = position - axis;

            Vector3 horizontalOffset = new Vector3(
                offset.x,
                0f,
                offset.z
            );

            float r = horizontalOffset.magnitude;

            // Avoid division by zero
            if (r < 0.01f)
                continue;

            // Height above the water
            float h = Mathf.Max(0f, offset.y);

            // 1. Lift force
            droplet.rb.AddForce(
                Vector3.up * liftForce
            );

            // 2. Wind around the vertical axis
            Vector3 windDirection = new Vector3(
                -horizontalOffset.z,
                0f,
                horizontalOffset.x
            ) / r;

            float currentWindForce =
                windForce + windGrowth * h;

            droplet.rb.AddForce(
                windDirection * currentWindForce
            );

            // 3. Inward force towards the axis
            Vector3 inwardDirection =
                -horizontalOffset / r;

            droplet.rb.AddForce(
                inwardDirection * inwardForce
            );
        }
    }
}
