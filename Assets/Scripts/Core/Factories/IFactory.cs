using UnityEngine;

namespace Asteroids.Core.Factories
{
    public interface IFactory<T>
        where T : Component
    {
        T Create(Vector3 position, Quaternion rotation, Transform parent);
    }
}
