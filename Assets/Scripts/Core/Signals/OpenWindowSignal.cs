namespace Asteroids.Core.Signals
{
    public class OpenWindowSignal
    {
        public OpenWindowSignal(WindowId windowId)
        {
            WindowId = windowId;
        }

        public WindowId WindowId { get; }
    }
}
