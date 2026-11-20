using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GameplayPanel : MonoBehaviour
{
    [SerializeField] private Image actionImage; 
    [SerializeField] private Sprite headshotText;
    [SerializeField] private Sprite reloadingText;

    void Awake()
    {
        if(actionImage != null) actionImage.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        EventBus.Subscribe<OnHeadshot>(OnHeadshot);
        EventBus.Subscribe<OnWeaponReload>(OnWeaponReload);
    }

    void OnDisable()
    {
        EventBus.Unsubscribe<OnHeadshot>(OnHeadshot);
        EventBus.Unsubscribe<OnWeaponReload>(OnWeaponReload);
    }

    private void OnHeadshot(OnHeadshot e)
    {
        if(headshotText != null ) PopupActionImage(headshotText);
    }
    private void OnWeaponReload(OnWeaponReload e)
    {
        if(reloadingText != null) PopupActionImage(reloadingText);
    }

    private void PopupActionImage(Sprite targetSprite)
    {
        actionImage.gameObject.SetActive(true);
        actionImage.sprite = targetSprite;

        actionImage.transform.DOKill();
        actionImage.DOKill();

        actionImage.transform.localScale = Vector3.one * 0.6f;
        actionImage.color = new Color(1f, 1f, 1f, 0f);

        actionImage.DOFade(1f, 0.15f);
        actionImage.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack);

        actionImage.DOFade(0f, 0.3f).SetDelay(0.6f)
            .OnComplete(() => actionImage.gameObject.SetActive(false));
    }
}
