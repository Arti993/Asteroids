using System;
using Asteroids.Core.Hud;
using Asteroids.Core.Signals;
using Asteroids.Gameplay.Signals;
using Asteroids.Gameplay.Weapons;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Ship
{
    public class ShipTelemetryPublisher : IInitializable, IDisposable, ILateTickable
    {
        private readonly IShipHudTelemetrySink _hudTelemetrySink;
        private readonly SignalBus _signalBus;

        private Camera _cachedMainCamera;
        private Transform _shipTransform;
        private ReactiveMotorShipMovement _movement;
        private ShipWeaponsController _weapons;

        public ShipTelemetryPublisher(IShipHudTelemetrySink hudTelemetrySink, SignalBus signalBus)
        {
            _hudTelemetrySink = hudTelemetrySink;
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<ShipSpawnedSignal>(OnShipSpawned);
            _signalBus.Subscribe<GameOverSignal>(OnGameOver);
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<ShipSpawnedSignal>(OnShipSpawned);
            _signalBus.TryUnsubscribe<GameOverSignal>(OnGameOver);
        }

        public void LateTick()
        {
            if (_shipTransform == null || _movement == null)
            {
                return;
            }

            Vector3 worldPosition = _shipTransform.position;
            Vector2 positionFromBottomLeft = GetPositionFromScreenBottomLeft(worldPosition);

            int laserCharges = 0;
            int laserCapacity = 0;
            float laserRechargeRemaining = 0f;
            if (_weapons != null)
            {
                laserCharges = _weapons.LaserCharges;
                laserCapacity = _weapons.LaserChargeCapacity;
                laserRechargeRemaining = _weapons.LaserRechargeSecondsRemaining;
            }

            _hudTelemetrySink.UpdateShipTelemetry(
                positionFromBottomLeft,
                _shipTransform.eulerAngles.z,
                _movement.Velocity.magnitude,
                laserCharges,
                laserCapacity,
                laserRechargeRemaining);
        }

        private void OnShipSpawned(ShipSpawnedSignal signal)
        {
            _shipTransform = signal.ShipTransform;
            _movement = signal.Movement;
            _weapons = signal.WeaponsController;
        }

        private void OnGameOver()
        {
            _shipTransform = null;
            _movement = null;
            _weapons = null;
        }

        private Vector2 GetPositionFromScreenBottomLeft(Vector3 worldPosition)
        {
            if (_cachedMainCamera == null)
            {
                _cachedMainCamera = Camera.main;
            }

            if (_cachedMainCamera == null)
            {
                return new Vector2(worldPosition.x, worldPosition.y);
            }

            float depth = worldPosition.z - _cachedMainCamera.transform.position.z;
            Vector3 bottomLeftWorldPoint = _cachedMainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, depth));

            return new Vector2(
                worldPosition.x - bottomLeftWorldPoint.x,
                worldPosition.y - bottomLeftWorldPoint.y);
        }
    }
}
