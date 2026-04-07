using Asteroids.UI.Models;

using UniRx;

using UnityEngine;

namespace Asteroids.UI.ViewModels
{
    public class HudWindowViewModel : BaseWindowViewModel<HudWindowModel>
    {
        public HudWindowViewModel(HudWindowModel model) : base(model)
        {
        }

        public IReadOnlyReactiveProperty<Vector2> Position => Model.Position;
        public IReadOnlyReactiveProperty<float> RotationAngle => Model.RotationAngle;
        public IReadOnlyReactiveProperty<float> Speed => Model.Speed;
        public IReadOnlyReactiveProperty<int> LaserCharges => Model.LaserCharges;
        public IReadOnlyReactiveProperty<int> LaserChargeCapacity => Model.LaserChargeCapacity;
        public IReadOnlyReactiveProperty<float> LaserRechargeSecondsRemaining => Model.LaserRechargeSecondsRemaining;
        public IReadOnlyReactiveProperty<int> Points => Model.Points;
        public IReadOnlyReactiveProperty<int> PlayerLives => Model.PlayerLives;
        public IReadOnlyReactiveProperty<string> WaveCountdownText => Model.WaveCountdownText;
        public IReadOnlyReactiveProperty<bool> IsWaveCountdownVisible => Model.IsWaveCountdownVisible;
    }
}
