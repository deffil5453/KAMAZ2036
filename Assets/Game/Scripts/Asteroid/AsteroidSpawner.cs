using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _asteroids;
    [SerializeField] private Transform _spawnAsteroid;
    [SerializeField] private int _asteroidAxis = 10;
    [SerializeField] private float _asteroidGridOffset = 300f;
    private void Awake()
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
        Vector3 spawn = _spawnAsteroid.transform.position + new Vector3(x * offset, y * offset, z * offset);
        Instantiate(_asteroids, spawn, Quaternion.identity, transform);
    }
}
