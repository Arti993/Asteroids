using Asteroids.UI.ViewModels;
using UnityEngine;
using UnityEngine.UI;

namespace Asteroids.UI.Views
{
    public class SettingsWindowView : BaseWindowView<SettingsWindowViewModel>
    {
        [SerializeField] private Button _closeButton;

        protected override void BindEvents()
        {
            BindProtectedClicks((_closeButton, OnCloseButtonClicked));
        }

        private void OnCloseButtonClicked()
        {
            ViewModel.RequestClose();
        }
    }
}

