namespace Asteroids.Core.Services.PlayerRecordService
{
    public interface IPlayerRecordService
    {
        int GetRecord();
        bool TryUpdateRecord(int score);
    }
}
