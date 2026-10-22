


public struct GameStateChanged
{
    public GameState PreviousState;
    public GameState CurrentState;

    public GameStateChanged(GameState previous, GameState current)
    {
        PreviousState = previous;
        CurrentState = current;
    }
}