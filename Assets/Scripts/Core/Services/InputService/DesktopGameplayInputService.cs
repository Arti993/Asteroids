using Asteroids.Core.Services.GameStatesService;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Asteroids.Core.Services.InputService
{
    public sealed class DesktopGameplayInputService : IInputService, ITickable
    {
        private readonly IGameStateService _gameStateMachine;

        public DesktopGameplayInputService(IGameStateService gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        }

        public bool IsRocketFireHeld()
        {
            if (_gameStateMachine.CurrentState != GameState.Gameplay)
            {
                return false;
            }

            return Input.GetMouseButton(0);
        }

        public bool GetLaserFireDown()
        {
            return Input.GetKeyDown(KeyCode.Space);
        }

        public void Tick()
        {
            if (Input.GetKeyDown(KeyCode.Escape) == false)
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
    }
}
