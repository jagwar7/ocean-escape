


using UnityEngine;

public class PirateIdleState : IState
{
    private readonly EnemyPirate stateOwner;
    private float timer;
    private PirateConfig config;
    private int randomOffset;

    public PirateIdleState(EnemyPirate stateOwner, PirateConfig config)
    {
        this.stateOwner = stateOwner;
        this.config = config;
    }

    public void Enter()
    {
        timer = 0;
        randomOffset = Random.Range(0, 3);
    }

    public void Update(float deltaTime)
    {
        if(!stateOwner.IsBoatAttacking()) return;

        timer += deltaTime;

        if(timer >= config.IdleDuration + randomOffset)
        {
            stateOwner.ChangeState(PirateState.Shooting);
        }
    }

    public void Exit()
    {
        
    }

}