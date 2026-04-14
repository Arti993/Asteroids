using Asteroids.Data;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies
{
    public class EnemyWaveProgressionService
    {
        private const int FirstWaveIndex = 1;
        private const int FirstPatternWaveIndex = 2;
        private const int PatternLength = 9;
        private const float PercentToMultiplier = 0.01f;

        private readonly EnemyWaveConfig _enemyWaveConfig;

        public EnemyWaveProgressionService(EnemyWaveConfig enemyWaveConfig)
        {
            _enemyWaveConfig = enemyWaveConfig;
        }

        public int CurrentWaveIndex { get; private set; }

        public int CurrentAsteroidCount { get; private set; }

        public int CurrentUfoCount { get; private set; }

        public float CurrentBigAsteroidSpeed { get; private set; }

        public float CurrentSmallAsteroidSpeed { get; private set; }

        public float CurrentUfoSpeed { get; private set; }

        public void Reset()
        {
            if (_enemyWaveConfig == null)
            {
                return;
            }

            CurrentWaveIndex = 0;
            CurrentAsteroidCount = Mathf.Max(0, _enemyWaveConfig.InitialAsteroidsPerWave);
            CurrentUfoCount = Mathf.Max(0, _enemyWaveConfig.InitialUfosPerWave);
            CurrentBigAsteroidSpeed = Mathf.Max(0f, _enemyWaveConfig.BigAsteroidSpeed);
            CurrentSmallAsteroidSpeed = Mathf.Max(0f, _enemyWaveConfig.SmallAsteroidSpeed);
            CurrentUfoSpeed = Mathf.Max(0f, _enemyWaveConfig.UfoSpeed);
        }

        public void AdvanceWave()
        {
            CurrentWaveIndex++;

            if (CurrentWaveIndex <= FirstWaveIndex)
            {
                return;
            }

            ApplyProgressionForCurrentWave();
        }

        private void ApplyProgressionForCurrentWave()
        {
            int patternWave = GetPatternWaveIndex(CurrentWaveIndex);
            float speedMultiplier = 1f + Mathf.Max(0f, _enemyWaveConfig.SpeedIncreasePercent) * PercentToMultiplier;

            switch (patternWave)
            {
                case 2:
                case 5:
                case 8:
                    CurrentBigAsteroidSpeed *= speedMultiplier;
                    CurrentSmallAsteroidSpeed *= speedMultiplier;
                    break;

                case 3:
                case 6:
                case 9:
                    CurrentUfoSpeed *= speedMultiplier;
                    break;

                case 4:
                case 7:
                    CurrentAsteroidCount += Mathf.Max(0, _enemyWaveConfig.AsteroidCountIncrease);
                    break;

                case 10:
                    CurrentUfoCount += Mathf.Max(0, _enemyWaveConfig.UfoCountIncrease);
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
