using Asteroids.Core.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Asteroids.Core.Services.ScreenFadeService
{
    public class ScreenFadeService : IScreenFadeService
    {
        private const float FadeDurationSeconds = 0.7f;
        private const float FadeInAfterSnapDurationSeconds = 2f;
        private const int CanvasSortOrder = 32000;
        private const string OverlayRootObjectName = "ScreenFadeOverlay";
        private const string FadeImageObjectName = "FadeImage";

        private static readonly Color s_imageColor = Color.black;

        private CanvasGroup _canvasGroup;
        private GameObject _root;

        public void SnapToBlack()
        {
            EnsureOverlay();

            DOTween.Kill(_canvasGroup, false);
            _canvasGroup.alpha = 1f;
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.interactable = true;
        }

        public async UniTask FadeOutAsync()
        {
            EnsureOverlay();

            DOTween.Kill(_canvasGroup, false);
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.interactable = true;

            Tween tween = DOTween.To(() => _canvasGroup.alpha, a => _canvasGroup.alpha = a, 1f, FadeDurationSeconds)
                .SetEase(Ease.InOutQuad)
                .SetUpdate(true)
                .SetTarget(_canvasGroup);

            await TweenAsyncUtility.WaitForCompletionAsync(tween);
        }

        public async UniTask FadeInAsync()
        {
            await FadeInWithDurationAsync(FadeDurationSeconds);
        }

        public async UniTask FadeInAfterSnapAsync()
        {
            await FadeInWithDurationAsync(FadeInAfterSnapDurationSeconds);
        }

        private async UniTask FadeInWithDurationAsync(float durationSeconds)
        {
            if (_canvasGroup == null)
            {
                return;
            }

            DOTween.Kill(_canvasGroup, false);
            Tween tween = DOTween.To(() => _canvasGroup.alpha, a => _canvasGroup.alpha = a, 0f, durationSeconds)
                .SetEase(Ease.InOutQuad)
                .SetUpdate(true)
                .SetTarget(_canvasGroup);
            await TweenAsyncUtility.WaitForCompletionAsync(tween);
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;
        }

        private void EnsureOverlay()
        {
            if (_root != null)
            {
                return;
            }

            _root = new GameObject(OverlayRootObjectName);
            Object.DontDestroyOnLoad(_root);

            Canvas canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = CanvasSortOrder;

            CanvasScaler scaler = _root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            _root.AddComponent<GraphicRaycaster>();

            _canvasGroup = _root.AddComponent<CanvasGroup>();
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;

            GameObject imageObject = new GameObject(FadeImageObjectName);
            imageObject.transform.SetParent(_root.transform, false);
            RectTransform rectTransform = imageObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            Image image = imageObject.AddComponent<Image>();
            image.color = s_imageColor;
            image.raycastTarget = true;
        }
    }
}
