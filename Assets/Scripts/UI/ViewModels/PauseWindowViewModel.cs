using Asteroids.Core.Services.GameStatesService;
using Asteroids.Core.Services.GameNavigationService;
using Asteroids.Core.Signals;
using Asteroids.UI.Models;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Asteroids.UI.ViewModels
{
    public class PauseWindowViewModel : BaseWindowViewModel<PauseWindowModel>, IFadingWindowViewModel
    {
        private readonly IGameStateService _gameStateService;
        private readonly IGameNavigationService _gameNavigationService;
        private readonly SignalBus _signalBus;

        public PauseWindowViewModel(
            PauseWindowModel model,
            IGameStateService gameStateService,
            IGameNavigationService gameNavigationService,
            SignalBus signalBus)
            : base(model)
        {
            _gameStateService = gameStateService;
            _gameNavigationService = gameNavigationService;
            _signalBus = signalBus;
        }

        public float FadeDurationSeconds => PauseWindowModel.FadeDurationSeconds;

        public void ResumeGame()
        {
            _gameStateService.EnterStateAsync(GameState.Gameplay).Forget();
        }

        public void OpenSettings()
        {
            _signalBus.Fire(new OpenWindowSignal(WindowId.Settings));
        }

        public void OpenControls()
        {
            _signalBus.Fire(new OpenWindowSignal(WindowId.Controls));
        }

        public void Restart()
        {
            RestartAsync().Forget();
        }

        public void ExitToMenu()
        {
            ExitToMenuAsync().Forget();
        }

        private async UniTaskVoid RestartAsync()
        {
            await _gameNavigationService.RestartGameplayAsync();
        }

        private async UniTaskVoid ExitToMenuAsync()
        {
            await _gameNavigationService.GoToMainMenuAsync();
        }
    }
}

