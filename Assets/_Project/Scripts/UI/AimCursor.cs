using UnityEngine;
using UnityEngine.UI;

public class AimCursor : MonoBehaviour
{
    public static AimCursor Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private RectTransform panel;
    [SerializeField] private Image cursorImage;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(1f, 0.25f, 0.25f, 1f);

    [Header("Detection Settings")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask environmentLayer;
    [Tooltip("Multiplier on the cursor's visual ring radius (1.0 = exact outer ring edge)")]
    [SerializeField] private float radiusMultiplier = 1.0f;
    [SerializeField] private float maxAimDistance = 150f;

    public Transform CurrentTarget { get; private set; }
    public Vector3 AimWorldPoint { get; private set; }

    private RectTransform _rect;
    private Camera _uiCamera;
    private readonly Vector3[] _worldCorners = new Vector3[4];
    private readonly Collider[] _overlapBuffer = new Collider[64];

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _rect = GetComponent<RectTransform>();
        if (cursorImage == null)
            cursorImage = GetComponent<Image>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (panel == null && transform.parent != null)
            panel = transform.parent as RectTransform;

        if (panel != null)
        {
            var canvas = panel.GetComponentInParent<Canvas>();
            if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                _uiCamera = canvas.worldCamera;
        }
    }

    private void Update()
    {
        if (InputManager.Instance == null || panel == null || _rect == null)
            return;

        Vector2 screenAimPos = InputManager.Instance.CrosshairPosition;
        Debug.Log("AIM POSITION");

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(panel, screenAimPos, _uiCamera, out Vector2 local))
        {
            _rect.anchoredPosition = local;
        }

        DetectTargetUnderCursor(screenAimPos);
    }

    private void DetectTargetUnderCursor(Vector2 screenAimPos)
    {
        if (mainCamera == null)
            return;

        float cursorPixelRadius = GetCursorScreenRadius() * radiusMultiplier;
        Ray aimRay = mainCamera.ScreenPointToRay(screenAimPos);

        Vector3 capsuleEnd = aimRay.GetPoint(maxAimDistance);
        int hitCount = Physics.OverlapCapsuleNonAlloc(aimRay.origin, capsuleEnd, 6f, _overlapBuffer, enemyLayer);

        Transform bestTarget = null;
        float bestScreenDist = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider col = _overlapBuffer[i];
            if (col == null) continue;

            Vector3 targetWorldPos = col.bounds.center;
            Vector3 screenPos = mainCamera.WorldToScreenPoint(targetWorldPos);

            if (screenPos.z <= 0f) continue;

            float enemyScreenPadding = GetColliderScreenRadius(col, screenPos.z);
            float distFromCenter = Vector2.Distance(screenAimPos, new Vector2(screenPos.x, screenPos.y));

            if (distFromCenter <= cursorPixelRadius + enemyScreenPadding && distFromCenter < bestScreenDist)
            {
                bestScreenDist = distFromCenter;
                bestTarget = col.transform;
            }
        }

        CurrentTarget = bestTarget;

        if (CurrentTarget != null)
        {
            AimWorldPoint = bestTarget.GetComponent<Collider>().bounds.center;
            if (cursorImage != null) cursorImage.color = lockedColor;
        }
        else
        {
            if (Physics.SphereCast(aimRay, 0.35f, out RaycastHit envHit, maxAimDistance, environmentLayer | enemyLayer))
                AimWorldPoint = envHit.point;
            else
                AimWorldPoint = aimRay.GetPoint(maxAimDistance);

            if (cursorImage != null) cursorImage.color = normalColor;

        }
    }

    private float GetCursorScreenRadius()
    {
        _rect.GetWorldCorners(_worldCorners);
        Vector2 bottomLeft = RectTransformUtility.WorldToScreenPoint(_uiCamera, _worldCorners[0]);
        Vector2 topRight = RectTransformUtility.WorldToScreenPoint(_uiCamera, _worldCorners[2]);
        return Vector2.Distance(bottomLeft, topRight) * 0.35f; // ~0.5 * width of the circular ring
    }

    private float GetColliderScreenRadius(Collider col, float depth)
    {
        float worldRadius = Mathf.Max(col.bounds.extents.x, col.bounds.extents.y);
        float fovRad = mainCamera.fieldOfView * Mathf.Deg2Rad;
        float pixelsPerMeter = (Screen.height * 0.5f) / (depth * Mathf.Tan(fovRad * 0.5f));
        return worldRadius * pixelsPerMeter * 0.75f;
    }
}