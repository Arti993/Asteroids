using System;
using UnityEngine;

namespace Asteroids.Core.Spawning
{
    public class PooledParticleEffect : MonoBehaviour
    {
        private const float LifetimePaddingSeconds = 0.2f;

        private ParticleSystem[] _particleSystems;
        private float _lifetimeSeconds;
        private float _elapsedSeconds;
        private Action _onFinished;
        private bool _isFinished;

        private void Awake()
        {
            _particleSystems = GetComponentsInChildren<ParticleSystem>(true);
            _lifetimeSeconds = CalculateLifetimeSeconds(_particleSystems);
        }

        private void OnEnable()
        {
            _elapsedSeconds = 0f;
            _isFinished = false;
            PlayAllParticleSystems();
        }

        private void OnDisable()
        {
            _onFinished = null;
            StopAndClearAllParticleSystems();
        }

        private void StopAndClearAllParticleSystems()
        {
            if (_particleSystems == null)
            {
                return;
            }

            for (int i = 0; i < _particleSystems.Length; i++)
            {
                ParticleSystem particleSystem = _particleSystems[i];
                if (particleSystem != null)
                {
                    particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
            }
        }

        private void Update()
        {
            if (_isFinished)
            {
                return;
            }

            _elapsedSeconds += Time.deltaTime;
            if (_elapsedSeconds >= _lifetimeSeconds)
            {
                _isFinished = true;
                _onFinished?.Invoke();
            }
        }

        public void Initialize(Action onFinished)
        {
            _onFinished = onFinished;
        }

        private void PlayAllParticleSystems()
        {
            for (int i = 0; i < _particleSystems.Length; i++)
            {
                _particleSystems[i].Play(true);
            }
        }

        private float CalculateLifetimeSeconds(ParticleSystem[] systems)
        {
            float maxLifetime = LifetimePaddingSeconds;

            for (int i = 0; i < systems.Length; i++)
            {
                ParticleSystem.MainModule main = systems[i].main;
                float lifetime = main.duration + main.startLifetime.constantMax + LifetimePaddingSeconds;
                if (lifetime > maxLifetime)
                {
                    maxLifetime = lifetime;
                }
            }

            return maxLifetime;
        }
    }
}
