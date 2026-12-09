using UnityEngine;
[RequireComponent(typeof(Rigidbody), typeof(AsteroidMove), typeof(HealthSystem))]
public class AsteroidControl : MonoBehaviour
{
    [SerializeField] private HealthSystem _healthSystem;
    [SerializeField] private AsteroidMove _asteroidMove;
    [SerializeField] private Rigidbody _rigidbody;
    private int _scorePoint = 0;
    private float _damageCollision = 5f;
    private ParticleSystem _deadParticle;
    private float _hitColdown = 1f;
    private float _hitPerTime = -999f;
    private void Awake()
    {
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody>();
        }
        if (_healthSystem == null)
        {
            _healthSystem = GetComponent<HealthSystem>();
        }
        if (_asteroidMove == null)
        {
            _asteroidMove = GetComponent<AsteroidMove>();
        }
    }

    public void Initialize(MeteoritDefinition meteoritDefinition)
    {
        _scorePoint = meteoritDefinition.ScorePoint;
        _deadParticle = meteoritDefinition.DeadParticle;
        _healthSystem.Initialize(meteoritDefinition.Health);
        _healthSystem.OnDeath += Dead;
        _asteroidMove.Initialize(meteoritDefinition.MinScale, meteoritDefinition.MaxScale, meteoritDefinition.RotationSpeed);
    }
    private void OnDestroy()
    {
        _healthSystem.OnDeath -= Dead;
    }
    private void Dead()
    {
        GameEvents.EnemyKilled(_scorePoint);
        Instantiate(_deadParticle, transform.position, Quaternion.identity);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time - _hitPerTime < _hitColdown)
        {
            return;
        }
        IDamageable damageable = collision.collider.GetComponentInParent<IDamageable>();
        if (damageable == null)
        {
            return;
        }
        HitInfo hitInfo = new HitInfo
        {
            Damage = _damageCollision,
            HitPosition = collision.GetContact(0).point
        };
        damageable.TakeDamage(hitInfo);
        _hitPerTime = Time.time;
    }
}
