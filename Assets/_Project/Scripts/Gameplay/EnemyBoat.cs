using UnityEngine;

public class EnemyBoat : MonoBehaviour
{
    [Header("Chase (set per boat by WaveManager at spawn)")]
    [Tooltip("How far behind the player this boat settles, metres.")]
    public float slotDistance = 16f;
    [Tooltip("Sideways lane of this boat relative to the player, metres (negative = left).")]
    public float laneOffset = 0f;

    [Header("Feel")]
    [Tooltip("Extra speed on top of the player's while catching up.")]
    public float catchUpBonus = 7f;
    [Tooltip("Gentle side-to-side sway while chasing.")]
    public float swayAmount = 0.6f;
    public float swaySpeed = 0.7f;

    private Transform _player;
    private float _swaySeed;

    public int Id { get; set; } = -1;

    private void Start()
    {
        if (PlayerBoatMotor.Current != null)
            _player = PlayerBoatMotor.Current.transform;
        _swaySeed = Random.Range(0f, 100f);
    }

    private void Update()
    {
        if (_player == null)
        {
            if (PlayerBoatMotor.Current == null) return;
            _player = PlayerBoatMotor.Current.transform;
        }

        float playerSpeed = PlayerBoatMotor.Current.CurrentSpeed;
        Vector3 myPos = transform.position;



        float sway = Mathf.Sin(Time.time * swaySpeed + _swaySeed) * swayAmount;
        float targetX = _player.position.x + laneOffset + sway;
        float targetZ = _player.position.z - slotDistance;



        float dz = targetZ - myPos.z;
        float speed = playerSpeed + Mathf.Clamp(dz * 1.2f, -3f, catchUpBonus);
        speed = Mathf.Max(0f, speed);


        float newX = Mathf.Lerp(myPos.x, targetX, 1.5f * Time.deltaTime);

        transform.position = new Vector3(newX, 0f, myPos.z + speed * Time.deltaTime);


        transform.rotation = Quaternion.identity;
    }

    public void Init(int id)
    {
        Id = id;
    }


    public void HandleDeath()
    {
        EventBus.Broadcast(new EnemyDied(Id));
    }
}
