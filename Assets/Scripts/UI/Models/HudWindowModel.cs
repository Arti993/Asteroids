using Asteroids.Core.Hud;
using UniRx;
using UnityEngine;

namespace Asteroids.UI.Models
{
    public class HudWindowModel : BaseWindowModel, IShipHudTelemetrySink
    {
        private readonly ReactiveProperty<Vector2> _position = new ReactiveProperty<Vector2>();
        private readonly ReactiveProperty<float> _rotationAngle = new ReactiveProperty<float>();
        private readonly ReactiveProperty<float> _speed = new ReactiveProperty<float>();
        private readonly ReactiveProperty<int> _laserCharges = new ReactiveProperty<int>();
        private readonly ReactiveProperty<int> _laserChargeCapacity = new ReactiveProperty<int>();
        private readonly ReactiveProperty<float> _laserRechargeSecondsRemaining = new ReactiveProperty<float>();
        private readonly ReactiveProperty<int> _points = new ReactiveProperty<int>();
        private readonly ReactiveProperty<int> _playerLives = new ReactiveProperty<int>();
        private readonly ReactiveProperty<string> _waveCountdownText = new ReactiveProperty<string>(string.Empty);
        private readonly ReactiveProperty<bool> _isWaveCountdownVisible = new ReactiveProperty<bool>(false);

        public IReadOnlyReactiveProperty<Vector2> Position => _position;
        public IReadOnlyReactiveProperty<float> RotationAngle => _rotationAngle;
        public IReadOnlyReactiveProperty<float> Speed => _speed;
        public IReadOnlyReactiveProperty<int> LaserCharges => _laserCharges;
        public IReadOnlyReactiveProperty<int> LaserChargeCapacity => _laserChargeCapacity;
        public IReadOnlyReactiveProperty<float> LaserRechargeSecondsRemaining => _laserRechargeSecondsRemaining;
        public IReadOnlyReactiveProperty<int> Points => _points;
        public IReadOnlyReactiveProperty<int> PlayerLives => _playerLives;
        public IReadOnlyReactiveProperty<string> WaveCountdownText => _waveCountdownText;
        public IReadOnlyReactiveProperty<bool> IsWaveCountdownVisible => _isWaveCountdownVisible;

        public override void Dispose()
        {
            base.Dispose();
            _position.Dispose();
            _rotationAngle.Dispose();
            _speed.Dispose();
            _laserCharges.Dispose();
            _laserChargeCapacity.Dispose();
            _laserRechargeSecondsRemaining.Dispose();
            _points.Dispose();
            _playerLives.Dispose();
            _waveCountdownText.Dispose();
            _isWaveCountdownVisible.Dispose();
        }

        public void SetPosition(Vector2 position)
        {
            _position.Value = position;
        }

        public void SetRotationAngle(float angle)
        {
            _rotationAngle.Value = angle;
        }

        public void SetSpeed(float speed)
        {
            _speed.Value = speed;
        }

        public void SetLaserHud(int charges, int capacity, float rechargeSecondsRemaining)
        {
            _laserCharges.Value = charges;
            _laserChargeCapacity.Value = capacity;
            _laserRechargeSecondsRemaining.Value = rechargeSecondsRemaining;
        }

        public void SetPoints(int points)
        {
            _points.Value = points;
        }

        public void SetPlayerLives(int lives)
        {
            _playerLives.Value = Mathf.Max(0, lives);
        }

        public void SetWaveCountdown(string message, bool isVisible)
        {
            _waveCountdownText.Value = message ?? string.Empty;
            _isWaveCountdownVisible.Value = isVisible;
        }

        void IShipHudTelemetrySink.UpdateShipTelemetry(
            Vector2 position,
            float rotationAngle,
            float speed,
            int laserCharges,
            int laserChargeCapacity,
            float laserRechargeSecondsRemaining)
        {
            SetPosition(position);
            SetRotationAngle(rotationAngle);
            SetSpeed(speed);
            SetLaserHud(laserCharges, laserChargeCapacity, laserRechargeSecondsRemaining);
        }
    }
}
