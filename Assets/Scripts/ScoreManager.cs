public class ScoreManager
{
    public int CurrentPoints { get; private set; }
    public float CurrentPlayTime { get; private set; }

    public ScoreManager(SavePointsData initialData)
    {
        CurrentPoints = initialData.TotalPoints;
        CurrentPlayTime = initialData.TotalPlayTime;
    }

    public void UpdatePlayTime(float deltaTime)
    {
        CurrentPlayTime += deltaTime;
    }

    public void AddPoints(int points)
    {
        CurrentPoints += points;
    }

    public SavePointsData GetSaveData()
    {
        return new SavePointsData(CurrentPoints, CurrentPlayTime);
    }
}
