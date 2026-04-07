using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Signals;
using Asteroids.Gameplay.Weapons;
using Asteroids.Data;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Ship
{
    public class ShipSpawner : ISpawner<ReactiveMotorShipMovement>
    {
        private readonly ShipConfig _shipConfig;
        private readonly SignalBus _signalBus;
        private readonly ISpawner<ReactiveMotorShipMovement> _movementSpawner;
        private ReactiveMotorShipMovement _activeMovement;

        public ShipSpawner(
            ShipConfig shipConfig,
            SignalBus signalBus,
            [Inject(Id = SpawnerId.ShipMovementPrefab)] ISpawner<ReactiveMotorShipMovement> movementSpawner)
        {
            _shipConfig = shipConfig;
            _signalBus = signalBus;
            _movementSpawner = movementSpawner;
        }

        public ReactiveMotorShipMovement Spawn(Vector3 position, Quaternion rotation, Transform parent)
        {
            if (_shipConfig == null || _shipConfig.AreGameplayPrefabsHydrated == false)
            {
                return null;
            }

            if (_activeMovement != null)
            {
                _movementSpawner.Despawn(_activeMovement);
                _activeMovement = null;
            }

            _activeMovement = _movementSpawner.Spawn(position, rotation, parent);
            GameObject shipGameObject = _activeMovement.gameObject;
            Health health = shipGameObject.GetComponent<Health>();
            if (health != null)
            {
                health.SetMaxHealth(_shipConfig.MaxHealth);
            }

            ShipWeaponsController weaponsController = shipGameObject.GetComponent<ShipWeaponsController>();
            _signalBus.Fire(new ShipSpawnedSignal(
                shipGameObject.transform,
                _activeMovement,
                weaponsController,
                health));

            return _activeMovement;
        }

        public bool Despawn(ReactiveMotorShipMovement instance)
        {
            if (instance == null || _activeMovement != instance)
            {
                return false;
            }

            bool released = _movementSpawner.Despawn(instance);
            _activeMovement = null;
            return released;
        }

        public void DespawnAllActive()
        {
            if (_activeMovement == null)
            {
                return;
            }

            Despawn(_activeMovement);
        }

        public void Spawn(bool applyRespawnInvulnerability = false)
        {
            if (_shipConfig == null || _shipConfig.AreGameplayPrefabsHydrated == false)
            {
                return;
            }

            Spawn(_shipConfig.SpawnPosition, Quaternion.identity, null);

            if (applyRespawnInvulnerability == false)
            {
                return;
            }

            ShipSpawnInvulnerabilityController invulnerabilityController =
                _activeMovement.gameObject.GetComponent<ShipSpawnInvulnerabilityController>();
            if (invulnerabilityController == null)
            {
                invulnerabilityController = _activeMovement.gameObject.AddComponent<ShipSpawnInvulnerabilityController>();
            }

            invulnerabilityController.Activate(_shipConfig.RespawnInvulnerabilitySeconds);
        }
    }
}
