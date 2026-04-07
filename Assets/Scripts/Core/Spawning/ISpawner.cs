using UnityEngine;

namespace Asteroids.Core.Spawning
{
    public interface ISpawner<T>
        where T : Component
    {
        T Spawn(Vector3 position, Quaternion rotation, Transform parent);

        bool Despawn(T instance);

        void DespawnAllActive();
    }
}
