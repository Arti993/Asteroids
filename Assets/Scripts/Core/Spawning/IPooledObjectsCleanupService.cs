namespace Asteroids.Core.Spawning
{
    public interface IPooledObjectsCleanupService
    {
        void DespawnAllActive();
    }
}
