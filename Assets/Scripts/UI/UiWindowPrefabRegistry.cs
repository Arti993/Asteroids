using System.Collections.Generic;
using Asteroids.Core.Signals;
using Asteroids.UI.Views;

namespace Asteroids.UI
{
    public class UiWindowPrefabRegistry : IUiWindowPrefabRegistry
    {
        private readonly Dictionary<WindowId, IWindowView> _prefabsByWindowId;

        public UiWindowPrefabRegistry(Dictionary<WindowId, IWindowView> prefabsByWindowId)
        {
            _prefabsByWindowId = prefabsByWindowId;
        }

        public bool TryGetPrefab(WindowId windowId, out IWindowView prefab)
        {
            return _prefabsByWindowId.TryGetValue(windowId, out prefab);
        }
    }
}
