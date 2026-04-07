using System;
using UnityEngine;

namespace Asteroids.Data
{
    public sealed class ShipConfig
    {
        private const string PrefabIsMissingMessage = "prefab resource path is missing.";

        private readonly string _shipPrefabResourcePath;
        private readonly string _thrustEffectPrefabResourcePath;

        private GameObject _shipPrefab;
        private ParticleSystem _thrustEffectPrefab;
        private bool _gameplayPrefabsHydrated;

        public ShipConfig(
            string shipPrefabResourcePath,
            string thrustEffectPrefabResourcePath,
            Vector3 spawnPosition,
            float motorAcceleration,
            float maxMotorSpeed,
            float rotationSpeedDegreesPerSecond,
            float maxHealth,
            int initialLives,
            float respawnInvulnerabilitySeconds)
        {
            if (string.IsNullOrWhiteSpace(shipPrefabResourcePath))
            {
                throw new ArgumentException(PrefabIsMissingMessage, nameof(shipPrefabResourcePath));
            }

            if (string.IsNullOrWhiteSpace(thrustEffectPrefabResourcePath))
            {
                throw new ArgumentException(PrefabIsMissingMessage, nameof(thrustEffectPrefabResourcePath));
            }

            _shipPrefabResourcePath = shipPrefabResourcePath;
            _thrustEffectPrefabResourcePath = thrustEffectPrefabResourcePath;
            SpawnPosition = spawnPosition;
            MotorAcceleration = motorAcceleration;
            MaxMotorSpeed = maxMotorSpeed;
            RotationSpeedDegreesPerSecond = rotationSpeedDegreesPerSecond;
            MaxHealth = maxHealth;
            InitialLives = Mathf.Max(1, initialLives);
            RespawnInvulnerabilitySeconds = Mathf.Max(0f, respawnInvulnerabilitySeconds);
        }

        public bool AreGameplayPrefabsHydrated => _gameplayPrefabsHydrated;

        public GameObject ShipPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _shipPrefab;
            }
        }

        public ParticleSystem ThrustEffectPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _thrustEffectPrefab;
            }
        }

        public Vector3 SpawnPosition { get; }
        public float MotorAcceleration { get; }
        public float MaxMotorSpeed { get; }
        public float RotationSpeedDegreesPerSecond { get; }
        public float MaxHealth { get; }
        public int InitialLives { get; }
        public float RespawnInvulnerabilitySeconds { get; }

        public void HydrateGameplayPrefabs()
        {
            if (_gameplayPrefabsHydrated)
            {
                return;
            }

            _shipPrefab = LoadPrefabGameObject(_shipPrefabResourcePath, nameof(ShipPrefab));
            _thrustEffectPrefab = LoadThrustEffect(_thrustEffectPrefabResourcePath);
            _gameplayPrefabsHydrated = true;
        }

        private void RequireGameplayPrefabsHydrated()
        {
            if (_gameplayPrefabsHydrated == false)
            {
                throw new InvalidOperationException();
            }
        }

        private static GameObject LoadPrefabGameObject(string resourcesPath, string fieldName)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcesPath);
            if (prefab == null)
            {
                throw new InvalidOperationException(
                    $"Prefab not found at Resources path '{resourcesPath}' ({fieldName}).");
            }

            return prefab;
        }

        private static ParticleSystem LoadThrustEffect(string resourcesPath)
        {
            GameObject root = LoadPrefabGameObject(resourcesPath, nameof(ThrustEffectPrefab));
            if (root.TryGetComponent(out ParticleSystem particleSystem) == false)
            {
                particleSystem = root.GetComponentInChildren<ParticleSystem>();
            }

            if (particleSystem == null)
            {
                throw new InvalidOperationException();
            }

            return particleSystem;
        }
    }
}
