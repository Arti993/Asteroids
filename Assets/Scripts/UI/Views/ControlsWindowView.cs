using Asteroids.UI.ViewModels;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Asteroids.UI.Views
{
    public class ControlsWindowView : FadingWindowView<ControlsWindowViewModel>
    {
        [SerializeField] private Button _closeButton;
        [SerializeField] private GameObject _mobileControlsRoot;
        [SerializeField] private GameObject _desktopControlsRoot;

        [Inject]
        public override void Construct(ControlsWindowViewModel viewModel)
        {
            base.Construct(viewModel);
            InitializeFadingRoot();
            ApplyControlsLayout();
        }

        protected override void BindEvents()
        {
            BindProtectedClicks((_closeButton, OnCloseButtonClicked));
        }

        public override async UniTask OpenAsync()
        {
            ApplyControlsLayout();
            await base.OpenAsync();
        }

        private void OnCloseButtonClicked()
        {
            ViewModel.RequestClose();
        }

        private void ApplyControlsLayout()
        {
            bool useMobileControls = ViewModel.UseMobileControls;

            if (_mobileControlsRoot != null)
            {
                _mobileControlsRoot.SetActive(useMobileControls);
            }

            if (_desktopControlsRoot != null)
            {
                _desktopControlsRoot.SetActive(useMobileControls == false);
            }
        }
    }
}

