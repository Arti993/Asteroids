using Asteroids.Core.Factories;
using Asteroids.Core.Pooling;
using UnityEngine;

namespace Asteroids.Core.Spawning
{
    public sealed class PooledSpawnerFactory : IPooledSpawnerFactory
    {
        private readonly Zenject.SceneContextRegistry _sceneContextRegistry;

        public PooledSpawnerFactory(Zenject.SceneContextRegistry sceneContextRegistry)
        {
            _sceneContextRegistry = sceneContextRegistry;
        }

        public ISpawner<T> Create<T>(T prefab, string poolRootName, int poolSize)
            where T : Component
        {
            IFactory<T> objectFactory = new PrefabFactory<T>(prefab, _sceneContextRegistry);
            GameObject poolRoot = new GameObject(poolRootName);
            Object.DontDestroyOnLoad(poolRoot);
            Transform poolTransform = poolRoot.transform;
            int validatedPoolSize = Mathf.Max(1, poolSize);
            IObjectPool<T> pool = new ObjectPool<T>(objectFactory, poolTransform, validatedPoolSize);
            return new PoolSpawner<T>(pool);
        }
    }
}
