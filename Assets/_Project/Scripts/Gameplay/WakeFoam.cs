// WakeFoam — Day 2 (game layer, Scripts/Gameplay/)
// Foam wake trail: pools soft foam quads at the stern that grow and fade.
// One mesh, one draw call, zero per-frame allocation.
// Adapted from the Starter Kit version: instead of a hand-fed throttle,
// it reads PlayerBoatMotor.Speed01 from the boat it is attached to —
// so at Home (speed 0) there is no wake, and the wake grows by itself
// as the boat accelerates. Needs a material using OceanJumper/FoamQuad.
using UnityEngine;

public class WakeFoam : MonoBehaviour
{
    [Header("Emission")]
    [Tooltip("Where foam spawns, local to the boat (behind the stern = negative Z).")]
    public Vector3 sternOffset = new Vector3(0f, 0f, -2.1f);
    [Tooltip("Foam puffs per second at full emission.")]
    public float rate = 26f;
    [Tooltip("0 = engine off (no wake), 1 = full speed. Set automatically from PlayerBoatMotor when one is found on this boat.")]
    [Range(0f, 1f)] public float throttle = 1f;
    [Tooltip("TESTING: emit at full rate even when the boat is standing still (e.g. no movement set up yet). Turn OFF for the real game — the wake must follow speed.")]
    public bool alwaysEmit = false;

    [Header("Look")]
    public float startSize = 0.9f;
    public float endSize = 3.4f;
    public float lifetime = 1.5f;
    public float waterLevel = 0.06f;

    [Header("Pool")]
    public int poolSize = 72;
    [Tooltip("Material using OceanJumper/FoamQuad.")]
    public Material foamMaterial;

    private struct Puff
    {
        public Vector3 pos;
        public float age;
        public float life;
        public float rot;
        public bool alive;
    }

    private Puff[] _puffs;
    private Mesh _mesh;
    private Vector3[] _verts;
    private Color[] _colors;
    private float _spawnAcc;
    private GameObject _renderRoot;
    private PlayerBoatMotor _motor;

    private void Awake()
    {
        _motor = GetComponentInParent<PlayerBoatMotor>();

        _puffs = new Puff[poolSize];
        for (int i = 0; i < poolSize; i++)
            _puffs[i].rot = Random.Range(0f, Mathf.PI * 2f);

        BuildMesh();
    }

    private void LateUpdate()
    {
        // The boat's own speed drives the wake: still at Home, full at cruise.
        // The testing override wins over the motor, so the wake can be
        // checked on a boat that isn't moving yet.
        if (alwaysEmit) throttle = 1f;
        else if (_motor != null) throttle = _motor.Speed01;

        Emit();
        Step();
        WriteMesh();
    }

    private void OnDestroy()
    {
        if (_renderRoot != null) Destroy(_renderRoot);
        if (_mesh != null) Destroy(_mesh);
    }

    private void Emit()
    {
        if (foamMaterial == null || throttle <= 0.01f) return;
        _spawnAcc += rate * throttle * Time.deltaTime;
        while (_spawnAcc >= 1f)
        {
            _spawnAcc -= 1f;
            Spawn();
        }
    }

    private void Spawn()
    {
        for (int i = 0; i < poolSize; i++)
        {
            if (_puffs[i].alive) continue;
            Vector3 p = transform.TransformPoint(sternOffset);
            p.x += Random.Range(-0.25f, 0.25f);
            p.z += Random.Range(-0.25f, 0.25f);
            p.y = waterLevel;
            _puffs[i].pos = p;
            _puffs[i].age = 0f;
            _puffs[i].life = lifetime * Random.Range(0.85f, 1.15f);
            _puffs[i].alive = true;
            return;
        }
    }

    private void Step()
    {
        for (int i = 0; i < poolSize; i++)
        {
            if (!_puffs[i].alive) continue;
            _puffs[i].age += Time.deltaTime;
            if (_puffs[i].age >= _puffs[i].life) _puffs[i].alive = false;
        }
    }

    private void BuildMesh()
    {
        _mesh = new Mesh { name = "WakeFoam" };
        _verts = new Vector3[poolSize * 4];
        _colors = new Color[poolSize * 4];
        var uvs = new Vector2[poolSize * 4];
        var tris = new int[poolSize * 6];

        for (int i = 0; i < poolSize; i++)
        {
            int v = i * 4;
            uvs[v + 0] = new Vector2(0, 0);
            uvs[v + 1] = new Vector2(1, 0);
            uvs[v + 2] = new Vector2(1, 1);
            uvs[v + 3] = new Vector2(0, 1);
            int t = i * 6;
            tris[t + 0] = v;     tris[t + 1] = v + 2; tris[t + 2] = v + 1;
            tris[t + 3] = v;     tris[t + 4] = v + 3; tris[t + 5] = v + 2;
        }

        _mesh.vertices = _verts;
        _mesh.uv = uvs;
        _mesh.triangles = tris;
        _mesh.MarkDynamic();

        // Foam quads live in world space, so the mesh gets its own root
        // object while this component stays attached to the moving boat.
        _renderRoot = new GameObject("WakeFoamMesh");
        var mf = _renderRoot.AddComponent<MeshFilter>();
        var mr = _renderRoot.AddComponent<MeshRenderer>();
        mf.mesh = _mesh;
        mr.material = foamMaterial;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }

    private void WriteMesh()
    {
        for (int i = 0; i < poolSize; i++)
        {
            int v = i * 4;
            var puff = _puffs[i];

            float a = 0f;
            float half = 0f;
            Vector2 right = Vector2.zero, fwd = Vector2.zero;

            if (puff.alive)
            {
                float t = puff.age / puff.life;
                float size = Mathf.Lerp(startSize, endSize, t);
                half = size * 0.5f;
                // Fast in, slow out.
                a = Mathf.Sin(Mathf.Min(t * 3f, 1f) * Mathf.PI * 0.5f) * (1f - t) * 0.85f;
                float c = Mathf.Cos(puff.rot), s = Mathf.Sin(puff.rot);
                right = new Vector2(c, s);
                fwd = new Vector2(-s, c);
            }

            Vector3 p = puff.pos;
            _verts[v + 0] = QuadPoint(p, right, fwd, -half, -half);
            _verts[v + 1] = QuadPoint(p, right, fwd,  half, -half);
            _verts[v + 2] = QuadPoint(p, right, fwd,  half,  half);
            _verts[v + 3] = QuadPoint(p, right, fwd, -half,  half);

            var col = new Color(1f, 1f, 1f, a);
            _colors[v + 0] = col; _colors[v + 1] = col;
            _colors[v + 2] = col; _colors[v + 3] = col;
        }

        _mesh.vertices = _verts;
        _mesh.colors = _colors;
        _mesh.RecalculateBounds();
    }

    private static Vector3 QuadPoint(Vector3 centre, Vector2 right, Vector2 fwd, float rx, float fz)
    {
        return new Vector3(
            centre.x + right.x * rx + fwd.x * fz,
            centre.y,
            centre.z + right.y * rx + fwd.y * fz);
    }
}
