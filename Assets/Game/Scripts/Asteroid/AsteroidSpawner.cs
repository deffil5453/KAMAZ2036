using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField] private MeteoritWaveDefinition _meteoritWaveDefinition;
    private GameObject _asteroids;
    [SerializeField] private Transform _spawnAsteroid;
    private int _asteroidAxis = 10;
    private float _asteroidGridOffset = 300f;
    private float _saveRadius;
    private void Awake()
    {
        _asteroids = _meteoritWaveDefinition.Asteroids;
        _asteroidAxis = _meteoritWaveDefinition.AsteroidsPerAxis;
        _asteroidGridOffset = _meteoritWaveDefinition.AsteroidGridOffset;
        _saveRadius=_meteoritWaveDefinition.SaveRadius;
    }
    private void Start()
    {        
        SpawnAsteroid();
    }
    private void SpawnAsteroid()
    {
        for (int i = 0; i < _asteroidAxis; i++)
        {
            for (int j = 0; j < _asteroidAxis; j++)
            {
                for (int k = 0; k < _asteroidAxis; k++)
                {
                    Spawn(i, j, k);
                }
            }
        }
    }
    private void Spawn(int x, int y, int z)
    {
        float offset = Random.Range(-_asteroidGridOffset, _asteroidGridOffset);
        Vector3 spawn = _spawnAsteroid.transform.position + new Vector3(x * offset + AsteroidSaveOffset(), y * offset + AsteroidSaveOffset(), z * offset + AsteroidSaveOffset());
        Instantiate(_asteroids, spawn, Quaternion.identity, transform);
    }
    private float AsteroidSaveOffset()
    {
        return Random.Range(-_saveRadius/ Random.Range(1, 4), _saveRadius/Random.Range(1, 4));
    }
}
