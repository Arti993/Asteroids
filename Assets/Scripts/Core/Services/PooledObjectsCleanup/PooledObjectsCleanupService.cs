using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Enemies.Asteroids;
using Asteroids.Gameplay.Enemies.Ufos;
using Asteroids.Gameplay.Spawners;
using Asteroids.Gameplay.Weapons;

namespace Asteroids.Core.Services.PooledObjectsCleanup
{
    public class PooledObjectsCleanupService : IPooledObjectsCleanupService
    {
        private readonly AsteroidBigSpawner _asteroidBigSpawner;
        private readonly AsteroidMiniSpawner _asteroidMiniSpawner;
        private readonly AsteroidBigExplosionSpawner _asteroidBigExplosionSpawner;
        private readonly AsteroidMiniExplosionSpawner _asteroidMiniExplosionSpawner;
        private readonly UfoMovementSpawner _ufoSpawner;
        private readonly UfoRocketSpawner _ufoRocketSpawner;
        private readonly ShipExplosionSpawner _shipExplosionSpawner;
        private readonly ISpawner<RocketProjectile> _rocketSpawner;
        private readonly ISpawner<LaserProjectile> _laserSpawner;

        public PooledObjectsCleanupService(
            AsteroidBigSpawner asteroidBigSpawner,
            AsteroidMiniSpawner asteroidMiniSpawner,
            AsteroidBigExplosionSpawner asteroidBigExplosionSpawner,
            AsteroidMiniExplosionSpawner asteroidMiniExplosionSpawner,
            UfoMovementSpawner ufoSpawner,
            UfoRocketSpawner ufoRocketSpawner,
            ShipExplosionSpawner shipExplosionSpawner,
            ISpawner<RocketProjectile> rocketSpawner,
            ISpawner<LaserProjectile> laserSpawner)
        {
            _asteroidBigSpawner = asteroidBigSpawner;
            _asteroidMiniSpawner = asteroidMiniSpawner;
            _asteroidBigExplosionSpawner = asteroidBigExplosionSpawner;
            _asteroidMiniExplosionSpawner = asteroidMiniExplosionSpawner;
            _ufoSpawner = ufoSpawner;
            _ufoRocketSpawner = ufoRocketSpawner;
            _shipExplosionSpawner = shipExplosionSpawner;
            _rocketSpawner = rocketSpawner;
            _laserSpawner = laserSpawner;
        }

        public void DespawnAllActive()
        {
            _asteroidBigSpawner.DespawnAllActive();
            _asteroidMiniSpawner.DespawnAllActive();
            _asteroidBigExplosionSpawner.DespawnAllActive();
            _asteroidMiniExplosionSpawner.DespawnAllActive();
            _ufoSpawner?.DespawnAllActive();
            _ufoRocketSpawner?.DespawnAllActive();
            _shipExplosionSpawner.DespawnAllActive();
            _rocketSpawner.DespawnAllActive();
            _laserSpawner.DespawnAllActive();
        }
    }
}
