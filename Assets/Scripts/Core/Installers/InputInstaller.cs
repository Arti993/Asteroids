using Asteroids.Core.Services.Controls;
using Asteroids.Core.Services.InputService;
using Asteroids.Gameplay.Input;
using UnityEngine;
using Zenject;

namespace Asteroids.Core.Installers
{
    public class InputInstaller : MonoInstaller
    {
        [SerializeField] private GameplayInputMode _gameplayInputMode = GameplayInputMode.Auto;
        [SerializeField] private MobileTouchWeaponPanel _touchWeaponPanel;
        [SerializeField] private GameplayTouchControlsVisibility _touchControlsVisibility;
        [SerializeField] private MobileShipMovementInput _mobileShipMovementInput;

        public override void InstallBindings()
        {
            GameplayInputRuntimeOptions options = new GameplayInputRuntimeOptions(_gameplayInputMode);

            Container.BindInstance(options);
            Container.Bind<IGameplayControlsPlatformProvider>().FromInstance(options).AsSingle();

            MobileTouchWeaponPanel touchWeaponPanel = null;
            GameplayTouchControlsVisibility touchControlsVisibility = null;
            MobileShipMovementInput mobileShipMovementInput = null;

            bool useMobileBindings = options.UseMobileGameplay
                && TryResolveMobileSceneComponents(
                    out touchWeaponPanel,
                    out touchControlsVisibility,
                    out mobileShipMovementInput);

            if (useMobileBindings)
            {
                Container.BindInstance(touchWeaponPanel);
                Container.BindInstance(touchControlsVisibility);
                Container.BindInterfacesAndSelfTo<MobileGameplayInputService>().AsSingle();
                Container.Bind<IShipMovementInput>().FromInstance(mobileShipMovementInput).AsSingle();
            }
            else
            {
                Container.Bind<KeyboardShipMovementInput>().AsSingle();
                Container.BindInterfacesAndSelfTo<DesktopGameplayInputService>().AsSingle();
                Container.Bind<IShipMovementInput>().To<KeyboardShipMovementInput>().FromResolve();
            }
        }

        private bool TryResolveMobileSceneComponents(
            out MobileTouchWeaponPanel touchWeaponPanel,
            out GameplayTouchControlsVisibility touchControlsVisibility,
            out MobileShipMovementInput mobileShipMovementInput)
        {
            touchWeaponPanel = _touchWeaponPanel;
            touchControlsVisibility = _touchControlsVisibility;
            mobileShipMovementInput = _mobileShipMovementInput;

            return touchWeaponPanel != null
                && touchControlsVisibility != null
                && mobileShipMovementInput != null;
        }
    }
}
