using Asteroids.Core.Services.GameStatesService;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Asteroids.Core.Bootstrap
{
    public class MainMenuBootstrap : IInitializable
    {
        private readonly IGameStateService _gameStateService;

        public MainMenuBootstrap(IGameStateService gameStateService)
        {
            _gameStateService = gameStateService;
        }

        public void Initialize()
        {
            _gameStateService.EnterStateAsync(GameState.MainMenu).Forget();
        }
    }
}
