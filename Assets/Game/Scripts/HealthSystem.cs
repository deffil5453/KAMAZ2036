using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour, IDamagable
{
    [SerializeField] private float _currenthealth;
    [SerializeField] private float _maxHealth;
    public event Action<float, float> OnDamaged;
    public event Action OnDeath;
    public event Action<float, float> OnHealthInizializied;
    private void Awake()
    {
        _currenthealth = _maxHealth;
    }
    private void Start()
    {
        OnHealthInizializied?.Invoke(_currenthealth, _maxHealth);
    }
    public void TakeDamage(HitInfo hitInfo)
    {
        _currenthealth -= hitInfo.Damage;
        _currenthealth = Mathf.Clamp(_currenthealth, 0f, _maxHealth);
        OnDamaged?.Invoke(_currenthealth, _maxHealth);

        if (_currenthealth <= 0)
        {
            OnDeath?.Invoke();
            Destroy(gameObject);
        }

    }
}
