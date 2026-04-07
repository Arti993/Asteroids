using System;
using Asteroids.Core.GameSession;

namespace Asteroids.Gameplay.Enemies
{
    public class EnemyActivityTracker : IEnemyActivityTracker
    {
        private int _activeEnemiesCount;

        public event Action AllEnemiesCleared;

        public int ActiveEnemiesCount => _activeEnemiesCount;

        public void RegisterEnemy()
        {
            _activeEnemiesCount++;
        }

        public void UnregisterEnemy()
        {
            if (_activeEnemiesCount <= 0)
            {
                _activeEnemiesCount = 0;
                return;
            }

            _activeEnemiesCount--;

            if (_activeEnemiesCount == 0)
            {
                AllEnemiesCleared?.Invoke();
            }
        }

        public void Reset()
        {
            _activeEnemiesCount = 0;
        }
    }
}
