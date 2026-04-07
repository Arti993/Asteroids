using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.GameStatesService
{
    public interface IGameState
    {
        GameState State { get; }

        UniTask EnterAsync();

        void Exit();
    }
}