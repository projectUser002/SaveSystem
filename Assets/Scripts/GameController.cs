using UnityEngine;
using Zenject;

public class GameController : MonoBehaviour
{
    [Inject] private ScoreManager _scoreManager;
    [Inject] private ISaver _saver;

    private void Start()
    {
        SavePointsData loadedData = _saver.Load();
        Debug.Log($"Игра начата. Очки: {_scoreManager.CurrentPoints}, Время: {_scoreManager.CurrentPlayTime}");
    }

    private void Update()
    {
        _scoreManager.UpdatePlayTime(Time.deltaTime);
    }

    public void ManualSave()
    {
        SavePointsData currentData = _scoreManager.GetSaveData();
        _saver.Save(currentData);
        Debug.Log("Ручное сохранение выполнено.");
    }

    private void OnApplicationQuit()
    {
        ManualSave();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            ManualSave();
        }
    }
}