using System;

namespace Asteroids.Gameplay.Damage
{
    public class HealthDeathObserver
    {
        private readonly Health _health;
        private readonly Action _onDied;

        public HealthDeathObserver(Health health, Action onDied)
        {
            _health = health;
            _onDied = onDied;
        }

        public void Subscribe()
        {
            if (_health == null)
            {
                return;
            }

            _health.Died += OnHealthDied;
        }

        public void Unsubscribe()
        {
            if (_health == null)
            {
                return;
            }

            _health.Died -= OnHealthDied;
        }

        private void OnHealthDied()
        {
            Unsubscribe();
            _onDied?.Invoke();
        }
    }
}
