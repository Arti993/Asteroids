using Cysharp.Threading.Tasks;

namespace Asteroids.UI.Views
{
    public interface IWindowView
    {
        void ApplyInactiveState();

        UniTask OpenAsync();

        UniTask CloseAsync();
    }
}
