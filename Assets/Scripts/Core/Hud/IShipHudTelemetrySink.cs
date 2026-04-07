using UnityEngine;

namespace Asteroids.Core.Hud
{
    public interface IShipHudTelemetrySink
    {
        void UpdateShipTelemetry(
            Vector2 position,
            float rotationAngle,
            float speed,
            int laserCharges,
            int laserChargeCapacity,
            float laserRechargeSecondsRemaining);
    }
}
