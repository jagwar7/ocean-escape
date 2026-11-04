using UnityEngine;


public class EnemyPirate : MonoBehaviour
{
    
    //  PIRATE ROLE: DRIVER + SHOOTER  || SHOOTER
    public PirateRole Role { get; private set; }
    public bool IsAlive { get; private set; } = true;
    public BoatState CurrentBoatState { get; private set; } = BoatState.Chase;

    private EnemyBoat boat;
    private Health health;




    void Awake()
    {
        health = GetComponent<Health>();
    }




    // ------------------------------------------------------------------------------------------------------------------------------------------------
    // EVENT SUBSCRIPTION CONTROL
    private void OnEnable()
    {
        if(health != null) health.OnDied += Die;
    }

    private void OnDisable()
    {
        if(health != null) health.OnDied -= Die;
    }
    // ------------------------------------------------------------------------------------------------------------------------------------------------




    // WILL BE CALLED BY BOAT BASED ON BOAT CONFIG -----
    public void Init(EnemyBoat owner, PirateRole role)
    {
        boat = owner;
        Role = role;
        CurrentBoatState = owner.CurrentState;
    }


    public void OnBoatStateChanged(BoatState next)
    {
        CurrentBoatState = next;
    }



    public void Die()
    {
        if (!IsAlive) return;
        IsAlive = false;
        if (boat != null) boat.OnPirateDied(this);
    }
}
