using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.ScreenFadeService
{
    public interface IScreenFadeService
    {
        void SnapToBlack();

        UniTask FadeOutAsync();

        UniTask FadeInAsync();

        UniTask FadeInAfterSnapAsync();
    }
}
