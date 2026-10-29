using UnityEngine;



// ca-app-pub-3872675585568708~8760517680
// ca-app-pub-3872675585568708/1553991830


[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
   private RectTransform _rect;
   private Rect _lastSafeArea;
   private int _lastWidth;
   private int _lastHeight;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if(Screen.safeArea != _lastSafeArea
            || Screen.width != _lastWidth
            || Screen.height != _lastHeight
        )
        {
            ApplySafeArea();
        }
    }

    private void ApplySafeArea()
    {
        if(Screen.width <= 0 || Screen.height <= 0)
            return;
        Rect safe = Screen.safeArea;
        _lastSafeArea = safe;
        _lastWidth = Screen.width;
        _lastHeight = Screen.height;

        if(safe.width <= 0f || safe.height <= 0f)
            safe = new Rect(0, 0, Screen.width, Screen.height);

        _rect.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
        _rect.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
        _rect.offsetMin = Vector2.zero;
        _rect.offsetMax = Vector2.zero;
    }
}
