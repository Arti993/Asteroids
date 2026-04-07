using System;
using System.Threading;
using Asteroids.Data;
using Asteroids.Core.GameSession;
using Asteroids.Core.Signals;
using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Signals;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Enemies
{
    public class EnemyWaveCycleService : IInitializable, IDisposable
    {
        private const int RespawnDelaySeconds = 5;
        private const int MillisecondsPerSecond = 1000;
        private const int FirstWaveIndex = 1;
        private const int FirstPatternWaveIndex = 2;
        private const int PatternLength = 9;
        private const float PercentToMultiplier = 0.01f;

        private readonly SignalBus _signalBus;
        private readonly EnemyWaveConfig _enemyWaveConfig;
        private readonly IEnemyWaveSpawner _asteroidWaveSpawner;
        private readonly IEnemyWaveSpawner _ufoWaveSpawner;
        private readonly IEnemyActivityTracker _enemyActivityTracker;
        private CancellationTokenSource _respawnCancellationTokenSource;
        private Transform _currentShipTransform;
        private bool _isRespawnScheduled;
        private bool _isRespawnPendingForShip;
        private int _currentWaveIndex;
        private int _currentAsteroidCount;
        private int _currentUfoCount;
        private float _currentBigAsteroidSpeed;
        private float _currentSmallAsteroidSpeed;
        private float _currentUfoSpeed;

        public EnemyWaveCycleService(
            SignalBus signalBus,
            EnemyWaveConfig enemyWaveConfig,
            [Inject(Id = EnemyWaveSpawnerId.Asteroids)] IEnemyWaveSpawner asteroidWaveSpawner,
            [Inject(Id = EnemyWaveSpawnerId.Ufos)] IEnemyWaveSpawner ufoWaveSpawner,
            IEnemyActivityTracker enemyActivityTracker)
        {
            _signalBus = signalBus;
            _enemyWaveConfig = enemyWaveConfig;
            _asteroidWaveSpawner = asteroidWaveSpawner;
            _ufoWaveSpawner = ufoWaveSpawner;
            _enemyActivityTracker = enemyActivityTracker;
        }

        public void Initialize()
        {
            _enemyActivityTracker.Reset();
            _isRespawnScheduled = false;
            _isRespawnPendingForShip = false;
            ResetWaveProgression();
            _signalBus.Subscribe<ShipSpawnedSignal>(OnShipSpawned);
            _signalBus.Subscribe<GameOverSignal>(OnGameOver);
            _enemyActivityTracker.AllEnemiesCleared += OnAllEnemiesCleared;
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<ShipSpawnedSignal>(OnShipSpawned);
            _signalBus.TryUnsubscribe<GameOverSignal>(OnGameOver);
            _enemyActivityTracker.AllEnemiesCleared -= OnAllEnemiesCleared;
            _isRespawnScheduled = false;
            PublishCountdownHidden();
            CancelRespawnDelay();
        }

        private void OnShipSpawned(ShipSpawnedSignal signal)
        {
            _currentShipTransform = signal.ShipTransform;

            if (_enemyActivityTracker.ActiveEnemiesCount == 0)
            {
                _isRespawnPendingForShip = false;
                CancelRespawnDelay();
                SpawnNextWave();
                return;
            }

            if (_isRespawnPendingForShip == false || _enemyActivityTracker.ActiveEnemiesCount > 0)
            {
                return;
            }

            _isRespawnPendingForShip = false;
            CancelRespawnDelay();
            SpawnNextWave();
        }

        private void OnAllEnemiesCleared()
        {
            if (_isRespawnScheduled)
            {
                return;
            }

            _isRespawnScheduled = true;
            ScheduleRespawn().Forget();
        }

        private void OnGameOver()
        {
            CancelRespawnDelay();
            PublishCountdownHidden();
            _enemyActivityTracker.Reset();
            _isRespawnScheduled = false;
            _isRespawnPendingForShip = false;
            _currentShipTransform = null;
            ResetWaveProgression();
        }

        private async UniTaskVoid ScheduleRespawn()
        {
            try
            {
                CancelRespawnDelay();
                _respawnCancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = _respawnCancellationTokenSource.Token;

                try
                {
                    for (int secondsRemaining = RespawnDelaySeconds; secondsRemaining > 0; secondsRemaining--)
                    {
                        PublishCountdown(secondsRemaining);
                        await UniTask.Delay(
                            MillisecondsPerSecond,
                            cancellationToken: token);
                    }
                }
                catch (OperationCanceledException)
                {
                    PublishCountdownHidden();
                    return;
                }

                PublishCountdownHidden();
                CancelRespawnDelay();

                if (_currentShipTransform != null && _currentShipTransform.gameObject.activeInHierarchy)
                {
                    SpawnNextWave();
                }
                else
                {
                    _isRespawnPendingForShip = true;
                }
            }
            finally
            {
                _isRespawnScheduled = false;
            }
        }

        private void PublishCountdown(int secondsRemaining)
        {
            int nextWaveIndex = _currentWaveIndex + 1;
            _signalBus.Fire(new WaveCountdownUpdatedSignal($"Wave {nextWaveIndex} starts in {secondsRemaining}...", true));
        }

        private void PublishCountdownHidden()
        {
            _signalBus.Fire(new WaveCountdownUpdatedSignal(string.Empty, false));
        }

        private void CancelRespawnDelay()
        {
            if (_respawnCancellationTokenSource == null)
            {
                return;
            }

            _respawnCancellationTokenSource.Cancel();
            _respawnCancellationTokenSource.Dispose();
            _respawnCancellationTokenSource = null;
        }

        private void SpawnNextWave()
        {
            _isRespawnScheduled = false;

            if (_currentShipTransform == null || _enemyWaveConfig == null)
            {
                return;
            }

            _currentWaveIndex++;
            if (_currentWaveIndex > FirstWaveIndex)
            {
                ApplyProgressionForCurrentWave();
            }

            _asteroidWaveSpawner.SpawnWave(
                _currentShipTransform,
                _currentAsteroidCount,
                _currentBigAsteroidSpeed,
                _currentSmallAsteroidSpeed);
            _ufoWaveSpawner.SpawnWave(_currentShipTransform, _currentUfoCount, _currentUfoSpeed, 0f);
        }

        private void ResetWaveProgression()
        {
            if (_enemyWaveConfig == null)
            {
                return;
            }

            _currentWaveIndex = 0;
            _currentAsteroidCount = Mathf.Max(0, _enemyWaveConfig.InitialAsteroidsPerWave);
            _currentUfoCount = Mathf.Max(0, _enemyWaveConfig.InitialUfosPerWave);
            _currentBigAsteroidSpeed = Mathf.Max(0f, _enemyWaveConfig.BigAsteroidSpeed);
            _currentSmallAsteroidSpeed = Mathf.Max(0f, _enemyWaveConfig.SmallAsteroidSpeed);
            _currentUfoSpeed = Mathf.Max(0f, _enemyWaveConfig.UfoSpeed);
        }

        private void ApplyProgressionForCurrentWave()
        {
            int patternWave = GetPatternWaveIndex(_currentWaveIndex);
            float speedMultiplier = 1f + Mathf.Max(0f, _enemyWaveConfig.SpeedIncreasePercent) * PercentToMultiplier;

            switch (patternWave)
            {
                case 2:
                case 5:
                case 8:
                    _currentBigAsteroidSpeed *= speedMultiplier;
                    _currentSmallAsteroidSpeed *= speedMultiplier;
                    break;

                case 3:
                case 6:
                case 9:
                    _currentUfoSpeed *= speedMultiplier;
                    break;

                case 4:
                case 7:
                    _currentAsteroidCount += Mathf.Max(0, _enemyWaveConfig.AsteroidCountIncrease);
                    break;

                case 10:
                    _currentUfoCount += Mathf.Max(0, _enemyWaveConfig.UfoCountIncrease);
                    break;
            }
        }

        private int GetPatternWaveIndex(int waveIndex)
        {
            if (waveIndex <= FirstWaveIndex)
            {
                return FirstWaveIndex;
            }

            int patternOffset = (waveIndex - FirstPatternWaveIndex) % PatternLength;
            return FirstPatternWaveIndex + patternOffset;
        }
    }
}
