[System.Serializable]
public class SavePointsData
{
    public int TotalPoints;
    public float TotalPlayTime;

    public SavePointsData()
    {
        TotalPoints = 0;
        TotalPlayTime = 0f;
    }

    public SavePointsData(int points, float time)
    {
        TotalPoints = points;
        TotalPlayTime = time;
    }
}