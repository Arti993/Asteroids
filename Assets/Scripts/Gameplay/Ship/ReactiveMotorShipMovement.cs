using Asteroids.Core.Services.InputService;
using Asteroids.Core.Services.CameraProvider;
using Asteroids.Data;
using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Viewport;
using Zenject;
using UnityEngine;

namespace Asteroids.Gameplay.Ship
{
    [RequireComponent(typeof(Health))]
    public class ReactiveMotorShipMovement : MonoBehaviour
    {
        private const float MovementAxisDeadZone = 0.12f;

        [SerializeField] private Transform _turbinTransform;

        private ShipConfig _shipConfig;
        private IShipMovementInput _movementInput;

        private Transform _cachedTransform;
        private Camera _cachedCamera;
        private Transform _thrustSpawnPoint;
        private ParticleSystem _thrustEffect;
        private Vector3 _velocity;
        private float _thrustInput;
        private ICameraProvider _cameraProvider;

        [Inject]
        private void Construct(
            ShipConfig shipConfig,
            IShipMovementInput movementInput,
            ICameraProvider cameraProvider)
        {
            _shipConfig = shipConfig;
            _movementInput = movementInput;
            _cameraProvider = cameraProvider;
        }

        private void Awake()
        {
            _cachedTransform = transform;
            _cachedCamera = _cameraProvider.MainCamera;
            _thrustSpawnPoint = _turbinTransform != null ? _turbinTransform : _cachedTransform;
            EnsureThrustEffectInstance();
        }

        private void Update()
        {
            if (_shipConfig == null)
            {
                return;
            }

            HandleRotation();
            bool isThrustEffectActive = HandleThrustInput();
            SetThrustEffectActive(isThrustEffectActive);
        }

        private void FixedUpdate()
        {
            if (_shipConfig == null)
            {
                return;
            }

            if (Mathf.Abs(_thrustInput) > 0f)
            {
                Vector3 thrust = _cachedTransform.up * (_shipConfig.MotorAcceleration * _thrustInput);
                _velocity += thrust * Time.fixedDeltaTime;
                _velocity = Vector3.ClampMagnitude(_velocity, _shipConfig.MaxMotorSpeed);
            }

            _cachedTransform.position += _velocity * Time.fixedDeltaTime;

            if (_cachedCamera == null)
            {
                _cachedCamera = _cameraProvider.MainCamera;
            }

            if (_cachedCamera != null)
            {
                ViewportWrapUtility.ApplyWrap(_cachedTransform, _cachedCamera);
            }
        }

        public void SetMotorEnabled(bool isEnabled)
        {
            _thrustInput = isEnabled ? 1f : 0f;
            SetThrustEffectActive(isEnabled);
        }

        public Vector3 Velocity => _velocity;

        private void HandleRotation()
        {
            float yawInput = _movementInput.GetYawAxis();

            if (Mathf.Abs(yawInput) < MovementAxisDeadZone)
            {
                return;
            }

            float angleStep = _shipConfig.RotationSpeedDegreesPerSecond * Time.deltaTime;
            _cachedTransform.Rotate(Vector3.forward * (-yawInput * angleStep), Space.Self);
        }

        private bool HandleThrustInput()
        {
            float thrustAxis = _movementInput.GetThrustAxis();
            bool isForwardPressed = thrustAxis > MovementAxisDeadZone;
            bool isBackwardPressed = thrustAxis < -MovementAxisDeadZone;
            bool isThrustEffectActive = isForwardPressed || isBackwardPressed;

            if (isForwardPressed == isBackwardPressed)
            {
                _thrustInput = 0f;
                return isThrustEffectActive;
            }

            _thrustInput = isForwardPressed ? 1f : -1f;
            return true;
        }

        private void SetThrustEffectActive(bool isActive)
        {
            if (_thrustEffect == null)
            {
                return;
            }

            if (isActive)
            {
                if (_thrustEffect.isPlaying == false)
                {
                    _thrustEffect.Play();
                }

                return;
            }

            _thrustEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void EnsureThrustEffectInstance()
        {
            if (_shipConfig == null)
            {
                return;
            }

            ParticleSystem thrustEffectPrefab = _shipConfig.ThrustEffectPrefab;
            if (thrustEffectPrefab == null)
            {
                return;
            }

            if (_thrustEffect != null)
            {
                return;
            }

            _thrustEffect = Instantiate(thrustEffectPrefab, _thrustSpawnPoint);
            _thrustEffect.transform.localPosition = Vector3.zero;
            _thrustEffect.transform.localRotation = Quaternion.identity;
        }

    }
}

