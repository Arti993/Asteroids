using System;
using System.Reflection;
using Asteroids.Core.Services.InputService;
using UnityEngine;

namespace Asteroids.Gameplay.Input
{
    public sealed class MobileShipMovementInput : MonoBehaviour, IShipMovementInput
    {
        private const string HorizontalAxis = "Horizontal";
        private const string VerticalAxis = "Vertical";

        [SerializeField] private MonoBehaviour _rotateJoystick;
        [SerializeField] private MonoBehaviour _thrustJoystick;

        private Func<float> _readYawFromJoystick;
        private Func<float> _readThrustFromJoystick;

        private void Awake()
        {
            BindRotateJoystick();
            BindThrustJoystick();
        }

        public float GetYawAxis()
        {
            return _readYawFromJoystick != null ? _readYawFromJoystick() : 0f;
        }

        public float GetThrustAxis()
        {
            return _readThrustFromJoystick != null ? _readThrustFromJoystick() : 0f;
        }

        private void BindRotateJoystick()
        {
            if (_rotateJoystick == null)
            {
                return;
            }

            Type joystickType = _rotateJoystick.GetType();
            PropertyInfo horizontalProperty = joystickType.GetProperty(HorizontalAxis, typeof(float));

            if (horizontalProperty != null && horizontalProperty.CanRead)
            {
                _readYawFromJoystick = () => (float)horizontalProperty.GetValue(_rotateJoystick);
            }
        }

        private void BindThrustJoystick()
        {
            if (_thrustJoystick == null)
            {
                return;
            }

            Type joystickType = _thrustJoystick.GetType();
            PropertyInfo verticalProperty = joystickType.GetProperty(VerticalAxis, typeof(float));

            if (verticalProperty != null && verticalProperty.CanRead)
            {
                _readThrustFromJoystick = () => (float)verticalProperty.GetValue(_thrustJoystick);
            }
        }
    }
}
