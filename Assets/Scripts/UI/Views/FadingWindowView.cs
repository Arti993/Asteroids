using Asteroids.Core.Utilities;
using Asteroids.UI.ViewModels;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Asteroids.UI.Views
{
    public abstract class FadingWindowView<TViewModel> : BaseWindowView<TViewModel>
        where TViewModel : class, IFadingWindowViewModel
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        protected void InitializeFadingRoot()
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;
        }

        protected override async UniTask PlayOpenAnimationAsync()
        {
            KillPanelTweens();
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.interactable = true;
            Tween tween = DOTween.To(() => _canvasGroup.alpha, a => _canvasGroup.alpha = a, 1f, ViewModel.FadeDurationSeconds)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetTarget(_canvasGroup);
            await TweenAsyncUtility.WaitForCompletionAsync(tween);
        }

        protected override async UniTask PlayCloseAnimationAsync()
        {
            KillPanelTweens();
            Tween tween = DOTween.To(() => _canvasGroup.alpha, a => _canvasGroup.alpha = a, 0f, ViewModel.FadeDurationSeconds)
                .SetEase(Ease.InQuad)
                .SetUpdate(true)
                .SetTarget(_canvasGroup);
            await TweenAsyncUtility.WaitForCompletionAsync(tween);
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;
        }

        private void KillPanelTweens()
        {
            if (_canvasGroup != null)
            {
                DOTween.Kill(_canvasGroup, false);
            }
        }
    }
}
