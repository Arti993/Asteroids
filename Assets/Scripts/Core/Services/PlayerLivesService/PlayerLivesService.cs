using Asteroids.Core.Signals;
using UniRx;
using Zenject;

namespace Asteroids.Core.Services.PlayerLivesService
{
    public class PlayerLivesService : IPlayerLivesService
    {
        private readonly PlayerLivesSettings _settings;
        private readonly SignalBus _signalBus;
        private readonly ReactiveProperty<int> _remainingLives = new ReactiveProperty<int>();

        public PlayerLivesService(PlayerLivesSettings settings, SignalBus signalBus)
        {
            _settings = settings;
            _signalBus = signalBus;
        }

        public IReadOnlyReactiveProperty<int> RemainingLives => _remainingLives;

        public void ResetLives()
        {
            _remainingLives.Value = _settings.InitialLives;
        }

        public bool TryConsumeLife()
        {
            if (_remainingLives.Value <= 0)
            {
                return false;
            }

            int nextLivesCount = _remainingLives.Value - 1;
            _remainingLives.Value = nextLivesCount;

            if (nextLivesCount <= 0)
            {
                _signalBus.Fire<PlayerDiedSignal>();
                return false;
            }

            return true;
        }
    }
}
