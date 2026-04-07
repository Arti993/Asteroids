using UnityEngine;

namespace Asteroids.Core.Services.InputService
{
    public sealed class KeyboardShipMovementInput : IShipMovementInput
    {
        public float GetYawAxis()
        {
            float yawInput = 0f;

            if (Input.GetKey(KeyCode.D))
            {
                yawInput += 1f;
            }

            if (Input.GetKey(KeyCode.A))
            {
                yawInput -= 1f;
            }

            return yawInput;
        }

        public float GetThrustAxis()
        {
            bool isForwardPressed = Input.GetKey(KeyCode.W);
            bool isBackwardPressed = Input.GetKey(KeyCode.S);

            if (isForwardPressed == isBackwardPressed)
            {
                return 0f;
            }

            return isForwardPressed ? 1f : -1f;
        }
    }
}
