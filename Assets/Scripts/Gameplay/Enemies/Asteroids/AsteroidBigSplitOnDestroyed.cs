using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Viewport;
using Asteroids.Core.GameSession;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(AsteroidMovement))]
    public class AsteroidBigSplitOnDestroyed : MonoBehaviour
    {
        private const float MinSpeedEpsilon = 1e-5f;
        private const float MinAngleDeviationDegrees = -18f;
        private const float MaxAngleDeviationDegrees = 18f;
        private const float VisibleRectExpansionNormalized = 0.02f;
        private const float VisibleRectInnerMarginNormalized = 0.02f;
        private const float MiniSpawnAsteroidBounceSuppressionSeconds = 0.2f;

        private Health _health;
        private Transform _cachedTransform;
        private Camera _cachedCamera;
        private AsteroidConfig _asteroidConfig;
        private float _miniMoveSpeed;
        private ISpawner<AsteroidMovement> _asteroidMiniSpawner;
        private ISpawner<PooledParticleEffect> _miniExplosionSpawner;
        private EffectsService _effectsService;
        private IEnemyActivityTracker _enemyActivityTracker;
        private EnemyDeathHandler _enemyDeathHandler;
        private IAsteroidMiniActiveRegistry _miniActiveRegistry;

        [Inject]
        private void Construct(
            IAsteroidMiniActiveRegistry miniActiveRegistry,
            [Inject(Id = SpawnerId.AsteroidMini)] ISpawner<AsteroidMovement> asteroidMiniSpawner,
            [Inject(Id = SpawnerId.AsteroidMiniExplosion)] ISpawner<PooledParticleEffect> miniExplosionSpawner,
            IEnemyActivityTracker enemyActivityTracker,
            EffectsService effectsService,
            EnemyDeathHandler enemyDeathHandler)
        {
            _miniActiveRegistry = miniActiveRegistry;
            _asteroidMiniSpawner = asteroidMiniSpawner;
            _miniExplosionSpawner = miniExplosionSpawner;
            _enemyActivityTracker = enemyActivityTracker;
            _effectsService = effectsService;
            _enemyDeathHandler = enemyDeathHandler;
        }

        private void Awake()
        {
            _health = GetComponent<Health>();
            _cachedTransform = transform;
            _cachedCamera = Camera.main;
        }

        public void Initialize(AsteroidConfig asteroidConfig, float miniMoveSpeed)
        {
            _asteroidConfig = asteroidConfig;
            _miniMoveSpeed = miniMoveSpeed;
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.Died += OnHealthDied;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.Died -= OnHealthDied;
            }
        }

        private void OnHealthDied()
        {
            if (_asteroidMiniSpawner == null || _cachedTransform == null)
            {
                return;
            }

            if (IsInsideExpandedVisibleRect(_cachedTransform.position) == false)
            {
                return;
            }

            if (_miniMoveSpeed <= MinSpeedEpsilon)
            {
                return;
            }

            Vector3 right = _cachedTransform.right;
            Vector3 up = _cachedTransform.up;

            Vector3 safeSpawnPosition = GetWrappedSafeVisiblePosition(_cachedTransform.position);

            SpawnMini(right, safeSpawnPosition, _miniMoveSpeed);
            SpawnMini(up, safeSpawnPosition, _miniMoveSpeed);
            SpawnMini(-right, safeSpawnPosition, _miniMoveSpeed);
            SpawnMini(-up, safeSpawnPosition, _miniMoveSpeed);
        }

        private void SpawnMini(Vector3 direction, Vector3 spawnPosition, float speed)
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
                miniHealth.SetMaxHealth(_asteroidConfig.MaxHealth);
                miniHealth.SetOnDiedCallback(() =>
                {
                    _enemyDeathHandler.HandleDeath(
                        EnemyScoreType.SmallAsteroid,
                        asteroidMiniMovement,
                        _asteroidMiniSpawner,
                        _miniExplosionSpawner,
                        () => _miniActiveRegistry.Unregister(asteroidMiniMovement));
                });
            }

            SetupContactDamage(
                asteroidMiniMovement.gameObject,
                _asteroidConfig.ContactDamage,
                _asteroidConfig.ContactDamageTargetLayerMask);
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

        private void SetupContactDamage(GameObject source, float damage, LayerMask shipLayerMask)
        {
            _effectsService.SetupContactDamage(source, damage, shipLayerMask);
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
                camera = Camera.main;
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
