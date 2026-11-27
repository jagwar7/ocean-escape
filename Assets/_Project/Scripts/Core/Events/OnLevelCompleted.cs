


public struct OnLevelCompleted
{
    public int Level;
    public int CashAmount;
    public int DiamondAmount;

    public OnLevelCompleted(int level, int cashAmt, int diamondAmt)
    {
        Level = level;
        CashAmount = cashAmt;
        DiamondAmount = diamondAmt;
    }
}