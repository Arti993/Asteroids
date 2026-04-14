using System;
using Asteroids.Gameplay.Damage;
using Asteroids.Core.Services.CameraProvider;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Weapons
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class RocketProjectile : MonoBehaviour
    {
        private const float ViewportMargin = 0.02f;
        [SerializeField] private LayerMask _damageLayerMask = ~0;

        private Vector3 _direction;
        private float _speed;
        private float _damage;
        private float _maxDistance;
        private float _travelDistance;
        private Transform _ownerTransform;
        private Action _release;
        private Vector3 _previousPosition;
        private Camera _cachedCamera;
        private ICameraProvider _cameraProvider;

        [Inject]
        private void Construct(ICameraProvider cameraProvider)
        {
            _cameraProvider = cameraProvider;
        }

        public void Initialize(
            Vector3 direction,
            float speed,
            float damage,
            float maxDistance,
            LayerMask damageLayerMask,
            Transform ownerTransform,
            Action release)
        {
            _direction = direction.normalized;
            _speed = speed;
            _damage = damage;
            _maxDistance = maxDistance;
            _damageLayerMask = damageLayerMask;
            _ownerTransform = ownerTransform;
            _release = release;
            _travelDistance = 0f;
            _previousPosition = transform.position;
            _cachedCamera = _cameraProvider.MainCamera;
        }

        private void Update()
        {
            if (_release == null)

            {
                return;
            }

            if (_speed <= 0f || _direction == Vector3.zero)

            {
                Despawn();

                return;
            }

            float stepDistance = _speed * Time.deltaTime;

            Vector3 nextPosition = _previousPosition + _direction * stepDistance;

            transform.position = nextPosition;

            _travelDistance += stepDistance;

            _previousPosition = nextPosition;

            if (IsOutsideViewport())

            {
                Despawn();

                return;
            }

            if (_travelDistance >= _maxDistance)

            {
                Despawn();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_release == null)
            {
                return;
            }

            if (_ownerTransform != null && other.transform.IsChildOf(_ownerTransform))
            {
                return;
            }

            if (CanDamageLayer(other.gameObject.layer) == false)
            {
                return;
            }

            IDamageable damageable = other.GetComponentInParent<IDamageable>();

            if (damageable == null)
            {
                return;
            }

            if (_damage > 0f)
            {
                damageable.TakeDamage(_damage);
            }

            Despawn();
        }

        private bool IsOutsideViewport()
        {
            if (_cachedCamera == null)
            {
                _cachedCamera = _cameraProvider.MainCamera;

                if (_cachedCamera == null)

                {
                    return false;
                }
            }

            Vector3 viewportPoint = _cachedCamera.WorldToViewportPoint(transform.position);

            if (viewportPoint.z < 0f)
            {
                return true;
            }

            return viewportPoint.x < -ViewportMargin
                || viewportPoint.x > 1f + ViewportMargin
                || viewportPoint.y < -ViewportMargin
                || viewportPoint.y > 1f + ViewportMargin;
        }

        private bool CanDamageLayer(int layer)
        {
            int layerMask = 1 << layer;
            
            return (_damageLayerMask.value & layerMask) != 0;
        }

        private void Despawn()
        {
            if (_release == null)
            {
                return;
            }

            Action release = _release;

            _release = null;

            release.Invoke();
        }
    }
}

