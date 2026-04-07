using UnityEngine;
using Zenject;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    [RequireComponent(typeof(Collider2D))]
    public class AsteroidOffscreenBoundsTrigger : MonoBehaviour
    {
        private AsteroidSpawner _asteroidSpawner;

        [Inject]
        private void Construct(AsteroidSpawner asteroidSpawner)
        {
            _asteroidSpawner = asteroidSpawner;
        }

        private void OnTriggerExit2D(Collider2D other)
        {

            if (other.TryGetComponent(out AsteroidMovement asteroid) == false)
            {
                return;
            }

            _asteroidSpawner.HandleOffscreenExit(asteroid);
        }
    }
}
