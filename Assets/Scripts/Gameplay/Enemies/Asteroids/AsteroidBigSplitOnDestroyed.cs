using Asteroids.Gameplay.Damage;
using Asteroids.Data;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(AsteroidMovement))]
    public class AsteroidBigSplitOnDestroyed : MonoBehaviour
    {
        private Health _health;
        private Transform _cachedTransform;
        private AsteroidConfig _asteroidConfig;
        private float _miniMoveSpeed;
        private AsteroidMiniSplitSpawner _miniSplitSpawner;
        private HealthDeathObserver _healthDeathObserver;
        private IHealthDeathObserverFactory _healthDeathObserverFactory;

        [Inject]
        private void Construct(
            AsteroidMiniSplitSpawner miniSplitSpawner,
            IHealthDeathObserverFactory healthDeathObserverFactory)
        {
            _miniSplitSpawner = miniSplitSpawner;
            _healthDeathObserverFactory = healthDeathObserverFactory;
        }

        private void Awake()
        {
            _health = GetComponent<Health>();
            _cachedTransform = transform;
            _healthDeathObserver = _healthDeathObserverFactory.Create(_health, OnAsteroidHealthDied);
        }

        public void Initialize(AsteroidConfig asteroidConfig, float miniMoveSpeed)
        {
            _asteroidConfig = asteroidConfig;
            _miniMoveSpeed = miniMoveSpeed;
            _healthDeathObserver?.Unsubscribe();
            _healthDeathObserver?.Subscribe();
        }

        private void OnDisable()
        {
            _healthDeathObserver?.Unsubscribe();
        }

        private void OnAsteroidHealthDied()
        {
            _miniSplitSpawner.TrySplit(_cachedTransform, _asteroidConfig, _miniMoveSpeed);
        }
    }
}
