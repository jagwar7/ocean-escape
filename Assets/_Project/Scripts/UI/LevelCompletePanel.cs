using TMPro;
using UnityEngine;

public class LevelCompletePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelCompleteTXT;
    [SerializeField] private TextMeshProUGUI cashAmountTXT;
    [SerializeField] private TextMeshProUGUI diamondAmountTXT;


    void Awake()
    {
        
    }

    void OnEnable()
    {
        // if(LevelManager.Instance != null)
        //     UpdateTextUI(LevelManager.Instance.CurrentLevel);
        //     UpdateRewardUI(LevelManager.Instance.CurrentLevelConfig);

        // EventBus.Subscribe<OnLevelCompleted>(OnLevelCompleted);

    }

    void OnDisable()
    {
        EventBus.Unsubscribe<OnLevelCompleted>(OnLevelCompleted);
    }

    private void UpdateTextUI(int level)
    {
        if(levelCompleteTXT != null) levelCompleteTXT.text = $"LEVEL {level} COMPLETED";
    }



    private void OnLevelCompleted(OnLevelCompleted e)
    {
        if(e.CashAmount > 0)
        {
            ShowCashReward(e.CashAmount);
        }
        if(e.DiamondAmount > 0)
        {
            ShowDiamonReard(e.DiamondAmount);
        }
    }

    // private void UpdateRewardUI(LevelConfig currentLevelConfig)
    // {
    //     if(currentLevelConfig == null) return;
    //     if(currentLevelConfig.cashAmount > 0)
    //         ShowCashReward(currentLevelConfig.cashAmount);
    //     if(currentLevelConfig.diamondAmount > 0)
    //         ShowDiamonReard(currentLevelConfig.diamondAmount);
    // }

    private void ShowCashReward(int cashAmount)
    {
        cashAmountTXT.text = $"+{cashAmount}";
    }
    private void ShowDiamonReard(int diamondAmount)
    {
        diamondAmountTXT.text = $"+{diamondAmount}";
    }
}