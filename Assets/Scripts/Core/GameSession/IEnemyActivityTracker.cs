using System;

namespace Asteroids.Core.GameSession
{
    public interface IEnemyActivityTracker
    {
        event Action AllEnemiesCleared;

        int ActiveEnemiesCount { get; }

        void RegisterEnemy();

        void UnregisterEnemy();

        void Reset();
    }
}
