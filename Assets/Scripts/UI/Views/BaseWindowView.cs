using Asteroids.UI.ViewModels;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Asteroids.UI.Views
{
    public abstract class BaseWindowView<TViewModel> : MonoBehaviour, IWindowView
        where TViewModel : class, IWindowViewModel
    {
        [SerializeField] private GameObject _rootObject;

        private readonly Dictionary<Button, bool> _buttonClickInProgress = new Dictionary<Button, bool>();

        protected TViewModel ViewModel { get; private set; }

        protected CompositeDisposable Disposables { get; private set; }

        [Inject]
        public virtual void Construct(TViewModel viewModel)
        {
            ViewModel = viewModel;
            Disposables = new CompositeDisposable();

            BindEvents();
        }

        protected abstract void BindEvents();

        protected void BindProtectedClick(Button button, Action onClick)
        {
            if (button == null || onClick == null)
            {
                return;
            }

            button.onClick.AddListener(() => RunProtectedClickAsync(button, onClick).Forget());
        }

        protected void BindProtectedClicks(params (Button button, Action onClick)[] bindings)
        {
            if (bindings == null)
            {
                return;
            }

            for (int i = 0; i < bindings.Length; i++)
            {
                BindProtectedClick(bindings[i].button, bindings[i].onClick);
            }
        }

        public void ApplyInactiveState()
        {
            _rootObject.SetActive(false);
        }

        public virtual async UniTask OpenAsync()
        {
            _rootObject.SetActive(true);
            ViewModel.Open();

            await PlayOpenAnimationAsync();
        }

        public virtual async UniTask CloseAsync()
        {
            ViewModel.Close();

            await PlayCloseAnimationAsync();

            _rootObject.SetActive(false);
        }

        protected virtual UniTask PlayOpenAnimationAsync()
        {
            return UniTask.CompletedTask;
        }

        protected virtual UniTask PlayCloseAnimationAsync()
        {
            return UniTask.CompletedTask;
        }

        private void OnDestroy()
        {
            Disposables?.Dispose();
            Disposables = null;
        }

        private async UniTaskVoid RunProtectedClickAsync(Button button, Action onClick)
        {
            if (button == null)
            {
                return;
            }

            bool isClickInProgress = _buttonClickInProgress.TryGetValue(button, out bool inProgress) && inProgress;
            if (isClickInProgress)
            {
                return;
            }

            _buttonClickInProgress[button] = true;
            bool wasInteractable = button.interactable;
            button.interactable = false;

            try
            {
                onClick.Invoke();
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            }
            finally
            {
                if (button != null)
                {
                    button.interactable = wasInteractable;
                }

                _buttonClickInProgress[button] = false;
            }
        }
    }
}
