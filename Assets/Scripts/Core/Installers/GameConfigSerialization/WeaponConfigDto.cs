namespace Asteroids.Core.Installers.GameConfigSerialization
{
    internal sealed class WeaponConfigDto
    {
        public string RocketPrefabResourcePath { get; set; }
        public float RocketSpeed { get; set; }
        public float RocketDamage { get; set; }
        public float RocketFireIntervalSeconds { get; set; }
        public float RocketMaxDistance { get; set; }
        public int RocketPoolSize { get; set; }
        public string LaserPrefabResourcePath { get; set; }
        public float LaserDamage { get; set; }
        public float LaserRechargeSeconds { get; set; }
        public int LaserPoolSize { get; set; }
        public int DamageLayerMask { get; set; }
    }
}
