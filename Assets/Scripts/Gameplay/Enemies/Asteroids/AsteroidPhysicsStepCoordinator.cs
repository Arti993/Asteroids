using System.Collections.Generic;
using Zenject;

namespace Asteroids.Gameplay.Enemies.Asteroids
{
    public sealed class AsteroidPhysicsStepCoordinator : IAsteroidPhysicsStepCoordinator, IFixedTickable
    {
        private readonly List<AsteroidMovement> _registeredMovements = new List<AsteroidMovement>();
        private readonly List<AsteroidMovement> _stepBuffer = new List<AsteroidMovement>();

        public void Register(AsteroidMovement movement)
        {
            if (movement == null || _registeredMovements.Contains(movement))
            {
                return;
            }

            _registeredMovements.Add(movement);
        }

        public void Unregister(AsteroidMovement movement)
        {
            if (movement == null)
            {
                return;
            }

            _registeredMovements.Remove(movement);
        }

        public void FixedTick()
        {
            RunMovementPhase();
            RunBouncePhase();
        }

        private void RunMovementPhase()
        {
            _stepBuffer.Clear();
            _stepBuffer.AddRange(_registeredMovements);
            for (int i = 0; i < _stepBuffer.Count; i++)
            {
                AsteroidMovement movement = _stepBuffer[i];
                if (movement != null)
                {
                    movement.ExecuteMovementStep();
                }
            }
        }

        private void RunBouncePhase()
        {
            _stepBuffer.Clear();
            _stepBuffer.AddRange(_registeredMovements);
            for (int i = 0; i < _stepBuffer.Count; i++)
            {
                AsteroidMovement movement = _stepBuffer[i];
                if (movement != null)
                {
                    movement.ExecuteBounceStep();
                }
            }
        }
    }
}
