using System.Linq;
using UnityEngine;

public class EngineEffect : MonoBehaviour
{
    [SerializeField] private GameObject _partyclePrefab;
    [SerializeField] private Transform[] _spawnPosition;
    private ParticleSystem[] _particles;
    private bool _moving = false;
    private void Start()
    {
        _particles = new ParticleSystem[_spawnPosition.Length];
        for (int i = 0; i < _spawnPosition.Length; i++)
        {
            GameObject particle = Instantiate(_partyclePrefab, _spawnPosition[i]);
            particle.transform.localPosition = Vector3.zero;
            particle.transform.localRotation = Quaternion.identity;
            _particles[i] = particle.GetComponent<ParticleSystem>();
            _particles[i].Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
    private void Update()
    {
        if (_particles == null)
        {
            return;
        }
        if (Input.GetAxis("Vertical")>0.01f)
        {
            _moving = true;
        }
        else
        {
            _moving= false;
        }

        for (int i = 0; i < _particles.Length; i++)
        {
            if (_moving)
            {
                _particles[i].Play();
            }
            else
            {
                _particles[i].Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
    public void SetEngineEffectsSpawnPositions(Transform[] position)
    {
        _spawnPosition = position;
    }
}
