using TMPro;
using UnityEngine;

public class LevelCompletePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelCompleteTXT;

    void Awake()
    {
        
    }

    void OnEnable()
    {
        if(LevelManager.Instance != null)
            UpdateTextUI(LevelManager.Instance.CurrentLevel);
    }

    void OnDisable()
    {
        
    }

    private void UpdateTextUI(int level)
    {
        if(levelCompleteTXT != null) levelCompleteTXT.text = $"LEVEL {level} COMPLETED";
    }
}