using UnityEngine;

namespace Asteroids.Gameplay.Viewport
{
    public static class ViewportWrapUtility
    {
        public static Camera ResolveCamera(Camera cachedCamera)
        {
            if (cachedCamera != null)
            {
                return cachedCamera;
            }

            return Camera.main;
        }

        public static bool UpdateWrapStateAndApply(Transform transform, Camera camera, ref bool wrapEnabled)
        {
            if (transform == null || camera == null)
            {
                return false;
            }

            if (wrapEnabled)
            {
                ApplyWrap(transform, camera);
                return true;
            }

            if (IsInsideVisibleRect(transform.position, camera))
            {
                wrapEnabled = true;
            }

            return true;
        }

        public static bool TryGetWorldBounds(
            Camera camera,
            float depthAlongView,
            out float minX,
            out float maxX,
            out float minY,
            out float maxY)
        {
            minX = 0f;
            maxX = 0f;
            minY = 0f;
            maxY = 0f;

            if (camera == null)
            {
                return false;
            }

            Vector3 bottomLeft = camera.ViewportToWorldPoint(new Vector3(0f, 0f, depthAlongView));
            Vector3 topRight = camera.ViewportToWorldPoint(new Vector3(1f, 1f, depthAlongView));

            minX = Mathf.Min(bottomLeft.x, topRight.x);
            maxX = Mathf.Max(bottomLeft.x, topRight.x);
            minY = Mathf.Min(bottomLeft.y, topRight.y);
            maxY = Mathf.Max(bottomLeft.y, topRight.y);

            float width = maxX - minX;
            float height = maxY - minY;

            if (width <= Mathf.Epsilon || height <= Mathf.Epsilon)
            {
                return false;
            }

            return true;
        }

        public static void ApplyWrap(Transform transform, Camera camera)
        {
            if (transform == null || camera == null)
            {
                return;
            }

            Vector3 position = transform.position;
            float depth = position.z - camera.transform.position.z;

            if (TryGetWorldBounds(camera, depth, out float minX, out float maxX, out float minY, out float maxY) == false)
            {
                return;
            }

            float width = maxX - minX;
            float height = maxY - minY;

            while (position.x < minX)
            {
                position.x += width;
            }

            while (position.x > maxX)
            {
                position.x -= width;
            }

            while (position.y < minY)
            {
                position.y += height;
            }

            while (position.y > maxY)
            {
                position.y -= height;
            }

            transform.position = position;
        }

        public static bool IsInsideVisibleRect(Vector3 worldPosition, Camera camera)
        {
            if (camera == null)
            {
                return false;
            }

            float depth = worldPosition.z - camera.transform.position.z;

            if (TryGetWorldBounds(camera, depth, out float minX, out float maxX, out float minY, out float maxY) == false)
            {
                return false;
            }

            return worldPosition.x >= minX
                && worldPosition.x <= maxX
                && worldPosition.y >= minY
                && worldPosition.y <= maxY;
        }
    }
}
