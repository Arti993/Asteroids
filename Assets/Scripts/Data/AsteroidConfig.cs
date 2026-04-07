using System;
using UnityEngine;

namespace Asteroids.Data
{
    public sealed class AsteroidConfig
    {
        private readonly string _asteroidPrefabResourcePath;
        private readonly string _asteroidMiniPrefabResourcePath;
        private readonly string _bigExplosionPrefabResourcePath;
        private readonly string _miniExplosionPrefabResourcePath;

        private GameObject _asteroidPrefab;
        private GameObject _asteroidMiniPrefab;
        private GameObject _bigExplosionPrefab;
        private GameObject _miniExplosionPrefab;
        private bool _gameplayPrefabsHydrated;

        public AsteroidConfig(
            string asteroidPrefabResourcePath,
            string asteroidMiniPrefabResourcePath,
            string bigExplosionPrefabResourcePath,
            string miniExplosionPrefabResourcePath,
            int asteroidMiniPoolSize,
            float maxHealth,
            float contactDamage,
            LayerMask contactDamageTargetLayerMask)
        {
            ValidatePath(asteroidPrefabResourcePath, nameof(asteroidPrefabResourcePath));
            ValidatePath(asteroidMiniPrefabResourcePath, nameof(asteroidMiniPrefabResourcePath));
            ValidatePath(bigExplosionPrefabResourcePath, nameof(bigExplosionPrefabResourcePath));
            ValidatePath(miniExplosionPrefabResourcePath, nameof(miniExplosionPrefabResourcePath));

            _asteroidPrefabResourcePath = asteroidPrefabResourcePath;
            _asteroidMiniPrefabResourcePath = asteroidMiniPrefabResourcePath;
            _bigExplosionPrefabResourcePath = bigExplosionPrefabResourcePath;
            _miniExplosionPrefabResourcePath = miniExplosionPrefabResourcePath;
            AsteroidMiniPoolSize = asteroidMiniPoolSize;
            MaxHealth = maxHealth;
            ContactDamage = contactDamage;
            ContactDamageTargetLayerMask = contactDamageTargetLayerMask;
        }

        public GameObject AsteroidPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _asteroidPrefab;
            }
        }

        public GameObject AsteroidMiniPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _asteroidMiniPrefab;
            }
        }

        public GameObject BigExplosionPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _bigExplosionPrefab;
            }
        }

        public GameObject MiniExplosionPrefab
        {
            get
            {
                RequireGameplayPrefabsHydrated();
                return _miniExplosionPrefab;
            }
        }

        public int AsteroidMiniPoolSize { get; }
        public float MaxHealth { get; }
        public float ContactDamage { get; }
        public LayerMask ContactDamageTargetLayerMask { get; }

        public void HydrateGameplayPrefabs()
        {
            if (_gameplayPrefabsHydrated)
            {
                return;
            }

            _asteroidPrefab = LoadPrefabGameObject(_asteroidPrefabResourcePath, nameof(AsteroidPrefab));
            _asteroidMiniPrefab = LoadPrefabGameObject(_asteroidMiniPrefabResourcePath, nameof(AsteroidMiniPrefab));
            _bigExplosionPrefab = LoadPrefabGameObject(_bigExplosionPrefabResourcePath, nameof(BigExplosionPrefab));
            _miniExplosionPrefab = LoadPrefabGameObject(_miniExplosionPrefabResourcePath, nameof(MiniExplosionPrefab));
            _gameplayPrefabsHydrated = true;
        }

        private void RequireGameplayPrefabsHydrated()
        {
            if (_gameplayPrefabsHydrated == false)
            {
                throw new InvalidOperationException();
            }
        }

        private static void ValidatePath(string path, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(parameterName);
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
