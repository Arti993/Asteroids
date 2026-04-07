using UnityEngine;

namespace Asteroids.Gameplay.Viewport
{
    public class ViewportSpawnBandService
    {
        public bool TryGetSpawnBandBounds(
            Camera camera,
            float worldZ,
            float spawnBandScale,
            out float minX,
            out float maxX,
            out float minY,
            out float maxY,
            out float band)
        {
            minX = 0f;
            maxX = 0f;
            minY = 0f;
            maxY = 0f;
            band = 0f;

            if (camera == null)
            {
                return false;
            }

            float depth = worldZ - camera.transform.position.z;
            if (ViewportWrapUtility.TryGetWorldBounds(camera, depth, out minX, out maxX, out minY, out maxY) == false)
            {
                return false;
            }

            float viewW = maxX - minX;
            float viewH = maxY - minY;
            band = Mathf.Max(0f, spawnBandScale) * Mathf.Max(viewW, viewH);
            return true;
        }
    }
}
