using Asteroids.UI.ViewModels;

using TMPro;

using UniRx;

using UnityEngine;

namespace Asteroids.UI.Views
{
    public class HudWindowView : BaseWindowView<HudWindowViewModel>
    {
        [SerializeField] private TMP_Text _positionText;
        [SerializeField] private TMP_Text _rotationText;
        [SerializeField] private TMP_Text _speedText;
        [SerializeField] private TMP_Text _laserChargesText;
        [SerializeField] private TMP_Text _laserCooldownText;
        [SerializeField] private TMP_Text _pointsText;
        [SerializeField] private Transform _playerLives;
        [SerializeField] private TMP_Text _waveCountdownText;

        protected override void BindEvents()
        {
            TryResolveWaveCountdownText();

            ViewModel.Position
                .Subscribe(position => _positionText.text = $"Position: {position.x:0.0}, {position.y:0.0}")
                .AddTo(Disposables);

            ViewModel.RotationAngle
                .Subscribe(angle => _rotationText.text = $"Rotation: {angle:0.0}°")
                .AddTo(Disposables);

            ViewModel.Speed
                .Subscribe(speed => _speedText.text = $"Speed: {speed:0.0}")
                .AddTo(Disposables);

            Observable.CombineLatest(
                    ViewModel.LaserCharges,
                    ViewModel.LaserChargeCapacity,
                    (charges, capacity) => capacity <= 0
                        ? "Laser Charges: —"
                        : $"Laser Charges: {charges} / {capacity}")
                .Subscribe(text => _laserChargesText.text = text)
                .AddTo(Disposables);

            ViewModel.LaserRechargeSecondsRemaining
                .Subscribe(seconds =>
                {
                    _laserCooldownText.text = seconds > 0.001f
                        ? $"Laser Cooldown: {seconds:0.0}s"
                        : "Laser Cooldown: —";
                })
                .AddTo(Disposables);

            ViewModel.Points
                .Subscribe(points => _pointsText.text = $"Points: {points}")
                .AddTo(Disposables);

            ViewModel.PlayerLives
                .Subscribe(UpdatePlayerLivesDisplay)
                .AddTo(Disposables);

            Observable.CombineLatest(
                    ViewModel.WaveCountdownText,
                    ViewModel.IsWaveCountdownVisible,
                    (message, isVisible) => new { message, isVisible })
                .Subscribe(data =>
                {
                    if (_waveCountdownText == null)
                    {
                        return;
                    }

                    _waveCountdownText.gameObject.SetActive(data.isVisible);
                    _waveCountdownText.text = data.message;
                })
                .AddTo(Disposables);
        }

        private void TryResolveWaveCountdownText()
        {
            if (_waveCountdownText != null)
            {
                return;
            }

            TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                TMP_Text text = texts[i];
                if (text == null)
                {
                    continue;
                }

                if (text.name.IndexOf("wave", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || text.name.IndexOf("countdown", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    _waveCountdownText = text;
                    break;
                }
            }
        }

        private void UpdatePlayerLivesDisplay(int lives)
        {
            if (_playerLives == null)
            {
                return;
            }

            int maxLivesDisplayCount = _playerLives.childCount;
            int clampedLives = Mathf.Clamp(lives, 0, maxLivesDisplayCount);
            for (int i = 0; i < maxLivesDisplayCount; i++)
            {
                _playerLives.GetChild(i).gameObject.SetActive(i < clampedLives);
            }
        }
    }
}
