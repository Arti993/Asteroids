using UnityEngine;
using Asteroids.Core.Services;

namespace Asteroids.Gameplay.Damage
{
    [RequireComponent(typeof(Collider2D))]
    public class TriggerContactDamage : MonoBehaviour, IContactDamageReceiver
    {
        private LayerMask _targetLayerMask;
        private float _damage;
        private bool _isInitialized;
        private Transform _ownerTransform;

        public void Initialize(float damage, LayerMask targetLayerMask, Transform ownerTransform = null)
        {
            _damage = Mathf.Max(0f, damage);
            _targetLayerMask = targetLayerMask;
            _ownerTransform = ownerTransform;
            _isInitialized = true;
        }

        public void InitializeContactDamage(float damage, LayerMask targetLayerMask)
        {
            Initialize(damage, targetLayerMask);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            ApplyDamageIfPossible(other);
        }

        private bool IsInTargetMask(int layer)
        {
            int layerBit = 1 << layer;
            return (_targetLayerMask.value & layerBit) != 0;
        }

        private void ApplyDamageIfPossible(Collider2D targetCollider)
        {
            if (_isInitialized == false || targetCollider == null || _damage <= 0f)
            {
                return;
            }

            Transform targetTransform = targetCollider.transform;
            if (_ownerTransform != null && targetTransform.IsChildOf(_ownerTransform))
            {
                return;
            }

            GameObject targetObject = targetCollider.gameObject;
            if (IsInTargetMask(targetObject.layer) == false)
            {
                return;
            }

            IDamageable damageable = targetCollider.GetComponentInParent<IDamageable>();
            if (damageable == null)
            {
                return;
            }

            damageable.TakeDamage(_damage);
        }
    }
}
