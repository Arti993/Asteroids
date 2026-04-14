using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Viewport;
using Asteroids.Core.Services.CameraProvider;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Enemies.Ufos
{
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(TriggerContactDamage))]
    [RequireComponent(typeof(UfoWeaponsController))]
    public class UfoMovement : MonoBehaviour
    {
        private Vector3 _velocity;
        private float _verticalAmplitude;
        private float _verticalFrequency;
        private float _baseY;
        private float _phase;
        private bool _wrapEnabled;
        private Transform _cachedTransform;
        private Camera _cachedCamera;
        private ICameraProvider _cameraProvider;

        [Inject]
        private void Construct(ICameraProvider cameraProvider)
        {
            _cameraProvider = cameraProvider;
        }

        private void Awake()
        {
            _cachedTransform = transform;
            _cachedCamera = _cameraProvider.MainCamera;
        }

        public void Initialize(float speedAlongX, float verticalAmplitude, float verticalFrequency)
        {
            _velocity = new Vector3(speedAlongX, 0f, 0f);
            _verticalAmplitude = Mathf.Max(0f, verticalAmplitude);
            _verticalFrequency = Mathf.Max(0f, verticalFrequency);
            _baseY = _cachedTransform.position.y;
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _wrapEnabled = false;
        }

        private void FixedUpdate()
        {
            if (_cachedTransform == null)
            {
                return;
            }

            Vector3 position = _cachedTransform.position;
            position.x += _velocity.x * Time.fixedDeltaTime;
            _phase += _verticalFrequency * Time.fixedDeltaTime;
            position.y = _baseY + Mathf.Sin(_phase) * _verticalAmplitude;
            _cachedTransform.position = position;

            if (_cachedCamera == null)
            {
                _cachedCamera = _cameraProvider.MainCamera;
            }

            if (_cachedCamera == null)
            {
                return;
            }

            ViewportWrapUtility.UpdateWrapStateAndApply(_cachedTransform, _cachedCamera, ref _wrapEnabled);
        }
    }
}
