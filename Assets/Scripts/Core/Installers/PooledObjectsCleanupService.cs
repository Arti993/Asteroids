using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Enemies.Asteroids;
using Asteroids.Gameplay.Enemies.Ufos;
using Asteroids.Gameplay.Weapons;
using Zenject;

namespace Asteroids.Core.Installers
{
    public class PooledObjectsCleanupService : IPooledObjectsCleanupService
    {
        private readonly ISpawner<AsteroidMovement> _asteroidBigSpawner;
        private readonly ISpawner<AsteroidMovement> _asteroidMiniSpawner;
        private readonly ISpawner<PooledParticleEffect> _asteroidBigExplosionSpawner;
        private readonly ISpawner<PooledParticleEffect> _asteroidMiniExplosionSpawner;
        private readonly ISpawner<UfoMovement> _ufoSpawner;
        private readonly ISpawner<RocketProjectile> _ufoRocketSpawner;
        private readonly ISpawner<RocketProjectile> _rocketSpawner;
        private readonly ISpawner<LaserProjectile> _laserSpawner;

        public PooledObjectsCleanupService(
            [Inject(Id = SpawnerId.AsteroidBig)] ISpawner<AsteroidMovement> asteroidBigSpawner,
            [Inject(Id = SpawnerId.AsteroidMini)] ISpawner<AsteroidMovement> asteroidMiniSpawner,
            [Inject(Id = SpawnerId.AsteroidBigExplosion)] ISpawner<PooledParticleEffect> asteroidBigExplosionSpawner,
            [Inject(Id = SpawnerId.AsteroidMiniExplosion)] ISpawner<PooledParticleEffect> asteroidMiniExplosionSpawner,
            [Inject(Id = SpawnerId.Ufo)] ISpawner<UfoMovement> ufoSpawner,
            [Inject(Id = SpawnerId.UfoRocket)] ISpawner<RocketProjectile> ufoRocketSpawner,
            ISpawner<RocketProjectile> rocketSpawner,
            ISpawner<LaserProjectile> laserSpawner)
        {
            _asteroidBigSpawner = asteroidBigSpawner;
            _asteroidMiniSpawner = asteroidMiniSpawner;
            _asteroidBigExplosionSpawner = asteroidBigExplosionSpawner;
            _asteroidMiniExplosionSpawner = asteroidMiniExplosionSpawner;
            _ufoSpawner = ufoSpawner;
            _ufoRocketSpawner = ufoRocketSpawner;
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
            _rocketSpawner.DespawnAllActive();
            _laserSpawner.DespawnAllActive();
        }
    }
}
