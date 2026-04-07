namespace Asteroids.Core.Installers.GameConfigSerialization
{
    internal sealed class UfoConfigDto
    {
        public string UfoPrefabResourcePath { get; set; }
        public string RocketPrefabResourcePath { get; set; }
        public int PoolSize { get; set; }
        public int RocketPoolSize { get; set; }
        public float MaxHealth { get; set; }
        public float ContactDamage { get; set; }
        public int ContactDamageTargetLayerMask { get; set; }
        public float SpawnBandScale { get; set; }
        public float VerticalAmplitude { get; set; }
        public float VerticalFrequency { get; set; }
        public float RocketFireIntervalSeconds { get; set; }
        public float RocketSpeed { get; set; }
        public float RocketDamage { get; set; }
        public float RocketMaxDistance { get; set; }
    }
}
