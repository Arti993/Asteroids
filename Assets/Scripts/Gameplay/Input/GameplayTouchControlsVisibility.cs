using Asteroids.Core.Services.InputService;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Input
{
    public sealed class GameplayTouchControlsVisibility : MonoBehaviour
    {
        private GameplayInputRuntimeOptions _options;

        [Inject]
        private void Construct(GameplayInputRuntimeOptions options)
        {
            _options = options;
        }

        private void Start()
        {
            if (_options != null && _options.UseMobileGameplay == false)
            {
                gameObject.SetActive(false);
            }
        }

        public void SetPanelActive(bool isActive)
        {
            if (gameObject.activeSelf == isActive)
            {
                return;
            }

            gameObject.SetActive(isActive);
        }
    }
}
