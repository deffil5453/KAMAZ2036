using System.Runtime.CompilerServices;
using UnityEngine;

public class BulletControl : MonoBehaviour
{
    private BulletDefinition _bulletDefinition;
    //[SerializeField] private LayerMask _targetMask;
    [SerializeField]private TrailRenderer _trailRender;
  
    private void Awake()
    {
        _trailRender = GetComponent<TrailRenderer>();
    }
    private void OnEnable()
    {
        
        _trailRender.enabled = true;
        
    }
    private void Update()
    {
        BulletLive();
    }

    private void OnDisable()
    {
        _trailRender.Clear();
    }

    public void Init(BulletDefinition bulletDefinition)
    {
        _bulletDefinition = bulletDefinition;
        //_speed = bulletDefinition.SpeedProjectile;
        //_attack = bulletDefinition.AttackAmount;
        //_liveTime = bulletDefinition.LifeTime;
        //_targetMask = bulletDefinition.TargetMask;
        Invoke(nameof(Deactivate), _bulletDefinition.LifeTime);
    }
    private void BulletLive()
    {
        Vector3 prevPosition = transform.position;
        float step = Time.deltaTime * _bulletDefinition.SpeedProjectile;
        transform.position += step * transform.forward;
        if (Physics.Raycast(prevPosition, transform.forward, out RaycastHit hit, step, _bulletDefinition.TargetMask))
        {
            IDamageable damagable = hit.collider.GetComponentInParent<IDamageable>();
            if (damagable != null)
            {
                HitInfo hitInfo = new HitInfo
                {
                    HitPosition = hit.point,
                    Damage = _bulletDefinition.AttackAmount
                };
                damagable.TakeDamage(hitInfo);
            }
            Deactivate();
        }
    }

    private void Deactivate()
    {
        _trailRender.enabled = false;
        BulletPool.Instance.DisableBullet(gameObject);
    }
}
