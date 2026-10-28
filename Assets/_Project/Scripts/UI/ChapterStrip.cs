using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChapterStrip : MonoBehaviour
{
    [SerializeField] private List<Image> LevelDotsList = new List<Image>();
    [SerializeField] private Color dotColor;

    void OnEnable()
    {
        ColorDots(); // COLOR ALL THE DOTS OF STRIP
    }

    private void ColorDots()
    {
        if (LevelManager.Instance == null) return;

        int completedInChapter = LevelManager.Instance.CompletedLevelCount % 10;

        for (int i = 0; i < 6; i++)
            LevelDotsList[i].color = (i < completedInChapter) ? dotColor : Color.white;
    }

    
}
