using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] _asteroids;
    private void Awake()
    {
        SpawnAsteroid();
    }
    private void SpawnAsteroid()
    {
        for (int x = 0; x < _asteroids.Length; x++)
        {
            for (int y = 0; y < _asteroids.Length; y++)
            {
                for (int z = 0; z < _asteroids.Length; z++)
                {

                }
            }
        }
    }
}
