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
            player.OnReloadStarted += OnWeaponReload;
            ResetAnimController(player.PlayerBody);
        }
    }

    void OnDisable()
    {
        if (player != null)
        {
            player.OnStateChanged -= OnPlayerStateChanged;
            player.OnPlayerReset -= ResetAnimController;
            player.OnReloadStarted -= OnWeaponReload;
        }
    }
    // ————————————————————————————————————————————————————————————————————————






    void OnWeaponReload ()
    {
        ResetAnimController(player.PlayerBody);
    }



    void Update()
    {
        if (player == null) return;

        if (player.CurrentState == PlayerState.Shooting)
        {
            LookAtEnemies();
        }
        else if (player.CurrentState == PlayerState.IdleCover)
        {
            LookDefaultRotation();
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


    // ————————————————————————————————————————————————————————————————————————
    // PLAY ANIMATION BASED ON PLAYER SHOOTING STATE
    void PlayIdleAnimation()
    {
        animator.SetBool("IsShooting", false);
    }

    void PlayShootingAnimation()
    {
        animator.SetBool("IsShooting", true);
    }
    // ————————————————————————————————————————————————————————————————————————





    // ————————————————————————————————————————————————————————————————————————
    // ======== ROTAION CONTROL ==========
    // WHILE SHOOTING PLAYER BODY WILL LOOK AT AIM POINT
    void LookAtEnemies()
    {
        if (playerBodyTransform == null) return;
        if(AimCrosshair.Instance == null || InputManager.Instance == null) return;
        if (InputManager.Instance.IsTouching)
        {
            Vector3 aimDirection = (AimCrosshair.Instance.GetHitPoint() - transform.position).normalized;
            
            Quaternion targetRotation = Quaternion.LookRotation(aimDirection);
            playerBodyTransform.rotation = Quaternion.Slerp(playerBodyTransform.rotation, targetRotation, 30f * Time.deltaTime);          
        }
    }


    // ON IDLE STATE PLAYER BODY WILL FOLLOW SIDE WAY LOOKING ROTAION
    void LookDefaultRotation()
    {
        if(playerBodyTransform == null) return;
        Quaternion _defaultRotation = Quaternion.Euler(defaultRotation);
        playerBodyTransform.rotation = Quaternion.Slerp(playerBodyTransform.rotation, _defaultRotation, 30f * Time.deltaTime);
    }
    // ————————————————————————————————————————————————————————————————————————





    void ResetAnimController(Transform newBody)
    {
        animator = newBody != null ? newBody.GetComponentInChildren<Animator>() : null;
        playerBodyTransform = animator != null ? animator.transform : null;
    }
}
