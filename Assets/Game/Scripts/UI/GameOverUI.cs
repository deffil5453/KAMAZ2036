using DG.Tweening;
using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup _gameOverPopUp;
    private void Awake()
    {
        _gameOverPopUp.alpha = 0f;
        _gameOverPopUp.blocksRaycasts = false;
    }
    private void Start()
    {
        GameEvents.OnPlayerDied += Show;
    }
    private void OnDestroy()
    {
        GameEvents.OnPlayerDied -= Show;
    }
    private void Show()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        _gameOverPopUp.alpha = 1f;
        _gameOverPopUp.blocksRaycasts = true;
        Time.timeScale = 0f;
    }
}