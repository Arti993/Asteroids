using Asteroids.Gameplay.Viewport;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies.Ufos
{
    public class UfoSpawnPositionService
    {
        private readonly ViewportSpawnBandService _viewportSpawnBandService;

        public UfoSpawnPositionService(ViewportSpawnBandService viewportSpawnBandService)
        {
            _viewportSpawnBandService = viewportSpawnBandService;
        }

        public bool TrySampleSpawnPosition(
            Camera camera,
            float worldZ,
            float spawnBandScale,
            out Vector2 spawnXY,
            out float speedAlongX)
        {
            spawnXY = Vector2.zero;
            speedAlongX = 0f;

            if (_viewportSpawnBandService.TryGetSpawnBandBounds(
                    camera,
                    worldZ,
                    spawnBandScale,
                    out float vMinX,
                    out float vMaxX,
                    out float vMinY,
                    out float vMaxY,
                    out float band) == false)
            {
                return false;
            }

            float leftMinX = vMinX - band;
            float leftMaxX = vMinX;
            float rightMinX = vMaxX;
            float rightMaxX = vMaxX + band;
            float y = Random.Range(vMinY, vMaxY);
            bool spawnFromLeft = Random.value < 0.5f;

            if (spawnFromLeft)
            {
                spawnXY = new Vector2(Random.Range(leftMinX, leftMaxX), y);
                speedAlongX = 1f;
                return true;
            }

            spawnXY = new Vector2(Random.Range(rightMinX, rightMaxX), y);
            speedAlongX = -1f;
            return true;
        }
    }
}

