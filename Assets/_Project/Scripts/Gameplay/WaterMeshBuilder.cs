

using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WaterMeshBuilder : MonoBehaviour
{
    [Header("Grid")]
    [Tooltip("World size of the water plane in metres.")]
    public Vector2 planeSize = new Vector2(72f, 120f);
    [Tooltip("Vertex spacing in metres. 1 m reads as gentle stylised waves.")]
    public float gridStep = 1f;

    [Header("Follow")]
    [Tooltip("The player boat transform the water keeps under.")]
    public Transform followTarget;
    [Tooltip("How much of the plane sits ahead of the boat vs behind. 0.5 = centred.")]
    [Range(0f, 1f)] public float forwardBias = 0.62f;

    [Header("Material")]
    public Material waterMaterial;

    private Mesh _mesh;

    private void Start()
    {
        BuildGrid();
        if (waterMaterial != null)
            GetComponent<MeshRenderer>().material = waterMaterial;
        else
            Debug.LogWarning("[WaterMeshBuilder] No water material assigned — assign a material using OceanJumper/StylizedWater.", this);
    }

    private void LateUpdate()
    {
        if (followTarget == null) return;

        // Centre the plane on the boat, biased forward along its heading.
        Vector3 centre = followTarget.position;
        Vector3 fwd = followTarget.forward;
        fwd.y = 0f;
        fwd.Normalize();
        centre += fwd * planeSize.y * (forwardBias - 0.5f);
        centre.y = 0f;

        // Snap to whole grid steps so distant vertex interpolation doesn't swim.
        centre.x = Mathf.Round(centre.x / gridStep) * gridStep;
        centre.z = Mathf.Round(centre.z / gridStep) * gridStep;
        transform.position = centre;
    }

    private void BuildGrid()
    {
        int cols = Mathf.RoundToInt(planeSize.x / gridStep);
        int rows = Mathf.RoundToInt(planeSize.y / gridStep);

        Vector3[] verts = new Vector3[(cols + 1) * (rows + 1)];
        Vector2[] uvs = new Vector2[verts.Length];
        int[] tris = new int[cols * rows * 6];

        float ox = -planeSize.x * 0.5f;
        float oz = -planeSize.y * 0.5f;

        for (int r = 0; r <= rows; r++)
        for (int c = 0; c <= cols; c++)
        {
            int i = r * (cols + 1) + c;
            verts[i] = new Vector3(ox + c * gridStep, 0f, oz + r * gridStep);
            uvs[i] = new Vector2((float)c / cols, (float)r / rows);
        }

        int t = 0;
        for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
        {
            int i = r * (cols + 1) + c;
            tris[t++] = i;
            tris[t++] = i + cols + 1;
            tris[t++] = i + 1;
            tris[t++] = i + 1;
            tris[t++] = i + cols + 1;
            tris[t++] = i + cols + 2;
        }

        _mesh = new Mesh
        {
            name = "OceanWater",
            vertices = verts,
            uv = uvs,
            triangles = tris
        };

        // Smooth normals computed once — the shader displaces height but
        // supplies its own analytic normals, so the mesh stays rounded.
        _mesh.RecalculateNormals();
        _mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = _mesh;
    }
}
