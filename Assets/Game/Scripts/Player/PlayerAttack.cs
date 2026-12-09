using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public enum WeaponGroup
{
    Primary,
    Secondary,
}
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    private float _convergenceDistance = 400f;
    private LayerMask _targetLayerMask;
    [SerializeField] private IWeaponInput _input;
    private List<IWeapon> _weapons = new List<IWeapon>();
    private void Awake()
    {
        _input = GetComponent<IWeaponInput>();
        _weapons = GetComponentsInChildren<IWeapon>().ToList();
    }
    private void Start()
    {
        WeaponInitialize();
    }
    public void Initialize(float convergenceDistance, LayerMask targetLayerMask)
    {
        _convergenceDistance = convergenceDistance;
        _targetLayerMask = targetLayerMask;
    }
    private void Update()
    {
        if (_input.IsPrimaryShootHeld)
        {
            Fire(WeaponGroup.Primary);
        }
        if (_input.IsSecondaryShootHeld)
        {
            Fire(WeaponGroup.Secondary);
        }
    }
    private void WeaponInitialize()
    {
        foreach (IWeapon weapon in _weapons)
        {
            weapon.Initialize();
        }
    }
    private void Fire(WeaponGroup weaponGroup)
    {
        Vector3 aimPoint = GetAimPoint();
        foreach (IWeapon weapon in _weapons)
        {
            if (weapon.WeaponGroup == weaponGroup)
            {
                weapon.Shoot(aimPoint);
            }
        }

    }
    private Vector3 GetAimPoint()
    {
        Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, _targetLayerMask))
        {
            return hit.point;
        }
        return ray.GetPoint(_convergenceDistance);
    }
}