using UnityEngine;
using System.IO;

public class JSONSaver : ISaver
{
    private readonly string _savePath = Application.persistentDataPath + "/clicker_save.json";

    public void Save(SavePointsData data)
    {
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(_savePath, json);
        Debug.Log($"Данные сохранены в JSON: {_savePath}");
    }

    public SavePointsData Load()
    {
        if (File.Exists(_savePath))
        {
            string json = File.ReadAllText(_savePath);
            SavePointsData data = JsonUtility.FromJson<SavePointsData>(json);
            Debug.Log($"Данные загружены из JSON. Очки: {data.TotalPoints}, Время: {data.TotalPlayTime}");
            return data;
        }
        else
        {
            Debug.Log("Файл сохранения не найден");
            return new SavePointsData();
        }
    }
}