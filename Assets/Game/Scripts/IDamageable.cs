using UnityEngine;
public struct HitInfo
{
    public Vector3 HitPosition;
    public float Damage;
}
public interface IDamageable
{
    void TakeDamage(HitInfo hitInfo);
}