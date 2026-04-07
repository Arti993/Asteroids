using Asteroids.Core.Services.PlayerRecordService;
using Asteroids.Core.Services.ScoreService;
using Asteroids.Core.Signals;
using Asteroids.UI.Models;
using Zenject;

namespace Asteroids.UI
{
    public class GameOverTelemetryUpdater : IInitializable, System.IDisposable
    {
        private readonly SignalBus _signalBus;
        private readonly IScoreService _scoreService;
        private readonly IPlayerRecordService _playerRecordService;
        private readonly GameOverWindowModel _gameOverWindowModel;

        public GameOverTelemetryUpdater(
            SignalBus signalBus,
            IScoreService scoreService,
            IPlayerRecordService playerRecordService,
            GameOverWindowModel gameOverWindowModel)
        {
            _signalBus = signalBus;
            _scoreService = scoreService;
            _playerRecordService = playerRecordService;
            _gameOverWindowModel = gameOverWindowModel;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<GameOverSignal>(OnGameOver);
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<GameOverSignal>(OnGameOver);
        }

        private void OnGameOver()
        {
            int currentScore = _scoreService.GetCurrentScore();
            _playerRecordService.TryUpdateRecord(currentScore);
            _gameOverWindowModel.SetRecord(_playerRecordService.GetRecord());
        }
    }
}
