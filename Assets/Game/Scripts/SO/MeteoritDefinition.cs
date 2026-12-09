using UnityEngine;
[CreateAssetMenu(fileName = "newMeteorit", menuName = "Def/Enemy/Meteorit")]
public class MeteoritDefinition : ScriptableObject
{
    public float Health;
    public float MinScale = 1f;
    public float MaxScale = 3f;
    public float RotationSpeed = 100f;
    public int ScorePoint = 10;
    public AudioClip DeadAudioClip;
    public ParticleSystem DeadParticle;
}