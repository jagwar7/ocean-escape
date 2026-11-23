using TMPro;
using Unity.VisualScripting;
using UnityEngine;


public class LevelBadgePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelNumberText;

    void Awake()
    {
        if(levelNumberText == null)
        {
            levelNumberText = GetComponentInChildren<TextMeshProUGUI>();
        }
    }

    void OnEnable()
    {
        EventBus.Subscribe<OnLevelLoaded>(HandleLevelChange);
        if(LevelManager.Instance != null)
        {
            UpdateLevelBadge(LevelManager.Instance.CurrentLevel);
        }
    }
    void OnDisable()
    {
        EventBus.Unsubscribe<OnLevelLoaded>(HandleLevelChange);
    }

    void HandleLevelChange(OnLevelLoaded e)
    {
        UpdateLevelBadge(e.CurrentLevelNumber);
    }

    void UpdateLevelBadge(int currentLevel)
    {
        if(levelNumberText != null) levelNumberText.SetText(currentLevel.ToString());
    }
}