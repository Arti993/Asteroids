using UnityEngine;
using Asteroids.Core.Services.Controls;

namespace Asteroids.Core.Services.InputService
{
    public sealed class GameplayInputRuntimeOptions : IGameplayControlsPlatformProvider
    {
        private readonly GameplayInputMode _mode;

        public GameplayInputRuntimeOptions(GameplayInputMode mode)
        {
            _mode = mode;
        }

        public bool UseMobileGameplay
        {
            get
            {
                if (_mode == GameplayInputMode.ForceMobile)
                {
                    return true;
                }

                if (_mode == GameplayInputMode.ForceDesktop)
                {
                    return false;
                }

                return Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld;
            }
        }

        public bool UseMobileControls => UseMobileGameplay;
    }
}
