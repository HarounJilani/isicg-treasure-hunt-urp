using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter))]
public class WaterMeshSubdivider : MonoBehaviour
{
    [Range(10, 200)]
    public int resolution = 100;

    private int lastResolution = -1;

    void OnEnable() => GenerateGrid();

    void Update()
    {
        if (resolution != lastResolution)
            GenerateGrid();
    }

    void GenerateGrid()
    {
        lastResolution = resolution;
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null) return;

        Mesh mesh = new Mesh { name = "SubdividedWaterPlane" };
        if (resolution > 250) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        int vertCount = (resolution + 1) * (resolution + 1);
        Vector3[] vertices = new Vector3[vertCount];
        Vector2[] uvs = new Vector2[vertCount];
        int[] triangles = new int[resolution * resolution * 6];

        // Le Plane standard d'Unity fait 10m x 10m (-5 à +5)
        float size = 10f;
        float halfSize = size * 0.5f;

        int v = 0, t = 0;
        for (int z = 0; z <= resolution; z++)
        {
            float fz = (float)z / resolution;
            for (int x = 0; x <= resolution; x++)
            {
                float fx = (float)x / resolution;
                vertices[v] = new Vector3(fx * size - halfSize, 0f, fz * size - halfSize);
                uvs[v] = new Vector2(fx, fz);

                if (x < resolution && z < resolution)
                {
                    triangles[t++] = v;
                    triangles[t++] = v + resolution + 1;
                    triangles[t++] = v + 1;

                    triangles[t++] = v + 1;
                    triangles[t++] = v + resolution + 1;
                    triangles[t++] = v + resolution + 2;
                }
                v++;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mf.sharedMesh = mesh;
    }
}