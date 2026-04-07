namespace Asteroids.Core.Installers.GameConfigSerialization
{
    internal sealed class AsteroidConfigDto
    {
        public string AsteroidPrefabResourcePath { get; set; }
        public string AsteroidMiniPrefabResourcePath { get; set; }
        public string BigExplosionPrefabResourcePath { get; set; }
        public string MiniExplosionPrefabResourcePath { get; set; }
        public int AsteroidMiniPoolSize { get; set; }
        public float MaxHealth { get; set; }
        public float ContactDamage { get; set; }
        public int ContactDamageTargetLayerMask { get; set; }
    }
}
