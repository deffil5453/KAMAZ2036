using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUISystem : MonoBehaviour
{
    [Header("Настройки шлейфа:")]
    [Header("Шлейф хп")]
    [SerializeField] private Image _healthDelayFill;
    [Header("Продолжительность шлейфа")]
    [SerializeField] private float _delayDuration;
    [Header("Полоска хп")]
    [SerializeField] private Image _healthFill;
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private HealthSystem _health;
    [SerializeField] private Image _imageHealthColor;
    [SerializeField] private Color _fullHealthColor = new Color(0f, 1f, 1f);
    [SerializeField] private Color _mediumHealthColor = new Color(1f, 0f, 1f);
    [SerializeField] private Color _lowHealthColor = new Color(1f, 0f, 0.25f);
    private int _displayedHealth; // То, что сейчас отображается (для анимации)
    private Tween _healthTween;
    private Tween _delayTween;// Ссылка на активный твин, чтобы убивать старый

    private void OnEnable()
    {
        _imageHealthColor.color = _fullHealthColor;
        _health.OnDamaged += UpdateUI;
        _health.OnHealthInizializied += UpdateUI;
        _health.OnDeath += Dead;
    }
    private void OnDisable()
    {
        _health.OnDamaged -= UpdateUI;
        _health.OnHealthInizializied -= UpdateUI;
        _health.OnDeath -= Dead;
        _healthTween?.Kill();
        _delayTween?.Kill();
    }
    private void Dead()
    {
        gameObject.SetActive(false);
    }
    private void UpdateUI(float currentHealth, float maxHealth)
    {
        _healthTween?.Kill();
        float percentage = Mathf.Clamp01(currentHealth / maxHealth);
        _healthTween = DOTween.To(
            () => _displayedHealth,
            x =>
            {
                _displayedHealth = Mathf.FloorToInt(x);
                _healthText.text = _displayedHealth.ToString();
                _healthFill.fillAmount = Mathf.Clamp01(x / maxHealth);
            },
            currentHealth,
            0.4f
        ).SetEase(Ease.OutCubic); // Плавное замедление в конце
        Color newColor = GetHealthColor(percentage);
        _imageHealthColor.DOColor(newColor, 0.4f);
        _delayTween = _healthDelayFill.DOFillAmount(percentage, _delayDuration);

    }
    private Color GetHealthColor(float percentage)
    {
        if (percentage > 0.5f)
        {
            return Color.Lerp(_mediumHealthColor, _fullHealthColor, (percentage - 0.5f) * 2f);
        }
        else
        {
            return Color.Lerp(_lowHealthColor, _mediumHealthColor, percentage * 2f);
        }
    }
}