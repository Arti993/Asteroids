using UnityEngine;

namespace Asteroids.UI
{
    public class UiWindowsParent : MonoBehaviour
    {
        [SerializeField] private RectTransform _hudRoot;
        [SerializeField] private RectTransform _windowsRoot;

        public Transform HudRoot => _hudRoot;
        public Transform WindowsRoot => _windowsRoot;
    }
}
