using UnityEngine;

public class EnemyControl : MonoBehaviour
{
    [SerializeField] private HealthSystem _healthSystem;
    [SerializeField] private AsteroidMove _asteroidMove;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private ParticleSystem _deadParticle;
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();

        _healthSystem = GetComponent<HealthSystem>();
    }
    private void Start()
    {
        _healthSystem.OnDeath += Dead;
    }

    private void OnDestroy()
    {
        _healthSystem.OnDeath -= Dead;
    }
    private void Dead()
    {
        Instantiate(_deadParticle, transform.position, Quaternion.identity);
    }

}
