using System;
using Asteroids.Core.Spawning;
using Asteroids.Gameplay.Damage;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    public class EffectsService
    {
        public void SpawnExplosion(ISpawner<PooledParticleEffect> explosionSpawner, Vector3 position)
        {
            if (explosionSpawner == null)
            {
                return;
            }

            PooledParticleEffect effect = explosionSpawner.Spawn(position, Quaternion.identity, null);

            effect.Initialize(() => explosionSpawner.Despawn(effect));
        }

        public void SetupContactDamage(GameObject source, float damage, LayerMask shipLayerMask)
        {
            if (source == null)
            {
                return;
            }

            TriggerContactDamage contactDamage = source.GetComponent<TriggerContactDamage>();

            if (contactDamage == null)
            {
                throw new InvalidOperationException();
            }

            contactDamage.Initialize(damage, shipLayerMask);
        }
    }
}

