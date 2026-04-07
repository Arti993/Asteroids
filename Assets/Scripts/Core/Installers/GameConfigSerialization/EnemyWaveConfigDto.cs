namespace Asteroids.Core.Installers.GameConfigSerialization
{
    internal sealed class EnemyWaveConfigDto
    {
        public int InitialAsteroidsPerWave { get; set; }
        public int InitialUfosPerWave { get; set; }
        public float BigAsteroidSpeed { get; set; }
        public float SmallAsteroidSpeed { get; set; }
        public float UfoSpeed { get; set; }
        public float SpeedIncreasePercent { get; set; }
        public int AsteroidCountIncrease { get; set; }
        public int UfoCountIncrease { get; set; }
    }
}
