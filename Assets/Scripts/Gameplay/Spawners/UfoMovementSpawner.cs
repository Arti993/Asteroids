using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Enemies.Ufos;
using UnityEngine;

namespace Asteroids.Gameplay.Spawners
{
    public class UfoMovementSpawner : ISpawner<UfoMovement>
    {
        private readonly ISpawner<UfoMovement> _spawner;

        public UfoMovementSpawner(ISpawner<UfoMovement> spawner)
        {
            _spawner = spawner;
        }

        public UfoMovement Spawn(Vector3 position, Quaternion rotation, Transform parent)
        {
            return _spawner.Spawn(position, rotation, parent);
        }

        public bool Despawn(UfoMovement instance)
        {
            return _spawner.Despawn(instance);
        }

        public void DespawnAllActive()
        {
            _spawner.DespawnAllActive();
        }
    }
}
