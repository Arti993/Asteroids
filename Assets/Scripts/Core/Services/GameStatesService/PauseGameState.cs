using Asteroids.Core.Signals;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Asteroids.Core.Services.GameStatesService
{
    public class PauseGameState : IGameState
    {
        private readonly SignalBus _signalBus;

        public PauseGameState(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        public GameState State => GameState.Pause;

        public UniTask EnterAsync()
        {
            Time.timeScale = 0f;
            _signalBus.Fire(new OpenWindowSignal(WindowId.Pause));
            return UniTask.CompletedTask;
        }

        public void Exit()
        {
            Time.timeScale = 1f;
            _signalBus.Fire(new CloseWindowSignal(WindowId.Pause));
            _signalBus.Fire(new CloseWindowSignal(WindowId.Controls));
        }
    }
}
