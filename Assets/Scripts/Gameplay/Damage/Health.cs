using System;
using UnityEngine;

namespace Asteroids.Gameplay.Damage
{
    public class Health : MonoBehaviour, IDamageable
    {
        private const float DefaultMaxHealth = 1f;

        private float _maxHealth = DefaultMaxHealth;

        private float _currentHealth;
        private bool _isDead;
        private bool _isInvulnerable;
        private Action _onDiedCallback;

        public event Action Died;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        public void SetMaxHealth(float maxHealth)
        {
            _maxHealth = Mathf.Max(0f, maxHealth);
            _currentHealth = _maxHealth;
            _isDead = false;
        }

        public void SetOnDiedCallback(Action onDiedCallback)
        {
            _onDiedCallback = onDiedCallback;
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
                Died?.Invoke();

                if (_onDiedCallback != null)
                {
                    _onDiedCallback.Invoke();
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }

        public bool IsDead => _isDead;
    }
}

