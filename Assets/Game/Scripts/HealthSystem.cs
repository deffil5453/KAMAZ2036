using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour, IDamageable
{
    [SerializeField] private float _maxHealth;
    public float Currenthealth {  get; private set; }
    public event Action<float, float> OnDamaged;
    public event Action OnDeath;
    public event Action<float, float> OnHealthInizializied;
    private bool _isDead = false;
    private void Awake()
    {
        Currenthealth = _maxHealth;
    }
    private void Start()
    {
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
