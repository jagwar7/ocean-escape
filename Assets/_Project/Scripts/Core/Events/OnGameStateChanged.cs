


public struct OnGameStateChanged
{
    public GameState PreviousState;
    public GameState CurrentState;

    public OnGameStateChanged(GameState previous, GameState current)
    {
        PreviousState = previous;
        CurrentState = current;
    }
}