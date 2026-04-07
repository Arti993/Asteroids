using Asteroids.Core.Services.GameConfig;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using Asteroids.Gameplay.Enemies.Asteroids;
using Asteroids.Gameplay.Enemies.Ufos;
using Asteroids.Gameplay.Weapons;
using UnityEngine;
using Zenject;

namespace Asteroids.Core.Installers.GameConfig
{
    public sealed class GameplayConfigPrefabHydrator : IGameplayConfigPrefabHydrator
    {
        private readonly ShipConfig _shipConfig;
        private readonly WeaponConfig _weaponConfig;
        private readonly AsteroidConfig _asteroidConfig;
        private readonly UfoConfig _ufoConfig;

        [Inject]
        public GameplayConfigPrefabHydrator(
            ShipConfig shipConfig,
            WeaponConfig weaponConfig,
            AsteroidConfig asteroidConfig,
            UfoConfig ufoConfig)
        {
            _shipConfig = shipConfig;
            _weaponConfig = weaponConfig;
            _asteroidConfig = asteroidConfig;
            _ufoConfig = ufoConfig;
        }

        public void HydrateGameplayPrefabs()
        {
            if (_shipConfig.AreGameplayPrefabsHydrated)
            {
                return;
            }

            _shipConfig.HydrateGameplayPrefabs();
            _weaponConfig.HydrateGameplayPrefabs();
            _asteroidConfig.HydrateGameplayPrefabs();
            _ufoConfig.HydrateGameplayPrefabs();

            ValidateAfterHydration();
        }

        private void ValidateAfterHydration()
        {
            RequirePrefabComponent<AsteroidMovement>(_asteroidConfig.AsteroidMiniPrefab);
            RequirePrefabComponent<AsteroidMovement>(_asteroidConfig.AsteroidPrefab);
            RequirePrefabComponent<PooledParticleEffect>(_asteroidConfig.BigExplosionPrefab);
            RequirePrefabComponent<PooledParticleEffect>(_asteroidConfig.MiniExplosionPrefab);
            RequirePrefabComponent<UfoMovement>(_ufoConfig.UfoPrefab);
            RequirePrefabComponent<RocketProjectile>(_ufoConfig.RocketPrefab);
            RequirePrefabComponent<RocketProjectile>(_weaponConfig.RocketPrefab);
            RequirePrefabComponent<LaserProjectile>(_weaponConfig.LaserPrefab);
        }

        private void RequirePrefabComponent<TComponent>(GameObject prefab)
            where TComponent : Component
        {
            if (prefab == null)
            {
                throw new System.InvalidOperationException();
            }

            if (prefab.TryGetComponent(out TComponent _) == false)
            {
                throw new System.InvalidOperationException();
            }
        }
    }
}
