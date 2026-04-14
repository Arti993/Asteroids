using Asteroids.Core.Services.InputService;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using UnityEngine;

namespace Asteroids.Gameplay.Weapons
{
    public class ShipRocketWeapon
    {
        private readonly WeaponConfig _weaponConfig;
        private readonly IInputService _inputService;
        private readonly ISpawner<RocketProjectile> _rocketSpawner;
        private readonly Transform _ownerTransform;
        private readonly Transform _muzzleTransform;

        private float _nextAllowedTime;

        public ShipRocketWeapon(
            WeaponConfig weaponConfig,
            IInputService inputService,
            ISpawner<RocketProjectile> rocketSpawner,
            Transform ownerTransform,
            Transform muzzleTransform)
        {
            _weaponConfig = weaponConfig;
            _inputService = inputService;
            _rocketSpawner = rocketSpawner;
            _ownerTransform = ownerTransform;
            _muzzleTransform = muzzleTransform;
        }

        public void Initialize()
        {
            _nextAllowedTime = 0f;
        }

        public void Tick()
        {
            if (_rocketSpawner == null || _muzzleTransform == null)
            {
                return;
            }

            float interval = _weaponConfig.RocketFireIntervalSeconds;
            if (interval <= 0f || _inputService.IsRocketFireHeld() == false || Time.time < _nextAllowedTime)
            {
                return;
            }

            Fire();
            _nextAllowedTime = Time.time + interval;
        }

        private void Fire()
        {
            RocketProjectile projectile = _rocketSpawner.Spawn(_muzzleTransform.position, _muzzleTransform.rotation, null);

            projectile.Initialize(
                _muzzleTransform.up,
                _weaponConfig.RocketSpeed,
                _weaponConfig.RocketDamage,
                _weaponConfig.RocketMaxDistance,
                _weaponConfig.DamageLayerMask,
                _ownerTransform,
                () => _rocketSpawner.Despawn(projectile));
        }
    }
}
