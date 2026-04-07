using UnityEngine;

namespace Asteroids.Core.Installers.GameConfigSerialization
{
    internal sealed class ShipConfigDto
    {
        public string ShipPrefabResourcePath { get; set; }
        public string ThrustEffectPrefabResourcePath { get; set; }
        public Vector3 SpawnPosition { get; set; }
        public float MotorAcceleration { get; set; }
        public float MaxMotorSpeed { get; set; }
        public float RotationSpeedDegreesPerSecond { get; set; }
        public float MaxHealth { get; set; }
        public int InitialLives { get; set; }
        public float RespawnInvulnerabilitySeconds { get; set; }
    }
}
