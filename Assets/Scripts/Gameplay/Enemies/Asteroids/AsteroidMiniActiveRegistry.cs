using System.Collections.Generic;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    public sealed class AsteroidMiniActiveRegistry : IAsteroidMiniActiveRegistry
    {
        private readonly List<AsteroidMovement> _active = new List<AsteroidMovement>();

        public void Register(AsteroidMovement movement)
        {
            if (movement == null)
            {
                return;
            }

            _active.Add(movement);
        }

        public void Unregister(AsteroidMovement movement)
        {
            if (movement == null)
            {
                return;
            }

            _active.Remove(movement);
        }

        public bool IsRegistered(AsteroidMovement movement)
        {
            return movement != null && _active.Contains(movement);
        }

        public void Clear()
        {
            _active.Clear();
        }

        public IReadOnlyList<AsteroidMovement> CopyActive()
        {
            return _active.ToArray();
        }
    }
}
