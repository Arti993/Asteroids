using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Weapons;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies.Ufos
{
    [RequireComponent(typeof(Collider2D))]
    public class UfoWeaponsController : MonoBehaviour
    {
        private const float RadiusPadding = 0.05f;

        private Transform _cachedTransform;
        private Collider2D _cachedCollider;
        private Transform _targetShipTransform;
        private ISpawner<RocketProjectile> _rocketSpawner;
        private float _rocketSpeed;
        private float _rocketDamage;
        private float _rocketMaxDistance;
        private LayerMask _rocketDamageLayerMask;
        private float _fireIntervalSeconds;
        private float _fireTimer;

        private void Awake()
        {
            _cachedTransform = transform;
            _cachedCollider = GetComponent<Collider2D>();
        }

        public void Initialize(
            Transform targetShipTransform,
            ISpawner<RocketProjectile> rocketSpawner,
            float rocketSpeed,
            float rocketDamage,
            float rocketMaxDistance,
            LayerMask rocketDamageLayerMask,
            float fireIntervalSeconds)
        {
            _targetShipTransform = targetShipTransform;
            _rocketSpawner = rocketSpawner;
            _rocketSpeed = rocketSpeed;
            _rocketDamage = rocketDamage;
            _rocketMaxDistance = rocketMaxDistance;
            _rocketDamageLayerMask = rocketDamageLayerMask;
            _fireIntervalSeconds = fireIntervalSeconds;
            _fireTimer = 0f;
        }

        private void Update()
        {
            if (_targetShipTransform == null || _rocketSpawner == null)
            {
                return;
            }

            if (_fireIntervalSeconds <= 0f)
            {
                return;
            }

            _fireTimer += Time.deltaTime;
            while (_fireTimer >= _fireIntervalSeconds)
            {
                FireRocket();
                _fireTimer -= _fireIntervalSeconds;
            }
        }

        private void FireRocket()
        {
            Vector3 center = _cachedTransform.position;
            Vector3 toShip = _targetShipTransform.position - center;
            Vector3 direction = toShip.normalized;
            if (direction == Vector3.zero)
            {
                return;
            }

            float spawnRadius = GetSpawnRadius();
            Vector3 spawnPosition = center + direction * spawnRadius;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

            RocketProjectile rocket = _rocketSpawner.Spawn(spawnPosition, rotation, null);
            rocket.Initialize(
                direction,
                _rocketSpeed,
                _rocketDamage,
                _rocketMaxDistance,
                _rocketDamageLayerMask,
                _cachedTransform,
                () => _rocketSpawner.Despawn(rocket));
        }

        private float GetSpawnRadius()
        {
            if (_cachedCollider == null)
            {
                return RadiusPadding;
            }

            float radius = _cachedCollider.bounds.extents.magnitude;
            return Mathf.Max(radius + RadiusPadding, RadiusPadding);
        }
    }
}
