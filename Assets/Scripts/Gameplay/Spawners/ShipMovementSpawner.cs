using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Ship;
using UnityEngine;

namespace Asteroids.Gameplay.Spawners
{
    public class ShipMovementSpawner : ISpawner<ReactiveMotorShipMovement>
    {
        private readonly ISpawner<ReactiveMotorShipMovement> _spawner;

        public ShipMovementSpawner(ISpawner<ReactiveMotorShipMovement> spawner)
        {
            _spawner = spawner;
        }

        public ReactiveMotorShipMovement Spawn(Vector3 position, Quaternion rotation, Transform parent)
        {
            return _spawner.Spawn(position, rotation, parent);
        }

        public bool Despawn(ReactiveMotorShipMovement instance)
        {
            return _spawner.Despawn(instance);
        }

        public void DespawnAllActive()
        {
            _spawner.DespawnAllActive();
        }
    }
}
