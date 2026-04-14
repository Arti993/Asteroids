using UnityEngine;

namespace Asteroids.Core.Services
{
    public interface IContactDamageReceiver
    {
        void InitializeContactDamage(float damage, LayerMask targetLayerMask);
    }
}
