using DG.Tweening;
using TMPro;
using UnityEngine;

public class UIScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textScore;
    [SerializeField] private float _duration = 1f;
    private int _scoreAmount = 0;
    private int _displayedScore = 0;
    private Tween _tweenScore;
    private void Start()
    {
        GameEvents.OnKillEnemy += AddScore;
    }
    private void OnDestroy()
    {
        GameEvents.OnKillEnemy -= AddScore;
    }
    private void AddScore(int amount)
    {
        _scoreAmount += amount;
        _tweenScore?.Kill();
        _tweenScore = DOTween.To(() => _displayedScore, x =>
        {
            _displayedScore = x;
            _textScore.text = $"Score: {_displayedScore}";
        }, _scoreAmount, _duration);
    }
}