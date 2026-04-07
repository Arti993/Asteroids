using Asteroids.Gameplay.Viewport;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    public class AsteroidSpawnPositionService
    {
        private const int MaxSpawnSamples = 96;
        private const float InwardVelocityMaxDeviationDegrees = 25f;
        private const float NearZeroSqrEpsilon = 1e-8f;
        private const float RayDirectionEpsilon = 1e-6f;
        private const float SpawnBandScale = 0.4f;
        private readonly ViewportSpawnBandService _viewportSpawnBandService;

        public AsteroidSpawnPositionService(ViewportSpawnBandService viewportSpawnBandService)
        {
            _viewportSpawnBandService = viewportSpawnBandService;
        }

        public Vector2 GetViewportCenterWorldXY(Camera camera, float worldZ)
        {
            float depth = worldZ - camera.transform.position.z;

            if (ViewportWrapUtility.TryGetWorldBounds(camera, depth, out float minX, out float maxX, out float minY, out float maxY) == false)
            {
                return Vector2.zero;
            }

            return new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
        }

        public bool TrySampleSpawnPosition(Camera camera, float worldZ, out Vector2 spawnXY)
        {
            spawnXY = Vector2.zero;

            if (_viewportSpawnBandService.TryGetSpawnBandBounds(
                    camera,
                    worldZ,
                    SpawnBandScale,
                    out float vMinX,
                    out float vMaxX,
                    out float vMinY,
                    out float vMaxY,
                    out float band) == false)
            {
                return false;
            }

            float outerMinX = vMinX - band;
            float outerMaxX = vMaxX + band;
            float outerMinY = vMinY - band;
            float outerMaxY = vMaxY + band;

            for (int attempt = 0; attempt < MaxSpawnSamples; attempt++)
            {
                float x = Random.Range(outerMinX, outerMaxX);
                float y = Random.Range(outerMinY, outerMaxY);

                bool insideVisible = x >= vMinX && x <= vMaxX && y >= vMinY && y <= vMaxY;
                if (insideVisible == false)
                {
                    spawnXY = new Vector2(x, y);
                    return true;
                }
            }

            return false;
        }

        public Vector3 ComputeInwardVelocity(
            Vector2 spawnXY,
            Vector2 viewCenter,
            float speed,
            float minX,
            float maxX,
            float minY,
            float maxY)
        {
            Vector2 toCenter = viewCenter - spawnXY;

            if (toCenter.sqrMagnitude < NearZeroSqrEpsilon)
            {
                return new Vector3(0f, -speed, 0f);
            }

            float baseAngle = Mathf.Atan2(toCenter.y, toCenter.x);
            float delta = Random.Range(-InwardVelocityMaxDeviationDegrees, InwardVelocityMaxDeviationDegrees) * Mathf.Deg2Rad;
            float finalAngle = baseAngle + delta;

            Vector2 direction = new Vector2(Mathf.Cos(finalAngle), Mathf.Sin(finalAngle));

            if (RayIntersectsViewForward(spawnXY, direction, minX, maxX, minY, maxY) == false)
            {
                direction = new Vector2(Mathf.Cos(baseAngle), Mathf.Sin(baseAngle));
            }

            if (RayIntersectsViewForward(spawnXY, direction, minX, maxX, minY, maxY) == false)
            {
                direction = toCenter.normalized;
            }

            return new Vector3(direction.x * speed, direction.y * speed, 0f);
        }

        private bool RayIntersectsViewForward(
            Vector2 origin,
            Vector2 direction,
            float minX,
            float maxX,
            float minY,
            float maxY)
        {
            float tMin = 0f;
            float tMax = float.PositiveInfinity;

            if (Mathf.Abs(direction.x) < RayDirectionEpsilon)
            {
                if (origin.x < minX || origin.x > maxX)
                {
                    return false;
                }
            }
            else
            {
                float invDx = 1f / direction.x;
                float t1 = (minX - origin.x) * invDx;
                float t2 = (maxX - origin.x) * invDx;

                if (t1 > t2)
                {
                    float t = t1;
                    t1 = t2;
                    t2 = t;
                }

                tMin = Mathf.Max(tMin, t1);
                tMax = Mathf.Min(tMax, t2);
            }

            if (Mathf.Abs(direction.y) < RayDirectionEpsilon)
            {
                if (origin.y < minY || origin.y > maxY)
                {
                    return false;
                }
            }
            else
            {
                float invDy = 1f / direction.y;
                float t1 = (minY - origin.y) * invDy;
                float t2 = (maxY - origin.y) * invDy;

                if (t1 > t2)
                {
                    float t = t1;
                    t1 = t2;
                    t2 = t;
                }

                tMin = Mathf.Max(tMin, t1);
                tMax = Mathf.Min(tMax, t2);
            }

            if (tMin > tMax || tMax < 0f)
            {
                return false;
            }

            float tEnter = Mathf.Max(0f, tMin);
            return tEnter <= tMax;
        }
    }
}

