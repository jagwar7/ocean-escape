

using UnityEngine;

[CreateAssetMenu(fileName ="WeaponConfig", menuName ="Ocean Escape/Weapon Config")]
public class WeaponConfig : ScriptableObject
{
    public float Damage = 20f;
    public float FireRate = 0.2f;
    public int MaxAmmo = 5;
    public float ReloadTime = 2f;
    public float BulletSpeed = 50f;
    public float ParticleDuration = 1f;
    public float SFX_Volume = 0.5f;

    public ParticleSystem MuzzleFlashParticle;
    public GameObject BulletPrefab;

    public AudioClip ShotClip;
}