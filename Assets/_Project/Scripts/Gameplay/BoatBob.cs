

using UnityEngine;

public class BoatBob : MonoBehaviour
{
    [Header("Idle motion (calm)")]
    public float waveHeight = 0.05f;
    public float waveLength = 18f;
    public float waveSpeed = 1.1f;

    [Header("Tilt")]
    [Tooltip("1 = hull tilts fully with the idle slope, 0 = stays level.")]
    [Range(0f, 1f)] public float tiltStrength = 0.35f;

    private Vector3 _baseLocalPos;

    private void Awake()
    {
        _baseLocalPos = transform.localPosition;
    }

    private void Update()
    {
        // Sample the swell at the hull's XZ, with the shader's own formula.
        Vector3 wp = transform.position;
        float t = Time.time * waveSpeed;
        float k1 = Mathf.PI * 2f / waveLength;
        float k2 = Mathf.PI * 2f / (waveLength * 0.53f);

        float p1 = (wp.x * 0.98f + wp.z * 0.20f) * k1 + t;
        float p2 = (wp.x * -0.37f + wp.z * 0.93f) * k2 + t * 1.35f + 1.7f;

        float h = Mathf.Sin(p1) * 0.72f + Mathf.Sin(p2) * 0.28f;

        // Wave slope (derivative of the same formula) -> surface normal.
        float dhx = (0.98f * k1 * 0.72f * Mathf.Cos(p1) - 0.37f * k2 * 0.28f * Mathf.Cos(p2)) * waveHeight;
        float dhz = (0.20f * k1 * 0.72f * Mathf.Cos(p1) + 0.93f * k2 * 0.28f * Mathf.Cos(p2)) * waveHeight;

        transform.localPosition = _baseLocalPos + Vector3.up * (h * waveHeight);

        Vector3 normal = new Vector3(-dhx, 1f, -dhz).normalized;
        Quaternion tilt = Quaternion.FromToRotation(Vector3.up, normal);
        transform.localRotation = Quaternion.Slerp(Quaternion.identity, tilt, tiltStrength);
    }
}
