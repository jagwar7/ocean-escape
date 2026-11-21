

using System;
using UnityEngine;


public interface IWeapon
{
    bool CanFire{get;}
    bool IsReloading{get;}
    public event Action OnReloadStarted;
    bool TryFire(Vector3 targetPosition);
    void AssignOwner(WeaponOwner weaponOwner);
    WeaponOwner weaponOwner {get;}
}