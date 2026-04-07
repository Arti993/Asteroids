using Asteroids.Core.Pooling;
using System.Collections.Generic;
using UnityEngine;

namespace Asteroids.Core.Spawning
{
    public sealed class PoolSpawner<T> : ISpawner<T>
        where T : Component
    {
        private readonly IObjectPool<T> _pool;
        private readonly HashSet<T> _activeObjects;

        public PoolSpawner(IObjectPool<T> pool)
        {
            _pool = pool;
            _activeObjects = new HashSet<T>();
        }

        public T Spawn(Vector3 position, Quaternion rotation, Transform parent)
        {
            T instance = _pool.Get();
            Transform instanceTransform = instance.transform;
            instanceTransform.SetParent(parent, false);
            instanceTransform.SetPositionAndRotation(position, rotation);
            _activeObjects.Add(instance);
            return instance;
        }

        public bool Despawn(T instance)
        {
            if (instance == null)
            {
                return false;
            }

            if (_activeObjects.Remove(instance) == false)
            {
                return false;
            }

            _pool.ReturnToPool(instance);
            return true;
        }

        public void DespawnAllActive()
        {
            if (_activeObjects.Count == 0)
            {
                return;
            }

            T[] activeObjects = new T[_activeObjects.Count];
            _activeObjects.CopyTo(activeObjects);
            _activeObjects.Clear();

            for (int i = 0; i < activeObjects.Length; i++)
            {
                T instance = activeObjects[i];
                if (instance == null)
                {
                    continue;
                }

                _pool.ReturnToPool(instance);
            }
        }
    }
}
