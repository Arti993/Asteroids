namespace Asteroids.Gameplay.Enemies.Asteroids
{
    public interface IAsteroidPhysicsStepCoordinator
    {
        void Register(AsteroidMovement movement);

        void Unregister(AsteroidMovement movement);
    }
}
