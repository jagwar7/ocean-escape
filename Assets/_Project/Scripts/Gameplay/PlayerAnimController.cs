using UnityEngine;

public class PlayerAnimController : MonoBehaviour
{
    private Animator animator;
    private PlayerController player;
    private Transform playerBodyTransform;
    
    public Vector3 TargetRotation;

    void Awake()
    {
        player = GetComponentInParent<PlayerController>();
        animator = GetComponentInChildren<Animator>();
        playerBodyTransform = animator.transform;
    }




    // ————————————————————————————————————————————————————————————————————————
    // SUBSCRIPTIPON OF PLAYER STATES...
    void OnEnable()
    {
        if(player != null) player.OnStateChanged += OnPlayerStateChanged;   
    }
    void OnDisable()
    {
        if(player != null) player.OnStateChanged -= OnPlayerStateChanged;
    }
    // ————————————————————————————————————————————————————————————————————————





    // ————————————————————————————————————————————————————————————————————————
    /// <summary>
    /// ---- SWTICH ANIMATION STATE BASED ON PLAYER CURRENT STATES ----- 
    /// </summary>
    /// <param name="playerState"></param>
    private void OnPlayerStateChanged(PlayerState playerState)
    {
        if(player == null || animator == null) return;

        switch (playerState)
        {
            case PlayerState.IdleCover:
                HandleLookRotation(new Vector3(0,0,0));
                PlayIdleAnimation();
                break;
            case PlayerState.Shooting:
                HandleLookRotation(TargetRotation);
                PlayShootingAnimation();
                break;
            default:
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
    void HandleLookRotation(Vector3 targetPosition)
    {
        Vector3 targetDir = targetPosition - transform.position;
        targetDir.y = 0; // IGNORE LEAN ROTAION
        if(targetDir.sqrMagnitude < 0.001f) return;
        
        Quaternion targetRotaion = Quaternion.LookRotation(targetDir.normalized);
        transform.rotation = Quaternion.Slerp(playerBodyTransform.rotation, targetRotaion, 30f * Time.deltaTime);
    }
    // ————————————————————————————————————————————————————————————————————————

}