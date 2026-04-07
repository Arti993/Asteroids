using Asteroids.Core.Signals;
using Asteroids.UI.Views;

namespace Asteroids.UI
{
    public interface IUiWindowPrefabRegistry
    {
        bool TryGetPrefab(WindowId windowId, out IWindowView prefab);
    }
}
