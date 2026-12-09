using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour, IDamageable
{
    private float _maxHealth = 100f;
    public float Currenthealth {  get; private set; }
    public event Action<float, float> OnDamaged;
    public event Action OnDeath;
    public event Action<float, float> OnHealthInizializied;
    private bool _isDead = false;
   
    public void Initialize(float healthAmount)
    {
        _maxHealth = healthAmount;
        Currenthealth = _maxHealth;
        OnHealthInizializied?.Invoke(Currenthealth, _maxHealth);
    }
    public void TakeDamage(HitInfo hitInfo)
    {
        if (_isDead)
        {
            return;
        }
        Currenthealth -= hitInfo.Damage;
        Currenthealth = Mathf.Clamp(Currenthealth, 0f, _maxHealth);
        OnDamaged?.Invoke(Currenthealth, _maxHealth);

        if (Currenthealth <= 0)
        {
            _isDead = true;
            OnDeath?.Invoke();
            Dead();
        }

    }
    private void Dead()
    {
        Destroy(gameObject);
    }
}