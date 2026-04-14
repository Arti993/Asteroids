using Asteroids.Core.Services.InputService;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Weapons
{
    public class ShipWeaponsController : MonoBehaviour
    {
        [SerializeField] private Transform _noseTransform;

        private ShipLaserWeapon _laserWeapon;
        private ShipRocketWeapon _rocketWeapon;

        public int LaserCharges => _laserWeapon?.Charges ?? 0;
        public int LaserChargeCapacity => _laserWeapon?.ChargeCapacity ?? 0;
        public float LaserRechargeSecondsRemaining => _laserWeapon?.RechargeSecondsRemaining ?? 0f;

        [Inject]
        private void Construct(
            WeaponConfig weaponConfig,
            IInputService inputService,
            ISpawner<RocketProjectile> rocketSpawner,
            ISpawner<LaserProjectile> laserSpawner)
        {
            _laserWeapon = new ShipLaserWeapon(
                weaponConfig,
                inputService,
                laserSpawner,
                transform,
                _noseTransform);
                
            _rocketWeapon = new ShipRocketWeapon(
                weaponConfig,
                inputService,
                rocketSpawner,
                transform,
                _noseTransform);
        }

        private void Start()
        {
            _laserWeapon.Initialize();
            _rocketWeapon.Initialize();
        }

        private void Update()
        {
            _laserWeapon.Tick();
            _rocketWeapon.Tick();
        }
    }
}
