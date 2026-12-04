using UnityEngine;


public class BoatSplash : MonoBehaviour
{
    [Header("Spray material — SplashParticle.mat (URP Particles/Unlit)")]
    public Material splashMaterial;

    [Header("Emitter positions — local to the boat root, bow faces +Z")]
    public Vector3 bowOffset = new Vector3(0f, 0.15f, 2.1f);
    public Vector3 sternOffset = new Vector3(0f, 0.25f, -3.0f);
    public float sideOffsetX = 1.6f;
    public float sideOffsetZ = 0.5f;

    [Header("Feel — speed that reads as full spray, and rates at full spray")]
    public float maxSpeed = 12f;
    public float bowRate = 200f;
    public float sideRate = 180f;
    public float sternRate = 100f;

    [Header("Droplet size (metres) and lifetime (seconds)")]
    public float spraySizeMin = 0.15f;
    public float spraySizeMax = 0.45f;
    public float sprayLifeMin = 0.25f;
    public float sprayLifeMax = 0.5f;
    public float sternSizeMin = 0.4f;
    public float sternSizeMax = 0.7f;
    public float sternLifeMin = 0.6f;
    public float sternLifeMax = 1.2f;

    [Header("Test")]
    public bool alwaysEmit = false;

    private Vector3 _lastPosition;
    private float _speed;
    private ParticleSystem.EmissionModule[] _emissions;
    private float[] _rates;

    // One shared material + texture for every emitter on every boat.
    private static Material _fallbackMaterial;
    private static Texture2D _fallbackTexture;
    private Health boatHeath;



    
    private void Awake()
    {
        _lastPosition = transform.position;
        BuildEmitters();
        
        // Searches self, children, and parents in case Health isn't on the root
        boatHeath = GetComponent<Health>() 
                ?? GetComponentInChildren<Health>() 
                ?? GetComponentInParent<Health>();

        if (boatHeath == null)
        {
            Debug.LogError($"[BoatSplash] Health component missing on {gameObject.name}", this);
        }
    }

    private void OnEnable()
    {
        if (boatHeath != null)
            boatHeath.OnDied += HandleHealthChanged;
    }

    private void OnDisable()
    {
        if (boatHeath != null)
            boatHeath.OnDied -= HandleHealthChanged;
    }

    private void HandleHealthChanged()
    {
        Debug.Log($"[BoatSplash] {gameObject.name} died — stopping splash emitters.");
        
        // 1. Force emission rates to 0 immediately (otherwise Unity keeps emitting at the last rate)
        SetThrottle(0f);

        // 2. Stop the child ParticleSystems cleanly
        foreach (var ps in GetComponentsInChildren<ParticleSystem>())
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        // 3. Stop Update() from calculating speed again
        enabled = false;
    }
    private void BuildEmitters()
    {
        _emissions = new ParticleSystem.EmissionModule[4];
        _rates = new float[4];

        // Bow: thrown BACKWARD and slightly DOWN, so it trails behind
        // the bow along the hull and lands in the water, not on the
        // deck. Sides: fanned UP and OUT at 45° so the spray shows at
        // the hull edges in the chase view. Stern: flat foam lying on
        // the water, left behind as a trail.
        // A cone sprays along its local +Y, so the emitter is rotated
        // to aim that +Y where the spray should go. About X: -90° aims
        // forward (+Z), +90° aims backward (-Z), 110° aims backward
        // and ~20° down.
        _emissions[0] = BuildEmitter("BowSplash", bowOffset, Quaternion.Euler(110f, 0f, 0f),
            40f, 0.6f, 2.5f, 5f, sprayLifeMin, sprayLifeMax, 120,
            spraySizeMin, spraySizeMax, 1.1f, 0.9f, ParticleSystemRenderMode.Billboard);
        _rates[0] = bowRate;

        _emissions[1] = BuildEmitter("SideSplash_L", new Vector3(-sideOffsetX, 0.25f, sideOffsetZ), Quaternion.Euler(0f, 0f, 45f),
            25f, 0.5f, 3f, 5f, sprayLifeMin, sprayLifeMax, 100,
            spraySizeMin, spraySizeMax, 1.1f, 0.9f, ParticleSystemRenderMode.Billboard);
        _rates[1] = sideRate;

        _emissions[2] = BuildEmitter("SideSplash_R", new Vector3(sideOffsetX, 0.25f, sideOffsetZ), Quaternion.Euler(0f, 0f, -45f),
            25f, 0.5f, 3f, 5f, sprayLifeMin, sprayLifeMax, 100,
            spraySizeMin, spraySizeMax, 1.1f, 0.9f, ParticleSystemRenderMode.Billboard);
        _rates[2] = sideRate;

        _emissions[3] = BuildEmitter("SternFoam", sternOffset, Quaternion.Euler(90f, 0f, 0f),
            60f, 1.0f, 0.3f, 1f, sternLifeMin, sternLifeMax, 150,
            sternSizeMin, sternSizeMax, 1.4f, 0.15f, ParticleSystemRenderMode.HorizontalBillboard);
        _rates[3] = sternRate;
    }

    private ParticleSystem.EmissionModule BuildEmitter(string childName, Vector3 localPos, Quaternion localRot,
        float coneAngle, float coneRadius, float speedMin, float speedMax,
        float lifeMin, float lifeMax, int maxParticles,
        float sizeMin, float sizeMax, float growEnd, float gravity,
        ParticleSystemRenderMode renderMode)
    {
        GameObject go = new GameObject(childName);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        // It starts playing on its own (Play On Awake) — stop it before
        // touching the modules, or the duration write logs an error.
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.duration = 5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
        main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
        main.startColor = Color.white;
        main.gravityModifier = gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = maxParticles;

        var emission = ps.emission;
        emission.rateOverTime = 0f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = coneAngle;
        shape.radius = coneRadius;

        // Stay bright most of its life, then vanish fast — no lingering haze.
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.85f, 0.7f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;

        // Grow a little over life: a fresh droplet is small, foam spreads.
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(1f,
            new AnimationCurve(new Keyframe(0f, 0.8f), new Keyframe(1f, growEnd)));

        // Without a material the particles are invisible in URP.
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = renderMode;
        renderer.material = splashMaterial != null ? splashMaterial : FallbackMaterial();

        ps.Play();
        return emission;
    }

    // Only used when the splashMaterial field is empty (a boat prefab the
    // material was never assigned on). Builds the same transparent hard-
    // disc material from the URP particle shader at runtime.
    private static Material FallbackMaterial()
    {
        if (_fallbackMaterial != null) return _fallbackMaterial;
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) return null;
        var mat = new Material(shader);
        mat.SetTexture("_BaseMap", FallbackTexture());
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_SrcBlend", 5f);
        mat.SetFloat("_DstBlend", 10f);
        mat.SetFloat("_ZWrite", 0f);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.renderQueue = 3000;
        _fallbackMaterial = mat;
        return mat;
    }

    private static Texture2D FallbackTexture()
    {
        if (_fallbackTexture != null) return _fallbackTexture;
        int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float t = Mathf.Clamp01((r - 0.8f) / 0.2f);
                float a = 1f - t * t * (3f - 2f * t);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        _fallbackTexture = tex;
        return tex;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        float rawSpeed = (transform.position - _lastPosition).magnitude / dt;
        _lastPosition = transform.position;

        // Teleport (level reset) — an impossible speed in one frame.
        // Snap the reference and spray nothing instead of bursting.
        if (rawSpeed > maxSpeed * 2f)
        {
            _speed = 0f;
            SetThrottle(0f);
            return;
        }

        _speed = Mathf.Lerp(_speed, Mathf.Clamp(rawSpeed, 0f, maxSpeed * 1.6f), 1f - Mathf.Exp(-8f * dt));
        float throttle = alwaysEmit ? 1f : Mathf.Clamp01(_speed / maxSpeed);
        SetThrottle(throttle);
    }

    private void SetThrottle(float throttle)
    {
        for (int i = 0; i < _emissions.Length; i++)
            _emissions[i].rateOverTime = _rates[i] * throttle;
    }
}