using UnityEngine;

public struct OnCurrencyChanged
{
    public readonly int NewAmount;
    public readonly int NewDiamondAmount;
    public OnCurrencyChanged(int newAmount, int newDiamondAmount)
    {
        NewAmount = newAmount;
        NewDiamondAmount = newDiamondAmount;
    }
}