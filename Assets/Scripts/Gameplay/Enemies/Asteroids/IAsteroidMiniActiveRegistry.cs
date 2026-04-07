using System.Collections.Generic;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    public interface IAsteroidMiniActiveRegistry
    {
        void Register(AsteroidMovement movement);

        void Unregister(AsteroidMovement movement);

        bool IsRegistered(AsteroidMovement movement);

        void Clear();

        IReadOnlyList<AsteroidMovement> CopyActive();
    }
}
