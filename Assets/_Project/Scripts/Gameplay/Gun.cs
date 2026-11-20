using System;
using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour, IWeapon
{
    [Header("Weapon Data")]
    public WeaponConfig Config;
    public Transform MuzzlePoint;
    [SerializeField] private Transform muzzleFlashHolder;
    [SerializeField] private AudioClip weaponReloadSFX;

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






    // ----------------------------------------------------------------------------------------------------
    /// <summary>
    /// ---- ATTEMPT FIRE -----
    /// </summary>
    /// <param name="targetPosition"></param>
    /// <returns></returns>
    public bool TryFire(Vector3 targetPosition, Transform currentTarget)
    {
        if (Config == null || MuzzlePoint == null || !CanFire) return false;
        if (lastFireTime + Config.FireRate > Time.time) return false;

        lastFireTime = Time.time;
        currentAmmo--;                  // 1: REDUCE AMMO
        SpawnBullet(targetPosition, currentTarget);    // 2: SPAWN BULLET
        SpawnParticle();                // 3: SPAWN PARTICLE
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
            AudioManager.Instance.PlaySFX(weaponReloadSFX, 0.15f);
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
        if (Config.MuzzleFlashParticle == null || MuzzlePoint == null) return false;
        ParticleSystem muzzleFlash = Instantiate(Config.MuzzleFlashParticle, muzzleFlashHolder);
        muzzleFlash.transform.localPosition = Vector3.zero;
        muzzleFlash.transform.localRotation = Quaternion.identity;
        Destroy(muzzleFlash.gameObject, Config.ParticleDuration);
        return true;
        
    }

    public bool PlayFireSound()
    {
        if(AudioManager.Instance == null || Config.ShotClip == null) return false;
        AudioManager.Instance.PlaySFX(Config.ShotClip);
        return true;
    }

    public void SpawnBullet(Vector3 targetPosition, Transform currentTarget)
    {
        if (Config.BulletPrefab == null) return;
        GameObject bullet = Instantiate(Config.BulletPrefab, MuzzlePoint.position, MuzzlePoint.rotation);
        bullet.GetComponent<Bullet>().Init(targetPosition, Config.BulletSpeed, Config.Damage, currentTarget);
    }
    // ----------------------------------------------------------------------------------------------------

}
