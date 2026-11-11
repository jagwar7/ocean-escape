using UnityEngine.InputSystem.XR.Haptics;

public class StateMachine
{
    public IState currentState;

    public void ChangeState(IState nextState)
    {
        if(nextState == null || currentState == nextState) return;

        if(currentState != null) currentState.Exit();
        currentState = nextState;
        currentState.Enter();
    }

    public void Update(float deltaTime)
    {
        if(currentState != null)
        {
            currentState.Update(deltaTime);
        }
    }
}