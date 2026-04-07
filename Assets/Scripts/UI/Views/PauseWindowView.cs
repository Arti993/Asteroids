using Asteroids.UI.ViewModels;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Asteroids.UI.Views
{
    public class PauseWindowView : FadingWindowView<PauseWindowViewModel>
    {
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _controlsButton;
        [SerializeField] private Button _exitButton;

        [Inject]
        public override void Construct(PauseWindowViewModel viewModel)
        {
            base.Construct(viewModel);
            InitializeFadingRoot();
        }

        protected override void BindEvents()
        {
            BindProtectedClicks(
                (_resumeButton, OnResumeButtonClicked),
                (_restartButton, OnRestartButtonClicked),
                (_settingsButton, OnSettingsButtonClicked),
                (_controlsButton, OnControlsButtonClicked),
                (_exitButton, OnExitButtonClicked));
        }

        private void OnResumeButtonClicked()
        {
            ViewModel.ResumeGame();
        }

        private void OnRestartButtonClicked()
        {
            ViewModel.Restart();
        }

        private void OnSettingsButtonClicked()
        {
            ViewModel.OpenSettings();
        }

        private void OnExitButtonClicked()
        {
            ViewModel.ExitToMenu();
        }

        private void OnControlsButtonClicked()
        {
            ViewModel.OpenControls();
        }
    }
}
