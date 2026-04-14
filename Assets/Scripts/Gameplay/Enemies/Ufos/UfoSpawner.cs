using System;
using Asteroids.Core.GameSession;
using Asteroids.Core.Services;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Spawners;
using Asteroids.Gameplay.Signals;
using System.Collections.Generic;
using Asteroids.Gameplay.Weapons;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Enemies.Ufos
{
    public class UfoSpawner : IEnemyWaveSpawner, IInitializable, IDisposable
    {
        private readonly SignalBus _signalBus;
        private readonly UfoConfig _ufoConfig;
        private readonly UfoSpawnPositionService _spawnPositionService;
        private readonly EffectsService _effectsService;
        private readonly EnemySpawnWaveValidator _enemySpawnWaveValidator;
        private readonly ISpawner<UfoMovement> _ufoSpawner;
        private readonly ISpawner<RocketProjectile> _rocketSpawner;
        private readonly ISpawner<PooledParticleEffect> _explosionSpawner;
        private readonly IEnemyActivityTracker _enemyActivityTracker;
        private readonly EnemyDeathHandler _enemyDeathHandler;
        private readonly IHealthDeathObserverFactory _healthDeathObserverFactory;
        private readonly List<UfoMovement> _activeUfos = new List<UfoMovement>();

        public UfoSpawner(
            SignalBus signalBus,
            IEnemyActivityTracker enemyActivityTracker,
            UfoSpawnPositionService spawnPositionService,
            EffectsService effectsService,
            EnemySpawnWaveValidator enemySpawnWaveValidator,
            EnemyDeathHandler enemyDeathHandler,
            IHealthDeathObserverFactory healthDeathObserverFactory,
            UfoConfig ufoConfig,
            UfoMovementSpawner ufoSpawner,
            UfoRocketSpawner rocketSpawner,
            AsteroidBigExplosionSpawner explosionSpawner)
        {
            _signalBus = signalBus;
            _enemyActivityTracker = enemyActivityTracker;
            _spawnPositionService = spawnPositionService;
            _effectsService = effectsService;
            _enemySpawnWaveValidator = enemySpawnWaveValidator;
            _enemyDeathHandler = enemyDeathHandler;
            _healthDeathObserverFactory = healthDeathObserverFactory;
            _ufoConfig = ufoConfig;
            _ufoSpawner = ufoSpawner;
            _rocketSpawner = rocketSpawner;
            _explosionSpawner = explosionSpawner;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<ShipSpawnedSignal>(OnShipSpawned);
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<ShipSpawnedSignal>(OnShipSpawned);
        }

        private void OnShipSpawned(ShipSpawnedSignal signal)
        {
            LayerMask shipLayerMask = 1 << signal.ShipTransform.gameObject.layer;
            UpdateExistingUfoTargets(signal.ShipTransform, shipLayerMask);
        }

        public void SpawnWave(Transform shipTransform, int spawnCount, float primaryMoveSpeed, float secondaryMoveSpeed)
        {
            if (_enemySpawnWaveValidator.TryValidate(
                    _ufoConfig != null && _ufoSpawner != null,
                    shipTransform,
                    spawnCount,
                    primaryMoveSpeed,
                    out int validatedSpawnCount,
                    out float spawnZ,
                    out float speed,
                    out Camera camera) == false)
            {
                return;
            }
            LayerMask shipLayerMask = 1 << shipTransform.gameObject.layer;

            for (int i = 0; i < validatedSpawnCount; i++)
            {
                if (_spawnPositionService.TrySampleSpawnPosition(
                        camera,
                        spawnZ,
                        _ufoConfig.SpawnBandScale,
                        out Vector2 spawnXY,
                        out float speedAlongX) == false)
                {
                    continue;
                }

                Quaternion rotation = speedAlongX > 0f
                    ? Quaternion.identity
                    : Quaternion.Euler(0f, 180f, 0f);
                UfoMovement ufoMovement = _ufoSpawner.Spawn(new Vector3(spawnXY.x, spawnXY.y, spawnZ), rotation, null);
                _enemyActivityTracker.RegisterEnemy();
                ufoMovement.Initialize(
                    speedAlongX * speed,
                    _ufoConfig.VerticalAmplitude,
                    _ufoConfig.VerticalFrequency);
                SetupWeapons(ufoMovement.transform, shipTransform, shipLayerMask);
                _effectsService.SetupContactDamage(
                    ufoMovement.gameObject,
                    _ufoConfig.ContactDamage,
                    _ufoConfig.ContactDamageTargetLayerMask);

                if (ufoMovement.TryGetComponent(out Health health))
                {
                    health.SetMaxHealth(_ufoConfig.MaxHealth);
                    HealthDeathObserver deathObserver = _healthDeathObserverFactory.Create(health, () =>
                    {
                        _enemyDeathHandler.HandleDeath(
                            EnemyScoreType.Ufo,
                            ufoMovement,
                            _ufoSpawner,
                            _explosionSpawner,
                            () => _activeUfos.Remove(ufoMovement));
                    });
                    deathObserver.Subscribe();
                }

                _activeUfos.Add(ufoMovement);
            }
        }

        public void DespawnAllActive()
        {
            for (int i = _activeUfos.Count - 1; i >= 0; i--)
            {
                UfoMovement ufoMovement = _activeUfos[i];
                if (ufoMovement == null)
                {
                    continue;
                }

                _ufoSpawner.Despawn(ufoMovement);
            }

            _activeUfos.Clear();
        }

        private void UpdateExistingUfoTargets(Transform shipTransform, LayerMask shipLayerMask)
        {
            for (int i = _activeUfos.Count - 1; i >= 0; i--)
            {
                UfoMovement ufoMovement = _activeUfos[i];
                if (ufoMovement == null)
                {
                    _activeUfos.RemoveAt(i);
                    continue;
                }

                SetupWeapons(ufoMovement.transform, shipTransform, shipLayerMask);
            }
        }

        private void SetupWeapons(Transform ufoTransform, Transform shipTransform, LayerMask shipLayerMask)
        {
            if (ufoTransform == null || shipTransform == null || _rocketSpawner == null || _ufoConfig == null)
            {
                return;
            }

            UfoWeaponsController weaponsController = ufoTransform.GetComponent<UfoWeaponsController>();

            if (weaponsController == null)
            {
                throw new InvalidOperationException();
            }

            weaponsController.Initialize(
                shipTransform,
                _rocketSpawner,
                _ufoConfig.RocketSpeed,
                _ufoConfig.RocketDamage,
                _ufoConfig.RocketMaxDistance,
                shipLayerMask,
                _ufoConfig.RocketFireIntervalSeconds);
        }
    }
}
