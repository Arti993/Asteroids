using Asteroids.Core.Services.CameraProvider;
using UnityEngine;

namespace Asteroids.Gameplay.Enemies
{
    public class EnemySpawnWaveValidator
    {
        private readonly ICameraProvider _cameraProvider;

        public EnemySpawnWaveValidator(ICameraProvider cameraProvider)
        {
            _cameraProvider = cameraProvider;
        }

        public bool TryValidate(
            bool canSpawnByDependencies,
            Transform shipTransform,
            int spawnCount,
            float primaryMoveSpeed,
            out int validatedSpawnCount,
            out float spawnZ,
            out float validatedPrimarySpeed,
            out Camera camera,
            bool requireSecondaryPositive = false,
            float secondaryMoveSpeed = 0f)
        {
            validatedSpawnCount = 0;
            spawnZ = 0f;
            validatedPrimarySpeed = 0f;
            camera = null;

            if (canSpawnByDependencies == false || shipTransform == null)
            {
                return false;
            }

            validatedSpawnCount = Mathf.Max(0, spawnCount);

            if (validatedSpawnCount == 0)
            {
                return false;
            }

            validatedPrimarySpeed = primaryMoveSpeed;

            if (validatedPrimarySpeed <= 0f)
            {
                return false;
            }

            if (requireSecondaryPositive && secondaryMoveSpeed <= 0f)
            {
                return false;
            }

            camera = _cameraProvider.MainCamera;

            if (camera == null)
            {
                return false;
            }

            spawnZ = shipTransform.position.z;

            return true;
        }
    }
}
