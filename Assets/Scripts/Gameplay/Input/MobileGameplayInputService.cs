using System;
using Asteroids.Core.Services.GameStatesService;
using Asteroids.Core.Services.InputService;
using Asteroids.Core.Signals;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Input
{
    public sealed class MobileGameplayInputService : IInputService, ITickable, IInitializable, IDisposable
    {
        private readonly IGameStateService _gameStateMachine;
        private readonly MobileTouchWeaponPanel _touchWeaponPanel;
        private readonly GameplayInputRuntimeOptions _options;
        private readonly GameplayTouchControlsVisibility _touchControlsVisibility;
        private readonly SignalBus _signalBus;

        private bool _hasBlockingWindowOpen;

        public MobileGameplayInputService(
            IGameStateService gameStateMachine,
            MobileTouchWeaponPanel touchWeaponPanel,
            GameplayInputRuntimeOptions options,
            GameplayTouchControlsVisibility touchControlsVisibility,
            SignalBus signalBus)
        {
            _gameStateMachine = gameStateMachine;
            _touchWeaponPanel = touchWeaponPanel;
            _options = options;
            _touchControlsVisibility = touchControlsVisibility;
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<OpenWindowSignal>(OnOpenWindow);
            _signalBus.Subscribe<CloseWindowSignal>(OnCloseWindow);
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<OpenWindowSignal>(OnOpenWindow);
            _signalBus.Unsubscribe<CloseWindowSignal>(OnCloseWindow);
        }

        public bool IsRocketFireHeld()
        {
            if (_gameStateMachine.CurrentState != GameState.Gameplay)
            {
                return false;
            }

            return _touchWeaponPanel != null && _touchWeaponPanel.IsRocketAutoFireEnabled();
        }

        public bool GetLaserFireDown()
        {
            return _touchWeaponPanel != null && _touchWeaponPanel.ConsumeLaserFireRequested();
        }

        public void Tick()
        {
            if (_touchWeaponPanel != null)
            {
                _touchWeaponPanel.RefreshPauseButtonForState(_gameStateMachine.CurrentState);
            }

            if (_hasBlockingWindowOpen && _gameStateMachine.CurrentState == GameState.Gameplay)
            {
                _hasBlockingWindowOpen = false;
            }

            RefreshTouchControlsVisibility();

            bool pauseRequestedFromKeyboard = UnityEngine.Input.GetKeyDown(KeyCode.Escape);
            bool pauseRequestedFromButton = _touchWeaponPanel != null && _touchWeaponPanel.ConsumePauseRequested();

            if (pauseRequestedFromKeyboard == false && pauseRequestedFromButton == false)
            {
                return;
            }

            if (_gameStateMachine.CurrentState == GameState.Gameplay)
            {
                _gameStateMachine.EnterStateAsync(GameState.Pause).Forget();
                return;
            }

            if (_gameStateMachine.CurrentState == GameState.Pause)
            {
                _gameStateMachine.EnterStateAsync(GameState.Gameplay).Forget();
            }
        }

        private void OnOpenWindow(OpenWindowSignal signal)
        {
            if (signal.WindowId == WindowId.Hud)
            {
                return;
            }

            _hasBlockingWindowOpen = true;
            RefreshTouchControlsVisibility();
        }

        private void OnCloseWindow(CloseWindowSignal signal)
        {
            if (signal.WindowId == WindowId.Hud)
            {
                return;
            }

            RefreshTouchControlsVisibility();
        }

        private void RefreshTouchControlsVisibility()
        {
            if (_touchControlsVisibility == null)
            {
                return;
            }

            bool isVisible = _options.UseMobileGameplay
                && _hasBlockingWindowOpen == false
                && _gameStateMachine.CurrentState == GameState.Gameplay;
            _touchControlsVisibility.SetPanelActive(isVisible);
        }
    }
}
