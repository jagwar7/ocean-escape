using UnityEngine;

[CreateAssetMenu(fileName = "PirateConfig", menuName = "Ocean Escape/Pirate Config")]
public class PirateConfig : ScriptableObject
{
    [SerializeField] private float _idleDuration;
    [SerializeField] private float _shootingDuration;
    [SerializeField] private float _fireRate;
    public AudioClip _deathSFX;
    public GameObject WeaponPrefab;


    public float IdleDuration => _idleDuration;
    public float ShootingDuration => _shootingDuration;
    public float FireRate => _fireRate;
}