using Asteroids.Core.Services.Advertising;
using Asteroids.Core.Services.GameStatesService;
using Asteroids.Core.Services.SceneLoadingService;
using Asteroids.Core.Signals;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Asteroids.Core.Services.GameNavigationService
{
    public class GameNavigationService : IGameNavigationService
    {
        private readonly IGameStateService _gameStateService;
        private readonly ISceneLoadingService _sceneLoadingService;
        private readonly IRestartInterstitialCoordinator _restartInterstitialCoordinator;
        private readonly SignalBus _signalBus;

        public GameNavigationService(
            IGameStateService gameStateService,
            ISceneLoadingService sceneLoadingService,
            IRestartInterstitialCoordinator restartInterstitialCoordinator,
            SignalBus signalBus)
        {
            _gameStateService = gameStateService;
            _sceneLoadingService = sceneLoadingService;
            _restartInterstitialCoordinator = restartInterstitialCoordinator;
            _signalBus = signalBus;
        }

        public async UniTask GoToMainMenuAsync()
        {
            await _sceneLoadingService.LoadMenuAsync();
            await _gameStateService.EnterStateAsync(GameState.MainMenu);
        }

        public async UniTask RestartGameplayAsync()
        {
            await _restartInterstitialCoordinator.ShowBeforeRestartIfApplicableAsync();
            await _sceneLoadingService.ReloadGameplayAsync();
            await _gameStateService.EnterGameplayWithFullSessionAsync();
        }

        public async UniTask StartGameFromMenuAsync()
        {
            _signalBus.Fire(new CloseWindowSignal(WindowId.MainMenu));
            await _gameStateService.EnterStateAsync(GameState.Gameplay);
        }

        public void QuitApplication()
        {
            _sceneLoadingService.Quit();
        }
    }
}
