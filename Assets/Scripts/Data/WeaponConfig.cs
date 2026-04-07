using System;
using UnityEngine;

namespace Asteroids.Data
{
    public sealed class WeaponConfig
    {
        private const string PrefabIsMissingMessage = "prefab resource path is missing.";

        private readonly string _rocketPrefabResourcePath;
        private readonly string _laserPrefabResourcePath;

        private GameObject _rocketPrefab;
        private GameObject _laserPrefab;
        private bool _gameplayPrefabsHydrated;

        public WeaponConfig(
            string rocketPrefabResourcePath,
            float rocketSpeed,
            float rocketDamage,
            float rocketFireIntervalSeconds,
            float rocketMaxDistance,
            int rocketPoolSize,
            string laserPrefabResourcePath,
            float laserDamage,
            float laserRechargeSeconds,
            int laserPoolSize,
            LayerMask damageLayerMask)
        {
            if (string.IsNullOrWhiteSpace(rocketPrefabResourcePath))
            {
                throw new ArgumentException(PrefabIsMissingMessage, nameof(rocketPrefabResourcePath));
            }

            if (string.IsNullOrWhiteSpace(laserPrefabResourcePath))
            {
                throw new ArgumentException(PrefabIsMissingMessage, nameof(laserPrefabResourcePath));
            }

            _rocketPrefabResourcePath = rocketPrefabResourcePath;
            _laserPrefabResourcePath = laserPrefabResourcePath;
            RocketSpeed = rocketSpeed;
            RocketDamage = rocketDamage;
            RocketFireIntervalSeconds = rocketFireIntervalSeconds;
            RocketMaxDistance = rocketMaxDistance;
            RocketPoolSize = rocketPoolSize;
            LaserDamage = laserDamage;
            LaserRechargeSeconds = laserRechargeSeconds;
            LaserPoolSize = laserPoolSize;
            DamageLayerMask = damageLayerMask;
        }

        public GameObject RocketPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _rocketPrefab;
            }
        }

        public GameObject LaserPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _laserPrefab;
            }
        }

        public float RocketSpeed { get; }
        public float RocketDamage { get; }
        public float RocketFireIntervalSeconds { get; }
        public float RocketMaxDistance { get; }
        public int RocketPoolSize { get; }

        public float LaserDamage { get; }
        public float LaserRechargeSeconds { get; }
        public int LaserPoolSize { get; }

        public LayerMask DamageLayerMask { get; }

        public void HydrateGameplayPrefabs()
        {
            if (_gameplayPrefabsHydrated)
            {
                return;
            }

            _rocketPrefab = LoadPrefabGameObject(_rocketPrefabResourcePath, nameof(RocketPrefab));
            _laserPrefab = LoadPrefabGameObject(_laserPrefabResourcePath, nameof(LaserPrefab));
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
