public interface ILevelProvider
{
    int LevelCount { get; }
    void StageLevel(int level);
    int GetCashReward(int level);
    int GetDiamondReward(int level);
}