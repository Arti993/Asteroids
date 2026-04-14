using System;
using Asteroids.Core.Spawning;
using UnityEngine;

namespace Asteroids.Core.Services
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

            IContactDamageReceiver contactDamage = source.GetComponent(typeof(IContactDamageReceiver)) as IContactDamageReceiver;

            if (contactDamage == null)
            {
                throw new InvalidOperationException();
            }

            contactDamage.InitializeContactDamage(damage, shipLayerMask);
        }
    }
}

