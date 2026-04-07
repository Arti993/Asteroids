using UnityEngine;

namespace Asteroids.Core.Spawning
{
    public interface IPooledSpawnerFactory
    {
        ISpawner<T> Create<T>(T prefab, string poolRootName, int poolSize)
            where T : Component;
    }
}
