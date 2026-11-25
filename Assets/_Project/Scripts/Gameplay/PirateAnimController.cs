using UnityEngine;

public class PirateAnimController : MonoBehaviour
{
    private EnemyPirate pirate;
    private Animator animator;


    void Awake()
    {
        pirate = GetComponentInParent<EnemyPirate>();
        animator = GetComponentInChildren<Animator>();
    }



    void OnEnable()
    {
        if(pirate == null)return;
        pirate.OnStateChanged += HandleStateChanged;
        HandleStateChanged(pirate.currentPirateState);
    }
    void OnDisable()
    {
        if(pirate == null)return;
        pirate.OnStateChanged -= HandleStateChanged;
    }



    private void HandleStateChanged(PirateState state)
    {
        if(animator == null) return;
        
        animator.SetInteger("BoatType", pirate.boatType == 0? 0 : 1);
        if(state == PirateState.Shooting)
        {
            animator.SetInteger("HandValue", pirate.HandValue);
            animator.SetInteger("ShootingState", 1);   
        }else if(state == PirateState.Idle)
        {
            animator.SetInteger("HandValue", pirate.HandValue);
            animator.SetInteger("ShootingState", 0);  
        }

    }
}