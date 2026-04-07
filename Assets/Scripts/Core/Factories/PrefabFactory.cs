using System;
using Asteroids.Core.Constants;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Asteroids.Core.Factories
{
    public sealed class PrefabFactory<T> : IFactory<T>
        where T : Component
    {
        private readonly T _prefab;
        private readonly SceneContextRegistry _sceneContextRegistry;

        public PrefabFactory(T prefab, SceneContextRegistry sceneContextRegistry)
        {
            _prefab = prefab;
            _sceneContextRegistry = sceneContextRegistry;
        }

        public T Create(Vector3 position, Quaternion rotation, Transform parent)
        {
            DiContainer container = ResolveGameplaySceneContainer();

            return container.InstantiatePrefabForComponent<T>(_prefab.gameObject, position, rotation, parent);
        }

        private DiContainer ResolveGameplaySceneContainer()
        {
            Scene gameplayScene = SceneManager.GetSceneByName(SceneNames.GameplayScene.ToString());

            if (gameplayScene.IsValid() == false)
            {
                throw new InvalidOperationException();
            }

            DiContainer container = _sceneContextRegistry.TryGetContainerForScene(gameplayScene);

            if (container == null)
            {
                throw new InvalidOperationException();
            }

            return container;
        }
    }
}
