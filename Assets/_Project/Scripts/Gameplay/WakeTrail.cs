

using UnityEngine;

public class WakeTrail : MonoBehaviour
{
    [Header("Trail")]
    [Tooltip("Material using OceanJumper/WakeTrail, with WakeTrail.png assigned.")]
    public Material trailMaterial;
    [Tooltip("Width of the trail at its far end (metres).")]
    public float width = 8f;
    [Tooltip("How far the trail reaches behind the stern (metres).")]
    public float length = 13f;
    [Tooltip("Distance from the boat centre to where the trail starts (tuck it under the stern).")]
    public float sternGap = 1.2f;
    public float waterLevel = 0.07f;

    [Header("Behaviour")]
    [Tooltip("0 = no wake, 1 = full wake. Set automatically from PlayerBoatMotor when one is found on this boat.")]
    [Range(0f, 1f)] public float throttle = 1f;
    [Tooltip("TESTING: show the full wake even when the boat is standing still. Turn OFF for the real game.")]
    public bool alwaysShow = false;
    [Range(0f, 1f)] public float maxOpacity = 0.9f;
    [Tooltip("How fast the foam churn flows backward through the trail at full speed. (The V shape itself never scrolls — it is welded to the boat.)")]
    public float flowSpeed = 0.22f;
    [Tooltip("Rotate the wake texture on the quad, in quarter turns (1 = 90°). Correct for the current texture is 0 — the V's point belongs at the stern.")]
    [Range(0, 3)] public int textureQuarterTurns = 0;

    [Header("Alive motion")]
    [Tooltip("How much the trail sways side to side (metres at the far end).")]
    public float swayAmount = 0.45f;
    [Tooltip("How fast the sway travels along the trail.")]
    public float swaySpeed = 2.6f;

    private PlayerBoatMotor _motor;
    private Material _mat;
    private Mesh _mesh;
    private Vector3[] _verts;
    private float _foamScroll;

    private const int Segments = 14;

    private void Awake()
    {
        _motor = GetComponentInParent<PlayerBoatMotor>();
        BuildTrail();
    }

    private void BuildTrail()
    {
        if (trailMaterial == null) return;

        // Own material instance, so this boat's wake never touches another's.
        _mat = new Material(trailMaterial);

        int count = (Segments + 1) * 2;
        _verts = new Vector3[count];
        var uvs = new Vector2[count];
        var uvsFade = new Vector2[count];

        for (int i = 0; i <= Segments; i++)
        {
            float t = (float)i / Segments;         // 0 at stern, 1 at far end
            float v = 1f - t;                      // uv.y: 1 at stern, 0 at far
            int a = i * 2, b = i * 2 + 1;
            uvs[a] = RotateUv(new Vector2(0f, v));
            uvs[b] = RotateUv(new Vector2(1f, v));
            uvsFade[a] = new Vector2(0f, v);
            uvsFade[b] = new Vector2(1f, v);
        }

        var tris = new int[Segments * 6];
        for (int i = 0; i < Segments; i++)
        {
            int a = i * 2, b = i * 2 + 1, c = i * 2 + 2, d = i * 2 + 3;
            int t6 = i * 6;
            tris[t6 + 0] = a; tris[t6 + 1] = c; tris[t6 + 2] = b;
            tris[t6 + 3] = b; tris[t6 + 4] = c; tris[t6 + 5] = d;
        }

        _mesh = new Mesh { name = "WakeTrail" };
        _mesh.vertices = _verts;
        _mesh.uv = uvs;
        _mesh.uv2 = uvsFade;
        _mesh.triangles = tris;
        _mesh.MarkDynamic();
        UpdateVerts(0f);


        _mesh.bounds = new Bounds(
            new Vector3(0f, waterLevel, -(sternGap + length * 0.5f)),
            new Vector3(width + 2f, 1f, length + 2f));

        var obj = new GameObject("WakeTrailMesh");
        obj.transform.SetParent(transform, false);
        var mf = obj.AddComponent<MeshFilter>();
        var mr = obj.AddComponent<MeshRenderer>();
        mf.mesh = _mesh;
        mr.material = _mat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }



    private void UpdateVerts(float time)
    {
        for (int i = 0; i <= Segments; i++)
        {
            float t = (float)i / Segments;
            float z = -(sternGap + length * t);
            float halfW = width * 0.5f * (0.55f + 0.45f * t);
            float sway = (Mathf.Sin(t * 5f - time * swaySpeed) * 0.7f
                        + Mathf.Sin(t * 9f - time * swaySpeed * 1.6f) * 0.3f)
                        * swayAmount * t;
            int a = i * 2, b = i * 2 + 1;
            _verts[a] = new Vector3(sway - halfW, waterLevel, z);
            _verts[b] = new Vector3(sway + halfW, waterLevel, z);
        }
        _mesh.vertices = _verts;
    }


    private Vector2 RotateUv(Vector2 uv)
    {
        for (int i = 0; i < textureQuarterTurns; i++)
            uv = new Vector2(1f - uv.y, uv.x);
        return uv;
    }

    private void LateUpdate()
    {
        if (_mat == null) return;

        if (alwaysShow) throttle = 1f;
        else if (_motor != null) throttle = _motor.Speed01;

        UpdateVerts(Time.time);


        _foamScroll -= flowSpeed * 1.6f * throttle * Time.deltaTime;
        _mat.SetFloat("_FoamScroll", _foamScroll);
        _mat.SetFloat("_Opacity", maxOpacity * throttle);
    }
}
