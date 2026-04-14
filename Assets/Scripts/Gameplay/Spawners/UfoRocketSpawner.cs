using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Weapons;
using UnityEngine;

namespace Asteroids.Gameplay.Spawners
{
    public class UfoRocketSpawner : ISpawner<RocketProjectile>
    {
        private readonly ISpawner<RocketProjectile> _spawner;

        public UfoRocketSpawner(ISpawner<RocketProjectile> spawner)
        {
            _spawner = spawner;
        }

        public RocketProjectile Spawn(Vector3 position, Quaternion rotation, Transform parent)
        {
            return _spawner.Spawn(position, rotation, parent);
        }

        public bool Despawn(RocketProjectile instance)
        {
            return _spawner.Despawn(instance);
        }

        public void DespawnAllActive()
        {
            _spawner.DespawnAllActive();
        }
    }
}
