using System;
using UnityEditor.AdaptivePerformance.Editor;
using UnityEngine;
[Serializable]
public class ParticleEngine
{
    public ParticleSystem ParticleSystem;
    public float MinParticle = 0f;
    public float MaxParticle = 100f;
    public float Smoothing = 1.3f;
    public float BoostLengthMultiplier = 1f;
    public float MinBoostMultiplier = 1f;
    public float MaxBoostMultiplier = 2f;
    private float _currentRatio;
    public void Visualize(float inputMove, bool isBoost = false)
    {
        if (ParticleSystem == null)
        {
            return;
        }
        if (isBoost)
        {
            BoostLengthMultiplier = MaxBoostMultiplier;
        }
        else
        {
            BoostLengthMultiplier = MinBoostMultiplier;
        }
        ParticleSystem.EmissionModule emission = ParticleSystem.emission;
        float targetInput = Mathf.Clamp01(inputMove);
        _currentRatio = Mathf.Lerp(_currentRatio,targetInput, Smoothing);
        emission.rateOverTime = Mathf.Max(MaxParticle * _currentRatio * BoostLengthMultiplier, MinParticle);
    }

}   
public class Engine : MonoBehaviour
{
    [SerializeField] private ParticleEngine _particleEngine;
    //[SerializeField] private PlayerInput _playerInput;
    //private bool _moving = false;
    //private void Awake()
    //{
    //    _playerInput = GetComponent<PlayerInput>();
    //}
    //private void Start()
    //{
    //    _particles = new ParticleSystem[_spawnPosition.Length];
    //    for (int i = 0; i < _spawnPosition.Length; i++)
    //    {
    //        GameObject particle = Instantiate(_partyclePrefab, _spawnPosition[i]);
    //        particle.transform.localPosition = Vector3.zero;
    //        particle.transform.localRotation = Quaternion.identity;
    //        _particles[i] = particle.GetComponent<ParticleSystem>();
    //        _particles[i].Stop(true, ParticleSystemStopBehavior.StopEmitting);
    //    }
    //}
    //private void Update()
    //{
    //    if (_particles == null)
    //    {
    //        return;
    //    }
    //    if (_playerInput.VerticalInput > 0.01f)
    //    {
    //        _moving = true;
    //    }
    //    else
    //    {
    //        _moving = false;
    //    }

    //    for (int i = 0; i < _particles.Length; i++)
    //    {
    //        if (_moving)
    //        {
    //            _particles[i].Play();
    //        }
    //        else
    //        {
    //            _particles[i].Stop(true, ParticleSystemStopBehavior.StopEmitting);
    //        }
    //    }
    //}
    public void Thrust(float inputMove, bool isBoost = false)
    {
        _particleEngine.Visualize(inputMove, isBoost);
    }
}
