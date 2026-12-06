using UnityEngine;
[CreateAssetMenu(fileName = "newMeteorit", menuName = "Def/Enemy/Wave/Meteorit")]
public class MeteoritWaveDefinition : ScriptableObject
{
    public GameObject Asteroids;
    public int AsteroidsPerAxis = 10;
    public float AsteroidGridOffset = 300f;
    public float SaveRadius = 100f;
}
