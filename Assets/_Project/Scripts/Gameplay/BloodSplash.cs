using UnityEngine;

// BloodSplash — a one-shot blood splash burst.
// No prefab, no Inspector setup. The bullet calls PlayAt() and this script
// builds its own ParticleSystem, plays it once, then deletes itself.
public class BloodSplash : MonoBehaviour
{
    // Tune these numbers to change the look:
    private const int ParticleCount = 26;
    private const float BurstDuration = 0.4f;
    private const float MinSpeed = 2f;
    private const float MaxSpeed = 6f;
    private const float MinSize = 0.05f;
    private const float MaxSize = 0.14f;
    private const float MinLife = 0.3f;
    private const float MaxLife = 0.6f;
    private const float DestroyAfter = 1.2f;

    public static void PlayAt(Vector3 position, Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            direction = Vector3.forward;

        GameObject go = new GameObject("BloodSplash");
        go.transform.position = position;
        go.transform.rotation = Quaternion.LookRotation(direction);
        go.AddComponent<BloodSplash>();
    }

    void Awake()
    {
        ParticleSystem ps = gameObject.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration = BurstDuration;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(MinLife, MaxLife);
        main.startSpeed = new ParticleSystem.MinMaxCurve(MinSpeed, MaxSpeed);
        main.startSize = new ParticleSystem.MinMaxCurve(MinSize, MaxSize);
        main.startColor = new Color(0.85f, 0.05f, 0.08f); // vivid cartoon red
        main.gravityModifier = 1.2f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 50;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)ParticleCount) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 60f;
        shape.radius = 0.04f;

        ps.Play();
        Destroy(gameObject, DestroyAfter);
    }
}
