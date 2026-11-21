using TMPro;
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
        EventBus.Subscribe<OnLevelLoaded>(OnLevelChange);
    }
    void OnDisable()
    {
        EventBus.Unsubscribe<OnLevelLoaded>(OnLevelChange);
    }


    void OnLevelChange(OnLevelLoaded e)
    {
        Debug.Log($"<color=green> LEVEL IS UPDATED ON TEXT : {e.CurrentLevelNumber}</color>");
        if(levelNumberText != null) levelNumberText.SetText(e.CurrentLevelNumber.ToString());
        Debug.Log($"Text now reads: {levelNumberText.text} on {levelNumberText.gameObject.name}, active: {levelNumberText.gameObject.activeInHierarchy}");

    }
}