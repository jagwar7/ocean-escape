


using UnityEngine;

public class PirateShootingState : IState
{
    private readonly EnemyPirate stateOwner;
    private PirateConfig config;
    private float shootingTimer;
    private float lastFiredTime;

    public PirateShootingState(EnemyPirate stateOwner, PirateConfig config)
    {
        this.stateOwner = stateOwner;
        this.config = config;
    }

    public void Enter()
    {
        shootingTimer = 0;
        lastFiredTime = 0;
        Debug.Log($"SHOOTING STATE: ENTERED {Time.captureDeltaTime}");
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
        if(shootingTimer >= config.ShootingDuration)
        {
            Debug.Log($"SHOOTING STATE: MOVING BACK TO IDLE--->");
            stateOwner.ChangeState(PirateState.Idle);
        }
    }

    public void Exit()
    {
        
    }

}