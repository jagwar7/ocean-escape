public interface IResettable
{
    int ResetPriority { get; }
    void ResetState();
}