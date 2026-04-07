using DG.Tweening;
using UnityEngine;

namespace Asteroids.UI.Components
{
    public class ButtonScaleAnimation : MonoBehaviour
    {
        private const float MinScale = 1f;
        private const float MaxScale = 1.1f;
        private const float HalfCycleDurationSeconds = 1f;

        private Transform _transform;

        private void Awake()
        {
            _transform = transform;
        }

        private void OnEnable()
        {
            KillTween();
            _transform.localScale = Vector3.one * MinScale;
            _transform
                .DOScale(MaxScale, HalfCycleDurationSeconds)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true)
                .SetTarget(_transform);
        }

        private void OnDisable()
        {
            KillTween();
            if (_transform != null)
            {
                _transform.localScale = Vector3.one * MinScale;
            }
        }

        private void OnDestroy()
        {
            KillTween();
        }

        private void KillTween()
        {
            if (_transform != null)
            {
                DOTween.Kill(_transform, false);
            }
        }
    }
}
