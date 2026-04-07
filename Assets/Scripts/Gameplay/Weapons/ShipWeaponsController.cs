using System.Collections.Generic;
using Asteroids.Core.Services.InputService;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Weapons
{
    public class ShipWeaponsController : MonoBehaviour
    {
        private const int MaxLaserCharges = 3;
        private const float LaserLocalYOffset = 10.35f;
        [SerializeField] private Transform _noseTransform;

        private WeaponConfig _weaponConfig;
        private IInputService _inputService;
        private ISpawner<RocketProjectile> _rocketSpawner;
        private ISpawner<LaserProjectile> _laserSpawner;

        private float _rocketNextAllowedTime;
        private int _laserCharges = MaxLaserCharges;
        private readonly Queue<float> _laserRechargeEndTimes = new Queue<float>();

        public int LaserCharges => _laserCharges;
        public int LaserChargeCapacity => MaxLaserCharges;

        public float LaserRechargeSecondsRemaining
        {
            get
            {
                if (_laserRechargeEndTimes.Count == 0)
                {
                    return 0f;
                }

                return Mathf.Max(0f, _laserRechargeEndTimes.Peek() - Time.time);
            }
        }

        [Inject]
        private void Construct(
            WeaponConfig weaponConfig,
            IInputService inputService,
            ISpawner<RocketProjectile> rocketSpawner,
            ISpawner<LaserProjectile> laserSpawner)
        {
            _weaponConfig = weaponConfig;
            _inputService = inputService;
            _rocketSpawner = rocketSpawner;
            _laserSpawner = laserSpawner;
        }

        private void Start()
        {
            _rocketNextAllowedTime = 0f;
            _laserCharges = MaxLaserCharges;
        }

        private void Update()
        {
            HandleLaserRecharge();
            TryFireLaser();
            HandleRockets();
        }

        private void HandleLaserRecharge()
        {
            while (_laserRechargeEndTimes.Count > 0 && Time.time >= _laserRechargeEndTimes.Peek())
            {
                _laserRechargeEndTimes.Dequeue();
                if (_laserCharges < MaxLaserCharges)
                {
                    _laserCharges++;
                }
            }
        }

        private void TryFireLaser()
        {
            if (_inputService.GetLaserFireDown() == false)
            {
                return;
            }

            if (_laserCharges < 1)
            {
                return;
            }

            if (_laserSpawner == null)
            {
                return;
            }

            _laserCharges--;
            _laserRechargeEndTimes.Enqueue(Time.time + _weaponConfig.LaserRechargeSeconds);

            LaserProjectile laser = _laserSpawner.Spawn(_noseTransform.position, _noseTransform.rotation, _noseTransform);
            Transform laserTransform = laser.transform;
            laserTransform.SetLocalPositionAndRotation(new Vector3(0f, LaserLocalYOffset, 0f), Quaternion.identity);
            laser.Initialize(
                () => _laserSpawner.Despawn(laser),
                _weaponConfig.LaserDamage,
                _weaponConfig.DamageLayerMask,
                transform);
        }

        private void HandleRockets()
        {
            if (_rocketSpawner == null)
            {
                return;
            }

            float interval = _weaponConfig.RocketFireIntervalSeconds;
            if (interval <= 0f)
            {
                return;
            }

            if (_inputService.IsRocketFireHeld() == false)
            {
                return;
            }

            if (Time.time < _rocketNextAllowedTime)
            {
                return;
            }

            FireRocket();
            _rocketNextAllowedTime = Time.time + interval;
        }

        private void FireRocket()
        {
            Vector3 position = _noseTransform.position;
            Quaternion rotation = _noseTransform.rotation;
            RocketProjectile projectile = _rocketSpawner.Spawn(position, rotation, null);

            projectile.Initialize(
                _noseTransform.up,
                _weaponConfig.RocketSpeed,
                _weaponConfig.RocketDamage,
                _weaponConfig.RocketMaxDistance,
                _weaponConfig.DamageLayerMask,
                transform,
                () => _rocketSpawner.Despawn(projectile));
        }
    }
}
