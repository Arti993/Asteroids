using UnityEngine;

namespace Asteroids.Core.Services.CameraProvider
{
    public class MainCameraProvider : ICameraProvider
    {
        private Camera _mainCamera;

        public Camera MainCamera
        {
            get
            {
                if (_mainCamera == null)
                {
                    _mainCamera = Camera.main;
                }

                return _mainCamera;
            }
        }
    }
}
