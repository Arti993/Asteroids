using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.GameStatesService
{
    public interface IGameStateService
    {
        GameState CurrentState { get; }

        UniTask EnterStateAsync(GameState state);

        UniTask EnterGameplayWithFullSessionAsync();
    }
}
