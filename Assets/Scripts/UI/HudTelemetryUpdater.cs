using System;
using Asteroids.Core.Services.PlayerLivesService;
using Asteroids.Core.Services.ScoreService;
using Asteroids.Core.Signals;
using Asteroids.UI.Models;
using UniRx;
using UnityEngine;
using Zenject;

namespace Asteroids.UI
{
    public class HudTelemetryUpdater : IInitializable, IDisposable
    {
        private readonly HudWindowModel _hudWindowModel;
        private readonly SignalBus _signalBus;
        private readonly IScoreService _scoreService;
        private readonly CompositeDisposable _scoreDisposables = new CompositeDisposable();
        private readonly IPlayerLivesService _playerLivesService;

        public HudTelemetryUpdater(
            HudWindowModel hudWindowModel,
            SignalBus signalBus,
            IScoreService scoreService,
            IPlayerLivesService playerLivesService)
        {
            _hudWindowModel = hudWindowModel;
            _signalBus = signalBus;
            _scoreService = scoreService;
            _playerLivesService = playerLivesService;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<GameOverSignal>(OnGameOver);
            _signalBus.Subscribe<WaveCountdownUpdatedSignal>(OnWaveCountdownUpdated);
            _scoreService.CurrentScore
                .Subscribe(_hudWindowModel.SetPoints)
                .AddTo(_scoreDisposables);
            _playerLivesService.RemainingLives
                .Subscribe(_hudWindowModel.SetPlayerLives)
                .AddTo(_scoreDisposables);
            ResetHudValues();
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<GameOverSignal>(OnGameOver);
            _signalBus.TryUnsubscribe<WaveCountdownUpdatedSignal>(OnWaveCountdownUpdated);
            _scoreDisposables.Dispose();
        }

        private void OnGameOver()
        {
            ResetHudValues();
        }

        private void OnWaveCountdownUpdated(WaveCountdownUpdatedSignal signal)
        {
            _hudWindowModel.SetWaveCountdown(signal.Message, signal.IsVisible);
        }

        private void ResetHudValues()
        {
            _hudWindowModel.SetPosition(Vector2.zero);
            _hudWindowModel.SetRotationAngle(0f);
            _hudWindowModel.SetSpeed(0f);
            _hudWindowModel.SetLaserHud(0, 0, 0f);
            _hudWindowModel.SetPoints(0);
            _hudWindowModel.SetWaveCountdown(string.Empty, false);
        }
    }
}
