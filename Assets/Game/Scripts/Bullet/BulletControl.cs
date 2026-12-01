using System.Runtime.CompilerServices;
using UnityEngine;

public class BulletControl : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private LayerMask _targetMask;
    [SerializeField] private float _liveTime;
    [SerializeField]private TrailRenderer _trailRender;
    private float _attack;
    private void OnEnable()
    {
        _trailRender.enabled = true;
        Invoke(nameof(Deactivate), _liveTime);
    }
    private void OnDisable()
    {
        _trailRender.Clear();
    }
    private void Start()
    {
        _trailRender = GetComponent<TrailRenderer>();
    }
    private void Update()
    {
        BulletLive();

    }


    public void Init(float attack)
    {
        _attack = attack;
    }
    private void BulletLive()
    {
        Vector3 prevPosition = transform.position;
        transform.position += _speed * Time.deltaTime * transform.forward;
        float step = Time.deltaTime * _speed;
        if (Physics.Raycast(prevPosition, transform.forward, out RaycastHit hit, step, _targetMask))
        {
            IDamagable damagable = hit.collider.GetComponentInParent<IDamagable>();
            if (damagable != null)
            {
                HitInfo hitInfo = new HitInfo
                {
                    HitPosition = transform.position,
                    Damage = _attack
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
