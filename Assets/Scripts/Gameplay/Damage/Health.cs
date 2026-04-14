using System;
using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Damage
{
    public class Health : MonoBehaviour, IDamageable
    {
        private const float DefaultMaxHealth = 1f;

        private float _maxHealth = DefaultMaxHealth;

        private float _currentHealth;
        private bool _isDead;
        private bool _isInvulnerable;
        private IHealthDeathPolicy _healthDeathPolicy;

        public event Action Died;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        [Inject]
        private void Construct(IHealthDeathPolicy healthDeathPolicy)
        {
            _healthDeathPolicy = healthDeathPolicy;
        }

        public void SetMaxHealth(float maxHealth)
        {
            _maxHealth = Mathf.Max(0f, maxHealth);
            _currentHealth = _maxHealth;
            _isDead = false;
            Died = null;
        }

        public void SetInvulnerable(bool isInvulnerable)
        {
            _isInvulnerable = isInvulnerable;
        }

        public void TakeDamage(float damage)
        {
            if (damage <= 0f || _isInvulnerable)
            {
                return;
            }

            _currentHealth -= damage;

            if (_currentHealth <= 0f && _isDead == false)
            {
                _isDead = true;
                Action onDied = Died;
                onDied?.Invoke();
                if (onDied == null)
                {
                    IHealthDeathPolicy healthDeathPolicy = _healthDeathPolicy ?? HealthDeathPolicy.Instance;
                    healthDeathPolicy.HandleDeath(this);
                }
            }
        }

        public bool IsDead => _isDead;
    }
}

