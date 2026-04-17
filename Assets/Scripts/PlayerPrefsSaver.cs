using UnityEngine;

public class PlayerPrefsSaver : ISaver
{
    private const string POINTS_KEY = "PlayerPoints";
    private const string TIME_KEY = "PlayerTime";

    public void Save(SavePointsData data)
    {
        PlayerPrefs.SetInt(POINTS_KEY, data.TotalPoints);
        PlayerPrefs.SetFloat(TIME_KEY, data.TotalPlayTime);
        PlayerPrefs.Save();
        Debug.Log($"Данные сохранены в PlayerPrefs. Очки: {data.TotalPoints}, Время: {data.TotalPlayTime}");
    }

    public SavePointsData Load()
    {
        int points = PlayerPrefs.GetInt(POINTS_KEY, 0);
        float time = PlayerPrefs.GetFloat(TIME_KEY, 0f);
        Debug.Log($"Данные загружены из PlayerPrefs. Очки: {points}, Время: {time}");
        return new SavePointsData(points, time);
    }
}