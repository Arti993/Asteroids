namespace Asteroids.Core.Services.InputService
{
    public interface IShipMovementInput
    {
        float GetYawAxis();

        float GetThrustAxis();
    }
}
