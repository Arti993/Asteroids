using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Ship;
using Asteroids.Gameplay.Weapons;
using UnityEngine;

namespace Asteroids.Gameplay.Signals
{
    public class ShipSpawnedSignal
    {
        public ShipSpawnedSignal(
            Transform shipTransform,
            ReactiveMotorShipMovement movement,
            ShipWeaponsController weaponsController,
            Health health)
        {
            ShipTransform = shipTransform;
            Movement = movement;
            WeaponsController = weaponsController;
            Health = health;
        }

        public Transform ShipTransform { get; }
        public ReactiveMotorShipMovement Movement { get; }
        public ShipWeaponsController WeaponsController { get; }
        public Health Health { get; }
    }
}
