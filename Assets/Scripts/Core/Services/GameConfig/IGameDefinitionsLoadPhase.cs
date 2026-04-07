using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.GameConfig
{
    public interface IGameDefinitionsLoadPhase
    {
        UniTask EnsureLoadedAsync();
    }
}
