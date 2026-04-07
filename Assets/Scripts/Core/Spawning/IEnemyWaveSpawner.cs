using UnityEngine;

namespace Asteroids.Core.Spawning
{
    public interface IEnemyWaveSpawner
    {
        void SpawnWave(Transform shipTransform, int spawnCount, float primaryMoveSpeed, float secondaryMoveSpeed);

        void DespawnAllActive();
    }
}
