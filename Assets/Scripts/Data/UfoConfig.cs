using System;
using UnityEngine;

namespace Asteroids.Data
{
    public sealed class UfoConfig
    {
        private const string PrefabIsMissingMessage = "prefab resource path is missing.";

        private readonly string _ufoPrefabResourcePath;
        private readonly string _rocketPrefabResourcePath;

        private GameObject _ufoPrefab;
        private GameObject _rocketPrefab;
        private bool _gameplayPrefabsHydrated;

        public UfoConfig(
            string ufoPrefabResourcePath,
            string rocketPrefabResourcePath,
            int poolSize,
            int rocketPoolSize,
            float maxHealth,
            float contactDamage,
            LayerMask contactDamageTargetLayerMask,
            float spawnBandScale,
            float verticalAmplitude,
            float verticalFrequency,
            float rocketFireIntervalSeconds,
            float rocketSpeed,
            float rocketDamage,
            float rocketMaxDistance)
        {
            if (string.IsNullOrWhiteSpace(ufoPrefabResourcePath))
            {
                throw new ArgumentException(PrefabIsMissingMessage, nameof(ufoPrefabResourcePath));
            }

            if (string.IsNullOrWhiteSpace(rocketPrefabResourcePath))
            {
                throw new ArgumentException(PrefabIsMissingMessage, nameof(rocketPrefabResourcePath));
            }

            _ufoPrefabResourcePath = ufoPrefabResourcePath;
            _rocketPrefabResourcePath = rocketPrefabResourcePath;
            PoolSize = poolSize;
            RocketPoolSize = rocketPoolSize;
            MaxHealth = maxHealth;
            ContactDamage = contactDamage;
            ContactDamageTargetLayerMask = contactDamageTargetLayerMask;
            SpawnBandScale = spawnBandScale;
            VerticalAmplitude = verticalAmplitude;
            VerticalFrequency = verticalFrequency;
            RocketFireIntervalSeconds = rocketFireIntervalSeconds;
            RocketSpeed = rocketSpeed;
            RocketDamage = rocketDamage;
            RocketMaxDistance = rocketMaxDistance;
        }

        public GameObject UfoPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _ufoPrefab;
            }
        }

        public GameObject RocketPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _rocketPrefab;
            }
        }

        public int PoolSize { get; }
        public int RocketPoolSize { get; }
        public float MaxHealth { get; }
        public float ContactDamage { get; }
        public LayerMask ContactDamageTargetLayerMask { get; }
        public float SpawnBandScale { get; }
        public float VerticalAmplitude { get; }
        public float VerticalFrequency { get; }
        public float RocketFireIntervalSeconds { get; }
        public float RocketSpeed { get; }
        public float RocketDamage { get; }
        public float RocketMaxDistance { get; }

        public void HydrateGameplayPrefabs()
        {
            if (_gameplayPrefabsHydrated)
            {
                return;
            }

            _ufoPrefab = LoadPrefabGameObject(_ufoPrefabResourcePath, nameof(UfoPrefab));
            _rocketPrefab = LoadPrefabGameObject(_rocketPrefabResourcePath, nameof(RocketPrefab));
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
    }
}
