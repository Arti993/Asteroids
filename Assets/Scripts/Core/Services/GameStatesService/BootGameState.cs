using Asteroids.Core.Services.SceneLoadingService;
using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.GameStatesService
{
    public class BootGameState : IGameState
    {
        private readonly ISceneLoadingService _sceneLoadingService;

        public BootGameState(ISceneLoadingService sceneLoadingService)
        {
            _sceneLoadingService = sceneLoadingService;
        }

        public GameState State => GameState.Boot;

        public async UniTask EnterAsync()
        {
            await _sceneLoadingService.LoadMenuInitialAsync();
        }

        public void Exit()
        {
        }
    }
}
