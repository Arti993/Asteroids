using UnityEngine;

namespace Asteroids.Core.Services.CameraProvider
{
    public interface ICameraProvider
    {
        Camera MainCamera { get; }
    }
}
