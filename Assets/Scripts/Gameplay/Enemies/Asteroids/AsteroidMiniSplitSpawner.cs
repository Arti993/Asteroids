using Asteroids.Core.GameSession;
using Asteroids.Core.Services;
using Asteroids.Core.Services.CameraProvider;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Spawners;
using Asteroids.Gameplay.Viewport;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    public class AsteroidMiniSplitSpawner
    {
        private const float MinSpeedEpsilon = 1e-5f;
        private const float MinAngleDeviationDegrees = -18f;
        private const float MaxAngleDeviationDegrees = 18f;
        private const float VisibleRectExpansionNormalized = 0.02f;
        private const float VisibleRectInnerMarginNormalized = 0.02f;
        private const float MiniSpawnAsteroidBounceSuppressionSeconds = 0.2f;

        private readonly AsteroidMiniSpawner _asteroidMiniSpawner;
        private readonly AsteroidMiniExplosionSpawner _miniExplosionSpawner;
        private readonly IEnemyActivityTracker _enemyActivityTracker;
        private readonly EffectsService _effectsService;
        private readonly EnemyDeathHandler _enemyDeathHandler;
        private readonly IAsteroidMiniActiveRegistry _miniActiveRegistry;
        private readonly ICameraProvider _cameraProvider;
        private readonly IHealthDeathObserverFactory _healthDeathObserverFactory;

        private Camera _cachedCamera;

        public AsteroidMiniSplitSpawner(
            AsteroidMiniSpawner asteroidMiniSpawner,
            AsteroidMiniExplosionSpawner miniExplosionSpawner,
            IEnemyActivityTracker enemyActivityTracker,
            EffectsService effectsService,
            EnemyDeathHandler enemyDeathHandler,
            IAsteroidMiniActiveRegistry miniActiveRegistry,
            ICameraProvider cameraProvider,
            IHealthDeathObserverFactory healthDeathObserverFactory)
        {
            _asteroidMiniSpawner = asteroidMiniSpawner;
            _miniExplosionSpawner = miniExplosionSpawner;
            _enemyActivityTracker = enemyActivityTracker;
            _effectsService = effectsService;
            _enemyDeathHandler = enemyDeathHandler;
            _miniActiveRegistry = miniActiveRegistry;
            _cameraProvider = cameraProvider;
            _healthDeathObserverFactory = healthDeathObserverFactory;
        }

        public void TrySplit(Transform sourceTransform, AsteroidConfig asteroidConfig, float miniMoveSpeed)
        {
            if (_asteroidMiniSpawner == null || sourceTransform == null || asteroidConfig == null)
            {
                return;
            }

            if (miniMoveSpeed <= MinSpeedEpsilon)
            {
                return;
            }

            Vector3 sourcePosition = sourceTransform.position;
            if (IsInsideExpandedVisibleRect(sourcePosition) == false)
            {
                return;
            }

            Vector3 safeSpawnPosition = GetWrappedSafeVisiblePosition(sourcePosition);
            SpawnMini(sourceTransform.right, safeSpawnPosition, asteroidConfig, miniMoveSpeed);
            SpawnMini(sourceTransform.up, safeSpawnPosition, asteroidConfig, miniMoveSpeed);
            SpawnMini(-sourceTransform.right, safeSpawnPosition, asteroidConfig, miniMoveSpeed);
            SpawnMini(-sourceTransform.up, safeSpawnPosition, asteroidConfig, miniMoveSpeed);
        }

        private void SpawnMini(Vector3 direction, Vector3 spawnPosition, AsteroidConfig asteroidConfig, float speed)
        {
            float angleDeviationDegrees = Random.Range(MinAngleDeviationDegrees, MaxAngleDeviationDegrees);
            Vector3 randomizedDirection = Quaternion.Euler(0f, 0f, angleDeviationDegrees) * direction.normalized;

            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, randomizedDirection);
            Vector3 velocity = randomizedDirection * speed;
            AsteroidMovement asteroidMiniMovement = _asteroidMiniSpawner.Spawn(spawnPosition, rotation, null);
            _enemyActivityTracker.RegisterEnemy();
            _miniActiveRegistry.Register(asteroidMiniMovement);

            if (asteroidMiniMovement.TryGetComponent(out Health miniHealth))
            {
                miniHealth.SetMaxHealth(asteroidConfig.MaxHealth);
                HealthDeathObserver deathObserver = _healthDeathObserverFactory.Create(miniHealth, () =>
                {
                    _enemyDeathHandler.HandleDeath(
                        EnemyScoreType.SmallAsteroid,
                        asteroidMiniMovement,
                        _asteroidMiniSpawner,
                        _miniExplosionSpawner,
                        () => _miniActiveRegistry.Unregister(asteroidMiniMovement));
                });
                deathObserver.Subscribe();
            }

            _effectsService.SetupContactDamage(
                asteroidMiniMovement.gameObject,
                asteroidConfig.ContactDamage,
                asteroidConfig.ContactDamageTargetLayerMask);

            asteroidMiniMovement.Initialize(velocity, wrapEnabledOnStart: true);
            asteroidMiniMovement.BeginAsteroidBounceSuppression(MiniSpawnAsteroidBounceSuppressionSeconds);
        }

        private bool IsInsideExpandedVisibleRect(Vector3 worldPosition)
        {
            if (TryGetCachedWorldBounds(worldPosition, out float minX, out float maxX, out float minY, out float maxY) == false)
            {
                return true;
            }

            float width = maxX - minX;
            float height = maxY - minY;
            float marginX = width * VisibleRectExpansionNormalized;
            float marginY = height * VisibleRectExpansionNormalized;
            float expandedMinX = minX - marginX;
            float expandedMaxX = maxX + marginX;
            float expandedMinY = minY - marginY;
            float expandedMaxY = maxY + marginY;

            return worldPosition.x >= expandedMinX
                && worldPosition.x <= expandedMaxX
                && worldPosition.y >= expandedMinY
                && worldPosition.y <= expandedMaxY;
        }

        private Vector3 GetWrappedSafeVisiblePosition(Vector3 worldPosition)
        {
            if (TryGetCachedWorldBounds(worldPosition, out float minX, out float maxX, out float minY, out float maxY) == false)
            {
                return worldPosition;
            }

            float width = maxX - minX;
            float height = maxY - minY;
            Vector3 position = worldPosition;

            while (position.x < minX)
            {
                position.x += width;
            }

            while (position.x > maxX)
            {
                position.x -= width;
            }

            while (position.y < minY)
            {
                position.y += height;
            }

            while (position.y > maxY)
            {
                position.y -= height;
            }

            float innerMarginX = width * VisibleRectInnerMarginNormalized;
            float innerMarginY = height * VisibleRectInnerMarginNormalized;
            float safeMinX = minX + innerMarginX;
            float safeMaxX = maxX - innerMarginX;
            float safeMinY = minY + innerMarginY;
            float safeMaxY = maxY - innerMarginY;

            position.x = Mathf.Clamp(position.x, safeMinX, safeMaxX);
            position.y = Mathf.Clamp(position.y, safeMinY, safeMaxY);

            return position;
        }

        private bool TryGetCachedWorldBounds(
            Vector3 worldPosition,
            out float minX,
            out float maxX,
            out float minY,
            out float maxY)
        {
            minX = 0f;
            maxX = 0f;
            minY = 0f;
            maxY = 0f;

            Camera camera = _cachedCamera;
            if (camera == null)
            {
                camera = _cameraProvider.MainCamera;
                _cachedCamera = camera;
            }

            if (camera == null)
            {
                return false;
            }

            float depth = worldPosition.z - camera.transform.position.z;
            return ViewportWrapUtility.TryGetWorldBounds(camera, depth, out minX, out maxX, out minY, out maxY);
        }
    }
}
