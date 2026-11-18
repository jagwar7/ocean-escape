using UnityEngine;

public class PlayerAnimController : MonoBehaviour
{
    private Animator animator;
    private PlayerController player;
    private Transform playerBodyTransform;

    public Vector3 shootingRotation;
    public Vector3 defaultRotation;

    void Awake()
    {
        player = GetComponentInParent<PlayerController>();
        animator = GetComponentInChildren<Animator>();
        playerBodyTransform = animator != null ? animator.transform : null;

        if (player != null)
        {
            Vector3 euler = player.transform.localEulerAngles;
            defaultRotation = new Vector3(euler.x, euler.y - 90f, euler.z);
            shootingRotation = new Vector3(euler.x, euler.y - 165f, euler.z);
        }
    }

    // ————————————————————————————————————————————————————————————————————————
    // SUBSCRIPTION OF PLAYER STATES…
    void OnEnable()
    {
        if (player != null)
        {
            player.OnStateChanged += OnPlayerStateChanged;
            player.OnPlayerReset += ResetAnimController;
            ResetAnimController(player.PlayerBody);
        }
    }

    void OnDisable()
    {
        if (player != null)
        {
            player.OnStateChanged -= OnPlayerStateChanged;
            player.OnPlayerReset -= ResetAnimController;
        }
    }
    // ————————————————————————————————————————————————————————————————————————

    void Update()
    {
        if (player == null) return;

        if (player.CurrentState == PlayerState.Shooting)
        {
            HandleLookRotation(shootingRotation);
        }
        else if (player.CurrentState == PlayerState.IdleCover)
        {
            HandleLookRotation(defaultRotation);
        }
    }

    // ————————————————————————————————————————————————————————————————————————
    /// <summary>
    /// ---- SWITCH ANIMATION STATE BASED ON PLAYER CURRENT STATES ——
    /// </summary>
    /// <param name="playerState"></param>
    private void OnPlayerStateChanged(PlayerState playerState)
    {
        if (player == null || animator == null) return;

        switch (playerState)
        {
            case PlayerState.IdleCover:
                // Debug.Log("PLAYING IDLE ANIMAITON");
                PlayIdleAnimation();
                break;
            case PlayerState.Shooting:
                // Debug.Log("PLAYING SHOOTING ANIMATION");
                PlayShootingAnimation();
                break;
            default:
                // Debug.Log("PLAYING DEFAULT IDLE ANIMATION");
                PlayIdleAnimation();
                break;
        }
    }

    void PlayIdleAnimation()
    {
        animator.SetBool("IsShooting", false);
    }

    void PlayShootingAnimation()
    {
        animator.SetBool("IsShooting", true);
    }

    void HandleLookRotation(Vector3 eulerAngles)
    {
        if (playerBodyTransform == null) return;
        Quaternion targetRotation = Quaternion.Euler(eulerAngles);
        playerBodyTransform.rotation = Quaternion.Slerp(playerBodyTransform.rotation, targetRotation, 30f * Time.deltaTime);
    }
    // ————————————————————————————————————————————————————————————————————————

    void ResetAnimController(Transform newBody)
    {
        animator = newBody != null ? newBody.GetComponentInChildren<Animator>() : null;
        playerBodyTransform = animator != null ? animator.transform : null;
    }
}
