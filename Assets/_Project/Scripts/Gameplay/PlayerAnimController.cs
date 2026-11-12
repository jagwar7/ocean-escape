using UnityEngine;

public class PlayerAnimController : MonoBehaviour
{
    private Animator animator;
    private PlayerController player;
    private Transform playerBodyTransform;
    
    public Vector3 shootingRotaion;
    public Vector3 defaultRotaion;


    void Awake()
    {
        player = GetComponentInParent<PlayerController>();
        animator = GetComponentInChildren<Animator>();
        playerBodyTransform = animator.transform;

        if(player != null)
        {
            defaultRotaion = new Vector3(player.transform.localRotation.x, 
                                        player.transform.localRotation.y-90,
                                        player.transform.localRotation.z);
            shootingRotaion = new Vector3(player.transform.localRotation.x, 
                                        player.transform.localRotation.y-165,
                                        player.transform.localRotation.z);
        }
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


    void Update()
    {
        if(player.CurrentState == PlayerState.Shooting)
        {
            HandleLookRotation(shootingRotaion);
        }else if(player.CurrentState == PlayerState.IdleCover)
        {
            HandleLookRotation(defaultRotaion);
        }
    }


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
                PlayIdleAnimation();
                break;
            case PlayerState.Shooting:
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
    void HandleLookRotation(Vector3 eulerAngles)
    {
        Debug.Log("ROTATING CHARACTER BY 90 DEG");
        Quaternion targetRotation = Quaternion.Euler(eulerAngles);
        playerBodyTransform.rotation = Quaternion.Slerp(playerBodyTransform.rotation, targetRotation, 10f * Time.deltaTime);
    }

    // ————————————————————————————————————————————————————————————————————————

}