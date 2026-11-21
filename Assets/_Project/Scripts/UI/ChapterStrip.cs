using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChapterStrip : MonoBehaviour
{
    [SerializeField] private List<Image> LevelDotsList = new List<Image>();
    [SerializeField] private Color dotColor;

    void OnEnable()
    {
        EventBus.Subscribe<OnLevelLoaded>(HandleLevelChange);
        if(LevelManager.Instance != null)
            ColorizeDots(LevelManager.Instance.CurrentLevel);
    }

    void OnDisable()
    {
        EventBus.Unsubscribe<OnLevelLoaded>(HandleLevelChange);
    }

    void HandleLevelChange(OnLevelLoaded e)
    {
        ColorizeDots(e.CurrentLevelNumber);
    }

    private void ColorizeDots(int currentLevel)
    {
        int levelInChapter = currentLevel % 10;
        for(int i = 0; i<10; i++)
        {
            LevelDotsList[i].color = i < levelInChapter ? dotColor : Color.white;
        }
    }

    
}
