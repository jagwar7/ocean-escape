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



    void OnLevelChange()
    {
        
    }
}