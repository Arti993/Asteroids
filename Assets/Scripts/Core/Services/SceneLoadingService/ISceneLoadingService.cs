using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.SceneLoadingService
{
    public interface ISceneLoadingService
    {
        void LoadMenu();

        void LoadGameplay();

        void ReloadGameplay();

        void Quit();

        UniTask LoadMenuAsync();

        UniTask LoadMenuInitialAsync();

        UniTask LoadGameplayAsync();

        UniTask ReloadGameplayAsync();
    }
}
