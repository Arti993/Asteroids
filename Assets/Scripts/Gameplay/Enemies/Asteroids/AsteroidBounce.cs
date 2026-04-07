using UnityEngine;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(AsteroidMovement))]
    public class AsteroidBounce : MonoBehaviour
    {
        private const float MinNormalSqr = 1e-8f;
        private const float MinVectorSqr = 1e-12f;
        private const int OverlapBufferSize = 24;
        private const string AsteroidLayerName = "Asteroid";

        private AsteroidMovement _movement;
        private Collider2D _collider;
        private ContactFilter2D _asteroidFilter;
        private Collider2D[] _overlapResults;

        private void Awake()
        {
            _movement = GetComponent<AsteroidMovement>();
            _collider = GetComponent<Collider2D>();
            _overlapResults = new Collider2D[OverlapBufferSize];
            _asteroidFilter = default;
            _asteroidFilter.useLayerMask = true;
            _asteroidFilter.layerMask = LayerMask.GetMask(AsteroidLayerName);
            _asteroidFilter.useTriggers = true;
        }

        public void ProcessOverlaps()
        {
            int count = _collider.OverlapCollider(_asteroidFilter, _overlapResults);
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = _overlapResults[i];

                if (hit == null || hit == _collider)
                {
                    continue;
                }

                if (hit.TryGetComponent(out AsteroidMovement otherMovement) == false)
                {
                    continue;
                }

                if (_movement.IsAsteroidBounceSuppressed || otherMovement.IsAsteroidBounceSuppressed)
                {
                    continue;
                }

                if (gameObject.GetInstanceID() >= hit.gameObject.GetInstanceID())
                {
                    continue;
                }

                TrySwapVelocityAlongNormal(hit, otherMovement);
            }
        }

        private void TrySwapVelocityAlongNormal(Collider2D otherCollider, AsteroidMovement otherMovement)
        {
            Vector2 centerA = GetWorldCollisionCenter(_collider);
            Vector2 centerB = GetWorldCollisionCenter(otherCollider);
            Vector2 delta = centerB - centerA;
            float deltaSqr = delta.sqrMagnitude;

            if (deltaSqr < MinNormalSqr)
            {
                return;
            }

            Vector2 normal = delta * (1f / Mathf.Sqrt(deltaSqr));

            Vector2 v1 = _movement.WorldVelocity;
            Vector2 v2 = otherMovement.WorldVelocity;

            if (Vector2.Dot(v2 - v1, normal) >= 0f)
            {
                return;
            }

            float v1Along = Vector2.Dot(v1, normal);
            float v2Along = Vector2.Dot(v2, normal);
            Vector2 v1Tangential = v1 - v1Along * normal;
            Vector2 v2Tangential = v2 - v2Along * normal;
            Vector2 v1New = v1Tangential + v2Along * normal;
            Vector2 v2New = v2Tangential + v1Along * normal;

            float speed1 = v1.magnitude;
            float speed2 = v2.magnitude;

            v1 = RestoreSpeed(v1New, speed1, normal);
            v2 = RestoreSpeed(v2New, speed2, normal);

            Vector3 w1 = _movement.WorldVelocity;
            Vector3 w2 = otherMovement.WorldVelocity;
            _movement.SetWorldVelocity(new Vector3(v1.x, v1.y, w1.z));
            otherMovement.SetWorldVelocity(new Vector3(v2.x, v2.y, w2.z));
        }

        private Vector2 GetWorldCollisionCenter(Collider2D collider)
        {
            if (collider is CircleCollider2D circle)
            {
                return circle.transform.TransformPoint(circle.offset);
            }

            return collider.bounds.center;
        }

        private Vector2 RestoreSpeed(Vector2 velocity, float speed, Vector2 normal)
        {
            if (velocity.sqrMagnitude < MinVectorSqr)
            {
                Vector2 tangent = new Vector2(-normal.y, normal.x);
                return tangent.normalized * speed;
            }

            return velocity.normalized * speed;
        }
    }
}
