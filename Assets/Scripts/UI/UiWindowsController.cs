using System;
using System.Collections.Generic;
using Asteroids.Core.Constants;
using Asteroids.Core.Signals;
using Asteroids.UI.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Asteroids.UI
{
    public class UiWindowsController : IDisposable
    {
        private static readonly WindowId[] s_gameplayWindowsToCreateInactive =
        {
            WindowId.Pause,
            WindowId.Settings,
            WindowId.GameOver,
            WindowId.Controls
        };

        private readonly DiContainer _container;
        private readonly IUiWindowPrefabRegistry _windowPrefabRegistry;
        private readonly UiWindowsParent _windowsParent;
        private readonly Dictionary<WindowId, IWindowView> _windowInstances = new Dictionary<WindowId, IWindowView>();

        public UiWindowsController(
            DiContainer container,
            IUiWindowPrefabRegistry windowPrefabRegistry,
            UiWindowsParent windowsParent)
        {
            _container = container;
            _windowPrefabRegistry = windowPrefabRegistry;
            _windowsParent = windowsParent;
        }

        public void Dispose()
        {
            foreach (IWindowView window in _windowInstances.Values)
            {
                if (window is Component component && component != null)
                {
                    UnityEngine.Object.Destroy(component.gameObject);
                }
            }

            _windowInstances.Clear();
        }

        public void EnsureGameplayWindowsCreatedInactive()
        {
            foreach (WindowId windowId in s_gameplayWindowsToCreateInactive)
            {
                if (_windowInstances.ContainsKey(windowId))
                {
                    continue;
                }

                if (TryBuildWindowInstance(windowId, out IWindowView windowView) == false)
                {
                    continue;
                }

                windowView.ApplyInactiveState();
            }
        }

        public UniTask OpenWindowAsync(WindowId windowId)
        {
            if (_windowInstances.TryGetValue(windowId, out IWindowView cachedWindow))
            {
                if (cachedWindow is Component cachedComponent && cachedComponent.gameObject.activeSelf)
                {
                    return UniTask.CompletedTask;
                }

                return cachedWindow.OpenAsync();
            }

            if (TryBuildWindowInstance(windowId, out IWindowView windowView) == false)
            {
                return UniTask.CompletedTask;
            }

            return windowView.OpenAsync();
        }

        private bool TryBuildWindowInstance(WindowId windowId, out IWindowView windowView)
        {
            windowView = null;

            if (_windowPrefabRegistry.TryGetPrefab(windowId, out IWindowView prefabSource) == false)
            {
                Debug.LogWarning($"UI prefab for {windowId} is not registered.");
                return false;
            }

            if (prefabSource is Component prefabComponent == false)
            {
                Debug.LogWarning($"UI prefab for {windowId} must be a Component.");
                return false;
            }

            Transform parent = GetWindowParent(windowId);
            GameObject windowObject = _container.InstantiatePrefab(prefabComponent, parent);
            IWindowView view = windowObject.GetComponent<IWindowView>();
            if (view == null)
            {
                Debug.LogWarning($"UI prefab for {windowId} does not implement IWindowView.");
                return false;
            }

            _windowInstances[windowId] = view;
            windowView = view;
            return true;
        }

        private Transform GetWindowParent(WindowId windowId)
        {
            if (windowId == WindowId.Hud && _windowsParent.HudRoot != null)
            {
                return _windowsParent.HudRoot;
            }

            return _windowsParent.WindowsRoot;
        }

        public async UniTask CloseWindowAsync(WindowId windowId)
        {
            if (windowId == WindowId.MainMenu && SceneManager.GetActiveScene().name == SceneNames.MenuScene.ToString())
            {
                return;
            }

            if (_windowInstances.TryGetValue(windowId, out IWindowView view) == false)
            {
                return;
            }

            if (view is Component component)
            {
                if (component == null)
                {
                    _windowInstances.Remove(windowId);
                    return;
                }

                if (component.gameObject.activeSelf == false)
                {
                    return;
                }
            }

            await view.CloseAsync();
        }
    }
}
