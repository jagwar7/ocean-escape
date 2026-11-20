
using UnityEngine;
using UnityEngine.UI;


public class AimCrosshair : MonoBehaviour
{
    public static AimCrosshair Instance {get; private set;}

    [Header("UI References")]
    [SerializeField] private Image crosshairImage;
    [SerializeField] private Color defaultColor;
    [SerializeField] private Color detectColor;
    [SerializeField] private Color hitColor;

    [Header("Detection Settings")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask enmeyLayer;
    [SerializeField] private LayerMask environmentLayer;

    private Vector3 hitPoint = Vector3.zero;
    private Transform currentHitTarget = null;


    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }
        Instance = this;

        if(mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        if(InputManager.Instance == null || mainCamera == null || crosshairImage == null) return;

        Vector2 crosshairPoint = InputManager.Instance.CrosshairPosition;
        crosshairImage.rectTransform.position = crosshairPoint;

        Ray ray = mainCamera.ScreenPointToRay(crosshairPoint);
        LayerMask detectionMask = enmeyLayer | environmentLayer;


        if(Physics.Raycast(ray, out RaycastHit hitInfo, 300f, detectionMask))
        {
            // IF ENVIRONMENT ---> WHITE COLOR
            if(IsInMask(hitInfo.collider.gameObject, enmeyLayer))
            {
                UpdateColor(TargetColor.Red);
            }
            else
            {
                UpdateColor(TargetColor.White);
            }
            hitPoint = hitInfo.point;
            currentHitTarget = hitInfo.collider.gameObject.transform;
        }
        else
        {
            UpdateColor(TargetColor.White);
            if(new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance))
            {
                hitPoint = ray.GetPoint(distance);
            }
        }
    }


    public void UpdateColor(TargetColor color)
    {
        switch (color)
        {
            case TargetColor.Red:
                crosshairImage.color = hitColor;
                break;
            case TargetColor.Green:
                crosshairImage.color = detectColor;
                break;
            default:
                crosshairImage.color = defaultColor;
                break;

        }
    }


    private bool IsInMask(GameObject gameObject, LayerMask layerMask)
    {
        return (layerMask.value & (1 << gameObject.layer)) != 0;
    }

    public Vector3 GetHitPoint()
    {
        return hitPoint;
    }


}