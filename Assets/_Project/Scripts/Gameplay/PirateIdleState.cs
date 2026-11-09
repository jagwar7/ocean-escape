


using UnityEngine;

public class PirateIdleState : IState
{
    private readonly EnemyPirate stateOwner;
    private float timer;
    private PirateConfig config;

    public PirateIdleState(EnemyPirate stateOwner, PirateConfig config)
    {
        this.stateOwner = stateOwner;
        this.config = config;
    }

    public void Enter()
    {
        timer = 0;
        Debug.Log($"IDLE STATE: ENTERED");
    }

    public void Update(float deltaTime)
    {
        if(!stateOwner.IsBoatAttacking()) return;

        timer += deltaTime;

        if(timer >= config.IdleDuration)
        {
            stateOwner.ChangeState(PirateState.Shooting);
        }
    }

    public void Exit()
    {
        
    }

}