using Asteroids.Gameplay.Enemies.Asteroids;
using Asteroids.Gameplay.Enemies.Ufos;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies
{
    public class EnemyWaveSpawnService
    {
        private readonly AsteroidSpawner _asteroidSpawner;
        private readonly UfoSpawner _ufoSpawner;

        public EnemyWaveSpawnService(
            AsteroidSpawner asteroidSpawner,
            UfoSpawner ufoSpawner)
        {
            _asteroidSpawner = asteroidSpawner;
            _ufoSpawner = ufoSpawner;
        }

        public void SpawnWave(
            Transform shipTransform,
            int asteroidCount,
            float bigAsteroidSpeed,
            float smallAsteroidSpeed,
            int ufoCount,
            float ufoSpeed)
        {
            if (shipTransform == null)
            {
                return;
            }

            _asteroidSpawner.SpawnWave(
                shipTransform,
                asteroidCount,
                bigAsteroidSpeed,
                smallAsteroidSpeed);
            _ufoSpawner.SpawnWave(shipTransform, ufoCount, ufoSpeed, 0f);
        }
    }
}
