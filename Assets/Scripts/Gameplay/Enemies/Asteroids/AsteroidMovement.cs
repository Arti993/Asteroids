using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Viewport;
using Asteroids.Core.Services.CameraProvider;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(TriggerContactDamage))]
    public class AsteroidMovement : MonoBehaviour
    {
        private Vector3 _velocity;
        private bool _wrapEnabled;
        private float _asteroidBounceSuppressedUntilTime;
        private Rigidbody2D _rigidbody;
        private Transform _cachedTransform;
        private Camera _cachedCamera;
        private AsteroidBounce _bounce;
        private IAsteroidPhysicsStepCoordinator _coordinator;
        private ICameraProvider _cameraProvider;

        public Vector3 WorldVelocity => _velocity;

        public bool IsAsteroidBounceSuppressed => Time.time < _asteroidBounceSuppressedUntilTime;

        [Inject]
        private void Construct(IAsteroidPhysicsStepCoordinator coordinator, ICameraProvider cameraProvider)
        {
            _coordinator = coordinator;
            _cameraProvider = cameraProvider;
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _cachedTransform = transform;
            _cachedCamera = _cameraProvider.MainCamera;
            TryGetComponent(out _bounce);
        }

        private void OnEnable()
        {
            _coordinator.Register(this);
        }

        private void OnDisable()
        {
            _coordinator.Unregister(this);
        }

        public void Initialize(Vector3 worldVelocity, bool wrapEnabledOnStart = false)
        {
            _velocity = worldVelocity;
            _wrapEnabled = wrapEnabledOnStart;
            _asteroidBounceSuppressedUntilTime = float.NegativeInfinity;
        }

        public void SetWorldVelocity(Vector3 worldVelocity)
        {
            _velocity = worldVelocity;
        }

        public void BeginAsteroidBounceSuppression(float durationSeconds)
        {
            _asteroidBounceSuppressedUntilTime = Time.time + Mathf.Max(0f, durationSeconds);
        }

        public void SyncRigidbodyWithTransform()
        {
            Vector3 world = _cachedTransform.position;
            _rigidbody.position = new Vector2(world.x, world.y);
        }

        internal void ExecuteMovementStep()
        {
            if (_cachedTransform == null)
            {
                return;
            }

            _cachedTransform.position += _velocity * Time.fixedDeltaTime;

            if (_cachedCamera == null)
            {
                _cachedCamera = _cameraProvider.MainCamera;
            }

            if (_cachedCamera == null)
            {
                SyncRigidbodyWithTransform();
                return;
            }

            ViewportWrapUtility.UpdateWrapStateAndApply(_cachedTransform, _cachedCamera, ref _wrapEnabled);
            SyncRigidbodyWithTransform();
        }

        internal void ExecuteBounceStep()
        {
            if (_bounce != null && _bounce.isActiveAndEnabled)
            {
                _bounce.ProcessOverlaps();
            }
        }
    }
}
