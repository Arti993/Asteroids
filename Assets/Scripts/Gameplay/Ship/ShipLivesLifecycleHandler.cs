using System;
using Asteroids.Core.Services.PlayerLivesService;
using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Signals;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Ship
{
    public class ShipLivesLifecycleHandler : IInitializable, IDisposable
    {
        private readonly IPlayerLivesService _playerLivesService;
        private readonly ShipSpawner _shipSpawner;
        private readonly SignalBus _signalBus;
        private readonly ISpawner<PooledParticleEffect> _shipExplosionSpawner;

        private Health _trackedShipHealth;

        public ShipLivesLifecycleHandler(
            IPlayerLivesService playerLivesService,
            ShipSpawner shipSpawner,
            SignalBus signalBus,
            [Inject(Id = SpawnerId.AsteroidBigExplosion)] ISpawner<PooledParticleEffect> shipExplosionSpawner)
        {
            _playerLivesService = playerLivesService;
            _shipSpawner = shipSpawner;
            _signalBus = signalBus;
            _shipExplosionSpawner = shipExplosionSpawner;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<ShipSpawnedSignal>(OnShipSpawned);
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<ShipSpawnedSignal>(OnShipSpawned);
            UnsubscribeFromTrackedHealth();
        }

        private void OnShipSpawned(ShipSpawnedSignal signal)
        {
            UnsubscribeFromTrackedHealth();
            _trackedShipHealth = signal.Health;

            if (_trackedShipHealth != null)
            {
                _trackedShipHealth.Died += OnShipDied;
            }
        }

        private void OnShipDied()
        {
            SpawnShipExplosion();
            UnsubscribeFromTrackedHealth();
            bool canRespawn = _playerLivesService.TryConsumeLife();
            if (canRespawn)
            {
                _shipSpawner.Spawn(applyRespawnInvulnerability: true);
            }
        }

        private void SpawnShipExplosion()
        {
            if (_shipExplosionSpawner == null || _trackedShipHealth == null)
            {
                return;
            }

            Vector3 position = _trackedShipHealth.transform.position;
            PooledParticleEffect effect = _shipExplosionSpawner.Spawn(position, Quaternion.identity, null);
            effect.Initialize(() => _shipExplosionSpawner.Despawn(effect));
        }

        private void UnsubscribeFromTrackedHealth()
        {
            if (_trackedShipHealth == null)
            {
                return;
            }

            _trackedShipHealth.Died -= OnShipDied;
            _trackedShipHealth = null;
        }
    }
}
