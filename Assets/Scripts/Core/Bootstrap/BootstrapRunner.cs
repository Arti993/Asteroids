using Asteroids.Core.Services.GameConfig;
using Asteroids.Core.Services.GameStatesService;
using Asteroids.Core.Web;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Asteroids.Core.Bootstrap
{
    public class BootstrapRunner : IInitializable
    {
        private const string GameStartedEventName = "game_started";

        private readonly IGameDefinitionsLoadPhase _gameDefinitionsLoadPhase;
        private readonly LazyInject<IGameStateService> _gameStateService;

        [Inject]
        public BootstrapRunner(
            IGameDefinitionsLoadPhase gameDefinitionsLoadPhase,
            LazyInject<IGameStateService> gameStateService)
        {
            _gameDefinitionsLoadPhase = gameDefinitionsLoadPhase;
            _gameStateService = gameStateService;
        }

        public void Initialize()
        {
            StartBootAsync().Forget();
        }

        private async UniTaskVoid StartBootAsync()
        {
            await UniTask.NextFrame();

            await _gameDefinitionsLoadPhase.EnsureLoadedAsync();

            WebGlAnalyticsBridge.LogEvent(GameStartedEventName);

            await _gameStateService.Value.EnterStateAsync(GameState.Boot);
        }
    }
}
