using System.Collections.Generic;
using Asteroids.Core.Services.InputService;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using UnityEngine;

namespace Asteroids.Gameplay.Weapons
{
    public class ShipLaserWeapon
    {
        private const int MaxCharges = 3;
        private const float LocalYOffset = 10.35f;

        private readonly WeaponConfig _weaponConfig;
        private readonly IInputService _inputService;
        private readonly ISpawner<LaserProjectile> _laserSpawner;
        private readonly Transform _ownerTransform;
        private readonly Transform _muzzleTransform;
        private readonly Queue<float> _rechargeEndTimes = new Queue<float>();

        private int _charges = MaxCharges;

        public ShipLaserWeapon(
            WeaponConfig weaponConfig,
            IInputService inputService,
            ISpawner<LaserProjectile> laserSpawner,
            Transform ownerTransform,
            Transform muzzleTransform)
        {
            _weaponConfig = weaponConfig;
            _inputService = inputService;
            _laserSpawner = laserSpawner;
            _ownerTransform = ownerTransform;
            _muzzleTransform = muzzleTransform;
        }

        public int Charges => _charges;
        public int ChargeCapacity => MaxCharges;

        public float RechargeSecondsRemaining
        {
            get
            {
                if (_rechargeEndTimes.Count == 0)
                {
                    return 0f;
                }

                return Mathf.Max(0f, _rechargeEndTimes.Peek() - Time.time);
            }
        }

        public void Initialize()
        {
            _charges = MaxCharges;
            _rechargeEndTimes.Clear();
        }

        public void Tick()
        {
            HandleRecharge();
            TryFire();
        }

        private void HandleRecharge()
        {
            while (_rechargeEndTimes.Count > 0 && Time.time >= _rechargeEndTimes.Peek())
            {
                _rechargeEndTimes.Dequeue();
                if (_charges < MaxCharges)
                {
                    _charges++;
                }
            }
        }

        private void TryFire()
        {
            if (_inputService.GetLaserFireDown() == false || _charges < 1 || _laserSpawner == null || _muzzleTransform == null)
            {
                return;
            }

            _charges--;
            _rechargeEndTimes.Enqueue(Time.time + _weaponConfig.LaserRechargeSeconds);

            LaserProjectile laser = _laserSpawner.Spawn(_muzzleTransform.position, _muzzleTransform.rotation, _muzzleTransform);
            Transform laserTransform = laser.transform;
            laserTransform.SetLocalPositionAndRotation(new Vector3(0f, LocalYOffset, 0f), Quaternion.identity);
            laser.Initialize(
                () => _laserSpawner.Despawn(laser),
                _weaponConfig.LaserDamage,
                _weaponConfig.DamageLayerMask,
                _ownerTransform);
        }
    }
}
