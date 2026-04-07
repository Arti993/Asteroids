using Cysharp.Threading.Tasks;
using Zenject;

namespace Asteroids.Core.Services.GameStatesService
{
    public class GameStateService : IGameStateService
    {
        private readonly DiContainer _container;
        private IGameState _currentState;

        [Inject]
        public GameStateService(DiContainer container)
        {
            _container = container;
        }

        public GameState CurrentState => _currentState?.State ?? GameState.Boot;

        public async UniTask EnterStateAsync(GameState state)
        {
            await EnterStateInternalAsync(state, fullGameplaySession: false);
        }

        public async UniTask EnterGameplayWithFullSessionAsync()
        {
            await EnterStateInternalAsync(GameState.Gameplay, fullGameplaySession: true);
        }

        private async UniTask EnterStateInternalAsync(GameState state, bool fullGameplaySession)
        {
            if (_currentState != null && _currentState.State == state)
            {
                if (state != GameState.Gameplay || fullGameplaySession == false)
                {
                    return;
                }
            }

            IGameState nextState = ResolveState(state);

            if (fullGameplaySession == false
                && _currentState != null
                && _currentState.State == GameState.Pause
                && state == GameState.Gameplay)
            {
                _currentState.Exit();
                _currentState = nextState;
                return;
            }

            _currentState?.Exit();

            _currentState = nextState;
            await _currentState.EnterAsync();
        }

        private IGameState ResolveState(GameState state)
        {
            return _container.ResolveId<IGameState>(state);
        }
    }
}
