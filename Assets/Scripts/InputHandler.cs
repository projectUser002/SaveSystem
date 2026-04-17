using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Zenject;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private Button _clickButton;
    [SerializeField] private int _basePointsPerSecond = 10;

    [Inject] private ScoreManager _scoreManager;

    //private bool _isHolding;
    //private float _holdTimer;

    private void Update()
    {
        
    }

    public void OnClick()
    {
        _scoreManager.AddPoints(_basePointsPerSecond);
    }

}