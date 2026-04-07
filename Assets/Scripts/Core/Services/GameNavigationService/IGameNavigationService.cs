using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.GameNavigationService
{
    public interface IGameNavigationService
    {
        UniTask GoToMainMenuAsync();

        UniTask RestartGameplayAsync();

        UniTask StartGameFromMenuAsync();

        void QuitApplication();
    }
}
