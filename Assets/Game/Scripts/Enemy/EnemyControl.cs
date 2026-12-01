using UnityEngine;

public class EnemyControl : MonoBehaviour
{
    [SerializeField] private HealthSystem _healthSystem;
    [SerializeField] private ParticleSystem _deadParticle;
    private void Start()
    {
        _healthSystem = GetComponent<HealthSystem>();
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
