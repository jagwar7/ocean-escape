


using UnityEngine;

public class PirateShootingState : IState
{
    private readonly EnemyPirate stateOwner;
    private PirateConfig config;
    private float shootingTimer;
    private float lastFiredTime;
    private int randomOffset;

    public PirateShootingState(EnemyPirate stateOwner, PirateConfig config)
    {
        this.stateOwner = stateOwner;
        this.config = config;
    }

    public void Enter()
    {
        shootingTimer = 0;
        lastFiredTime = 0;
        randomOffset = Random.Range(1, 7);
    }

    public void Update(float deltaTime)
    {
        // LAST FIRE TIME > 
        lastFiredTime += deltaTime;
        if(lastFiredTime >= config.FireRate)
        {
            // FIRE
            stateOwner.TryShoot();
            lastFiredTime = 0; // RESET TIMER
        }
        

        shootingTimer += deltaTime;
        if(shootingTimer >= config.ShootingDuration + randomOffset)
        {
            stateOwner.ChangeState(PirateState.Idle);
        }
    }

    public void Exit()
    {
        
    }

}