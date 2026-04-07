using UnityEngine;
using UnityEngine.UI;
using Asteroids.Core.Services.GameStatesService;

namespace Asteroids.Gameplay.Input
{
    public sealed class MobileTouchWeaponPanel : MonoBehaviour
    {
        [SerializeField] private Button _rocketAutoToggleButton;
        [SerializeField] private Button _laserButton;
        [SerializeField] private Image _rocketAutoActivityIndicator;
        [SerializeField] private Button _pauseButton;

        private bool _laserRequested;
        private bool _pauseRequested;
        private bool _pauseButtonLocked;
        private bool _rocketAutoFireEnabled;

        private void Awake()
        {
            if (_laserButton != null)
            {
                _laserButton.onClick.AddListener(OnLaserClicked);
            }

            if (_rocketAutoToggleButton != null)
            {
                _rocketAutoToggleButton.onClick.AddListener(OnRocketAutoToggleClicked);
            }

            if (_pauseButton != null)
            {
                _pauseButton.onClick.AddListener(OnPauseClicked);
            }

            RefreshRocketAutoActivityIndicator();
        }

        private void OnDestroy()
        {
            if (_laserButton != null)
            {
                _laserButton.onClick.RemoveListener(OnLaserClicked);
            }

            if (_rocketAutoToggleButton != null)
            {
                _rocketAutoToggleButton.onClick.RemoveListener(OnRocketAutoToggleClicked);
            }

            if (_pauseButton != null)
            {
                _pauseButton.onClick.RemoveListener(OnPauseClicked);
            }
        }

        public bool IsRocketAutoFireEnabled()
        {
            return _rocketAutoFireEnabled;
        }

        public bool ConsumeLaserFireRequested()
        {
            if (_laserRequested == false)
            {
                return false;
            }

            _laserRequested = false;
            return true;
        }

        public bool ConsumePauseRequested()
        {
            if (_pauseRequested == false)
            {
                return false;
            }

            _pauseRequested = false;
            return true;
        }

        public void RefreshPauseButtonForState(GameState state)
        {
            if (_pauseButton == null || _pauseButtonLocked == false)
            {
                return;
            }

            if (_pauseRequested)
            {
                return;
            }

            if (state == GameState.Gameplay)
            {
                _pauseButtonLocked = false;
                _pauseButton.interactable = true;
            }
        }

        private void OnLaserClicked()
        {
            _laserRequested = true;
        }

        private void OnRocketAutoToggleClicked()
        {
            _rocketAutoFireEnabled = !_rocketAutoFireEnabled;
            RefreshRocketAutoActivityIndicator();
        }

        private void OnPauseClicked()
        {
            _pauseRequested = true;
            _pauseButtonLocked = true;
            if (_pauseButton != null)
            {
                _pauseButton.interactable = false;
            }
        }


        private void RefreshRocketAutoActivityIndicator()
        {
            if (_rocketAutoActivityIndicator != null)
            {
                _rocketAutoActivityIndicator.gameObject.SetActive(_rocketAutoFireEnabled);
            }
        }
    }
}
