

using System.Diagnostics;

public class PlayerShootingState : IState
{

    private readonly PlayerController player;


    public PlayerShootingState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        
    }
    public void Update(float deltaTime)
    {
        if(InputManager.Instance.IsTouchAndHold)
            player.TryShoot();
    }
    public void Exit()
    {
        
    }


    

}