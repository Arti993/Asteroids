using Asteroids.UI.ViewModels;
using UnityEngine;
using UnityEngine.UI;

namespace Asteroids.UI.Views
{
    public class MainMenuWindowView : BaseWindowView<MainMenuWindowViewModel>
    {
        [SerializeField] private Button _startButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _controlsButton;
        [SerializeField] private Button _exitButton;

        protected override void BindEvents()
        {
            BindProtectedClicks(
                (_startButton, OnStartButtonClicked),
                (_settingsButton, OnSettingsButtonClicked),
                (_controlsButton, OnControlsButtonClicked),
                (_exitButton, OnExitButtonClicked));
        }

        private void OnStartButtonClicked()
        {
            ViewModel.StartGame();
        }

        private void OnSettingsButtonClicked()
        {
            ViewModel.OpenSettings();
        }

        private void OnExitButtonClicked()
        {
            ViewModel.ExitGame();
        }

        private void OnControlsButtonClicked()
        {
            ViewModel.OpenControls();
        }
    }
}

