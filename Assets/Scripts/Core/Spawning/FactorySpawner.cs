using Asteroids.Core.Factories;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Asteroids.Core.Spawning
{
    public sealed class FactorySpawner<T> : ISpawner<T>
        where T : Component
    {
        private readonly IFactory<T> _factory;

        public FactorySpawner(IFactory<T> factory)
        {
            _factory = factory;
        }

        public T Spawn(Vector3 position, Quaternion rotation, Transform parent)
        {
            return _factory.Create(position, rotation, parent);
        }

        public bool Despawn(T instance)
        {
            if (instance == null)
            {
                return false;
            }

            Object.Destroy(instance.gameObject);
            return true;
        }

        public void DespawnAllActive()
        {
        }
    }
}
