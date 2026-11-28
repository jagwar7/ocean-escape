using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    [Header("BULLET OBJECTS CONFIGURATIONS")]
    private Queue<Bullet> bulletQueue = new Queue<Bullet>();
    [SerializeField] private Bullet bulletPrefab;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // FILL UP
        FillQueueWithBullets();
    }


    // -----------------------------------------------------------
    public Bullet GetBullet()
    {
        // IF NO BULLET THEN ---> CREATE A NEW ONE
        if (bulletQueue.Count == 0)
        {
            return Instantiate(bulletPrefab);
        }
        Bullet bullet = bulletQueue.Dequeue();
        bullet.gameObject.SetActive(true);
        return bullet;
    }
    // -----------------------------------------------------------




    // -----------------------------------------------------------
    public void ReturnBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
        bulletQueue.Enqueue(bullet);
    }
    // -----------------------------------------------------------





    // -----------------------------------------------------------
    private void FillQueueWithBullets()
    {
        if(bulletPrefab == null) return;
        for(int i = 0; i<60; i++)
        {
            Bullet bullet = Instantiate(bulletPrefab);
            bullet.gameObject.SetActive(false);
            bulletQueue.Enqueue(bullet);
        }
    }
    // -----------------------------------------------------------

}
