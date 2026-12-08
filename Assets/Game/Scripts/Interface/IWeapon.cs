
using UnityEngine;

public interface IWeapon 
{
    WeaponGroup WeaponGroup { get; }
    void Shoot(Vector3 aimPoint);
    void Initialize();
}
