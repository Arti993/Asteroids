using Asteroids.Core.Constants;
using Asteroids.Core.Services.GameConfig;
using Asteroids.Core.Services.GameplayEntry;
using Asteroids.Core.Services.SceneLoadingService;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Asteroids.Core.Services.GameStatesService
{
    public class GameplayGameState : IGameState
    {
        private readonly ISceneLoadingService _sceneLoadingService;
        private readonly GameStateSceneOrchestrator _sceneOrchestrator;
        private readonly IGameplayConfigPrefabHydrator _gameplayConfigPrefabHydrator;

        public GameplayGameState(
            ISceneLoadingService sceneLoadingService,
            GameStateSceneOrchestrator sceneOrchestrator,
            IGameplayConfigPrefabHydrator gameplayConfigPrefabHydrator)
        {
            _sceneLoadingService = sceneLoadingService;
            _sceneOrchestrator = sceneOrchestrator;
            _gameplayConfigPrefabHydrator = gameplayConfigPrefabHydrator;
        }

        public GameState State => GameState.Gameplay;

        public async UniTask EnterAsync()
        {
            _gameplayConfigPrefabHydrator.HydrateGameplayPrefabs();
            string gameplaySceneName = SceneNames.GameplayScene.ToString();
            UnityEngine.SceneManagement.Scene gameplayScene = await _sceneOrchestrator.EnsureActiveSceneAsync(gameplaySceneName, _sceneLoadingService.LoadGameplayAsync());
            Time.timeScale = 1f;
            await _sceneOrchestrator.WaitForSceneContextAsync(gameplayScene);
            Zenject.DiContainer container = _sceneOrchestrator.GetContainer(gameplayScene);
            IGameplayEntryService entry = container.Resolve<IGameplayEntryService>();
            await entry.RunAsync();
        }

        public void Exit()
        {
        }
    }
}
