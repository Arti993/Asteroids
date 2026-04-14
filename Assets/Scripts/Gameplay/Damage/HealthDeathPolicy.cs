using UnityEngine;

namespace Asteroids.Gameplay.Damage
{
    public class HealthDeathPolicy : IHealthDeathPolicy
    {
        public static readonly IHealthDeathPolicy Instance = new HealthDeathPolicy();

        public void HandleDeath(Health health)
        {
            if (health == null)
            {
                return;
            }

            Object.Destroy(health.gameObject);
        }
    }
}
