namespace Asteroids.Gameplay.Damage
{
    public interface IHealthDeathPolicy
    {
        void HandleDeath(Health health);
    }
}
