using Asteroids.Core.Signals;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Asteroids.Core.Services.GameStatesService
{
    public class GameOverGameState : IGameState
    {
        private readonly SignalBus _signalBus;

        public GameOverGameState(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        public GameState State => GameState.GameOver;

        public UniTask EnterAsync()
        {
            Time.timeScale = 1f;
            _signalBus.Fire(new CloseWindowSignal(WindowId.Hud));
            _signalBus.Fire(new CloseWindowSignal(WindowId.Pause));
            _signalBus.Fire(new CloseWindowSignal(WindowId.Settings));
            _signalBus.Fire(new CloseWindowSignal(WindowId.Controls));
            _signalBus.Fire(new OpenWindowSignal(WindowId.GameOver));
            _signalBus.Fire<GameOverSignal>();
            return UniTask.CompletedTask;
        }

        public void Exit()
        {
            _signalBus.Fire(new CloseWindowSignal(WindowId.GameOver));
        }
    }
}
