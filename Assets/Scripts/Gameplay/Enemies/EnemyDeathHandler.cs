using System;
using Asteroids.Core.GameSession;
using Asteroids.Core.Services.ScoreService;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using Asteroids.Gameplay.Enemies.Asteroids;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies
{
    public class EnemyDeathHandler
    {
        private readonly IScoreService _scoreService;
        private readonly IEnemyActivityTracker _enemyActivityTracker;
        private readonly EffectsService _effectsService;
        private readonly EnemyScoreConfig _enemyScoreConfig;

        public EnemyDeathHandler(
            IScoreService scoreService,
            IEnemyActivityTracker enemyActivityTracker,
            EffectsService effectsService,
            EnemyScoreConfig enemyScoreConfig)
        {
            _scoreService = scoreService;
            _enemyActivityTracker = enemyActivityTracker;
            _effectsService = effectsService;
            _enemyScoreConfig = enemyScoreConfig;
        }

        public void HandleDeath<TEnemy>(
            EnemyScoreType scoreType,
            TEnemy enemy,
            ISpawner<TEnemy> enemySpawner,
            ISpawner<PooledParticleEffect> explosionSpawner,
            Action removeFromActive = null)
            where TEnemy : Component
        {
            if (enemy == null || enemySpawner == null)
            {
                return;
            }

            Vector3 deathPosition = enemy.transform.position;

            if (enemySpawner.Despawn(enemy) == false)
            {
                return;
            }

            int points = _enemyScoreConfig.GetPoints(scoreType);
            _scoreService.AddScore(points);
            _effectsService.SpawnExplosion(explosionSpawner, deathPosition);
            removeFromActive?.Invoke();
            _enemyActivityTracker.UnregisterEnemy();
        }
    }
}
