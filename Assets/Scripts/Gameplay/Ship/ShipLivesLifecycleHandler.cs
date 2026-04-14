using System;
using Asteroids.Core.Services.PlayerLivesService;
using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Spawners;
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
        private readonly ShipExplosionSpawner _shipExplosionSpawner;
        private readonly IHealthDeathObserverFactory _healthDeathObserverFactory;

        private Health _trackedShipHealth;
        private HealthDeathObserver _trackedShipDeathObserver;

        public ShipLivesLifecycleHandler(
            IPlayerLivesService playerLivesService,
            ShipSpawner shipSpawner,
            SignalBus signalBus,
            ShipExplosionSpawner shipExplosionSpawner,
            IHealthDeathObserverFactory healthDeathObserverFactory)
        {
            _playerLivesService = playerLivesService;
            _shipSpawner = shipSpawner;
            _signalBus = signalBus;
            _shipExplosionSpawner = shipExplosionSpawner;
            _healthDeathObserverFactory = healthDeathObserverFactory;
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
                _trackedShipDeathObserver = _healthDeathObserverFactory.Create(_trackedShipHealth, OnShipDied);
                _trackedShipDeathObserver.Subscribe();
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

            _trackedShipDeathObserver?.Unsubscribe();
            _trackedShipDeathObserver = null;
            _trackedShipHealth = null;
        }
    }
}
