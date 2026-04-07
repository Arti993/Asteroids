using System;
using System.Collections.Generic;
using System.Threading;
using Asteroids.Gameplay.Damage;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Asteroids.Gameplay.Weapons
{
    public class LaserProjectile : MonoBehaviour
    {
        private const float LifetimeSeconds = 0.3f;
        private const float AlphaStart = 0f;
        private const float AlphaPeak = 1f;

        [SerializeField] private Color _startColor = Color.blue;
        [SerializeField] private Color _midColor = Color.white;

        private Action _release;
        private CancellationTokenSource _lifeCycleCancellationTokenSource;
        private BoxCollider2D _boxCollider;
        private SpriteRenderer _spriteRenderer;

        private float _damage;
        private LayerMask _damageLayerMask;
        private Transform _ownerTransform;

        private readonly HashSet<int> _damagedDamageableIds = new HashSet<int>();

        private void Awake()
        {
            _boxCollider = GetComponent<BoxCollider2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            SetVisual(AlphaStart);
        }

        public void Initialize(
            Action release,
            float damage,
            LayerMask damageLayerMask,
            Transform ownerTransform)
        {
            _release = release;
            _damage = damage;
            _damageLayerMask = damageLayerMask;
            _ownerTransform = ownerTransform;
            _damagedDamageableIds.Clear();

            _lifeCycleCancellationTokenSource?.Cancel();
            _lifeCycleCancellationTokenSource?.Dispose();
            _lifeCycleCancellationTokenSource = new CancellationTokenSource();
            CancellationToken token = _lifeCycleCancellationTokenSource.Token;

            SetVisual(AlphaStart);

            LifeCycle(token).Forget();
        }

        private void SetVisual(float normalizedBlendFactor)
        {
            if (_spriteRenderer == null)
            {
                return;
            }

            float alpha = AlphaPeak * normalizedBlendFactor;

            Color rgbColor = Color.Lerp(_startColor, _midColor, normalizedBlendFactor);

            rgbColor.a = alpha;
            _spriteRenderer.color = rgbColor;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null)
            {
                return;
            }

            if (IsInDamageMask(other.gameObject.layer) == false)
            {
                return;
            }

            TryApplyDamage(other);
        }

        private void TryApplyDamage(Collider2D hit)
        {
            if (_ownerTransform != null && hit.transform.IsChildOf(_ownerTransform))
            {
                return;
            }

            IDamageable damageable = hit.GetComponentInParent<IDamageable>();
            if (damageable == null)
            {
                return;
            }

            MonoBehaviour damageableBehaviour = damageable as MonoBehaviour;
            if (damageableBehaviour == null)
            {
                return;
            }

            int id = damageableBehaviour.gameObject.GetInstanceID();
            if (_damagedDamageableIds.Contains(id))
            {
                return;
            }

            _damagedDamageableIds.Add(id);
            damageable.TakeDamage(_damage);
        }

        private bool IsInDamageMask(int layer)
        {
            int layerBit = 1 << layer;
            return (_damageLayerMask.value & layerBit) != 0;
        }

        private void OnDisable()
        {
            _lifeCycleCancellationTokenSource?.Cancel();
            _lifeCycleCancellationTokenSource?.Dispose();
            _lifeCycleCancellationTokenSource = null;

            SetVisual(AlphaStart);
        }

        private async UniTaskVoid LifeCycle(CancellationToken token)
        {
            float startTime = Time.time;
            float endTime = startTime + LifetimeSeconds;

            try
            {
                while (Time.time < endTime)
                {
                    token.ThrowIfCancellationRequested();

                    float elapsedSeconds = Time.time - startTime;
                    float normalizedTime = Mathf.Clamp01(elapsedSeconds / LifetimeSeconds); // [0..1]
                    float blendFactor = Mathf.Sin(normalizedTime * Mathf.PI); // 0 -> 1 -> 0 (smooth)
                    SetVisual(blendFactor);

                    await UniTask.Yield(PlayerLoopTiming.PreLateUpdate, token);
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                if (this != null)
                {
                    SetVisual(AlphaStart);
                }

                if (token.IsCancellationRequested == false)
                {
                    ReturnToPool();
                }
            }
        }

        private void ReturnToPool()
        {
            if (_release == null)
            {
                return;
            }

            _damage = 0f;
            Action release = _release;
            _release = null;
            release.Invoke();
        }
    }
}
