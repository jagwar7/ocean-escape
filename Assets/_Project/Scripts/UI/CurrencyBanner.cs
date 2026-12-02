using TMPro;
using UnityEngine;


public sealed class CurrencyBanner : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI cashAmountTXT;
    [SerializeField] private TextMeshProUGUI diamonAmountTXT;

    void OnEnable()
    {
        EventBus.Subscribe<OnCurrencyChanged>(HandleCurrencyChanged);
        if (CurrencyWallet.Instance != null)
        {
            UpdateCurrencyAmount(CurrencyWallet.Instance.CashAmount);
            UpdateDiamondAmount(CurrencyWallet.Instance.DiamondAmount);
        }
    }

    void OnDisable()
    {
        EventBus.Unsubscribe<OnCurrencyChanged>(HandleCurrencyChanged);
    }


    private void HandleCurrencyChanged(OnCurrencyChanged e)
    {
        Debug.Log($"<color=green> CURRENCY CHANGED : {e.NewAmount}, DIAMOND : {e.NewDiamondAmount}");
        UpdateCurrencyAmount(e.NewAmount);
        UpdateDiamondAmount(e.NewDiamondAmount);
    }
    
    private void UpdateCurrencyAmount(int newAmount)
    {
        if(cashAmountTXT != null)
            cashAmountTXT.text = newAmount.ToString();
    }

    private void UpdateDiamondAmount(int newAmount)
    {
        if(diamonAmountTXT != null)
            diamonAmountTXT.text = newAmount.ToString();
    }

}