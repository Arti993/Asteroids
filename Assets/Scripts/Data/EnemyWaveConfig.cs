namespace Asteroids.Data
{
    public sealed class EnemyWaveConfig
    {
        public EnemyWaveConfig(
            int initialAsteroidsPerWave,
            int initialUfosPerWave,
            float bigAsteroidSpeed,
            float smallAsteroidSpeed,
            float ufoSpeed,
            float speedIncreasePercent,
            int asteroidCountIncrease,
            int ufoCountIncrease)
        {
            InitialAsteroidsPerWave = initialAsteroidsPerWave;
            InitialUfosPerWave = initialUfosPerWave;
            BigAsteroidSpeed = bigAsteroidSpeed;
            SmallAsteroidSpeed = smallAsteroidSpeed;
            UfoSpeed = ufoSpeed;
            SpeedIncreasePercent = speedIncreasePercent;
            AsteroidCountIncrease = asteroidCountIncrease;
            UfoCountIncrease = ufoCountIncrease;
        }

        public int InitialAsteroidsPerWave { get; }
        public int InitialUfosPerWave { get; }
        public float BigAsteroidSpeed { get; }
        public float SmallAsteroidSpeed { get; }
        public float UfoSpeed { get; }
        public float SpeedIncreasePercent { get; }
        public int AsteroidCountIncrease { get; }
        public int UfoCountIncrease { get; }
    }
}
