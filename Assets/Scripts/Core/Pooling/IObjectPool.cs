using UnityEngine;

namespace Asteroids.Core.Pooling
{
    public interface IObjectPool<T>
        where T : Component
    {
        T Get();

        void ReturnToPool(T instance);
    }
}
