using UniRx;

namespace Asteroids.Core.Services.PlayerLivesService
{
    public interface IPlayerLivesService
    {
        IReadOnlyReactiveProperty<int> RemainingLives { get; }

        void ResetLives();
        bool TryConsumeLife();
    }
}
