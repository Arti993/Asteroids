using System;
using Asteroids.Core.GameSession;
using Asteroids.Core.Signals;
using Asteroids.Gameplay.Signals;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Enemies
{
    public class EnemyWaveLifecycleService : IInitializable, IDisposable
    {
        private const int RespawnDelaySeconds = 5;

        private readonly SignalBus _signalBus;
        private readonly IEnemyActivityTracker _enemyActivityTracker;
        private readonly EnemyWaveRespawnTimer _enemyWaveRespawnTimer;
        private readonly EnemyWaveProgressionService _enemyWaveProgressionService;
        private readonly EnemyWaveSpawnService _enemyWaveSpawnService;
        private Transform _currentShipTransform;
        private bool _isRespawnPendingForShip;

        public EnemyWaveLifecycleService(
            SignalBus signalBus,
            IEnemyActivityTracker enemyActivityTracker,
            EnemyWaveRespawnTimer enemyWaveRespawnTimer,
            EnemyWaveProgressionService enemyWaveProgressionService,
            EnemyWaveSpawnService enemyWaveSpawnService)
        {
            _signalBus = signalBus;
            _enemyActivityTracker = enemyActivityTracker;
            _enemyWaveRespawnTimer = enemyWaveRespawnTimer;
            _enemyWaveProgressionService = enemyWaveProgressionService;
            _enemyWaveSpawnService = enemyWaveSpawnService;
        }

        public void Initialize()
        {
            _enemyActivityTracker.Reset();
            _isRespawnPendingForShip = false;
            _enemyWaveProgressionService.Reset();
            _signalBus.Subscribe<ShipSpawnedSignal>(OnShipSpawned);
            _signalBus.Subscribe<GameOverSignal>(OnGameOver);
            _enemyActivityTracker.AllEnemiesCleared += OnAllEnemiesCleared;
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<ShipSpawnedSignal>(OnShipSpawned);
            _signalBus.TryUnsubscribe<GameOverSignal>(OnGameOver);
            _enemyActivityTracker.AllEnemiesCleared -= OnAllEnemiesCleared;
            _enemyWaveRespawnTimer.Cancel();
            PublishCountdownHidden();
        }

        private void OnShipSpawned(ShipSpawnedSignal signal)
        {
            _currentShipTransform = signal.ShipTransform;

            if (_enemyActivityTracker.ActiveEnemiesCount == 0)
            {
                _isRespawnPendingForShip = false;
                _enemyWaveRespawnTimer.Cancel();
                SpawnNextWave();
                return;
            }

            if (_isRespawnPendingForShip == false || _enemyActivityTracker.ActiveEnemiesCount > 0)
            {
                return;
            }

            _isRespawnPendingForShip = false;
            SpawnNextWave();
        }

        private void OnAllEnemiesCleared()
        {
            if (_enemyWaveRespawnTimer.IsRunning)
            {
                return;
            }

            _enemyWaveRespawnTimer.Start(
                RespawnDelaySeconds,
                PublishCountdown,
                HandleRespawnTimerCompleted);
        }

        private void OnGameOver()
        {
            _enemyWaveRespawnTimer.Cancel();
            PublishCountdownHidden();
            _enemyActivityTracker.Reset();
            _isRespawnPendingForShip = false;
            _currentShipTransform = null;
            _enemyWaveProgressionService.Reset();
        }

        private void HandleRespawnTimerCompleted()
        {
            PublishCountdownHidden();

            if (_currentShipTransform != null && _currentShipTransform.gameObject.activeInHierarchy)
            {
                SpawnNextWave();
                return;
            }

            _isRespawnPendingForShip = true;
        }

        private void PublishCountdown(int secondsRemaining)
        {
            int nextWaveIndex = _enemyWaveProgressionService.CurrentWaveIndex + 1;
            _signalBus.Fire(new WaveCountdownUpdatedSignal($"Wave {nextWaveIndex} starts in {secondsRemaining}...", true));
        }

        private void PublishCountdownHidden()
        {
            _signalBus.Fire(new WaveCountdownUpdatedSignal(string.Empty, false));
        }

        private void SpawnNextWave()
        {
            if (_currentShipTransform == null)
            {
                return;
            }

            _enemyWaveProgressionService.AdvanceWave();
            _enemyWaveSpawnService.SpawnWave(
                _currentShipTransform,
                _enemyWaveProgressionService.CurrentAsteroidCount,
                _enemyWaveProgressionService.CurrentBigAsteroidSpeed,
                _enemyWaveProgressionService.CurrentSmallAsteroidSpeed,
                _enemyWaveProgressionService.CurrentUfoCount,
                _enemyWaveProgressionService.CurrentUfoSpeed);
        }
    }
}
