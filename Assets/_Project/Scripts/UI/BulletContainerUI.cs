using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class BulletContainer : MonoBehaviour
{
    [SerializeField] private GameObject bulletIconPrefab;
    [SerializeField] private Color bulletLoadedColor;
    [SerializeField] private Color emptyColor = Color.white;

    private List<Image> bulletIcons = new List<Image>();
    private int _bulletUsedIndex = 0;


    void Awake()
    {
        FillWithBulletIcons();
    }


    void OnEnable()
    {
        EventBus.Subscribe<OnBulletFired>(OnBulletFired);
        EventBus.Subscribe<OnWeaponReload>(OnWeaponReload);
    }
    void OnDisable()
    {
        EventBus.Unsubscribe<OnBulletFired>(OnBulletFired);   
        EventBus.Unsubscribe<OnWeaponReload>(OnWeaponReload);
    }


    void FillWithBulletIcons()
    {
        for(int i = 0; i<10; i++)
        {
            GameObject bulletIcon = Instantiate(bulletIconPrefab, transform, false);
            Image bulletImg = bulletIcon.GetComponent<Image>();
            bulletImg.color = bulletLoadedColor;
            bulletIcons.Add(bulletImg);
        }
    }

    private void UseBullet()
    {
        if(_bulletUsedIndex >= bulletIcons.Count) return;
        bulletIcons[_bulletUsedIndex++].color = emptyColor;
    }

    private void RefillBulletIcons()
    {
        foreach(Image img in bulletIcons)
        {
            img.color = bulletLoadedColor;
        }
        _bulletUsedIndex = 0;
    }



    // ------------------------------------------------
    // EVENT BASED ACTIONS
    // ON BULLET FIRED , MAKE BULLET COLOR WHITE
    void OnBulletFired(OnBulletFired e)
    {
        UseBullet();
    }

    // ON WEAPON REALOD, MAKE ALL BULLET COLOR BACK TO
    // LOADED COLOR
    void OnWeaponReload(OnWeaponReload e)
    {
        RefillBulletIcons();
    }
    // ------------------------------------------------

}