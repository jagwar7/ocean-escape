

using UnityEngine;


public interface IWeapon
{
    bool CanFire{get;}
    bool IsReloading{get;}
    bool TryFire(Vector3 targetPosition, Transform currentTarget);
}