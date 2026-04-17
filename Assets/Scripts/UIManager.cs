using UnityEngine;
using TMPro;
using Zenject;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _timerText;

    [Inject] private ScoreManager _scoreManager;

    private void Update()
    {
        if (_scoreManager != null)
        {
            _scoreText.text = $"{_scoreManager.CurrentPoints}";
            _timerText.text = $"Время: {_scoreManager.CurrentPlayTime:F1}";
        }
    }
}