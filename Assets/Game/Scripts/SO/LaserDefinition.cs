using UnityEngine;
[CreateAssetMenu(fileName = "newLaser", menuName = "Def/Weapon/Laser")]
public class LaserDefinition : ScriptableObject
{
    public float AttackAmount;
    public float AttackSpeed;
    public float DelayFiring;
    public float LaserDistance = 200f;
    public LayerMask HitLayerMask;
    public AudioClip LaserFireAudioClip;
    public AudioClip LaserReloadAudioClip;
}