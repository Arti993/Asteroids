namespace Asteroids.Core.Services.GameConfig
{
    public interface IMainMenuPoolCleanupPolicy
    {
        bool ConsumeDespawnPooledObjectsForThisMainMenuEntry();
    }
}
