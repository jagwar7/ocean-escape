
using UnityEngine;



[System.Serializable]
public class CurrencyData
{
    public int cash;
    public int diamonds;
}


public class CurrencyWallet : MonoBehaviour
{
    private const string WalletKey = "currency.wallet";

    public static CurrencyWallet Instance { get; private set; }

    public int CashAmount { get; private set; }
    public int DiamondAmount { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        CurrencyData data = SaveSystem.Load<CurrencyData>(WalletKey, new CurrencyData());
        CashAmount = data.cash;
        DiamondAmount = data.diamonds;

        Debug.Log($"<color=red> SOURCE CURRENCY {CashAmount} D = {DiamondAmount}");
    }

    void Start()
    {
        EventBus.Broadcast(new OnCurrencyChanged(CashAmount, DiamondAmount));
    }

    public void AddCash(int newAmount)
    {
        CashAmount += newAmount;
        Debug.Log($"<color=green> CURRENCY ADDED : {newAmount}, TOTAL CASH : {CashAmount}");
        Save();
        EventBus.Broadcast(new OnCurrencyChanged(CashAmount, DiamondAmount));
    }

    public void AddDiamond(int newAmount)
    {
        DiamondAmount += newAmount;
        Save();
        EventBus.Broadcast(new OnCurrencyChanged(CashAmount, DiamondAmount));
    }

    private void Save()
    {
        CurrencyData data = new CurrencyData { cash = CashAmount, diamonds = DiamondAmount };
        SaveSystem.Save(WalletKey, data);
    }
}
