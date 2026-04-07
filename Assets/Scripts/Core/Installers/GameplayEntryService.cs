using Asteroids.Core.GameSession;
using Asteroids.Core.Services.GameplayEntry;
using Asteroids.Core.Services.PlayerLivesService;
using Asteroids.Core.Services.ScoreService;
using Asteroids.Core.Signals;
using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Ship;
using Asteroids.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Asteroids.Core.Installers
{
    public class GameplayEntryService : IGameplayEntryService
    {
        private readonly ShipSpawner _shipSpawner;
        private readonly IPlayerLivesService _playerLivesService;
        private readonly UiWindowsController _uiWindows;
        private readonly IScoreService _scoreService;
        private readonly IEnemyActivityTracker _enemyActivityTracker;
        private readonly IEnemyWaveSpawner _asteroidWaveSpawner;
        private readonly IEnemyWaveSpawner _ufoWaveSpawner;
        private readonly IPooledObjectsCleanupService _pooledObjectsCleanupService;

        public GameplayEntryService(
            UiWindowsController uiWindows,
            ShipSpawner shipSpawner,
            IPlayerLivesService playerLivesService,
            IScoreService scoreService,
            IEnemyActivityTracker enemyActivityTracker,
            [Inject(Id = EnemyWaveSpawnerId.Asteroids)] IEnemyWaveSpawner asteroidWaveSpawner,
            [Inject(Id = EnemyWaveSpawnerId.Ufos)] IEnemyWaveSpawner ufoWaveSpawner,
            IPooledObjectsCleanupService pooledObjectsCleanupService)
        {
            _uiWindows = uiWindows;
            _shipSpawner = shipSpawner;
            _playerLivesService = playerLivesService;
            _scoreService = scoreService;
            _enemyActivityTracker = enemyActivityTracker;
            _asteroidWaveSpawner = asteroidWaveSpawner;
            _ufoWaveSpawner = ufoWaveSpawner;
            _pooledObjectsCleanupService = pooledObjectsCleanupService;
        }

        public async UniTask RunAsync()
        {
            _enemyActivityTracker.Reset();

            _pooledObjectsCleanupService.DespawnAllActive();

            await _uiWindows.CloseWindowAsync(WindowId.MainMenu);
            await _uiWindows.CloseWindowAsync(WindowId.Pause);
            await _uiWindows.CloseWindowAsync(WindowId.Settings);
            await _uiWindows.CloseWindowAsync(WindowId.Controls);
            await _uiWindows.CloseWindowAsync(WindowId.GameOver);

            _uiWindows.EnsureGameplayWindowsCreatedInactive();

            await _uiWindows.OpenWindowAsync(WindowId.Hud);

            _scoreService.ResetScore();
            _playerLivesService.ResetLives();
            _asteroidWaveSpawner.DespawnAllActive();
            _ufoWaveSpawner.DespawnAllActive();
            _shipSpawner.Spawn();

            Time.timeScale = 1f;
        }
    }
}
