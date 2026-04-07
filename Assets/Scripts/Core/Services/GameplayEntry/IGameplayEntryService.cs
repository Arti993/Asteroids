using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.GameplayEntry
{
    public interface IGameplayEntryService
    {
        UniTask RunAsync();
    }
}
