using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Enemies.Asteroids;
using UnityEngine;

namespace Asteroids.Gameplay.Spawners
{
    public class AsteroidBigSpawner : ISpawner<AsteroidMovement>
    {
        private readonly ISpawner<AsteroidMovement> _spawner;

        public AsteroidBigSpawner(ISpawner<AsteroidMovement> spawner)
        {
            _spawner = spawner;
        }

        public AsteroidMovement Spawn(Vector3 position, Quaternion rotation, Transform parent)
        {
            return _spawner.Spawn(position, rotation, parent);
        }

        public bool Despawn(AsteroidMovement instance)
        {
            return _spawner.Despawn(instance);
        }

        public void DespawnAllActive()
        {
            _spawner.DespawnAllActive();
        }
    }
}
