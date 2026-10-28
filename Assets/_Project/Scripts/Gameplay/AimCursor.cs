using UnityEngine;

public class AimCursor : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    private RectTransform _rect;
    private Camera _uiCamera;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        if(panel == null && transform.parent != null)
        {
            panel = transform.parent as RectTransform;
        }

        if(panel != null)
        {
            var canvas = panel.GetComponentInParent<Canvas>();
            if(canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                _uiCamera = canvas.worldCamera;
            }
        }
    }


    void Update()
    {
        if(InputManager.Instance == null || panel == null || _rect == null)
            return;

        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(panel, InputManager.Instance.AimPosition, _uiCamera, out Vector2 local))
        {
            _rect.anchoredPosition = local;
        }
    }
}
