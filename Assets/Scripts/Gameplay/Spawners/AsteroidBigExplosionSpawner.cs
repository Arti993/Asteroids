using Asteroids.Core.Spawning;
using UnityEngine;

namespace Asteroids.Gameplay.Spawners
{
    public class AsteroidBigExplosionSpawner : ISpawner<PooledParticleEffect>
    {
        private readonly ISpawner<PooledParticleEffect> _spawner;

        public AsteroidBigExplosionSpawner(ISpawner<PooledParticleEffect> spawner)
        {
            _spawner = spawner;
        }

        public PooledParticleEffect Spawn(Vector3 position, Quaternion rotation, Transform parent)
        {
            return _spawner.Spawn(position, rotation, parent);
        }

        public bool Despawn(PooledParticleEffect instance)
        {
            return _spawner.Despawn(instance);
        }

        public void DespawnAllActive()
        {
            _spawner.DespawnAllActive();
        }
    }
}
