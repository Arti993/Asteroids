using Asteroids.Core.GameSession;
using Asteroids.Core.Services;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Spawners;
using Asteroids.Gameplay.Viewport;
using System.Collections.Generic;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    public class AsteroidSpawner : IEnemyWaveSpawner
    {
        private readonly AsteroidConfig _asteroidConfig;
        private readonly ISpawner<AsteroidMovement> _asteroidBigSpawner;
        private readonly ISpawner<AsteroidMovement> _asteroidMiniSpawner;
        private readonly ISpawner<PooledParticleEffect> _bigExplosionSpawner;
        private readonly ISpawner<PooledParticleEffect> _miniExplosionSpawner;
        private readonly IEnemyActivityTracker _enemyActivityTracker;
        private readonly AsteroidSpawnPositionService _spawnPositionService;
        private readonly EffectsService _effectsService;
        private readonly EnemySpawnWaveValidator _enemySpawnWaveValidator;
        private readonly EnemyDeathHandler _enemyDeathHandler;
        private readonly IAsteroidMiniActiveRegistry _miniActiveRegistry;
        private readonly IHealthDeathObserverFactory _healthDeathObserverFactory;
        private readonly List<AsteroidMovement> _activeBigAsteroids = new List<AsteroidMovement>();

        public AsteroidSpawner(
            AsteroidConfig asteroidConfig,
            IEnemyActivityTracker enemyActivityTracker,
            AsteroidSpawnPositionService spawnPositionService,
            EffectsService effectsService,
            EnemySpawnWaveValidator enemySpawnWaveValidator,
            EnemyDeathHandler enemyDeathHandler,
            IHealthDeathObserverFactory healthDeathObserverFactory,
            IAsteroidMiniActiveRegistry miniActiveRegistry,
            AsteroidBigSpawner asteroidBigSpawner,
            AsteroidMiniSpawner asteroidMiniSpawner,
            AsteroidBigExplosionSpawner bigExplosionSpawner,
            AsteroidMiniExplosionSpawner miniExplosionSpawner)
        {
            _asteroidConfig = asteroidConfig;
            _enemyActivityTracker = enemyActivityTracker;
            _spawnPositionService = spawnPositionService;
            _effectsService = effectsService;
            _enemySpawnWaveValidator = enemySpawnWaveValidator;
            _enemyDeathHandler = enemyDeathHandler;
            _healthDeathObserverFactory = healthDeathObserverFactory;
            _miniActiveRegistry = miniActiveRegistry;
            _asteroidBigSpawner = asteroidBigSpawner;
            _asteroidMiniSpawner = asteroidMiniSpawner;
            _bigExplosionSpawner = bigExplosionSpawner;
            _miniExplosionSpawner = miniExplosionSpawner;
        }

        public void HandleOffscreenExit(AsteroidMovement movement)
        {
            if (movement == null)
            {
                return;
            }

            if (movement.TryGetComponent(out Health health) && health.IsDead)
            {
                return;
            }

            if (_activeBigAsteroids.Contains(movement))
            {
                _enemyDeathHandler.HandleDeath(
                    EnemyScoreType.BigAsteroid,
                    movement,
                    _asteroidBigSpawner,
                    _bigExplosionSpawner,
                    () => _activeBigAsteroids.Remove(movement));
                return;
            }

            if (_miniActiveRegistry.IsRegistered(movement))
            {
                _enemyDeathHandler.HandleDeath(
                    EnemyScoreType.SmallAsteroid,
                    movement,
                    _asteroidMiniSpawner,
                    _miniExplosionSpawner,
                    () => _miniActiveRegistry.Unregister(movement));
            }
        }

        public void DespawnAllActive()
        {
            for (int i = _activeBigAsteroids.Count - 1; i >= 0; i--)
            {
                AsteroidMovement movement = _activeBigAsteroids[i];
                if (movement != null)
                {
                    _asteroidBigSpawner.Despawn(movement);
                }
            }

            _activeBigAsteroids.Clear();

            IReadOnlyList<AsteroidMovement> miniSnapshot = _miniActiveRegistry.CopyActive();
            _miniActiveRegistry.Clear();
            for (int i = miniSnapshot.Count - 1; i >= 0; i--)
            {
                AsteroidMovement movement = miniSnapshot[i];
                if (movement != null)
                {
                    _asteroidMiniSpawner.Despawn(movement);
                }
            }
        }

        public void SpawnWave(Transform shipTransform, int spawnCount, float bigMoveSpeed, float smallMoveSpeed)
        {
            if (_enemySpawnWaveValidator.TryValidate(
                    _asteroidConfig != null && _asteroidBigSpawner != null,
                    shipTransform,
                    spawnCount,
                    bigMoveSpeed,
                    out int count,
                    out float spawnZ,
                    out float bigSpeed,
                    out Camera camera,
                    requireSecondaryPositive: true,
                    secondaryMoveSpeed: smallMoveSpeed) == false)
            {
                return;
            }

            float depth = spawnZ - camera.transform.position.z;

            if (ViewportWrapUtility.TryGetWorldBounds(camera, depth, out float viewMinX, out float viewMaxX, out float viewMinY, out float viewMaxY) == false)
            {
                return;
            }

            Vector2 viewCenter = new Vector2((viewMinX + viewMaxX) * 0.5f, (viewMinY + viewMaxY) * 0.5f);

            for (int i = 0; i < count; i++)
            {
                if (_spawnPositionService.TrySampleSpawnPosition(camera, spawnZ, out Vector2 spawnXY) == false)
                {
                    continue;
                }

                Vector3 position = new Vector3(spawnXY.x, spawnXY.y, spawnZ);
                Quaternion rotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));
                AsteroidMovement movement = _asteroidBigSpawner.Spawn(position, rotation, null);
                _activeBigAsteroids.Add(movement);
                _enemyActivityTracker.RegisterEnemy();
                _effectsService.SetupContactDamage(
                    movement.gameObject,
                    _asteroidConfig.ContactDamage,
                    _asteroidConfig.ContactDamageTargetLayerMask);

                movement.TryGetComponent(out AsteroidBigSplitOnDestroyed splitOnDestroyed);

                if (movement.TryGetComponent(out Health health))
                {
                    health.SetMaxHealth(_asteroidConfig.MaxHealth);

                    if (splitOnDestroyed != null)
                    {
                        splitOnDestroyed.Initialize(_asteroidConfig, smallMoveSpeed);
                    }

                    HealthDeathObserver deathObserver = _healthDeathObserverFactory.Create(health, () =>
                    {
                        _enemyDeathHandler.HandleDeath(
                            EnemyScoreType.BigAsteroid,
                            movement,
                            _asteroidBigSpawner,
                            _bigExplosionSpawner,
                            () => _activeBigAsteroids.Remove(movement));
                    });
                    deathObserver.Subscribe();
                }
                else if (splitOnDestroyed != null)
                {
                    splitOnDestroyed.Initialize(_asteroidConfig, smallMoveSpeed);
                }

                Vector3 velocity = _spawnPositionService.ComputeInwardVelocity(
                    spawnXY,
                    viewCenter,
                    bigSpeed,
                    viewMinX,
                    viewMaxX,
                    viewMinY,
                    viewMaxY);
                movement.Initialize(velocity);
            }
        }
    }
}
