namespace Asteroids.Core.Signals
{
    public class WaveCountdownUpdatedSignal
    {
        public WaveCountdownUpdatedSignal(string message, bool isVisible)
        {
            Message = message;
            IsVisible = isVisible;
        }

        public string Message { get; }

        public bool IsVisible { get; }
    }
}
