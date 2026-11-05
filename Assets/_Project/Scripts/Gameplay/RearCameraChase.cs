using UnityEngine;

public class RearChaseCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform boat;

    [Header("Fixed offset from the boat")]
    public float forwardDistance = 4.6f;
    public float height = 3.4f;
    public float lookBackDistance = 9f;
    public float lookHeight = 0.9f;

    private Quaternion _fixedRotation;
    private bool _rotationReady;

    private void LateUpdate()
    {
        if (boat == null && PlayerBoatMotor.Current != null)
            boat = PlayerBoatMotor.Current.transform;
        if (boat == null) return;

        if (!_rotationReady)
        {
            Vector3 camOffset = new Vector3(0f, height, forwardDistance);
            Vector3 aimOffset = new Vector3(0f, lookHeight, -lookBackDistance);
            _fixedRotation = Quaternion.LookRotation(aimOffset - camOffset, Vector3.up);
            _rotationReady = true;
        }

        Vector3 p = boat.position;
        transform.position = new Vector3(p.x, height, p.z + forwardDistance);
        transform.rotation = _fixedRotation;
    }
}
