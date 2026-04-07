using System.Collections.Generic;
using Asteroids.Core.Factories;
using UnityEngine;

namespace Asteroids.Core.Pooling
{
    public sealed class ObjectPool<T> : IObjectPool<T>
        where T : Component
    {
        private readonly Stack<T> _availableObjects;
        private readonly IFactory<T> _factory;
        private readonly Transform _parent;
        private readonly int _poolSize;
        private bool _initialPrewarmComplete;

        public ObjectPool(IFactory<T> factory, Transform parent, int poolSize)
        {
            _factory = factory;
            _parent = parent;
            _poolSize = Mathf.Max(1, poolSize);
            _availableObjects = new Stack<T>(_poolSize);
        }

        public T Get()
        {
            EnsureInitialPrewarm();

            while (_availableObjects.Count > 0)
            {
                T pooledObject = _availableObjects.Pop();

                if (pooledObject == null)
                {
                    continue;
                }

                pooledObject.gameObject.SetActive(true);
                return pooledObject;
            }

            CreateNewObject();

            T objectInstance = _availableObjects.Pop();

            objectInstance.gameObject.SetActive(true);

            return objectInstance;
        }

        private void EnsureInitialPrewarm()
        {
            if (_initialPrewarmComplete)
            {
                return;
            }

            _initialPrewarmComplete = true;

            for (int i = 0; i < _poolSize; i++)
            {
                CreateNewObject();
            }
        }

        public void ReturnToPool(T objectInstance)
        {
            if (objectInstance == null)
            {
                return;
            }

            objectInstance.gameObject.SetActive(false);

            objectInstance.transform.SetParent(_parent, false);

            _availableObjects.Push(objectInstance);
        }

        private void CreateNewObject()
        {
            T objectInstance = _factory.Create(Vector3.zero, Quaternion.identity, _parent);

            objectInstance.gameObject.SetActive(false);

            _availableObjects.Push(objectInstance);
        }
    }
}
