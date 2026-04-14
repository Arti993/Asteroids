using System;

namespace Asteroids.Gameplay.Damage
{
    public class HealthDeathObserverFactory : IHealthDeathObserverFactory
    {
        public HealthDeathObserver Create(Health health, Action onDied)
        {
            return new HealthDeathObserver(health, onDied);
        }
    }
}
