using Asteroids.Core.Constants;
using Asteroids.Core.Services.GameConfig;
using Asteroids.Core.Services.SceneLoadingService;
using Asteroids.Core.Spawning;
using Asteroids.Core.Signals;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Asteroids.Core.Services.GameStatesService
{
    public class MainMenuGameState : IGameState
    {
        private readonly ISceneLoadingService _sceneLoadingService;
        private readonly LazyInject<IPooledObjectsCleanupService> _pooledObjectsCleanupService;
        private readonly IMainMenuPoolCleanupPolicy _mainMenuPoolCleanupPolicy;
        private readonly GameStateSceneOrchestrator _sceneOrchestrator;
        private readonly SignalBus _signalBus;

        public MainMenuGameState(
            ISceneLoadingService sceneLoadingService,
            LazyInject<IPooledObjectsCleanupService> pooledObjectsCleanupService,
            IMainMenuPoolCleanupPolicy mainMenuPoolCleanupPolicy,
            GameStateSceneOrchestrator sceneOrchestrator,
            SignalBus signalBus)
        {
            _sceneLoadingService = sceneLoadingService;
            _pooledObjectsCleanupService = pooledObjectsCleanupService;
            _mainMenuPoolCleanupPolicy = mainMenuPoolCleanupPolicy;
            _sceneOrchestrator = sceneOrchestrator;
            _signalBus = signalBus;
        }

        public GameState State => GameState.MainMenu;

        public async UniTask EnterAsync()
        {
            Time.timeScale = 1f;
            if (_mainMenuPoolCleanupPolicy.ConsumeDespawnPooledObjectsForThisMainMenuEntry())
            {
                _pooledObjectsCleanupService.Value.DespawnAllActive();
            }
            string menuSceneName = SceneNames.MenuScene.ToString();
            UnityEngine.SceneManagement.Scene menuScene = await _sceneOrchestrator.EnsureActiveSceneAsync(menuSceneName, _sceneLoadingService.LoadMenuAsync());
            Time.timeScale = 1f;
            await _sceneOrchestrator.WaitForSceneContextAsync(menuScene);

            _signalBus.Fire(new OpenWindowSignal(WindowId.MainMenu));
        }

        public void Exit()
        {
        }
    }
}
