using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private float _convergenceDistance = 400f;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private PlayerInput _input;
    private List<IWeapon> _weapons = new List<IWeapon>();
    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _weapons = GetComponentsInChildren<IWeapon>().ToList();
    }
    private void Start()
    {
        WeaponInizialize();
    }
    private void Update()
    {
        if (_input.IsShootHeld )
        {            
            Shoot();
        }
    }
    private void WeaponInizialize()
    {
        foreach (IWeapon weapon in _weapons)
        {
            weapon.Inizialize();
        }
    }
    private void Shoot()
    {
        Vector3 aimPoint = GetAimPoint();
        foreach (IWeapon weapon in _weapons)
        { 
            weapon.Shoot(aimPoint);
        }     

    }
    private Vector3 GetAimPoint()
    {
        Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, _layerMask))
        {
            return hit.point;
        }
        return ray.GetPoint(_convergenceDistance);
    }
}