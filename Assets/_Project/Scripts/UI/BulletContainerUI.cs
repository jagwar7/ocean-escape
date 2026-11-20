using UnityEngine;
using UnityEngine.UI;


public class BulletContainer : MonoBehaviour
{
    [SerializeField] private GameObject bulletIconPrefab;
    [SerializeField] private Color bulletIconColor;


    void Awake()
    {
        FillWithBulletIcons();
    }

    void FillWithBulletIcons()
    {
        for(int i = 0; i<10; i++)
        {
            GameObject bulletIcon = Instantiate(bulletIconPrefab, transform, false);
            bulletIcon.GetComponent<Image>().color = bulletIconColor;
        }
    }
}