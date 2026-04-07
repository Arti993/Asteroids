using System;
using Asteroids.Core.Services.GameStatesService;
using Asteroids.Core.Signals;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Asteroids.Core.Bootstrap
{
    public class GameplayBootstrap : IInitializable, IDisposable
    {
        private readonly IGameStateService _gameStateService;
        private readonly SignalBus _signalBus;

        [Inject]
        public GameplayBootstrap(IGameStateService gameStateService, SignalBus signalBus)
        {
            _gameStateService = gameStateService;
            _signalBus = signalBus;
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        public void Initialize()
        {
            _signalBus.Subscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        private void OnPlayerDied()
        {
            _gameStateService.EnterStateAsync(GameState.GameOver).Forget();
        }
    }
}
