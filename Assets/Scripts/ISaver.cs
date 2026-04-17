public interface ISaver
{
    void Save(SavePointsData data);
    SavePointsData Load();
}