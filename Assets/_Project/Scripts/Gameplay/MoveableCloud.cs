using UnityEngine;


public sealed class MoveableCloud : MonoBehaviour
{
    [SerializeField] private float behindOffsetDistance;

    void Update()
    {
        if(PlayerBoatMotor.Current != null)
        {
            transform.position = new Vector3(
                transform.position.x,
                transform.position.y,
                PlayerBoatMotor.Current.transform.position.z - 100
            );
        }
    }
}