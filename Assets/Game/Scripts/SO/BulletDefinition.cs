using UnityEngine;
[CreateAssetMenu(fileName ="newBullet",menuName ="Def/Weapon/Bullet")]
public class BulletDefinition : ScriptableObject
{
    public float AttackAmount;
    public GameObject PrefabBullet;
    public float LifeTime;
    public float SpeedProjectile;
    public LayerMask TargetMask;
    public ParticleSystem HitParticle;
}