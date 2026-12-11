using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class Waves : MonoBehaviour
{
    public float amplitude = 0.5f;   // A
    public float frequency = 1f;     // f
    public float wavelength = 2f;    // λ
    public float phase = 0f;         // φ

    Mesh mesh;
    Vector3[] baseVertices;
    Vector3[] vertices;

    void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        baseVertices = mesh.vertices;
        vertices = new Vector3[baseVertices.Length];
    }

    void Update()
    {
        float t = Time.time;
        float k = 2f * Mathf.PI / wavelength;   // vågtal
        float w = 2f * Mathf.PI * frequency;    // vinkelhastighet

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 v = baseVertices[i];

            float x = v.x;
            float z = v.z;

            // 2D-våg: påverkan från både x och z
            float waveX = amplitude * Mathf.Sin(k * x - w * t + phase);
            float waveZ = amplitude * Mathf.Sin(k * z - w * t + phase);

            v.y = waveX + waveZ;
            vertices[i] = v;
        }

        mesh.vertices = vertices;
        mesh.RecalculateNormals();
    }
}