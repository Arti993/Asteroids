using System;

namespace Asteroids.Gameplay.Damage
{
    public interface IHealthDeathObserverFactory
    {
        HealthDeathObserver Create(Health health, Action onDied);
    }
}
