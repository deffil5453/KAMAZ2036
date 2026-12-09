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
    private float _currentRatio = 0f;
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
    
    public void Thrust(float inputMove, bool isBoost = false)
    {
        if (_particleEngine == null)
        {
            return;
        }
        _particleEngine.Visualize(inputMove, isBoost);
    }
}