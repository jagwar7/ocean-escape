using System;
using System.Collections;
using Unity.InferenceEngine;
using UnityEngine;

public class Gun : MonoBehaviour, IWeapon
{
    [Header("Weapon Data")]
    public WeaponConfig Config;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Transform muzzleFlashHolder;
    [SerializeField] private AudioClip weaponReloadSFX;
    [SerializeField] private LayerMask playerBulletLayers;
    [SerializeField] private LayerMask enemyBulletLayers;
    public WeaponOwner weaponOwner{get; private set;}

    public bool CanFire => currentAmmo > 0 && !IsReloading;
    public bool IsReloading => isReloading;

    public event Action OnFired;
    public event Action OnReloadStarted;
    public event Action OnReloadFinished;

    private int currentAmmo;
    private bool isReloading;
    private float lastFireTime;




    private void Awake()
    {
        if (Config == null)
        {
            Debug.Log("No weapon data exist");
            return;
        }
        currentAmmo = Config.MaxAmmo;
        lastFireTime = Time.time;
    }



    public void AssignOwner(WeaponOwner weaponOwner)
    {
        this.weaponOwner = weaponOwner;
    }


    // ----------------------------------------------------------------------------------------------------
    /// <summary>
    /// ---- ATTEMPT FIRE -----
    /// </summary>
    /// <param name="targetPosition"></param>
    /// <returns></returns>
    public bool TryFire(Vector3 targetPosition)
    {
        if (Config == null || muzzlePoint == null || !CanFire) return false;
        if (lastFireTime + Config.FireRate > Time.time) return false;

        lastFireTime = Time.time;
        currentAmmo--;                                  // 1: REDUCE AMMO
        SpawnBullet(targetPosition);    // 2: SPAWN BULLET
        SpawnParticle();            // 3: SPAWN PARTICLE
        PlayFireSound();                // 4: PLAY AUDIO CLIP
        OnFired?.Invoke();              // 5: BROADCAST FIRED
        if (currentAmmo <= 0) StartReload();
        return true;
    }
    // ----------------------------------------------------------------------------------------------------







    // ----------------------------------------------------------------------------------------------------
    /// <summary>
    /// ---- REALOAD FUNCTIONALITITES -----
    /// </summary>
    public void StartReload()
    {
        if (Config == null || IsReloading || currentAmmo >= Config.MaxAmmo) return;
        StartCoroutine(ReloadCoroutine());
    }


    // CREATING REALOD DELAY 
    private IEnumerator ReloadCoroutine()
    {
        if(weaponReloadSFX != null)
        {
            AudioManager.Instance.PlaySFX(weaponReloadSFX, 0.5f);
        }
        isReloading = true;
        OnReloadStarted?.Invoke();
        yield return new WaitForSeconds(Config.ReloadTime);
        currentAmmo = Config.MaxAmmo;
        isReloading = false;
        OnReloadFinished?.Invoke();
    }
    // ----------------------------------------------------------------------------------------------------





    // ----------------------------------------------------------------------------------------------------
    /// <summary>
    /// ----- SPAWN WEAPON UTILS ------
    ///  SPAWN NECESSRY THINGS, LIKE FLASH, SOUND, BULLET 
    /// </summary>
    public bool SpawnParticle()
    {
        if (Config.MuzzleFlashParticle == null || muzzlePoint == null) return false;
        ParticleSystem muzzleFlash = Instantiate(Config.MuzzleFlashParticle, muzzleFlashHolder);
        muzzleFlash.transform.localPosition = Vector3.zero;
        muzzleFlash.transform.localRotation = Quaternion.identity;
        Destroy(muzzleFlash.gameObject, Config.ParticleDuration);
        return true;
        
    }
    // ----------------------------------------------------------------------------------------------------







    // ----------------------------------------------------------------------------------------------------
    public bool PlayFireSound()
    {
        if(AudioManager.Instance == null || Config.ShotClip == null) return false;
        AudioManager.Instance.PlaySFX(Config.ShotClip, Config.SFX_Volume);
        return true;
    }
    // ----------------------------------------------------------------------------------------------------







    // ----------------------------------------------------------------------------------------------------
    public bool SpawnBullet(Vector3 targetPosition)
    {
        if (Config.BulletPrefab == null) return false;
        if(PoolManager.Instance == null) return false;

        Bullet bullet = PoolManager.Instance.GetBullet();
        if(bullet == null) return false;

        bullet.transform.position = muzzlePoint.transform.position;
        bullet.transform.rotation = muzzlePoint.transform.rotation;

        bullet.Init(targetPosition, Config.BulletSpeed, Config.Damage, 
                    weaponOwner == WeaponOwner.Player ? playerBulletLayers : enemyBulletLayers );

        return true;
    }
    // ----------------------------------------------------------------------------------------------------






    // ----------------------------------------------------------------------------------------------------
    private void AddBulletLayers(Layer mask)
    {
        
    }
}
    